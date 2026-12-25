using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CelebrifyStoryPlayerItemUICtrl : UIControllerBase
{
	private Dictionary<CelebrifyStoryOriginPropType, CommonUIStateController> m_decorationShowStateList;

	private Dictionary<CelebrifyStoryOriginPropType, CommonUIStateController> m_decorationRarityStateList;

	private CelebrityStoryBattleCompletedInfo m_rankInfo;

	private RankingListPlayerInfo m_playerInfo;

	private bool m_isInit;

	[AutoBind("./ShouFuImage/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_titleState;

	[AutoBind("./ShouFuImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_titleObj;

	[AutoBind("./NameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Value/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valText;

	[AutoBind("./Value/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_valState;

	[AutoBind("./BGImage1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bgImage;

	[AutoBind("./SpineGroup/SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_spineImage;

	[AutoBind("./SpineGroup/ShangYe", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_shangYeShowState;

	[AutoBind("./SpineGroup/ShangYe/State", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_shangYeRarityState;

	[AutoBind("./SpineGroup/XianTu", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_xianTuShowState;

	[AutoBind("./SpineGroup/XianTu/State", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_xianTuRarityState;

	[AutoBind("./SpineGroup/GuanLu", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_guanLuShowState;

	[AutoBind("./SpineGroup/GuanLu/State", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_guanLuRarityState;

	[AutoBind("./SpineGroup/WuXue", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_wuXueShowState;

	[AutoBind("./SpineGroup/WuXue/State", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_wuXueRarityState;

	[AutoBind("./SpineGroup/ZhiShi", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_zhiShiShowState;

	[AutoBind("./SpineGroup/ZhiShi/State", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_zhiShiYeRarityState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Init()
	{
		m_decorationShowStateList = new Dictionary<CelebrifyStoryOriginPropType, CommonUIStateController>
		{
			{
				CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_GuanLu,
				m_guanLuShowState
			},
			{
				CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_XianLu,
				m_xianTuShowState
			},
			{
				CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_WenHua,
				m_zhiShiShowState
			},
			{
				CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_WuLi,
				m_wuXueShowState
			},
			{
				CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_ShangYe,
				m_shangYeShowState
			}
		};
		m_decorationRarityStateList = new Dictionary<CelebrifyStoryOriginPropType, CommonUIStateController>
		{
			{
				CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_GuanLu,
				m_guanLuRarityState
			},
			{
				CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_XianLu,
				m_xianTuRarityState
			},
			{
				CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_WenHua,
				m_zhiShiYeRarityState
			},
			{
				CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_WuLi,
				m_wuXueRarityState
			},
			{
				CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_ShangYe,
				m_shangYeRarityState
			}
		};
		foreach (KeyValuePair<CelebrifyStoryOriginPropType, CommonUIStateController> decorationShowState in m_decorationShowStateList)
		{
			decorationShowState.Value.SetToUIStateExtra("None");
		}
		m_isInit = true;
	}

	public void UpdateItem(RankingListPlayerInfo p1, CelebrityStoryBattleCompletedInfo p2, CelebrifyStoryOriginPropType p3, bool p4)
	{
		if (!m_isInit)
		{
			Init();
		}
		m_rankInfo = p2;
		m_playerInfo = p1;
		m_nameText.SetTextSafely(m_playerInfo.UserSummary.Name);
		m_valText.SetTextSafely(m_rankInfo.CelebrityProps.get_Item((int)p3));
		if (p4)
		{
			m_titleState.SetToUIStateExtra(CelebrifyStoryUtility.GetRankTitleStateByType(p3));
		}
		else
		{
			m_titleObj.SetActiveSafely(p2: false);
		}
		m_valState.SetToUIStateExtra(CelebrifyStoryUtility.GetRankTitleStateByType(p3));
		UpdateDecoration();
		ConfigDataCelebrifyStorySpineInfo configDataCelebrifyStorySpineInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStorySpineInfo(m_rankInfo.SpineId);
		if (configDataCelebrifyStorySpineInfo != null && configDataCelebrifyStorySpineInfo.SpinePath.Length > 0)
		{
			m_spineImage.sprite = AssetUtility.GetSprite(configDataCelebrifyStorySpineInfo.SpinePath);
		}
		ConfigDataCelebrifyStoryBackGroupPicInfo configDataCelebrifyStoryBackGroupPicInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryBackGroupPicInfo(m_rankInfo.BackgroupPic);
		if (configDataCelebrifyStoryBackGroupPicInfo != null && configDataCelebrifyStoryBackGroupPicInfo.PicturePath.Length > 0)
		{
			m_bgImage.sprite = AssetUtility.GetSprite(configDataCelebrifyStoryBackGroupPicInfo.PicturePath);
		}
	}

	private void UpdateDecoration()
	{
		Dictionary<int, Rarity> decorationRarity = CelebrifyStoryUtility.GetDecorationRarity(m_rankInfo.CelebrityProps);
		foreach (CelebrifyStoryOriginPropType decorationType in CelebrifyStoryPlayingUICtrl.m_decorationTypeList)
		{
			if (decorationRarity.ContainsKey((int)decorationType) && decorationRarity.get_Item((int)decorationType) > Rarity.Rarity_N)
			{
				m_decorationShowStateList.get_Item(decorationType).SetToUIStateExtra("Show", p2: false, p3: false);
				m_decorationRarityStateList.get_Item(decorationType).SetToUIStateExtra(UIUtility.GetRarityStateName(decorationRarity.get_Item((int)decorationType)), p2: false, p3: false);
			}
			else
			{
				m_decorationShowStateList.get_Item(decorationType).SetToUIStateExtra("None", p2: false, p3: false);
			}
		}
	}
}
