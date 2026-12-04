using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class CFSMState_Level_Logic_Monster_ReturnToPost : CFSMState<LevelEntity, CFSMLevel_Logic_MonsterData>
{
	private int _enterFrame;

	private LgEntityReturnToPostComponent _returnPostCom;

	public override void OnInit()
	{
	}

	public override void OnEnter(int prevStateId)
	{
		_enterFrame = entity.region.level.levelFrame;
		if (data.alertValue != 0f)
		{
			data.alertValue = 0f;
		}
		data.lockingEntity = null;
		data.lockingEntityBeforeAttack = null;
	}

	public override void OnUpdate(float deltaTime)
	{
		if (_enterFrame > 0 && entity.region.level.levelFrame - _enterFrame > 45)
		{
			_returnPostCom = entity.AddComponent<LgEntityReturnToPostComponent>();
			_returnPostCom.Start(data.chaseStartPos);
			_enterFrame = 0;
		}
		data.isReturningToPost = _enterFrame > 0 || _returnPostCom.isRunning;
	}

	public override void OnExit()
	{
		entity.RemoveComponent<LgEntityReturnToPostComponent>();
		_returnPostCom = null;
		_enterFrame = 0;
		data.isOutOfPost = false;
		data.chaseStartPos = default;
	}

	public override void OnReset()
	{
		_returnPostCom = null;
		_enterFrame = 0;
		base.OnReset();
	}
}
