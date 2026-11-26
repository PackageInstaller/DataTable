using System;
using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IElement : IClass
{
	EntityHandle attacker { get; }

	EntityHandle executor { get; }

	EntityHandle source { get; }

	EntityHandle creator { get; }

	EExecuteTargetType executeTargetType { get; set; }

	bool snapshot { get; set; }

	ulong snapshotKey { get; set; }

	bool inheritSnapshot { get; set; }

	bool isFromStackElement { get; set; }

	int numberLayers { get; set; }

	List<int> tags { get; set; }

	ConfigArray<int> cancelWithTags { get; set; }

	List<MyFloat> customFloatParams { get; set; }

	List<int> functionParams { get; set; }

	CustomBattleVerifyInfo elementVerifyInfo { get; set; }

	bool isPrivate { get; set; }

	int skillId { get; set; }

	int skillIndex { get; set; }

	ulong sourceParam { get; set; }

	ConfigObject config { get; set; }

	string configName => config.type.typeName.value;

	bool hasEffect { get; set; }

	bool forever { get; set; }

	bool RemoveWhenSwitchClient { get; set; }

	int categories { get; set; }

	int tag { get; set; }

	ECombineType combineType { get; set; }

	EEntityTypeFilter affectedEntityType { get; set; }

	int combineNumber { get; set; }

	int stateType { get; set; }

	float beginLocalTime { get; }

	float endTime { get; }

	float duration { get; }

	float totalTime { get; }

	bool isLasting { get; set; }

	int elementId { get; set; }

	bool free { get; set; }

	bool exitBattleClear { get; set; }

	bool isRemote { get; set; }

	ulong uniqueId { get; set; }

	ulong parentUniqueId { get; set; }

	EElementClearType clearType { get; set; }

	int maxCount { get; set; }

	ulong fromPlayerUniqueId { get; set; }

	Action<ulong> OnResetCallback { get; set; }

	bool IsOwnDeadRemove { get; set; }

	bool isPause { get; }

	int kiBoApplyType { get; }

	ulong customReboundId { get; }

	uint customReboundType { get; }

	EElementType elementType { get; set; }

	ConfigArray<int> types { get; set; }

	ConfigArray<int> baseIntParams { get; set; }

	int elementConfigId { get; set; }

	ConfigArray<ConfigElementEffect> baseEffectParams { get; set; }

	VString elementNameVS { get; set; }

	string elementName { get; }

	int mutuallyExclusiveId { get; set; }

	int FunctionParams(int index);

	void SetExecutor(BaseElement element, EntityHandle executor);

	void SetExecutor(EntityHandle attacker, EntityHandle executor, EntityHandle source = null, EntityHandle creator = null);

	void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo);

	bool BeforeExecute();

	void Register();

	void Unregister();

	void CollectExecuteParams();

	void Execute();

	void Update(float deltaTime, float timeScale);

	void CopyTo(ref IElement element);

	void Combine(IElement element);

	void Filtered();

	void DecreaseLayer(int count);

	void SetLayer(int count);

	void CollectAttributeEntries(List<AttributeEntry> attributeEntries);

	void OverrideAttributeEntries(List<AttributeEntry> attributeEntries);

	void SetCurrentCollisionInfo(CollisionInfo collisionInfo);

	void SetChildElement(IElement element);

	CollisionInfo GetCurrentCollisionInfo();

	AttackPointInfo GetCurrentAttackPointInfo();

	void SwitchToLocal();

	void SwitchToRemote();

	void SetPause(string _tag, MixBool.ETriState eTriState);

	void SetCustomReboundId(ulong _customReboundId);

	void SetCustomReboundType(uint customReboundType);
}
