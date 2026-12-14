local CardRelayout = System.NewClass("CardRelayout", CardBaseAnimState)

function CardRelayout:Enter()
  if IsNil(self.cardItem.rootRectTransform) then
    return
  end
  self:ResetTwSequence()
  local _, angle = self:GetCardPosAndAngle()
  if not angle then
    self:SetFinish()
    return
  end
  local dura = 0.4
  self.cardItem.rootRectTransform:SetSiblingIndex(self:GetHandIndex() - 1)
  self:ToRotateZAndUpdatePos(angle, dura, nil, nil, true)
  self:ToAlpha(1, dura)
  self:ToScale(0.8, dura)
  self:FinishAfterTween()
end

function CardRelayout:Exit()
  self:ClearTwSequence(false)
  self:SnapToHandLayout()
  CardBaseAnimState.Exit(self)
end

function CardRelayout:SnapToHandLayout()
  if IsNil(self.cardItem.rootRectTransform) then
    return
  end
  local pos, angle = self:GetCardPosAndAngle()
  if pos then
    self:SetPos(pos)
  end
  if angle then
    self:SetRotate(angle)
  end
  self:SetScale(0.8)
  self:SetAlpha(1)
  local handIndex = self:GetHandIndex()
  if handIndex then
    self.cardItem.rootRectTransform:SetSiblingIndex(handIndex - 1)
  end
end

return CardRelayout
