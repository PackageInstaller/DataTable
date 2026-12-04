using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public interface IAudioService : IUpdateableService, IService
{
	void LoadBank(string bank);

	void UnLoadBank(string bank);

	object UpdateStepSound(World world, Entity entity);

	uint PostEvent_u(World world, Entity entity, string eventName);

	uint PostEvent_u(World world, string eventName, float3 position);

	void StopPlayingID(uint playingId);

	object PostFireEvent(World world, Entity entity, string eventName, FAudioParam audioParam = default(FAudioParam));

	object PostEvent(World world, Entity entity, string eventName);

	object PostEvent(World world, string eventName, float3 position);

	void PostEventByUid(World world, string uid, string eventName, float3 position);

	void DePostEventByUid(World world, string uid);

	void PostEvent(World world, string eventName, float3 position, string switchGroup, string materialName);

	void PostGlobalVFXEvent(World world, string eventName);

	void PostBGMEvent(World world, string eventName);

	void StopAllSoundOnEmitter(World world, Entity entity);

	void SetRTPCValue(World world, Entity entity, string rtpcName, float value);

	void PostKillVoice(World world, uint roleEntityId, int cfgId = 0);

	void PostDeadVoice(World world, uint roleEntityId, int cfgId = 0);

	void PostRespawnVoice(World world, uint roleEntityId, int cfgId = 0);

	void PostWinVoice(World wowld, uint roleEntityId, int cfgId = 0);

	void PostRoleEnterStageVoice(World world, uint roleEntityId, int cfgId = 0);

	void PostRoleAbilityVoice(World world, uint roleEntityId, int cfgId = 0);

	void PostInterruptVoice(World world, uint roleEntityId);

	void InitAudioCfg(World world);

	void PostEventByData(string eventName, string currentAudioName, string playAudioName, string stopAudioName, bool force);

	bool TryGetVoiceEventByHeroSkin(int heroId, int skinId, int triggerType, out string eventName);

	bool CheckInAudioTagSpace(World world, EAudioTag tag, Entity entity);

	bool PostVoiceEx(World world, uint roleEntityId, VoiceType voiceType);
}
