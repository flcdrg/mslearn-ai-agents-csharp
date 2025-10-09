param location string = resourceGroup().location

param aiFoundry_name string = 'aif-mslearn-ai-agents-eastus2-001'

resource aiFoundry 'Microsoft.CognitiveServices/accounts@2025-06-01' = {
  name: aiFoundry_name
  location: location
  sku: {
    name: 'S0'
  }
  kind: 'AIServices'
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    apiProperties: {}
    customSubDomainName: aiFoundry_name
    networkAcls: {
      defaultAction: 'Allow'
      virtualNetworkRules: []
      ipRules: []
    }
    allowProjectManagement: true
    defaultProject: 'proj-mslearn-ai-agents-eastus2-001'
    associatedProjects: [
      'proj-mslearn-ai-agents-eastus2-001'
    ]
    publicNetworkAccess: 'Enabled'
  }
}

resource aiFoundry_project 'Microsoft.CognitiveServices/accounts/projects@2025-06-01' = {
  parent: aiFoundry
  name: 'proj-mslearn-ai-agents-eastus2-001'
  location: location
  kind: 'AIServices'
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    description: 'Default project created with the resource'
    displayName: 'proj-mslearn-ai-agents-eastus2-001'
  }
}

output aiFoundary_endpoint string = aiFoundry.properties.endpoint
