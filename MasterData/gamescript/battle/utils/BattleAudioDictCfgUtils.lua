local BattleAudioDictCfgUtils = {}
BattleAudioDictCfgUtils.AudioDict = nil
local MAX_MONSTER_COUNT = 6
local DEFAULT_AUDIO_KEY = "default"
local BattleType = bc.BattleType

function BattleAudioDictCfgUtils.GetAudioDict()
  if BattleAudioDictCfgUtils.AudioDict == nil then
    BattleAudioDictCfgUtils.AudioDict = {}
  else
    return BattleAudioDictCfgUtils.AudioDict
  end
  for _, cfgList in pairs(DT.BattleAudioDict) do
    for _, cfg in pairs(cfgList.data_list or {}) do
      if cfg and cfg.BattleType then
        if not BattleAudioDictCfgUtils.AudioDict[cfg.BattleType] then
          BattleAudioDictCfgUtils.AudioDict[cfg.BattleType] = {}
        end
        local subType = cfg.BattleSubType or DEFAULT_AUDIO_KEY
        BattleAudioDictCfgUtils.AudioDict[cfg.BattleType][subType] = cfg.AudioList
      end
    end
  end
  return BattleAudioDictCfgUtils.AudioDict
end

function BattleAudioDictCfgUtils.PlayRandomBattleSceneMusic(battleCfg)
  local audioEventList = BattleAudioDictCfgUtils.GetBattleSceneMusicList(battleCfg)
  if audioEventList and #audioEventList > 0 then
    local ranInd = math.random(#audioEventList)
    local audioEvent = audioEventList[ranInd]
    Logger.Info("BattleScene:PlayRandomBattleBGM(%s-%s)", ranInd, audioEvent)
    AudioManager.Instance:PostSoundEvent(audioEvent)
  else
    BattleAudioDictCfgUtils.ReportApusInfo(battleCfg)
  end
end

function BattleAudioDictCfgUtils.GetBattleSceneMusicList(battleCfg)
  local audioDict = BattleAudioDictCfgUtils.GetAudioDict()
  if not audioDict or not battleCfg then
    error("BattleAudioDictCfgUtils.GetBattleSceneMusicList battleCfg is nil")
  end
  local battleType = battleCfg.BattleType
  local audioMap = audioDict[battleType] or {}
  local audioKey
  if battleType == BattleType.Common then
    audioKey = battleCfg.SceneID
  elseif battleType == BattleType.Boss then
    for i = 1, MAX_MONSTER_COUNT do
      local monster = battleCfg["Monster" .. i]
      if audioMap[monster] then
        return audioMap[monster]
      end
    end
  elseif battleType == BattleType.Elite then
    audioKey = DEFAULT_AUDIO_KEY
  end
  return audioKey and audioMap[audioKey] or audioMap[DEFAULT_AUDIO_KEY]
end

function BattleAudioDictCfgUtils.ReportApusInfo(battleCfg)
  Logger.ReportApusInfo("AUDIO_LOG_EVENT {battleConfigID}", battleCfg.ID)
  Logger.Warn("战斗BGM不存在")
end

return BattleAudioDictCfgUtils
