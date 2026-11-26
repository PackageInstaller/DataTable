local this = class("playerDressItem")

function this:ctor()
  self.id = 0
  self.url = ""
  self.tpl = nil
  self.count = nil
  self.deadTime = 0
end

return this
