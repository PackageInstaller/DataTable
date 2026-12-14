local PvpFriendModel = NewClass("PvpFriendModel", BaseModel)

function PvpFriendModel:OnInit()
end

function PvpFriendModel:OnReset()
  self._inviteList = {}
end

function PvpFriendModel:GetInviteList()
  return self._inviteList
end

function PvpFriendModel:SetInviteList(inviteList)
  self._inviteList = inviteList or {}
end

function PvpFriendModel:InsertNewInvite(inviteData)
  if not inviteData then
    return
  end
  for i, info in ipairs(self._inviteList) do
    if info.friendRelateUid == inviteData.friendRelateUid then
      table.remove(self._inviteList, i)
      break
    end
  end
  table.insert(self._inviteList, 1, inviteData)
end

return PvpFriendModel
