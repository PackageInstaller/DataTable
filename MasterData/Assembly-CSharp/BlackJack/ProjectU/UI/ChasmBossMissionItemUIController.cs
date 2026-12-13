using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ChasmBossMissionItemUIController : MonoBehaviour, ChasmBossPanelItemUIInterface
{
	public CommonUIStateController m_stateCtrl;

	public Text m_bossNameTxt;

	public Text m_grayBossNameText;

	public Text m_playerNameTxt;

	public Image m_bossImage;

	public ButtonEx m_gotoBtn;

	public ConfigDataChasmNodeInfo m_nodeConfig { get; private set; }

	private event Action<ConfigDataChasmNodeInfo> m_eventOnGotoBtnClick;

	public void Awake()
	{
		m_stateCtrl = transform.GetComponent<CommonUIStateController>();
		m_bossNameTxt = transform.Find("BossNameText").GetComponent<Text>();
		m_grayBossNameText = transform.Find("GrayBossNameText").GetComponent<Text>();
		m_playerNameTxt = transform.Find("TipsText1").GetComponent<Text>();
		m_bossImage = transform.Find("IconGroup/IconImage").GetComponent<Image>();
		m_gotoBtn = transform.Find("ConfirmButton").GetComponent<ButtonEx>();
		m_gotoBtn.onClick.AddListener(OnGotoBtnClick);
	}

	public void UpdateNode(ConfigDataChasmNodeInfo _1, Action<ConfigDataChasmNodeInfo> _1)
	{
		m_eventOnGotoBtnClick = _1;
		m_nodeConfig = _1;
		IChasmNodeBase nodeInfo = ChasmUIUtil.GetNodeInfo(_1?.ID ?? 0);
		ChasmNodeOfBossBase chasmNodeOfBossBase = nodeInfo as ChasmNodeOfBossBase;
		m_stateCtrl.SetToUIStateExtra((chasmNodeOfBossBase != null && !string.IsNullOrEmpty(chasmNodeOfBossBase._0024UCd())) ? "Collected" : "NotCollect");
		if (_1 != null && nodeInfo != null && chasmNodeOfBossBase != null)
		{
			m_bossImage.sprite = AssetUtility.GetSprite(_1.BossIcon);
			Text grayBossNameText = m_grayBossNameText;
			string text = (m_bossNameTxt.text = ConfigDataUtils._0024kGb(_1.BossNameStrKey));
			grayBossNameText.text = text;
		}
	}

	public void UpdateNodeBossName(string _1)
	{
		m_playerNameTxt.text = _1;
	}

	private void OnGotoBtnClick()
	{
		if (!m_stateCtrl.CheckCurrentUIState("Collected") && m_eventOnGotoBtnClick != null)
		{
			m_eventOnGotoBtnClick(m_nodeConfig);
		}
	}
}
