import type {ProblemDetails} from './types'

const API_BASE_URL = '/api'

const GENERAL_ERROR = 'Something went wrong. Please try again.'

export async function postJson<TResponse> (path:string, body:unknown, signal: AbortSignal) : Promise <TResponse> {
    const response = await fetch (API_BASE_URL + path, {
        method: 'POST',
        headers: {'Content-Type', 'application/json'},
        body: JSON.stringify(body),
        signal,
    })

    if (!response.ok){
        const errorMessage = await 
    }
}


export function readErrorMessage(response: Response) : Promise <string> {
    try{
        const problem = (await response.json()) as ProblemDetails
        if (problem.title){
            return problem.title
        }
    }catch{

    }

    return GENERAL_ERROR;
}