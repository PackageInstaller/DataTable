local table_remove = table.remove
local table_insert = table.insert
local initInterval = 1.5
local fadeOutSec = 0.8
local fadeInSec = 0.2
local CanvasGroup = CS.UnityEngine.CanvasGroup
local RectTransform = CS.UnityEngine.RectTransform
local battleFadeOutSubTime = 0.5
local AvgBubblePanel, Super = System.NewClass("AvgBubblePanel", UIBasePanel)
AvgBubblePanel.uiResCls = UI_Dbgcopy_Item_AvgBubbleResource

function AvgBubblePanel:ctor(storyId, chatIndex, startBubbleTime)
  Super.ctor(self)
  self.storyId = storyId
  self.chatIndex = chatIndex
  self.tBubbleDatas = nil
  self.speed = 1
  self.tBubbleComs = {}
  self.itemheight = nil
  self.startBubbleTime = startBubbleTime
  self.totalShowCnt = 1
end

function AvgBubblePanel:OnBind(binder)
  self.binder = binder
  self.canClick = false
  binder:BindButtonClick(self.ui.Btn_Next, System.fn(self, self.OnBtnNext))
  self.avgModel = binder:createModel(AvgDialogModel, self.storyId, self.chatIndex)
  self:ShowDialogText()
end

function AvgBubblePanel:ShowDialogText()
  self.tBubbleDatas = self.avgModel:GetBubbleItemDatas()
  local delaytime = self.startBubbleTime ~= nil and self.startBubbleTime or 0.3
  self.binder:BindTimer(delaytime, 0, nil, System.fn(self, self.InitBubbleItems))
end

function AvgBubblePanel:InitBubbleItems()
  local dataCnt = #self.tBubbleDatas
  local initCnt = dataCnt >= self.totalShowCnt and self.totalShowCnt or dataCnt
  if dataCnt <= 0 then
    self:Close()
    return
  end
  for i = 1, initCnt do
    self.binder:BindTimer(initInterval * (i - 1), 0, nil, System.fn(self, self.CreateBubbleItem))
  end
  self.binder:BindTimer(initInterval * (initCnt - 1) + 0.8, 0, nil, System.fn(self, self.UpdateStart))
end

function AvgBubblePanel:UpdateStart()
  self.canClick = true
end

function AvgBubblePanel:OnBtnNext()
  if not self.canClick then
    return
  end
  local bubbleItem = self.tBubbleComs[1]
  if not bubbleItem or not bubbleItem.textComp.compTMPTypewriter then
    return
  end
  if bubbleItem.textComp:IsPrinting() then
    bubbleItem.textComp:StopTyping()
  elseif bubbleItem:IsTextDone() then
    self:UpdateShow()
  end
end

function AvgBubblePanel:CreateBubbleItem()
  local itemData = table_remove(self.tBubbleDatas, 1)
  local itemCom = self.binder:BindNewComponent(self.ui.LayoutGroup, AvgBubbleItem, Group_AvgBubbleResource, self.speed, itemData)
  local canvasGroup = itemCom.ui.uiNode:GetComponent(typeof(CanvasGroup))
  canvasGroup.alpha = 0
  self.fadeTween = canvasGroup:DOFade(1, fadeInSec):OnComplete(function()
    self.fadeTween = nil
  end)
  table_insert(self.tBubbleComs, itemCom)
end

function AvgBubblePanel:UpdateShow()
  if not self.canClick or #self.tBubbleComs <= 0 then
    return
  end
  self.canClick = false
  local bubbleItem = table_remove(self.tBubbleComs, 1)
  local rectTransform = bubbleItem.ui.uiNode:GetComponent(typeof(RectTransform))
  self.itemheight = rectTransform.sizeDelta.y
  local layoutTrans = self.ui.LayoutGroup.transform
  local canvasGroup = bubbleItem.ui.uiNode:GetComponent(typeof(CanvasGroup))
  local sec = DataCenter.barrierData.InBattle and fadeOutSec - battleFadeOutSubTime or fadeOutSec
  self.moveTween = layoutTrans:DOLocalMoveY(layoutTrans.localPosition.y + self.itemheight, sec):SetAutoKill(false)
  self.fadeTween = canvasGroup:DOFade(0, sec):OnComplete(System.fn(self, self.FinishTween))
end

function AvgBubblePanel:FinishTween()
  self.fadeTween = nil
  self.moveTween:Kill(true)
  self.moveTween = nil
  if #self.tBubbleDatas > 0 then
    self:CreateBubbleItem()
    self:UpdateStart()
  end
  if #self.tBubbleComs <= 0 then
    self:Close()
  end
end

function AvgBubblePanel:OnUnbind()
  self.canClick = false
  if self.fadeTween then
    self.fadeTween:Kill(false)
  end
  if self.moveTween then
    self.moveTween:Kill(false)
  end
end

return AvgBubblePanel
