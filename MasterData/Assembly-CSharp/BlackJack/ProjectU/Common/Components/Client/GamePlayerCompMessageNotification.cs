using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompMessageNotification : GamePlayerCompBase, IGamePlayerCompMessageNotification, IGamePlayerMessageNotification, IGamePlayerComp, IGameEventPipeListener
{
	private static readonly HashSet<GameEventIdDefine> _0024Oeb = new HashSet<GameEventIdDefine>
	{
		GameEventIdDefine.MissionWaitForConfirm,
		GameEventIdDefine.CompletedCliqueMission,
		GameEventIdDefine.AddItem,
		GameEventIdDefine.PictureAlbumUnLock,
		GameEventIdDefine.CharacterFetterGroupUp,
		GameEventIdDefine.CharacterAchievementReached,
		GameEventIdDefine.RiftChapterUnlock,
		GameEventIdDefine.CardPoolOpen
	};

	[CompilerGenerated]
	private Action<NotificationMessage> _0024peb;

	private IGamePlayerCompBasicCtx _0024Peb;

	public event Action<NotificationMessage> EventOnMessageNotify
	{
		[CompilerGenerated]
		add
		{
			Action<NotificationMessage> action = _0024peb;
			Action<NotificationMessage> action2;
			do
			{
				action2 = action;
				Action<NotificationMessage> value2 = (Action<NotificationMessage>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024peb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<NotificationMessage> action = _0024peb;
			Action<NotificationMessage> action2;
			do
			{
				action2 = action;
				Action<NotificationMessage> value2 = (Action<NotificationMessage>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024peb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public GamePlayerCompMessageNotification(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "MessageNotification";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024peb = null;
		_0024Peb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtx>("BasicCtx");
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024RtD(this);
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024Oeb.ToList();
	}

	public void OnEvent(GameEvent p1)
	{
		if (!_0024Oeb.Contains(p1.m_eventId))
		{
			return;
		}
		switch (p1.m_eventId)
		{
		case GameEventIdDefine.MissionWaitForConfirm:
		{
			int p6 = (p1 as GameEventDefault).m_p1;
			switch (ConfigDataLoader.Instance.GetConfigDataMissionInfo(p6).MissionType)
			{
			case MissionType.MissionType_Achievements:
				_0024NjB(NotificationMessageType.NotificationMessageType_AchievementMissionComplete, p6);
				break;
			case MissionType.MissionType_Grow:
			case MissionType.MissionType_Campaign:
			case MissionType.MissionType_Arena:
			case MissionType.MissionType_Collection:
			case MissionType.MissionType_Activity:
			case MissionType.MissionType_GrowOverview:
			case MissionType.MissionType_CampaignOverview:
			case MissionType.MissionType_ArenaOverview:
			case MissionType.MissionType_CollectionOverview:
			case MissionType.MissionType_ActivityOverview:
				_0024NjB(NotificationMessageType.NotificationMessageType_CourseMissionComplete, p6);
				break;
			case MissionType.MissionType_Challenge:
				_0024NjB(NotificationMessageType.NotificationMessageType_ChallengeMissionComplete, p6);
				break;
			case MissionType.MissionType_ArenaChallenge:
				_0024NjB(NotificationMessageType.NotificationMessageType_ArenaChallengeMissionComplete, p6);
				break;
			}
			break;
		}
		case GameEventIdDefine.CompletedCliqueMission:
		{
			int p9 = (p1 as GameEventDefault).m_p1;
			_0024NjB(NotificationMessageType.NotificationMessageType_CliqueMissionComplete, p9);
			break;
		}
		case GameEventIdDefine.AddItem:
		{
			int p11 = (p1 as GameEventDefault).m_p1;
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p11);
			if (configDataItemInfo.ItemType == ItemType.ItemType_Recipe)
			{
				_0024NjB(NotificationMessageType.NotificationMessageType_RecipeGain, p11);
			}
			else if (configDataItemInfo.ItemType == ItemType.ItemType_WeaponRecipe)
			{
				_0024NjB(NotificationMessageType.NotificationMessageType_weaponReceipt, p11);
			}
			break;
		}
		case GameEventIdDefine.PictureAlbumUnLock:
		{
			int p10 = (p1 as GameEventDefault).m_p1;
			_0024NjB(NotificationMessageType.NotificationMessageType_PictureAlbumUnLock, p10);
			break;
		}
		case GameEventIdDefine.CharacterFetterGroupUp:
			if (_0024Peb._0024TJD(GameFunctionType.GameFunctionType_CharacterStarGroup))
			{
				GameEventDefault obj2 = p1 as GameEventDefault;
				int p7 = obj2.m_p1;
				int p8 = obj2.m_p4;
				_0024NjB(NotificationMessageType.NotificationMessageType_CharacterFooterGroupUp, p7, p8);
			}
			break;
		case GameEventIdDefine.CharacterAchievementReached:
			if (_0024Peb._0024TJD(GameFunctionType.GameFunctionType_CharacterStarGroup))
			{
				GameEventDefault obj = p1 as GameEventDefault;
				int p4 = obj.m_p1;
				int p5 = obj.m_p2;
				_0024NjB(NotificationMessageType.NotificationMessageType_FootprintAchievementComplete, p4, p5);
			}
			break;
		case GameEventIdDefine.RiftChapterUnlock:
		{
			int p3 = (p1 as GameEventDefault).m_p1;
			_0024NjB(NotificationMessageType.NotificationMessageType_RiftChapterUnLock, p3);
			break;
		}
		case GameEventIdDefine.CardPoolOpen:
		{
			int p2 = (p1 as GameEventDefault).m_p1;
			_0024NjB(NotificationMessageType.NotificationMessageType_SelectCardUnlock, p2);
			break;
		}
		}
	}

	private void _0024NjB(NotificationMessageType p1, params object[] p2)
	{
		if (_0024peb != null)
		{
			_0024peb(new NotificationMessage(p1, p2));
		}
	}
}
