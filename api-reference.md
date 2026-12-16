# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [WorkfrontClient](src/Workfront/WorkfrontClient.cs)

## Fields

> Source: [Fields](src/Workfront/Api/Fields.cs)

<details>
<summary><code>Task&lt;FieldDto&gt; CreateField(CreateFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new field in a record type. Subject to limits: max 500 fields per record type, max 20 long-text fields, max 20 formula fields, max 30 reference fields per record type.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Fields.CreateField(new CreateFieldRequest
    {
        RecordTypeId = "some example string",
        Body = new FieldDto(),
    });
    // TODO: Handle 'response' of type FieldDto
}
catch (ApiException<CreateFieldError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Fields.CreateFieldAsResult(new CreateFieldRequest
{
    RecordTypeId = "some example string",
    Body = new FieldDto(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FieldDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFieldRequest](src/Workfront/Requests/Fields/CreateFieldRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FieldDto](src/Workfront/Models/FieldDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[CreateFieldError](src/Workfront/Errors/CreateFieldError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FieldDto, CreateFieldError&gt;&gt; CreateFieldAsResult(CreateFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteField(DeleteFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a field by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Fields.DeleteField(new DeleteFieldRequest { Id = "some example string" });
}
catch (ApiException<DeleteFieldError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Fields.DeleteFieldAsResult(new DeleteFieldRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFieldRequest](src/Workfront/Requests/Fields/DeleteFieldRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[DeleteFieldError](src/Workfront/Errors/DeleteFieldError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteFieldError&gt;&gt; DeleteFieldAsResult(DeleteFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FieldDto&gt; GetField(GetFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a field by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Fields.GetField(new GetFieldRequest { Id = "some example string" });
    // TODO: Handle 'response' of type FieldDto
}
catch (ApiException<GetFieldError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Fields.GetFieldAsResult(new GetFieldRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FieldDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFieldRequest](src/Workfront/Requests/Fields/GetFieldRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FieldDto](src/Workfront/Models/FieldDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[GetFieldError](src/Workfront/Errors/GetFieldError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FieldDto, GetFieldError&gt;&gt; GetFieldAsResult(GetFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CursorResponseFieldDto&gt; GetFieldsByRecordType(GetFieldsByRecordTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a cursor-paginated list of fields for a specific record type.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Fields.GetFieldsByRecordType(new GetFieldsByRecordTypeRequest
    {
        RecordTypeId = "some example string",
    });
    // TODO: Handle 'response' of type CursorResponseFieldDto
}
catch (ApiException<GetFieldsByRecordTypeError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Fields.GetFieldsByRecordTypeAsResult(new GetFieldsByRecordTypeRequest
{
    RecordTypeId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CursorResponseFieldDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFieldsByRecordTypeRequest](src/Workfront/Requests/Fields/GetFieldsByRecordTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CursorResponseFieldDto](src/Workfront/Models/CursorResponseFieldDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[GetFieldsByRecordTypeError](src/Workfront/Errors/GetFieldsByRecordTypeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CursorResponseFieldDto, GetFieldsByRecordTypeError&gt;&gt; GetFieldsByRecordTypeAsResult(GetFieldsByRecordTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FieldDto&gt; PatchField(PatchFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Partially update a field using PATCH (merge-patch semantics). Only provided fields will be updated; omitted fields remain unchanged.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Fields.PatchField(new PatchFieldRequest
    {
        Id = "some example string",
        Body = new FieldDto(),
    });
    // TODO: Handle 'response' of type FieldDto
}
catch (ApiException<PatchFieldError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Fields.PatchFieldAsResult(new PatchFieldRequest
{
    Id = "some example string",
    Body = new FieldDto(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FieldDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchFieldRequest](src/Workfront/Requests/Fields/PatchFieldRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FieldDto](src/Workfront/Models/FieldDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[PatchFieldError](src/Workfront/Errors/PatchFieldError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FieldDto, PatchFieldError&gt;&gt; PatchFieldAsResult(PatchFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FieldDto&gt; UpdateField(UpdateFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing field using PUT (full replacement). All fields not provided in the request will be set to null.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Fields.UpdateField(new UpdateFieldRequest
    {
        Id = "some example string",
        Body = new FieldDto(),
    });
    // TODO: Handle 'response' of type FieldDto
}
catch (ApiException<UpdateFieldError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Fields.UpdateFieldAsResult(new UpdateFieldRequest
{
    Id = "some example string",
    Body = new FieldDto(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FieldDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateFieldRequest](src/Workfront/Requests/Fields/UpdateFieldRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FieldDto](src/Workfront/Models/FieldDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[UpdateFieldError](src/Workfront/Errors/UpdateFieldError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FieldDto, UpdateFieldError&gt;&gt; UpdateFieldAsResult(UpdateFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Permissions

> Source: [Permissions](src/Workfront/Api/Permissions.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CreateAccessRequest(CreateAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates an access request for the current user on the given resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Permissions.CreateAccessRequest(new CreateAccessRequest
    {
        ResourceType = "some example string",
        ResourceId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CreateAccessRequestError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Permissions.CreateAccessRequestAsResult(new CreateAccessRequest
{
    ResourceType = "some example string",
    ResourceId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAccessRequest](src/Workfront/Requests/Permissions/CreateAccessRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[CreateAccessRequestError](src/Workfront/Errors/CreateAccessRequestError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, CreateAccessRequestError&gt;&gt; CreateAccessRequestAsResult(CreateAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteAccessRequests(DeleteAccessRequestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Dismisses the specified access requests by ID. Requires MANAGE permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Permissions.DeleteAccessRequests(new DeleteAccessRequestsRequest
    {
        ResourceType = "some example string",
        ResourceId = "some example string",
        Body = new DeleteAccessRequestsDto { RequestIds = ["some example string"] },
    });
}
catch (ApiException<DeleteAccessRequestsError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Permissions.DeleteAccessRequestsAsResult(new DeleteAccessRequestsRequest
{
    ResourceType = "some example string",
    ResourceId = "some example string",
    Body = new DeleteAccessRequestsDto { RequestIds = ["some example string"] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAccessRequestsRequest](src/Workfront/Requests/Permissions/DeleteAccessRequestsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[DeleteAccessRequestsError](src/Workfront/Errors/DeleteAccessRequestsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteAccessRequestsError&gt;&gt; DeleteAccessRequestsAsResult(DeleteAccessRequestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;AccessRequestDto&gt;&gt; GetAccessRequests(GetAccessRequestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns all pending access requests for the given resource. Requires MANAGE permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Permissions.GetAccessRequests(new GetAccessRequestsRequest
    {
        ResourceType = "some example string",
        ResourceId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<AccessRequestDto>
}
catch (ApiException<GetAccessRequestsError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Permissions.GetAccessRequestsAsResult(new GetAccessRequestsRequest
{
    ResourceType = "some example string",
    ResourceId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<AccessRequestDto>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccessRequestsRequest](src/Workfront/Requests/Permissions/GetAccessRequestsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[AccessRequestDto](src/Workfront/Models/AccessRequestDto.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[GetAccessRequestsError](src/Workfront/Errors/GetAccessRequestsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;AccessRequestDto&gt;, GetAccessRequestsError&gt;&gt; GetAccessRequestsAsResult(GetAccessRequestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;InheritanceDto&gt; GetInheritance(GetInheritanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns whether workspace members inherit their workspace-level access on the record type. Only valid for record-types.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Permissions.GetInheritance(new GetInheritanceRequest
    {
        ResourceType = "some example string",
        ResourceId = "some example string",
    });
    // TODO: Handle 'response' of type InheritanceDto
}
catch (ApiException<GetInheritanceError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Permissions.GetInheritanceAsResult(new GetInheritanceRequest
{
    ResourceType = "some example string",
    ResourceId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type InheritanceDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetInheritanceRequest](src/Workfront/Requests/Permissions/GetInheritanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InheritanceDto](src/Workfront/Models/InheritanceDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[GetInheritanceError](src/Workfront/Errors/GetInheritanceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;InheritanceDto, GetInheritanceError&gt;&gt; GetInheritanceAsResult(GetInheritanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;MemberPermissionDto&gt;&gt; GetMembers(GetMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all subjects (users, groups, teams) that have an explicit sharing relation on the resource. Requires MANAGE permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Permissions.GetMembers(new GetMembersRequest
    {
        ResourceType = "some example string",
        ResourceId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<MemberPermissionDto>
}
catch (ApiException<GetMembersError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Permissions.GetMembersAsResult(new GetMembersRequest
{
    ResourceType = "some example string",
    ResourceId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<MemberPermissionDto>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMembersRequest](src/Workfront/Requests/Permissions/GetMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[MemberPermissionDto](src/Workfront/Models/MemberPermissionDto.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[GetMembersError](src/Workfront/Errors/GetMembersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;MemberPermissionDto&gt;, GetMembersError&gt;&gt; GetMembersAsResult(GetMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PermissionDto&gt; GetMyPermissions(GetMyPermissionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the current user's effective canView, canEdit, canDelete, and canAdd flags for the given resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Permissions.GetMyPermissions(new GetMyPermissionsRequest
    {
        ResourceType = "some example string",
        ResourceId = "some example string",
    });
    // TODO: Handle 'response' of type PermissionDto
}
catch (ApiException<GetMyPermissionsError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Permissions.GetMyPermissionsAsResult(new GetMyPermissionsRequest
{
    ResourceType = "some example string",
    ResourceId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PermissionDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMyPermissionsRequest](src/Workfront/Requests/Permissions/GetMyPermissionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PermissionDto](src/Workfront/Models/PermissionDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[GetMyPermissionsError](src/Workfront/Errors/GetMyPermissionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PermissionDto, GetMyPermissionsError&gt;&gt; GetMyPermissionsAsResult(GetMyPermissionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateMembers(UpdateMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Grants new roles, changes existing roles, or revokes access for the provided subjects. Requires MANAGE permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Permissions.UpdateMembers(new UpdateMembersRequest
    {
        ResourceType = "some example string",
        ResourceId = "some example string",
        Body = new UpdateMembersRequestDto(),
    });
}
catch (ApiException<UpdateMembersError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Permissions.UpdateMembersAsResult(new UpdateMembersRequest
{
    ResourceType = "some example string",
    ResourceId = "some example string",
    Body = new UpdateMembersRequestDto(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateMembersRequest](src/Workfront/Requests/Permissions/UpdateMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[UpdateMembersError](src/Workfront/Errors/UpdateMembersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateMembersError&gt;&gt; UpdateMembersAsResult(UpdateMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## RecordTypes

> Source: [RecordTypes](src/Workfront/Api/RecordTypes.cs)

<details>
<summary><code>Task&lt;RecordTypeDto2&gt; CreateRecordType(CreateRecordTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new record type in a workspace. Subject to limits: max 100 record types per workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecordTypes.CreateRecordType(new CreateRecordTypeRequest
    {
        WorkspaceId = "some example string",
        Body = new RecordTypeBaseDto { DisplayName = "some example string" },
    });
    // TODO: Handle 'response' of type RecordTypeDto2
}
catch (ApiException<CreateRecordTypeError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecordTypes.CreateRecordTypeAsResult(new CreateRecordTypeRequest
{
    WorkspaceId = "some example string",
    Body = new RecordTypeBaseDto { DisplayName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RecordTypeDto2
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRecordTypeRequest](src/Workfront/Requests/RecordTypes/CreateRecordTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RecordTypeDto2](src/Workfront/Models/RecordTypeDto2.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[CreateRecordTypeError](src/Workfront/Errors/CreateRecordTypeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RecordTypeDto2, CreateRecordTypeError&gt;&gt; CreateRecordTypeAsResult(CreateRecordTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteRecordType(DeleteRecordTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a record type and all its associated data, fields, and records. This action is irreversible.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RecordTypes.DeleteRecordType(new DeleteRecordTypeRequest { Id = "some example string" });
}
catch (ApiException<DeleteRecordTypeError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecordTypes.DeleteRecordTypeAsResult(new DeleteRecordTypeRequest
{
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRecordTypeRequest](src/Workfront/Requests/RecordTypes/DeleteRecordTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[DeleteRecordTypeError](src/Workfront/Errors/DeleteRecordTypeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteRecordTypeError&gt;&gt; DeleteRecordTypeAsResult(DeleteRecordTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DetachRecordTypeFromWorkspace(DetachRecordTypeFromWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove a dynamic (global) record type usage from a workspace. The underlying global record type and its data are preserved; only the workspace association is removed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RecordTypes.DetachRecordTypeFromWorkspace(new DetachRecordTypeFromWorkspaceRequest
    {
        WorkspaceId = "some example string",
        RecordTypeId = "some example string",
    });
}
catch (ApiException<DetachRecordTypeFromWorkspaceError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecordTypes.DetachRecordTypeFromWorkspaceAsResult(new DetachRecordTypeFromWorkspaceRequest
{
    WorkspaceId = "some example string",
    RecordTypeId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DetachRecordTypeFromWorkspaceRequest](src/Workfront/Requests/RecordTypes/DetachRecordTypeFromWorkspaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[DetachRecordTypeFromWorkspaceError](src/Workfront/Errors/DetachRecordTypeFromWorkspaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DetachRecordTypeFromWorkspaceError&gt;&gt; DetachRecordTypeFromWorkspaceAsResult(DetachRecordTypeFromWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CursorResponseRecordTypeDto&gt; GetGlobalRecordTypes(GetGlobalRecordTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a cursor-paginated list of global record types available to attach to a specific workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecordTypes.GetGlobalRecordTypes(new GetGlobalRecordTypesRequest
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type CursorResponseRecordTypeDto
}
catch (ApiException<GetGlobalRecordTypesError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecordTypes.GetGlobalRecordTypesAsResult(new GetGlobalRecordTypesRequest
{
    WorkspaceId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CursorResponseRecordTypeDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGlobalRecordTypesRequest](src/Workfront/Requests/RecordTypes/GetGlobalRecordTypesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CursorResponseRecordTypeDto](src/Workfront/Models/CursorResponseRecordTypeDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[GetGlobalRecordTypesError](src/Workfront/Errors/GetGlobalRecordTypesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CursorResponseRecordTypeDto, GetGlobalRecordTypesError&gt;&gt; GetGlobalRecordTypesAsResult(GetGlobalRecordTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RecordTypeDto&gt; GetRecordType(GetRecordTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a specific record type by its ID along with optional attributes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecordTypes.GetRecordType(new GetRecordTypeRequest
    {
        Id = "some example string",
        Attributes = ["ALL"],
    });
    // TODO: Handle 'response' of type RecordTypeDto
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecordTypes.GetRecordTypeAsResult(new GetRecordTypeRequest
{
    Id = "some example string",
    Attributes = ["ALL"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RecordTypeDto
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRecordTypeRequest](src/Workfront/Requests/RecordTypes/GetRecordTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RecordTypeDto](src/Workfront/Models/RecordTypeDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Workfront/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RecordTypeDto, RawError&gt;&gt; GetRecordTypeAsResult(GetRecordTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;RecordTypeDto&gt;&gt; GetRecordTypes(GetRecordTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a list of record types associated with a specified workspace. If a user has view access to workspaces, they gain visibility into all record types.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecordTypes.GetRecordTypes(new GetRecordTypesRequest
    {
        WorkspaceId = "some example string",
        Attributes = ["ALL"],
    });
    // TODO: Handle 'response' of type IReadOnlyList<RecordTypeDto>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecordTypes.GetRecordTypesAsResult(new GetRecordTypesRequest
{
    WorkspaceId = "some example string",
    Attributes = ["ALL"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<RecordTypeDto>
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRecordTypesRequest](src/Workfront/Requests/RecordTypes/GetRecordTypesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[RecordTypeDto](src/Workfront/Models/RecordTypeDto.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Workfront/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;RecordTypeDto&gt;, RawError&gt;&gt; GetRecordTypesAsResult(GetRecordTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CursorResponseRecordTypeDto&gt; GetRecordTypesByWorkspace(GetRecordTypesByWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a cursor-paginated list of record types for a specific workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecordTypes.GetRecordTypesByWorkspace(new GetRecordTypesByWorkspaceRequest
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type CursorResponseRecordTypeDto
}
catch (ApiException<GetRecordTypesByWorkspaceError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecordTypes.GetRecordTypesByWorkspaceAsResult(new GetRecordTypesByWorkspaceRequest
{
    WorkspaceId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CursorResponseRecordTypeDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRecordTypesByWorkspaceRequest](src/Workfront/Requests/RecordTypes/GetRecordTypesByWorkspaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CursorResponseRecordTypeDto](src/Workfront/Models/CursorResponseRecordTypeDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[GetRecordTypesByWorkspaceError](src/Workfront/Errors/GetRecordTypesByWorkspaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CursorResponseRecordTypeDto, GetRecordTypesByWorkspaceError&gt;&gt; GetRecordTypesByWorkspaceAsResult(GetRecordTypesByWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RecordTypeDto2&gt; GetV2RecordTypesById(GetV2RecordTypesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a record type by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecordTypes.GetV2RecordTypesById(new GetV2RecordTypesByIdRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type RecordTypeDto2
}
catch (ApiException<GetV2RecordTypesByIdError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecordTypes.GetV2RecordTypesByIdAsResult(new GetV2RecordTypesByIdRequest
{
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RecordTypeDto2
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV2RecordTypesByIdRequest](src/Workfront/Requests/RecordTypes/GetV2RecordTypesByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RecordTypeDto2](src/Workfront/Models/RecordTypeDto2.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[GetV2RecordTypesByIdError](src/Workfront/Errors/GetV2RecordTypesByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RecordTypeDto2, GetV2RecordTypesByIdError&gt;&gt; GetV2RecordTypesByIdAsResult(GetV2RecordTypesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RecordTypeDto2&gt; PatchRecordType(PatchRecordTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Partially update a record type using PATCH (merge-patch semantics). Only provided fields will be updated; omitted fields remain unchanged.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecordTypes.PatchRecordType(new PatchRecordTypeRequest
    {
        Id = "some example string",
        Body = new RecordTypeDto2 { DisplayName = "some example string" },
    });
    // TODO: Handle 'response' of type RecordTypeDto2
}
catch (ApiException<PatchRecordTypeError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecordTypes.PatchRecordTypeAsResult(new PatchRecordTypeRequest
{
    Id = "some example string",
    Body = new RecordTypeDto2 { DisplayName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RecordTypeDto2
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchRecordTypeRequest](src/Workfront/Requests/RecordTypes/PatchRecordTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RecordTypeDto2](src/Workfront/Models/RecordTypeDto2.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[PatchRecordTypeError](src/Workfront/Errors/PatchRecordTypeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RecordTypeDto2, PatchRecordTypeError&gt;&gt; PatchRecordTypeAsResult(PatchRecordTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RecordTypeDto2&gt; UpdateRecordType(UpdateRecordTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing record type using PUT (full replacement). All fields not provided in the request will be set to null.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecordTypes.UpdateRecordType(new UpdateRecordTypeRequest
    {
        Id = "some example string",
        Body = new RecordTypeDto2 { DisplayName = "some example string" },
    });
    // TODO: Handle 'response' of type RecordTypeDto2
}
catch (ApiException<UpdateRecordTypeError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecordTypes.UpdateRecordTypeAsResult(new UpdateRecordTypeRequest
{
    Id = "some example string",
    Body = new RecordTypeDto2 { DisplayName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RecordTypeDto2
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRecordTypeRequest](src/Workfront/Requests/RecordTypes/UpdateRecordTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RecordTypeDto2](src/Workfront/Models/RecordTypeDto2.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[UpdateRecordTypeError](src/Workfront/Errors/UpdateRecordTypeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RecordTypeDto2, UpdateRecordTypeError&gt;&gt; UpdateRecordTypeAsResult(UpdateRecordTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Records

> Source: [Records](src/Workfront/Api/Records.cs)

<details>
<summary><code>Task&lt;RecordBulkResponseDto&gt; BulkCreateRecords(BulkCreateRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create multiple records in a record type in a single request. Limited to 100 records per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.BulkCreateRecords(new BulkCreateRecordsRequest
    {
        RecordTypeId = "some example string",
        Body = [new RecordBaseDto()],
    });
    // TODO: Handle 'response' of type RecordBulkResponseDto
}
catch (ApiException<BulkCreateRecordsError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Records.BulkCreateRecordsAsResult(new BulkCreateRecordsRequest
{
    RecordTypeId = "some example string",
    Body = [new RecordBaseDto()],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RecordBulkResponseDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BulkCreateRecordsRequest](src/Workfront/Requests/Records/BulkCreateRecordsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RecordBulkResponseDto](src/Workfront/Models/RecordBulkResponseDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[BulkCreateRecordsError](src/Workfront/Errors/BulkCreateRecordsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RecordBulkResponseDto, BulkCreateRecordsError&gt;&gt; BulkCreateRecordsAsResult(BulkCreateRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RecordBulkResponseDto&gt; BulkDeleteRecords(BulkDeleteRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete multiple records by their IDs in a single request. Limited to 100 records per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.BulkDeleteRecords(new BulkDeleteRecordsRequest
    {
        RecordTypeId = "some example string",
        Body = new BulkDeleteRequestDto { Ids = ["some example string"] },
    });
    // TODO: Handle 'response' of type RecordBulkResponseDto
}
catch (ApiException<BulkDeleteRecordsError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Records.BulkDeleteRecordsAsResult(new BulkDeleteRecordsRequest
{
    RecordTypeId = "some example string",
    Body = new BulkDeleteRequestDto { Ids = ["some example string"] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RecordBulkResponseDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BulkDeleteRecordsRequest](src/Workfront/Requests/Records/BulkDeleteRecordsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RecordBulkResponseDto](src/Workfront/Models/RecordBulkResponseDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[BulkDeleteRecordsError](src/Workfront/Errors/BulkDeleteRecordsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RecordBulkResponseDto, BulkDeleteRecordsError&gt;&gt; BulkDeleteRecordsAsResult(BulkDeleteRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RecordBulkResponseDto&gt; BulkPatchRecords(BulkPatchRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Partially update multiple records using PATCH semantics (merge-patch). Only provided fields are updated; omitted fields remain unchanged. Each record must include an id. Limited to 100 records per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.BulkPatchRecords(new BulkPatchRecordsRequest
    {
        RecordTypeId = "some example string",
        Body = [new RecordBaseDto()],
    });
    // TODO: Handle 'response' of type RecordBulkResponseDto
}
catch (ApiException<BulkPatchRecordsError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Records.BulkPatchRecordsAsResult(new BulkPatchRecordsRequest
{
    RecordTypeId = "some example string",
    Body = [new RecordBaseDto()],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RecordBulkResponseDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BulkPatchRecordsRequest](src/Workfront/Requests/Records/BulkPatchRecordsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RecordBulkResponseDto](src/Workfront/Models/RecordBulkResponseDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[BulkPatchRecordsError](src/Workfront/Errors/BulkPatchRecordsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RecordBulkResponseDto, BulkPatchRecordsError&gt;&gt; BulkPatchRecordsAsResult(BulkPatchRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RecordBulkResponseDto&gt; BulkUpdateRecords(BulkUpdateRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update multiple records using PUT semantics (full replacement). All fields not provided will be set to null. Each record must include an id. Limited to 100 records per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.BulkUpdateRecords(new BulkUpdateRecordsRequest
    {
        RecordTypeId = "some example string",
        Body = [new RecordBaseDto()],
    });
    // TODO: Handle 'response' of type RecordBulkResponseDto
}
catch (ApiException<BulkUpdateRecordsError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Records.BulkUpdateRecordsAsResult(new BulkUpdateRecordsRequest
{
    RecordTypeId = "some example string",
    Body = [new RecordBaseDto()],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RecordBulkResponseDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BulkUpdateRecordsRequest](src/Workfront/Requests/Records/BulkUpdateRecordsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RecordBulkResponseDto](src/Workfront/Models/RecordBulkResponseDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[BulkUpdateRecordsError](src/Workfront/Errors/BulkUpdateRecordsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RecordBulkResponseDto, BulkUpdateRecordsError&gt;&gt; BulkUpdateRecordsAsResult(BulkUpdateRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RecordDto&gt; CreateRecord(CreateRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new record with the given details.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.CreateRecord(new CreateRecordRequest { Body = new RecordDto() });
    // TODO: Handle 'response' of type RecordDto
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Records.CreateRecordAsResult(new CreateRecordRequest { Body = new RecordDto() });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RecordDto
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRecordRequest](src/Workfront/Requests/Records/CreateRecordRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RecordDto](src/Workfront/Models/RecordDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Workfront/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RecordDto, RawError&gt;&gt; CreateRecordAsResult(CreateRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteRecord(DeleteRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a specific record by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Records.DeleteRecord(new DeleteRecordRequest { Id = "some example string" });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Records.DeleteRecordAsResult(new DeleteRecordRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRecordRequest](src/Workfront/Requests/Records/DeleteRecordRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Workfront/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; DeleteRecordAsResult(DeleteRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteThumbnail(DeleteThumbnailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove the record's thumbnail. Idempotent — succeeds with 204 even when no thumbnail is set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Records.DeleteThumbnail(new DeleteThumbnailRequest { Id = "some example string" });
}
catch (ApiException<DeleteThumbnailError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Records.DeleteThumbnailAsResult(new DeleteThumbnailRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteThumbnailRequest](src/Workfront/Requests/Records/DeleteThumbnailRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[DeleteThumbnailError](src/Workfront/Errors/DeleteThumbnailError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteThumbnailError&gt;&gt; DeleteThumbnailAsResult(DeleteThumbnailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteV2RecordsById(DeleteV2RecordsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a record by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Records.DeleteV2RecordsById(new DeleteV2RecordsByIdRequest { Id = "some example string" });
}
catch (ApiException<DeleteV2RecordsByIdError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Records.DeleteV2RecordsByIdAsResult(new DeleteV2RecordsByIdRequest
{
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteV2RecordsByIdRequest](src/Workfront/Requests/Records/DeleteV2RecordsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[DeleteV2RecordsByIdError](src/Workfront/Errors/DeleteV2RecordsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteV2RecordsByIdError&gt;&gt; DeleteV2RecordsByIdAsResult(DeleteV2RecordsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CursorResponseHistoryEntryDto&gt; GetHistory(GetHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a cursor-paginated list of field change events for a specific record.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.GetHistory(new GetHistoryRequest { Id = "some example string" });
    // TODO: Handle 'response' of type CursorResponseHistoryEntryDto
}
catch (ApiException<GetHistoryError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Records.GetHistoryAsResult(new GetHistoryRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CursorResponseHistoryEntryDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHistoryRequest](src/Workfront/Requests/Records/GetHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CursorResponseHistoryEntryDto](src/Workfront/Models/CursorResponseHistoryEntryDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[GetHistoryError](src/Workfront/Errors/GetHistoryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CursorResponseHistoryEntryDto, GetHistoryError&gt;&gt; GetHistoryAsResult(GetHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RecordDto&gt; GetRecord(GetRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a specific record by its ID along with optional attributes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.GetRecord(new GetRecordRequest
    {
        Id = "some example string",
        Attributes = ["ALL"],
    });
    // TODO: Handle 'response' of type RecordDto
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Records.GetRecordAsResult(new GetRecordRequest
{
    Id = "some example string",
    Attributes = ["ALL"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RecordDto
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRecordRequest](src/Workfront/Requests/Records/GetRecordRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RecordDto](src/Workfront/Models/RecordDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Workfront/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RecordDto, RawError&gt;&gt; GetRecordAsResult(GetRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PageRecordDto&gt; GetRecordsByRecordType(GetRecordsByRecordTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a page-based paginated list of records for a specific record type. Uses standard page/size query parameters (default page=0, size=20, sorted by createdAt).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.GetRecordsByRecordType(new GetRecordsByRecordTypeRequest
    {
        RecordTypeId = "some example string",
    });
    // TODO: Handle 'response' of type PageRecordDto
}
catch (ApiException<GetRecordsByRecordTypeError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Records.GetRecordsByRecordTypeAsResult(new GetRecordsByRecordTypeRequest
{
    RecordTypeId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PageRecordDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRecordsByRecordTypeRequest](src/Workfront/Requests/Records/GetRecordsByRecordTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PageRecordDto](src/Workfront/Models/PageRecordDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[GetRecordsByRecordTypeError](src/Workfront/Errors/GetRecordsByRecordTypeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PageRecordDto, GetRecordsByRecordTypeError&gt;&gt; GetRecordsByRecordTypeAsResult(GetRecordsByRecordTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RecordSearchPageDto&gt; GetV2RecordTypesByRecordTypeIdRecordsSearch(GetV2RecordTypesByRecordTypeIdRecordsSearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Search records using query parameters. Accepts a JSON filter string using the composite filter pattern, field projection, and alias-based field access. Returns page-based paginated records along with group information.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.GetV2RecordTypesByRecordTypeIdRecordsSearch(
        new GetV2RecordTypesByRecordTypeIdRecordsSearchRequest
        {
            RecordTypeId = "some example string",
            GroupingFieldIds = ["F693ab1c96f11ea3f4175e000,F693ab1c96f11ea3f4175e001"],
            ScopeWorkspaceIds = ["Ws123,Ws456"],
            GlobalRecordTypeWorkspaceFieldId = "F693ab1c96f11ea3f4175e717",
            FieldIds = ["F693ab1c96f11ea3f4175e710,F693ab1c96f11ea3f4175e711"],
            FieldAliases = ["name,description"],
        });
    // TODO: Handle 'response' of type RecordSearchPageDto
}
catch (ApiException<GetV2RecordTypesByRecordTypeIdRecordsSearchError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Records.GetV2RecordTypesByRecordTypeIdRecordsSearchAsResult(
    new GetV2RecordTypesByRecordTypeIdRecordsSearchRequest
    {
        RecordTypeId = "some example string",
        GroupingFieldIds = ["F693ab1c96f11ea3f4175e000,F693ab1c96f11ea3f4175e001"],
        ScopeWorkspaceIds = ["Ws123,Ws456"],
        GlobalRecordTypeWorkspaceFieldId = "F693ab1c96f11ea3f4175e717",
        FieldIds = ["F693ab1c96f11ea3f4175e710,F693ab1c96f11ea3f4175e711"],
        FieldAliases = ["name,description"],
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RecordSearchPageDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV2RecordTypesByRecordTypeIdRecordsSearchRequest](src/Workfront/Requests/Records/GetV2RecordTypesByRecordTypeIdRecordsSearchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RecordSearchPageDto](src/Workfront/Models/RecordSearchPageDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[GetV2RecordTypesByRecordTypeIdRecordsSearchError](src/Workfront/Errors/GetV2RecordTypesByRecordTypeIdRecordsSearchError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RecordSearchPageDto, GetV2RecordTypesByRecordTypeIdRecordsSearchError&gt;&gt; GetV2RecordTypesByRecordTypeIdRecordsSearchAsResult(GetV2RecordTypesByRecordTypeIdRecordsSearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RecordDto2&gt; GetV2RecordsById(GetV2RecordsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a record by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.GetV2RecordsById(new GetV2RecordsByIdRequest { Id = "some example string" });
    // TODO: Handle 'response' of type RecordDto2
}
catch (ApiException<GetV2RecordsByIdError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Records.GetV2RecordsByIdAsResult(new GetV2RecordsByIdRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RecordDto2
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV2RecordsByIdRequest](src/Workfront/Requests/Records/GetV2RecordsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RecordDto2](src/Workfront/Models/RecordDto2.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[GetV2RecordsByIdError](src/Workfront/Errors/GetV2RecordsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RecordDto2, GetV2RecordsByIdError&gt;&gt; GetV2RecordsByIdAsResult(GetV2RecordsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RecordBulkResponseDto&gt; MoveRecords(MoveRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Reorder one or more records within a record type by specifying where to place them. Provide exactly one of putAfterRecordId (place after) or putBeforeRecordId (place before). Maximum 100 records per request. Requires EDIT permission on the record type. Move is all-or-nothing: on failure, no records are reordered.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.MoveRecords(new MoveRecordsRequest
    {
        RecordTypeId = "some example string",
        Body = new MoveRecordsRequestDto { RecordIds = ["some example string"] },
    });
    // TODO: Handle 'response' of type RecordBulkResponseDto
}
catch (ApiException<MoveRecordsError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Records.MoveRecordsAsResult(new MoveRecordsRequest
{
    RecordTypeId = "some example string",
    Body = new MoveRecordsRequestDto { RecordIds = ["some example string"] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RecordBulkResponseDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MoveRecordsRequest](src/Workfront/Requests/Records/MoveRecordsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RecordBulkResponseDto](src/Workfront/Models/RecordBulkResponseDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[MoveRecordsError](src/Workfront/Errors/MoveRecordsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RecordBulkResponseDto, MoveRecordsError&gt;&gt; MoveRecordsAsResult(MoveRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RecordDto2&gt; PatchRecord(PatchRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Partially update an existing record using PATCH (merge-patch semantics). Only provided fields will be updated; omitted fields remain unchanged. Setting a field value to JSON null (e.g. {"data":{"F123":null}}) explicitly clears that field; omitting the key leaves the field untouched. For list-type fields (connections, multi-select), you can use operational updates: [{"op": "add", "value": [...]}, {"op": "remove", "value": [...]}].

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.PatchRecord(new PatchRecordRequest
    {
        Id = "some example string",
        Body = new RecordBaseDto(),
    });
    // TODO: Handle 'response' of type RecordDto2
}
catch (ApiException<PatchRecordError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Records.PatchRecordAsResult(new PatchRecordRequest
{
    Id = "some example string",
    Body = new RecordBaseDto(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RecordDto2
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchRecordRequest](src/Workfront/Requests/Records/PatchRecordRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RecordDto2](src/Workfront/Models/RecordDto2.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[PatchRecordError](src/Workfront/Errors/PatchRecordError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RecordDto2, PatchRecordError&gt;&gt; PatchRecordAsResult(PatchRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RecordDto2&gt; PostV2RecordTypesByRecordTypeIdRecords(PostV2RecordTypesByRecordTypeIdRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new record in a record type. Subject to limits: max 25,000 records per record type.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.PostV2RecordTypesByRecordTypeIdRecords(
        new PostV2RecordTypesByRecordTypeIdRecordsRequest
        {
            RecordTypeId = "some example string",
            Body = new RecordBaseDto(),
        });
    // TODO: Handle 'response' of type RecordDto2
}
catch (ApiException<PostV2RecordTypesByRecordTypeIdRecordsError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Records.PostV2RecordTypesByRecordTypeIdRecordsAsResult(
    new PostV2RecordTypesByRecordTypeIdRecordsRequest
    {
        RecordTypeId = "some example string",
        Body = new RecordBaseDto(),
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RecordDto2
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV2RecordTypesByRecordTypeIdRecordsRequest](src/Workfront/Requests/Records/PostV2RecordTypesByRecordTypeIdRecordsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RecordDto2](src/Workfront/Models/RecordDto2.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[PostV2RecordTypesByRecordTypeIdRecordsError](src/Workfront/Errors/PostV2RecordTypesByRecordTypeIdRecordsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RecordDto2, PostV2RecordTypesByRecordTypeIdRecordsError&gt;&gt; PostV2RecordTypesByRecordTypeIdRecordsAsResult(PostV2RecordTypesByRecordTypeIdRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RecordSearchPageDto&gt; PostV2RecordTypesByRecordTypeIdRecordsSearch(PostV2RecordTypesByRecordTypeIdRecordsSearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Search records using the composite filter pattern with strongly-typed conditions. Supports recursive AND/OR filter nesting, sorting, grouping, field projection, and alias-based field access. Returns page-based paginated records along with group information.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.PostV2RecordTypesByRecordTypeIdRecordsSearch(
        new PostV2RecordTypesByRecordTypeIdRecordsSearchRequest
        {
            RecordTypeId = "some example string",
            FieldIds = ["F693ab1c96f11ea3f4175e710,F693ab1c96f11ea3f4175e711"],
            FieldAliases = ["name,description"],
            Body = new RecordSearchRequestDto(),
        });
    // TODO: Handle 'response' of type RecordSearchPageDto
}
catch (ApiException<PostV2RecordTypesByRecordTypeIdRecordsSearchError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Records.PostV2RecordTypesByRecordTypeIdRecordsSearchAsResult(
    new PostV2RecordTypesByRecordTypeIdRecordsSearchRequest
    {
        RecordTypeId = "some example string",
        FieldIds = ["F693ab1c96f11ea3f4175e710,F693ab1c96f11ea3f4175e711"],
        FieldAliases = ["name,description"],
        Body = new RecordSearchRequestDto(),
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RecordSearchPageDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV2RecordTypesByRecordTypeIdRecordsSearchRequest](src/Workfront/Requests/Records/PostV2RecordTypesByRecordTypeIdRecordsSearchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RecordSearchPageDto](src/Workfront/Models/RecordSearchPageDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[PostV2RecordTypesByRecordTypeIdRecordsSearchError](src/Workfront/Errors/PostV2RecordTypesByRecordTypeIdRecordsSearchError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RecordSearchPageDto, PostV2RecordTypesByRecordTypeIdRecordsSearchError&gt;&gt; PostV2RecordTypesByRecordTypeIdRecordsSearchAsResult(PostV2RecordTypesByRecordTypeIdRecordsSearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RecordDto2&gt; PutV2RecordsById(PutV2RecordsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing record using PUT (full replacement). All fields not provided in the request will be set to null.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.PutV2RecordsById(new PutV2RecordsByIdRequest
    {
        Id = "some example string",
        Body = new RecordBaseDto(),
    });
    // TODO: Handle 'response' of type RecordDto2
}
catch (ApiException<PutV2RecordsByIdError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Records.PutV2RecordsByIdAsResult(new PutV2RecordsByIdRequest
{
    Id = "some example string",
    Body = new RecordBaseDto(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RecordDto2
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutV2RecordsByIdRequest](src/Workfront/Requests/Records/PutV2RecordsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RecordDto2](src/Workfront/Models/RecordDto2.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[PutV2RecordsByIdError](src/Workfront/Errors/PutV2RecordsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RecordDto2, PutV2RecordsByIdError&gt;&gt; PutV2RecordsByIdAsResult(PutV2RecordsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GroupedRecordsDto&gt; SearchRecordsGet(SearchRecordsGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Search for records based on specific field values.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.SearchRecordsGet(new SearchRecordsGetRequest { Attributes = ["ALL"] });
    // TODO: Handle 'response' of type GroupedRecordsDto
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Records.SearchRecordsGetAsResult(new SearchRecordsGetRequest { Attributes = ["ALL"] });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GroupedRecordsDto
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchRecordsGetRequest](src/Workfront/Requests/Records/SearchRecordsGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GroupedRecordsDto](src/Workfront/Models/GroupedRecordsDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Workfront/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GroupedRecordsDto, RawError&gt;&gt; SearchRecordsGetAsResult(SearchRecordsGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GroupedRecordsDto&gt; SearchRecordsPost(SearchRecordsPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Search for records based on specific field values.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.SearchRecordsPost(new SearchRecordsPostRequest
    {
        Attributes = ["ALL"],
        Body = new RecordSearchDto(),
    });
    // TODO: Handle 'response' of type GroupedRecordsDto
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Records.SearchRecordsPostAsResult(new SearchRecordsPostRequest
{
    Attributes = ["ALL"],
    Body = new RecordSearchDto(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GroupedRecordsDto
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchRecordsPostRequest](src/Workfront/Requests/Records/SearchRecordsPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GroupedRecordsDto](src/Workfront/Models/GroupedRecordsDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Workfront/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GroupedRecordsDto, RawError&gt;&gt; SearchRecordsPostAsResult(SearchRecordsPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RecordDto&gt; UpdateRecord(UpdateRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing record with the given ID and details.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.UpdateRecord(new UpdateRecordRequest
    {
        Id = "some example string",
        Body = new RecordDto(),
    });
    // TODO: Handle 'response' of type RecordDto
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Records.UpdateRecordAsResult(new UpdateRecordRequest
{
    Id = "some example string",
    Body = new RecordDto(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RecordDto
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRecordRequest](src/Workfront/Requests/Records/UpdateRecordRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RecordDto](src/Workfront/Models/RecordDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Workfront/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RecordDto, RawError&gt;&gt; UpdateRecordAsResult(UpdateRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RecordDto2&gt; UploadThumbnail(UploadThumbnailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Replace the record's thumbnail with the uploaded image. Each successful upload produces a new URL, even for identical content.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.UploadThumbnail(new UploadThumbnailRequest
    {
        Id = "some example string",
        File = Array.Empty<byte>(),
    });
    // TODO: Handle 'response' of type RecordDto2
}
catch (ApiException<UploadThumbnailError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Records.UploadThumbnailAsResult(new UploadThumbnailRequest
{
    Id = "some example string",
    File = Array.Empty<byte>(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RecordDto2
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UploadThumbnailRequest](src/Workfront/Requests/Records/UploadThumbnailRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RecordDto2](src/Workfront/Models/RecordDto2.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[UploadThumbnailError](src/Workfront/Errors/UploadThumbnailError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RecordDto2, UploadThumbnailError&gt;&gt; UploadThumbnailAsResult(UploadThumbnailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Views

> Source: [Views](src/Workfront/Api/Views.cs)

<details>
<summary><code>Task&lt;ViewDto&gt; CreateView(CreateViewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new view for a record type. Subject to limits: max 100 personal views per record type.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Views.CreateView(new CreateViewRequest
    {
        RecordTypeId = "some example string",
        Body = new ViewDto { Name = "some example string", Type = TypeWorkfrontPlanningApiVersion2ViewsApi.Table },
    });
    // TODO: Handle 'response' of type ViewDto
}
catch (ApiException<CreateViewError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Views.CreateViewAsResult(new CreateViewRequest
{
    RecordTypeId = "some example string",
    Body = new ViewDto { Name = "some example string", Type = TypeWorkfrontPlanningApiVersion2ViewsApi.Table },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ViewDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateViewRequest](src/Workfront/Requests/Views/CreateViewRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ViewDto](src/Workfront/Models/ViewDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[CreateViewError](src/Workfront/Errors/CreateViewError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ViewDto, CreateViewError&gt;&gt; CreateViewAsResult(CreateViewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteView(DeleteViewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a view by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Views.DeleteView(new DeleteViewRequest { Id = "some example string" });
}
catch (ApiException<DeleteViewError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Views.DeleteViewAsResult(new DeleteViewRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteViewRequest](src/Workfront/Requests/Views/DeleteViewRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[DeleteViewError](src/Workfront/Errors/DeleteViewError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteViewError&gt;&gt; DeleteViewAsResult(DeleteViewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ViewDto&gt; GetView(GetViewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a view by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Views.GetView(new GetViewRequest { Id = "some example string" });
    // TODO: Handle 'response' of type ViewDto
}
catch (ApiException<GetViewError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Views.GetViewAsResult(new GetViewRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ViewDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetViewRequest](src/Workfront/Requests/Views/GetViewRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ViewDto](src/Workfront/Models/ViewDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[GetViewError](src/Workfront/Errors/GetViewError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ViewDto, GetViewError&gt;&gt; GetViewAsResult(GetViewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CursorResponseViewDto&gt; GetViewsByRecordType(GetViewsByRecordTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a cursor-paginated list of views for a specific record type.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Views.GetViewsByRecordType(new GetViewsByRecordTypeRequest
    {
        RecordTypeId = "some example string",
    });
    // TODO: Handle 'response' of type CursorResponseViewDto
}
catch (ApiException<GetViewsByRecordTypeError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Views.GetViewsByRecordTypeAsResult(new GetViewsByRecordTypeRequest
{
    RecordTypeId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CursorResponseViewDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetViewsByRecordTypeRequest](src/Workfront/Requests/Views/GetViewsByRecordTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CursorResponseViewDto](src/Workfront/Models/CursorResponseViewDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[GetViewsByRecordTypeError](src/Workfront/Errors/GetViewsByRecordTypeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CursorResponseViewDto, GetViewsByRecordTypeError&gt;&gt; GetViewsByRecordTypeAsResult(GetViewsByRecordTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ViewDto&gt; PatchView(PatchViewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Partially update a view using PATCH (merge-patch semantics). Only provided fields will be updated; omitted fields remain unchanged.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Views.PatchView(new PatchViewRequest
    {
        Id = "some example string",
        Body = new ViewDto { Name = "some example string", Type = TypeWorkfrontPlanningApiVersion2ViewsApi.Table },
    });
    // TODO: Handle 'response' of type ViewDto
}
catch (ApiException<PatchViewError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Views.PatchViewAsResult(new PatchViewRequest
{
    Id = "some example string",
    Body = new ViewDto { Name = "some example string", Type = TypeWorkfrontPlanningApiVersion2ViewsApi.Table },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ViewDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchViewRequest](src/Workfront/Requests/Views/PatchViewRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ViewDto](src/Workfront/Models/ViewDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[PatchViewError](src/Workfront/Errors/PatchViewError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ViewDto, PatchViewError&gt;&gt; PatchViewAsResult(PatchViewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ViewDto&gt; UpdateView(UpdateViewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing view using PUT (full replacement). All fields not provided in the request will be set to null.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Views.UpdateView(new UpdateViewRequest
    {
        Id = "some example string",
        Body = new ViewDto { Name = "some example string", Type = TypeWorkfrontPlanningApiVersion2ViewsApi.Table },
    });
    // TODO: Handle 'response' of type ViewDto
}
catch (ApiException<UpdateViewError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Views.UpdateViewAsResult(new UpdateViewRequest
{
    Id = "some example string",
    Body = new ViewDto { Name = "some example string", Type = TypeWorkfrontPlanningApiVersion2ViewsApi.Table },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ViewDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateViewRequest](src/Workfront/Requests/Views/UpdateViewRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ViewDto](src/Workfront/Models/ViewDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[UpdateViewError](src/Workfront/Errors/UpdateViewError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ViewDto, UpdateViewError&gt;&gt; UpdateViewAsResult(UpdateViewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Workspaces

> Source: [Workspaces](src/Workfront/Api/Workspaces.cs)

<details>
<summary><code>Task&lt;WorkspaceBaseDto&gt; CreateWorkspace(CreateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.CreateWorkspace(new CreateWorkspaceRequest
    {
        Body = new WorkspaceBaseDto(),
    });
    // TODO: Handle 'response' of type WorkspaceBaseDto
}
catch (ApiException<CreateWorkspaceError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Workspaces.CreateWorkspaceAsResult(new CreateWorkspaceRequest
{
    Body = new WorkspaceBaseDto(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type WorkspaceBaseDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateWorkspaceRequest](src/Workfront/Requests/Workspaces/CreateWorkspaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WorkspaceBaseDto](src/Workfront/Models/WorkspaceBaseDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[CreateWorkspaceError](src/Workfront/Errors/CreateWorkspaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;WorkspaceBaseDto, CreateWorkspaceError&gt;&gt; CreateWorkspaceAsResult(CreateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteWorkspace(DeleteWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a workspace by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Workspaces.DeleteWorkspace(new DeleteWorkspaceRequest { Id = "some example string" });
}
catch (ApiException<DeleteWorkspaceError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Workspaces.DeleteWorkspaceAsResult(new DeleteWorkspaceRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteWorkspaceRequest](src/Workfront/Requests/Workspaces/DeleteWorkspaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[DeleteWorkspaceError](src/Workfront/Errors/DeleteWorkspaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteWorkspaceError&gt;&gt; DeleteWorkspaceAsResult(DeleteWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CursorResponseWorkspaceDto&gt; GetV2Workspaces(GetV2WorkspacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a cursor-paginated list of all workspaces.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.GetV2Workspaces(new GetV2WorkspacesRequest());
    // TODO: Handle 'response' of type CursorResponseWorkspaceDto
}
catch (ApiException<GetV2WorkspacesError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Workspaces.GetV2WorkspacesAsResult(new GetV2WorkspacesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CursorResponseWorkspaceDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV2WorkspacesRequest](src/Workfront/Requests/Workspaces/GetV2WorkspacesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CursorResponseWorkspaceDto](src/Workfront/Models/CursorResponseWorkspaceDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[GetV2WorkspacesError](src/Workfront/Errors/GetV2WorkspacesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CursorResponseWorkspaceDto, GetV2WorkspacesError&gt;&gt; GetV2WorkspacesAsResult(GetV2WorkspacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;WorkspaceBaseDto&gt; GetV2WorkspacesById(GetV2WorkspacesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a workspace by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.GetV2WorkspacesById(new GetV2WorkspacesByIdRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type WorkspaceBaseDto
}
catch (ApiException<GetV2WorkspacesByIdError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Workspaces.GetV2WorkspacesByIdAsResult(new GetV2WorkspacesByIdRequest
{
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type WorkspaceBaseDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV2WorkspacesByIdRequest](src/Workfront/Requests/Workspaces/GetV2WorkspacesByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WorkspaceBaseDto](src/Workfront/Models/WorkspaceBaseDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[GetV2WorkspacesByIdError](src/Workfront/Errors/GetV2WorkspacesByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;WorkspaceBaseDto, GetV2WorkspacesByIdError&gt;&gt; GetV2WorkspacesByIdAsResult(GetV2WorkspacesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;WorkspaceDto&gt; GetWorkspace(GetWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a workspace by its ID along with optional attributes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.GetWorkspace(new GetWorkspaceRequest
    {
        Id = "some example string",
        Attributes = ["ALL"],
    });
    // TODO: Handle 'response' of type WorkspaceDto
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Workspaces.GetWorkspaceAsResult(new GetWorkspaceRequest
{
    Id = "some example string",
    Attributes = ["ALL"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type WorkspaceDto
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWorkspaceRequest](src/Workfront/Requests/Workspaces/GetWorkspaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WorkspaceDto](src/Workfront/Models/WorkspaceDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Workfront/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;WorkspaceDto, RawError&gt;&gt; GetWorkspaceAsResult(GetWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;WorkspaceListDto&gt; GetWorkspaces(GetWorkspacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a list of all workspaces along with optional attributes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.GetWorkspaces(new GetWorkspacesRequest { Attributes = ["ALL"] });
    // TODO: Handle 'response' of type WorkspaceListDto
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Workspaces.GetWorkspacesAsResult(new GetWorkspacesRequest { Attributes = ["ALL"] });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type WorkspaceListDto
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWorkspacesRequest](src/Workfront/Requests/Workspaces/GetWorkspacesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WorkspaceListDto](src/Workfront/Models/WorkspaceListDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Workfront/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;WorkspaceListDto, RawError&gt;&gt; GetWorkspacesAsResult(GetWorkspacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;WorkspaceBaseDto&gt; PatchWorkspace(PatchWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Partially update a workspace using PATCH (merge-patch semantics). Only provided fields will be updated; omitted fields remain unchanged.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.PatchWorkspace(new PatchWorkspaceRequest
    {
        Id = "some example string",
        Body = new WorkspaceBaseDto(),
    });
    // TODO: Handle 'response' of type WorkspaceBaseDto
}
catch (ApiException<PatchWorkspaceError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Workspaces.PatchWorkspaceAsResult(new PatchWorkspaceRequest
{
    Id = "some example string",
    Body = new WorkspaceBaseDto(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type WorkspaceBaseDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchWorkspaceRequest](src/Workfront/Requests/Workspaces/PatchWorkspaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WorkspaceBaseDto](src/Workfront/Models/WorkspaceBaseDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[PatchWorkspaceError](src/Workfront/Errors/PatchWorkspaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;WorkspaceBaseDto, PatchWorkspaceError&gt;&gt; PatchWorkspaceAsResult(PatchWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;WorkspaceBaseDto&gt; UpdateWorkspace(UpdateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing workspace using PUT (full replacement). All fields not provided in the request will be set to null.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.UpdateWorkspace(new UpdateWorkspaceRequest
    {
        Id = "some example string",
        Body = new WorkspaceBaseDto(),
    });
    // TODO: Handle 'response' of type WorkspaceBaseDto
}
catch (ApiException<UpdateWorkspaceError> ex)
{
    if (ex.Error.TryGetV2ProblemDetail(out var error))
    {
        // TODO: Handle 'error' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Workspaces.UpdateWorkspaceAsResult(new UpdateWorkspaceRequest
{
    Id = "some example string",
    Body = new WorkspaceBaseDto(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type WorkspaceBaseDto
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetV2ProblemDetail(out var payload))
    {
        // TODO: Handle 'payload' of type V2ProblemDetail
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateWorkspaceRequest](src/Workfront/Requests/Workspaces/UpdateWorkspaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WorkspaceBaseDto](src/Workfront/Models/WorkspaceBaseDto.cs)</code>

**OnError**: <code>[ApiException](src/Workfront/Core/Exceptions/ApiException.cs)&lt;[UpdateWorkspaceError](src/Workfront/Errors/UpdateWorkspaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;WorkspaceBaseDto, UpdateWorkspaceError&gt;&gt; UpdateWorkspaceAsResult(UpdateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

