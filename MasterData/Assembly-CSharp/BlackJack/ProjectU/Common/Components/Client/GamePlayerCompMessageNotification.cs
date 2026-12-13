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
	private static readonly HashSet<GameEventIdDefine> _0024UBb = new HashSet<GameEventIdDefine>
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
	private Action<NotificationMessage> _0024vBb;

	private IGamePlayerCompBasicCtx _0024VBb;

	public event Action<NotificationMessage> EventOnMessageNotify
	{
		[CompilerGenerated]
		add
		{
			Action<NotificationMessage> action = _0024vBb;
			Action<NotificationMessage> action2;
			do
			{
				action2 = action;
				Action<NotificationMessage> value2 = (Action<NotificationMessage>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024vBb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<NotificationMessage> action = _0024vBb;
			Action<NotificationMessage> action2;
			do
			{
				action2 = action;
				Action<NotificationMessage> value2 = (Action<NotificationMessage>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024vBb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public GamePlayerCompMessageNotification(IGamePlayerCompOwner _1)
		: base(_1)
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
		_0024vBb = null;
		_0024VBb = _0024kPB()._0024ikD<IGamePlayerCompBasicCtx>("BasicCtx");
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024ZMD(this);
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024UBb.ToList();
	}

	public void OnEvent(GameEvent _1)
	{
		if (!_0024UBb.Contains(_1.m_eventId))
		{
			return;
		}
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.MissionWaitForConfirm:
		{
			int p5 = (_1 as GameEventDefault).m_p1;
			switch (ConfigDataLoader.Instance.GetConfigDataMissionInfo(p5).MissionType)
			{
			case MissionType.MissionType_Achievements:
				_0024tHB(NotificationMessageType.NotificationMessageType_AchievementMissionComplete, p5);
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
				_0024tHB(NotificationMessageType.NotificationMessageType_CourseMissionComplete, p5);
				break;
			case MissionType.MissionType_Challenge:
				_0024tHB(NotificationMessageType.NotificationMessageType_ChallengeMissionComplete, p5);
				break;
			case MissionType.MissionType_ArenaChallenge:
				_0024tHB(NotificationMessageType.NotificationMessageType_ArenaChallengeMissionComplete, p5);
				break;
			}
			break;
		}
		case GameEventIdDefine.CompletedCliqueMission:
		{
			int p8 = (_1 as GameEventDefault).m_p1;
			_0024tHB(NotificationMessageType.NotificationMessageType_CliqueMissionComplete, p8);
			break;
		}
		case GameEventIdDefine.AddItem:
		{
			int p10 = (_1 as GameEventDefault).m_p1;
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p10);
			if (configDataItemInfo.ItemType == ItemType.ItemType_Recipe)
			{
				_0024tHB(NotificationMessageType.NotificationMessageType_RecipeGain, p10);
			}
			else if (configDataItemInfo.ItemType == ItemType.ItemType_WeaponRecipe)
			{
				_0024tHB(NotificationMessageType.NotificationMessageType_weaponReceipt, p10);
			}
			break;
		}
		case GameEventIdDefine.PictureAlbumUnLock:
		{
			int p9 = (_1 as GameEventDefault).m_p1;
			_0024tHB(NotificationMessageType.NotificationMessageType_PictureAlbumUnLock, p9);
			break;
		}
		case GameEventIdDefine.CharacterFetterGroupUp:
			if (_0024VBb._0024tDD(GameFunctionType.GameFunctionType_CharacterStarGroup))
			{
				GameEventDefault obj2 = _1 as GameEventDefault;
				int p6 = obj2.m_p1;
				int p7 = obj2.m_p4;
				_0024tHB(NotificationMessageType.NotificationMessageType_CharacterFooterGroupUp, p6, p7);
			}
			break;
		case GameEventIdDefine.CharacterAchievementReached:
			if (_0024VBb._0024tDD(GameFunctionType.GameFunctionType_CharacterStarGroup))
			{
				GameEventDefault obj = _1 as GameEventDefault;
				int p3 = obj.m_p1;
				int p4 = obj.m_p2;
				_0024tHB(NotificationMessageType.NotificationMessageType_FootprintAchievementComplete, p3, p4);
			}
			break;
		case GameEventIdDefine.RiftChapterUnlock:
		{
			int p2 = (_1 as GameEventDefault).m_p1;
			_0024tHB(NotificationMessageType.NotificationMessageType_RiftChapterUnLock, p2);
			break;
		}
		case GameEventIdDefine.CardPoolOpen:
		{
			int p = (_1 as GameEventDefault).m_p1;
			_0024tHB(NotificationMessageType.NotificationMessageType_SelectCardUnlock, p);
			break;
		}
		}
	}

	private void _0024tHB(NotificationMessageType _1, params object[] _1)
	{
		if (_0024vBb != null)
		{
			_0024vBb(new NotificationMessage(_1, _1));
		}
	}
}
