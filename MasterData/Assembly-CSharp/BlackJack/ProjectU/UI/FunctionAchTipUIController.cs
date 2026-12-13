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

	private void SetUIState(NotificationMessage _1)
	{
		NotificationMessageType messageType = _1.MessageType;
		string text = "ChallengeMission";
		switch (messageType)
		{
		case NotificationMessageType.NotificationMessageType_ChallengeMissionComplete:
			text = "ChallengeMission";
			break;
		case NotificationMessageType.NotificationMessageType_ArenaChallengeMissionComplete:
			text = "ArenaChallengeMission";
			break;
		case NotificationMessageType.NotificationMessageType_AchievementMissionComplete:
			text = "Achievement";
			break;
		case NotificationMessageType.NotificationMessageType_CliqueMissionComplete:
			text = "CliqueMission";
			break;
		case NotificationMessageType.NotificationMessageType_RiftComplete:
			text = "ShiZhiXi";
			break;
		case NotificationMessageType.NotificationMessageType_RecipeGain:
			text = "RecipeGain";
			break;
		case NotificationMessageType.NotificationMessageType_weaponReceipt:
			text = "Atlas";
			break;
		case NotificationMessageType.NotificationMessageType_PictureAlbumUnLock:
			text = "ShareBook";
			break;
		case NotificationMessageType.NotificationMessageType_CampDiaryScenarioGroupUnlock:
			text = "Plot";
			break;
		case NotificationMessageType.NotificationMessageType_RiftChapterUnLock:
			text = "ShiZhiXi";
			break;
		case NotificationMessageType.NotificationMessageType_FootprintAchievementComplete:
			text = "Footprint";
			break;
		case NotificationMessageType.NotificationMessageType_CharacterFooterGroupUp:
			text = "Fetters";
			break;
		case NotificationMessageType.NotificationMessageType_SelectCardUnlock:
			text = "Summon";
			break;
		case NotificationMessageType.NotificationMessageType_CourseMissionComplete:
			text = "FuChenBeiKE";
			break;
		}
		m_panelState.SetToUIStateExtra(text, _1: false, _1: true, delegate
		{
			if (OnEndAction != null)
			{
				OnEndAction();
			}
		});
	}

	public void UpdateView(NotificationMessage _1)
	{
		SetUIState(_1);
		SetTipStr(_1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void SetTipStr(NotificationMessage _1)
	{
		NotificationMessageType messageType = _1.MessageType;
		int messageType2 = (int)_1.MessageType;
		string text = ConfigDataUtils._0024MGb(ConfigDataLoader.Instance.GetConfigDataNotificationTemplate(messageType2).TemplateDescStrKey);
		switch (messageType)
		{
		case NotificationMessageType.NotificationMessageType_AchievementMissionComplete:
		case NotificationMessageType.NotificationMessageType_ChallengeMissionComplete:
		case NotificationMessageType.NotificationMessageType_ArenaChallengeMissionComplete:
		{
			int num4 = Convert.ToInt32(_1.MessageParams.get_Item(0));
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(num4);
			if (configDataMissionInfo != null)
			{
				text = string.Format(text, ConfigDataUtils._0024MGb(configDataMissionInfo.TitleStrKey));
			}
			break;
		}
		case NotificationMessageType.NotificationMessageType_CliqueMissionComplete:
		{
			int num2 = (int)_1.MessageParams.get_Item(0);
			ConfigDataCliqueMission configDataCliqueMission = ConfigDataLoader.Instance.GetConfigDataCliqueMission(num2);
			if (configDataCliqueMission != null)
			{
				ConfigDataCliqueManual configDataCliqueManual = ConfigDataLoader.Instance.GetConfigDataCliqueManual(configDataCliqueMission.CliqueId);
				text = string.Format(text, ConfigDataUtils._0024MGb(configDataCliqueManual.NameStrKey), ConfigDataUtils._0024MGb(configDataCliqueMission.NameStrKey));
			}
			break;
		}
		case NotificationMessageType.NotificationMessageType_RiftComplete:
		{
			int num3 = (int)_1.MessageParams.get_Item(0);
			ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(num3);
			if (configDataRiftChapterInfo != null)
			{
				text = string.Format(text, ConfigDataUtils._0024MGb(configDataRiftChapterInfo.NameStrKey));
			}
			break;
		}
		case NotificationMessageType.NotificationMessageType_RecipeGain:
		{
			int num = (int)_1.MessageParams.get_Item(0);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(num);
			if (configDataItemInfo != null)
			{
				text = string.Format(text, ConfigDataUtils._0024MGb(configDataItemInfo.ItemNameStrKey));
			}
			break;
		}
		case NotificationMessageType.NotificationMessageType_weaponReceipt:
			text = GetWeaponReceiptDesc(_1);
			break;
		case NotificationMessageType.NotificationMessageType_PictureAlbumUnLock:
			text = GetPictureAlbumDesc(_1);
			break;
		case NotificationMessageType.NotificationMessageType_CampDiaryScenarioGroupUnlock:
			text = GetCampDiaryScenarioGroupUnlockDesc(_1);
			break;
		case NotificationMessageType.NotificationMessageType_RiftChapterUnLock:
			text = GetRiftChapterUnLockDesc(_1);
			break;
		case NotificationMessageType.NotificationMessageType_FootprintAchievementComplete:
			text = GetFootprintAchievementCompleteDesc(_1);
			break;
		case NotificationMessageType.NotificationMessageType_CharacterFooterGroupUp:
			text = GetFootprintCharacterFooterGroupUDesc(_1);
			break;
		case NotificationMessageType.NotificationMessageType_SelectCardUnlock:
			text = GetSelectCardDesc(_1);
			SetSelectCardDesc(text);
			break;
		case NotificationMessageType.NotificationMessageType_CourseMissionComplete:
			text = GetTrophyDesc(_1);
			break;
		}
		m_descText.text = text;
	}

	private string GetWeaponReceiptDesc(NotificationMessage _1)
	{
		int messageType = (int)_1.MessageType;
		ConfigDataNotificationTemplate configDataNotificationTemplate = ConfigDataLoader.Instance.GetConfigDataNotificationTemplate(messageType);
		if (configDataNotificationTemplate == null)
		{
			return "";
		}
		string text = ConfigDataUtils._0024MGb(configDataNotificationTemplate.TemplateDescStrKey);
		int num = (int)_1.MessageParams.get_Item(0);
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
				arg = ConfigDataUtils._0024MGb(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num2).NameStrKey);
			}
			return string.Format(text, arg, ConfigDataUtils._0024MGb(configDataItemInfo.ItemNameStrKey));
		}
		return text;
	}

	private string GetPictureAlbumDesc(NotificationMessage _1)
	{
		int messageType = (int)_1.MessageType;
		ConfigDataNotificationTemplate configDataNotificationTemplate = ConfigDataLoader.Instance.GetConfigDataNotificationTemplate(messageType);
		if (configDataNotificationTemplate == null)
		{
			return "";
		}
		string text = ConfigDataUtils._0024MGb(configDataNotificationTemplate.TemplateDescStrKey);
		int num = (int)_1.MessageParams.get_Item(0);
		ConfigDataPictureAlbumOpenInfo configDataPictureAlbumOpenInfo = ConfigDataLoader.Instance.GetConfigDataPictureAlbumOpenInfo(num);
		if (configDataPictureAlbumOpenInfo != null)
		{
			text = string.Format(text, ConfigDataUtils._0024MGb(configDataPictureAlbumOpenInfo.NameStrKey));
		}
		return text;
	}

	private string GetCampDiaryScenarioGroupUnlockDesc(NotificationMessage _1)
	{
		int messageType = (int)_1.MessageType;
		ConfigDataNotificationTemplate configDataNotificationTemplate = ConfigDataLoader.Instance.GetConfigDataNotificationTemplate(messageType);
		if (configDataNotificationTemplate == null)
		{
			return "";
		}
		string text = ConfigDataUtils._0024MGb(configDataNotificationTemplate.TemplateDescStrKey);
		int num = (int)_1.MessageParams.get_Item(0);
		ConfigDataCampDiaryScenarioGroup configDataCampDiaryScenarioGroup = ConfigDataLoader.Instance.GetConfigDataCampDiaryScenarioGroup(num);
		if (configDataCampDiaryScenarioGroup != null)
		{
			text = string.Format(text, ConfigDataUtils._0024MGb(configDataCampDiaryScenarioGroup.NameStrKey));
		}
		return text;
	}

	private string GetRiftChapterUnLockDesc(NotificationMessage _1)
	{
		int messageType = (int)_1.MessageType;
		ConfigDataNotificationTemplate configDataNotificationTemplate = ConfigDataLoader.Instance.GetConfigDataNotificationTemplate(messageType);
		if (configDataNotificationTemplate == null)
		{
			return "";
		}
		string text = ConfigDataUtils._0024MGb(configDataNotificationTemplate.TemplateDescStrKey);
		int num = (int)_1.MessageParams.get_Item(0);
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(num);
		if (configDataRiftChapterInfo != null)
		{
			text = string.Format(text, ConfigDataUtils._0024MGb(configDataRiftChapterInfo.ChapterIndexStrKey) + ConfigDataUtils._0024MGb(configDataRiftChapterInfo.NameStrKey), "");
		}
		return text;
	}

	private string GetFootprintAchievementCompleteDesc(NotificationMessage _1)
	{
		int messageType = (int)_1.MessageType;
		ConfigDataNotificationTemplate configDataNotificationTemplate = ConfigDataLoader.Instance.GetConfigDataNotificationTemplate(messageType);
		if (configDataNotificationTemplate == null)
		{
			return "";
		}
		string text = ConfigDataUtils._0024MGb(configDataNotificationTemplate.TemplateDescStrKey);
		int num = (int)_1.MessageParams.get_Item(0);
		int num2 = (int)_1.MessageParams.get_Item(1);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(num2);
		if (configDataCharacterAchievementInfo != null)
		{
			text = string.Format(text, ConfigDataUtils._0024MGb(configDataCharacterInfo.NameStrKey), ConfigDataUtils._0024MGb(configDataCharacterAchievementInfo.NameStrKey));
		}
		return text;
	}

	private string GetFootprintCharacterFooterGroupUDesc(NotificationMessage _1)
	{
		int messageType = (int)_1.MessageType;
		ConfigDataNotificationTemplate configDataNotificationTemplate = ConfigDataLoader.Instance.GetConfigDataNotificationTemplate(messageType);
		if (configDataNotificationTemplate == null)
		{
			return "";
		}
		string text = ConfigDataUtils._0024MGb(configDataNotificationTemplate.TemplateDescStrKey);
		int num = (int)_1.MessageParams.get_Item(0);
		int num2 = (int)_1.MessageParams.get_Item(1) + 1;
		ConfigDataCharacterFettersGroupInfo configDataCharacterFettersGroupInfo = ConfigDataLoader.Instance.GetConfigDataCharacterFettersGroupInfo(num);
		if (configDataCharacterFettersGroupInfo != null)
		{
			text = string.Format(text, ConfigDataUtils._0024MGb(configDataCharacterFettersGroupInfo.NameStrKey), num2);
		}
		return text;
	}

	private string GetSelectCardDesc(NotificationMessage _1)
	{
		int messageType = (int)_1.MessageType;
		ConfigDataNotificationTemplate configDataNotificationTemplate = ConfigDataLoader.Instance.GetConfigDataNotificationTemplate(messageType);
		if (configDataNotificationTemplate == null)
		{
			return "";
		}
		string text = ConfigDataUtils._0024MGb(configDataNotificationTemplate.TemplateDescStrKey);
		int num = (int)_1.MessageParams.get_Item(0);
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(num);
		if (configDataCardPoolInfo != null)
		{
			text = string.Format(text, ConfigDataUtils._0024MGb(configDataCardPoolInfo.NameStrKey));
		}
		return text;
	}

	private void SetSelectCardDesc(string _1)
	{
		m_summonText.text = _1;
	}

	private string GetTrophyDesc(NotificationMessage _1)
	{
		int messageType = (int)_1.MessageType;
		ConfigDataNotificationTemplate configDataNotificationTemplate = ConfigDataLoader.Instance.GetConfigDataNotificationTemplate(messageType);
		if (configDataNotificationTemplate == null)
		{
			return "";
		}
		string text = ConfigDataUtils._0024MGb(configDataNotificationTemplate.TemplateDescStrKey);
		int num = (int)_1.MessageParams.get_Item(0);
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(num);
		if (configDataMissionInfo != null)
		{
			text = string.Format(text, ConfigDataUtils._0024MGb(configDataMissionInfo.DescStrKey));
		}
		return text;
	}
}
