using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompTreasureBox : BattleCompBase, IBattleCompTreasureBox, IBattleCompBase, IBattleEventProcessor
{
	private List<ActionProcess> _0024tx = new List<ActionProcess>();

	private List<int> _0024Tx = new List<int>();

	private List<BattleTreasureBox> _0024ux = new List<BattleTreasureBox>();

	[CompilerGenerated]
	private Action<BattleActorChar> _0024Ux;

	public event Action<BattleActorChar> EventOnGainTreasureBoxes
	{
		[CompilerGenerated]
		add
		{
			Action<BattleActorChar> action = _0024Ux;
			Action<BattleActorChar> action2;
			do
			{
				action2 = action;
				Action<BattleActorChar> value2 = (Action<BattleActorChar>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Ux, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleActorChar> action = _0024Ux;
			Action<BattleActorChar> action2;
			do
			{
				action2 = action;
				Action<BattleActorChar> value2 = (Action<BattleActorChar>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Ux, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public BattleCompTreasureBox(IBattleCompOwner p1, IEnumerable<int> p2)
		: base(p1)
	{
		if (p2 != null)
		{
			_0024Tx.AddRange(p2);
		}
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		foreach (ConfigDataBattleTreasureBoxInfo battleTreasureBoxInfo in m_compBasicCtx._0024yeC().BattleTreasureBoxInfos)
		{
			if (!_0024Tx.Contains(battleTreasureBoxInfo.ID))
			{
				BattleTreasureBox battleTreasureBox = new BattleTreasureBox();
				battleTreasureBox.m_treasureBoxId = battleTreasureBoxInfo.ID;
				battleTreasureBox.m_confTreasureBoxInfo = battleTreasureBoxInfo;
				_0024ux.Add(battleTreasureBox);
			}
		}
		return true;
	}

	public IEnumerable<int> _0024OHd()
	{
		return _0024ux.Select((BattleTreasureBox p1) => p1.m_treasureBoxId);
	}

	public IEnumerable<int> _0024pHd()
	{
		return from p1 in _0024ux.FindAll((BattleTreasureBox p1) => p1.m_isGained)
			select p1.m_treasureBoxId;
	}

	public IEnumerable<int> _0024PHd()
	{
		List<int> list = null;
		foreach (BattleTreasureBox item in _0024ux)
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

	public void _0024lVC(BattleEvent p1)
	{
		if (p1._0024bzA() == BattleEventType.BattleEventType_OnActorActionExec)
		{
			_0024CCb();
		}
		else if (p1._0024bzA() == BattleEventType.BattleEventType_OnLose)
		{
			_0024DCb();
		}
	}

	private void _0024CCb()
	{
		foreach (BattleTreasureBox item in _0024ux)
		{
			if (item.m_isGained)
			{
				continue;
			}
			BattleActorChar battleActorChar = m_owner._0024tDd()._0024UVC(new Grid2D(item.m_confTreasureBoxInfo.PositionX, item.m_confTreasureBoxInfo.PositionY));
			if (battleActorChar == null || battleActorChar._0024iGC() || battleActorChar._0024BGC() != BattleTeamType.TeamA)
			{
				continue;
			}
			item.m_isGained = true;
			_0024dCb(battleActorChar, item.m_confTreasureBoxInfo);
			BattleRecord battleRecord = m_owner._0024xDd()._0024YBd();
			if (!battleRecord.m_treasureBoxIds.Contains(item.m_treasureBoxId))
			{
				battleRecord.m_treasureBoxIds.Add(item.m_treasureBoxId);
				if (_0024Ux != null)
				{
					_0024Ux(battleActorChar);
				}
			}
		}
	}

	private void _0024dCb(BattleActorChar p1, ConfigDataBattleTreasureBoxInfo p2)
	{
		_0024tx.Add(ProcessFactory._0024Uab(ProcessType.ProcessType_BlockBar));
		ActionProcessBattleTreasureBoxGained actionProcessBattleTreasureBoxGained = ProcessFactory._0024vab<ActionProcessBattleTreasureBoxGained>(ProcessType.ProcessType_BattleTreasureBoxGained);
		actionProcessBattleTreasureBoxGained.m_battleTreasureBoxInfo = p2;
		actionProcessBattleTreasureBoxGained.m_actor = p1;
		_0024tx.Add(actionProcessBattleTreasureBoxGained);
		_0024tx.Add(ProcessFactory._0024Uab(ProcessType.ProcessType_BlockBar));
		m_owner._0024sDd()._0024rEC(_0024tx);
		_0024tx.Clear();
	}

	private void _0024DCb()
	{
		foreach (BattleTreasureBox item in _0024ux)
		{
			item.m_isGained = false;
		}
	}
}
