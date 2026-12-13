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

	public List<NotificationMessage> GetMessagesByType(NotificationMessageType _1)
	{
		List<NotificationMessage> list = new List<NotificationMessage>();
		foreach (NotificationMessage messages in m_messagesList)
		{
			if (messages.MessageType == _1)
			{
				list.Add(messages);
			}
		}
		return list;
	}

	public NotificationMessage GetWeaponReciptGainById(int _1)
	{
		foreach (NotificationMessage weaponRecipeGain in m_weaponRecipeGainList)
		{
			if ((int)weaponRecipeGain.MessageParams.get_Item(0) == _1)
			{
				return weaponRecipeGain;
			}
		}
		return null;
	}

	public void RemoveWeaponReciptGainById(int _1)
	{
		if (m_weaponRecipeGainList.Count == 0)
		{
			return;
		}
		foreach (NotificationMessage weaponRecipeGain in m_weaponRecipeGainList)
		{
			if ((int)weaponRecipeGain.MessageParams.get_Item(0) == _1)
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

	public void RemoveIndexMessageList(int _1)
	{
		if (m_messagesList.Count <= _1)
		{
			Debug.LogError("RemoveIndexMessageList index is error !");
		}
		else
		{
			m_messagesList.RemoveAt(_1);
		}
	}

	public List<NotificationMessage> GetDivineWeaponAchList()
	{
		return m_divineWeaponAchList;
	}

	public void RemoveIndexDivineWeaponAchList(int _1)
	{
		if (m_divineWeaponAchList.Count <= _1)
		{
			Debug.LogError("RemoveIndexMessageList index is error !");
		}
		else
		{
			m_divineWeaponAchList.RemoveAt(_1);
		}
	}

	public void ChangeExcludeTipFunList(string _1, bool _1)
	{
		if (m_excludeTipFunList.Contains(_1) && !_1)
		{
			m_excludeTipFunList.Remove(_1);
		}
		else if (!m_excludeTipFunList.Contains(_1) & _1)
		{
			m_excludeTipFunList.Add(_1);
		}
	}

	protected override void Init()
	{
		m_playerContext.GamePlayer._0024srd(OnMessageNotify);
	}

	protected override void UnInit()
	{
		m_messagesList.Clear();
		m_weaponRecipeGainList.Clear();
	}

	private void OnMessageNotify(NotificationMessage _1)
	{
		if (_1 == null || m_excludeTipFunList.Count > 0)
		{
			return;
		}
		if (_1.MessageType == NotificationMessageType.NotificationMessageType_weaponReceipt)
		{
			m_weaponRecipeGainList.Add(_1);
			CharacterUtil.UpdateAllWeaponUpgrade();
		}
		bool flag = IsMessageValid(_1);
		Debug.Log($"[FunctionAchTipManager] isValid: {flag}, msgType: {_1.MessageType}, msgParams: {JsonConvert.SerializeObject(_1.MessageParams)}");
		if (flag)
		{
			if (IsDivineWeaponList(_1))
			{
				m_divineWeaponAchList.Add(_1);
			}
			else
			{
				m_messagesList.Add(_1);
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
			int num = (int)notificationMessage.MessageParams.get_Item(0);
			int num2 = (int)notificationMessage.MessageParams.get_Item(1);
			ArtifactNewQuestUITask.StartUITask(num, num2);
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

	private bool IsMessageValid(NotificationMessage _1)
	{
		if (_1.MessageType == NotificationMessageType.NotificationMessageType_FootprintAchievementComplete)
		{
			int messageType = (int)_1.MessageType;
			if (ConfigDataLoader.Instance.GetConfigDataNotificationTemplate(messageType) == null)
			{
				return false;
			}
			_ = (int)_1.MessageParams.get_Item(0);
			int num = (int)_1.MessageParams.get_Item(1);
			ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(num);
			if (configDataCharacterAchievementInfo != null && configDataCharacterAchievementInfo.Type == CharacterAchievementType.CharacterAchievementType_Home)
			{
				return false;
			}
			if (IsChildAchievement(_1))
			{
				return false;
			}
		}
		else if (_1.MessageType == NotificationMessageType.NotificationMessageType_CourseMissionComplete)
		{
			return IsMessageValid_CourseMissionComplete(_1);
		}
		return true;
	}

	private bool IsMessageValid_CourseMissionComplete(NotificationMessage _1)
	{
		int num = (int)_1.MessageParams.get_Item(0);
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(num);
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

	private bool IsDivineWeaponList(NotificationMessage _1)
	{
		if (_1.MessageType != NotificationMessageType.NotificationMessageType_FootprintAchievementComplete)
		{
			return false;
		}
		int num = (int)_1.MessageParams.get_Item(0);
		int item = (int)_1.MessageParams.get_Item(1);
		if (!(m_playerContext.GamePlayer._0024ahD(num) is StaticActor staticActor))
		{
			return false;
		}
		return staticActor._0024RGd()?.Achievements.Contains(item) ?? false;
	}

	private bool IsChildAchievement(NotificationMessage _1)
	{
		if (_1.MessageType != NotificationMessageType.NotificationMessageType_FootprintAchievementComplete)
		{
			return false;
		}
		int num = (int)_1.MessageParams.get_Item(0);
		int num2 = (int)_1.MessageParams.get_Item(1);
		if (!(m_playerContext.GamePlayer._0024ahD(num) is StaticActor staticActor))
		{
			return false;
		}
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = staticActor._0024Hgd(num2);
		if (iLBStaticActorProcessingAchievement == null)
		{
			return false;
		}
		return iLBStaticActorProcessingAchievement._0024Bgd() != 0;
	}
}
