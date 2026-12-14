local MailController = NewClass("MailController", BaseController)

function MailController:OnInit()
end

function MailController:OnReset()
end

function MailController:_GetModel()
  return MailModel.Instance
end

function MailController:_LogMailPageResponse(protoName, page, svrData, list, noMore)
  local listCount = list and #list or 0
  local firstUid = listCount > 0 and list[1] and list[1].mailUid or nil
  local lastUid = listCount > 0 and list[listCount] and list[listCount].mailUid or nil
  Logger.Info("[MailPage] %s page=%s count=%s noMore=%s total=%s firstUid=%s lastUid=%s hasMailList=%s hasList=%s isArray=%s", protoName, tostring(page), tostring(listCount), tostring(noMore), tostring(svrData and svrData.total), tostring(firstUid), tostring(lastUid), tostring(svrData and svrData.mailList ~= nil), tostring(svrData and nil ~= svrData.list), tostring(svrData and svrData.mailList == nil and nil == svrData.list))
end

function MailController:_ReqMailPage(page, successCb, failCb)
  ProtoManager.Instance:ReqServer("GameRequest", "OnOpenEmail", function(svrData)
    local list, noMore, total = MailDataUtils.ParseMailPageData(svrData)
    self:_LogMailPageResponse("OnOpenEmail", page, svrData, list, noMore)
    if successCb then
      successCb(list, noMore, total)
    end
  end, function()
    if failCb then
      failCb()
    end
  end, page)
end

function MailController:_ReqTreasureMailPage(page, successCb, failCb)
  ProtoManager.Instance:ReqServer("GameRequest", "OnOpenCollectionEmail", function(svrData)
    local list, noMore = MailDataUtils.ParseTreasureMailPageData(svrData)
    self:_LogMailPageResponse("OnOpenCollectionEmail", page, svrData, list, noMore)
    if successCb then
      successCb(list, noMore)
    end
  end, function()
    if failCb then
      failCb()
    end
  end, page)
end

function MailController:_PrefetchMailListMoreIfNeeded()
  local model = self:_GetModel()
  if not model:CanMailLoadMore() then
    return
  end
  if model.mailLoadedPage >= 20 then
    model.mailNoMore = true
    return
  end
  self:ReqMailListMore()
end

function MailController:OpenMailView()
  UIManager.Instance:Reopen(Urls.MailView)
end

function MailController:OpenTreasureMailView()
  UIManager.Instance:Reopen(Urls.TreasureMailView)
end

function MailController:OpenMailIntroView()
  UIManager.Instance:Reopen(Urls.CommonillustrateView, LT.Text("Mail_Description_Title"), LT.Text("Mail_Description_Detail"))
end

function MailController:ReqMailData()
  local model = self:_GetModel()
  if model:NeedReqInboxList() then
    self:ReqMailList()
  else
    self:_RefreshSurveyMailsAndNotify()
  end
  if model:NeedReqTreasureList() then
    self:ReqTreasureMailList()
  else
    model:LocalNotify(NotifyId.OnChangeTreasureMailData)
  end
end

function MailController:_RefreshSurveyMailsAndNotify()
  local model = self:_GetModel()
  model:LocalNotify(NotifyId.OnChangeMailData)
  model:LocalNotify(NotifyId.OnMailListLoaded)
  SdkMgr.Instance:GetSurveyList(function(succ, surveyList)
    MailDataUtils.OnHandleSurveyData(succ, surveyList)
    model:ApplySurveyMails(DataCenter.mailData.surveyMails)
    model:UpdateNotReadMails()
    model:LocalNotify(NotifyId.OnChangeMailData)
  end)
end

function MailController:ReqMailList()
  local model = self:_GetModel()
  model:ClearMailPagination()
  model:SetMailLoading(true)
  EventMgr.Instance.OpenReqMask:Dispatch()
  self:_ReqMailPage(1, function(list, noMore, total)
    model:SetMailLoading(false)
    model:ResetAndMergeMailPage(list)
    model:SetMailLoadedPage(1)
    model:ApplyMailPageMeta(noMore, total)
    model:ClearInboxDirty()
    SdkMgr.Instance:GetSurveyList(function(succ, surveyList)
      MailDataUtils.OnHandleSurveyData(succ, surveyList)
      model:ApplySurveyMails(DataCenter.mailData.surveyMails)
      model:UpdateNotReadMails()
      model:LocalNotify(NotifyId.OnChangeMailData)
      model:LocalNotify(NotifyId.OnMailListLoaded)
      self:_PrefetchMailListMoreIfNeeded()
    end)
  end, function()
    model:SetMailLoading(false)
  end)
end

function MailController:ReqMailListMore()
  local model = self:_GetModel()
  if not model:CanMailLoadMore() then
    return
  end
  local nextPage = model.mailLoadedPage + 1
  local prevPage = nextPage - 1
  model:SetMailLoading(true)
  self:_ReqMailPage(prevPage, function(list, _, total)
    model:MergeMailsFromServer(model.mailList, list)
    model:ApplyMailPageMeta(false, total)
    self:_ReqMailPage(nextPage, function(list2, noMore, total2)
      model:SetMailLoading(false)
      model:MergeMailsFromServer(model.mailList, list2)
      model:SetMailLoadedPage(nextPage)
      model:ApplyMailPageMeta(noMore, total2)
      model:UpdateNotReadMails()
      model:LocalNotify(NotifyId.OnChangeMailData)
      self:_PrefetchMailListMoreIfNeeded()
    end, function()
      model:SetMailLoading(false)
    end)
  end, function()
    model:SetMailLoading(false)
  end)
end

function MailController:ReqTreasureMailList()
  local model = self:_GetModel()
  model:ClearTreasureMailPagination()
  model:SetTreasureMailLoading(true)
  EventMgr.Instance.OpenReqMask:Dispatch()
  self:_ReqTreasureMailPage(1, function(list, noMore)
    model:SetTreasureMailLoading(false)
    model:ResetTreasureMailList(list)
    model:SetTreasureMailLoadedPage(1)
    model:SetTreasureMailNoMore(noMore)
    model:ClearTreasureDirty()
    model:LocalNotify(NotifyId.OnChangeTreasureMailData)
  end, function()
    model:SetTreasureMailLoading(false)
  end)
end

function MailController:ReqTreasureMailListMore()
  local model = self:_GetModel()
  if not model:CanTreasureMailLoadMore() then
    return
  end
  local nextPage = model.treasureMailLoadedPage + 1
  local prevPage = nextPage - 1
  model:SetTreasureMailLoading(true)
  self:_ReqTreasureMailPage(prevPage, function(list, _)
    model:MergeMailsFromServer(model.treasureMailList, list)
    self:_ReqTreasureMailPage(nextPage, function(list2, noMore)
      model:SetTreasureMailLoading(false)
      model:MergeMailsFromServer(model.treasureMailList, list2)
      model:SetTreasureMailLoadedPage(nextPage)
      if noMore then
        model:SetTreasureMailNoMore(true)
      end
      model:LocalNotify(NotifyId.OnChangeTreasureMailData)
    end, function()
      model:SetTreasureMailLoading(false)
    end)
  end, function()
    model:SetTreasureMailLoading(false)
  end)
end

function MailController:ReqReadMail(uid, index, isTreasure)
  if not uid then
    return
  end
  local model = self:_GetModel()
  local mail = model:GetMail(uid)
  if not mail then
    return
  end
  if mail:HasDetail() then
    model:LocalNotify(NotifyId.OnMailReadSuccess, uid, index, isTreasure)
    return
  end
  if mail:IsClientSurvey() then
    model:ApplyClientSurveyRead(uid)
    model:LocalNotify(NotifyId.OnChangeMailData)
    model:LocalNotify(NotifyId.OnMailReadSuccess, uid, index, isTreasure)
    return
  end
  EventMgr.Instance.OpenReqMask:Dispatch()
  ProtoManager.Instance:ReqServer("GameRequest", "OnOpenEmailDetails", function(svrData)
    model:ApplyReadMailResult(svrData, mail)
    if not model:HasMailNotRead() then
      MailDataUtils.RemoveMailRed()
    end
    model:LocalNotify(NotifyId.OnChangeMailData)
    model:LocalNotify(NotifyId.OnMailReadSuccess, uid, index, isTreasure)
  end, function()
    Logger.Warn("[Mail] OnOpenEmailDetails failed, uid=%s", tostring(uid))
  end, uid)
end

function MailController:ReqDeleteMail(uid, index, isTreasure)
  if not uid then
    return
  end
  local model = self:_GetModel()
  if model:IsClientSurveyMail(uid) then
    return
  end
  local mail = model:GetMail(uid)
  if not mail then
    Logger.Warn("[Mail] ReqDeleteMail: mail not found, uid=%s", tostring(uid))
    return
  end
  EventMgr.Instance.OpenReqMask:Dispatch()
  ProtoManager.Instance:ReqServer("GameRequest", "OnEmailDelete", function(_)
    model:LocalNotify(NotifyId.OnMailDeleteSuccess, mail, index, isTreasure)
  end, function()
    Logger.Warn("[Mail] OnEmailDelete failed, uid=%s", tostring(uid))
  end, uid)
end

function MailController:ReqDeleteAllMail(tp)
  local model = self:_GetModel()
  EventMgr.Instance.OpenReqMask:Dispatch()
  ProtoManager.Instance:ReqServer("GameRequest", "OnEmailDeleteAll", function(_)
    model:ClearInboxServerMails()
    model:SetSelectMailUid()
    model:SetSelectMailIndex()
    self:ReqMailList()
  end, function()
    Logger.Warn("[Mail] OnEmailDeleteAll failed, tp=%s", tostring(tp))
  end, tp)
end

function MailController:ReqGetAttachment(uid)
  if not uid then
    return
  end
  local model = self:_GetModel()
  local mail = model:GetMail(uid)
  if not mail then
    return
  end
  EventMgr.Instance.OpenReqMask:Dispatch()
  ProtoManager.Instance:ReqServer("GameRequest", "OnEmailGainItem", function(_)
    model:ApplyGetAttachmentResult(mail)
    if not model:HasMailNotRead() then
      MailDataUtils.RemoveMailRed()
    end
    model:LocalNotify(NotifyId.OnChangeMailData)
  end, function()
    Logger.Warn("[Mail] OnEmailGainItem failed, uid=%s", tostring(uid))
  end, uid)
end

function MailController:ReqGetAllAttachment()
  local model = self:_GetModel()
  EventMgr.Instance.OpenReqMask:Dispatch()
  ProtoManager.Instance:ReqServer("GameRequest", "OnAllEmailGainItem", function(svrData)
    if not svrData then
      Logger.Warn("[Mail] OnAllEmailGainItem success but svrData is nil")
      return
    end
    local mailList = svrData.mailList or {}
    if svrData.isAll and #mailList > 0 then
      Alert.Show(10530)
    elseif not svrData.isAll and #mailList > 0 then
      Alert.Show(10534)
    elseif not svrData.isAll and 0 == #mailList then
      Alert.Show(10534)
    else
      Alert.Show(10535)
    end
    local hasCollection = false
    for _, uid in pairs(mailList) do
      local mail = model:GetMail(uid)
      if mail then
        model:SetMailHasRead(uid)
        if mail:IsCollection() then
          hasCollection = true
        end
      end
    end
    if hasCollection then
      model:SetTreasureRedState(MailDataUtils.TreasureRedState.ShouldShowRed)
      model:SetShowCollectMailAnim(true)
    end
    if not model:HasMailNotRead() then
      MailDataUtils.RemoveMailRed()
    end
    model:ClearInboxServerMails()
    model:SetSelectMailUid()
    model:SetSelectMailIndex()
    self:ReqMailList()
    if hasCollection then
      model:MarkTreasureDirty()
      self:ReqTreasureMailList()
    end
  end, function()
    Logger.Warn("[Mail] OnAllEmailGainItem failed")
  end)
end

function MailController:ReqAllGainEnergyItemCount(successCb, failCb)
  ProtoManager.Instance:ReqServer("GameRequest", "OnQueryAllGainEnergyItemCount", function(svrData)
    if successCb then
      successCb(svrData)
    end
  end, function()
    if failCb then
      failCb()
    end
  end)
end

function MailController:ReqShowSurvey(mail)
  if not mail or not mail:GetSurveyId() then
    Logger.Info("***** 打开问卷失败, 找不到问卷id, mail.survey_id => ", mail and mail:GetSurveyId())
    return
  end
  SdkMgr.Instance:ShowSurvey(mail:GetSurveyId(), function()
  end)
  Logger.Info("***** 打开了问卷, survay_id:%s, mailUid:%s *****", mail:GetSurveyId(), mail:GetMailUid())
end

function MailController:OpenTreasureBox()
  MailModel.Instance:SetTreasureRedState(MailDataUtils.TreasureRedState.NotRed)
  RedPointDataUtils.ReqRemoveData(RedPointDataUtils.RedType.TreasureMail, RedPointDataUtils.RedAttrType.Red)
  self:OpenTreasureMailView()
end

function MailController:DeleteMail(uid, index)
  local model = MailModel.Instance
  if not model:CheckChosenEmpty() then
    return
  end
  local mailUid = uid or model.selectMailUid
  if not model:IsMailRead(mailUid) then
    Logger.Debug("邮件尚未读")
    return
  end
  local mailIndex = index or model.selectMailIndex
  
  local function func()
    self:ReqDeleteMail(mailUid, mailIndex, false)
  end
  
  Alert.Show(20063, nil, func)
end

function MailController:DeleteTreasureMail(uid, index)
  local model = MailModel.Instance
  if not model:CheckTreasureChosenEmpty() then
    return
  end
  local mailUid = uid or model.selectTreasureMailUid
  local mailIndex = index or model.selectTreasureMailIndex
  
  local function func()
    self:ReqDeleteMail(mailUid, mailIndex, true)
  end
  
  Alert.Show(20064, nil, func)
end

function MailController:DeleteAllReadMail()
  local model = MailModel.Instance
  if model:IsEmpyMailBox(model:GetMailList()) then
    return
  end
  local readMailNum = model:HasReadMailNum()
  if 0 == readMailNum then
    return
  end
  
  local function func()
    self:ReqDeleteAllMail("mail")
  end
  
  Alert.Show(20062, nil, func)
end

function MailController:_CalcItemNum(list, itemId, itemNum)
  for _, itemData in pairs(list) do
    if itemData and itemData.tid == itemId then
      itemNum = itemNum + (itemData.num or 0)
      break
    end
  end
  return itemNum
end

function MailController:_CheckItemOver(isAll, itemId, checkFunc)
  local itemNum = 0
  local model = MailModel.Instance
  if isAll then
    for _, mail in ipairs(model.mailList) do
      if mail then
        local list = model:GetAttachments(mail:GetMailUid())
        if list then
          itemNum = self:_CalcItemNum(list, itemId, itemNum)
        end
      end
    end
  else
    local uid = model.selectMailUid
    local list = model:GetAttachments(uid)
    if list then
      itemNum = self:_CalcItemNum(list, itemId, itemNum)
    end
  end
  if itemNum > 0 then
    return checkFunc(itemNum)
  else
    return false
  end
end

function MailController:ReceiveAttachment(uid)
  local mailUid = uid or MailModel.Instance.selectMailUid
  if not mailUid then
    return
  end
  
  local function reqGetAttachment()
    self:ReqGetAttachment(mailUid)
  end
  
  local energyItemId = DT.GetConstant("EnergyItemTid")
  local params = DT.GetOriginalConstant("DailyChallengeSkipConsume")
  local skipItemId = params[1]
  if self:_CheckItemOver(false, energyItemId, GetEnergyCheckUtils.EnergyIsOverMax) then
    GetEnergyCheckUtils.TipsShow(reqGetAttachment)
  elseif self:_CheckItemOver(false, skipItemId, GetChallengeSkipItemCheckUtils.ItemIsOverMax) then
    GetChallengeSkipItemCheckUtils.TipsShow(reqGetAttachment)
  else
    reqGetAttachment()
  end
end

function MailController:ReceiveAllAttachment()
  local model = MailModel.Instance
  if model:IsEmpyMailBox(model.mailList) then
    return
  end
  
  local function reqGetAllAttachment()
    self:ReqGetAllAttachment()
  end
  
  local params = DT.GetOriginalConstant("DailyChallengeSkipConsume")
  local skipItemId = params[1]
  
  local function tryReqGetAllAttachment()
    if self:_CheckItemOver(true, skipItemId, GetChallengeSkipItemCheckUtils.ItemIsOverMax) then
      GetChallengeSkipItemCheckUtils.TipsShow(reqGetAllAttachment)
      return
    end
    reqGetAllAttachment()
  end
  
  self:ReqAllGainEnergyItemCount(function(svrData)
    local energy = svrData and svrData.count or 0
    if GetEnergyCheckUtils.EnergyIsOverMax(energy or 0) then
      GetEnergyCheckUtils.TipsShow(tryReqGetAllAttachment)
      return
    end
    tryReqGetAllAttachment()
  end)
end

return MailController
