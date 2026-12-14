local UIAnimationController = CS.Z1Client.UIAnimationController
local Vector2 = CS.UnityEngine.Vector2
local Vector2_Zero = Vector2.zero
local CanvasGroup = CS.UnityEngine.CanvasGroup
local BattleCardBackItem, Super = System.NewClass("BattleCardBackItem", BattleCardItem)

function BattleCardBackItem:ctor(uiNode, battleCardClient, isCardDisplay, myCamp)
  self.card = Vue.ref(battleCardClient)
  self.ui = Item_Battle_Card_Back_1Resource(uiNode)
  self.rootRectTransform = self.ui.uiNode.transform
  self.cardAniCtr = self.ui.uiNode:GetComponent(typeof(UIAnimationController))
  self.canvasGroup = self.ui.uiNode:GetComponent(typeof(CanvasGroup))
  self.myCamp = myCamp or bc.BattleCamp.Camp1
  self.interactable = Vue.ref(true)
  self.isInserting = Vue.ref(false)
  self.isFingerPressing = false
  self.isShowLight = Vue.ref(true)
  self.cardFaceVfxMap = {}
end

function BattleCardBackItem:OnBind(binder)
  self.binder = binder
  self.animMgr = BattleCardAnimMgr(self, nil, bg.battleRender.cardMgr)
  self.animMgr:OnBind(binder)
  binder:BindToRaw(function(cbinder, cardValue)
    if cardValue then
      cbinder:BindEvent(cardValue.onCardChangedEvent, System.fn(self, self.OnCardChanged))
    end
  end, function()
    return self.card.value
  end)
  binder:BindToVisible(self.ui.Effect_Card_BianYuan_Lan_yzw_vx, System.fn(self, self.CheckIsBlueEffect))
  binder:BindToVisible(self.ui.Root_Effect_BianYuan, function()
    local isBlue = self:CheckIsBlueEffect()
    local isYellow = self:CheckIsYellowEffect()
    local isRed = self:CheckIsRedEffect()
    return isBlue or isYellow or isRed
  end)
  binder:BindToVisible(self.ui.Effect_Card_BianYuan_Huang_yzw_vx, System.fn(self, self.CheckIsYellowEffect))
  binder:BindToVisible(self.ui.Effect_Card_BianYuan_Hong_yzw_vx, System.fn(self, self.CheckIsRedEffect))
end

function BattleCardBackItem:GetUid()
  local cardData = self.card.value
  return cardData and cardData.uid
end

function BattleCardBackItem:SetShowLight(isShow)
end

function BattleCardBackItem:SetClickable(isClickable)
end

function BattleCardBackItem:SetHighDescPos()
end

function BattleCardBackItem:SetNormalDescPos()
end

function BattleCardBackItem:_ResetEdgeVfx()
  if not self.ui then
    return
  end
  if self.ui.Effect_Card_BianYuan_Lan_yzw_vx and not IsNil(self.ui.Effect_Card_BianYuan_Lan_yzw_vx) then
    self.ui.Effect_Card_BianYuan_Lan_yzw_vx:SetActive(false)
  end
  if self.ui.Effect_Card_BianYuan_Huang_yzw_vx and not IsNil(self.ui.Effect_Card_BianYuan_Huang_yzw_vx) then
    self.ui.Effect_Card_BianYuan_Huang_yzw_vx:SetActive(false)
  end
  if self.ui.Effect_Card_BianYuan_Hong_yzw_vx and not IsNil(self.ui.Effect_Card_BianYuan_Hong_yzw_vx) then
    self.ui.Effect_Card_BianYuan_Hong_yzw_vx:SetActive(false)
  end
end

function BattleCardBackItem:ShowCardDetailItem(isReverse)
  if self.detailCard then
    return
  end
  if not (self.binder and not self.binder:isDestroyed() and self.ui) or IsNil(self.ui.uiNode) then
    return
  end
  local cardRes = Item_Battle_Card_1Resource
  self.detailCard = self.binder:BindNewComponent(self.ui.uiNode, BattleCardItem, cardRes, self.card)
  local tf = self.detailCard.ui.uiNode.transform
  tf.anchoredPosition = Vector2_Zero
  self.binder:SetActive(self.ui.Image_Card_Back, false)
  if isReverse then
    tf.localRotation = CS.UnityEngine.Quaternion.Euler(0, 0, 180)
  end
end

function BattleCardBackItem:HideCardDetailItem()
  if self.detailCard then
    if self.detailCard.binder and not self.detailCard.binder:isDestroyed() then
      self.detailCard.binder:teardown()
    end
    self.detailCard = nil
  end
  if self.binder and not self.binder:isDestroyed() and self.ui and self.ui.Image_Card_Back then
    self.binder:SetActive(self.ui.Image_Card_Back, true)
  end
end

function BattleCardBackItem:PlayState(anim, callback)
  if not self.cardAniCtr or IsNil(self.cardAniCtr) then
    if callback then
      callback()
    end
    return
  end
  self.cardAniCtr:PlayState(anim, function()
    if callback then
      callback()
    end
  end)
end

function BattleCardBackItem:OnUnbind()
  Super.OnUnbind(self)
end

function BattleCardBackItem:Init(card, _, callback)
  if self.ui and not IsNil(self.ui.uiNode) then
    self.ui.uiNode:SetActive(true)
  end
  self._burnDisposed = nil
  self.inited = true
  self:HideCardDetailItem()
  self:_ResetEdgeVfx()
  self:ResetCanvasGroupOnRecycle()
  if self.card.value == card then
    self.card.value = nil
  end
  self.card.value = card
  self.configData = card.configData
end

function BattleCardBackItem:OnRecycle()
  self:HideCardDetailItem()
  self:_ResetEdgeVfx()
  Super.OnRecycle(self)
end

return BattleCardBackItem
