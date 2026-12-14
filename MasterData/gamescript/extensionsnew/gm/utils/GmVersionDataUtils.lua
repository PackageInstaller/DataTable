local GmVersionDataUtils = {}
local VERSION_CHECK_INTERVAL = 300
local SVN_CMD_TIMEOUT_MS = 2000
local REMINDER_ENABLE_KEY = "GmQueryVersionDataReminderEnable"
local VERSION_COMPARE_KEYS = {
  "svn",
  "resource",
  "share",
  "server"
}
local CN_LANG_KEYS = {
  "客户端配置",
  "服务端配置"
}
local SERVER_RES_DIR = "Tools/ConvertData/data/Server/res"
GmVersionDataUtils._versionData = nil
GmVersionDataUtils._serverVersionCallback = nil
GmVersionDataUtils._reminderEnabled = nil
GmVersionDataUtils._tipsPanelUid = nil
GmVersionDataUtils._versionCheckTimer = nil

function GmVersionDataUtils.GetClientSvnVersion()
  if not ApplicationUtils.is_editor_mode() then
    return "", "", "", "", ""
  end
  local ok, currentOutput, latestOutput = pcall(function()
    return GmVersionDataUtils._RunSvnInfo("info"), GmVersionDataUtils._RunSvnInfo("info -r HEAD")
  end)
  if not ok then
    Logger.Warn("GmVersionDataUtils: 获取Unity工程SVN版本失败", tostring(currentOutput))
    return "", "", "", "", ""
  end
  local currentVersion = currentOutput:match("Last Changed Rev:%s*(%d+)") or ""
  local latestVersion = latestOutput:match("Last Changed Rev:%s*(%d+)") or ""
  local resOutput = GmVersionDataUtils._RunSvnInfo("info " .. SERVER_RES_DIR)
  local rawVersion = resOutput:match("Last Changed Rev:%s*(%d+)") or ""
  local resHeadOutput = GmVersionDataUtils._RunSvnInfo("info -r HEAD " .. SERVER_RES_DIR)
  local rawHeadVersion = resHeadOutput:match("Last Changed Rev:%s*(%d+)") or ""
  local branch = GmVersionDataUtils._ParseSvnBranch(currentOutput)
  return currentVersion, latestVersion, rawVersion, rawHeadVersion, branch
end

function GmVersionDataUtils._RunSvnInfo(arguments)
  local projectPath = CS.System.IO.Path.GetDirectoryName(CS.UnityEngine.Application.dataPath)
  local startInfo = CS.System.Diagnostics.ProcessStartInfo()
  startInfo.FileName = "svn"
  startInfo.Arguments = arguments
  startInfo.WorkingDirectory = projectPath
  startInfo.UseShellExecute = false
  startInfo.RedirectStandardOutput = true
  startInfo.RedirectStandardError = true
  startInfo.CreateNoWindow = true
  local okStart, process = pcall(function()
    return CS.System.Diagnostics.Process.Start(startInfo)
  end)
  if not okStart or not process then
    Logger.Warn("GmVersionDataUtils: svn 启动失败", arguments, projectPath)
    return ""
  end
  local exited = process:WaitForExit(SVN_CMD_TIMEOUT_MS)
  if not exited then
    process:Kill()
    Logger.Warn("GmVersionDataUtils: svn 执行超时", arguments)
  end
  local okOutput, output = pcall(function()
    return process.StandardOutput:ReadToEnd()
  end)
  if not okOutput then
    output = ""
  end
  local okErr, errOutput = pcall(function()
    return process.StandardError:ReadToEnd()
  end)
  if not okErr then
    errOutput = ""
  end
  local ok, exitCode = pcall(function()
    return process.ExitCode
  end)
  process:Close()
  if not ok or 0 ~= exitCode then
    Logger.Warn("GmVersionDataUtils: svn 执行失败", arguments, projectPath, tostring(errOutput))
    return ""
  end
  if (nil == output or "" == output) and nil ~= errOutput and "" ~= errOutput then
    Logger.Warn("GmVersionDataUtils: svn 无输出，stderr:", arguments, projectPath, tostring(errOutput))
  end
  return tostring(output or "")
end

function GmVersionDataUtils._ParseSvnBranch(output)
  output = output or ""
  local url = output:match("Relative URL:%s*(%S+)") or output:match([[

URL:%s*(%S+)]]) or ""
  local branch = url:match("/branches/([^/]+)")
  if branch then
    return branch
  end
  if url:match("/trunk") then
    return "trunk"
  end
  return url:match("([^/]+)$") or ""
end

function GmVersionDataUtils._GetHeadVersionOfRevision(revision)
  local infoOutput = GmVersionDataUtils._RunSvnInfo(string.format("info -r %d %s", math.floor(revision or 0), SERVER_RES_DIR))
  if "" == infoOutput then
    return nil
  end
  return infoOutput:match("Last Changed Rev:%s*(%d+)")
end

function GmVersionDataUtils._ReqServerVersion(callback)
  if GmVersionDataUtils._serverVersionCallback then
    return
  end
  GmVersionDataUtils._serverVersionCallback = callback
  ProtoManager.Instance.GmRequest:OnGmCommandBySend("QueryServerVersion", {})
end

function GmVersionDataUtils.OnQueryServerVersionNotice(data)
  local callback = GmVersionDataUtils._serverVersionCallback
  GmVersionDataUtils._serverVersionCallback = nil
  if callback then
    callback(data and data.data)
  end
end

function GmVersionDataUtils._ParseVersionEntry(entry)
  entry = entry or {}
  return {
    version = tostring(entry.version or ""),
    branch = tostring(entry.branch or ""),
    isDirty = entry.isDirty == true
  }
end

function GmVersionDataUtils._ParseServerVersion(data, localBranch)
  data = data or {}
  local resource = GmVersionDataUtils._ParseVersionEntry(data.resource)
  if resource.version and resource.version:match("^%d+$") and nil ~= localBranch and "" ~= localBranch and localBranch == resource.branch then
    resource.version = GmVersionDataUtils._GetHeadVersionOfRevision(tonumber(resource.version)) or ""
  end
  local share = GmVersionDataUtils._ParseVersionEntry(data.share)
  local server = GmVersionDataUtils._ParseVersionEntry(data.server)
  return {
    resource = resource,
    share = share,
    server = server
  }
end

function GmVersionDataUtils._CollectClientVersion()
  local currentVersion, _, rawVersion, rawHeadVersion, branch = GmVersionDataUtils.GetClientSvnVersion()
  local isDirty = "" ~= rawVersion and "" ~= rawHeadVersion and rawVersion ~= rawHeadVersion
  return {
    svn = {
      version = currentVersion,
      rawVersion = rawVersion,
      rawHeadVersion = rawHeadVersion,
      branch = branch,
      isDirty = isDirty
    }
  }
end

function GmVersionDataUtils._FetchAllVersions(callback)
  local versionData = GmVersionDataUtils._CollectClientVersion()
  GmVersionDataUtils._ReqServerVersion(function(serverVersion)
    local addtionData = GmVersionDataUtils._ParseServerVersion(serverVersion, versionData.svn and versionData.svn.branch)
    local clientSvn = versionData.svn or {}
    local serverResource = addtionData.resource
    if serverResource then
      local clientBranch = clientSvn.branch or ""
      if "" ~= clientBranch and clientBranch == (serverResource.branch or "") and "" ~= clientSvn.rawHeadVersion and "" ~= serverResource.version then
        serverResource.isDirty = clientSvn.rawHeadVersion ~= serverResource.version
      else
        serverResource.isDirty = false
      end
    end
    for key, value in pairs(addtionData) do
      versionData[key] = value
    end
    if callback then
      callback(versionData)
    end
  end)
end

function GmVersionDataUtils.IsReminderEnabled()
  if GmVersionDataUtils._reminderEnabled == nil then
    GmVersionDataUtils._reminderEnabled = 1 == CS.UnityEngine.PlayerPrefs.GetInt(REMINDER_ENABLE_KEY, 1)
  end
  return GmVersionDataUtils._reminderEnabled
end

function GmVersionDataUtils.SetReminderEnabled(enabled)
  GmVersionDataUtils._reminderEnabled = enabled and true or false
  CS.UnityEngine.PlayerPrefs.SetInt(REMINDER_ENABLE_KEY, GmVersionDataUtils._reminderEnabled and 1 or 0)
  CS.UnityEngine.PlayerPrefs.Save()
end

function GmVersionDataUtils.ToggleReminder()
  local enabled = not GmVersionDataUtils.IsReminderEnabled()
  GmVersionDataUtils.SetReminderEnabled(enabled)
  return enabled
end

function GmVersionDataUtils.GetVersionData()
  return GmVersionDataUtils._versionData
end

function GmVersionDataUtils.CheckVersionMatch(isForce)
  GmVersionDataUtils._FetchAllVersions(function(latestVersion)
    local mismatchKeyCount = GmVersionDataUtils._GetMismatchKeys(latestVersion)
    GmVersionDataUtils._versionData = latestVersion
    if mismatchKeyCount > 0 or isForce then
      Logger.Info("GmVersionDataUtils: 版本不匹配\n", GmVersionDataUtils.BuildVersionDesc(latestVersion))
      GmVersionDataUtils.ShowVersionTips(latestVersion, mismatchKeyCount > 0)
    end
  end)
end

function GmVersionDataUtils.StartVersionCheck()
  GmVersionDataUtils.StopVersionCheck()
  if not ApplicationUtils.is_open_gm() then
    return
  end
  GmVersionDataUtils._versionData = nil
  GmVersionDataUtils._versionCheckTimer = TimerManager.Instance:CreateTimer(10, 1, function()
    if GmVersionDataUtils.IsReminderEnabled() then
      GmVersionDataUtils.CheckVersionMatch()
    end
    GmVersionDataUtils._versionCheckTimer = TimerManager.Instance:CreateTimer(VERSION_CHECK_INTERVAL, -1, function()
      if GmVersionDataUtils.IsReminderEnabled() then
        GmVersionDataUtils.CheckVersionMatch()
      end
    end)
  end)
end

function GmVersionDataUtils.StopVersionCheck()
  if GmVersionDataUtils._versionCheckTimer then
    TimerManager.Instance:StopTimer(GmVersionDataUtils._versionCheckTimer)
    GmVersionDataUtils._versionCheckTimer = nil
  end
end

function GmVersionDataUtils.ResetVersionCheck()
  GmVersionDataUtils.StopVersionCheck()
  GmVersionDataUtils.StartVersionCheck()
end

function GmVersionDataUtils._GetMismatchKeys(latestVersion)
  local mismatchKeyCount = 0
  for _, key in ipairs(VERSION_COMPARE_KEYS) do
    local versionData = latestVersion[key] or {}
    local isDirty = versionData.isDirty
    if isDirty then
      mismatchKeyCount = mismatchKeyCount + 1
    end
  end
  local svnData = latestVersion.svn or {}
  local resourceData = latestVersion.resource or {}
  if svnData.rawVersion ~= "" and "" ~= resourceData.version and "" ~= svnData.branch and svnData.branch == resourceData.branch and svnData.rawVersion ~= resourceData.version then
    mismatchKeyCount = mismatchKeyCount + 1
  end
  return mismatchKeyCount
end

function GmVersionDataUtils.BuildVersionDesc(versionData)
  print("[GmVersionDataUtils]: 获取版本", table.tostring(versionData))
  versionData = versionData or {}
  local finStr = ""
  for keyId, key in ipairs(VERSION_COMPARE_KEYS) do
    local tmpStr = ""
    local entryData = versionData[key] or {}
    local isDirty = entryData.isDirty
    tmpStr = LT.Textf("GMNowVersionShow", CN_LANG_KEYS[keyId] or key, entryData.rawVersion or entryData.version or "", entryData.branch or "")
    if isDirty then
      tmpStr = string.format("%s%s", tmpStr, LT.Text("GMNowVersionShowDirty"))
    end
    finStr = string.format("%s%s\n", finStr, tmpStr)
  end
  return finStr .. "\n"
end

function GmVersionDataUtils.ShowVersionTips(versionData, isDirty)
  if UIPopTipsDataUtils.ShallTipRemind("GMVersionCheckTips") then
    return
  end
  local tipTid = "GMVersionCheckTips"
  local descRaw = DT.TipsType[tipTid] and DT.TipsType[tipTid].Desc
  local versionDesc = GmVersionDataUtils.BuildVersionDesc(versionData)
  local desc = isDirty and LT.Textf(descRaw, versionDesc) or versionDesc
  GmVersionDataUtils._CloseLastTipsPanel()
  local panel = Alert.Show(tipTid, nil, nil, nil, desc)
  GmVersionDataUtils._tipsPanelUid = panel and panel.windowUid
end

function GmVersionDataUtils._CloseLastTipsPanel()
  local windowUid = GmVersionDataUtils._tipsPanelUid
  GmVersionDataUtils._tipsPanelUid = nil
  if windowUid then
    UIManager.Instance:CloseByWindowId(windowUid)
  end
end

return GmVersionDataUtils
