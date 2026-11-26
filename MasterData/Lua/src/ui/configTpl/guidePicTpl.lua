local this = class("guidePicTpl")

function this:init(config)
  self.data = config
end

function this:getTplById(id)
  return self.data[id]
end

function this:getId(tpl)
  return tpl.id
end

function this:getIcon(tpl)
  local equipment = L_DeviceTpl:getEquipment()
  local icon = L_Config:getPathByHash(tpl.icon)
  local tempIcon
  if equipment == L_Const.equipment.mobile then
    tempIcon = L_Config:getPathByHash(tpl.phoneIcon)
    if tempIcon ~= nil then
      icon = tempIcon or icon
    end
  elseif equipment == L_Const.equipment.gameConsole then
    tempIcon = L_Config:getPathByHash(tpl.gameConsoleIcon)
    icon = tempIcon ~= nil and tempIcon or icon
  end
  return icon
end

function this:GetVideoPath(tpl)
  local video = L_Config:getPathByHash(tpl.video)
  return video
end

function this:GetDisplayType(tpl)
  return tpl.type
end

function this:getTitle(tpl)
  return L_Config:provider(tpl.title)
end

function this:getDesc(tpl)
  local equipment = L_DeviceTpl:getEquipment()
  local desc = L_Config:provider(tpl.desc)
  local tempDesc
  if equipment == L_Const.equipment.mobile then
    tempDesc = self:getDescByInputControl(tpl)
  elseif equipment == L_Const.equipment.gameConsole then
    tempDesc = L_Config:provider(tpl.gameDesc)
  else
    tempDesc = self:getDescByInputControl(tpl)
  end
  desc = tempDesc ~= nil and tempDesc or desc
  return desc
end

function this:getDescByInputControl(tpl)
  local inputControl = L_DeviceTpl:getInputControl()
  if inputControl == L_Const.inputControl.gamepad then
    return L_Config:provider(tpl.gameDesc)
  elseif inputControl == L_Const.inputControl.touch then
    return L_Config:provider(tpl.phoneDesc)
  end
  return L_Config:provider(tpl.desc)
end

return this
