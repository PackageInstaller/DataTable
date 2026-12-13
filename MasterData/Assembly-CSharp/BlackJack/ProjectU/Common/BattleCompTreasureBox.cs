using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompTreasureBox : BattleCompBase, IBattleCompTreasureBox, IBattleCompBase, IBattleEventProcessor
{
	private List<ActionProcess> _0024ZW = new List<ActionProcess>();

	private List<int> _0024ax = new List<int>();

	private List<BattleTreasureBox> _0024Ax = new List<BattleTreasureBox>();

	[CompilerGenerated]
	private Action<BattleActorChar> _0024bx;

	public event Action<BattleActorChar> EventOnGainTreasureBoxes
	{
		[CompilerGenerated]
		add
		{
			Action<BattleActorChar> action = _0024bx;
			Action<BattleActorChar> action2;
			do
			{
				action2 = action;
				Action<BattleActorChar> value2 = (Action<BattleActorChar>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024bx, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleActorChar> action = _0024bx;
			Action<BattleActorChar> action2;
			do
			{
				action2 = action;
				Action<BattleActorChar> value2 = (Action<BattleActorChar>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024bx, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public BattleCompTreasureBox(IBattleCompOwner _1, IEnumerable<int> _1)
		: base(_1)
	{
		if (_1 != null)
		{
			_0024ax.AddRange(_1);
		}
	}

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		foreach (ConfigDataBattleTreasureBoxInfo battleTreasureBoxInfo in m_compBasicCtx._0024hzc().BattleTreasureBoxInfos)
		{
			if (!_0024ax.Contains(battleTreasureBoxInfo.ID))
			{
				BattleTreasureBox battleTreasureBox = new BattleTreasureBox();
				battleTreasureBox.m_treasureBoxId = battleTreasureBoxInfo.ID;
				battleTreasureBox.m_confTreasureBoxInfo = battleTreasureBoxInfo;
				_0024Ax.Add(battleTreasureBox);
			}
		}
		return true;
	}

	public IEnumerable<int> _0024Kcd()
	{
		return _0024Ax.Select((BattleTreasureBox battleTreasureBox) => battleTreasureBox.m_treasureBoxId);
	}

	public IEnumerable<int> _0024lcd()
	{
		return from battleTreasureBox in _0024Ax.FindAll((BattleTreasureBox battleTreasureBox) => battleTreasureBox.m_isGained)
			select battleTreasureBox.m_treasureBoxId;
	}

	public IEnumerable<int> _0024Lcd()
	{
		List<int> list = null;
		foreach (BattleTreasureBox item in _0024Ax)
		{
			if (!item.m_isGained)
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(item.m_treasureBoxId);
			}
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return list;
	}

	public void _0024iqC(BattleEvent _1)
	{
		if (_1._0024FYA() == BattleEventType.BattleEventType_OnActorActionExec)
		{
			_0024wBb();
		}
		else if (_1._0024FYA() == BattleEventType.BattleEventType_OnLose)
		{
			_0024xBb();
		}
	}

	private void _0024wBb()
	{
		foreach (BattleTreasureBox item in _0024Ax)
		{
			if (item.m_isGained)
			{
				continue;
			}
			BattleActorChar battleActorChar = m_owner._0024pyC()._0024RqC(new Grid2D(item.m_confTreasureBoxInfo.PositionX, item.m_confTreasureBoxInfo.PositionY));
			if (battleActorChar == null || battleActorChar._0024QbC() || battleActorChar._0024kbC() != BattleTeamType.TeamA)
			{
				continue;
			}
			item.m_isGained = true;
			_0024WBb(battleActorChar, item.m_confTreasureBoxInfo);
			BattleRecord battleRecord = m_owner._0024tyC()._0024VwC();
			if (!battleRecord.m_treasureBoxIds.Contains(item.m_treasureBoxId))
			{
				battleRecord.m_treasureBoxIds.Add(item.m_treasureBoxId);
				if (_0024bx != null)
				{
					_0024bx(battleActorChar);
				}
			}
		}
	}

	private void _0024WBb(BattleActorChar _1, ConfigDataBattleTreasureBoxInfo _1)
	{
		_0024ZW.Add(ProcessFactory._0024OZA(ProcessType.ProcessType_BlockBar));
		ActionProcessBattleTreasureBoxGained actionProcessBattleTreasureBoxGained = ProcessFactory._0024pZA<ActionProcessBattleTreasureBoxGained>(ProcessType.ProcessType_BattleTreasureBoxGained);
		actionProcessBattleTreasureBoxGained.m_battleTreasureBoxInfo = _1;
		actionProcessBattleTreasureBoxGained.m_actor = _1;
		_0024ZW.Add(actionProcessBattleTreasureBoxGained);
		_0024ZW.Add(ProcessFactory._0024OZA(ProcessType.ProcessType_BlockBar));
		m_owner._0024oyC()._0024aZc(_0024ZW);
		_0024ZW.Clear();
	}

	private void _0024xBb()
	{
		foreach (BattleTreasureBox item in _0024Ax)
		{
			item.m_isGained = false;
		}
	}
}
