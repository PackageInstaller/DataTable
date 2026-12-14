local CompMainTimeEndComp, Super = NewViewComponent("CompMainTimeEndComp")

function CompMainTimeEndComp:ctor(uiNode, view, getTimeFunc, params)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Main_Item_Time_EndResource(uiNode)
  assert(getTimeFunc, "CompMainTimeEndComp have no getTimeFunc!!!")
  self.getTimeFunc = getTimeFunc
  params = params or {}
  self.noColor = params.noColor or false
  self.showOutDated = params.showOutDated or false
  self.hideSevenDays = params.hideSevenDays or params.hideSevenDays == nil
  self.isShort = params.isShort
  self.dayLessWithMinute = params.dayLessWithMinute or false
end

function CompMainTimeEndComp:OnEnterComponent()
  self:_RefreshTime()
  self.timer = self:BindTimer(1, -1, System.fn(self, self._RefreshTime))
end

function CompMainTimeEndComp:OnExitComponent()
  if self.timer then
    self:StopTimer(self.timer)
    self.timer = nil
  end
  Super.OnExitComponent(self)
end

function CompMainTimeEndComp:_RefreshTime()
  local timeStamp = self.getTimeFunc()
  if not self.showOutDated and timeStamp and timeStamp < TimeUtils.GetServerTime() then
    timeStamp = nil
  end
  if timeStamp then
    local leftTime = timeStamp - TimeUtils.GetServerTime()
    local days, _, _ = TimeUtils.ShopItemFormat(leftTime)
    if self.hideSevenDays and days >= 7 then
      timeStamp = nil
    end
  end
  self:SetActive(self.ui.uiNode, nil ~= timeStamp)
  if timeStamp then
    self:_SetTimeColorStr(timeStamp)
  end
end

function CompMainTimeEndComp:_SetTimeColorStr(timeStamp)
  local timeColor, timeIcon
  local timeStr = MainShopDataUtils.GetNextFreshTime(timeStamp)
  local leftTime = timeStamp - TimeUtils.GetServerTime()
  local days, _, _ = TimeUtils.ShopItemFormat(leftTime)
  if self.isShort and (not self.dayLessWithMinute or not (days < 1)) then
    local countDown = timeStamp - TimeUtils.GetServerTime()
    timeStr = TimeUtils.GetShortCountDownDisplayFormat(countDown)
  end
  if self.showOutDated and timeStamp and timeStamp < TimeUtils.GetServerTime() then
    timeColor = cd.TimeEndShowColor.Near
    timeStr = LT.Text("ActivityTimeExpired")
  elseif days < 1 then
    timeColor = cd.TimeEndShowColor.Near
    timeIcon = CommonRes.HourglassIcon.Near
  elseif days < 7 then
    timeColor = cd.TimeEndShowColor.Middle
    timeIcon = CommonRes.HourglassIcon.Middle
  else
    timeColor = cd.TimeEndShowColor.Far
    timeIcon = CommonRes.HourglassIcon.Far
  end
  if self.noColor then
    timeColor = cd.TimeEndShowColor.Far
  end
  self:SetText(self.ui.Text_Time, timeStr)
  self:SetTextColorByHtml(self.ui.Text_Time, timeColor)
  self:SetImage(self.ui.Image_HourGlass, timeIcon)
end

return CompMainTimeEndComp
