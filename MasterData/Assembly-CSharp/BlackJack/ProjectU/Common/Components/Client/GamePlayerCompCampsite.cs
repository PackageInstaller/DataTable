using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompCampsite(IGamePlayerCompOwner _1) : GamePlayerCompCampsiteBase(_1), IGamePlayerCompCampsite, IGamePlayerCompCampsiteBase, IGamePlayerComp, IGamePlayerCampsiteBase, IGamePlayerCampsite
{
	[CompilerGenerated]
	private Action<int> _0024XAb;

	protected List<ConfigDataOperationInCamp> m_lockedOperations = new List<ConfigDataOperationInCamp>();

	public event Action<int> EventOnOperationInCampUnlock
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024XAb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024XAb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024XAb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024XAb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		foreach (KeyValuePair<int, ConfigDataOperationInCamp> item in ConfigDataLoader.Instance.GetAllConfigDataOperationInCamp())
		{
			if (!m_compConditionBase._0024kkD(item.Value.AppearCondition, out var _))
			{
				m_lockedOperations.Add(item.Value);
			}
		}
		return true;
	}

	public void _0024cPd(int _1, int _1, int _1, sbyte _1)
	{
		_0024jGD(_1, _1, _1);
	}

	public void _0024CPd(int _1, int _1, int _1, sbyte _1)
	{
		if (_0024zMB(_1, _1) && !_0024cGD(_1))
		{
			_0024jGD(_1, _1, _1);
		}
	}

	public void _0024dPd(int _1)
	{
		m_dcBase.SetSelectedCampId(_1);
	}

	public void _0024DPd(int _1)
	{
		m_dcBase.SetCurrentMusicId(_1);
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

	public override void OnEvent(GameEvent _1)
	{
		base.OnEvent(_1);
		switch (_1.m_eventId)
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
				if (m_compConditionBase._0024kkD(m_lockedOperations.get_Item(num).AppearCondition, out var _))
				{
					if (_0024XAb != null)
					{
						_0024XAb(m_lockedOperations.get_Item(num).ID);
					}
					m_lockedOperations.RemoveAt(num);
				}
			}
			break;
		}
		}
	}
}
