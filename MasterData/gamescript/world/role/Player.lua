local Player, Super = System.NewClass("Player", ActorEntity)

function Player:ctor(uid, tid)
  Super.ctor(self, uid, tid)
end

function Player:Awake()
  self.avatarCp = self:AddComponent(PlayerAvatarComponent)
  self.sightCp = self:AddComponent(PlayerSightComponent)
end

function Player:AsyncLoadEnd()
  self:AddComponent(PlayerCameraComponent)
  self:AddComponent(ActorPhyComponent)
  self.animCp = self:AddComponent(ActorSpineComponent)
  self:AddComponent(PlayerStateComponent)
  Super.AsyncLoadEnd(self)
end

function Player:InitError()
  if not self.avatarCp then
    self.avatarCp = self:GetComponent(PlayerAvatarComponent)
  end
end

function Player:OpenNevAgent()
  self:InitError()
  self.avatarCp:OpenNevAgent()
end

function Player:CloseNevAgent()
  self:InitError()
  self.avatarCp:CloseNevAgent()
end

function Player:GetNevAgentEnabled()
  self:InitError()
  return self.avatarCp:GetNevAgentEnabled()
end

function Player:GetPosition()
  self:InitError()
  return self.avatarCp:GetPosition()
end

function Player:SetPosition(x, y, z)
  self:InitError()
  self.avatarCp:SetPosition(x, y, z)
end

function Player:GetGameObject()
  self:InitError()
  return self.avatarCp:GetGameObject()
end

function Player:GetSightRadius()
  if self.sightCp then
    return self.sightCp:GetSightRadius()
  end
end

function Player:GetHead()
  self:InitError()
  return self.avatarCp:FindGameObject("Head")
end

function Player:SetSightRadius(radius)
  if tonumber(radius) == nil then
    return
  end
  if self.sightCp then
    self.sightCp:SetSightRadius(tonumber(radius))
  end
end

return Player
