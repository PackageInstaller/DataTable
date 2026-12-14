local LoginAccountListController = NewClass("LoginAccountListController", BaseController)
local UploadedBy = "helloz1"

function LoginAccountListController:OnInit()
end

function LoginAccountListController:OnReset()
end

function LoginAccountListController:_IsFeatureEnabled()
  if SdkMgr.Instance:IsSdkLogin() then
    return false
  end
  if ApplicationUtils.IsEditor() then
    return true
  end
end

function LoginAccountListController:IsFeatureEnabled()
  return self:_IsFeatureEnabled()
end

function LoginAccountListController:OpenAccountList()
  if not self:_IsFeatureEnabled() then
    return
  end
  UIManager.Instance:Reopen(Urls.LoginAccountListView)
end

function LoginAccountListController:CloseAccountList()
  UIManager.Instance:CloseByUrl(Urls.LoginAccountListView)
end

function LoginAccountListController:InitAccountList()
  local model = LoginAccountListModel.Instance
  model:SetSearchKeyword("")
  model:LoadLocalAccountListFromStorage()
  self:ReqCloudAccountList()
end

function LoginAccountListController:SetSearchKeyword(keyword)
  LoginAccountListModel.Instance:SetSearchKeyword(keyword)
  self:Notify(NotifyId.OnLoginAccountListChanged)
end

function LoginAccountListController:DeleteLocalAccountRecord(record)
  if not (record and record.account) or record.account == "" then
    return
  end
  local removed = LoginAccountListModel.Instance:RemoveLocal(record)
  if removed then
    Alert.ShowStr("已删除本地记录")
    self:Notify(NotifyId.OnLoginAccountListChanged)
  end
end

function LoginAccountListController:ReqCloudAccountList()
  local model = LoginAccountListModel.Instance
  if model:IsCloudLoading() then
    return
  end
  model:SetCloudLoading(true)
  self:Notify(NotifyId.OnLoginAccountListChanged)
  TaskMgr.Instance.Fork(function()
    local ok, data, err = LoginAccountListHttpUtils.GetAccounts()
    model:SetCloudLoading(false)
    if ok and data then
      model:SetCloudAccountList(data.accounts, data.revision)
      model:SetCloudLoadError(nil)
    else
      model:SetCloudLoadError(err or "get_failed")
      Logger.Warn("[LoginAccountList] 拉取云账号失败:", err)
    end
    self:Notify(NotifyId.OnLoginAccountListChanged)
  end)
end

function LoginAccountListController:SelectAccountRecord(record)
  if not (record and record.account) or record.account == "" then
    return
  end
  LoginMgr.Instance.model:SetAccount(record.account)
  MobileFileDataManager.Instance:SetCommFileValue(CommonDefine.LocalSaveKeyCommon.Account, record.account, true)
  local serverId = record.serverId
  if nil ~= serverId and "" ~= serverId then
    local serverInfo = LoginMgr.Instance.model:GetServerInfoById(serverId)
    if serverInfo then
      LoginMgr.Instance.model:SetServerDataById(serverId)
      LoginServerSelectModel.Instance:RecordRecentServerId(serverId)
    else
      Alert.ShowStr("服务器不存在或未在列表中，已仅回填账号")
    end
  end
  self:CloseAccountList()
end

function LoginAccountListController:BeginUploadAccountRecord(record)
  if not (record and record.account) or record.account == "" then
    return
  end
  if LoginAccountListModel.Instance:IsUploading() then
    return
  end
  UIManager.Instance:Reopen(Urls.LoginAccountNoteInputView, record)
end

function LoginAccountListController:ConfirmUploadWithNote(record, note)
  if not (record and record.account) or record.account == "" then
    return
  end
  local trimmed = note or ""
  if type(trimmed) == "string" then
    trimmed = trimmed:match("^%s*(.-)%s*$") or ""
  else
    trimmed = tostring(trimmed)
  end
  local minLen = LoginAccountListHttpUtils.GetNoteMinLength()
  if minLen > StrUtils.GetCharLen(trimmed) then
    Alert.ShowStr(string.format("说明至少需要%d个字符", minLen))
    return
  end
  local uploadRecord = {
    account = record.account,
    serverId = record.serverId,
    serverName = record.serverName,
    lastLoginTime = record.lastLoginTime or os.time(),
    note = trimmed
  }
  self:UploadAccountRecord(uploadRecord)
end

function LoginAccountListController:UploadAccountRecord(record)
  local model = LoginAccountListModel.Instance
  if not (record and record.account) or record.account == "" then
    return
  end
  if model:IsUploading() then
    return
  end
  local minLen = LoginAccountListHttpUtils.GetNoteMinLength()
  local note = record.note or ""
  if type(note) == "string" then
    note = note:match("^%s*(.-)%s*$") or ""
  end
  if minLen > StrUtils.GetCharLen(note) then
    Alert.ShowStr(string.format("说明至少需要%d个字符", minLen))
    return
  end
  record.note = note
  model:SetUploading(true)
  self:Notify(NotifyId.OnLoginAccountListChanged)
  TaskMgr.Instance.Fork(function()
    local baseRevision = model:GetCloudRevision()
    local okGet, getData = LoginAccountListHttpUtils.GetAccounts()
    if okGet and getData then
      model:SetCloudAccountList(getData.accounts, getData.revision)
      baseRevision = getData.revision
    end
    local okPut, putData, errPut, httpCode, bizCode = LoginAccountListHttpUtils.PostAccountItem(baseRevision, record, UploadedBy)
    model:SetUploading(false)
    if not okPut then
      if putData and putData.accounts then
        model:SetCloudAccountList(putData.accounts, putData.revision)
      end
      if 40001 == bizCode then
        Alert.ShowStr(string.format("说明至少需要%d个字符", minLen))
      elseif 40901 == bizCode or 409 == httpCode then
        Alert.ShowStr("云列表刚被他人更新，请再点一次上传")
      else
        Alert.ShowStr("上传云账号失败: " .. tostring(errPut or "unknown"))
      end
      self:Notify(NotifyId.OnLoginAccountListChanged)
      return
    end
    if putData and putData.accounts and #putData.accounts > 0 then
      model:SetCloudAccountList(putData.accounts, putData.revision)
    else
      local okRefresh, refreshData = LoginAccountListHttpUtils.GetAccounts()
      if okRefresh and refreshData then
        model:SetCloudAccountList(refreshData.accounts, refreshData.revision)
      elseif putData then
        model:SetCloudAccountList(putData.accounts or {}, putData.revision)
      end
    end
    model:MarkLocalUploaded(record)
    Alert.ShowStr("已上传到云端")
    self:Notify(NotifyId.OnLoginAccountListChanged)
  end)
end

function LoginAccountListController:DeleteCloudAccountRecord(record)
  local model = LoginAccountListModel.Instance
  if not (record and record.account) or record.account == "" then
    return
  end
  if model:IsUploading() then
    return
  end
  model:SetUploading(true)
  self:Notify(NotifyId.OnLoginAccountListChanged)
  TaskMgr.Instance.Fork(function()
    local baseRevision = model:GetCloudRevision()
    local okGet, getData = LoginAccountListHttpUtils.GetAccounts()
    if okGet and getData then
      model:SetCloudAccountList(getData.accounts, getData.revision)
      baseRevision = getData.revision
    end
    local okDel, delData, errDel, httpCode, bizCode = LoginAccountListHttpUtils.DeleteAccountItem(baseRevision, record.account, record.serverId, UploadedBy)
    model:SetUploading(false)
    if not okDel then
      if delData and delData.accounts then
        model:SetCloudAccountList(delData.accounts, delData.revision)
      end
      if 40901 == bizCode or 409 == httpCode then
        Alert.ShowStr("云列表刚被他人更新，请再删一次")
      else
        Alert.ShowStr("删除云账号失败: " .. tostring(errDel or "unknown"))
      end
      self:Notify(NotifyId.OnLoginAccountListChanged)
      return
    end
    model:SetCloudAccountList(delData.accounts, delData.revision)
    Alert.ShowStr("已从云端删除")
    self:Notify(NotifyId.OnLoginAccountListChanged)
  end)
end

function LoginAccountListController:RecordLocalAfterLoginSuccess()
  if SdkMgr.Instance:IsSdkLogin() then
    return
  end
  local loginModel = LoginMgr.Instance.model
  local account = loginModel.account
  if not account or "" == account then
    account = loginModel:GetLocalCacheAccount()
  end
  if not account or "" == account then
    return
  end
  local serverId = loginModel.serverId
  local serverInfo = loginModel:GetServerInfoById(serverId)
  local serverName = serverInfo and serverInfo.name or ""
  LoginAccountListModel.Instance:LoadLocalAccountListFromStorage()
  LoginAccountListModel.Instance:RecordLocal(account, serverId, serverName)
end

return LoginAccountListController
