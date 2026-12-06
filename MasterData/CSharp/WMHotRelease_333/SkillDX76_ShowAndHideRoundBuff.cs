public class SkillDX76_ShowAndHideRoundBuff : BaseSkillStatus
{
	private int _showRound;

	private int _hideRound;

	public SkillDX76_ShowAndHideRoundBuff(string param, MapGridItemCtrl gridTarget)
	{
		StatusId = 10076;
		GridTarget = gridTarget;
		int num = 0;
		string[] array = param.Split(';');
		_showRound = int.Parse(array[num++]);
		_hideRound = int.Parse(array[num++]);
		InitEventListenerInfo(88, OnBeforeChangeRound, this);
		InitEventListenerInfo(21, OnRoundEnd, this);
		InitEventListenerInfo(117, OnBeforeBlockShow, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 88);
		AddEventListener(performData, 21);
		AddEventListener(performData, 117);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 88);
		RemoveEventListener(performData, 21);
		RemoveEventListener(performData, 117);
	}

	private void OnBeforeBlockShow(int id, IParam param)
	{
		BeforeBlockShowParam beforeBlockShowParam = param as BeforeBlockShowParam;
		if (GridTarget.block == beforeBlockShowParam.block && _showRound != 1)
		{
			beforeBlockShowParam.needShow = false;
		}
	}

	private void OnBeforeChangeRound(int id, IParam param)
	{
		BeforeChangeRoundParam beforeChangeRoundParam = param as BeforeChangeRoundParam;
		int num = RoundManager.inst.CurRound + 1;
		if (num == _showRound)
		{
			ShowBlock(beforeChangeRoundParam.PerformData);
		}
	}

	private void OnRoundEnd(int id, IParam param)
	{
		RoundEndParam roundEndParam = param as RoundEndParam;
		int curRound = RoundManager.inst.CurRound;
		if (curRound + 1 == _hideRound)
		{
			RawUnitDeadCommand.CreateAndExcute(roundEndParam.PerformData, GridTarget.block, -1, DamageType.None, forceDead: true);
		}
	}

	private void ShowBlock(PerformData performData)
	{
		GridTarget.block.blockView.Show();
		GridTarget.GridSkillStart(performData);
	}
}
