// Generated from https://api.widar.com/openapi.json. Do not edit.

#nullable enable

namespace Bynn.Widar;

public sealed partial class WidarClient
{
    public AccessRequestsResource AccessRequests { get; private set; } = null!;
    public AccreditationsResource Accreditations { get; private set; } = null!;
    public AddonsResource Addons { get; private set; } = null!;
    public AgentPaymentsResource AgentPayments { get; private set; } = null!;
    public AgentPromptsResource AgentPrompts { get; private set; } = null!;
    public AlertRulesResource AlertRules { get; private set; } = null!;
    public ApiLogsResource ApiLogs { get; private set; } = null!;
    public AssistantActionsResource AssistantActions { get; private set; } = null!;
    public AttestationMeasurementsResource AttestationMeasurements { get; private set; } = null!;
    public AttestationsResource Attestations { get; private set; } = null!;
    public BadgeResource Badge { get; private set; } = null!;
    public BillingResource Billing { get; private set; } = null!;
    public BillingActivityResource BillingActivity { get; private set; } = null!;
    public CertificateLogResource CertificateLog { get; private set; } = null!;
    public CertificatesResource Certificates { get; private set; } = null!;
    public CheckoutSessionsResource CheckoutSessions { get; private set; } = null!;
    public ClassificationsResource Classifications { get; private set; } = null!;
    public ComplianceResource Compliance { get; private set; } = null!;
    public ComplianceAlertsResource ComplianceAlerts { get; private set; } = null!;
    public ComplianceChecksResource ComplianceChecks { get; private set; } = null!;
    public CompliancePacksResource CompliancePacks { get; private set; } = null!;
    public ComplianceTasksResource ComplianceTasks { get; private set; } = null!;
    public ConnectionsResource Connections { get; private set; } = null!;
    public ConversationsResource Conversations { get; private set; } = null!;
    public CreditResource Credit { get; private set; } = null!;
    public DetectionMembershipResource DetectionMembership { get; private set; } = null!;
    public DetectionSettingsResource DetectionSettings { get; private set; } = null!;
    public DisclosureKitsResource DisclosureKits { get; private set; } = null!;
    public DisclosureLabelsResource DisclosureLabels { get; private set; } = null!;
    public DomainsResource Domains { get; private set; } = null!;
    public DownloadsResource Downloads { get; private set; } = null!;
    public EnrolmentTokensResource EnrolmentTokens { get; private set; } = null!;
    public EventTypesResource EventTypes { get; private set; } = null!;
    public EventsResource Events { get; private set; } = null!;
    public EvidencePacksResource EvidencePacks { get; private set; } = null!;
    public EvidenceRecordResource EvidenceRecord { get; private set; } = null!;
    public EvidenceSharesResource EvidenceShares { get; private set; } = null!;
    public ExternalSchemesResource ExternalSchemes { get; private set; } = null!;
    public HeldItemsResource HeldItems { get; private set; } = null!;
    public HostedManifestsResource HostedManifests { get; private set; } = null!;
    public InstallManifestsResource InstallManifests { get; private set; } = null!;
    public InstallSignaturesResource InstallSignatures { get; private set; } = null!;
    public InstallsResource Installs { get; private set; } = null!;
    public InteropVerificationsResource InteropVerifications { get; private set; } = null!;
    public InvitesResource Invites { get; private set; } = null!;
    public KeyCheckResource KeyCheck { get; private set; } = null!;
    public KeysResource Keys { get; private set; } = null!;
    public LegalEntityResource LegalEntity { get; private set; } = null!;
    public LegalEntityMessagesResource LegalEntityMessages { get; private set; } = null!;
    public LicenseesResource Licensees { get; private set; } = null!;
    public ManifestsResource Manifests { get; private set; } = null!;
    public MarkRecordsResource MarkRecords { get; private set; } = null!;
    public MarkingResource Marking { get; private set; } = null!;
    public MarkingBatchesResource MarkingBatches { get; private set; } = null!;
    public MarkingFailuresResource MarkingFailures { get; private set; } = null!;
    public MarkingStatsResource MarkingStats { get; private set; } = null!;
    public MarkingsResource Markings { get; private set; } = null!;
    public McpServerResource McpServer { get; private set; } = null!;
    public MemberListingResource MemberListing { get; private set; } = null!;
    public MemberSignInsResource MemberSignIns { get; private set; } = null!;
    public MembersResource Members { get; private set; } = null!;
    public OverviewResource Overview { get; private set; } = null!;
    public PartnerBrandResource PartnerBrand { get; private set; } = null!;
    public PartnerRevenueShareResource PartnerRevenueShare { get; private set; } = null!;
    public PartnerWorkspacesResource PartnerWorkspaces { get; private set; } = null!;
    public PlanResource Plan { get; private set; } = null!;
    public PlansResource Plans { get; private set; } = null!;
    public PluginKeysResource PluginKeys { get; private set; } = null!;
    public PoliciesResource Policies { get; private set; } = null!;
    public PublicVerificationsResource PublicVerifications { get; private set; } = null!;
    public PublicVerifyPagesResource PublicVerifyPages { get; private set; } = null!;
    public RealtimeResource Realtime { get; private set; } = null!;
    public ReceiptsResource Receipts { get; private set; } = null!;
    public RecoverResource Recover { get; private set; } = null!;
    public RenewalAgentsResource RenewalAgents { get; private set; } = null!;
    public RouteReportsResource RouteReports { get; private set; } = null!;
    public RoutesResource Routes { get; private set; } = null!;
    public SalesMeetingsResource SalesMeetings { get; private set; } = null!;
    public SearchResource Search { get; private set; } = null!;
    public SettingsCertificatesResource SettingsCertificates { get; private set; } = null!;
    public SettingsClassifyResource SettingsClassify { get; private set; } = null!;
    public SettingsDataResource SettingsData { get; private set; } = null!;
    public SettingsDiscloseResource SettingsDisclose { get; private set; } = null!;
    public SettingsDocumentsResource SettingsDocuments { get; private set; } = null!;
    public SettingsGeneralResource SettingsGeneral { get; private set; } = null!;
    public SettingsMarkingResource SettingsMarking { get; private set; } = null!;
    public SettingsNotificationsResource SettingsNotifications { get; private set; } = null!;
    public SettingsSecurityResource SettingsSecurity { get; private set; } = null!;
    public SettingsUsesResource SettingsUses { get; private set; } = null!;
    public SettingsVerifyPagesResource SettingsVerifyPages { get; private set; } = null!;
    public SetupResource Setup { get; private set; } = null!;
    public SetupStepsResource SetupSteps { get; private set; } = null!;
    public SharedResultsResource SharedResults { get; private set; } = null!;
    public SignaturesResource Signatures { get; private set; } = null!;
    public SignedDocumentsResource SignedDocuments { get; private set; } = null!;
    public SigningLogResource SigningLog { get; private set; } = null!;
    public SignupsResource Signups { get; private set; } = null!;
    public SsoResource Sso { get; private set; } = null!;
    public SsoSignInsResource SsoSignIns { get; private set; } = null!;
    public SupportTicketsResource SupportTickets { get; private set; } = null!;
    public SystemsResource Systems { get; private set; } = null!;
    public TestRunsResource TestRuns { get; private set; } = null!;
    public TestTriggersResource TestTriggers { get; private set; } = null!;
    public TimestampAuthorityResource TimestampAuthority { get; private set; } = null!;
    public TimestampsResource Timestamps { get; private set; } = null!;
    public TrustPageResource TrustPage { get; private set; } = null!;
    public TrustPagesResource TrustPages { get; private set; } = null!;
    public TsaCertificatesResource TsaCertificates { get; private set; } = null!;
    public TsaCredentialsResource TsaCredentials { get; private set; } = null!;
    public UpgradeRequestsResource UpgradeRequests { get; private set; } = null!;
    public UploadsResource Uploads { get; private set; } = null!;
    public UsageResource Usage { get; private set; } = null!;
    public VerificationsResource Verifications { get; private set; } = null!;
    public VerifyPageFeedbackResource VerifyPageFeedback { get; private set; } = null!;
    public VerifyPagesResource VerifyPages { get; private set; } = null!;
    public WatermarkKeysResource WatermarkKeys { get; private set; } = null!;
    public WebhookDeliveriesResource WebhookDeliveries { get; private set; } = null!;
    public WebhookInboxResource WebhookInbox { get; private set; } = null!;
    public WebhooksResource Webhooks { get; private set; } = null!;
    public WorkspaceResource Workspace { get; private set; } = null!;
    public WorkspaceMembersResource WorkspaceMembers { get; private set; } = null!;

    private void InitResources()
    {
        AccessRequests = new AccessRequestsResource(this);
        Accreditations = new AccreditationsResource(this);
        Addons = new AddonsResource(this);
        AgentPayments = new AgentPaymentsResource(this);
        AgentPrompts = new AgentPromptsResource(this);
        AlertRules = new AlertRulesResource(this);
        ApiLogs = new ApiLogsResource(this);
        AssistantActions = new AssistantActionsResource(this);
        AttestationMeasurements = new AttestationMeasurementsResource(this);
        Attestations = new AttestationsResource(this);
        Badge = new BadgeResource(this);
        Billing = new BillingResource(this);
        BillingActivity = new BillingActivityResource(this);
        CertificateLog = new CertificateLogResource(this);
        Certificates = new CertificatesResource(this);
        CheckoutSessions = new CheckoutSessionsResource(this);
        Classifications = new ClassificationsResource(this);
        Compliance = new ComplianceResource(this);
        ComplianceAlerts = new ComplianceAlertsResource(this);
        ComplianceChecks = new ComplianceChecksResource(this);
        CompliancePacks = new CompliancePacksResource(this);
        ComplianceTasks = new ComplianceTasksResource(this);
        Connections = new ConnectionsResource(this);
        Conversations = new ConversationsResource(this);
        Credit = new CreditResource(this);
        DetectionMembership = new DetectionMembershipResource(this);
        DetectionSettings = new DetectionSettingsResource(this);
        DisclosureKits = new DisclosureKitsResource(this);
        DisclosureLabels = new DisclosureLabelsResource(this);
        Domains = new DomainsResource(this);
        Downloads = new DownloadsResource(this);
        EnrolmentTokens = new EnrolmentTokensResource(this);
        EventTypes = new EventTypesResource(this);
        Events = new EventsResource(this);
        EvidencePacks = new EvidencePacksResource(this);
        EvidenceRecord = new EvidenceRecordResource(this);
        EvidenceShares = new EvidenceSharesResource(this);
        ExternalSchemes = new ExternalSchemesResource(this);
        HeldItems = new HeldItemsResource(this);
        HostedManifests = new HostedManifestsResource(this);
        InstallManifests = new InstallManifestsResource(this);
        InstallSignatures = new InstallSignaturesResource(this);
        Installs = new InstallsResource(this);
        InteropVerifications = new InteropVerificationsResource(this);
        Invites = new InvitesResource(this);
        KeyCheck = new KeyCheckResource(this);
        Keys = new KeysResource(this);
        LegalEntity = new LegalEntityResource(this);
        LegalEntityMessages = new LegalEntityMessagesResource(this);
        Licensees = new LicenseesResource(this);
        Manifests = new ManifestsResource(this);
        MarkRecords = new MarkRecordsResource(this);
        Marking = new MarkingResource(this);
        MarkingBatches = new MarkingBatchesResource(this);
        MarkingFailures = new MarkingFailuresResource(this);
        MarkingStats = new MarkingStatsResource(this);
        Markings = new MarkingsResource(this);
        McpServer = new McpServerResource(this);
        MemberListing = new MemberListingResource(this);
        MemberSignIns = new MemberSignInsResource(this);
        Members = new MembersResource(this);
        Overview = new OverviewResource(this);
        PartnerBrand = new PartnerBrandResource(this);
        PartnerRevenueShare = new PartnerRevenueShareResource(this);
        PartnerWorkspaces = new PartnerWorkspacesResource(this);
        Plan = new PlanResource(this);
        Plans = new PlansResource(this);
        PluginKeys = new PluginKeysResource(this);
        Policies = new PoliciesResource(this);
        PublicVerifications = new PublicVerificationsResource(this);
        PublicVerifyPages = new PublicVerifyPagesResource(this);
        Realtime = new RealtimeResource(this);
        Receipts = new ReceiptsResource(this);
        Recover = new RecoverResource(this);
        RenewalAgents = new RenewalAgentsResource(this);
        RouteReports = new RouteReportsResource(this);
        Routes = new RoutesResource(this);
        SalesMeetings = new SalesMeetingsResource(this);
        Search = new SearchResource(this);
        SettingsCertificates = new SettingsCertificatesResource(this);
        SettingsClassify = new SettingsClassifyResource(this);
        SettingsData = new SettingsDataResource(this);
        SettingsDisclose = new SettingsDiscloseResource(this);
        SettingsDocuments = new SettingsDocumentsResource(this);
        SettingsGeneral = new SettingsGeneralResource(this);
        SettingsMarking = new SettingsMarkingResource(this);
        SettingsNotifications = new SettingsNotificationsResource(this);
        SettingsSecurity = new SettingsSecurityResource(this);
        SettingsUses = new SettingsUsesResource(this);
        SettingsVerifyPages = new SettingsVerifyPagesResource(this);
        Setup = new SetupResource(this);
        SetupSteps = new SetupStepsResource(this);
        SharedResults = new SharedResultsResource(this);
        Signatures = new SignaturesResource(this);
        SignedDocuments = new SignedDocumentsResource(this);
        SigningLog = new SigningLogResource(this);
        Signups = new SignupsResource(this);
        Sso = new SsoResource(this);
        SsoSignIns = new SsoSignInsResource(this);
        SupportTickets = new SupportTicketsResource(this);
        Systems = new SystemsResource(this);
        TestRuns = new TestRunsResource(this);
        TestTriggers = new TestTriggersResource(this);
        TimestampAuthority = new TimestampAuthorityResource(this);
        Timestamps = new TimestampsResource(this);
        TrustPage = new TrustPageResource(this);
        TrustPages = new TrustPagesResource(this);
        TsaCertificates = new TsaCertificatesResource(this);
        TsaCredentials = new TsaCredentialsResource(this);
        UpgradeRequests = new UpgradeRequestsResource(this);
        Uploads = new UploadsResource(this);
        Usage = new UsageResource(this);
        Verifications = new VerificationsResource(this);
        VerifyPageFeedback = new VerifyPageFeedbackResource(this);
        VerifyPages = new VerifyPagesResource(this);
        WatermarkKeys = new WatermarkKeysResource(this);
        WebhookDeliveries = new WebhookDeliveriesResource(this);
        WebhookInbox = new WebhookInboxResource(this);
        Webhooks = new WebhooksResource(this);
        Workspace = new WorkspaceResource(this);
        WorkspaceMembers = new WorkspaceMembersResource(this);
    }
}

/// <summary>The <c>access_requests</c> operations.</summary>
public sealed class AccessRequestsResource : Resource
{
    internal AccessRequestsResource(WidarCore core) : base(core) { }

    /// <summary>Ask for trust page documents: <c>POST /v1/access_requests</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("access_requests.create", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Deny an access request: <c>POST /v1/access_requests/{access_request_id}/deny</c>, parameters in the body.</summary>
    public Task<WidarResponse> DenyAsync(string accessRequestId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("access_requests.deny", new string[] { accessRequestId }, parameters, options, cancellationToken);

    /// <summary>Get an access request: <c>GET /v1/access_requests/{access_request_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string accessRequestId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("access_requests.get", new string[] { accessRequestId }, parameters, options, cancellationToken);

    /// <summary>Grant an access request: <c>POST /v1/access_requests/{access_request_id}/grant</c>, parameters in the body.</summary>
    public Task<WidarResponse> GrantAsync(string accessRequestId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("access_requests.grant", new string[] { accessRequestId }, parameters, options, cancellationToken);

    /// <summary>List access requests: <c>GET /v1/access_requests</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("access_requests.list", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Request trust page documents: <c>POST /v1/public/trust_pages/{slug}/access_requests</c>, parameters in the body.</summary>
    public Task<WidarResponse> RequestAsync(string slug, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("access_requests.request", new string[] { slug }, parameters, options, cancellationToken);

    /// <summary>Revoke a grant: <c>POST /v1/access_requests/{access_request_id}/revoke</c>, parameters in the body.</summary>
    public Task<WidarResponse> RevokeAsync(string accessRequestId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("access_requests.revoke", new string[] { accessRequestId }, parameters, options, cancellationToken);
}

/// <summary>The <c>accreditations</c> operations.</summary>
public sealed class AccreditationsResource : Resource
{
    internal AccreditationsResource(WidarCore core) : base(core) { }

    /// <summary>Apply for accreditation: <c>POST /v1/accreditations</c>, parameters in the body.</summary>
    public Task<WidarResponse> ApplyAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("accreditations.apply", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Get an accreditation: <c>GET /v1/accreditations/{accreditation_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string accreditationId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("accreditations.get", new string[] { accreditationId }, parameters, options, cancellationToken);

    /// <summary>List accreditations: <c>GET /v1/accreditations</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("accreditations.list", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Renew an accreditation: <c>POST /v1/accreditations/{accreditation_id}/renew</c>, parameters in the body.</summary>
    public Task<WidarResponse> RenewAsync(string accreditationId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("accreditations.renew", new string[] { accreditationId }, parameters, options, cancellationToken);

    /// <summary>Answer staff: <c>POST /v1/accreditations/{accreditation_id}/messages</c>, parameters in the body.</summary>
    public Task<WidarResponse> ReplyAsync(string accreditationId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("accreditations.reply", new string[] { accreditationId }, parameters, options, cancellationToken);

    /// <summary>Read the fact-checker limits: <c>GET /v1/accreditations/usage</c>, parameters in the query.</summary>
    public Task<WidarResponse> UsageAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("accreditations.usage", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>addons</c> operations.</summary>
public sealed class AddonsResource : Resource
{
    internal AddonsResource(WidarCore core) : base(core) { }

    /// <summary>List the add-ons: <c>GET /v1/billing/addons</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("addons.list", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>agent_payments</c> operations.</summary>
public sealed class AgentPaymentsResource : Resource
{
    internal AgentPaymentsResource(WidarCore core) : base(core) { }

    /// <summary>Pay with a shared payment token: <c>POST /v1/agent_payments</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("agent_payments.create", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Get an agent payment: <c>GET /v1/agent_payments/{agent_payment_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string agentPaymentId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("agent_payments.get", new string[] { agentPaymentId }, parameters, options, cancellationToken);

    /// <summary>List agent payments: <c>GET /v1/agent_payments</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("agent_payments.list", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>agent_prompts</c> operations.</summary>
public sealed class AgentPromptsResource : Resource
{
    internal AgentPromptsResource(WidarCore core) : base(core) { }

    /// <summary>Read an agent prompt: <c>GET /v1/agent_prompts/{name}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string name, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("agent_prompts.get", new string[] { name }, parameters, options, cancellationToken);

    /// <summary>List the agent prompts: <c>GET /v1/agent_prompts</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("agent_prompts.list", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>alert_rules</c> operations.</summary>
public sealed class AlertRulesResource : Resource
{
    internal AlertRulesResource(WidarCore core) : base(core) { }

    /// <summary>Add an alert rule: <c>POST /v1/alert_rules</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("alert_rules.create", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Delete an alert rule: <c>DELETE /v1/alert_rules/{alert_rule_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> DeleteAsync(string alertRuleId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("alert_rules.delete", new string[] { alertRuleId }, parameters, options, cancellationToken);

    /// <summary>List the alert rules: <c>GET /v1/alert_rules</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("alert_rules.list", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Preview an alert's email: <c>GET /v1/alert_rules/{alert_rule_id}/preview</c>, parameters in the query.</summary>
    public Task<WidarResponse> PreviewAsync(string alertRuleId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("alert_rules.preview", new string[] { alertRuleId }, parameters, options, cancellationToken);

    /// <summary>Change an alert rule: <c>PATCH /v1/alert_rules/{alert_rule_id}</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(string alertRuleId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("alert_rules.update", new string[] { alertRuleId }, parameters, options, cancellationToken);
}

/// <summary>The <c>api_logs</c> operations.</summary>
public sealed class ApiLogsResource : Resource
{
    internal ApiLogsResource(WidarCore core) : base(core) { }

    /// <summary>Read an API request: <c>GET /v1/request_logs/{request_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string requestId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("api_logs.get", new string[] { requestId }, parameters, options, cancellationToken);

    /// <summary>List API requests: <c>GET /v1/request_logs</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("api_logs.list", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>assistant_actions</c> operations.</summary>
public sealed class AssistantActionsResource : Resource
{
    internal AssistantActionsResource(WidarCore core) : base(core) { }

    /// <summary>Confirm a proposed action: <c>POST /v1/assistant/actions/{action_id}/confirm</c>, parameters in the body.</summary>
    public Task<WidarResponse> ConfirmAsync(string actionId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("assistant_actions.confirm", new string[] { actionId }, parameters, options, cancellationToken);

    /// <summary>Reject a proposed action: <c>POST /v1/assistant/actions/{action_id}/reject</c>, parameters in the body.</summary>
    public Task<WidarResponse> RejectAsync(string actionId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("assistant_actions.reject", new string[] { actionId }, parameters, options, cancellationToken);
}

/// <summary>The <c>attestation_measurements</c> operations.</summary>
public sealed class AttestationMeasurementsResource : Resource
{
    internal AttestationMeasurementsResource(WidarCore core) : base(core) { }

    /// <summary>Register platform software for Level 2: <c>POST /v1/systems/{system_id}/attestation_measurements</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(string systemId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("attestation_measurements.create", new string[] { systemId }, parameters, options, cancellationToken);

    /// <summary>Remove platform software for Level 2: <c>DELETE /v1/systems/{system_id}/attestation_measurements/{measurement_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> DeleteAsync(string systemId, string measurementId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("attestation_measurements.delete", new string[] { systemId, measurementId }, parameters, options, cancellationToken);

    /// <summary>List platform software for Level 2: <c>GET /v1/systems/{system_id}/attestation_measurements</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(string systemId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("attestation_measurements.list", new string[] { systemId }, parameters, options, cancellationToken);
}

/// <summary>The <c>attestations</c> operations.</summary>
public sealed class AttestationsResource : Resource
{
    internal AttestationsResource(WidarCore core) : base(core) { }

    /// <summary>Send Level 2 proof ahead: <c>POST /v1/certificates/attestations</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("attestations.create", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>badge</c> operations.</summary>
public sealed class BadgeResource : Resource
{
    internal BadgeResource(WidarCore core) : base(core) { }

    /// <summary>Read the badge: <c>GET /v1/badge</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("badge.get", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Read a badge's live state: <c>GET /v1/public/badges/{badge_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> StatusAsync(string badgeId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("badge.status", new string[] { badgeId }, parameters, options, cancellationToken);

    /// <summary>Change the badge: <c>PATCH /v1/badge</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("badge.update", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>billing</c> operations.</summary>
public sealed class BillingResource : Resource
{
    internal BillingResource(WidarCore core) : base(core) { }

    /// <summary>Read billing and plan: <c>GET /v1/billing</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("billing.get", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>billing_activity</c> operations.</summary>
public sealed class BillingActivityResource : Resource
{
    internal BillingActivityResource(WidarCore core) : base(core) { }

    /// <summary>List changes to billing: <c>GET /v1/billing/activity</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("billing_activity.list", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>certificate_log</c> operations.</summary>
public sealed class CertificateLogResource : Resource
{
    internal CertificateLogResource(WidarCore core) : base(core) { }

    /// <summary>Prove the log only grew: <c>GET /v1/public/certificate_log/proofs/consistency</c>, parameters in the query.</summary>
    public Task<WidarResponse> ConsistencyProofAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("certificate_log.consistency_proof", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Get a log entry: <c>GET /v1/public/certificate_log/entries/{index}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string index, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("certificate_log.get", new string[] { index }, parameters, options, cancellationToken);

    /// <summary>Read the signed tree head: <c>GET /v1/public/certificate_log/head</c>, parameters in the query.</summary>
    public Task<WidarResponse> HeadAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("certificate_log.head", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Prove an entry is in the log: <c>GET /v1/public/certificate_log/proofs/inclusion</c>, parameters in the query.</summary>
    public Task<WidarResponse> InclusionProofAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("certificate_log.inclusion_proof", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Search the certificate log: <c>GET /v1/public/certificate_log/entries</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("certificate_log.list", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>certificates</c> operations.</summary>
public sealed class CertificatesResource : Resource
{
    internal CertificatesResource(WidarCore core) : base(core) { }

    /// <summary>Get an attestation nonce: <c>POST /v1/certificates/attestation_nonce</c>, parameters in the body.</summary>
    public Task<WidarResponse> AttestationNonceAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("certificates.attestation_nonce", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Request a certificate: <c>POST /v1/certificates</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("certificates.create", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Download a certificate: <c>GET /v1/certificates/{certificate_id}/chain</c>, parameters in the query.</summary>
    public Task<WidarResponse> DownloadAsync(string certificateId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("certificates.download", new string[] { certificateId }, parameters, options, cancellationToken);

    /// <summary>Get a certificate: <c>GET /v1/certificates/{certificate_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string certificateId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("certificates.get", new string[] { certificateId }, parameters, options, cancellationToken);

    /// <summary>List certificates: <c>GET /v1/certificates</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("certificates.list", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Renew a certificate: <c>POST /v1/certificates/{certificate_id}/renew</c>, parameters in the body.</summary>
    public Task<WidarResponse> RenewAsync(string certificateId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("certificates.renew", new string[] { certificateId }, parameters, options, cancellationToken);

    /// <summary>Revoke a certificate: <c>POST /v1/certificates/{certificate_id}/revoke</c>, parameters in the body.</summary>
    public Task<WidarResponse> RevokeAsync(string certificateId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("certificates.revoke", new string[] { certificateId }, parameters, options, cancellationToken);
}

/// <summary>The <c>checkout_sessions</c> operations.</summary>
public sealed class CheckoutSessionsResource : Resource
{
    internal CheckoutSessionsResource(WidarCore core) : base(core) { }

    /// <summary>Start a checkout: <c>POST /v1/checkout_sessions</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("checkout_sessions.create", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>classifications</c> operations.</summary>
public sealed class ClassificationsResource : Resource
{
    internal ClassificationsResource(WidarCore core) : base(core) { }

    /// <summary>Classify a text: <c>POST /v1/classifications</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("classifications.create", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>compliance</c> operations.</summary>
public sealed class ComplianceResource : Resource
{
    internal ComplianceResource(WidarCore core) : base(core) { }

    /// <summary>Export the checks: <c>GET /v1/compliance/export</c>, parameters in the query.</summary>
    public Task<WidarResponse> ExportAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("compliance.export", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Read the compliance center: <c>GET /v1/compliance</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("compliance.get", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>compliance_alerts</c> operations.</summary>
public sealed class ComplianceAlertsResource : Resource
{
    internal ComplianceAlertsResource(WidarCore core) : base(core) { }

    /// <summary>Acknowledge an alert: <c>POST /v1/compliance/alerts/{compliance_alert_id}/acknowledge</c>, parameters in the body.</summary>
    public Task<WidarResponse> AcknowledgeAsync(string complianceAlertId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("compliance_alerts.acknowledge", new string[] { complianceAlertId }, parameters, options, cancellationToken);

    /// <summary>List compliance alerts: <c>GET /v1/compliance/alerts</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("compliance_alerts.list", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>compliance_checks</c> operations.</summary>
public sealed class ComplianceChecksResource : Resource
{
    internal ComplianceChecksResource(WidarCore core) : base(core) { }

    /// <summary>Get a compliance check: <c>GET /v1/compliance/checks/{compliance_check_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string complianceCheckId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("compliance_checks.get", new string[] { complianceCheckId }, parameters, options, cancellationToken);

    /// <summary>List compliance checks: <c>GET /v1/compliance/checks</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("compliance_checks.list", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Run a compliance check: <c>POST /v1/compliance/checks/{compliance_check_id}/run</c>, parameters in the body.</summary>
    public Task<WidarResponse> RunAsync(string complianceCheckId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("compliance_checks.run", new string[] { complianceCheckId }, parameters, options, cancellationToken);

    /// <summary>Change a compliance check: <c>PATCH /v1/compliance/checks/{compliance_check_id}</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(string complianceCheckId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("compliance_checks.update", new string[] { complianceCheckId }, parameters, options, cancellationToken);
}

/// <summary>The <c>compliance_packs</c> operations.</summary>
public sealed class CompliancePacksResource : Resource
{
    internal CompliancePacksResource(WidarCore core) : base(core) { }

    /// <summary>List compliance packs: <c>GET /v1/compliance/packs</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("compliance_packs.list", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Add or cancel the compliance pack: <c>PATCH /v1/compliance/packs/{system_id}</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(string systemId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("compliance_packs.update", new string[] { systemId }, parameters, options, cancellationToken);
}

/// <summary>The <c>compliance_tasks</c> operations.</summary>
public sealed class ComplianceTasksResource : Resource
{
    internal ComplianceTasksResource(WidarCore core) : base(core) { }

    /// <summary>Close a compliance task: <c>POST /v1/compliance/tasks/{compliance_task_id}/close</c>, parameters in the body.</summary>
    public Task<WidarResponse> CloseAsync(string complianceTaskId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("compliance_tasks.close", new string[] { complianceTaskId }, parameters, options, cancellationToken);

    /// <summary>List compliance tasks: <c>GET /v1/compliance/tasks</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("compliance_tasks.list", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Change a compliance task: <c>PATCH /v1/compliance/tasks/{compliance_task_id}</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(string complianceTaskId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("compliance_tasks.update", new string[] { complianceTaskId }, parameters, options, cancellationToken);
}

/// <summary>The <c>connections</c> operations.</summary>
public sealed class ConnectionsResource : Resource
{
    internal ConnectionsResource(WidarCore core) : base(core) { }

    /// <summary>Disconnect Slack or Teams: <c>DELETE /v1/connections/{connection_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> DisconnectAsync(string connectionId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("connections.disconnect", new string[] { connectionId }, parameters, options, cancellationToken);

    /// <summary>List the alert connections: <c>GET /v1/connections</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("connections.list", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>conversations</c> operations.</summary>
public sealed class ConversationsResource : Resource
{
    internal ConversationsResource(WidarCore core) : base(core) { }

    /// <summary>Ask the assistant: <c>POST /v1/assistant/messages</c>, parameters in the body.</summary>
    public Task<WidarResponse> AskAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("conversations.ask", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Delete a conversation: <c>DELETE /v1/assistant/conversations/{conversation_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> DeleteAsync(string conversationId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("conversations.delete", new string[] { conversationId }, parameters, options, cancellationToken);

    /// <summary>Read a conversation: <c>GET /v1/assistant/conversations/{conversation_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string conversationId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("conversations.get", new string[] { conversationId }, parameters, options, cancellationToken);

    /// <summary>List your conversations: <c>GET /v1/assistant/conversations</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("conversations.list", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Keep a conversation: <c>PUT /v1/assistant/conversations/{conversation_id}</c>, parameters in the body.</summary>
    public Task<WidarResponse> SaveAsync(string conversationId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("conversations.save", new string[] { conversationId }, parameters, options, cancellationToken);
}

/// <summary>The <c>credit</c> operations.</summary>
public sealed class CreditResource : Resource
{
    internal CreditResource(WidarCore core) : base(core) { }

    /// <summary>Buy credit: <c>POST /v1/credit</c>, parameters in the body.</summary>
    public Task<WidarResponse> BuyAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("credit.buy", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>detection_membership</c> operations.</summary>
public sealed class DetectionMembershipResource : Resource
{
    internal DetectionMembershipResource(WidarCore core) : base(core) { }

    /// <summary>Read the detection membership: <c>GET /v1/detection_membership</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("detection_membership.get", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Join shared detection: <c>POST /v1/detection_membership/join</c>, parameters in the body.</summary>
    public Task<WidarResponse> JoinAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("detection_membership.join", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Leave shared detection: <c>POST /v1/detection_membership/leave</c>, parameters in the body.</summary>
    public Task<WidarResponse> LeaveAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("detection_membership.leave", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Change the detection membership: <c>PATCH /v1/detection_membership</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("detection_membership.update", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>detection_settings</c> operations.</summary>
public sealed class DetectionSettingsResource : Resource
{
    internal DetectionSettingsResource(WidarCore core) : base(core) { }

    /// <summary>Read the detection settings: <c>GET /v1/settings/detection</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("detection_settings.get", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>disclosure_kits</c> operations.</summary>
public sealed class DisclosureKitsResource : Resource
{
    internal DisclosureKitsResource(WidarCore core) : base(core) { }

    /// <summary>Download the label assets: <c>GET /v1/systems/{system_id}/disclosure_kit/assets</c>, parameters in the query.</summary>
    public Task<WidarResponse> AssetsAsync(string systemId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("disclosure_kits.assets", new string[] { systemId }, parameters, options, cancellationToken);

    /// <summary>Read a disclosure kit: <c>GET /v1/systems/{system}/disclosure_kit</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string system, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("disclosure_kits.get", new string[] { system }, parameters, options, cancellationToken);

    /// <summary>Change a disclosure kit: <c>PATCH /v1/systems/{system}/disclosure_kit</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(string system, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("disclosure_kits.update", new string[] { system }, parameters, options, cancellationToken);
}

/// <summary>The <c>disclosure_labels</c> operations.</summary>
public sealed class DisclosureLabelsResource : Resource
{
    internal DisclosureLabelsResource(WidarCore core) : base(core) { }

    /// <summary>List the disclosure labels: <c>GET /v1/public/disclosure/labels</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("disclosure_labels.list", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>domains</c> operations.</summary>
public sealed class DomainsResource : Resource
{
    internal DomainsResource(WidarCore core) : base(core) { }

    /// <summary>Add a domain: <c>POST /v1/domains</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("domains.create", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Remove a domain: <c>DELETE /v1/domains/{domain_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> DeleteAsync(string domainId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("domains.delete", new string[] { domainId }, parameters, options, cancellationToken);

    /// <summary>Get a domain: <c>GET /v1/domains/{domain_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string domainId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("domains.get", new string[] { domainId }, parameters, options, cancellationToken);

    /// <summary>List domains: <c>GET /v1/domains</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("domains.list", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Validate a domain now: <c>POST /v1/domains/{domain_id}/validate</c>, parameters in the body.</summary>
    public Task<WidarResponse> ValidateAsync(string domainId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("domains.validate", new string[] { domainId }, parameters, options, cancellationToken);
}

/// <summary>The <c>downloads</c> operations.</summary>
public sealed class DownloadsResource : Resource
{
    internal DownloadsResource(WidarCore core) : base(core) { }

    /// <summary>List downloads: <c>GET /v1/downloads</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("downloads.list", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>enrolment_tokens</c> operations.</summary>
public sealed class EnrolmentTokensResource : Resource
{
    internal EnrolmentTokensResource(WidarCore core) : base(core) { }

    /// <summary>Create an enrolment token: <c>POST /v1/systems/{system}/enrolment_tokens</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(string system, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("enrolment_tokens.create", new string[] { system }, parameters, options, cancellationToken);

    /// <summary>List ACME and EST credentials: <c>GET /v1/enrolment_tokens</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("enrolment_tokens.list", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Revoke an ACME or EST credential: <c>POST /v1/enrolment_tokens/{enrolment_token_id}/revoke</c>, parameters in the body.</summary>
    public Task<WidarResponse> RevokeAsync(string enrolmentTokenId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("enrolment_tokens.revoke", new string[] { enrolmentTokenId }, parameters, options, cancellationToken);
}

/// <summary>The <c>event_types</c> operations.</summary>
public sealed class EventTypesResource : Resource
{
    internal EventTypesResource(WidarCore core) : base(core) { }

    /// <summary>List event types: <c>GET /v1/event_types</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("event_types.list", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>events</c> operations.</summary>
public sealed class EventsResource : Resource
{
    internal EventsResource(WidarCore core) : base(core) { }

    /// <summary>Read an event: <c>GET /v1/events/{event_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string eventId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("events.get", new string[] { eventId }, parameters, options, cancellationToken);

    /// <summary>List events: <c>GET /v1/events</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("events.list", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Follow the live events: <c>GET /v1/realtime</c>, parameters in the query.</summary>
    public Task<WidarResponse> StreamAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("events.stream", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>evidence_packs</c> operations.</summary>
public sealed class EvidencePacksResource : Resource
{
    internal EvidencePacksResource(WidarCore core) : base(core) { }

    /// <summary>Compare two evidence packs: <c>GET /v1/evidence_packs/{evidence_pack_id}/compare</c>, parameters in the query.</summary>
    public Task<WidarResponse> CompareAsync(string evidencePackId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("evidence_packs.compare", new string[] { evidencePackId }, parameters, options, cancellationToken);

    /// <summary>Compare two versions: <c>GET /v1/systems/{system_id}/evidence_packs/compare</c>, parameters in the query.</summary>
    public Task<WidarResponse> CompareVersionsAsync(string systemId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("evidence_packs.compare_versions", new string[] { systemId }, parameters, options, cancellationToken);

    /// <summary>Download an evidence pack: <c>GET /v1/evidence_packs/{evidence_pack_id}/download</c>, parameters in the query.</summary>
    public Task<WidarResponse> DownloadAsync(string evidencePackId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("evidence_packs.download", new string[] { evidencePackId }, parameters, options, cancellationToken);

    /// <summary>Generate an evidence pack: <c>POST /v1/systems/{system}/evidence_packs/generate</c>, parameters in the body.</summary>
    public Task<WidarResponse> GenerateAsync(string system, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("evidence_packs.generate", new string[] { system }, parameters, options, cancellationToken);

    /// <summary>Get an evidence pack: <c>GET /v1/evidence_packs/{evidence_pack_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string evidencePackId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("evidence_packs.get", new string[] { evidencePackId }, parameters, options, cancellationToken);

    /// <summary>List evidence packs: <c>GET /v1/evidence_packs</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("evidence_packs.list", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>List a system's evidence pack versions: <c>GET /v1/systems/{system}/evidence_packs</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListVersionsAsync(string system, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("evidence_packs.list_versions", new string[] { system }, parameters, options, cancellationToken);

    /// <summary>Share an evidence pack: <c>POST /v1/evidence_packs/{evidence_pack_id}/share</c>, parameters in the body.</summary>
    public Task<WidarResponse> ShareAsync(string evidencePackId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("evidence_packs.share", new string[] { evidencePackId }, parameters, options, cancellationToken);
}

/// <summary>The <c>evidence_record</c> operations.</summary>
public sealed class EvidenceRecordResource : Resource
{
    internal EvidenceRecordResource(WidarCore core) : base(core) { }

    /// <summary>Download the basic evidence record: <c>GET /v1/systems/{system}/evidence_record/download</c>, parameters in the query.</summary>
    public Task<WidarResponse> DownloadAsync(string system, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("evidence_record.download", new string[] { system }, parameters, options, cancellationToken);

    /// <summary>Read the basic evidence record: <c>GET /v1/systems/{system}/evidence_record</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string system, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("evidence_record.get", new string[] { system }, parameters, options, cancellationToken);

    /// <summary>Share the basic evidence record: <c>POST /v1/systems/{system}/evidence_record/share</c>, parameters in the body.</summary>
    public Task<WidarResponse> ShareAsync(string system, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("evidence_record.share", new string[] { system }, parameters, options, cancellationToken);
}

/// <summary>The <c>evidence_shares</c> operations.</summary>
public sealed class EvidenceSharesResource : Resource
{
    internal EvidenceSharesResource(WidarCore core) : base(core) { }

    /// <summary>List shares: <c>GET /v1/evidence_packs/{evidence_pack_id}/shares</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(string evidencePackId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("evidence_shares.list", new string[] { evidencePackId }, parameters, options, cancellationToken);

    /// <summary>Download a shared evidence export: <c>GET /v1/public/shares/{token}</c>, parameters in the query.</summary>
    public Task<WidarResponse> OpenAsync(string token, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("evidence_shares.open", new string[] { token }, parameters, options, cancellationToken);

    /// <summary>Revoke a share: <c>POST /v1/evidence_packs/{evidence_pack_id}/shares/{share_id}/revoke</c>, parameters in the body.</summary>
    public Task<WidarResponse> RevokeAsync(string evidencePackId, string shareId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("evidence_shares.revoke", new string[] { evidencePackId, shareId }, parameters, options, cancellationToken);

    /// <summary>Read a shared evidence export: <c>GET /v1/public/shares/{token}/view</c>, parameters in the query.</summary>
    public Task<WidarResponse> ViewAsync(string token, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("evidence_shares.view", new string[] { token }, parameters, options, cancellationToken);
}

/// <summary>The <c>external_schemes</c> operations.</summary>
public sealed class ExternalSchemesResource : Resource
{
    internal ExternalSchemesResource(WidarCore core) : base(core) { }

    /// <summary>List the external schemes: <c>GET /v1/external_schemes</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("external_schemes.list", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>List the schemes widar reads: <c>GET /v1/public/external_schemes</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListPublicAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("external_schemes.list_public", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>held_items</c> operations.</summary>
public sealed class HeldItemsResource : Resource
{
    internal HeldItemsResource(WidarCore core) : base(core) { }

    /// <summary>List held work: <c>GET /v1/billing/held_items</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("held_items.list", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>hosted_manifests</c> operations.</summary>
public sealed class HostedManifestsResource : Resource
{
    internal HostedManifestsResource(WidarCore core) : base(core) { }

    /// <summary>Fetch a hosted manifest: <c>GET /v1/public/manifests/{public_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string publicId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("hosted_manifests.get", new string[] { publicId }, parameters, options, cancellationToken);
}

/// <summary>The <c>install_manifests</c> operations.</summary>
public sealed class InstallManifestsResource : Resource
{
    internal InstallManifestsResource(WidarCore core) : base(core) { }

    /// <summary>Send a sidecar or self-hosted install's finished manifest for recovery: <c>POST /v1/installs/{install_id}/manifests</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(string installId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("install_manifests.create", new string[] { installId }, parameters, options, cancellationToken);
}

/// <summary>The <c>install_signatures</c> operations.</summary>
public sealed class InstallSignaturesResource : Resource
{
    internal InstallSignaturesResource(WidarCore core) : base(core) { }

    /// <summary>Sign a claim's digest for a sidecar or self-hosted install with its system's certificate: <c>POST /v1/installs/{install_id}/signatures</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(string installId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("install_signatures.create", new string[] { installId }, parameters, options, cancellationToken);
}

/// <summary>The <c>installs</c> operations.</summary>
public sealed class InstallsResource : Resource
{
    internal InstallsResource(WidarCore core) : base(core) { }

    /// <summary>Enrol a sidecar or a self-hosted install with an enrolment token: <c>POST /v1/installs/enrol</c>, parameters in the body.</summary>
    public Task<WidarResponse> EnrolAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("installs.enrol", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Get an install: <c>GET /v1/installs/{install_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string installId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("installs.get", new string[] { installId }, parameters, options, cancellationToken);

    /// <summary>Fetch an install's watermark keys: <c>GET /v1/installs/{install_id}/keys</c>, parameters in the query.</summary>
    public Task<WidarResponse> KeysAsync(string installId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("installs.keys", new string[] { installId }, parameters, options, cancellationToken);

    /// <summary>List installs: <c>GET /v1/installs</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("installs.list", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Send an install's output records: <c>POST /v1/installs/{install_id}/records</c>, parameters in the body.</summary>
    public Task<WidarResponse> RecordsAsync(string installId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("installs.records", new string[] { installId }, parameters, options, cancellationToken);

    /// <summary>Register a running install: <c>POST /v1/installs</c>, parameters in the body.</summary>
    public Task<WidarResponse> RegisterAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("installs.register", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Report an install's usage: <c>POST /v1/installs/{install_id}/reports</c>, parameters in the body.</summary>
    public Task<WidarResponse> ReportAsync(string installId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("installs.report", new string[] { installId }, parameters, options, cancellationToken);
}

/// <summary>The <c>interop_verifications</c> operations.</summary>
public sealed class InteropVerificationsResource : Resource
{
    internal InteropVerificationsResource(WidarCore core) : base(core) { }

    /// <summary>Check through the interoperable endpoint: <c>POST /v1/public/interop/verifications</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("interop_verifications.create", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>invites</c> operations.</summary>
public sealed class InvitesResource : Resource
{
    internal InvitesResource(WidarCore core) : base(core) { }

    /// <summary>List the pending invitations: <c>GET /v1/invites</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("invites.list", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>key_check</c> operations.</summary>
public sealed class KeyCheckResource : Resource
{
    internal KeyCheckResource(WidarCore core) : base(core) { }

    /// <summary>Check a key: <c>GET /v1/key_check</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("key_check.get", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>keys</c> operations.</summary>
public sealed class KeysResource : Resource
{
    internal KeysResource(WidarCore core) : base(core) { }

    /// <summary>Create an API key: <c>POST /v1/keys</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("keys.create", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>List API keys: <c>GET /v1/keys</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("keys.list", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Revoke an API key: <c>DELETE /v1/keys/{key_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> RevokeAsync(string keyId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("keys.revoke", new string[] { keyId }, parameters, options, cancellationToken);

    /// <summary>Roll an API key: <c>POST /v1/keys/{key_id}/roll</c>, parameters in the body.</summary>
    public Task<WidarResponse> RollAsync(string keyId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("keys.roll", new string[] { keyId }, parameters, options, cancellationToken);

    /// <summary>Change an API key: <c>PATCH /v1/keys/{key_id}</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(string keyId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("keys.update", new string[] { keyId }, parameters, options, cancellationToken);
}

/// <summary>The <c>legal_entity</c> operations.</summary>
public sealed class LegalEntityResource : Resource
{
    internal LegalEntityResource(WidarCore core) : base(core) { }

    /// <summary>Read the legal entity: <c>GET /v1/legal_entity</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("legal_entity.get", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Submit the legal entity: <c>POST /v1/legal_entity/submit</c>, parameters in the body.</summary>
    public Task<WidarResponse> SubmitAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("legal_entity.submit", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Change the legal entity: <c>PATCH /v1/legal_entity</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("legal_entity.update", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Withdraw the legal entity: <c>POST /v1/legal_entity/withdraw</c>, parameters in the body.</summary>
    public Task<WidarResponse> WithdrawAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("legal_entity.withdraw", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>legal_entity_messages</c> operations.</summary>
public sealed class LegalEntityMessagesResource : Resource
{
    internal LegalEntityMessagesResource(WidarCore core) : base(core) { }

    /// <summary>Reply to staff: <c>POST /v1/legal_entity/messages</c>, parameters in the body.</summary>
    public Task<WidarResponse> ReplyAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("legal_entity_messages.reply", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>licensees</c> operations.</summary>
public sealed class LicenseesResource : Resource
{
    internal LicenseesResource(WidarCore core) : base(core) { }

    /// <summary>Add a licensee record: <c>POST /v1/systems/{system_id}/licensees</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(string systemId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("licensees.create", new string[] { systemId }, parameters, options, cancellationToken);

    /// <summary>List licensee records: <c>GET /v1/systems/{system_id}/licensees</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(string systemId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("licensees.list", new string[] { systemId }, parameters, options, cancellationToken);
}

/// <summary>The <c>manifests</c> operations.</summary>
public sealed class ManifestsResource : Resource
{
    internal ManifestsResource(WidarCore core) : base(core) { }

    /// <summary>Send a manifest for recovery: <c>POST /v1/manifests</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("manifests.create", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Download a manifest: <c>GET /v1/manifests/{manifest_id}/c2pa</c>, parameters in the query.</summary>
    public Task<WidarResponse> DownloadAsync(string manifestId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("manifests.download", new string[] { manifestId }, parameters, options, cancellationToken);

    /// <summary>Get a manifest: <c>GET /v1/manifests/{manifest_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string manifestId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("manifests.get", new string[] { manifestId }, parameters, options, cancellationToken);
}

/// <summary>The <c>mark_records</c> operations.</summary>
public sealed class MarkRecordsResource : Resource
{
    internal MarkRecordsResource(WidarCore core) : base(core) { }

    /// <summary>Get a mark record: <c>GET /v1/mark_records/{mark_record_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string markRecordId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("mark_records.get", new string[] { markRecordId }, parameters, options, cancellationToken);

    /// <summary>List mark records: <c>GET /v1/mark_records</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("mark_records.list", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>marking</c> operations.</summary>
public sealed class MarkingResource : Resource
{
    internal MarkingResource(WidarCore core) : base(core) { }

    /// <summary>Export marking volume: <c>GET /v1/marking/export</c>, parameters in the query.</summary>
    public Task<WidarResponse> ExportAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("marking.export", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>marking_batches</c> operations.</summary>
public sealed class MarkingBatchesResource : Resource
{
    internal MarkingBatchesResource(WidarCore core) : base(core) { }

    /// <summary>Sign many PDFs: <c>POST /v1/marking_batches</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("marking_batches.create", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Download a marking batch: <c>GET /v1/marking_batches/{marking_batch_id}/download</c>, parameters in the query.</summary>
    public Task<WidarResponse> DownloadAsync(string markingBatchId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("marking_batches.download", new string[] { markingBatchId }, parameters, options, cancellationToken);

    /// <summary>Get a marking batch: <c>GET /v1/marking_batches/{marking_batch_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string markingBatchId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("marking_batches.get", new string[] { markingBatchId }, parameters, options, cancellationToken);

    /// <summary>List batches: <c>GET /v1/marking_batches</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("marking_batches.list", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>marking_failures</c> operations.</summary>
public sealed class MarkingFailuresResource : Resource
{
    internal MarkingFailuresResource(WidarCore core) : base(core) { }

    /// <summary>Read a marking failure: <c>GET /v1/marking_failures/{failure_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string failureId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("marking_failures.get", new string[] { failureId }, parameters, options, cancellationToken);

    /// <summary>List marking failures: <c>GET /v1/marking_failures</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("marking_failures.list", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Resolve a marking failure: <c>POST /v1/marking_failures/{marking_failure_id}/resolve</c>, parameters in the body.</summary>
    public Task<WidarResponse> ResolveAsync(string markingFailureId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("marking_failures.resolve", new string[] { markingFailureId }, parameters, options, cancellationToken);
}

/// <summary>The <c>marking_stats</c> operations.</summary>
public sealed class MarkingStatsResource : Resource
{
    internal MarkingStatsResource(WidarCore core) : base(core) { }

    /// <summary>Read marking statistics: <c>GET /v1/marking/stats</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("marking_stats.get", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>markings</c> operations.</summary>
public sealed class MarkingsResource : Resource
{
    internal MarkingsResource(WidarCore core) : base(core) { }

    /// <summary>Mark a file: <c>POST /v1/markings</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("markings.create", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>mcp_server</c> operations.</summary>
public sealed class McpServerResource : Resource
{
    internal McpServerResource(WidarCore core) : base(core) { }

    /// <summary>Read the MCP server's connection: <c>GET /v1/mcp_server</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("mcp_server.get", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>member_listing</c> operations.</summary>
public sealed class MemberListingResource : Resource
{
    internal MemberListingResource(WidarCore core) : base(core) { }

    /// <summary>Read the member listing: <c>GET /v1/member_listing</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("member_listing.get", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Publish the listing: <c>POST /v1/member_listing/publish</c>, parameters in the body.</summary>
    public Task<WidarResponse> PublishAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("member_listing.publish", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Submit the listing: <c>POST /v1/member_listing/submit</c>, parameters in the body.</summary>
    public Task<WidarResponse> SubmitAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("member_listing.submit", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Unpublish the listing: <c>POST /v1/member_listing/unpublish</c>, parameters in the body.</summary>
    public Task<WidarResponse> UnpublishAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("member_listing.unpublish", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Change the member listing: <c>PATCH /v1/member_listing</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("member_listing.update", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Withdraw from review: <c>POST /v1/member_listing/withdraw</c>, parameters in the body.</summary>
    public Task<WidarResponse> WithdrawAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("member_listing.withdraw", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>member_sign_ins</c> operations.</summary>
public sealed class MemberSignInsResource : Resource
{
    internal MemberSignInsResource(WidarCore core) : base(core) { }

    /// <summary>List how members sign in: <c>GET /v1/members/sign_ins</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("member_sign_ins.list", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>members</c> operations.</summary>
public sealed class MembersResource : Resource
{
    internal MembersResource(WidarCore core) : base(core) { }

    /// <summary>Get a member listing: <c>GET /v1/public/members/{slug}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string slug, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("members.get", new string[] { slug }, parameters, options, cancellationToken);

    /// <summary>List the member directory: <c>GET /v1/public/members</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("members.list", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>overview</c> operations.</summary>
public sealed class OverviewResource : Resource
{
    internal OverviewResource(WidarCore core) : base(core) { }

    /// <summary>Read the overview: <c>GET /v1/overview</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("overview.get", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>partner_brand</c> operations.</summary>
public sealed class PartnerBrandResource : Resource
{
    internal PartnerBrandResource(WidarCore core) : base(core) { }

    /// <summary>Read your brand and contract: <c>GET /v1/partner/brand</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("partner_brand.get", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Set your brand: <c>PATCH /v1/partner/brand</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("partner_brand.update", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>partner_revenue_share</c> operations.</summary>
public sealed class PartnerRevenueShareResource : Resource
{
    internal PartnerRevenueShareResource(WidarCore core) : base(core) { }

    /// <summary>Read your revenue share: <c>GET /v1/partner/revenue_share</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("partner_revenue_share.get", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Download a statement: <c>GET /v1/partner/revenue_share/{period}/statement</c>, parameters in the query.</summary>
    public Task<WidarResponse> StatementAsync(string period, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("partner_revenue_share.statement", new string[] { period }, parameters, options, cancellationToken);
}

/// <summary>The <c>partner_workspaces</c> operations.</summary>
public sealed class PartnerWorkspacesResource : Resource
{
    internal PartnerWorkspacesResource(WidarCore core) : base(core) { }

    /// <summary>Add an end customer: <c>POST /v1/partner/workspaces</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("partner_workspaces.create", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Read an end customer: <c>GET /v1/partner/workspaces/{workspace_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string workspaceId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("partner_workspaces.get", new string[] { workspaceId }, parameters, options, cancellationToken);

    /// <summary>List your end customers: <c>GET /v1/partner/workspaces</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("partner_workspaces.list", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Resume an end customer: <c>POST /v1/partner/workspaces/{workspace_id}/resume</c>, parameters in the body.</summary>
    public Task<WidarResponse> ResumeAsync(string workspaceId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("partner_workspaces.resume", new string[] { workspaceId }, parameters, options, cancellationToken);

    /// <summary>Suspend an end customer: <c>POST /v1/partner/workspaces/{workspace_id}/suspend</c>, parameters in the body.</summary>
    public Task<WidarResponse> SuspendAsync(string workspaceId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("partner_workspaces.suspend", new string[] { workspaceId }, parameters, options, cancellationToken);
}

/// <summary>The <c>plan</c> operations.</summary>
public sealed class PlanResource : Resource
{
    internal PlanResource(WidarCore core) : base(core) { }

    /// <summary>Change the plan: <c>POST /v1/billing/plan</c>, parameters in the body.</summary>
    public Task<WidarResponse> ChangeAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("plan.change", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Preview a plan change: <c>GET /v1/billing/plan/preview</c>, parameters in the query.</summary>
    public Task<WidarResponse> PreviewAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("plan.preview", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>plans</c> operations.</summary>
public sealed class PlansResource : Resource
{
    internal PlansResource(WidarCore core) : base(core) { }

    /// <summary>List the plans and prices: <c>GET /v1/plans</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("plans.list", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>plugin_keys</c> operations.</summary>
public sealed class PluginKeysResource : Resource
{
    internal PluginKeysResource(WidarCore core) : base(core) { }

    /// <summary>Create a plugin key: <c>POST /v1/plugin_keys</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("plugin_keys.create", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>List plugin keys: <c>GET /v1/plugin_keys</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("plugin_keys.list", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Revoke a plugin key: <c>POST /v1/plugin_keys/{plugin_key_id}/revoke</c>, parameters in the body.</summary>
    public Task<WidarResponse> RevokeAsync(string pluginKeyId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("plugin_keys.revoke", new string[] { pluginKeyId }, parameters, options, cancellationToken);

    /// <summary>Roll a plugin key: <c>POST /v1/plugin_keys/{plugin_key_id}/roll</c>, parameters in the body.</summary>
    public Task<WidarResponse> RollAsync(string pluginKeyId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("plugin_keys.roll", new string[] { pluginKeyId }, parameters, options, cancellationToken);
}

/// <summary>The <c>policies</c> operations.</summary>
public sealed class PoliciesResource : Resource
{
    internal PoliciesResource(WidarCore core) : base(core) { }

    /// <summary>Compare two policy versions: <c>GET /v1/systems/{system}/policies/compare</c>, parameters in the query.</summary>
    public Task<WidarResponse> CompareAsync(string system, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("policies.compare", new string[] { system }, parameters, options, cancellationToken);

    /// <summary>Draft a policy: <c>POST /v1/systems/{system}/policies</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(string system, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("policies.create", new string[] { system }, parameters, options, cancellationToken);

    /// <summary>Discard a policy draft: <c>DELETE /v1/policies/{policy_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> DiscardAsync(string policyId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("policies.discard", new string[] { policyId }, parameters, options, cancellationToken);

    /// <summary>Get a policy version: <c>GET /v1/policies/{policie_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string policieId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("policies.get", new string[] { policieId }, parameters, options, cancellationToken);

    /// <summary>List a system's policies: <c>GET /v1/systems/{system}/policies</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(string system, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("policies.list", new string[] { system }, parameters, options, cancellationToken);

    /// <summary>Publish a policy: <c>POST /v1/policies/{policy_id}/publish</c>, parameters in the body.</summary>
    public Task<WidarResponse> PublishAsync(string policyId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("policies.publish", new string[] { policyId }, parameters, options, cancellationToken);

    /// <summary>Edit a policy draft: <c>PATCH /v1/policies/{policy_id}</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(string policyId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("policies.update", new string[] { policyId }, parameters, options, cancellationToken);
}

/// <summary>The <c>public_verifications</c> operations.</summary>
public sealed class PublicVerificationsResource : Resource
{
    internal PublicVerificationsResource(WidarCore core) : base(core) { }

    /// <summary>Check a file: <c>POST /v1/public/verifications</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("public_verifications.create", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Report a wrong result: <c>POST /v1/public/verifications/{verification_id}/feedback</c>, parameters in the body.</summary>
    public Task<WidarResponse> FeedbackAsync(string verificationId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("public_verifications.feedback", new string[] { verificationId }, parameters, options, cancellationToken);

    /// <summary>Get a signed result: <c>GET /v1/public/verifications/{verification_id}/result</c>, parameters in the query.</summary>
    public Task<WidarResponse> ResultAsync(string verificationId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("public_verifications.result", new string[] { verificationId }, parameters, options, cancellationToken);
}

/// <summary>The <c>public_verify_pages</c> operations.</summary>
public sealed class PublicVerifyPagesResource : Resource
{
    internal PublicVerifyPagesResource(WidarCore core) : base(core) { }

    /// <summary>Read a verify page: <c>GET /v1/public/verify_pages/{slug}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string slug, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("public_verify_pages.get", new string[] { slug }, parameters, options, cancellationToken);
}

/// <summary>The <c>realtime</c> operations.</summary>
public sealed class RealtimeResource : Resource
{
    internal RealtimeResource(WidarCore core) : base(core) { }

    /// <summary>Mint a realtime token: <c>POST /v1/realtime/tokens</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateTokenAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("realtime.create_token", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>receipts</c> operations.</summary>
public sealed class ReceiptsResource : Resource
{
    internal ReceiptsResource(WidarCore core) : base(core) { }

    /// <summary>Download a receipt: <c>GET /v1/receipts/{receipt_id}/file</c>, parameters in the query.</summary>
    public Task<WidarResponse> DownloadAsync(string receiptId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("receipts.download", new string[] { receiptId }, parameters, options, cancellationToken);

    /// <summary>Get a receipt: <c>GET /v1/receipts/{receipt_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string receiptId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("receipts.get", new string[] { receiptId }, parameters, options, cancellationToken);

    /// <summary>List receipts: <c>GET /v1/receipts</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("receipts.list", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>recover</c> operations.</summary>
public sealed class RecoverResource : Resource
{
    internal RecoverResource(WidarCore core) : base(core) { }

    /// <summary>List the soft binding algorithms: <c>GET /c2pa/softbinding/services/supportedAlgorithms</c>, parameters in the query.</summary>
    public Task<WidarResponse> AlgorithmsAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("recover.algorithms", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Recover a credential from a binding: <c>POST /c2pa/softbinding/matches/byBinding</c>, parameters in the body.</summary>
    public Task<WidarResponse> ByBindingAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("recover.by_binding", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Find manifests by a soft binding value: <c>GET /c2pa/softbinding/matches/byBinding</c>, parameters in the query.</summary>
    public Task<WidarResponse> ByBindingQueryAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("recover.by_binding_query", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Recover a credential from a file: <c>POST /c2pa/softbinding/matches/byContent</c>, parameters in the body.</summary>
    public Task<WidarResponse> ByContentAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("recover.by_content", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Get a recovered manifest: <c>GET /c2pa/softbinding/manifests/{manifestId}</c>, parameters in the query.</summary>
    public Task<WidarResponse> ManifestAsync(string manifestId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("recover.manifest", new string[] { manifestId }, parameters, options, cancellationToken);
}

/// <summary>The <c>renewal_agents</c> operations.</summary>
public sealed class RenewalAgentsResource : Resource
{
    internal RenewalAgentsResource(WidarCore core) : base(core) { }

    /// <summary>List renewal daemons: <c>GET /v1/renewal_agents</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("renewal_agents.list", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>route_reports</c> operations.</summary>
public sealed class RouteReportsResource : Resource
{
    internal RouteReportsResource(WidarCore core) : base(core) { }

    /// <summary>Report a route's day: <c>POST /v1/routes/{route_id}/reports</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(string routeId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("route_reports.create", new string[] { routeId }, parameters, options, cancellationToken);
}

/// <summary>The <c>routes</c> operations.</summary>
public sealed class RoutesResource : Resource
{
    internal RoutesResource(WidarCore core) : base(core) { }

    /// <summary>Read a capability record: <c>GET /v1/public/routes/{workspace}</c>, parameters in the query.</summary>
    public Task<WidarResponse> CapabilityRecordAsync(string workspace, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("routes.capability_record", new string[] { workspace }, parameters, options, cancellationToken);

    /// <summary>Add a route: <c>POST /v1/routes</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("routes.create", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Remove a route: <c>DELETE /v1/routes/{route_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> DeleteAsync(string routeId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("routes.delete", new string[] { routeId }, parameters, options, cancellationToken);

    /// <summary>Find eligible routes: <c>GET /v1/routes/eligible</c>, parameters in the query.</summary>
    public Task<WidarResponse> EligibleAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("routes.eligible", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Export routes: <c>GET /v1/routes/export</c>, parameters in the query.</summary>
    public Task<WidarResponse> ExportAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("routes.export", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Get a route: <c>GET /v1/routes/{route_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string routeId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("routes.get", new string[] { routeId }, parameters, options, cancellationToken);

    /// <summary>Import routes: <c>POST /v1/routes/import</c>, parameters in the body.</summary>
    public Task<WidarResponse> ImportAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("routes.import", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>List routes: <c>GET /v1/routes</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("routes.list", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Change a route: <c>PATCH /v1/routes/{route_id}</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(string routeId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("routes.update", new string[] { routeId }, parameters, options, cancellationToken);

    /// <summary>Verify a route: <c>POST /v1/routes/{route_id}/verify</c>, parameters in the body.</summary>
    public Task<WidarResponse> VerifyAsync(string routeId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("routes.verify", new string[] { routeId }, parameters, options, cancellationToken);
}

/// <summary>The <c>sales_meetings</c> operations.</summary>
public sealed class SalesMeetingsResource : Resource
{
    internal SalesMeetingsResource(WidarCore core) : base(core) { }

    /// <summary>List meetings with sales: <c>GET /v1/sales_meetings</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("sales_meetings.list", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>List times to meet sales: <c>GET /v1/sales_meetings/slots</c>, parameters in the query.</summary>
    public Task<WidarResponse> SlotsAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("sales_meetings.slots", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>search</c> operations.</summary>
public sealed class SearchResource : Resource
{
    internal SearchResource(WidarCore core) : base(core) { }

    /// <summary>Search the workspace: <c>GET /v1/search</c>, parameters in the query.</summary>
    public Task<WidarResponse> QueryAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("search.query", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>settings_certificates</c> operations.</summary>
public sealed class SettingsCertificatesResource : Resource
{
    internal SettingsCertificatesResource(WidarCore core) : base(core) { }

    /// <summary>Read the certificate settings: <c>GET /v1/settings/certificates</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("settings_certificates.get", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Change the certificate settings: <c>PATCH /v1/settings/certificates</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("settings_certificates.update", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>settings_classify</c> operations.</summary>
public sealed class SettingsClassifyResource : Resource
{
    internal SettingsClassifyResource(WidarCore core) : base(core) { }

    /// <summary>Read the classifier defaults: <c>GET /v1/settings/classify</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("settings_classify.get", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Change the classifier defaults: <c>PATCH /v1/settings/classify</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("settings_classify.update", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>settings_data</c> operations.</summary>
public sealed class SettingsDataResource : Resource
{
    internal SettingsDataResource(WidarCore core) : base(core) { }

    /// <summary>Read the data settings: <c>GET /v1/settings/data</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("settings_data.get", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>settings_disclose</c> operations.</summary>
public sealed class SettingsDiscloseResource : Resource
{
    internal SettingsDiscloseResource(WidarCore core) : base(core) { }

    /// <summary>Read the disclosure defaults: <c>GET /v1/settings/disclose</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("settings_disclose.get", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Change the disclosure defaults: <c>PATCH /v1/settings/disclose</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("settings_disclose.update", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>settings_documents</c> operations.</summary>
public sealed class SettingsDocumentsResource : Resource
{
    internal SettingsDocumentsResource(WidarCore core) : base(core) { }

    /// <summary>Read the document signing settings: <c>GET /v1/settings/documents</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("settings_documents.get", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Change the document signing settings: <c>PATCH /v1/settings/documents</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("settings_documents.update", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>settings_general</c> operations.</summary>
public sealed class SettingsGeneralResource : Resource
{
    internal SettingsGeneralResource(WidarCore core) : base(core) { }

    /// <summary>Read the general settings: <c>GET /v1/settings/general</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("settings_general.get", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>settings_marking</c> operations.</summary>
public sealed class SettingsMarkingResource : Resource
{
    internal SettingsMarkingResource(WidarCore core) : base(core) { }

    /// <summary>Read the marking defaults: <c>GET /v1/settings/marking</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("settings_marking.get", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Change the marking defaults: <c>PATCH /v1/settings/marking</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("settings_marking.update", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>settings_notifications</c> operations.</summary>
public sealed class SettingsNotificationsResource : Resource
{
    internal SettingsNotificationsResource(WidarCore core) : base(core) { }

    /// <summary>Read the notice defaults: <c>GET /v1/settings/notifications</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("settings_notifications.get", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Change a notice default: <c>PATCH /v1/settings/notifications</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("settings_notifications.update", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>settings_security</c> operations.</summary>
public sealed class SettingsSecurityResource : Resource
{
    internal SettingsSecurityResource(WidarCore core) : base(core) { }

    /// <summary>Read the sign-in settings: <c>GET /v1/settings/security</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("settings_security.get", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Test single sign-on: <c>POST /v1/settings/security/test</c>, parameters in the body.</summary>
    public Task<WidarResponse> TestAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("settings_security.test", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Change the sign-in settings: <c>PATCH /v1/settings/security</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("settings_security.update", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>settings_uses</c> operations.</summary>
public sealed class SettingsUsesResource : Resource
{
    internal SettingsUsesResource(WidarCore core) : base(core) { }

    /// <summary>Read the workspace's uses: <c>GET /v1/settings/uses</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("settings_uses.get", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Change the workspace's uses: <c>PATCH /v1/settings/uses</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("settings_uses.update", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>settings_verify_pages</c> operations.</summary>
public sealed class SettingsVerifyPagesResource : Resource
{
    internal SettingsVerifyPagesResource(WidarCore core) : base(core) { }

    /// <summary>Read the verify page defaults: <c>GET /v1/settings/verify_pages</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("settings_verify_pages.get", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Change the verify page defaults: <c>PATCH /v1/settings/verify_pages</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("settings_verify_pages.update", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>setup</c> operations.</summary>
public sealed class SetupResource : Resource
{
    internal SetupResource(WidarCore core) : base(core) { }

    /// <summary>Answer a setup step: <c>PATCH /v1/setup</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("setup.update", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>setup_steps</c> operations.</summary>
public sealed class SetupStepsResource : Resource
{
    internal SetupStepsResource(WidarCore core) : base(core) { }

    /// <summary>Dismiss a setup step: <c>POST /v1/overview/setup/{step}/dismiss</c>, parameters in the body.</summary>
    public Task<WidarResponse> DismissAsync(string step, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("setup_steps.dismiss", new string[] { step }, parameters, options, cancellationToken);

    /// <summary>Bring back a setup step: <c>POST /v1/overview/setup/{step}/restore</c>, parameters in the body.</summary>
    public Task<WidarResponse> RestoreAsync(string step, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("setup_steps.restore", new string[] { step }, parameters, options, cancellationToken);
}

/// <summary>The <c>shared_results</c> operations.</summary>
public sealed class SharedResultsResource : Resource
{
    internal SharedResultsResource(WidarCore core) : base(core) { }

    /// <summary>Read a shared result: <c>GET /v1/public/shared_results/{slug}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string slug, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("shared_results.get", new string[] { slug }, parameters, options, cancellationToken);
}

/// <summary>The <c>signatures</c> operations.</summary>
public sealed class SignaturesResource : Resource
{
    internal SignaturesResource(WidarCore core) : base(core) { }

    /// <summary>Sign a digest: <c>POST /v1/signatures</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("signatures.create", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>signed_documents</c> operations.</summary>
public sealed class SignedDocumentsResource : Resource
{
    internal SignedDocumentsResource(WidarCore core) : base(core) { }

    /// <summary>Read a signed document: <c>GET /v1/signed_documents/{signed_document_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string signedDocumentId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("signed_documents.get", new string[] { signedDocumentId }, parameters, options, cancellationToken);
}

/// <summary>The <c>signing_log</c> operations.</summary>
public sealed class SigningLogResource : Resource
{
    internal SigningLogResource(WidarCore core) : base(core) { }

    /// <summary>Export the signing log: <c>GET /v1/signing_log/export</c>, parameters in the query.</summary>
    public Task<WidarResponse> ExportAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("signing_log.export", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Read the signing log: <c>GET /v1/signing_log</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("signing_log.list", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>signups</c> operations.</summary>
public sealed class SignupsResource : Resource
{
    internal SignupsResource(WidarCore core) : base(core) { }

    /// <summary>Sign up: <c>POST /v1/signups</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("signups.create", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Verify a sign-up: <c>POST /v1/signups/{signup_id}/verify</c>, parameters in the body.</summary>
    public Task<WidarResponse> VerifyAsync(string signupId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("signups.verify", new string[] { signupId }, parameters, options, cancellationToken);
}

/// <summary>The <c>sso</c> operations.</summary>
public sealed class SsoResource : Resource
{
    internal SsoResource(WidarCore core) : base(core) { }

    /// <summary>Find how an email signs in: <c>GET /v1/sso/discover</c>, parameters in the query.</summary>
    public Task<WidarResponse> DiscoverAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("sso.discover", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Sign in with single sign-on: <c>POST /v1/sso/start</c>, parameters in the body.</summary>
    public Task<WidarResponse> StartAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("sso.start", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>sso_sign_ins</c> operations.</summary>
public sealed class SsoSignInsResource : Resource
{
    internal SsoSignInsResource(WidarCore core) : base(core) { }

    /// <summary>List single sign-on attempts: <c>GET /v1/settings/security/sign_ins</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("sso_sign_ins.list", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>support_tickets</c> operations.</summary>
public sealed class SupportTicketsResource : Resource
{
    internal SupportTicketsResource(WidarCore core) : base(core) { }

    /// <summary>Open a support ticket: <c>POST /v1/support/tickets</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("support_tickets.create", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>List your support tickets: <c>GET /v1/support/tickets</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("support_tickets.list", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>systems</c> operations.</summary>
public sealed class SystemsResource : Resource
{
    internal SystemsResource(WidarCore core) : base(core) { }

    /// <summary>Create a system: <c>POST /v1/systems</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("systems.create", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Get a system: <c>GET /v1/systems/{system_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string systemId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("systems.get", new string[] { systemId }, parameters, options, cancellationToken);

    /// <summary>List systems: <c>GET /v1/systems</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("systems.list", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Retire a system: <c>POST /v1/systems/{system_id}/retire</c>, parameters in the body.</summary>
    public Task<WidarResponse> RetireAsync(string systemId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("systems.retire", new string[] { systemId }, parameters, options, cancellationToken);

    /// <summary>Submit a system for validation: <c>POST /v1/systems/{system_id}/submit_validation</c>, parameters in the body.</summary>
    public Task<WidarResponse> SubmitValidationAsync(string systemId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("systems.submit_validation", new string[] { systemId }, parameters, options, cancellationToken);

    /// <summary>Change a system: <c>PATCH /v1/systems/{system_id}</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(string systemId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("systems.update", new string[] { systemId }, parameters, options, cancellationToken);
}

/// <summary>The <c>test_runs</c> operations.</summary>
public sealed class TestRunsResource : Resource
{
    internal TestRunsResource(WidarCore core) : base(core) { }

    /// <summary>Start a test run: <c>POST /v1/systems/{system}/test_runs</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(string system, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("test_runs.create", new string[] { system }, parameters, options, cancellationToken);

    /// <summary>Get a test run: <c>GET /v1/test_runs/{test_run_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string testRunId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("test_runs.get", new string[] { testRunId }, parameters, options, cancellationToken);

    /// <summary>List test runs: <c>GET /v1/systems/{system}/test_runs</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(string system, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("test_runs.list", new string[] { system }, parameters, options, cancellationToken);
}

/// <summary>The <c>test_triggers</c> operations.</summary>
public sealed class TestTriggersResource : Resource
{
    internal TestTriggersResource(WidarCore core) : base(core) { }

    /// <summary>Trigger a sample event: <c>POST /v1/test_triggers</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("test_triggers.create", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>timestamp_authority</c> operations.</summary>
public sealed class TimestampAuthorityResource : Resource
{
    internal TimestampAuthorityResource(WidarCore core) : base(core) { }

    /// <summary>Read the timestamp endpoint: <c>GET /v1/timestamp_authority</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("timestamp_authority.get", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>timestamps</c> operations.</summary>
public sealed class TimestampsResource : Resource
{
    internal TimestampsResource(WidarCore core) : base(core) { }

    /// <summary>Timestamp a hash: a classical token, a post-quantum one, or both: <c>POST /v1/timestamps</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("timestamps.create", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Get a timestamp: <c>GET /v1/timestamps/{timestamp_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string timestampId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("timestamps.get", new string[] { timestampId }, parameters, options, cancellationToken);

    /// <summary>List timestamps: <c>GET /v1/timestamps</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("timestamps.list", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Download a timestamp token: <c>GET /v1/timestamps/{timestamp_id}/token</c>, parameters in the query.</summary>
    public Task<WidarResponse> TokenAsync(string timestampId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("timestamps.token", new string[] { timestampId }, parameters, options, cancellationToken);

    /// <summary>Verify a timestamp token against widar's roots: <c>POST /v1/timestamps/verify</c>, parameters in the body.</summary>
    public Task<WidarResponse> VerifyAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("timestamps.verify", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>trust_page</c> operations.</summary>
public sealed class TrustPageResource : Resource
{
    internal TrustPageResource(WidarCore core) : base(core) { }

    /// <summary>Read the trust page: <c>GET /v1/trust_page</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("trust_page.get", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Publish the trust page: <c>POST /v1/trust_page/publish</c>, parameters in the body.</summary>
    public Task<WidarResponse> PublishAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("trust_page.publish", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Unpublish the trust page: <c>POST /v1/trust_page/unpublish</c>, parameters in the body.</summary>
    public Task<WidarResponse> UnpublishAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("trust_page.unpublish", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Change the trust page: <c>PATCH /v1/trust_page</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("trust_page.update", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>trust_pages</c> operations.</summary>
public sealed class TrustPagesResource : Resource
{
    internal TrustPagesResource(WidarCore core) : base(core) { }

    /// <summary>Read a trust page: <c>GET /v1/public/trust_pages/{slug}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string slug, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("trust_pages.get", new string[] { slug }, parameters, options, cancellationToken);
}

/// <summary>The <c>tsa_certificates</c> operations.</summary>
public sealed class TsaCertificatesResource : Resource
{
    internal TsaCertificatesResource(WidarCore core) : base(core) { }

    /// <summary>List the TSA certificates: <c>GET /v1/tsa_certificates</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("tsa_certificates.list", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>tsa_credentials</c> operations.</summary>
public sealed class TsaCredentialsResource : Resource
{
    internal TsaCredentialsResource(WidarCore core) : base(core) { }

    /// <summary>Create a TSA credential: <c>POST /v1/tsa_credentials</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("tsa_credentials.create", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>List TSA credentials: <c>GET /v1/tsa_credentials</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("tsa_credentials.list", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Revoke a TSA credential: <c>POST /v1/tsa_credentials/{tsa_credential_id}/revoke</c>, parameters in the body.</summary>
    public Task<WidarResponse> RevokeAsync(string tsaCredentialId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("tsa_credentials.revoke", new string[] { tsaCredentialId }, parameters, options, cancellationToken);
}

/// <summary>The <c>upgrade_requests</c> operations.</summary>
public sealed class UpgradeRequestsResource : Resource
{
    internal UpgradeRequestsResource(WidarCore core) : base(core) { }

    /// <summary>List upgrade requests: <c>GET /v1/upgrade_requests</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("upgrade_requests.list", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>uploads</c> operations.</summary>
public sealed class UploadsResource : Resource
{
    internal UploadsResource(WidarCore core) : base(core) { }

    /// <summary>Upload files: <c>POST /v1/uploads</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("uploads.create", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Read an upload: <c>GET /v1/uploads/{upload_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string uploadId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("uploads.get", new string[] { uploadId }, parameters, options, cancellationToken);
}

/// <summary>The <c>usage</c> operations.</summary>
public sealed class UsageResource : Resource
{
    internal UsageResource(WidarCore core) : base(core) { }

    /// <summary>Read usage: <c>GET /v1/usage</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("usage.get", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>verifications</c> operations.</summary>
public sealed class VerificationsResource : Resource
{
    internal VerificationsResource(WidarCore core) : base(core) { }

    /// <summary>Verify a file: <c>POST /v1/verifications</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("verifications.create", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Export verifications: <c>GET /v1/verifications/export</c>, parameters in the query.</summary>
    public Task<WidarResponse> ExportAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("verifications.export", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Get a verification: <c>GET /v1/verifications/{verification_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string verificationId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("verifications.get", new string[] { verificationId }, parameters, options, cancellationToken);

    /// <summary>List verifications: <c>GET /v1/verifications</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("verifications.list", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Get the signed result: <c>GET /v1/verifications/{verification_id}/result</c>, parameters in the query.</summary>
    public Task<WidarResponse> ResultAsync(string verificationId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("verifications.result", new string[] { verificationId }, parameters, options, cancellationToken);

    /// <summary>Share a result: <c>POST /v1/verifications/{verification_id}/share</c>, parameters in the body.</summary>
    public Task<WidarResponse> ShareAsync(string verificationId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("verifications.share", new string[] { verificationId }, parameters, options, cancellationToken);

    /// <summary>Stop sharing a verification's result: <c>DELETE /v1/verifications/{verification_id}/share</c>, parameters in the query.</summary>
    public Task<WidarResponse> UnshareAsync(string verificationId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("verifications.unshare", new string[] { verificationId }, parameters, options, cancellationToken);

    /// <summary>Change a verification's notes: <c>PATCH /v1/verifications/{verification_id}</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(string verificationId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("verifications.update", new string[] { verificationId }, parameters, options, cancellationToken);
}

/// <summary>The <c>verify_page_feedback</c> operations.</summary>
public sealed class VerifyPageFeedbackResource : Resource
{
    internal VerifyPageFeedbackResource(WidarCore core) : base(core) { }

    /// <summary>List reports of a wrong result: <c>GET /v1/verify_pages/{verify_page_id}/feedback</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(string verifyPageId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("verify_page_feedback.list", new string[] { verifyPageId }, parameters, options, cancellationToken);

    /// <summary>Mark a report reviewed: <c>POST /v1/verify_pages/{verify_page_id}/feedback/{feedback_id}/review</c>, parameters in the body.</summary>
    public Task<WidarResponse> ReviewAsync(string verifyPageId, string feedbackId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("verify_page_feedback.review", new string[] { verifyPageId, feedbackId }, parameters, options, cancellationToken);
}

/// <summary>The <c>verify_pages</c> operations.</summary>
public sealed class VerifyPagesResource : Resource
{
    internal VerifyPagesResource(WidarCore core) : base(core) { }

    /// <summary>Check against a verify page: <c>POST /v1/public/verify_pages/{slug}/verifications</c>, parameters in the body.</summary>
    public Task<WidarResponse> CheckAsync(string slug, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("verify_pages.check", new string[] { slug }, parameters, options, cancellationToken);

    /// <summary>Create a system's verify page: <c>POST /v1/verify_pages</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("verify_pages.create", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Get a verify page: <c>GET /v1/verify_pages/{verify_page_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string verifyPageId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("verify_pages.get", new string[] { verifyPageId }, parameters, options, cancellationToken);

    /// <summary>List verify pages: <c>GET /v1/verify_pages</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("verify_pages.list", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Publish a verify page: <c>POST /v1/verify_pages/{verify_page_id}/publish</c>, parameters in the body.</summary>
    public Task<WidarResponse> PublishAsync(string verifyPageId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("verify_pages.publish", new string[] { verifyPageId }, parameters, options, cancellationToken);

    /// <summary>Unpublish a verify page: <c>POST /v1/verify_pages/{verify_page_id}/unpublish</c>, parameters in the body.</summary>
    public Task<WidarResponse> UnpublishAsync(string verifyPageId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("verify_pages.unpublish", new string[] { verifyPageId }, parameters, options, cancellationToken);

    /// <summary>Change a verify page: <c>PATCH /v1/verify_pages/{verify_page_id}</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(string verifyPageId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("verify_pages.update", new string[] { verifyPageId }, parameters, options, cancellationToken);
}

/// <summary>The <c>watermark_keys</c> operations.</summary>
public sealed class WatermarkKeysResource : Resource
{
    internal WatermarkKeysResource(WidarCore core) : base(core) { }

    /// <summary>Get a watermark key: <c>GET /v1/watermark_keys/{watermark_key_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string watermarkKeyId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("watermark_keys.get", new string[] { watermarkKeyId }, parameters, options, cancellationToken);

    /// <summary>Import a key for attribution: <c>POST /v1/watermark_keys/import</c>, parameters in the body.</summary>
    public Task<WidarResponse> ImportAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("watermark_keys.import", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Move a registered key to attribution: <c>POST /v1/watermark_keys/{watermark_key_id}/import</c>, parameters in the body.</summary>
    public Task<WidarResponse> ImportRegisteredAsync(string watermarkKeyId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("watermark_keys.import_registered", new string[] { watermarkKeyId }, parameters, options, cancellationToken);

    /// <summary>List a system's watermark keys: <c>GET /v1/systems/{system}/watermark_keys</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(string system, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("watermark_keys.list", new string[] { system }, parameters, options, cancellationToken);

    /// <summary>List registered and imported keys: <c>GET /v1/watermark_keys</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListImportedAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("watermark_keys.list_imported", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Register a key for detection: <c>POST /v1/watermark_keys/register</c>, parameters in the body.</summary>
    public Task<WidarResponse> RegisterAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("watermark_keys.register", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Reply to staff: <c>POST /v1/watermark_keys/{watermark_key_id}/messages</c>, parameters in the body.</summary>
    public Task<WidarResponse> ReplyAsync(string watermarkKeyId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("watermark_keys.reply", new string[] { watermarkKeyId }, parameters, options, cancellationToken);

    /// <summary>Rotate a watermark key: <c>POST /v1/watermark_keys/{watermark_key_id}/rotate</c>, parameters in the body.</summary>
    public Task<WidarResponse> RotateAsync(string watermarkKeyId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("watermark_keys.rotate", new string[] { watermarkKeyId }, parameters, options, cancellationToken);

    /// <summary>Send the wrapped key: <c>POST /v1/watermark_keys/{watermark_key_id}/material</c>, parameters in the body.</summary>
    public Task<WidarResponse> SendMaterialAsync(string watermarkKeyId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("watermark_keys.send_material", new string[] { watermarkKeyId }, parameters, options, cancellationToken);

    /// <summary>Withdraw a key: <c>POST /v1/watermark_keys/{watermark_key_id}/withdraw</c>, parameters in the body.</summary>
    public Task<WidarResponse> WithdrawAsync(string watermarkKeyId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("watermark_keys.withdraw", new string[] { watermarkKeyId }, parameters, options, cancellationToken);
}

/// <summary>The <c>webhook_deliveries</c> operations.</summary>
public sealed class WebhookDeliveriesResource : Resource
{
    internal WebhookDeliveriesResource(WidarCore core) : base(core) { }

    /// <summary>Get a webhook delivery: <c>GET /v1/webhook_deliveries/{delivery_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string deliveryId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("webhook_deliveries.get", new string[] { deliveryId }, parameters, options, cancellationToken);

    /// <summary>List webhook deliveries: <c>GET /v1/webhook_deliveries</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("webhook_deliveries.list", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Resend a delivery: <c>POST /v1/webhook_deliveries/{delivery_id}/resend</c>, parameters in the body.</summary>
    public Task<WidarResponse> ResendAsync(string deliveryId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("webhook_deliveries.resend", new string[] { deliveryId }, parameters, options, cancellationToken);
}

/// <summary>The <c>webhook_inbox</c> operations.</summary>
public sealed class WebhookInboxResource : Resource
{
    internal WebhookInboxResource(WidarCore core) : base(core) { }

    /// <summary>Clear the webhook inbox: <c>DELETE /v1/webhook_inbox/requests</c>, parameters in the query.</summary>
    public Task<WidarResponse> ClearAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("webhook_inbox.clear", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Read the webhook inbox: <c>GET /v1/webhook_inbox</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("webhook_inbox.get", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>webhooks</c> operations.</summary>
public sealed class WebhooksResource : Resource
{
    internal WebhooksResource(WidarCore core) : base(core) { }

    /// <summary>Create a webhook endpoint: <c>POST /v1/webhook_endpoints</c>, parameters in the body.</summary>
    public Task<WidarResponse> CreateAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("webhooks.create", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Delete a webhook endpoint: <c>DELETE /v1/webhook_endpoints/{endpoint_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> DeleteAsync(string endpointId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("webhooks.delete", new string[] { endpointId }, parameters, options, cancellationToken);

    /// <summary>Get a webhook endpoint: <c>GET /v1/webhook_endpoints/{endpoint_id}</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(string endpointId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("webhooks.get", new string[] { endpointId }, parameters, options, cancellationToken);

    /// <summary>Read webhook health: <c>GET /v1/webhook_endpoints/health</c>, parameters in the query.</summary>
    public Task<WidarResponse> HealthAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("webhooks.health", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>List webhook endpoints: <c>GET /v1/webhook_endpoints</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("webhooks.list", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Read the webhook public key: <c>GET /v1/webhooks/public_key</c>, parameters in the query.</summary>
    public Task<WidarResponse> PublicKeyAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("webhooks.public_key", new string[] {  }, parameters, options, cancellationToken);

    /// <summary>Resend missed deliveries: <c>POST /v1/webhook_endpoints/{endpoint_id}/recover</c>, parameters in the body.</summary>
    public Task<WidarResponse> RecoverAsync(string endpointId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("webhooks.recover", new string[] { endpointId }, parameters, options, cancellationToken);

    /// <summary>Roll a webhook secret: <c>POST /v1/webhook_endpoints/{endpoint_id}/roll_secret</c>, parameters in the body.</summary>
    public Task<WidarResponse> RollSecretAsync(string endpointId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("webhooks.roll_secret", new string[] { endpointId }, parameters, options, cancellationToken);

    /// <summary>Send a test event: <c>POST /v1/webhook_endpoints/{endpoint_id}/test</c>, parameters in the body.</summary>
    public Task<WidarResponse> TestAsync(string endpointId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("webhooks.test", new string[] { endpointId }, parameters, options, cancellationToken);

    /// <summary>Change a webhook endpoint: <c>PATCH /v1/webhook_endpoints/{endpoint_id}</c>, parameters in the body.</summary>
    public Task<WidarResponse> UpdateAsync(string endpointId, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("webhooks.update", new string[] { endpointId }, parameters, options, cancellationToken);
}

/// <summary>The <c>workspace</c> operations.</summary>
public sealed class WorkspaceResource : Resource
{
    internal WorkspaceResource(WidarCore core) : base(core) { }

    /// <summary>Read the workspace: <c>GET /v1/workspace</c>, parameters in the query.</summary>
    public Task<WidarResponse> GetAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("workspace.get", new string[] {  }, parameters, options, cancellationToken);
}

/// <summary>The <c>workspace_members</c> operations.</summary>
public sealed class WorkspaceMembersResource : Resource
{
    internal WorkspaceMembersResource(WidarCore core) : base(core) { }

    /// <summary>List the members: <c>GET /v1/members</c>, parameters in the query.</summary>
    public Task<WidarResponse> ListAsync(IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => CallAsync("workspace_members.list", new string[] {  }, parameters, options, cancellationToken);
}
