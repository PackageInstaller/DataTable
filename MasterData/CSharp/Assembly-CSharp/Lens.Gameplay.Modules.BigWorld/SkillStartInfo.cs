using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public struct SkillStartInfo
{
	public int skillId;

	public int skillIndex;

	public float angle;

	public float cd;

	public int segment;

	public Vector3 pos;

	public ulong targetId;

	public ulong selfId;

	public CustomBattleVerifyInfo skillVerifyInfo;

	public float selfCd;

	public float publicCd;

	public float gcd;

	public bool breakCombine;

	public bool needTimelinePerformance;
}
