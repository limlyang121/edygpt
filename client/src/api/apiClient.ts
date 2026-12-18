import type {ProblemDetails} from './types'

// Every backend URL starts with this. In development, Vite's proxy forwards /api to ASP.NET Core.
// In production the site and the API share one domain, so it stays the same.
const API_BASE_URL = '/api'

const GENERAL_ERROR = 'Something went wrong. Please try again.'

// Sends JSON to the backend and returns its JSON reply as TResponse.
// Every endpoint goes through here, so errors are handled the same way everywhere.
export async function postJson<TResponse> (path:string, body:unknown, signal?: AbortSignal) : Promise <TResponse> {
    const response = await fetch (API_BASE_URL + path, {
        method: 'POST',
        headers: {'Content-Type': 'application/json'},
        body: JSON.stringify(body),
        signal,
    })

    if (!response.ok){
        const errorMessage = await readErrorMessage(response)
        throw new Error(errorMessage)
    }

    return (await response.json()) as TResponse
}

// Our backend sends errors as ProblemDetails JSON with a "title".
// If the body isn't JSON (for example, the backend is down), use a general message.
async function readErrorMessage(response: Response) : Promise <string> {
    try{
        const problem = (await response.json()) as ProblemDetails
        if (problem.title){
            return problem.title
        }
    }catch{
        //The body wasn't json, so use the general message below
    }

    return GENERAL_ERROR;
}