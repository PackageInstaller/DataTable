using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompCampsite(IGamePlayerCompOwner p1) : GamePlayerCompCampsiteBase(p1), IGamePlayerCompCampsite, IGamePlayerCompCampsiteBase, IGamePlayerComp, IGamePlayerCampsiteBase, IGamePlayerCampsite
{
	[CompilerGenerated]
	private Action<int> _0024Qdb;

	protected List<ConfigDataOperationInCamp> m_lockedOperations = new List<ConfigDataOperationInCamp>();

	public event Action<int> EventOnOperationInCampUnlock
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024Qdb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Qdb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024Qdb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Qdb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		foreach (KeyValuePair<int, ConfigDataOperationInCamp> item in ConfigDataLoader.Instance.GetAllConfigDataOperationInCamp())
		{
			if (!m_compConditionBase._0024cQD(item.Value.AppearCondition, out var _))
			{
				m_lockedOperations.Add(item.Value);
			}
		}
		return true;
	}

	public void _0024ivd(int p1, int p2, int p3, sbyte p4)
	{
		_0024JMD(p2, p3, p4);
	}

	public void _0024Ivd(int p1, int p2, int p3, sbyte p4)
	{
		if (_0024GOB(p3, p4) && !_0024CMD(p3))
		{
			_0024JMD(p2, p3, p4);
		}
	}

	public void _0024jvd(int p1)
	{
		m_dcBase.SetSelectedCampId(p1);
	}

	public void _0024Jvd(int p1)
	{
		m_dcBase.SetCurrentMusicId(p1);
	}

	public override List<GameEventIdDefine> GetSupportEventIds()
	{
		List<GameEventIdDefine> supportEventIds = base.GetSupportEventIds();
		supportEventIds.AddUnique(GameEventIdDefine.CompleteWayPointEvent);
		supportEventIds.AddUnique(GameEventIdDefine.PlayerLevelUp);
		supportEventIds.AddUnique(GameEventIdDefine.RiftSectionPass);
		supportEventIds.AddUnique(GameEventIdDefine.SelectCard);
		supportEventIds.AddUnique(GameEventIdDefine.CompleteMission);
		supportEventIds.AddUnique(GameEventIdDefine.MissionWaitForConfirm);
		supportEventIds.AddUnique(GameEventIdDefine.CampDialogComplete);
		return supportEventIds;
	}

	public override void OnEvent(GameEvent p1)
	{
		base.OnEvent(p1);
		switch (p1.m_eventId)
		{
		case GameEventIdDefine.PlayerLevelUp:
		case GameEventIdDefine.RiftSectionPass:
		case GameEventIdDefine.SelectCard:
		case GameEventIdDefine.CompleteMission:
		case GameEventIdDefine.MissionWaitForConfirm:
		case GameEventIdDefine.CompleteWayPointEvent:
		case GameEventIdDefine.CampDialogComplete:
		{
			if (m_lockedOperations.Count == 0)
			{
				break;
			}
			for (int num = m_lockedOperations.Count - 1; num >= 0; num--)
			{
				if (m_compConditionBase._0024cQD(m_lockedOperations.get_Item(num).AppearCondition, out var _))
				{
					if (_0024Qdb != null)
					{
						_0024Qdb(m_lockedOperations.get_Item(num).ID);
					}
					m_lockedOperations.RemoveAt(num);
				}
			}
			break;
		}
		}
	}
}
