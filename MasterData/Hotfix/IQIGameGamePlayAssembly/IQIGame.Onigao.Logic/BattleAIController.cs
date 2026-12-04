using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class BattleAIController : TController
{
	private BattlePlayController mPlayCtrl;

	public BehaviacManager aiMgr => Singleton<SBattleLogicModule>.Instance.behaviacManager;

	public void Initialize(BattlePlayController playCtrl)
	{
	}

	protected override void OnDispose()
	{
	}

	public override void Dispose()
	{
		base.Dispose();
	}
}
