local LoginAccountListModel = NewClass("LoginAccountListModel", BaseModel)
local LOCAL_MAX_COUNT = 30
local CLOUD_MAX_COUNT = 100

function LoginAccountListModel:OnInit()
  self:OnReset()
end

function LoginAccountListModel:OnReset()
  self.localAccountList = {}
  self.cloudAccountList = {}
  self.cloudRevision = 0
  self.searchKeyword = ""
  self.isUploading = false
  self.isCloudLoading = false
  self.cloudLoadError = nil
end

function LoginAccountListModel:GetLocalAccountList()
  return self.localAccountList
end

function LoginAccountListModel:GetCloudAccountList()
  return self.cloudAccountList
end

function LoginAccountListModel:GetCloudLoadError()
  return self.cloudLoadError
end

function LoginAccountListModel:IsUploading()
  return self.isUploading == true
end

function LoginAccountListModel:IsCloudLoading()
  return self.isCloudLoading == true
end

function LoginAccountListModel:SetCloudLoading(isLoading)
  self.isCloudLoading = true == isLoading
end

function LoginAccountListModel:SetUploading(isUploading)
  self.isUploading = true == isUploading
end

function LoginAccountListModel:SetCloudLoadError(err)
  self.cloudLoadError = err
end

function LoginAccountListModel:GetSearchKeyword()
  return self.searchKeyword or ""
end

function LoginAccountListModel:SetSearchKeyword(keyword)
  if nil == keyword then
    self.searchKeyword = ""
  else
    self.searchKeyword = tostring(keyword)
  end
end

function LoginAccountListModel:_MakeKey(account, serverId)
  return tostring(account or "") .. "|" .. tostring(serverId or "")
end

function LoginAccountListModel:_CloneRecord(record)
  if not record then
    return nil
  end
  return {
    account = record.account,
    serverId = record.serverId,
    serverName = record.serverName or "",
    lastLoginTime = record.lastLoginTime or 0,
    uploaded = record.uploaded,
    updatedBy = record.updatedBy,
    note = record.note or ""
  }
end

function LoginAccountListModel:_NormalizeList(list, maxCount)
  local result = {}
  if type(list) ~= "table" then
    return result
  end
  local seen = {}
  for i = 1, #list do
    local item = list[i]
    if item and item.account and item.account ~= "" then
      local key = self:_MakeKey(item.account, item.serverId)
      if not seen[key] then
        seen[key] = true
        table.insert(result, self:_CloneRecord(item))
      end
    end
    if maxCount <= #result then
      break
    end
  end
  table.sort(result, function(a, b)
    return (a.lastLoginTime or 0) > (b.lastLoginTime or 0)
  end)
  return result
end

function LoginAccountListModel:_MatchKeyword(record, keywordLower)
  if not keywordLower or "" == keywordLower then
    return true
  end
  if not record then
    return false
  end
  local hay = string.lower(table.concat({
    tostring(record.account or ""),
    " ",
    tostring(record.serverName or ""),
    " ",
    tostring(record.serverId or ""),
    " ",
    tostring(record.note or "")
  }))
  return string.find(hay, keywordLower, 1, true) ~= nil
end

function LoginAccountListModel:_FilterList(list)
  local keyword = self.searchKeyword or ""
  local keywordLower = string.lower(keyword:match("^%s*(.-)%s*$") or "")
  local result = {}
  if type(list) ~= "table" then
    return result
  end
  for i = 1, #list do
    if self:_MatchKeyword(list[i], keywordLower) then
      table.insert(result, list[i])
    end
  end
  return result
end

function LoginAccountListModel:GetFilteredLocalAccountList()
  return self:_FilterList(self.localAccountList)
end

function LoginAccountListModel:GetFilteredCloudAccountList()
  return self:_FilterList(self.cloudAccountList)
end

function LoginAccountListModel:GetFilteredLocalAccountCount()
  return #self:GetFilteredLocalAccountList()
end

function LoginAccountListModel:GetFilteredCloudAccountCount()
  return #self:GetFilteredCloudAccountList()
end

function LoginAccountListModel:GetFilteredLocalAccountAt(index)
  return self:GetFilteredLocalAccountList()[index]
end

function LoginAccountListModel:GetFilteredCloudAccountAt(index)
  return self:GetFilteredCloudAccountList()[index]
end

function LoginAccountListModel:GetCloudRevision()
  return self.cloudRevision or 0
end

function LoginAccountListModel:SetCloudAccountList(list, revision)
  self.cloudAccountList = self:_NormalizeList(list, CLOUD_MAX_COUNT)
  if nil ~= revision then
    self.cloudRevision = tonumber(revision) or 0
  end
  self.cloudLoadError = nil
end

function LoginAccountListModel:LoadLocalAccountListFromStorage()
  local saved = MobileFileDataManager.Instance:GetCommFileValue(CommonDefine.LocalSaveKeyCommon.RecentLoginAccounts, {})
  self.localAccountList = self:_NormalizeList(saved, LOCAL_MAX_COUNT)
end

function LoginAccountListModel:_SaveLocalAccountList()
  MobileFileDataManager.Instance:SetCommFileValue(CommonDefine.LocalSaveKeyCommon.RecentLoginAccounts, self.localAccountList, true)
end

function LoginAccountListModel:RecordLocal(account, serverId, serverName)
  if not account or "" == account then
    return
  end
  local list = self.localAccountList or {}
  local key = self:_MakeKey(account, serverId)
  for i = #list, 1, -1 do
    if self:_MakeKey(list[i].account, list[i].serverId) == key then
      table.remove(list, i)
    end
  end
  table.insert(list, 1, {
    account = account,
    serverId = serverId,
    serverName = serverName or "",
    lastLoginTime = os.time(),
    uploaded = false,
    note = ""
  })
  while #list > LOCAL_MAX_COUNT do
    table.remove(list)
  end
  self.localAccountList = list
  self:_SaveLocalAccountList()
end

function LoginAccountListModel:RemoveLocal(record)
  if not (record and record.account) or record.account == "" then
    return false
  end
  local key = self:_MakeKey(record.account, record.serverId)
  local list = self.localAccountList or {}
  local removed = false
  for i = #list, 1, -1 do
    if self:_MakeKey(list[i].account, list[i].serverId) == key then
      table.remove(list, i)
      removed = true
    end
  end
  if removed then
    self.localAccountList = list
    self:_SaveLocalAccountList()
  end
  return removed
end

function LoginAccountListModel:MarkLocalUploaded(record)
  if not record then
    return
  end
  local key = self:_MakeKey(record.account, record.serverId)
  local list = self.localAccountList or {}
  for i = 1, #list do
    if self:_MakeKey(list[i].account, list[i].serverId) == key then
      list[i].uploaded = true
      if record.note and record.note ~= "" then
        list[i].note = record.note
      end
    end
  end
  self:_SaveLocalAccountList()
end

return LoginAccountListModel
