local CompGuideNoteAwakerStrengthRecTeam, Super = NewViewComponent("CompGuideNoteAwakerStrengthRecTeam")
local LT = require("System.LangTable")

function CompGuideNoteAwakerStrengthRecTeam:ctor(uiNode, view, teamData)
  Super.ctor(self, uiNode, view)
  self.ui = UIBaseResource(uiNode)
  self._teamData = teamData
  self._iconComps = {}
end

function CompGuideNoteAwakerStrengthRecTeam:OnEnterComponent()
  self:_Refresh(self._teamData)
end

function CompGuideNoteAwakerStrengthRecTeam:OnRefreshComponent(teamData)
  self._teamData = teamData
  self:_Refresh(teamData)
end

function CompGuideNoteAwakerStrengthRecTeam:_Refresh(teamData)
  local formation = teamData and teamData.formation or nil
  local recKey = teamData and teamData.recKey or "GuideNote_RecTeam_Text_Rec"
  self:SetText(self.ui.Text_Rec, LT.Text(recKey))
  self:_ClearIconComps()
  local slots = {
    self.ui.TeamAwaer_1,
    self.ui.TeamAwaer_2,
    self.ui.TeamAwaer_3,
    self.ui.TeamAwaer_4
  }
  for idx, slotGo in ipairs(slots) do
    local awakerTid = formation and formation[idx] or nil
    local awakerCfg = awakerTid and DT.AwakerConfig and DT.AwakerConfig[awakerTid] or nil
    local avatarTid = awakerCfg and awakerCfg.PlayerAvatar or 0
    table.insert(self._iconComps, self.binder:BindComponent(CommonIconItemType2(slotGo, {
      itemTid = avatarTid,
      itemCount = 0,
      isPreview = true,
      clickFunc = function()
        self:_ShowAwakerDetailTip(awakerTid)
      end
    })))
  end
end

function CompGuideNoteAwakerStrengthRecTeam:_ShowAwakerDetailTip(awakerTid)
  if not awakerTid then
    return
  end
  local anchorGo = self.view and self.view.ui and self.view.ui.Group_RecTeam or nil
  UIManager.Instance:Reopen(Urls.CommonTipAwakerDetailView, awakerTid, anchorGo and anchorGo.transform.position or nil, -256, -300)
end

function CompGuideNoteAwakerStrengthRecTeam:_ClearIconComps()
  for _, comp in ipairs(self._iconComps or {}) do
    if comp and comp.binder then
      comp.binder:teardown()
    end
  end
  self._iconComps = {}
end

return CompGuideNoteAwakerStrengthRecTeam
