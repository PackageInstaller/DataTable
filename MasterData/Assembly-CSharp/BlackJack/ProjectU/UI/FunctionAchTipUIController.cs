using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class FunctionAchTipUIController : UIControllerBase
{
	[AutoBind("./TipsGroup/TipsWindowNum/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./TipsGroup/TipsWindowNum", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tipNumObj;

	[AutoBind("./TipsGroup/SummonWindow/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_summonText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	public event Action OnEndAction;

	private void SetUIState(NotificationMessage p1)
	{
		NotificationMessageType messageType = p1.MessageType;
		string p2 = "ChallengeMission";
		switch (messageType)
		{
		case NotificationMessageType.NotificationMessageType_ChallengeMissionComplete:
			p2 = "ChallengeMission";
			break;
		case NotificationMessageType.NotificationMessageType_ArenaChallengeMissionComplete:
			p2 = "ArenaChallengeMission";
			break;
		case NotificationMessageType.NotificationMessageType_AchievementMissionComplete:
			p2 = "Achievement";
			break;
		case NotificationMessageType.NotificationMessageType_CliqueMissionComplete:
			p2 = "CliqueMission";
			break;
		case NotificationMessageType.NotificationMessageType_RiftComplete:
			p2 = "ShiZhiXi";
			break;
		case NotificationMessageType.NotificationMessageType_RecipeGain:
			p2 = "RecipeGain";
			break;
		case NotificationMessageType.NotificationMessageType_weaponReceipt:
			p2 = "Atlas";
			break;
		case NotificationMessageType.NotificationMessageType_PictureAlbumUnLock:
			p2 = "ShareBook";
			break;
		case NotificationMessageType.NotificationMessageType_CampDiaryScenarioGroupUnlock:
			p2 = "Plot";
			break;
		case NotificationMessageType.NotificationMessageType_RiftChapterUnLock:
			p2 = "ShiZhiXi";
			break;
		case NotificationMessageType.NotificationMessageType_FootprintAchievementComplete:
			p2 = "Footprint";
			break;
		case NotificationMessageType.NotificationMessageType_CharacterFooterGroupUp:
			p2 = "Fetters";
			break;
		case NotificationMessageType.NotificationMessageType_SelectCardUnlock:
			p2 = "Summon";
			break;
		case NotificationMessageType.NotificationMessageType_CourseMissionComplete:
			p2 = "FuChenBeiKE";
			break;
		}
		m_panelState.SetToUIStateExtra(p2, p2: false, p3: true, (bool flag) =>
		{
			if (OnEndAction != null)
			{
				OnEndAction();
			}
		});
	}

	public void UpdateView(NotificationMessage p1)
	{
		SetUIState(p1);
		SetTipStr(p1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void SetTipStr(NotificationMessage p1)
	{
		NotificationMessageType messageType = p1.MessageType;
		int messageType2 = (int)p1.MessageType;
		string text = ConfigDataUtils._0024Shb(ConfigDataLoader.Instance.GetConfigDataNotificationTemplate(messageType2).TemplateDescStrKey);
		switch (messageType)
		{
		case NotificationMessageType.NotificationMessageType_AchievementMissionComplete:
		case NotificationMessageType.NotificationMessageType_ChallengeMissionComplete:
		case NotificationMessageType.NotificationMessageType_ArenaChallengeMissionComplete:
		{
			int p5 = Convert.ToInt32(p1.MessageParams.get_Item(0));
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(p5);
			if (configDataMissionInfo != null)
			{
				text = string.Format(text, ConfigDataUtils._0024Shb(configDataMissionInfo.TitleStrKey));
			}
			break;
		}
		case NotificationMessageType.NotificationMessageType_CliqueMissionComplete:
		{
			int p3 = (int)p1.MessageParams.get_Item(0);
			ConfigDataCliqueMission configDataCliqueMission = ConfigDataLoader.Instance.GetConfigDataCliqueMission(p3);
			if (configDataCliqueMission != null)
			{
				ConfigDataCliqueManual configDataCliqueManual = ConfigDataLoader.Instance.GetConfigDataCliqueManual(configDataCliqueMission.CliqueId);
				text = string.Format(text, ConfigDataUtils._0024Shb(configDataCliqueManual.NameStrKey), ConfigDataUtils._0024Shb(configDataCliqueMission.NameStrKey));
			}
			break;
		}
		case NotificationMessageType.NotificationMessageType_RiftComplete:
		{
			int p4 = (int)p1.MessageParams.get_Item(0);
			ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(p4);
			if (configDataRiftChapterInfo != null)
			{
				text = string.Format(text, ConfigDataUtils._0024Shb(configDataRiftChapterInfo.NameStrKey));
			}
			break;
		}
		case NotificationMessageType.NotificationMessageType_RecipeGain:
		{
			int p2 = (int)p1.MessageParams.get_Item(0);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p2);
			if (configDataItemInfo != null)
			{
				text = string.Format(text, ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey));
			}
			break;
		}
		case NotificationMessageType.NotificationMessageType_weaponReceipt:
			text = GetWeaponReceiptDesc(p1);
			break;
		case NotificationMessageType.NotificationMessageType_PictureAlbumUnLock:
			text = GetPictureAlbumDesc(p1);
			break;
		case NotificationMessageType.NotificationMessageType_CampDiaryScenarioGroupUnlock:
			text = GetCampDiaryScenarioGroupUnlockDesc(p1);
			break;
		case NotificationMessageType.NotificationMessageType_RiftChapterUnLock:
			text = GetRiftChapterUnLockDesc(p1);
			break;
		case NotificationMessageType.NotificationMessageType_FootprintAchievementComplete:
			text = GetFootprintAchievementCompleteDesc(p1);
			break;
		case NotificationMessageType.NotificationMessageType_CharacterFooterGroupUp:
			text = GetFootprintCharacterFooterGroupUDesc(p1);
			break;
		case NotificationMessageType.NotificationMessageType_SelectCardUnlock:
			text = GetSelectCardDesc(p1);
			SetSelectCardDesc(text);
			break;
		case NotificationMessageType.NotificationMessageType_CourseMissionComplete:
			text = GetTrophyDesc(p1);
			break;
		}
		m_descText.text = text;
	}

	private string GetWeaponReceiptDesc(NotificationMessage p1)
	{
		int messageType = (int)p1.MessageType;
		ConfigDataNotificationTemplate configDataNotificationTemplate = ConfigDataLoader.Instance.GetConfigDataNotificationTemplate(messageType);
		if (configDataNotificationTemplate == null)
		{
			return "";
		}
		string text = ConfigDataUtils._0024Shb(configDataNotificationTemplate.TemplateDescStrKey);
		int num = (int)p1.MessageParams.get_Item(0);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(num);
		if (configDataItemInfo != null)
		{
			Dictionary<int, ConfigDataWeaponGradeInfo> allConfigDataWeaponGradeInfo = ConfigDataLoader.Instance.GetAllConfigDataWeaponGradeInfo();
			int num2 = 0;
			foreach (KeyValuePair<int, ConfigDataWeaponGradeInfo> item in allConfigDataWeaponGradeInfo)
			{
				if (item.Value.NeedRecipeId == num)
				{
					num2 = item.Value.CharId;
					break;
				}
			}
			string arg = "";
			if (num2 != 0)
			{
				arg = ConfigDataUtils._0024Shb(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num2).NameStrKey);
			}
			return string.Format(text, arg, ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey));
		}
		return text;
	}

	private string GetPictureAlbumDesc(NotificationMessage p1)
	{
		int messageType = (int)p1.MessageType;
		ConfigDataNotificationTemplate configDataNotificationTemplate = ConfigDataLoader.Instance.GetConfigDataNotificationTemplate(messageType);
		if (configDataNotificationTemplate == null)
		{
			return "";
		}
		string text = ConfigDataUtils._0024Shb(configDataNotificationTemplate.TemplateDescStrKey);
		int p2 = (int)p1.MessageParams.get_Item(0);
		ConfigDataPictureAlbumOpenInfo configDataPictureAlbumOpenInfo = ConfigDataLoader.Instance.GetConfigDataPictureAlbumOpenInfo(p2);
		if (configDataPictureAlbumOpenInfo != null)
		{
			text = string.Format(text, ConfigDataUtils._0024Shb(configDataPictureAlbumOpenInfo.NameStrKey));
		}
		return text;
	}

	private string GetCampDiaryScenarioGroupUnlockDesc(NotificationMessage p1)
	{
		int messageType = (int)p1.MessageType;
		ConfigDataNotificationTemplate configDataNotificationTemplate = ConfigDataLoader.Instance.GetConfigDataNotificationTemplate(messageType);
		if (configDataNotificationTemplate == null)
		{
			return "";
		}
		string text = ConfigDataUtils._0024Shb(configDataNotificationTemplate.TemplateDescStrKey);
		int p2 = (int)p1.MessageParams.get_Item(0);
		ConfigDataCampDiaryScenarioGroup configDataCampDiaryScenarioGroup = ConfigDataLoader.Instance.GetConfigDataCampDiaryScenarioGroup(p2);
		if (configDataCampDiaryScenarioGroup != null)
		{
			text = string.Format(text, ConfigDataUtils._0024Shb(configDataCampDiaryScenarioGroup.NameStrKey));
		}
		return text;
	}

	private string GetRiftChapterUnLockDesc(NotificationMessage p1)
	{
		int messageType = (int)p1.MessageType;
		ConfigDataNotificationTemplate configDataNotificationTemplate = ConfigDataLoader.Instance.GetConfigDataNotificationTemplate(messageType);
		if (configDataNotificationTemplate == null)
		{
			return "";
		}
		string text = ConfigDataUtils._0024Shb(configDataNotificationTemplate.TemplateDescStrKey);
		int p2 = (int)p1.MessageParams.get_Item(0);
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(p2);
		if (configDataRiftChapterInfo != null)
		{
			text = string.Format(text, ConfigDataUtils._0024Shb(configDataRiftChapterInfo.ChapterIndexStrKey) + ConfigDataUtils._0024Shb(configDataRiftChapterInfo.NameStrKey), "");
		}
		return text;
	}

	private string GetFootprintAchievementCompleteDesc(NotificationMessage p1)
	{
		int messageType = (int)p1.MessageType;
		ConfigDataNotificationTemplate configDataNotificationTemplate = ConfigDataLoader.Instance.GetConfigDataNotificationTemplate(messageType);
		if (configDataNotificationTemplate == null)
		{
			return "";
		}
		string text = ConfigDataUtils._0024Shb(configDataNotificationTemplate.TemplateDescStrKey);
		int p2 = (int)p1.MessageParams.get_Item(0);
		int p3 = (int)p1.MessageParams.get_Item(1);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2);
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(p3);
		if (configDataCharacterAchievementInfo != null)
		{
			text = string.Format(text, ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey), ConfigDataUtils._0024Shb(configDataCharacterAchievementInfo.NameStrKey));
		}
		return text;
	}

	private string GetFootprintCharacterFooterGroupUDesc(NotificationMessage p1)
	{
		int messageType = (int)p1.MessageType;
		ConfigDataNotificationTemplate configDataNotificationTemplate = ConfigDataLoader.Instance.GetConfigDataNotificationTemplate(messageType);
		if (configDataNotificationTemplate == null)
		{
			return "";
		}
		string text = ConfigDataUtils._0024Shb(configDataNotificationTemplate.TemplateDescStrKey);
		int p2 = (int)p1.MessageParams.get_Item(0);
		int num = (int)p1.MessageParams.get_Item(1) + 1;
		ConfigDataCharacterFettersGroupInfo configDataCharacterFettersGroupInfo = ConfigDataLoader.Instance.GetConfigDataCharacterFettersGroupInfo(p2);
		if (configDataCharacterFettersGroupInfo != null)
		{
			text = string.Format(text, ConfigDataUtils._0024Shb(configDataCharacterFettersGroupInfo.NameStrKey), num);
		}
		return text;
	}

	private string GetSelectCardDesc(NotificationMessage p1)
	{
		int messageType = (int)p1.MessageType;
		ConfigDataNotificationTemplate configDataNotificationTemplate = ConfigDataLoader.Instance.GetConfigDataNotificationTemplate(messageType);
		if (configDataNotificationTemplate == null)
		{
			return "";
		}
		string text = ConfigDataUtils._0024Shb(configDataNotificationTemplate.TemplateDescStrKey);
		int p2 = (int)p1.MessageParams.get_Item(0);
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p2);
		if (configDataCardPoolInfo != null)
		{
			text = string.Format(text, ConfigDataUtils._0024Shb(configDataCardPoolInfo.NameStrKey));
		}
		return text;
	}

	private void SetSelectCardDesc(string p1)
	{
		m_summonText.text = p1;
	}

	private string GetTrophyDesc(NotificationMessage p1)
	{
		int messageType = (int)p1.MessageType;
		ConfigDataNotificationTemplate configDataNotificationTemplate = ConfigDataLoader.Instance.GetConfigDataNotificationTemplate(messageType);
		if (configDataNotificationTemplate == null)
		{
			return "";
		}
		string text = ConfigDataUtils._0024Shb(configDataNotificationTemplate.TemplateDescStrKey);
		int p2 = (int)p1.MessageParams.get_Item(0);
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(p2);
		if (configDataMissionInfo != null)
		{
			text = string.Format(text, ConfigDataUtils._0024Shb(configDataMissionInfo.DescStrKey));
		}
		return text;
	}
}
