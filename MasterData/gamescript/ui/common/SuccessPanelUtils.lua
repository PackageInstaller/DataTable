local SuccessPanelUtils = {}
local DefaultVoiceDuration = 2

local function ResolveVoiceDuration(soundEventName)
  local duration = AudioManager.Instance:GetEventDuration(soundEventName)
  if not duration or duration <= 0 then
    duration = AudioManager.Instance:GetEventLength(soundEventName)
  end
  if not duration or duration <= 0 then
    duration = DefaultVoiceDuration
  end
  return duration
end

function SuccessPanelUtils.ShowAwakerVoice(voiceId, uiElement)
  if 0 == voiceId then
    return 0
  end
  local self = uiElement
  local voiceConfig = DT.Voice[voiceId]
  if not voiceConfig then
    return 0
  end
  self.ui.Image_Gradient:SetActive(true)
  local voiceText = LT.Text(voiceConfig.AwakerVoiceContent)
  if self.binder then
    self.binder:SetText(self.ui.Text_Voice, voiceText)
  else
    self:SetText(self.ui.Text_Voice, voiceText)
  end
  local soundEventName = AwakerDataUtils.GetAwakerVoiceSound(voiceId)
  AudioManager.Instance:PostSoundEvent(soundEventName)
  local duration = ResolveVoiceDuration(soundEventName)
  if self.showawakervoicetimer ~= nil then
    if self.binder then
      self.binder:StopTimer(self.showawakervoicetimer)
    else
      self:StopTimer(self.showawakervoicetimer)
    end
    self.showawakervoicetimer = nil
  end
  
  local function hideSubtitle()
    self.ui.Image_Gradient:SetActive(false)
  end
  
  if self.binder then
    self.showawakervoicetimer = self.binder:BindTimer(duration, 0, nil, hideSubtitle)
  else
    self.showawakervoicetimer = self:BindTimer(duration, 0, nil, hideSubtitle)
  end
  return duration
end

return SuccessPanelUtils
