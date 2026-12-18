export interface ChatRequest {
    message:string
}

export interface ChatResponse {
    reply: string
}

//the error body ASP.net Core sends (ProblemDetails)
export interface ProblemDetails {
    title? : string
    status? : number
}