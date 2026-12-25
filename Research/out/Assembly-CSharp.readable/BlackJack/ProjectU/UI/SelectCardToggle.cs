using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SelectCardToggle : RollScrollItem
{
	private Action<ConfigDataCardPoolInfo> onSelect;

	private ConfigDataCardPoolInfo config;

	private DateTime m_endTime = DateTime.MinValue;

	private float m_lastUpdateTime;

	[AutoBind("./TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timetxt;

	[AutoBind("./LightNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lightnametxt;

	[AutoBind("./LightNameText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lightnametxt2;

	[AutoBind("./DarkNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_darknametxt;

	[AutoBind("./PatternImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_patternimg;

	[AutoBind("./GrayPatternImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_darkpatternimg;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickbtn;

	[AutoBind("./NoticGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_noticeObj;

	[AutoBind("./NormalRedTag", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redTagObj;

	[AutoBind("./NormalRedTag/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_redTagText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_state;

	[AutoBind("./MustComeGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_mustGetCountText;

	public void Show(ConfigDataCardPoolInfo p1, Action<ConfigDataCardPoolInfo> p2)
	{
		Text lightnametxt = m_lightnametxt;
		Text lightnametxt2 = m_lightnametxt2;
		string text = (m_darknametxt.text = ConfigDataUtils._0024Shb(p1.NameStrKey));
		string text3 = (lightnametxt2.text = text);
		lightnametxt.text = text3;
		if (!string.IsNullOrEmpty(p1.ToggleClickImage))
		{
			Image darkpatternimg = m_darkpatternimg;
			Sprite sprite = (m_patternimg.sprite = AssetUtility.GetAsset<Sprite>(p1.ToggleClickImage));
			darkpatternimg.sprite = sprite;
		}
		else
		{
			Image darkpatternimg2 = m_darkpatternimg;
			Sprite sprite = (m_patternimg.overrideSprite = null);
			darkpatternimg2.sprite = sprite;
		}
		config = p1;
		m_redTagObj.SetActiveSafely(p2: false);
		m_noticeObj.SetActiveSafely(p2: false);
		if (!string.IsNullOrEmpty(config.SpecialTagState))
		{
			m_noticeObj.SetToUIStateExtra(config.SpecialTagState);
		}
		else if (config.IsOnce)
		{
			m_noticeObj.SetToUIStateExtra("Normal");
		}
		else
		{
			if (config.ExchangeCfgNew.Count > 0)
			{
				m_redTagObj.SetActiveSafely(p2: true);
				m_redTagText.SetTextSafely(StringTableId.StringTableId_CardPoolBannerTag_ShiZhiSha.GetString());
			}
			if (config.HeroPreview.Count == 1)
			{
				m_redTagObj.SetActiveSafely(config.Collection <= 0 && config.PoolUpType != CardPoolUpType.CardPoolUpType_GuaranteeSP);
				m_redTagText.SetTextSafely(StringTableId.StringTableId_CardPoolBannerTag_TianXuanXingYao.GetString());
			}
			if (config.NeedManualUnlock)
			{
				m_redTagObj.SetActiveSafely(p2: true);
				m_redTagText.SetTextSafely(StringTableId.StringTableId_CardPoolBannerTag_XianShiWeiYi.GetString());
			}
		}
		onSelect = p2;
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		m_timetxt.text = "";
		m_endTime = playerContext.GamePlayer._0024byD(p1.ID);
		UpdateRemainTime(p1: true);
		Transform transform = base.transform.Find("RedMark");
		if (transform != null)
		{
			transform.SetActiveSafely(SelectCardUITask.HasFreeDraw(config) || SelectCardUITask.HasMonthCardFreeDraw(config));
		}
		if (config.PoolUpType == CardPoolUpType.CardPoolUpType_GuaranteeSP)
		{
			CardGuaranteeTimesInfo cardGuaranteeTimesInfo = GameStaticVar.gamePlayer._0024dbD(config.ID);
			if (cardGuaranteeTimesInfo != null)
			{
				m_mustGetCountText.SetTextSafely(cardGuaranteeTimesInfo.GuaranteedTimes - cardGuaranteeTimesInfo.CurSelectedTimes);
			}
		}
	}

	public override void SetSelectState(bool p1)
	{
		base.SetSelectState(p1);
		SetSelected(p1);
	}

	public void SetSelected(bool p1)
	{
		if (p1)
		{
			CommonUIStateController state = m_state;
			string p2;
			if (config.PoolUpType == CardPoolUpType.CardPoolUpType_GuaranteeSP)
			{
				p2 = "Select1";
			}
			else
			{
				p2 = ((config.Collection > 0) ? "Select" : "NormalSelect");
			}
			state.SetToUIStateExtra(p2);
			onSelect(config);
		}
		else
		{
			CommonUIStateController state2 = m_state;
			string p3;
			if (config.PoolUpType == CardPoolUpType.CardPoolUpType_GuaranteeSP)
			{
				p3 = "Unselect1";
			}
			else
			{
				p3 = ((config.Collection > 0) ? "Unselect" : "NormalUnselect");
			}
			state2.SetToUIStateExtra(p3);
		}
	}

	private void Update()
	{
		UpdateRemainTime();
	}

	private void UpdateRemainTime(bool p1 = false)
	{
		if (!p1)
		{
			if (Mathf.Abs(m_lastUpdateTime - float.MinValue) < float.Epsilon)
			{
				return;
			}
			if (m_lastUpdateTime < 1f)
			{
				m_lastUpdateTime += Time.deltaTime;
				return;
			}
		}
		if (m_endTime == DateTime.MinValue || m_endTime == DateTime.MaxValue)
		{
			return;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		TimeSpan p2 = m_endTime - currServerTime;
		if (p2.Ticks > 0)
		{
			if (p2.Days > 0 || p2.Hours > 1)
			{
				m_lastUpdateTime = float.MinValue;
			}
			else
			{
				m_lastUpdateTime = 0f;
			}
			string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Common_Remain);
			m_timetxt.text = text + UIUtility.TimeSpanToString6(p2);
		}
		else
		{
			m_endTime = DateTime.MinValue;
			m_lastUpdateTime = float.MinValue;
			m_timetxt.text = "/";
		}
	}
}
