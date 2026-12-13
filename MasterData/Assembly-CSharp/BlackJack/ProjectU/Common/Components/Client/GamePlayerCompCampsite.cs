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
	private Action<int> _0024tCb;

	protected List<ConfigDataOperationInCamp> m_lockedOperations = new List<ConfigDataOperationInCamp>();

	public event Action<int> EventOnOperationInCampUnlock
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024tCb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024tCb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024tCb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024tCb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		foreach (KeyValuePair<int, ConfigDataOperationInCamp> item in ConfigDataLoader.Instance.GetAllConfigDataOperationInCamp())
		{
			if (!m_compConditionBase._0024aPD(item.Value.AppearCondition, out var _))
			{
				m_lockedOperations.Add(item.Value);
			}
		}
		return true;
	}

	public void _0024gud(int _1, int _1, int _1, sbyte _1)
	{
		_0024HLD(_1, _1, _1);
	}

	public void _0024Gud(int _1, int _1, int _1, sbyte _1)
	{
		if (_0024yNB(_1, _1) && !_0024ALD(_1))
		{
			_0024HLD(_1, _1, _1);
		}
	}

	public void _0024hud(int _1)
	{
		m_dcBase.SetSelectedCampId(_1);
	}

	public void _0024Hud(int _1)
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
				if (m_compConditionBase._0024aPD(m_lockedOperations.get_Item(num).AppearCondition, out var _))
				{
					if (_0024tCb != null)
					{
						_0024tCb(m_lockedOperations.get_Item(num).ID);
					}
					m_lockedOperations.RemoveAt(num);
				}
			}
			break;
		}
		}
	}
}
