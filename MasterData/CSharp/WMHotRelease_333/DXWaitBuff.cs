using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class DXWaitBuff : BaseSkillCtrl
{
	private const float INTERVAL = 0.8f;

	private bool _roundBegin;

	private List<int> _key = new List<int>();

	private Dictionary<int, List<IBlockTrigger>> _dicGroups = new Dictionary<int, List<IBlockTrigger>>();

	private List<IBlockTrigger> _blockTrigger = new List<IBlockTrigger>();

	public static DXWaitBuff inst
	{
		[CompilerGenerated]
		get
		{
			return BattleGridEffectHandler.inst.dXWaitBuff;
		}
	}

	public DXWaitBuff(bool roundBegin)
	{
		_roundBegin = roundBegin;
		if (roundBegin)
		{
			BattleEventSystem.Inst.AddEventListener(0, OnBattleRound, this);
		}
	}

	public override void End(PerformData performData)
	{
		if (_roundBegin)
		{
			BattleEventSystem.Inst.RemoveEventListener(0, OnBattleRound, this);
		}
	}

	private void OnBattleRound(int eventId, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		PerformData performData = battleRoundEvtParam.PerformData;
		float num = CameraFocus(performData);
		if (num != 0f)
		{
			WaitPerformData battleData = BattleDataPool.Inst.GetBattleData<WaitPerformData>();
			battleData.wait = num;
			performData.AppendPerform(battleData);
		}
	}

	public void ReadyToTrigger(IBlockTrigger dxSkill)
	{
		if (dxSkill.GetFocusIndex() != 0)
		{
			_blockTrigger.Add(dxSkill);
		}
	}

	private float CameraFocus(PerformData performData)
	{
		if (_blockTrigger.Count == 0)
		{
			return 0f;
		}
		_blockTrigger.Sort((IBlockTrigger a, IBlockTrigger b) => (a.GetFocusIndex() > b.GetFocusIndex()) ? 1 : ((a.GetFocusIndex() < b.GetFocusIndex()) ? (-1) : 0));
		for (int num = 0; num < _blockTrigger.Count; num++)
		{
			IBlockTrigger blockTrigger = _blockTrigger.get_Item(num);
			int focusIndex = blockTrigger.GetFocusIndex();
			if (!_dicGroups.ContainsKey(focusIndex))
			{
				_key.Add(focusIndex);
				List<IBlockTrigger> list = new List<IBlockTrigger>();
				list.Add(blockTrigger);
				_dicGroups.set_Item(focusIndex, list);
			}
			else
			{
				_dicGroups.get_Item(focusIndex).Add(blockTrigger);
			}
		}
		int keyCount = _key.Count;
		float result = (float)keyCount * 0.8f;
		for (int num2 = 0; num2 < keyCount; num2++)
		{
			int index = num2;
			WMTimer.Delay(0.8f * (float)index, () =>
			{
				List<IBlockTrigger> list2 = _dicGroups.get_Item(_key.get_Item(index));
				GridVector centerPos = GetCenterPos(list2);
				GameCamera.inst.LookAtSmooth(centerPos);
				for (int i = 0; i < list2.Count; i++)
				{
					list2.get_Item(i).Trigger(performData);
				}
				if (index == keyCount - 1)
				{
					ClearTrigger();
				}
			});
		}
		return result;
	}

	private GridVector GetCenterPos(List<IBlockTrigger> triggers)
	{
		if (triggers.Count == 1)
		{
			return triggers.get_Item(0).GetGridPos();
		}
		GridVector zero = GridVector.zero;
		int count = triggers.Count;
		for (int i = 0; i < count; i++)
		{
			zero += triggers.get_Item(i).GetGridPos();
		}
		return new GridVector(zero.x / count, zero.y / count);
	}

	private void ClearTrigger()
	{
		_blockTrigger.Clear();
		_key.Clear();
		_dicGroups.Clear();
	}
}
