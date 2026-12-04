using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class CFSMLevel_Logic_MonsterData : CFSMData
{
	public LevelHeroEntity lockingEntity;

	public LevelHeroEntity lockingEntityBeforeAttack;

	public bool isOutOfPost;

	public Vector3Logic chaseStartPos;

	public Vector3Logic? dirBeforeChase;

	public float alertValue;

	public bool isReturningToPost;

	public override void Clear()
	{
		lockingEntity = null;
		lockingEntityBeforeAttack = null;
		isOutOfPost = false;
		chaseStartPos = default;
		dirBeforeChase = null;
		alertValue = 0f;
		isReturningToPost = false;
	}
}
