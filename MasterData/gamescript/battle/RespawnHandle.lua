local RespawnHandle = System.NewClass("RespawnHandle")

function RespawnHandle:ctor(battleRender)
  self.battleRender = battleRender
  self.respawnQueue = nil
end

function RespawnHandle:Dispose()
  if self.respawnQueue then
    self.respawnQueue:OnDestroy()
    self.respawnQueue = nil
  end
  self.battleRender = nil
end

function RespawnHandle:OnResRespawnConfirm(data)
  if bg.isReplay then
    self:PlayReplayRespawnAnimation()
    return
  end
  local reason = data.data and data.data.reason
  if reason == bc.ConfirmReason.BoutLimit then
    BattleBackTrackUtils.ShowFailTips(function()
      self.battleRender:OnReqRespawn(data.effectUid, false)
    end, function()
      self.battleRender:OnReqRespawn(data.effectUid, false, true)
    end, nil, reason)
    return
  end
  local stageData = WorldStageManager.Instance:GetCurStageData()
  if not stageData then
    self:ShowPullBackOrRestartTips(data.effectUid)
    return
  end
  local stageCfg = DT.Stage[stageData.stageId]
  if not stageCfg or 0 == stageCfg.RevivalAllowed then
    self:ShowPullBackOrRestartTips(data.effectUid)
    return
  end
  self:PlayRespawnEffect(data)
end

function RespawnHandle:PlayReplayRespawnAnimation()
  local playerRole = bg.battleScene:GetPlayerRole()
  if not playerRole then
    return
  end
  local skillName = require("Data.ItemDataUtils").GetReviveItemName()
  playerRole:PlayKeeperSkillTimeline(CommonDefine.Player_Respawn_Timeline, skillName)
  local timeLineData = DT.TimelineEventData[CommonDefine.Player_Respawn_TLKey] or {}
  local castTimeCfg = timeLineData[CommonDefine.Player_Respawn_TLSkillKey] or {}
  if castTimeCfg.castTime then
    self.battleRender:PerformWithDelay(castTimeCfg.castTime / self.battleRender.gameSpeed, function()
      EventMgr.Instance.BattleReviveAnim:Dispatch()
    end, self.battleRender)
  end
end

function RespawnHandle:ShowPullBackOrRestartTips(effectUid)
  if self.respawnQueue then
    self.respawnQueue:OnDestroy()
    self.respawnQueue = nil
  end
  BattleBackTrackUtils.ShowFailTips(function()
    self.battleRender:OnReqRespawn(effectUid, false)
  end, function()
    BattleBackTrackUtils.RestartBattle()
  end)
end

function RespawnHandle:PlayRespawnEffect(data)
  if self.respawnQueue then
    self.respawnQueue:OnDestroy()
  end
  local isBoughtRespawn = false
  local queue = require("Managers.Queue.Z1Queue")()
  self.respawnQueue = queue
  AudioManager.Instance:PostSoundEvent("Play_UI_Ft_Anim_Player_KO")
  queue:Insert("RespawnIn", function()
    UIManager.Instance:Reopen(Urls.TimelineVideoUIAdd, "Vx/DeadResistance_In_Rgb.mp4", "Vx/DeadResistance_In_Alpha.mp4", false, function()
      queue:Next()
    end, 1.33)
  end)
  queue:Insert("BuyRespawn", function()
    local stageData = WorldStageManager.Instance:GetCurStageData()
    local cost = AbyssDataUtils.GetStageRespawnCostByStageTid(stageData and stageData.stageId)
    local revivalItemId = DT.GetConstant("RevivalItemId")
    local ownedLives = math.max((data.data and data.data.lives or 1) - 1, 0)
    if cost > ownedLives then
      local needBuyCount = cost - ownedLives
      local shopCfg = ShopCfgUtils.GetExchangeShopCfg(revivalItemId) or {}
      local shopItemData = MainShopDataUtils.GetShopDataByTid(shopCfg.ID)
      local remainBuyCount = MainShopDataUtils.GetGoodRemaining(shopItemData) or 0
      if MainShopDataUtils.IsInitData() and cost > ownedLives + remainBuyCount then
        queue:OnDestroy()
        self.respawnQueue = nil
        self:ShowPullBackOrRestartTips(data.effectUid)
        return
      end
      local viewData = {
        needBuyCount = needBuyCount,
        confirmFunc = function()
          isBoughtRespawn = true
          self.battleRender:OnReqRespawn(data.effectUid, true)
          queue:Next()
        end,
        cancelFunc = function()
          queue:OnDestroy()
          self.respawnQueue = nil
          self:ShowPullBackOrRestartTips(data.effectUid)
        end
      }
      BattleBackTrackUtils.OpenRebirthChargeView(viewData)
    else
      queue:Next()
    end
  end)
  queue:Insert("RespawnTip", function()
    local stageData = WorldStageManager.Instance:GetCurStageData()
    if isBoughtRespawn or not stageData then
      queue:Next()
      return
    end
    local stageCfg = DT.Stage[stageData.stageId]
    if not stageCfg.RevivalAllowed or 1 == stageCfg.RevivalAllowed then
      local function showRevivalComfirm(isFristFree)
        local isAbyss = AbyssDataUtils.IsAbyssStageTid(stageData.stageId)
        
        local tipsId = 20079
        if isFristFree then
          tipsId = "FirstFreeRevivalTips"
        elseif isAbyss then
          tipsId = "AbyssChallengeRevivalTips"
        elseif self.battleRender.isIntro then
          tipsId = 20080
        end
        local DT = bg.DT
        local cfg = DT.TipsType[tipsId]
        local maxNum = DT.Constant.RevivalItemNumLimit.Data[1]
        local cost = AbyssDataUtils.GetStageRespawnCostByStageTid(stageData.stageId)
        local detail
        if isAbyss then
          detail = LT.Textf(cfg.Desc, cost)
        else
          detail = LT.Textf(cfg.Desc, math.max(self.battleRender.lives - 1, 0), maxNum)
        end
        Alert.Show(tipsId, function()
          queue:OnDestroy()
          self.respawnQueue = nil
          BattleBackTrackUtils.ShowFailTips(function()
            self.battleRender:OnReqRespawn(data.effectUid, false)
          end, function()
            self.battleRender:OnReqRespawn(data.effectUid, false, true)
          end)
        end, function()
          self.battleRender:OnReqRespawn(data.effectUid, true)
          queue:Next()
        end, nil, detail, nil, true, {forbidBack = true}, true)
      end
      
      local isFirstRevival = PlayerDataUtils.GetRevivalItemUseNum() + (data.respawnedNum or 0) <= 0
      if isFirstRevival then
        UIManager.Instance:SetTempPanelLayer(Urls.AlertConfirm3Panel, UIDefine.LayerCfg.FixedRoot.name)
        local isFristFree = data.data and data.data.isFristFree
        showRevivalComfirm(isFristFree)
        self.battleRender:PerformWithDelay(0.3, function()
          EventMgr.Instance.GuideBattleEvent:Dispatch(cd.GuideBattle.FirstRevival, self.battleRender.battleTid)
        end)
      else
        showRevivalComfirm()
      end
    else
      self.battleRender:OnReqRespawn(data.effectUid, false)
      queue:OnDestroy()
      self.respawnQueue = nil
    end
  end)
  queue:Insert("ShowRespawn", function()
    local playerRole = bg.battleScene:GetPlayerRole()
    if not playerRole then
      queue:Next()
    else
      local skillName = require("Data.ItemDataUtils").GetReviveItemName()
      playerRole:PlayKeeperSkillTimeline(CommonDefine.Player_Respawn_Timeline, skillName, function()
        queue:Next()
      end)
      local timeLineData = DT.TimelineEventData[CommonDefine.Player_Respawn_TLKey] or {}
      local castTimeCfg = timeLineData[CommonDefine.Player_Respawn_TLSkillKey] or {}
      if castTimeCfg.castTime then
        self.battleRender:PerformWithDelay(castTimeCfg.castTime / self.battleRender.gameSpeed, function()
          EventMgr.Instance.BattleReviveAnim:Dispatch()
        end, self.battleRender)
      end
    end
  end)
  queue:Insert("RespawnEnd", function()
    queue:OnDestroy()
    self.respawnQueue = nil
  end)
end

return RespawnHandle
