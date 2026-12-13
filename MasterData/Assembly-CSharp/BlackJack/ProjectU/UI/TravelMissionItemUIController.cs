using System;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TravelMissionItemUIController : UIControllerBase
{
	protected int m_missionConfigId;

	protected ConfigDataMissionInfo m_missionInfo;

	protected ILBGamePlayerProcessingMissionBase m_mission;

	public Action<UIControllerBase> EventOnGetMissionReward;

	public Action<int> EventOnGotoButtonClick;

	[AutoBind("./ButtonGroup/GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_getRewardButton;

	[AutoBind("./ButtonGroup/GoButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_gotoButton;

	[AutoBind("./ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_getRewardButtonUIState;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./BarGroup/Bar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progessBar;

	[AutoBind("./BarGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollItemBaseUIController m_scrollItemCtrl;

	[AutoBind("./ButtonGroup/MovingGlowState5", AutoBindAttribute.InitState.Inactive, false)]
	public SplineEffectPlayer m_getEffectPlayer;

	[AutoBind("./ButtonGroup/MovingGlow", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_effectObj;

	[AutoBind("./TagGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_activeNumText;

	[AutoBind("./ButtonGroup/MovingGlowState5/ControlPoints", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_effectPosRoot;

	public int MissionId => m_missionConfigId;

	public ConfigDataMissionInfo MissionInfo => m_missionInfo;

	public void Init(bool _1)
	{
		m_scrollItemCtrl.Init(this, _1);
		m_getRewardButton.OnClick.RemoveListener(OnGetRewardItemButtonClick);
		m_getRewardButton.OnClick.AddListener(OnGetRewardItemButtonClick);
		m_gotoButton.OnClick.RemoveListener(OnGotoButtonClick);
		m_gotoButton.OnClick.AddListener(OnGotoButtonClick);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		ScrollItemBaseUIController scrollItemCtrl = m_scrollItemCtrl;
		scrollItemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollItemCtrl.EventOnUIItemNeedFill, _1);
	}

	public int GetIndex()
	{
		return m_scrollItemCtrl.ItemIndex;
	}

	public void UpdateItem(ILBGamePlayerProcessingMissionBase _1)
	{
		m_mission = _1;
		m_missionConfigId = m_mission._0024SHe();
		m_missionInfo = m_mission._0024RHe();
		UpdateInfo();
	}

	public void UpdateItem(ConfigDataMissionInfo _1)
	{
		m_missionInfo = _1;
		m_mission = null;
		m_missionConfigId = m_missionInfo.ID;
		UpdateInfo();
	}

	private void UpdateInfo()
	{
		m_descText.text = ConfigDataUtils._0024MGb(m_missionInfo.DescStrKey);
		FillDropItemInfo(GameStaticVar.gamePlayer._0024SXD(m_missionConfigId));
		float num = (float)m_missionInfo._0024tjb(0) * 1f;
		float num2 = ((m_mission != null) ? ((float)m_mission._0024THe() * 1f) : num);
		bool flag = m_mission != null && m_mission._0024tHe();
		FillProgressInfo(num2, num, flag, m_mission == null);
	}

	protected virtual void FillDropItemInfo(int _1)
	{
		ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(_1);
		int num = 0;
		int activeTaskItemId = ConfigDataSouShenConstInfo.ConstValue.ActiveTaskItemId;
		if (configDataDropGroupInfo != null)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(_1, out var _2);
			foreach (BagItem item in _2)
			{
				if (item.m_itemId == activeTaskItemId)
				{
					num += item.m_count;
				}
			}
		}
		m_activeNumText.SetTextSafely(num);
	}

	protected virtual void FillProgressInfo(float _1, float _1, bool _1, bool _1)
	{
		bool flag = GameStaticVar.gamePlayer._0024hBD();
		m_progessBar.fillAmount = (flag ? 1f : (_1 * 1f / _1));
		m_valueText.text = $"<size=40><color=#F19149FF>{(flag ? _1 : _1)}</color></size>/{_1}";
		m_valueText.verticalOverflow = VerticalWrapMode.Overflow;
		if (_1)
		{
			m_getRewardButtonUIState.SetToUIStateExtra("Complish");
			m_getRewardButton.interactable = false;
			return;
		}
		if (flag)
		{
			m_getRewardButtonUIState.SetToUIStateExtra("Full");
			return;
		}
		CommonUIStateController getRewardButtonUIState = m_getRewardButtonUIState;
		string text;
		if (_1)
		{
			text = "Get";
		}
		else
		{
			text = ((m_missionInfo.GoToFunction == GameFunctionType.GameFunctionType_None) ? "Grey" : "Go");
		}
		getRewardButtonUIState.SetToUIStateExtra(text);
		m_getRewardButton.interactable = _1;
	}

	private void OnGetRewardItemButtonClick()
	{
		if (EventOnGetMissionReward != null)
		{
			EventOnGetMissionReward(this);
		}
	}

	private void OnGotoButtonClick()
	{
		if (EventOnGotoButtonClick != null)
		{
			EventOnGotoButtonClick(m_missionConfigId);
		}
	}

	public void PlayGetEffect(Transform _1, Action _1)
	{
		m_getEffectPlayer.SetActiveSafely(_1: true);
		m_effectObj.SetActiveSafely(_1: true);
		Transform transform = m_effectPosRoot.GetComponentsInChildren<Transform>().Last();
		if (transform != null)
		{
			transform.position = _1.position;
		}
		m_getEffectPlayer._0024pPb(() =>
		{
			m_getEffectPlayer.SetActiveSafely(_1: false);
			m_effectObj.SetActiveSafely(_1: false);
			if (_1 != null)
			{
				_1();
			}
		});
	}
}
