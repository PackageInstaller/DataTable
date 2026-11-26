local this = class("gameEventsCompanionTpl")

function this:init(config)
  self.data = config
end

function this:getTplById(id)
  local config = L_GameTpl:_getConfig("game_events_companion")
  if config == nil then
    return nil
  end
  return config[id]
end

function this:getBgImg(tpl)
  return tpl.bg_img
end

function this:getTitleImg(tpl)
  return tpl.title_img
end

function this:getTaskId(tpl)
  return tpl.task_id
end

return this
