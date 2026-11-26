using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Common.Tools;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("召唤")]
public class TSummonElementParams : TElementParams
{
	public int summonUnitId;

	public ESummonedEntityType summonType;

	public ESummonPropertyType summonPropertyType;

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

	public int summonPointType;

	public bool ground;

	public ESummonPositionType summonPositionType;

	public ESummonInheritType summonInheritType;

	public ESummonInheritTargetType summonInheritTargetType;

	public MyVector3 rotOffset = MyVector3.zero;

	public List<MyVector3> summonPoints = new List<MyVector3>();

	public List<Vector3Int> attributeData = new List<Vector3Int>();

	public string effect = "";

	public string summonEffectMediaPack = "";

	public bool isCombo;

	public float capsuleHeight;

	public float capsuleRadius;

	public bool isGetTargetList;

	public bool itemUseHpBar;

	public Vector3 itemHpBarOffset;

	public bool followOwnerControl = true;

	public bool isSkillBornShow;

	public bool useBulletRot;

	public int summonDelayTime;

	public Vector3 summonEffectOffset = Vector3.zero;

	public Vector3 summonEffectScale = Vector3.one;

	public override EElementType EElementType => EElementType.SummonElement;

	public override Type RuntimeType => typeof(SummonElement);
}
