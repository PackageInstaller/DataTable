using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATItemMissionUIController : MonoBehaviour
{
	protected ActivityParam m_itemMissionInfo;

	protected Action<ILBOperationalActivityBase, ActivityParam> m_onPanelItemClickCb;

	public Text m_contentText;

	public Text m_titleLText;

	public Text m_valueLText;

	public Text m_titleRText;

	public Text m_valueRText;

	public Text m_symbolText;

	public GameObject m_textL;

	public GameObject m_textR;

	public CommonUIStateController m_buttonCtrl;

	public ButtonEx m_button;

	public CommonUIStateController m_itemCtrl;

	public Transform m_itemGroup;

	public ulong ActivityInstanceId { get; private set; }

	public ILBOperationalActivityBase ActivityInfo
	{
		get
		{
			if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
			{
				return null;
			}
			return projectUPlayerContext.GamePlayer._0024DTD(ActivityInstanceId);
		}
	}

	private void Awake()
	{
		m_titleLText = base.transform.Find("LiLianCountTextGroup/TitleText").GetComponent<Text>();
		m_valueLText = base.transform.Find("LiLianCountTextGroup/ValueText").GetComponent<Text>();
		m_titleRText = base.transform.Find("RechargeCountTextGroup/TitleText").GetComponent<Text>();
		m_valueRText = base.transform.Find("RechargeCountTextGroup/ValueText").GetComponent<Text>();
		m_textL = base.transform.Find("LiLianCountTextGroup").gameObject;
		m_textR = base.transform.Find("RechargeCountTextGroup").gameObject;
		m_itemCtrl = GetComponent<CommonUIStateController>();
		m_button = base.transform.Find("GetButton").GetComponent<ButtonEx>();
		m_contentText = base.transform.Find("GetButton/CountText").GetComponent<Text>();
		m_buttonCtrl = m_button.transform.GetComponent<CommonUIStateController>();
		m_itemGroup = base.transform.Find("ItemGroup");
		m_button.onClick.AddListener(OnGetBtnClick);
		Transform transform = base.transform.Find("RechargeCountTextGroup/SymbolImage/Image");
		if (null != transform)
		{
			m_symbolText = transform.GetComponent<Text>();
		}
	}

	public void SetInfo(ILBOperationalActivityBase _1, ActivityParam _1, Action<ILBOperationalActivityBase, ActivityParam> _1)
	{
		if (_1 != null && _1 != null)
		{
			m_itemMissionInfo = _1;
			ActivityInstanceId = _1._0024DCe();
			m_onPanelItemClickCb = _1;
			string missionUIState = OperateActivityUIUtil.GetMissionUIState(_1);
			if (!string.IsNullOrEmpty(missionUIState))
			{
				m_itemCtrl.SetToUIStateExtra(missionUIState);
			}
			OperateActivityUIUtil.SetItemGroup(m_itemGroup, _1, _1);
			bool flag = OperateActivityUIUtil.CanMissionGetReward(_1, _1);
			bool flag2 = OperateActivityUIUtil.GetMissionStatus(_1, _1) == OperationalActivityMissionStatus.GetReward;
			bool flag3 = OperateActivityUIUtil.CanMissionRewardSelect(_1, _1);
			string text;
			if (flag2)
			{
				text = "Got";
			}
			else if (flag3)
			{
				text = "SelectReward";
			}
			else
			{
				text = (flag ? "Normal" : "CountText");
			}
			m_button.GetComponent<Button>().interactable = (flag | flag3) && !flag2;
			m_buttonCtrl.SetToUIStateExtra(text);
			float num = OperateActivityUIUtil.GetMissionProgress(_1, _1);
			num = ((_1._0024eCe() == OperationalActivityType.OperationalActivityType_RechargeRebates) ? (num / 100f) : num);
			float num2 = _1.P1;
			num2 = ((_1._0024eCe() == OperationalActivityType.OperationalActivityType_RechargeRebates) ? (num2 / 100f) : num2);
			m_contentText.text = $"(<color=#FF0000FF>{num}</color>/{num2})";
			m_textR.SetActiveSafely(_1._0024eCe() == OperationalActivityType.OperationalActivityType_RechargeRebates);
			m_textL.SetActiveSafely(_1._0024eCe() == OperationalActivityType.OperationalActivityType_PlayerLevelUp);
			Text titleRText = m_titleRText;
			string text2 = (m_titleLText.text = OperateActivityUIUtil.GetMissionItemText(_1, _1));
			titleRText.text = text2;
			Text valueRText = m_valueRText;
			text2 = (m_valueLText.text = OperateActivityUIUtil.GetMissionItemText2(_1, _1));
			valueRText.text = text2;
		}
	}

	private void OnGetBtnClick()
	{
		if (m_onPanelItemClickCb != null)
		{
			m_onPanelItemClickCb(ActivityInfo, m_itemMissionInfo);
		}
	}
}
