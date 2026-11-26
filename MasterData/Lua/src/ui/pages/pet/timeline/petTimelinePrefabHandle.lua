local this = class("petTimelinePrefabHandle", require("ui.manager.timeline.commonTimelinePrefabHandle"))
local TimelineSpliteHelper = CS.Gameplay.Tools.TimelineSplitTool.TimelineSpliteHelper
local TimelineUtility = CS.Lens.Gameplay.Tools.TimelineExtensions.TimelineUtility
local TimelineAsset = CS.UnityEngine.Timeline.TimelineAsset
local AvatarAnimPlayable = CS.Lens.Gameplay.Tools.AvatarAnimPlayable
local LOOP_TIME_TOLERANCE = 0.001

function this:loadTimelinePrefab(timelineName)
  if self._timelineName == timelineName then
    return
  end
  local prefab
  if self._prefabMap[timelineName] then
    prefab = self._prefabMap[timelineName]
  else
    local prefabPath = self:getFilePath(timelineName)
    prefab = L_ResPool:syncGameObject(prefabPath)
    prefab.transform.parent = self._root.transform
  end
  prefab.transform.transform.localPosition = C_Vector3(0, 0, 0)
  self:loadTimelinePrefabFinish(timelineName, prefab)
end

function this:getFilePath(timelineName)
  local path = timelineName .. "/pre_timeline_pet.prefab"
  return path
end

function this:getTimelineStateComponent(prefab)
  local state = prefab:GetComponent(typeof(CS.Gameplay.Tools.TimelineSplitTool.Pet.TimelinePetState))
  if state then
    self:prepareRuntimeTimelines(state)
  end
  return state
end

function this:prepareRuntimeTimelines(state)
  self._runtimeTimelineMap = self._runtimeTimelineMap or {}
  if self._runtimeTimelineMap[state] or state.director == nil then
    return
  end
  local runtime = {
    originals = {},
    assets = CS.System.Collections.Generic.List(CS.UnityEngine.Object)()
  }
  local directors = state:GetComponentsInChildren(typeof(CS.UnityEngine.Playables.PlayableDirector), true)
  for i = 0, directors.Length - 1 do
    local director = directors[i]
    if director.playableAsset and typeof(TimelineAsset):IsInstanceOfType(director.playableAsset) then
      table.insert(runtime.originals, {
        director = director,
        asset = director.playableAsset
      })
    end
  end
  self._runtimeTimelineMap[state] = runtime
  TimelineUtility.CloneAndReBindTimelineAsset(state.director, nil, runtime.assets)
  for _, original in ipairs(runtime.originals) do
    if original.director.playableAsset == original.asset then
      TimelineUtility.CloneAndReBindTimelineAsset(original.director, nil, runtime.assets)
    end
  end
end

function this:findLoopClip(state)
  for _, bindData in pairs(state.timelineBindDatas) do
    local director = bindData:GetDirector()
    if director and director.playableAsset then
      local tracks = director.playableAsset:GetOutputTracks()
      for i = 0, tracks.Length - 1 do
        local clips = tracks[i]:GetClips()
        for j = 0, clips:GetLength() - 1 do
          local clip = clips[j]
          if math.abs(clip.start - state.loopTime) < LOOP_TIME_TOLERANCE and clip.asset and typeof(AvatarAnimPlayable):IsInstanceOfType(clip.asset) then
            local animations = clip.asset.clips
            if animations and 0 < animations.Length and animations[0] and animations[0].isLooping and 0 < animations[0].length and 0 < clip.timeScale then
              return clip
            end
          end
        end
      end
    end
  end
end

function this:resizeTimelineEnd(timeline, oldEnd, newEnd)
  local resizeDuration = math.abs(timeline.duration - oldEnd) < LOOP_TIME_TOLERANCE
  local tracks = timeline:GetOutputTracks()
  for i = 0, tracks.Length - 1 do
    local clips = tracks[i]:GetClips()
    for j = 0, clips:GetLength() - 1 do
      local clip = clips[j]
      if math.abs(clip["end"] - oldEnd) < LOOP_TIME_TOLERANCE and newEnd > clip.start then
        clip.duration = newEnd - clip.start
      end
    end
  end
  if resizeDuration then
    timeline.fixedDuration = newEnd
    local durationBeforeClipEnd = timeline.fixedDuration
    timeline.fixedDuration = durationBeforeClipEnd
    timeline.durationMode = TimelineAsset.DurationMode.FixedLength
  end
end

function this:fitLoopDuration(state)
  local runtime = self._runtimeTimelineMap and self._runtimeTimelineMap[state]
  if runtime == nil then
    return
  end
  local clip = self:findLoopClip(state)
  if clip == nil then
    return
  end
  local duration = clip.asset.clips[0].length / clip.timeScale
  local oldEnd = state.director.duration
  local newEnd = state.loopTime + duration
  for _, original in ipairs(runtime.originals) do
    self:resizeTimelineEnd(original.director.playableAsset, oldEnd, newEnd)
  end
  clip.duration = duration
end

function this:releaseRuntimeTimelines(state)
  local runtime = self._runtimeTimelineMap and self._runtimeTimelineMap[state]
  if runtime == nil then
    return
  end
  for _, original in ipairs(runtime.originals) do
    local director = original.director
    director:Stop()
    local tracks = director.playableAsset:GetOutputTracks()
    for i = 0, tracks.Length - 1 do
      director:ClearGenericBinding(tracks[i])
    end
    director.playableAsset = original.asset
  end
  for i = runtime.assets.Count - 1, 0, -1 do
    CS.Azur.Gameplay.Core.Asset.AssetManager.Instance:DestroyNewAsset(runtime.assets[i])
  end
  runtime.assets:Clear()
  self._runtimeTimelineMap[state] = nil
end

function this:prepareTimelineState(timelineName)
  local state = self._timelineStateMap[timelineName or self._timelineName]
  if state == nil then
    return nil
  end
  if self._camera then
    state:SetCamera(self._camera)
  end
  return state
end

function this:playTimelineAsset(timelineAsset)
  self.isEnd = false
  local state = self:prepareTimelineState(self._timelineName)
  if state then
    self.subDirIndex = nil
    self.bindparent = {}
    self.moveMode = {}
    local actorPlayerInfos = state.actorPlayerInfos
    local dynamicBinds = {}
    for i, v in pairs(actorPlayerInfos) do
      local actor = self:getRealActorEntity(v.actorPath, v.name)
      if actor ~= nil and v.actorPath ~= nil then
        dynamicBinds[v.actorPath] = actor
      end
    end
    self:bindMainPlayer(self._timelineName, dynamicBinds)
    self:fitLoopDuration(state)
    state.onSubDirectorStart = handler(self, self.onSubDirectorStart)
    state.director:Play()
  end
end

function this:dispose()
  self.timelineStopHandle = nil
  for _, state in pairs(self._timelineStateMap) do
    state.onSubDirectorStart = nil
    self:releaseRuntimeTimelines(state)
  end
  this.super.dispose(self)
end

function this:onTimelinePlayEndInter(director)
end

return this
