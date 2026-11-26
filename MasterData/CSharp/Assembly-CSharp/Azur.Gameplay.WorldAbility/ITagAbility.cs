using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldAbility;

public interface ITagAbility
{
	bool Init(string abilityPath, AbilityTagSettingData settingData, IGameplayTagManagerOperate tagManager);

	bool OnDispose();

	void SetAbilityRid(int rid, int sourceRid, int targetRid);

	void SetAbilityRid(int rid, ulong sourceRid, ulong targetRid);

	int GetSourceRid();

	int GetTargetRid();

	ulong GetSourceUnitId();

	ulong GetTargetUnitId();

	int GetAbilityRid();

	string GetAbilityName();

	bool HasTag(GameplayTag tag);

	bool HasTagAndParent(GameplayTag tag);

	bool HasTagParent(GameplayTag tag);

	bool HasTagChild(GameplayTag tag);

	IReadOnlyList<GameplayTag> GetTargetBlockedTag();

	IReadOnlyList<GameplayTag> GetTargetCancelTag();

	IReadOnlyList<GameplayTag> GetOwnedTags();

	bool IsOwnedTag(GameplayTag tag);

	void OnActivation();

	void OnRestore();

	void OnCancel();

	void OnUpdate(float deltaTime);

	bool CanUpdate();
}
