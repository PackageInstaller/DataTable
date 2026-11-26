local this = {}

function this:req_playerCustomData(data, callback)
  L_Net:sendMessage(MsgGenCode.CSProtoPlayerCustomData, data, function(rsp, errcode)
    if callback ~= nil then
      callback(rsp, errcode)
    end
    if errcode == L_Const.errorCode.ErrCodeSucc then
      self:call(self.event.creatPlayerModOver)
    end
  end)
end

function this:setUrlData(urlData)
  self.cacheUrlData = urlData
end

function this:reqPlayerCustomData(name, sex, cb, failCb)
  local luaUrlData = {}
  for k, v in pairs(self.cacheUrlData) do
    luaUrlData[k] = v
  end
  local avatarData = L_PlayerStore:getDefaultData(sex)
  local data = {
    name = name,
    wardrobe_info = self:transitionDataToServer(avatarData, luaUrlData)
  }
  self:req_playerCustomData(data, function(rspData, errorCode)
    if errorCode == L_Const.errorCode.ErrCodeSucc then
      if cb then
        cb()
      end
    elseif failCb then
      failCb()
    end
  end)
end

function this:transitionDataToServer(avatarData, urlData)
  local serverData = {}
  serverData.parts = {}
  serverData.sex = avatarData.Sex
  serverData.complexion = avatarData.Complexion
  for i, v in pairs(avatarData.PartInfoDict) do
    local partInfo = {}
    partInfo.type = i
    partInfo.id = v.id
    partInfo.colors = {}
    for j, k in pairs(v:GetColorIds()) do
      local colorInfo = {}
      colorInfo.index = j
      colorInfo.color_id = k
      table.insert(partInfo.colors, colorInfo)
    end
    partInfo.color_formular_ids = {}
    for j, k in pairs(v:GetColorFormulaIds()) do
      table.insert(partInfo.color_formular_ids, k)
    end
    table.insert(serverData.parts, partInfo)
  end
  serverData.avatars = {}
  if not string.isEmpty(urlData.headImgUrl) then
    local avatarPair = {}
    avatarPair.avatar_type = L_Const.screenShotType.hearHeadImg
    avatarPair.avatar_url = urlData.headImgUrl
    table.insert(serverData.avatars, avatarPair)
  end
  if not string.isEmpty(urlData.halfBodyUrl) then
    local avatarPair = {}
    avatarPair.avatar_type = L_Const.screenShotType.halfBodyImg
    avatarPair.avatar_url = urlData.halfBodyUrl
    table.insert(serverData.avatars, avatarPair)
  end
  if not string.isEmpty(urlData.battleHeadUrl) then
    local avatarPair = {}
    avatarPair.avatar_type = L_Const.screenShotType.battleHeadImg
    avatarPair.avatar_url = urlData.battleHeadUrl
    table.insert(serverData.avatars, avatarPair)
  end
  if not string.isEmpty(urlData.halfsHeadUrl) then
    local avatarPair = {}
    avatarPair.avatar_type = L_Const.screenShotType.halfsHeadImg
    avatarPair.avatar_url = urlData.halfsHeadUrl
    table.insert(serverData.avatars, avatarPair)
  end
  if not string.isEmpty(urlData.circleHeadUrl) then
    local avatarPair = {}
    avatarPair.avatar_type = L_Const.screenShotType.circleHeadImg
    avatarPair.avatar_url = urlData.circleHeadUrl
    table.insert(serverData.avatars, avatarPair)
  end
  if not string.isEmpty(urlData.paintUrl) then
    local avatarPair = {}
    avatarPair.avatar_type = L_Const.screenShotType.paintImg
    avatarPair.avatar_url = urlData.paintUrl
    table.insert(serverData.avatars, avatarPair)
  end
  if not string.isEmpty(urlData.bodyUrl) then
    local avatarPair = {}
    avatarPair.avatar_type = L_Const.screenShotType.bodyImg
    avatarPair.avatar_url = urlData.bodyUrl
    table.insert(serverData.avatars, avatarPair)
  end
  return serverData
end

return this
