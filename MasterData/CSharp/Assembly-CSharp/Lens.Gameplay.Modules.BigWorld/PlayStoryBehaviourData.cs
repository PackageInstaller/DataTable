using System;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PlayStoryBehaviourData : SkillBehaviorData
{
	public int storyID;

	public bool isContinuous;

	public bool isPageMaskElapse = true;

	public WorldConst.BattleStoryPlayCenterType CenterType;

	public int worldMapId = -1;

	public int monsterIdx = -1;

	public bool useMonsterRotation;

	public Vector3 position;

	public Vector3 eulerAngle;

	public override Type runtimeType => typeof(PlayStoryBehaviour);

	public override bool runOnRemote => false;
}
