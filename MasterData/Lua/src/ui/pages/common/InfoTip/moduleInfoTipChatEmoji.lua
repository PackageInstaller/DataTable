local this = class("moduleInfoTipChatEmoji", G_UIModuleBase)
local _chatEmojiTpl = L_GameTpl:getChatEmojiTpl()

function this.bind()
  return {
    go_imgEmojiCircle = false,
    img_emotion = "",
    img_emotionQuality = "",
    frameCountPerRow = 0,
    frameCountPerCol = 0,
    frameCount = 0,
    frameAniFps = 8,
    frameAnimParamsComplete = true
  }
end

function this.methods()
  return {}
end

function this:resetView()
  self.bind.go_imgEmojiCircle = false
  self.bind.img_emotion = ""
  self.bind.img_emotionQuality = ""
  self.bind.frameCountPerRow = 0
  self.bind.frameCountPerCol = 0
  self.bind.frameCount = 0
  self.bind.frameAniFps = 8
  self.bind.frameAnimParamsComplete = true
end

function this:setData(itemId)
  self:resetView()
  local tpl = _chatEmojiTpl:getTplById(itemId)
  local quality = _chatEmojiTpl:getRarity(tpl)
  self.bind.go_imgEmojiCircle = true
  self.bind.img_emotionQuality = string.format("UI/Atlas/Bag/tex_bag_rarity_tips_w_%s.png", quality)
  self.bind.img_emotion = _chatEmojiTpl:getResource(tpl)
  self.bind.frameCount = _chatEmojiTpl:getMaxFrame(tpl)
  self.bind.frameCountPerRow = _chatEmojiTpl:getFramePerRow(tpl)
  self.bind.frameCountPerCol = _chatEmojiTpl:getFramePerCol(tpl)
end

function this:close()
  self:resetView()
end

return this
