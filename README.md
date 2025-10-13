# Develop AI Agents in Azure (C# edition)

This is a C# implementation of [mslearn-ai-agents](https://github.com/MicrosoftLearning/mslearn-ai-agents), which is used as part of the Microsoft Learn [Develop AI agents on Azure](https://learn.microsoft.com/training/paths/develop-ai-agents-on-azure/?WT.mc_id=DOP-MVP-5001655) learning path.

The C# code takes advantage of [.NET 10 file-based apps](https://devblogs.microsoft.com/dotnet/announcing-dotnet-run-app/?WT.mc_id=DOP-MVP-5001655). You will need the latest .NET 10 SDK installed.

The exercises in this repo are designed to provide you with a hands-on learning experience in which you'll explore common tasks that developers perform when building AI agents on Microsoft Azure.

> **Note**: To complete the exercises, you'll need an Azure subscription in which you have sufficient permissions and quota to provision the necessary Azure resources and generative AI models. If you don't already have one, you can sign up for an [Azure account](https://azure.microsoft.com/free). There's a free trial option for new users that includes credits for the first 30 days.

## Infrastructure

Note that not all regions support all features of Azure AI Vision. See <https://learn.microsoft.com/azure/ai-services/computer-vision/overview-image-analysis?WT.mc_id=DOP-MVP-5001655> for details.

```bash
az group create --location eastus2 --resource-group rg-mslearn-ai-agents-eastus2-001
```

```bash
# Prepare a service principal for Login with OIDC
az ad sp create-for-rbac --name sp-mslearn-ai-agents-eastus2-001 --role Contributor --scopes /subscriptions/<yoursubscription>/resourceGroups/rg-mslearn-ai-agents-eastus2-001
```

Make a note of the appId value, as you'll enter that as the `--id` parameter.

<https://learn.microsoft.com/entra/workload-id/workload-identity-federation-create-trust?pivots=identity-wif-apps-methods-azp&WT.mc_id=DOP-MVP-5001655#github-actions>

Create credential.json (update `octo-org` and `octo-repo` to the GitHub organisation/username and repository name respectively)

```json
{
    "name": "main",
    "issuer": "https://token.actions.githubusercontent.com",
    "subject": "repo:octo-org/octo-repo:ref:refs/heads/main",
    "description": "Main branch",
    "audiences": [
        "api://AzureADTokenExchange"
    ]
}
```

Use the `appId` value from above for the `--id` parameter

```bash
az ad app federated-credential create --id xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx --parameters credential.json
```

Get the Azure subscription ID:

```bash
az account subscription list
```

Add a role assignment so that the service principal has permissions to purge deleted Azure AI Foundries. Use `appId` for the `--assignee` value, and set `--scope` to your Azure subscription:

```bash
az role assignment create --assignee xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx --role "Cognitive Services Contributor" --scope /subscriptions/yyyyyyyy-yyyy-yyyy-yyyy-yyyyyyyyyyyy
```

Finally, set the following as GitHub secrets

- `AZURE_CLIENT_ID` the Application (client) ID
- `AZURE_TENANT_ID` the Directory (tenant) ID
- `AZURE_SUBSCRIPTION_ID` your subscription ID

eg. via the GitHub CLI

```bash
gh secret set AZURE_CLIENT_ID --body "xxxx"
gh secret set AZURE_TENANT_ID --body "xxxx"
gh secret set AZURE_SUBSCRIPTION_ID --body "xxxxx"
```
