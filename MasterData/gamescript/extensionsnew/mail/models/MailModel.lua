local tableInsert = table.insert
local tableSort = table.sort
local tableRemove = table.remove
local MailModel = NewClass("MailModel", BaseModel)

function MailModel:OnInit()
  self:OnReset()
  EventMgr.Instance.OnMailSyncEvent:RegisterEvent(System.fn(self, self._OnSyncMails))
end

function MailModel:OnReset()
  self.allMailMap = {}
  self.mailList = {}
  self.surveyMailMap = {}
  self.surveyMailList = {}
  self.treasureMailList = {}
  self.notReadMails = {}
  self.inboxDisplayList = nil
  self.mailLoadedPage = 0
  self.mailNoMore = false
  self.mailLoading = false
  self.mailTotal = nil
  self.treasureMailLoadedPage = 0
  self.treasureMailNoMore = false
  self.treasureMailLoading = false
  self.selectMailUid = nil
  self.selectMailIndex = nil
  self.selectTreasureMailUid = nil
  self.selectTreasureMailIndex = nil
  self.treasureRedState = MailDataUtils.TreasureRedState.NotRed
  self.maxNum = 100
  self.showGetCollectMailAnim = false
  self.inboxDirty = true
  self.treasureDirty = true
end

function MailModel:CheckChosenEmpty()
  return self.selectMailUid ~= nil
end

function MailModel:CheckTreasureChosenEmpty()
  return self.selectTreasureMailUid ~= nil
end

function MailModel:HasMailNotRead()
  return table.next(self.notReadMails) ~= nil
end

function MailModel:HasReadMailNum()
  local num = 0
  for _, mail in ipairs(self.mailList) do
    if mail and mail:IsRead() and not mail:IsClientSurvey() then
      num = num + 1
    end
  end
  return num
end

function MailModel:GetMail(uid)
  if not uid then
    return
  end
  return self.allMailMap[uid] or self.surveyMailMap[uid]
end

function MailModel:GetQuantityShow(list, textKey)
  local surveyNum = self.surveyMailList and #self.surveyMailList or 0
  local listNum
  if type(self.mailTotal) == "number" then
    listNum = self.mailTotal + surveyNum
  else
    listNum = list and #list or 0
    if 0 == listNum then
      listNum = #self:GetMailList()
    end
  end
  return LT.Textf(textKey, listNum, self.maxNum)
end

function MailModel:IsEmpyMailBox(list)
  return not list or table.next(list) == nil
end

function MailModel:IsMailRead(uid)
  local mail = self:GetMail(uid)
  if not mail then
    return true
  end
  return mail:IsRead()
end

function MailModel:HasAttachment(uid)
  local mail = self:GetMail(uid)
  return mail and mail:HasAttachment()
end

function MailModel:IsClientSurveyMail(uid)
  local mail = self:GetMail(uid)
  return mail and mail:IsClientSurvey()
end

function MailModel:CanReceiveAttachment(uid)
  local mail = self:GetMail(uid)
  return mail and mail:CanReceiveAttachment()
end

function MailModel:GetAttachments(uid)
  local mail = self:GetMail(uid)
  if not mail then
    return {}
  end
  return mail:GetItemList()
end

function MailModel:GetMailList()
  if self.inboxDisplayList then
    return self.inboxDisplayList
  end
  return self:_RebuildInboxDisplayList()
end

function MailModel:_InvalidateInboxDisplayList()
  self.inboxDisplayList = nil
end

function MailModel:_RebuildInboxDisplayList()
  local list = {}
  for _, mail in ipairs(self.surveyMailList) do
    tableInsert(list, mail)
  end
  for _, mail in ipairs(self.mailList) do
    tableInsert(list, mail)
  end
  self.inboxDisplayList = list
  return list
end

function MailModel:GetTreasureMailList()
  return self.treasureMailList
end

function MailModel:GetSelectedMail()
  return self:GetMail(self.selectMailUid)
end

function MailModel:GetSelectedTreasureMail()
  return self:GetMail(self.selectTreasureMailUid)
end

function MailModel:GetSelectMailIndex()
  return self.selectMailIndex
end

function MailModel:GetSelectTreasureMailIndex()
  return self.selectTreasureMailIndex
end

function MailModel:GetTreasureRedState()
  return self.treasureRedState
end

function MailModel:ShouldShowGetCollectMailAnim()
  return self.showGetCollectMailAnim
end

function MailModel:CanMailLoadMore()
  if self.mailLoading then
    return false
  end
  if self.mailNoMore then
    return false
  end
  if self.mailTotal and #self.mailList >= self.mailTotal then
    return false
  end
  return self.mailLoadedPage >= 1
end

function MailModel:CanTreasureMailLoadMore()
  if self.treasureMailLoading then
    return false
  end
  if self.treasureMailNoMore then
    return false
  end
  return self.treasureMailLoadedPage >= 1
end

function MailModel:IsInboxDirty()
  return self.inboxDirty == true
end

function MailModel:IsTreasureDirty()
  return self.treasureDirty == true
end

function MailModel:HasInboxLoaded()
  return self.mailLoadedPage >= 1
end

function MailModel:HasTreasureLoaded()
  return self.treasureMailLoadedPage >= 1
end

function MailModel:NeedReqInboxList()
  return self:IsInboxDirty() or not self:HasInboxLoaded()
end

function MailModel:NeedReqTreasureList()
  return self:IsTreasureDirty() or not self:HasTreasureLoaded()
end

function MailModel:MarkInboxDirty()
  self.inboxDirty = true
end

function MailModel:MarkTreasureDirty()
  self.treasureDirty = true
end

function MailModel:ClearInboxDirty()
  self.inboxDirty = false
end

function MailModel:ClearTreasureDirty()
  self.treasureDirty = false
end

function MailModel:_RemoveMapEntriesByList(list)
  if not list then
    return
  end
  for _, mail in ipairs(list) do
    if mail then
      local uid = mail:GetMailUid()
      if uid then
        self.allMailMap[uid] = nil
      end
    end
  end
end

function MailModel:ClearInboxServerMails()
  self:_RemoveMapEntriesByList(self.mailList)
  self.mailList = {}
  self:ClearMailPagination()
  self:_InvalidateInboxDisplayList()
end

function MailModel:ClearMailPagination()
  self.mailLoadedPage = 0
  self.mailNoMore = false
  self.mailLoading = false
  self.mailTotal = nil
end

function MailModel:SetMailLoading(loading)
  self.mailLoading = loading
end

function MailModel:SetMailLoadedPage(page)
  self.mailLoadedPage = page
end

function MailModel:ApplyMailPageMeta(noMore, total)
  if type(total) == "number" then
    self.mailTotal = total
  end
  if noMore then
    self.mailNoMore = true
    return
  end
  if self.mailTotal and #self.mailList >= self.mailTotal then
    self.mailNoMore = true
    return
  end
  self.mailNoMore = false
end

function MailModel:SetSelectMailUid(uid)
  self.selectMailUid = uid
end

function MailModel:SetSelectMailIndex(index)
  self.selectMailIndex = index
end

function MailModel:SetSelectTreasureMailIndex(index)
  self.selectTreasureMailIndex = index
end

function MailModel:SetSelectTreasureMailUid(uid)
  self.selectTreasureMailUid = uid
end

function MailModel:SetMailHasRead(uid)
  if not uid then
    return
  end
  if self.notReadMails[uid] then
    self.notReadMails[uid] = nil
  end
end

function MailModel:ClearTreasureMailPagination()
  self.treasureMailLoadedPage = 0
  self.treasureMailNoMore = false
  self.treasureMailLoading = false
end

function MailModel:SetTreasureMailLoading(loading)
  self.treasureMailLoading = loading
end

function MailModel:SetTreasureMailLoadedPage(page)
  self.treasureMailLoadedPage = page
end

function MailModel:SetTreasureMailNoMore(noMore)
  self.treasureMailNoMore = noMore
end

function MailModel:SetTreasureRedState(state)
  if not state then
    return
  end
  self.treasureRedState = state
end

function MailModel:SetShowCollectMailAnim(bool)
  self.showGetCollectMailAnim = bool
end

function MailModel:HasTreasureRed()
  if self.treasureRedState == MailDataUtils.TreasureRedState.NotRed then
    return false
  end
  return RedPointDataUtils.GetRedPointState(RedPointDataUtils.RedType.TreasureMail) == RedPointDataUtils.RedAttrType.Red
end

function MailModel:ResetAndMergeMailPage(serverDatas)
  self:_RemoveMapEntriesByList(self.mailList)
  self.mailList = {}
  self:_InvalidateInboxDisplayList()
  self:MergeMailsFromServer(self.mailList, serverDatas)
end

function MailModel:ResetTreasureMailList(serverDatas)
  self:_RemoveMapEntriesByList(self.treasureMailList)
  self.treasureMailList = {}
  self:MergeMailsFromServer(self.treasureMailList, serverDatas)
end

function MailModel:MergeMailsFromServer(list, serverDatas)
  if not list or not serverDatas then
    return
  end
  for _, serverMail in ipairs(serverDatas) do
    if serverMail and serverMail.mailUid then
      local uid = serverMail.mailUid
      local mail = self.allMailMap[uid]
      if mail then
        mail:UpdateData(serverMail)
      else
        mail = MailMO()
        mail:UpdateData(serverMail)
        self.allMailMap[uid] = mail
        tableInsert(list, mail)
      end
    end
  end
  if list == self.mailList then
    self:_InvalidateInboxDisplayList()
  end
end

function MailModel:UpdateMails(serverDatas)
  if not serverDatas then
    return
  end
  for _, serverMail in pairs(serverDatas) do
    if serverMail then
      local uid = serverMail.mailUid
      local mail = uid and self.allMailMap[uid]
      if mail then
        mail:UpdateData(serverMail)
      else
        mail = MailMO()
        mail:UpdateData(serverMail)
        self.allMailMap[uid] = mail
        self:AddMailToList(mail)
      end
    end
  end
end

function MailModel:ApplySurveyMails(surveyMailsTable)
  self.surveyMailMap = {}
  self.surveyMailList = {}
  if not surveyMailsTable then
    self:_InvalidateInboxDisplayList()
    return
  end
  for _, serverMail in pairs(surveyMailsTable) do
    if serverMail and serverMail.mailUid then
      local mail = MailMO()
      mail:UpdateData(serverMail)
      self.surveyMailMap[serverMail.mailUid] = mail
      tableInsert(self.surveyMailList, mail)
    end
  end
  tableSort(self.surveyMailList, function(a, b)
    local tsA = a:GetTimeStamp() or 0
    local tsB = b:GetTimeStamp() or 0
    if tsA ~= tsB then
      return tsA > tsB
    end
    return (a:GetMailUid() or "") < (b:GetMailUid() or "")
  end)
  self:_InvalidateInboxDisplayList()
end

function MailModel:InsertServerMailsAtFront(serverDatas)
  if not serverDatas then
    return
  end
  local changed = false
  for _, serverMail in pairs(serverDatas) do
    if serverMail and serverMail.mailUid then
      local uid = serverMail.mailUid
      local mail = self.allMailMap[uid]
      if mail then
        mail:UpdateData(serverMail)
      else
        mail = MailMO()
        mail:UpdateData(serverMail)
        self.allMailMap[uid] = mail
        tableInsert(self.mailList, 1, mail)
        self:_IncrementMailTotal()
        changed = true
      end
    end
  end
  if changed then
    self:_InvalidateInboxDisplayList()
  end
end

function MailModel:_DecrementMailTotal()
  if type(self.mailTotal) == "number" and self.mailTotal > 0 then
    self.mailTotal = self.mailTotal - 1
  end
end

function MailModel:_IncrementMailTotal()
  if type(self.mailTotal) == "number" then
    self.mailTotal = self.mailTotal + 1
  end
end

function MailModel:AddMailToList(mailData)
  if not mailData then
    return
  end
  local addToTreasureMails = mailData:IsCollection() and mailData:IsRead()
  if addToTreasureMails then
    table.insert(self.treasureMailList, mailData)
  else
    table.insert(self.mailList, mailData)
    self:_IncrementMailTotal()
    self:_InvalidateInboxDisplayList()
  end
end

function MailModel:RemoveMail(mailUid)
  if not mailUid then
    return
  end
  self.allMailMap[mailUid] = nil
  if self.surveyMailMap then
    self.surveyMailMap[mailUid] = nil
  end
  self:RemoveFromList(self.mailList, mailUid)
  self:RemoveFromList(self.treasureMailList, mailUid)
  self:RemoveFromList(self.surveyMailList, mailUid)
end

function MailModel:RemoveFromList(list, mailUid)
  if not list or not mailUid then
    return
  end
  local index
  for _index, mailData in ipairs(list) do
    if mailData and mailData:GetMailUid() == mailUid then
      index = _index
      break
    end
  end
  if index then
    tableRemove(list, index)
    if list == self.mailList then
      self:_DecrementMailTotal()
      self:_InvalidateInboxDisplayList()
    elseif list == self.surveyMailList then
      self:_InvalidateInboxDisplayList()
    end
  end
end

function MailModel:OnDeleteMailSuccess(mail)
  if not mail then
    return
  end
  local uid = mail:GetMailUid()
  local isCollection = mail:IsCollection()
  self:RemoveMail(uid)
  if isCollection then
    self:MarkTreasureDirty()
  else
    self:MarkInboxDirty()
  end
end

function MailModel:MoveToTreasureMails(mail)
  if mail:IsRead() and mail:IsCollection() then
    mail:SetValidTime(nil)
    local uid = mail:GetMailUid()
    self:RemoveFromList(self.mailList, uid)
    local inTreasure = false
    for _, treasureMail in ipairs(self.treasureMailList) do
      if treasureMail and treasureMail:GetMailUid() == uid then
        inTreasure = true
        break
      end
    end
    if not inTreasure then
      tableInsert(self.treasureMailList, mail)
    end
  end
end

function MailModel:UpdateNotReadMails()
  self.notReadMails = {}
  for _, mail in ipairs(self:GetMailList()) do
    if mail and not mail:IsRead() then
      self.notReadMails[mail:GetMailUid()] = true
    end
  end
end

function MailModel:_OnSyncMails(data)
  if not data then
    return
  end
  local hasAdd = data.add and table.next(data.add) ~= nil
  local hasDel = data.del and nil ~= table.next(data.del)
  if hasAdd then
    self:InsertServerMailsAtFront(data.add)
  end
  if hasDel then
    for _, uid in ipairs(data.del) do
      self:RemoveMail(uid)
    end
  end
  if hasAdd or hasDel then
    self:MarkInboxDirty()
    self:_InvalidateInboxDisplayList()
  end
  if hasDel then
    self:MarkTreasureDirty()
  end
  self:UpdateNotReadMails()
  self:LocalNotify(NotifyId.OnChangeMailData)
end

function MailModel:ApplyReadMailResult(svrData, mail)
  if not mail then
    return
  end
  self:UpdateMails({svrData})
  if not mail:HasAttachment() then
    mail:SetRead(true)
    self:SetMailHasRead(mail:GetMailUid())
  end
  mail:SetHasDetail(true)
end

function MailModel:ApplyClientSurveyRead(uid)
  local mail = self:GetMail(uid)
  if not mail then
    return
  end
  mail:SetHasDetail(true)
  mail:SetRead(true)
  MailDataUtils.SetReadSurveyCache(uid)
  self:SetMailHasRead(uid)
end

function MailModel:ApplyGetAttachmentResult(mail)
  if not mail then
    return
  end
  mail:SetRead(true)
  self:SetMailHasRead(mail:GetMailUid())
  if mail:IsCollection() then
    mail:SetValidTime(nil)
    self:MoveToTreasureMails(mail)
    self:SetSelectMailUid()
    self:SetTreasureRedState(MailDataUtils.TreasureRedState.ShouldShowRed)
    self:SetShowCollectMailAnim(true)
    self:MarkTreasureDirty()
  end
  self:MarkInboxDirty()
  self:UpdateNotReadMails()
end

function MailModel:UpdateMailAttachments(mailUid, attachments)
  local hasAttachment = self:HasAttachment(mailUid)
  local hasMailRead = self:IsMailRead(mailUid)
  local hasReceived = hasAttachment and hasMailRead
  if not attachments then
    return
  end
  for index, data in ipairs(attachments) do
    if data then
      data.received = hasReceived
    end
    if not data.uid then
      data.uid = index
    end
  end
end

return MailModel
