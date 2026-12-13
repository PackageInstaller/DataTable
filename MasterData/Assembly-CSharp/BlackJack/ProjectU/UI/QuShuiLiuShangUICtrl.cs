using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class QuShuiLiuShangUICtrl : UIControllerBase
{
	[Space]
	public List<QuShuiCupView> m_cupViews;

	[Space]
	public List<QuShuiEntryView> m_entryViews;

	public QuShuiEntryView m_entryViewFeiHuaLing;

	public QuShuiEntryView m_entryViewLaoMaoMangHe;

	public QuShuiEntryView m_entryViewMianFeiZhaoHuan;

	public QuShuiEntryView m_entryViewShanHeYiDong;

	[Space]
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Root/RightTopTitleGroup/InfoButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnInfo;

	[AutoBind("./Root/LeftTopGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	[AutoBind("./Root/LeftTopGroup/ActivityGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_txtTimeTitle;

	[AutoBind("./Root/LeftTopGroup/ActivityGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTime;

	[AutoBind("./Root/BottomGroup/CurrentHaveGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCurrValue;

	[AutoBind("./Root/BottomGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_cupScrollRect;

	[AutoBind("./Root/BottomGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public HorizontalLayoutGroup m_cupLayout;

	[AutoBind("./Root/BottomGroup/ScrollView/Viewport/Content/Cup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_prefabCup;

	[AutoBind("./Root/ShareButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnShare;

	[AutoBind("./Root/ShareButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_btnShareStateCtrl;

	[AutoBind("./Root/ShareButton/RemindGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnShareRemind;

	[AutoBind("./Root/ShareButton/RemindGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgShareRewardIcon;

	[AutoBind("./Root/ShareButton/RemindGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtShareRewardAmount;

	[AutoBind("./Root/FeiHuanLinGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnFeiHuanLin;

	[AutoBind("./Root/LaoMaoMangHeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnLaoMaoMangHe;

	[AutoBind("./Root/MianFeiZhaoHuanGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnMianFeiZhaoHuan;

	[AutoBind("./Root/ShanheYiDongGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnShanHeYiDong;

	[AutoBind("./Root/Scene_Qsns_Feihualing_Graphic_Prefab", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_spineFeiHuaLing;

	[AutoBind("./Root/Scene_Qsns_Laomaomanghe_Graphic_Prefab", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_spineLaoMaoMangHe;

	[AutoBind("./Root/Scene_Qsns_Mianfeizhaohuan_Graphic_Prefab", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_spineMianFeiZhaoHuan;

	[AutoBind("./Root/Scene_Qsns_Shanheyidong_Graphic_Prefab", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_spineShanHeYiDong;

	[Space]
	[Header("每一个Cup的y坐标一下一上")]
	public float[] CupYCfgs = new float[2] { -56f, -46f };

	[Header("自动滚动：速度")]
	public float ScrollSpeed = 4000f;

	[Header("自动滚动：时长最小值(秒)")]
	public float ScrollDurationMin = 0.5f;

	[Header("自动滚动：时长最大值(秒)")]
	public float ScrollDurationMax = 1f;

	[Header("自动滚动：延迟(秒)")]
	public float ScrollDalay = 2f;

	[Header("自动滚动：动画曲线")]
	public Ease ScrollEase = Ease.InOutCirc;

	[Header("自动滚动：x偏移量")]
	public float ScrollOffsetX = 100f;

	public event Action<QuShuiCupView> EventOnCupViewClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitViews();
	}

	public void InitViews()
	{
		SetCurrValueText(string.Empty);
		SetTimeText(string.Empty);
		m_txtShareRewardAmount.SetTextSafely(string.Empty);
		m_entryViewFeiHuaLing = GameObjectUtility.AddControllerToGameObject<QuShuiEntryView>(m_btnFeiHuanLin.gameObject);
		m_entryViewFeiHuaLing.InitData(GameFunctionType.GameFunctionType_FeiHuaLing, OperationalActivityType.OperationalActivityType_FeiHuaLing);
		m_entryViewFeiHuaLing.m_characterSpine = m_spineFeiHuaLing;
		m_entryViewLaoMaoMangHe = GameObjectUtility.AddControllerToGameObject<QuShuiEntryView>(m_btnLaoMaoMangHe.gameObject);
		m_entryViewLaoMaoMangHe.InitData(GameFunctionType.GameFunctionType_PinBallMachine, OperationalActivityType.OperationalActivityType_PinBallMachine);
		m_entryViewLaoMaoMangHe.m_characterSpine = m_spineLaoMaoMangHe;
		m_entryViewMianFeiZhaoHuan = GameObjectUtility.AddControllerToGameObject<QuShuiEntryView>(m_btnMianFeiZhaoHuan.gameObject);
		m_entryViewMianFeiZhaoHuan.InitData(GameFunctionType.GameFunctionType_CharacterSelect, OperationalActivityType.OperationalActivityType_FreeTenSelect);
		m_entryViewMianFeiZhaoHuan.m_characterSpine = m_spineMianFeiZhaoHuan;
		m_entryViewShanHeYiDong = GameObjectUtility.AddControllerToGameObject<QuShuiEntryView>(m_btnShanHeYiDong.gameObject);
		m_entryViewShanHeYiDong.InitData(GameFunctionType.GameFunctionType_DelegateMission, OperationalActivityType.OperationalActivityType_Delegate);
		m_entryViewShanHeYiDong.m_characterSpine = m_spineShanHeYiDong;
		m_entryViews = new List<QuShuiEntryView> { m_entryViewFeiHuaLing, m_entryViewLaoMaoMangHe, m_entryViewMianFeiZhaoHuan, m_entryViewShanHeYiDong };
		m_cupViews = new List<QuShuiCupView> { GameObjectUtility.AddControllerToGameObject<QuShuiCupView>(m_prefabCup) };
		HideAllCupViews();
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void SetCurrValueText(string _1)
	{
		m_txtCurrValue.SetTextSafely(_1);
	}

	public void SetTimeText(string _1)
	{
		m_txtTime.SetTextSafely(_1);
		m_txtTime.SetActiveSafely(!string.IsNullOrEmpty(_1));
		m_txtTimeTitle.SetActiveSafely(!string.IsNullOrEmpty(_1));
	}

	public void SetTimeText(DateTime _1, DateTime _1)
	{
		SetTimeText(string.Format("{0}-{1}", _1.ToString("yyyy.MM.dd HH:mm"), _1.ToString("yyyy.MM.dd HH:mm")));
	}

	public void RefreshShareBtn(ILBShareOperationalActivityBase _1)
	{
		if (_1 == null)
		{
			m_btnShare.SetActiveSafely(_1: false);
			return;
		}
		m_btnShare.SetActiveSafely(_1: true);
		m_btnShareStateCtrl.SetToUIStateExtra("fenxiang");
		bool flag = OperationalNoticeUtil.NeedShowNoticeReward(_1);
		m_btnShareRemind.SetActiveSafely(flag);
		RefreshShareReward(_1._0024ECe());
	}

	public void RefreshShareReward(ConfigDataOperationalActivityInfo _1)
	{
		m_txtShareRewardAmount.SetTextSafely(string.Empty);
		if (_1 == null || !_1.OperationalActivityParms.IsIndexValid(0))
		{
			return;
		}
		ConfigDataShareActivityInfo configDataShareActivityInfo = ConfigDataLoader.Instance.GetConfigDataShareActivityInfo(_1.OperationalActivityParms.get_Item(0).P1);
		if (configDataShareActivityInfo == null)
		{
			return;
		}
		ConfigDataMailInfo configDataMailInfo = ConfigDataLoader.Instance.GetConfigDataMailInfo(configDataShareActivityInfo.ShareRewardMailTemplateId);
		if (configDataMailInfo != null && configDataMailInfo.Attachments.IsIndexValid(0))
		{
			ItemInfo itemInfo = configDataMailInfo.Attachments.get_Item(0);
			m_txtShareRewardAmount.SetTextSafely(itemInfo.Count.ToString());
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo.ItemId);
			if (configDataItemInfo != null)
			{
				m_imgShareRewardIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
			}
		}
	}

	public QuShuiCupView CreateCupView()
	{
		QuShuiCupView quShuiCupView = GameObjectUtility.AddControllerToGameObject<QuShuiCupView>(GameObjectInstanteUtil.Instantiate(m_prefabCup, m_cupLayout.transform));
		quShuiCupView.Initlize("QuShuiCupView", _1: true);
		m_cupViews.Add(quShuiCupView);
		return quShuiCupView;
	}

	public void HideAllCupViews()
	{
		if (!m_cupViews.IsNullOrEmpty())
		{
			m_cupViews.ForEach((QuShuiCupView quShuiCupView) =>
			{
				quShuiCupView.SetActive(_1: false);
			});
		}
	}

	public void ShowCupViews(List<ConfigDataMissionInfo> _1)
	{
		int num = _1?.Count ?? 0;
		Log("ShowCupViews " + num);
		QuShuiCupView.GlobalFloatAnimIndex = 0;
		for (int i = 0; i < _1.Count; i++)
		{
			ConfigDataMissionInfo configDataMissionInfo = _1.get_Item(i);
			float innerPosY = CupYCfgs[i % CupYCfgs.Length];
			QuShuiCupView quShuiCupView = (m_cupViews.IsIndexValid(i) ? m_cupViews.get_Item(i) : CreateCupView());
			quShuiCupView.name = "QuShuiCupView_" + i;
			quShuiCupView.SetInnerPosY(innerPosY).SetClickListener(OnCupViewClick).SetActive(_1: true)
				.Refresh(i, configDataMissionInfo);
		}
		for (int j = num; j < m_cupViews.Count; j++)
		{
			m_cupViews.get_Item(j).SetActive(_1: false);
		}
	}

	public int FindFirstInsideViewPortCupViewIndex()
	{
		if (m_cupViews.IsNullOrEmpty())
		{
			return -1;
		}
		RectTransform rectTransform = m_cupLayout.transform as RectTransform;
		float layoutX = rectTransform.anchoredPosition.x;
		return m_cupViews.FindIndex((QuShuiCupView quShuiCupView) =>
		{
			float x = (quShuiCupView.transform as RectTransform).sizeDelta.x;
			float x2 = (quShuiCupView.transform as RectTransform).anchoredPosition.x;
			return layoutX + x2 + x >= 0f;
		});
	}

	public void ScrollToFirstCupViewByRewardState(QuShuiCupView.GetRewardState _1, bool _1, bool _1 = false)
	{
		ScrollToFirstCupViewByCondition((QuShuiCupView quShuiCupView) => quShuiCupView.m_rewardState == _1, _1, _1);
	}

	public void ScrollToFirstCupViewByCondition(Predicate<QuShuiCupView> _1, bool _1, bool _1 = false)
	{
		if (m_cupViews.IsNullOrEmpty())
		{
			return;
		}
		RectTransform obj = m_cupScrollRect.transform as RectTransform;
		RectTransform layoutRectTrans = m_cupLayout.transform as RectTransform;
		float width = obj.rect.width;
		float width2 = layoutRectTrans.rect.width;
		if (width2 <= width)
		{
			return;
		}
		QuShuiCupView quShuiCupView = m_cupViews.Find(_1);
		if (!quShuiCupView)
		{
			return;
		}
		Log("Auto scroll to " + quShuiCupView.name);
		float min = width - width2;
		float num = 0f - (quShuiCupView.transform as RectTransform).anchoredPosition.x;
		num += ScrollOffsetX;
		num = Mathf.Clamp(num, min, 0f);
		m_cupScrollRect.StopMovement();
		if (_1)
		{
			float fromX = layoutRectTrans.anchoredPosition.x;
			float num2 = Mathf.Abs(fromX - num);
			if (!(num2 <= 1f))
			{
				float value = num2 / ScrollSpeed;
				value = Mathf.Clamp(value, ScrollDurationMin, ScrollDurationMax);
				TweenerCore<float, float, FloatOptions> t = DOTween.To(() => fromX, (float num3) =>
				{
					m_cupScrollRect.horizontal = false;
					layoutRectTrans.SetAnchoredPositionX(num3);
				}, num, value);
				t.SetEase(ScrollEase);
				if (_1)
				{
					t.SetDelay(ScrollDalay);
				}
				t.OnComplete(() =>
				{
					m_cupScrollRect.horizontal = true;
				});
			}
		}
		else
		{
			layoutRectTrans.SetAnchoredPositionX(num);
		}
	}

	public void OnCupViewClick(UIControllerBase _1)
	{
		QuShuiCupView quShuiCupView = _1 as QuShuiCupView;
		if ((bool)quShuiCupView)
		{
			Log("Click " + quShuiCupView.name);
			if (EventOnCupViewClick != null)
			{
				EventOnCupViewClick(quShuiCupView);
			}
		}
	}

	public static void Log(string _1, bool _1 = false)
	{
		if (_1)
		{
			Debug.Log($"[QuShuiLiuShangUICtrl] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[QuShuiLiuShangUICtrl] {_1}");
		}
	}

	public static void LogWarning(string _1)
	{
		Debug.LogWarning($"[QuShuiLiuShangUICtrl] {_1}");
	}

	public static void LogError(string _1)
	{
		Debug.LogError($"[QuShuiLiuShangUICtrl] {_1}");
	}
}
