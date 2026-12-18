import type {ChatRequest, ChatResponse, ProblemDetails} from './types'

export async function sendChatMessage(message: string, signal?: AbortSignal) : Promise<string> {
    const body : ChatRequest = {message}
    const data = await postJson<ChatResponse> ('/chat',body, signal)
    return data.reply
}
