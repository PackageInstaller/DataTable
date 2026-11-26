using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.Args;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class SummonBehaviorData : SkillBehaviorData
{
	public int summonUnitId;

	public ESummonedEntityType summonEntityType;

	public ESummonPointType summonPointType;

	public ESummonPositionType summonPositionType;

	public ESummonInheritType summonInheritType;

	public ESummonInheritTargetType summonInheritTargetType;

	public string recordPositionIndex;

	public int summonLifeTime;

	public int summonCount;

	public int summonTotalMaxCount;

	public bool dieWithOwner;

	public bool dieWithOutBattle;

	public bool dieWithChangeHero;

	public bool useFindPoint;

	public int dieOutTimeSkill;

	public int dieOutMaxCountSkill;

	public int dieWithChangeHeroSkill;

	public int dieWithOwnerSkill;

	public ESummonCountType summonCountType;

	public MyVector3 rotOffset;

	public string effectPath = string.Empty;

	public bool ground;

	public bool xAxisRotFreeze;

	public bool yAxisRotFreeze;

	public bool zAxisRotFreeze;

	public List<MyVector3> attributeData = new List<MyVector3>();

	public List<MyVector3> spawnVector3s = new List<MyVector3>();

	public bool needSummonLevel;

	public int summonLevel;

	public string mediaPackName;

	public float yOffset;

	public bool isCombo;

	public float capsuleHeight;

	public float capsuleRadius;

	public bool itemUseHpBar;

	public Vector3 itemHpBarOffset;

	public bool followOwnerControl = true;

	public bool customDieEffect;

	public DeadStateArgs.EEffectStageType dieEffectStageType;

	public string dieEffectMediaPack;

	public int dieFadeDuration;

	public string dieStateName;

	public bool isSkillBornShow;

	public int summonDelayTime;

	public Vector3 summonEffectOffset = Vector3.zero;

	public Vector3 summonEffectScale = Vector3.one;

	public override Type runtimeType => typeof(SummonBehavior);

	public override bool runOnRemote => false;

	public string GetPath()
	{
		if (string.IsNullOrEmpty(mediaPackName))
		{
			return effectPath;
		}
		TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(mediaPackName);
		if (mediaPack == null || string.IsNullOrEmpty(mediaPack.GetVfxPrefab(0)))
		{
			return effectPath;
		}
		return mediaPack.GetVfxPrefab(0);
	}
}
