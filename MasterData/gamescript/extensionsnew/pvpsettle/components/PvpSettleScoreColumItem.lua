local TEXT_HEIGHT = 40
local PvpSettleScoreColumItem, Super = NewViewComponent("PvpSettleScoreColumItem")

function PvpSettleScoreColumItem:ctor(uiNode, view, data)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Pvp_Item_ScoreResource(uiNode)
  self._damage = data.damage
  self._heal = data.heal
  self._shield = data.shield
  self._totalVal = self._damage + self._heal + self._shield
  self._columPercent = data.columPercent
end

function PvpSettleScoreColumItem:OnEnterComponent()
  Super.OnEnterComponent(self)
  self:_CalculateColumHeight()
  self:SetText(self.ui.Text_Shield, self._shield)
  self:SetText(self.ui.Text_Damage, self._damage)
  self:SetText(self.ui.Text_Heal, self._heal)
end

function PvpSettleScoreColumItem:_CalculateColumHeight()
  local rt = self.ui.uiNode:GetComponent(typeof(CS.UnityEngine.RectTransform))
  local damageRt = self.ui.Image_Damage:GetComponent(typeof(CS.UnityEngine.RectTransform))
  local healRt = self.ui.Image_Heal:GetComponent(typeof(CS.UnityEngine.RectTransform))
  local shieldRt = self.ui.Image_Shield:GetComponent(typeof(CS.UnityEngine.RectTransform))
  local columnHeight = rt.sizeDelta.y * self._columPercent
  rt.sizeDelta = CS.UnityEngine.Vector2(rt.sizeDelta.x, columnHeight)
  local damageShowPercent = self._damage / self._totalVal
  local healShowPercent = self._heal / self._totalVal
  local shieldShowPercent = 1 - damageShowPercent - healShowPercent
  if 0 == self._totalVal then
    damageShowPercent, healShowPercent, shieldShowPercent = 0, 0, 0
  end
  local damageShowHeight = damageShowPercent * columnHeight
  local healShowHeight = healShowPercent * columnHeight
  local shieldShowHeight = shieldShowPercent * columnHeight
  local damageBottom = 0
  local healBottom = damageShowHeight
  local shieldBottom = damageShowHeight + healShowHeight
  damageRt.sizeDelta = CS.UnityEngine.Vector2(damageRt.sizeDelta.x, damageShowHeight)
  damageRt.anchoredPosition = CS.UnityEngine.Vector2(damageRt.anchoredPosition.x, damageBottom)
  healRt.sizeDelta = CS.UnityEngine.Vector2(healRt.sizeDelta.x, healShowHeight)
  healRt.anchoredPosition = CS.UnityEngine.Vector2(healRt.anchoredPosition.x, healBottom)
  shieldRt.sizeDelta = CS.UnityEngine.Vector2(shieldRt.sizeDelta.x, shieldShowHeight)
  shieldRt.anchoredPosition = CS.UnityEngine.Vector2(shieldRt.anchoredPosition.x, shieldBottom)
  self.ui.Text_Damage:SetActive(damageShowHeight > TEXT_HEIGHT)
  self.ui.Text_Heal:SetActive(healShowHeight > TEXT_HEIGHT)
  self.ui.Text_Shield:SetActive(shieldShowHeight > TEXT_HEIGHT)
  local showWireImg = damageShowHeight > 0 or healShowHeight > 0 or shieldShowHeight > 0
  self.ui.Image_Wire:SetActive(showWireImg)
end

return PvpSettleScoreColumItem
