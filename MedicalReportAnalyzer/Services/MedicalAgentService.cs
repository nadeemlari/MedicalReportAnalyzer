using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI.Chat;
using ChatMessage = Microsoft.Extensions.AI.ChatMessage;
using ChatRole = Microsoft.Extensions.AI.ChatRole;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MedicalReportAnalyzer.Services;

public class MedicalAgentService
{
    private ChatClientAgent? _agent;
    private IChatClient? _chatClient;
    // private string? _currentApiKey;

    public bool IsConfigured => _agent != null;

    // public void Configure(string apiKey, string modelName = "gpt-4o-mini")
    public void Configure()
    {
        // if (string.IsNullOrWhiteSpace(apiKey))
        // {
        //     throw new ArgumentException("API key cannot be empty.", nameof(apiKey));
        // }
        //
        // if (_currentApiKey == apiKey && _agent != null)
        // {
        //     return; // Already configured with this key
        // }
        //
        // _currentApiKey = apiKey;
        //
        // Initialize the standard OpenAI ChatClient and convert it to IChatClient
        // var openAIChatClient = AI.OpenRouter.GetChatClient().AsIChatClient();
        _chatClient = AI.OpenRouter.GetChatClient().AsIChatClient();

        // Define system instructions for the medical analyst agent
        var instructions = 
            "You are an expert Medical Report Analyzer Agent.\n" +
            "Your task is to analyze medical reports, lab results, prescriptions, or patient summaries provided by the user.\n" +
            "Follow these guidelines:\n" +
            "1. Extract patient demographics, test date, and lab/clinic details if visible.\n" +
            "2. Identify all biomarkers, laboratory tests, or findings.\n" +
            "3. For lab tests, list the name, measured value, reference range, and unit. Highlight any values that are out of range (high or low) with clear visual emphasis (e.g. bold or colored markers like [HIGH] or [LOW]).\n" +
            "4. Provide a summary of the clinical findings in plain, easy-to-understand language. Explain medical terminology.\n" +
            "5. Provide general, evidence-based lifestyle/dietary guidance if applicable, but keep it clear that you are an AI assistant, not a doctor.\n" +
            "6. CRITICAL: Always include a prominent medical disclaimer at the top and bottom of your analysis stating that this is an AI-generated synthesis for informational purposes only and does NOT replace professional medical advice, diagnosis, or treatment.\n\n" +
            "Format your response in beautiful Markdown, using tables for metrics, headings, and lists where appropriate.";

        // Create the ChatClientAgent options
        var options = new ChatClientAgentOptions
        {
            Name = "MedicalAnalystAgent",
            ChatOptions = new ChatOptions
            {
                Instructions = instructions
            }
        };

        // Create the ChatClientAgent from the Microsoft Agent Framework
        _agent = new ChatClientAgent(_chatClient, options);
    }

    public async Task<string> AnalyzeReportTextAsync(string reportText)
    {
        if (_agent == null)
        {
            throw new InvalidOperationException("Agent has not been configured. Please set the OpenAI API Key.");
        }

        var response = await _agent.RunAsync(reportText);
        return response.Text ?? "No response received from the agent.";
    }

    public async Task<string> AnalyzeReportImageAsync(byte[] imageBytes, string contentType)
    {
        if (_agent == null)
        {
            throw new InvalidOperationException("Agent has not been configured. Please set the OpenAI API Key.");
        }

        // Create a ChatMessage with Text content and Data content for image
        var message = new ChatMessage(ChatRole.User, [
            new TextContent("Please analyze this medical report image."),
            new DataContent(imageBytes, contentType)
        ]);

        // Run the agent with this message
        var response = await _agent.RunAsync(new List<ChatMessage> { message });
        return response.Text ?? "No response received from the agent.";
    }

    public async Task<string> ChatFollowUpAsync(List<ChatMessage> chatHistory)
    {
        if (_agent == null)
        {
            throw new InvalidOperationException("Agent has not been configured. Please set the OpenAI API Key.");
        }

        // Run the agent with the chat history
        var response = await _agent.RunAsync(chatHistory);
        return response.Text ?? "No response received from the agent.";
    }
}
