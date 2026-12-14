local CardDisplayBack = System.NewClass("CardDisplayBack", CardBaseAnimState)

function CardDisplayBack:Enter()
  self:ResetTwSequence()
  self:SetAlpha(1)
  local pos, rotate = self:GetCardPosAndAngle()
  if not pos then
    self:SnapSiblingIndex()
    self:SetFinish()
    return
  end
  self.cardItem:SetIsNeedHighDescMode(true)
  self:SnapSiblingIndex()
  local delta = 20
  pos.y = pos.y + delta
  self:SetPos(pos)
  local dura = 0.3
  self:ToMoveY(pos.y - delta, dura)
  self:SetRotate(rotate)
  self:ToAlpha(1, dura)
  self:SetScale(0.8)
  self:FinishAfterTween()
end

function CardDisplayBack:SnapSiblingIndex()
  local handIndex = self:GetHandIndex()
  if not handIndex or IsNil(self.cardItem.rootRectTransform) then
    return
  end
  self.cardItem.rootRectTransform:SetSiblingIndex(handIndex - 1)
end

function CardDisplayBack:Exit()
  self:ClearTwSequence(false)
  self:SnapToHandLayout()
  CardBaseAnimState.Exit(self)
  local cardUI = self:GetCardUI()
  if cardUI and cardUI.ResetSiblingIndex then
    cardUI:ResetSiblingIndex()
  end
end

function CardDisplayBack:SnapToHandLayout()
  self:SetAlpha(1)
  self:SnapSiblingIndex()
  local pos, rotate = self:GetCardPosAndAngle()
  if pos then
    self:SetPos(pos)
  end
  if rotate then
    self:SetRotate(rotate)
  end
  self:SetScale(0.8)
end

return CardDisplayBack
