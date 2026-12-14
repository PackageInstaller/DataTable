local MailMO = NewClass("MailMO")
local MAIL_TITLE_MAX_LEN = 22
local SERVER_FIELD_SETTERS = {
  mailUid = "SetMailUid",
  cfgTid = "SetCfgTid",
  title = "SetTitle",
  content = "SetContent",
  sender = "SetSender",
  ts = "SetTimeStamp",
  validTime = "SetValidTime",
  sign = "SetSign",
  read = "SetRead",
  collection = "SetCollection",
  isItem = "SetIsItem",
  itemList = "SetItemList",
  isClientSurvey = "SetIsClientSurvey",
  survey_id = "SetSurveyId",
  end_time = "SetEndTime",
  hasDetail = "SetHasDetail",
  cfgParam = "SetCfgParam"
}

function MailMO:ctor()
  self.mailUid = nil
  self.cfgTid = nil
  self.title = ""
  self.content = ""
  self.sender = ""
  self.ts = 0
  self.validTime = nil
  self.sign = ""
  self.read = false
  self.collection = false
  self.isItem = false
  self.itemList = {}
  self.isClientSurvey = false
  self.survey_id = nil
  self.end_time = nil
  self.hasDetail = false
  self.cfgParam = nil
end

function MailMO:UpdateData(data)
  if not data then
    return
  end
  for key, val in pairs(data) do
    local setterName = SERVER_FIELD_SETTERS[key]
    if setterName then
      self[setterName](self, val)
    end
  end
end

function MailMO:SetMailUid(val)
  if nil == val then
    return
  end
  self.mailUid = val
end

function MailMO:SetCfgTid(val)
  if nil == val then
    return
  end
  self.cfgTid = val
end

function MailMO:SetTitle(val)
  self.title = val or ""
end

function MailMO:SetContent(val)
  self.content = val or ""
end

function MailMO:SetSender(val)
  self.sender = val or ""
end

function MailMO:SetTimeStamp(val)
  if nil == val then
    return
  end
  self.ts = val
end

function MailMO:SetValidTime(val)
  self.validTime = val
end

function MailMO:SetSign(val)
  self.sign = val or ""
end

function MailMO:SetRead(val)
  if nil == val then
    return
  end
  self.read = val
end

function MailMO:SetCollection(val)
  if nil == val then
    return
  end
  self.collection = val
end

function MailMO:SetIsItem(val)
  if nil == val then
    return
  end
  self.isItem = val
end

function MailMO:SetItemList(val)
  if nil == val then
    return
  end
  self.itemList = val
end

function MailMO:SetIsClientSurvey(val)
  if nil == val then
    return
  end
  self.isClientSurvey = val
end

function MailMO:SetSurveyId(val)
  self.survey_id = val
end

function MailMO:SetEndTime(val)
  self.end_time = val
end

function MailMO:SetHasDetail(val)
  if nil == val then
    return
  end
  self.hasDetail = val
end

function MailMO:SetCfgParam(val)
  self.cfgParam = val
end

function MailMO:GetMailUid()
  return self.mailUid
end

function MailMO:GetCfgTid()
  return self.cfgTid
end

function MailMO:GetTitle()
  return self.title
end

function MailMO:GetContent()
  return self.content
end

function MailMO:GetSender()
  return self.sender
end

function MailMO:GetTimeStamp()
  return self.ts
end

function MailMO:GetValidTime()
  return self.validTime
end

function MailMO:GetSign()
  return self.sign
end

function MailMO:GetItemList()
  return self.itemList
end

function MailMO:GetSurveyId()
  return self.survey_id
end

function MailMO:GetEndTime()
  return self.end_time
end

function MailMO:GetCfgParam()
  return self.cfgParam
end

function MailMO:IsRead()
  return self.read
end

function MailMO:IsCollection()
  return self.collection
end

function MailMO:HasAttachment()
  return self.isItem
end

function MailMO:IsClientSurvey()
  return self.isClientSurvey
end

function MailMO:HasDetail()
  return self.hasDetail
end

function MailMO:CanReceiveAttachment()
  return self.isItem and not self.read
end

function MailMO:IsExpired()
  local now = TimeUtils.GetServerTime()
  if self.isClientSurvey and self.end_time then
    return now > self.end_time
  end
  if self.validTime and type(self.validTime) == "number" then
    return now > self.validTime
  end
  return false
end

function MailMO:_GetConfig()
  local tid = self:GetCfgTid()
  if not tid then
    return
  end
  return MailDataUtils.GetMailConfig(tid)
end

function MailMO:_ParseCfgParam()
  local rst = {}
  local cfgParam = self:GetCfgParam()
  if not cfgParam then
    return rst
  end
  for _, param in ipairs(cfgParam) do
    table.insert(rst, LT.Text(param))
  end
  return rst
end

function MailMO:GetDisplayTitle()
  local config = self:_GetConfig()
  if not config then
    return StrUtils.ReplacePlayerNamePlaceholder(LT.Text(self:GetTitle() or ""))
  end
  local params = self:GetCfgParam()
  local title
  if params and #params > 0 then
    title = LT.Textf(config.Name, table.unpack(self:_ParseCfgParam()))
  else
    title = LT.Text(config.Name)
  end
  return StrUtils.ReplacePlayerNamePlaceholder(title)
end

function MailMO:GetDisplayListTitle()
  local title = self:GetDisplayTitle()
  if not title then
    return
  end
  return StrUtils.TruncateTextForDisplay(title, MAIL_TITLE_MAX_LEN)
end

function MailMO:GetDisplayDesc()
  local params = self:GetCfgParam()
  local config = self:_GetConfig()
  local desc
  if config then
    if params and #params > 0 then
      desc = LT.Textf(config.Desc, table.unpack(self:_ParseCfgParam()))
    else
      desc = LT.Text(config.Desc)
    end
  else
    desc = LT.Text(self:GetContent() or "")
  end
  return StrUtils.ReplacePlayerNamePlaceholder(desc)
end

function MailMO:ParseDisplayText()
  local config = self:_GetConfig()
  if not config then
    return {
      {
        true,
        self:GetDisplayDesc() or ""
      }
    }
  end
  local pictures = {}
  if config.picture then
    local parsePic = string.split(config.picture, ",")
    for i = 1, #parsePic, 2 do
      pictures[parsePic[i]] = parsePic[i + 1]
    end
  end
  local desc = self:GetDisplayDesc() or ""
  local content = {}
  local strStart = 1
  local nextStart = 1
  local strEnd = 1
  local tmpPic, tmpText
  while strEnd <= string.len(desc) and table.next(pictures) do
    strEnd, nextStart, tmpPic = string.find(desc, "{(.-)}", strStart)
    if not strEnd then
      break
    end
    tmpText = string.sub(desc, strStart, strEnd - 1)
    if tmpText and "" ~= tmpText then
      if tmpPic and "" ~= tmpPic and not pictures[tmpPic] then
        tmpText = tmpText .. "{" .. tmpPic .. "}"
      end
      table.insert(content, {true, tmpText})
    end
    if tmpPic and "" ~= tmpPic and pictures[tmpPic] then
      table.insert(content, {
        false,
        pictures[tmpPic]
      })
    end
    strStart = nextStart + 1
  end
  if strStart and strStart < string.len(desc) then
    table.insert(content, {
      true,
      string.sub(desc, strStart) or ""
    })
  end
  return #content > 0 and content or {
    {
      true,
      desc or ""
    }
  }
end

function MailMO:GetDisplaySender(withPrefix)
  local publisher
  local config = self:_GetConfig()
  if not config then
    if not self:GetSender() then
      return
    end
    publisher = self:GetSender() or ""
  else
    publisher = LT.Text(config.Sender)
  end
  publisher = StrUtils.ReplacePlayerNamePlaceholder(LT.Text(publisher))
  if withPrefix then
    publisher = LT.Textf("Mail_Sender", publisher)
  end
  return publisher
end

function MailMO:GetTimeInfoText()
  return TimeUtils.TimestampToString(self:GetTimeStamp(), TimeUtils.TimeExactType.Minute)
end

function MailMO:GetLeftTimeText()
  local leftTime
  if self.isClientSurvey then
    if not self.end_time then
      return ""
    end
    leftTime = self.end_time - TimeUtils.GetServerTime()
  else
    local validTime = self:GetValidTime()
    if not validTime then
      return ""
    end
    if type(validTime) ~= "number" then
      Logger.ReportApusErrorS("【Mail】 Error mail valid time!", "uid:" .. tostring(self:GetMailUid()) .. ", validTime type:" .. type(validTime), TimeUtils.GetServerTime())
      return ""
    end
    leftTime = validTime
  end
  if leftTime <= 0 then
    return LT.Text("Mail_CountDown_Soon")
  end
  local d, h = TimeUtils.ConvertTime(leftTime)
  if d > 0 then
    return LT.Textf("Mail_CountDown_Day", d)
  elseif h >= 1 and h < 24 then
    return LT.Textf("Mail_CountDown_Hour", h)
  else
    return LT.Text("Mail_CountDown_Soon")
  end
end

return MailMO
