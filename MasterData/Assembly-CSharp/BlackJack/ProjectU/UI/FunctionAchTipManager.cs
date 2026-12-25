using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.WorldMap;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.UI;

public class FunctionAchTipManager : Singleton<FunctionAchTipManager>
{
	private List<string> m_excludeTipFunList = new List<string>();

	private List<NotificationMessage> m_messagesList = new List<NotificationMessage>();

	private List<NotificationMessage> m_weaponRecipeGainList = new List<NotificationMessage>();

	public List<NotificationMessage> m_divineWeaponAchList = new List<NotificationMessage>();

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public List<NotificationMessage> GetMessagesByType(NotificationMessageType p1)
	{
		List<NotificationMessage> list = new List<NotificationMessage>();
		foreach (NotificationMessage messages in m_messagesList)
		{
			if (messages.MessageType == p1)
			{
				list.Add(messages);
			}
		}
		return list;
	}

	public NotificationMessage GetWeaponReciptGainById(int p1)
	{
		foreach (NotificationMessage weaponRecipeGain in m_weaponRecipeGainList)
		{
			if ((int)weaponRecipeGain.MessageParams.get_Item(0) == p1)
			{
				return weaponRecipeGain;
			}
		}
		return null;
	}

	public void RemoveWeaponReciptGainById(int p1)
	{
		if (m_weaponRecipeGainList.Count == 0)
		{
			return;
		}
		foreach (NotificationMessage weaponRecipeGain in m_weaponRecipeGainList)
		{
			if ((int)weaponRecipeGain.MessageParams.get_Item(0) == p1)
			{
				m_weaponRecipeGainList.Remove(weaponRecipeGain);
				break;
			}
		}
	}

	public List<NotificationMessage> GetMessagesList()
	{
		return m_messagesList;
	}

	public void RemoveIndexMessageList(int p1)
	{
		if (m_messagesList.Count <= p1)
		{
			Debug.LogError("RemoveIndexMessageList index is error !");
		}
		else
		{
			m_messagesList.RemoveAt(p1);
		}
	}

	public List<NotificationMessage> GetDivineWeaponAchList()
	{
		return m_divineWeaponAchList;
	}

	public void RemoveIndexDivineWeaponAchList(int p1)
	{
		if (m_divineWeaponAchList.Count <= p1)
		{
			Debug.LogError("RemoveIndexMessageList index is error !");
		}
		else
		{
			m_divineWeaponAchList.RemoveAt(p1);
		}
	}

	public void ChangeExcludeTipFunList(string p1, bool p2)
	{
		if (m_excludeTipFunList.Contains(p1) && !p2)
		{
			m_excludeTipFunList.Remove(p1);
		}
		else if (!m_excludeTipFunList.Contains(p1) & p2)
		{
			m_excludeTipFunList.Add(p1);
		}
	}

	protected override void Init()
	{
		m_playerContext.GamePlayer._0024yWd(OnMessageNotify);
	}

	protected override void UnInit()
	{
		m_messagesList.Clear();
		m_weaponRecipeGainList.Clear();
	}

	private void OnMessageNotify(NotificationMessage p1)
	{
		if (p1 == null || m_excludeTipFunList.Count > 0)
		{
			return;
		}
		if (p1.MessageType == NotificationMessageType.NotificationMessageType_weaponReceipt)
		{
			m_weaponRecipeGainList.Add(p1);
			CharacterUtil.UpdateAllWeaponUpgrade();
		}
		bool flag = IsMessageValid(p1);
		Debug.Log($"[FunctionAchTipManager] isValid: {flag}, msgType: {p1.MessageType}, msgParams: {JsonConvert.SerializeObject(p1.MessageParams)}");
		if (flag)
		{
			if (IsDivineWeaponList(p1))
			{
				m_divineWeaponAchList.Add(p1);
			}
			else
			{
				m_messagesList.Add(p1);
			}
			ShowFuncAchTip();
			ShowWeaponDivineTip();
		}
	}

	public void ShowTip()
	{
		ShowFuncAchTip();
		ShowWeaponDivineTip();
	}

	private void ShowFuncAchTip()
	{
		if (CanShowTip() && m_messagesList.Count > 0 && !FunctionAchUITask.IsActive())
		{
			FunctionAchUITask.StartUITask(m_messagesList.get_Item(0), null);
			m_messagesList.RemoveAt(0);
		}
	}

	public void ShowWeaponDivineTip()
	{
		if (m_divineWeaponAchList.Count > 0 && CanShowTip() && !ArtifactNewQuestUITask.IsActive())
		{
			NotificationMessage notificationMessage = m_divineWeaponAchList.get_Item(0);
			int p = (int)notificationMessage.MessageParams.get_Item(0);
			int p2 = (int)notificationMessage.MessageParams.get_Item(1);
			ArtifactNewQuestUITask.StartUITask(p, p2);
			m_divineWeaponAchList.RemoveAt(0);
		}
	}

	private bool CanShowTip()
	{
		if (!WorldMapTask.IsActive && !CampMapTask.IsActive && !XianJianMapTask.IsActive && !ActivityCampMapTask.IsActive)
		{
			return false;
		}
		return true;
	}

	private bool IsMessageValid(NotificationMessage p1)
	{
		if (p1.MessageType == NotificationMessageType.NotificationMessageType_FootprintAchievementComplete)
		{
			int messageType = (int)p1.MessageType;
			if (ConfigDataLoader.Instance.GetConfigDataNotificationTemplate(messageType) == null)
			{
				return false;
			}
			_ = (int)p1.MessageParams.get_Item(0);
			int p2 = (int)p1.MessageParams.get_Item(1);
			ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(p2);
			if (configDataCharacterAchievementInfo != null && configDataCharacterAchievementInfo.Type == CharacterAchievementType.CharacterAchievementType_Home)
			{
				return false;
			}
			if (IsChildAchievement(p1))
			{
				return false;
			}
		}
		else if (p1.MessageType == NotificationMessageType.NotificationMessageType_CourseMissionComplete)
		{
			return IsMessageValid_CourseMissionComplete(p1);
		}
		return true;
	}

	private bool IsMessageValid_CourseMissionComplete(NotificationMessage p1)
	{
		int p2 = (int)p1.MessageParams.get_Item(0);
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(p2);
		if (configDataMissionInfo != null && configDataMissionInfo.RelatedActivityId > 0)
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(configDataMissionInfo.RelatedActivityId);
			if (configDataOperationalActivityInfo != null)
			{
				OperationalActivityType activityType = configDataOperationalActivityInfo.ActivityType;
				if (activityType == OperationalActivityType.OperationalActivityType_QuShuiLiuShang || activityType == OperationalActivityType.OperationalActivityType_FeiHuaLing)
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool IsDivineWeaponList(NotificationMessage p1)
	{
		if (p1.MessageType != NotificationMessageType.NotificationMessageType_FootprintAchievementComplete)
		{
			return false;
		}
		int p2 = (int)p1.MessageParams.get_Item(0);
		int item = (int)p1.MessageParams.get_Item(1);
		if (!(m_playerContext.GamePlayer._0024snD(p2) is StaticActor staticActor))
		{
			return false;
		}
		return staticActor._0024wmd()?.Achievements.Contains(item) ?? false;
	}

	private bool IsChildAchievement(NotificationMessage p1)
	{
		if (p1.MessageType != NotificationMessageType.NotificationMessageType_FootprintAchievementComplete)
		{
			return false;
		}
		int p2 = (int)p1.MessageParams.get_Item(0);
		int p3 = (int)p1.MessageParams.get_Item(1);
		if (!(m_playerContext.GamePlayer._0024snD(p2) is StaticActor staticActor))
		{
			return false;
		}
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = staticActor._0024mLd(p3);
		if (iLBStaticActorProcessingAchievement == null)
		{
			return false;
		}
		return iLBStaticActorProcessingAchievement._0024gLd() != 0;
	}
}
