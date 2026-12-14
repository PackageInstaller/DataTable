local LoginAccountListHttpUtils = {}
local UnityWebRequest = CS.UnityEngine.Networking.UnityWebRequest
local UploadHandlerRaw = CS.UnityEngine.Networking.UploadHandlerRaw
local DownloadHandlerBuffer = CS.UnityEngine.Networking.DownloadHandlerBuffer
local Encoding = CS.System.Text.Encoding
local BASE_URL = "https://c9fa2f-sandbox-session9e18ce5fd8a54e5d9d-8099.agent.alibaba-inc.com"
local TOKEN = "z1-login-accounts-dev"
local TIMEOUT_SEC = 20
local NOTE_MIN_LEN = 4

function LoginAccountListHttpUtils.GetBaseUrl()
  return BASE_URL
end

function LoginAccountListHttpUtils.GetToken()
  return TOKEN
end

function LoginAccountListHttpUtils.GetNoteMinLength()
  return NOTE_MIN_LEN
end

function LoginAccountListHttpUtils._EscapeJsonString(value)
  local text = value
  if nil == text then
    text = ""
  elseif type(text) ~= "string" then
    text = tostring(text)
  end
  text = text:gsub("\\", "\\\\")
  text = text:gsub("\"", "\\\"")
  text = text:gsub("\r", "\\r")
  text = text:gsub("\n", "\\n")
  text = text:gsub("\t", "\\t")
  return text
end

function LoginAccountListHttpUtils._UnescapeJsonString(value)
  if not value or "" == value then
    return ""
  end
  return (value:gsub("\\(.)", function(ch)
    if "n" == ch then
      return "\n"
    end
    if "r" == ch then
      return "\r"
    end
    if "t" == ch then
      return "\t"
    end
    if "\"" == ch or "\\" == ch or "/" == ch then
      return ch
    end
    return ch
  end))
end

function LoginAccountListHttpUtils._MatchStringField(objText, fieldName)
  local pattern = "\"" .. fieldName .. "\"%s*:%s*\"([^\"]*)\""
  local raw = objText:match(pattern)
  if not raw then
    return ""
  end
  return LoginAccountListHttpUtils._UnescapeJsonString(raw)
end

function LoginAccountListHttpUtils._MatchNumberField(objText, fieldName)
  local pattern = "\"" .. fieldName .. "\"%s*:%s*(%-?%d+)"
  return tonumber(objText:match(pattern))
end

function LoginAccountListHttpUtils._ParseAccountObject(objText)
  if not objText or "" == objText then
    return nil
  end
  local account = LoginAccountListHttpUtils._MatchStringField(objText, "account")
  if "" == account then
    return nil
  end
  return {
    account = account,
    serverId = LoginAccountListHttpUtils._MatchStringField(objText, "serverId"),
    serverName = LoginAccountListHttpUtils._MatchStringField(objText, "serverName"),
    lastLoginTime = LoginAccountListHttpUtils._MatchNumberField(objText, "lastLoginTime") or 0,
    note = LoginAccountListHttpUtils._MatchStringField(objText, "note"),
    updatedBy = LoginAccountListHttpUtils._MatchStringField(objText, "updatedBy")
  }
end

function LoginAccountListHttpUtils._ParseAccountsArray(text)
  local accounts = {}
  if not text or "" == text then
    return accounts
  end
  local arrBody = text:match("\"accounts\"%s*:%s*%[([%s%S]-)%]")
  if not arrBody then
    return accounts
  end
  for objText in arrBody:gmatch("%b{}") do
    local record = LoginAccountListHttpUtils._ParseAccountObject(objText)
    if record then
      table.insert(accounts, record)
    end
  end
  return accounts
end

function LoginAccountListHttpUtils._ParseResponse(text, httpCode)
  local response = {
    ok = false,
    httpCode = httpCode or 0,
    code = -1,
    message = nil,
    revision = 0,
    accounts = {}
  }
  if not text or "" == text then
    response.message = "empty_body"
    return response
  end
  response.code = LoginAccountListHttpUtils._MatchNumberField(text, "code") or -1
  response.message = LoginAccountListHttpUtils._MatchStringField(text, "message")
  if response.message == "" then
    response.message = nil
  end
  response.revision = LoginAccountListHttpUtils._MatchNumberField(text, "revision") or 0
  response.accounts = LoginAccountListHttpUtils._ParseAccountsArray(text)
  response.ok = 0 == response.code
  return response
end

function LoginAccountListHttpUtils._IsRequestFailed(request)
  if nil == request then
    return true, "nil_request"
  end
  local httpCode = tonumber(request.responseCode) or 0
  if httpCode >= 400 and httpCode < 500 then
    return false, nil
  end
  local okResult, resultEnum = pcall(function()
    return CS.UnityEngine.Networking.UnityWebRequest.Result
  end)
  if okResult and resultEnum and nil ~= request.result then
    if request.result ~= resultEnum.Success then
      return true, tostring(request.error or request.result)
    end
    return false, nil
  end
  if request.isNetworkError or request.isHttpError then
    return true, tostring(request.error or "http_error")
  end
  return false, nil
end

function LoginAccountListHttpUtils._Send(method, path, jsonBody)
  local url = BASE_URL .. path
  local request
  if "GET" == method then
    request = UnityWebRequest.Get(url)
  else
    local bodyText = jsonBody or ""
    request = UnityWebRequest.Put(url, bodyText)
    request.method = method
    request:SetRequestHeader("Content-Type", "application/json; charset=utf-8")
  end
  if not request.downloadHandler then
    request.downloadHandler = DownloadHandlerBuffer()
  end
  request:SetRequestHeader("Authorization", "Bearer " .. TOKEN)
  request.timeout = TIMEOUT_SEC
  local op = request:SendWebRequest()
  local start = CS.UnityEngine.Time.realtimeSinceStartup
  while not op.isDone do
    if CS.UnityEngine.Time.realtimeSinceStartup - start > TIMEOUT_SEC + 5 then
      pcall(function()
        request:Abort()
      end)
      request:Dispose()
      return false, 0, "timeout"
    end
    TaskMgr.Instance:WaitForUpdate()
  end
  local httpCode = tonumber(request.responseCode) or 0
  local failed, failErr = LoginAccountListHttpUtils._IsRequestFailed(request)
  local body = ""
  pcall(function()
    body = request.downloadHandler and request.downloadHandler.text or ""
  end)
  request:Dispose()
  if failed and (not body or "" == body) then
    return false, httpCode, failErr or "request_failed"
  end
  return true, httpCode, body
end

function LoginAccountListHttpUtils.GetAccounts()
  local sent, httpCode, bodyOrErr = LoginAccountListHttpUtils._Send("GET", "/api/v1/login-accounts")
  if not sent then
    return false, nil, bodyOrErr, httpCode
  end
  local parsed = LoginAccountListHttpUtils._ParseResponse(bodyOrErr, httpCode)
  if not parsed.ok then
    return false, {
      revision = parsed.revision,
      accounts = parsed.accounts
    }, parsed.message or "code_" .. tostring(parsed.code), httpCode
  end
  return true, {
    revision = parsed.revision,
    accounts = parsed.accounts
  }, nil, httpCode
end

function LoginAccountListHttpUtils.PostAccountItem(baseRevision, record, updatedBy)
  if not (record and record.account) or record.account == "" then
    return false, nil, "invalid_record", 0, 40000
  end
  local note = record.note or ""
  if type(note) == "string" then
    note = note:match("^%s*(.-)%s*$") or ""
  else
    note = tostring(note)
  end
  local noteLen = StrUtils.GetCharLen(note)
  if noteLen < NOTE_MIN_LEN then
    return false, nil, "note_too_short", 400, 40001
  end
  local body = string.format("{\"base_revision\":%d,\"item\":{\"account\":\"%s\",\"serverId\":\"%s\",\"serverName\":\"%s\",\"lastLoginTime\":%d,\"note\":\"%s\"},\"updated_by\":\"%s\"}", tonumber(baseRevision) or 0, LoginAccountListHttpUtils._EscapeJsonString(record.account), LoginAccountListHttpUtils._EscapeJsonString(record.serverId), LoginAccountListHttpUtils._EscapeJsonString(record.serverName), tonumber(record.lastLoginTime) or os.time(), LoginAccountListHttpUtils._EscapeJsonString(note), LoginAccountListHttpUtils._EscapeJsonString(updatedBy or ""))
  local sent, httpCode, bodyOrErr = LoginAccountListHttpUtils._Send("POST", "/api/v1/login-accounts/items", body)
  if not sent then
    return false, nil, bodyOrErr, httpCode, nil
  end
  local parsed = LoginAccountListHttpUtils._ParseResponse(bodyOrErr, httpCode)
  local data = {
    revision = parsed.revision,
    accounts = parsed.accounts
  }
  if parsed.ok then
    return true, data, nil, httpCode, parsed.code
  end
  return false, data, parsed.message or "code_" .. tostring(parsed.code), httpCode, parsed.code
end

function LoginAccountListHttpUtils.DeleteAccountItem(baseRevision, account, serverId, updatedBy)
  if not account or "" == account then
    return false, nil, "invalid_account", 0, 40000
  end
  local body = string.format("{\"base_revision\":%d,\"account\":\"%s\",\"serverId\":\"%s\",\"updated_by\":\"%s\"}", tonumber(baseRevision) or 0, LoginAccountListHttpUtils._EscapeJsonString(account), LoginAccountListHttpUtils._EscapeJsonString(serverId), LoginAccountListHttpUtils._EscapeJsonString(updatedBy or ""))
  local sent, httpCode, bodyOrErr = LoginAccountListHttpUtils._Send("DELETE", "/api/v1/login-accounts/items", body)
  if not sent then
    return false, nil, bodyOrErr, httpCode, nil
  end
  local parsed = LoginAccountListHttpUtils._ParseResponse(bodyOrErr, httpCode)
  local data = {
    revision = parsed.revision,
    accounts = parsed.accounts
  }
  if parsed.ok then
    return true, data, nil, httpCode, parsed.code
  end
  return false, data, parsed.message or "code_" .. tostring(parsed.code), httpCode, parsed.code
end

return LoginAccountListHttpUtils
