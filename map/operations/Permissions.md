<!-- Generated file — do not edit; regenerated with the SDK. -->

# Permissions — operations

Accessor: `client.Permissions` · Source: `src/Workfront/Api/Permissions.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAccessRequest

- **Signature**: `CreateAccessRequest(CreateAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceType`, `ResourceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, CreateAccessRequestError>> CreateAccessRequestAsResult(CreateAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAccessRequestError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAccessRequest` | `src/Workfront/Requests/Permissions/CreateAccessRequest.cs` |
| `CreateAccessRequestDto` | `src/Workfront/Models/CreateAccessRequestDto.cs` |
| `CreateAccessRequestError` | `src/Workfront/Errors/CreateAccessRequestError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### DeleteAccessRequests

- **Signature**: `DeleteAccessRequests(DeleteAccessRequestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceType`, `ResourceId`, `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteAccessRequestsError>> DeleteAccessRequestsAsResult(DeleteAccessRequestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAccessRequestsError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAccessRequestsRequest` | `src/Workfront/Requests/Permissions/DeleteAccessRequestsRequest.cs` |
| `DeleteAccessRequestsDto` | `src/Workfront/Models/DeleteAccessRequestsDto.cs` |
| `DeleteAccessRequestsError` | `src/Workfront/Errors/DeleteAccessRequestsError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### GetAccessRequests

- **Signature**: `GetAccessRequests(GetAccessRequestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceType`, `ResourceId`
- **Returns**: `IReadOnlyList<AccessRequestDto>`
- **Result**: `Task<ApiResult<IReadOnlyList<AccessRequestDto>, GetAccessRequestsError>> GetAccessRequestsAsResult(GetAccessRequestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAccessRequestsError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccessRequestsRequest` | `src/Workfront/Requests/Permissions/GetAccessRequestsRequest.cs` |
| `AccessRequestDto` | `src/Workfront/Models/AccessRequestDto.cs` |
| `GetAccessRequestsError` | `src/Workfront/Errors/GetAccessRequestsError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### GetInheritance

- **Signature**: `GetInheritance(GetInheritanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceType`, `ResourceId`
- **Returns**: `InheritanceDto`
- **Result**: `Task<ApiResult<InheritanceDto, GetInheritanceError>> GetInheritanceAsResult(GetInheritanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetInheritanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetInheritanceRequest` | `src/Workfront/Requests/Permissions/GetInheritanceRequest.cs` |
| `InheritanceDto` | `src/Workfront/Models/InheritanceDto.cs` |
| `GetInheritanceError` | `src/Workfront/Errors/GetInheritanceError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### GetMembers

- **Signature**: `GetMembers(GetMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceType`, `ResourceId`
- **Returns**: `IReadOnlyList<MemberPermissionDto>`
- **Result**: `Task<ApiResult<IReadOnlyList<MemberPermissionDto>, GetMembersError>> GetMembersAsResult(GetMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMembersRequest` | `src/Workfront/Requests/Permissions/GetMembersRequest.cs` |
| `MemberPermissionDto` | `src/Workfront/Models/MemberPermissionDto.cs` |
| `GetMembersError` | `src/Workfront/Errors/GetMembersError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### GetMyPermissions

- **Signature**: `GetMyPermissions(GetMyPermissionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceType`, `ResourceId`
- **Returns**: `PermissionDto`
- **Result**: `Task<ApiResult<PermissionDto, GetMyPermissionsError>> GetMyPermissionsAsResult(GetMyPermissionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMyPermissionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMyPermissionsRequest` | `src/Workfront/Requests/Permissions/GetMyPermissionsRequest.cs` |
| `PermissionDto` | `src/Workfront/Models/PermissionDto.cs` |
| `GetMyPermissionsError` | `src/Workfront/Errors/GetMyPermissionsError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### UpdateMembers

- **Signature**: `UpdateMembers(UpdateMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceType`, `ResourceId`, `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateMembersError>> UpdateMembersAsResult(UpdateMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMembersRequest` | `src/Workfront/Requests/Permissions/UpdateMembersRequest.cs` |
| `UpdateMembersRequestDto` | `src/Workfront/Models/UpdateMembersRequestDto.cs` |
| `UpdateMembersError` | `src/Workfront/Errors/UpdateMembersError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

