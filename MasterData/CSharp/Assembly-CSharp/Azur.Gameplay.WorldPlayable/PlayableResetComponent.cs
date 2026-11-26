using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableResetComponent : PlayableUnitComponent
{
	public int resetCount { get; private set; }

	public int businessResetCount { get; set; }

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		resetCount = 0;
		businessResetCount = 0;
		RemoveResetRangeCheck();
	}

	public override void OnPlayableStart()
	{
		AddResetRangeCheckByConfig();
	}

	public override void OnPlayableStopped()
	{
		RemoveResetRangeCheck();
	}

	public override void OnPlayableReset()
	{
		resetCount++;
	}

	private void AddResetRangeCheckByConfig()
	{
		TDPlayable data = TDBaseTable<TDPlayableTable, TDPlayable, int>.GetData(playableUnit.id);
		if (data == null)
		{
			MJLog.LogError("玩法增加范围重置未找到玩法配置 玩法id:{0}", playableUnit.id, ELogModule.Playable);
			return;
		}
		PlayableRangeCheckComponent playableRangeCheckComponent = playableUnit?.GetComponent<PlayableRangeCheckComponent>();
		if (playableRangeCheckComponent == null)
		{
			MJLog.LogError("玩法增加范围重置未找到范围检测组件 玩法id:{0}", playableUnit?.id, ELogModule.Playable);
			return;
		}
		float range = data.GetRange();
		if (range > 0f)
		{
			playableRangeCheckComponent.RemoveRangeCheck(StopPlayableOnLeaveRange);
			playableRangeCheckComponent.AddRangeCheck(-1, range, triggerOnInit: true, checkTransfer: true, StopPlayableOnLeaveRange);
		}
	}

	private void StopPlayableOnLeaveRange(bool isIn, int playableId)
	{
		if (!isIn && playableUnit != null)
		{
			AzurWorld.PlayableUnitMgr.TryStopPlayable(playableUnit);
		}
	}

	private void RemoveResetRangeCheck()
	{
		(playableUnit?.GetComponent<PlayableRangeCheckComponent>())?.RemoveRangeCheck(StopPlayableOnLeaveRange);
	}
}
