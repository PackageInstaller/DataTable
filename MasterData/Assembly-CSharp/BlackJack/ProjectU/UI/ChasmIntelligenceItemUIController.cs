using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.Comp.Client;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ChasmIntelligenceItemUIController : MonoBehaviour, ChasmBossPanelItemUIInterface
{
	protected ConfigDataChasmNodeInfo m_nodeConfig;

	protected Action<ConfigDataChasmNodeInfo> m_eventOnConfirmBtnClick;

	public CommonUIStateController m_stateCtrl;

	public Text m_lockTxt;

	public Text m_descTxt;

	public Text m_titleTxt;

	public Text m_lockTitleTxt;

	public Text m_numTxt;

	public Image m_icon;

	public Button m_confirmBtn;

	public CommonUIStateController m_confirmBtnStateCtrl;

	public void Awake()
	{
		m_stateCtrl = base.transform.GetComponent<CommonUIStateController>();
		m_lockTxt = base.transform.Find("LockedGroup/Text").GetComponent<Text>();
		Transform transform = base.transform.Find("LockedGroup/NameText");
		if (null != transform)
		{
			m_lockTitleTxt = transform.GetComponent<Text>();
		}
		m_titleTxt = base.transform.Find("NormalGroup/NameText").GetComponent<Text>();
		m_descTxt = base.transform.Find("NormalGroup/DescGroup/Text").GetComponent<Text>();
		m_confirmBtn = base.transform.Find("NormalGroup/DownGroup/ConfirmButton").GetComponent<ButtonEx>();
		m_confirmBtnStateCtrl = m_confirmBtn.GetComponent<CommonUIStateController>();
		m_numTxt = m_confirmBtn.transform.Find("NumText").GetComponent<Text>();
		m_icon = m_confirmBtn.transform.Find("BGImages/IconImage").GetComponent<Image>();
		m_confirmBtn.onClick.AddListener(OnConfirmBtnClick);
	}

	public void UpdateNode(ConfigDataChasmNodeInfo _1, Action<ConfigDataChasmNodeInfo> _1)
	{
		m_eventOnConfirmBtnClick = _1;
		m_nodeConfig = _1;
		IChasmNodeBase nodeInfo = ChasmUIUtil.GetNodeInfo(_1?.ID ?? 0);
		IGlobalEventOfChasm chasm = ChasmUIUtil.GetChasm();
		_ = GameManager.Instance.PlayerContext;
		m_stateCtrl.SetToUIStateExtra((nodeInfo != null && nodeInfo._0024QCd()) ? "Normal" : "Locked");
		if (_1 != null && nodeInfo != null && chasm != null)
		{
			int _2 = 0;
			m_confirmBtnStateCtrl.SetToUIStateExtra(ChasmUIUtil.CanNodeGetReward(nodeInfo._0024qCd(), out _2) ? "Normal" : "Collect");
			m_descTxt.text = $"<color=#FFFFFF00>jayw</color>{ConfigDataUtils._0024kGb(_1.DescStrKey)}";
			m_titleTxt.text = ConfigDataUtils._0024kGb(_1.NameStrKey);
			if (null != m_lockTitleTxt)
			{
				m_lockTitleTxt.text = m_titleTxt.text;
			}
			m_lockTxt.text = ChasmUIUtil.GetChasmNodeUnlockHint(_1);
			CommonLogicUtil.ConvertDropIdToBagItemBase(_1.DropId, out var _3);
			if (_3 != null && _3.Count > 0)
			{
				m_confirmBtnStateCtrl.SetActiveSafely(_1: true);
				m_icon.sprite = AssetUtility.GetSprite(_3.get_Item(0).ItemConfig.ItemIcon);
				m_numTxt.text = _3.get_Item(0).m_count.ToString();
			}
			else
			{
				m_confirmBtnStateCtrl.SetActiveSafely(_1: false);
			}
		}
	}

	private void OnConfirmBtnClick()
	{
		if (!m_confirmBtnStateCtrl.CheckCurrentUIState("Collect") && m_eventOnConfirmBtnClick != null)
		{
			m_eventOnConfirmBtnClick(m_nodeConfig);
		}
	}
}
