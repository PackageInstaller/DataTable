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

	public void Init(bool p1)
	{
		m_scrollItemCtrl.Init(this, p1);
		m_getRewardButton.OnClick.RemoveListener(OnGetRewardItemButtonClick);
		m_getRewardButton.OnClick.AddListener(OnGetRewardItemButtonClick);
		m_gotoButton.OnClick.RemoveListener(OnGotoButtonClick);
		m_gotoButton.OnClick.AddListener(OnGotoButtonClick);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		ScrollItemBaseUIController scrollItemCtrl = m_scrollItemCtrl;
		scrollItemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollItemCtrl.EventOnUIItemNeedFill, p1);
	}

	public int GetIndex()
	{
		return m_scrollItemCtrl.ItemIndex;
	}

	public void UpdateItem(ILBGamePlayerProcessingMissionBase p1)
	{
		m_mission = p1;
		m_missionConfigId = m_mission._0024Hje();
		m_missionInfo = m_mission._0024Gje();
		UpdateInfo();
	}

	public void UpdateItem(ConfigDataMissionInfo p1)
	{
		m_missionInfo = p1;
		m_mission = null;
		m_missionConfigId = m_missionInfo.ID;
		UpdateInfo();
	}

	private void UpdateInfo()
	{
		m_descText.text = ConfigDataUtils._0024Shb(m_missionInfo.DescStrKey);
		FillDropItemInfo(GameStaticVar.gamePlayer._0024UYD(m_missionConfigId));
		float num = (float)m_missionInfo._0024zJb(0) * 1f;
		float p = ((m_mission != null) ? ((float)m_mission._0024Ije() * 1f) : num);
		bool p2 = m_mission != null && m_mission._0024ije();
		FillProgressInfo(p, num, p2, m_mission == null);
	}

	protected virtual void FillDropItemInfo(int p1)
	{
		ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(p1);
		int num = 0;
		int activeTaskItemId = ConfigDataSouShenConstInfo.ConstValue.ActiveTaskItemId;
		if (configDataDropGroupInfo != null)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(p1, out var p2);
			foreach (BagItem item in p2)
			{
				if (item.m_itemId == activeTaskItemId)
				{
					num += item.m_count;
				}
			}
		}
		m_activeNumText.SetTextSafely(num);
	}

	protected virtual void FillProgressInfo(float p1, float p2, bool p3, bool p4)
	{
		bool flag = GameStaticVar.gamePlayer._0024jCD();
		m_progessBar.fillAmount = (flag ? 1f : (p1 * 1f / p2));
		m_valueText.text = $"<size=40><color=#F19149FF>{(flag ? p2 : p1)}</color></size>/{p2}";
		m_valueText.verticalOverflow = VerticalWrapMode.Overflow;
		if (p4)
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
		string p5;
		if (p3)
		{
			p5 = "Get";
		}
		else
		{
			p5 = ((m_missionInfo.GoToFunction == GameFunctionType.GameFunctionType_None) ? "Grey" : "Go");
		}
		getRewardButtonUIState.SetToUIStateExtra(p5);
		m_getRewardButton.interactable = p3;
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

	public void PlayGetEffect(Transform p1, Action p2)
	{
		m_getEffectPlayer.SetActiveSafely(p2: true);
		m_effectObj.SetActiveSafely(p2: true);
		Transform transform = m_effectPosRoot.GetComponentsInChildren<Transform>().Last();
		if (transform != null)
		{
			transform.position = p1.position;
		}
		m_getEffectPlayer._0024Wqb(() =>
		{
			m_getEffectPlayer.SetActiveSafely(p2: false);
			m_effectObj.SetActiveSafely(p2: false);
			if (p2 != null)
			{
				p2();
			}
		});
	}
}
