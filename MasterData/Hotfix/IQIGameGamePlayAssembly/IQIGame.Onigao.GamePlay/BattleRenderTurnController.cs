using System.Collections.Generic;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class BattleRenderTurnController : BattleRenderBaseController
{
	public List<UnitView> beforeQueue = new List<UnitView>();

	public List<UnitView> afterQueue = new List<UnitView>();

	public UnitView current;

	public bool turnFirstPart;

	public void SyncAfterTurn(List<int> queue, bool bRoundStart)
	{
		if (bRoundStart)
		{
			current = null;
			ClearBefore();
		}
		beforeQueue.RemoveAll((UnitView x) => queue.Contains(x.guid));
		afterQueue.Clear();
		for (int num = 0; num < queue.Count; num++)
		{
			int num2 = queue.get_Item(num);
			if (num2 != current?.guid)
			{
				UnitView unit = ctrl.data.GetUnit(num2);
				if (unit != null)
				{
					afterQueue.Add(unit);
				}
			}
		}
		MsgDispatcher.Broadcast(MsgEventType.BattleView_TurnQueueChange, bRoundStart);
	}

	public void SetCurrent(int uid)
	{
		if (current != null)
		{
			beforeQueue.Add(current);
		}
		current = ctrl.data.GetUnit(uid);
	}

	protected override void OnBeforeRestart(BattleEnterPOD result)
	{
		beforeQueue.Clear();
		afterQueue.Clear();
		current = null;
		turnFirstPart = false;
	}

	private void ClearBefore()
	{
		beforeQueue.Clear();
	}
}
