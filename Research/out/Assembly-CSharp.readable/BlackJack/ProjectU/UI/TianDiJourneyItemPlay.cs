using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiJourneyItemPlay : TianDiJourneyUIDetailItemBase
{
	private const string m_yiJianlu = "Assets/GameProject/RuntimeAssets/UI/UIImage/BadgeImage_ABS/Licheng_12.png@Licheng_12";

	[AutoBind("./TextGroup/TextTime", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeTxt;

	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Item/LevelText/TextNormal", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cliqueNormalObj;

	[AutoBind("./Item/LevelText/TextChallenge", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cliqueChallengeObj;

	[AutoBind("./Item/TextName", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cliqueText;

	[AutoBind("./Item/TextYijian", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_yiJianLuText;

	[AutoBind("./Item/TextShizhixi", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_riftText;

	[AutoBind("./Item/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./Item/ShizhixiLevel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateShizhixi;

	public override void UpdateView(TianDiJourneyMilestoneItem p1)
	{
		UpdateTimeText(p1, m_timeTxt);
		switch (p1.MilestoneItemType)
		{
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GamePlay_Clique:
			UpdateCliqueChallengeInfo(p1 as TianDiJourneyMilestoneItem_CliqueChallenge);
			break;
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GamePlay_YiJianLu:
			UpdateYiJianLuInfo(p1);
			break;
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GamePlay_Rift:
			UpdateRiftInfo(p1);
			break;
		default:
			Debug.LogError("TianDiJourneyItemPlay no valid Type");
			break;
		}
	}

	public void UpdateCliqueChallengeInfo(TianDiJourneyMilestoneItem_CliqueChallenge p1)
	{
		if (p1 == null)
		{
			Debug.LogError("TianDiJourneyItemPlay.UpdateCliqueChallengeInfo data is null");
			return;
		}
		if (m_stateCtrl != null)
		{
			m_stateCtrl.SetToUIStateExtra("Menpai");
		}
		ConfigDataTianDiJourneyMilestoneTypeInfo configDataTianDiJourneyMilestoneTypeInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneTypeInfo((int)p1.MilestoneItemType);
		ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(p1.CliqueType);
		m_cliqueNormalObj.SetActiveSafely(p1.Mode == 1);
		m_cliqueChallengeObj.SetActiveSafely(p1.Mode == 2);
		if (m_image != null)
		{
			m_image.sprite = AssetUtility.GetSprite(configDataCliqueChallengeCliqueInfo.JourneyIconPath);
			m_image.SetNativeSize();
		}
		if (m_cliqueText != null)
		{
			m_cliqueText.text = string.Format(ConfigDataUtils._0024Shb(configDataTianDiJourneyMilestoneTypeInfo.ShowTextStrKey), ConfigDataUtils._0024Shb(configDataCliqueChallengeCliqueInfo.NameStrKey));
		}
	}

	public void UpdateYiJianLuInfo(TianDiJourneyMilestoneItem p1)
	{
		if (p1 == null)
		{
			Debug.LogError("TianDiJourneyItemPlay.UpdateYiJianLuInfo data is null");
			return;
		}
		if (m_stateCtrl != null)
		{
			m_stateCtrl.SetToUIStateExtra("Yijianlu");
		}
		if (m_image != null)
		{
			m_image.sprite = AssetUtility.GetSprite("Assets/GameProject/RuntimeAssets/UI/UIImage/BadgeImage_ABS/Licheng_12.png@Licheng_12");
			m_image.SetNativeSize();
		}
		ConfigDataSwordCompetitionChapterInfo configDataSwordCompetitionChapterInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionChapterInfo(p1.KeyId);
		if (m_yiJianLuText != null)
		{
			m_yiJianLuText.text = ConfigDataUtils._0024Shb(configDataSwordCompetitionChapterInfo.NameStrKey);
		}
	}

	public void UpdateRiftInfo(TianDiJourneyMilestoneItem p1)
	{
		if (p1 == null)
		{
			Debug.LogError("TianDiJourneyItemPlay.UpdateRiftInfo data is null");
			return;
		}
		if (m_stateCtrl != null)
		{
			m_stateCtrl.SetToUIStateExtra("Shizhixi");
		}
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(p1.KeyId);
		ConfigDataRiftBookInfo configDataRiftBookInfo = null;
		foreach (ConfigDataRiftBookInfo value in ConfigDataLoader.Instance.GetAllConfigDataRiftBookInfo().Values)
		{
			if (value.Chapters.Contains(configDataRiftChapterInfo.ID) || value.HardChapters.Contains(configDataRiftChapterInfo.ID) || value.RealChapters.Contains(configDataRiftChapterInfo.ID))
			{
				configDataRiftBookInfo = value;
				break;
			}
		}
		if (m_image != null)
		{
			string p2 = ((configDataRiftBookInfo != null) ? configDataRiftBookInfo.JourneyIconPath : "Assets/GameProject/RuntimeAssets/UI/UIImage/BadgeImage_ABS/Licheng_03.png@Licheng_03");
			m_image.sprite = AssetUtility.GetSprite(p2);
			m_image.SetNativeSize();
		}
		if (m_riftText != null)
		{
			m_riftText.text = ConfigDataUtils._0024Shb(configDataRiftChapterInfo.ChapterIndexStrKey);
		}
		if (m_stateShizhixi != null)
		{
			CommonUIStateController stateShizhixi = m_stateShizhixi;
			string p3;
			if (configDataRiftChapterInfo.Hard != RiftChapterDifficult.RiftChapterDifficult_Normal)
			{
				p3 = ((configDataRiftChapterInfo.Hard == RiftChapterDifficult.RiftChapterDifficult_Hard) ? "Hard" : "VeryHard");
			}
			else
			{
				p3 = "Normal";
			}
			stateShizhixi.SetToUIStateExtra(p3);
		}
	}
}
