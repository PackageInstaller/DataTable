using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompTreasureBox : BattleCompBase, IBattleCompTreasureBox, IBattleCompBase, IBattleEventProcessor
{
	private List<ActionProcess> _0024Cx = new List<ActionProcess>();

	private List<int> _0024dx = new List<int>();

	private List<BattleTreasureBox> _0024Dx = new List<BattleTreasureBox>();

	[CompilerGenerated]
	private Action<BattleActorChar> _0024ex;

	public event Action<BattleActorChar> EventOnGainTreasureBoxes
	{
		[CompilerGenerated]
		add
		{
			Action<BattleActorChar> action = _0024ex;
			Action<BattleActorChar> action2;
			do
			{
				action2 = action;
				Action<BattleActorChar> value2 = (Action<BattleActorChar>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024ex, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleActorChar> action = _0024ex;
			Action<BattleActorChar> action2;
			do
			{
				action2 = action;
				Action<BattleActorChar> value2 = (Action<BattleActorChar>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024ex, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public BattleCompTreasureBox(IBattleCompOwner _1, IEnumerable<int> _1)
		: base(_1)
	{
		if (_1 != null)
		{
			_0024dx.AddRange(_1);
		}
	}

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		foreach (ConfigDataBattleTreasureBoxInfo battleTreasureBoxInfo in m_compBasicCtx._0024dDC().BattleTreasureBoxInfos)
		{
			if (!_0024dx.Contains(battleTreasureBoxInfo.ID))
			{
				BattleTreasureBox battleTreasureBox = new BattleTreasureBox();
				battleTreasureBox.m_treasureBoxId = battleTreasureBoxInfo.ID;
				battleTreasureBox.m_confTreasureBoxInfo = battleTreasureBoxInfo;
				_0024Dx.Add(battleTreasureBox);
			}
		}
		return true;
	}

	public IEnumerable<int> _0024MGd()
	{
		return _0024Dx.Select((BattleTreasureBox battleTreasureBox) => battleTreasureBox.m_treasureBoxId);
	}

	public IEnumerable<int> _0024nGd()
	{
		return from battleTreasureBox in _0024Dx.FindAll((BattleTreasureBox battleTreasureBox) => battleTreasureBox.m_isGained)
			select battleTreasureBox.m_treasureBoxId;
	}

	public IEnumerable<int> _0024NGd()
	{
		List<int> list = null;
		foreach (BattleTreasureBox item in _0024Dx)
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

	public void _0024KUC(BattleEvent _1)
	{
		if (_1._0024GYA() == BattleEventType.BattleEventType_OnActorActionExec)
		{
			_0024XBb();
		}
		else if (_1._0024GYA() == BattleEventType.BattleEventType_OnLose)
		{
			_0024YBb();
		}
	}

	private void _0024XBb()
	{
		foreach (BattleTreasureBox item in _0024Dx)
		{
			if (item.m_isGained)
			{
				continue;
			}
			BattleActorChar battleActorChar = m_owner._0024rCd()._0024uUC(new Grid2D(item.m_confTreasureBoxInfo.PositionX, item.m_confTreasureBoxInfo.PositionY));
			if (battleActorChar == null || battleActorChar._0024MFC() || battleActorChar._0024gFC() != BattleTeamType.TeamA)
			{
				continue;
			}
			item.m_isGained = true;
			_0024yBb(battleActorChar, item.m_confTreasureBoxInfo);
			BattleRecord battleRecord = m_owner._0024vCd()._0024XAd();
			if (!battleRecord.m_treasureBoxIds.Contains(item.m_treasureBoxId))
			{
				battleRecord.m_treasureBoxIds.Add(item.m_treasureBoxId);
				if (_0024ex != null)
				{
					_0024ex(battleActorChar);
				}
			}
		}
	}

	private void _0024yBb(BattleActorChar _1, ConfigDataBattleTreasureBoxInfo _1)
	{
		_0024Cx.Add(ProcessFactory._0024qZA(ProcessType.ProcessType_BlockBar));
		ActionProcessBattleTreasureBoxGained actionProcessBattleTreasureBoxGained = ProcessFactory._0024QZA<ActionProcessBattleTreasureBoxGained>(ProcessType.ProcessType_BattleTreasureBoxGained);
		actionProcessBattleTreasureBoxGained.m_battleTreasureBoxInfo = _1;
		actionProcessBattleTreasureBoxGained.m_actor = _1;
		_0024Cx.Add(actionProcessBattleTreasureBoxGained);
		_0024Cx.Add(ProcessFactory._0024qZA(ProcessType.ProcessType_BlockBar));
		m_owner._0024qCd()._0024wDC(_0024Cx);
		_0024Cx.Clear();
	}

	private void _0024YBb()
	{
		foreach (BattleTreasureBox item in _0024Dx)
		{
			item.m_isGained = false;
		}
	}
}
