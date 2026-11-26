local this = class("pageHeroGradeAdvanceSuccess", G_UIPageBase)
local OPEN_ANIM_NAME = "anim_heroes_star_grade_1"

function this.bind()
  return {
    txt_detail = "",
    txt_title = "",
    go_btn_skip = true
  }
end

function this.methods()
  return {
    onClick_btnExit = function(self)
      L_UI:close("pageHeroGradeAdvanceSuccess")
    end,
    onClick_btnSkip = function(self)
      local animation = self.bindComponents.animation
      if animation:IsPlaying(OPEN_ANIM_NAME) then
        self:sampleOpenAnimationEnd()
        self.bind.go_btn_skip = false
        return
      end
      L_UI:close("pageHeroGradeAdvanceSuccess")
    end
  }
end

function this:preOpen(options)
  local detailPage = options.blurSourcePage
  if detailPage and detailPage.heroGuid == options.heroId and L_UI:getPage("pageHeroGradeDetail") == detailPage then
    local blurStack = CS.Lens.Framework.UI.BlurBackgroundFeatureStack
    local sourceId = detailPage.gameObject:GetInstanceID()
    if blurStack.IsRenderTextureExists(sourceId) then
      blurStack.GetRenderTexture(self.gameObject:GetInstanceID(), blurStack.GetRenderTexture(sourceId))
    end
  end
  options.blurSourcePage = nil
  self.bind.go_btn_skip = true
  self.bind.txt_detail = options.describe
  self.options = options
  self.bind.txt_title = options.title
  local imgPath = "Assets/ResourcesAssets/UI/Texture/HeroGrade/tex_hero_grade_icon_0" .. options.index .. "_illustration.png"
  self.bindComponents.img_grade:LoadSprite(imgPath, false)
  self.bindComponents.up_iconeff:LoadTexture(imgPath)
end

function this:open(options)
  local animation = self.bindComponents.animation
  if not animation then
    return
  end
  local clipName = OPEN_ANIM_NAME
  local clip = animation:GetClip(clipName)
  local animState = animation.get_Item and animation:get_Item(clipName)
  if clip and animState then
    animState.time = 0
    animation:Play(clipName)
  end
end

function this:sampleOpenAnimationEnd()
  local animation = self.bindComponents.animation
  if not animation then
    return
  end
  local clipName = OPEN_ANIM_NAME
  local clip = animation:GetClip(clipName)
  local animState = animation.get_Item and animation:get_Item(clipName)
  if clip and animState then
    animation:Play(clipName)
    animState.time = clip.length
    animState.normalizedTime = 1
    animation:Sample()
  end
end

function this:cancelCloseCallback()
  if self.options then
    self.options.closeCallback = nil
  end
end

function this:close()
end

return this
