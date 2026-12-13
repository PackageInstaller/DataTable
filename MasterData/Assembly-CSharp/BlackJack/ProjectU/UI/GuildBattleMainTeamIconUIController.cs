using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleMainTeamIconUIController : MonoBehaviour
{
	public CommonUIStateController m_stateCtrl;

	public CommonUIStateController m_selectCtrl;

	public Image m_headBgImage;

	public Image m_headImage;

	public Image m_emptyImage;

	public ButtonEx m_btn;

	private GuildExpeditionTeamInfo m_teamInfo;

	private Action<GuildExpeditionTeamInfo, bool, int> m_onItemClickCb;

	private bool m_isLock;

	public int Slot { get; private set; }

	private void Awake()
	{
		m_stateCtrl = gameObject.GetComponent<CommonUIStateController>();
		m_selectCtrl = transform.Find("Detail").GetComponent<CommonUIStateController>();
		m_headImage = transform.Find("Detail/HeadIconImage").GetComponent<Image>();
		m_emptyImage = transform.Find("Detail/EmptyIconImage").GetComponent<Image>();
		m_headBgImage = transform.Find("Detail/QualityImage").GetComponent<Image>();
		m_btn = gameObject.GetComponent<ButtonEx>();
		m_btn.OnClick.AddListener(OnBtnClick);
	}

	public void UpdateView(GuildExpeditionTeamInfo _1, bool _1, Action<GuildExpeditionTeamInfo, bool, int> _1, int _1 = 0)
	{
		Slot = _1;
		m_teamInfo = _1;
		m_isLock = _1;
		m_onItemClickCb = _1;
		if (_1)
		{
			m_stateCtrl.SetToUIStateExtra("Lock");
		}
		else if (_1 != null && _1.ColdState)
		{
			m_stateCtrl.SetToUIStateExtra("ColdDown");
		}
		else if (_1 == null || _1.CharIds == null || _1.CharIds.Count < 1)
		{
			m_stateCtrl.SetToUIStateExtra("Empty");
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra("Normal");
		}
		if (_1 != null && _1.CharIds.Count > 0)
		{
			UIUtility.SetSmallHeadIcon(m_headImage, m_headBgImage, _1.CharIds.get_Item(0));
			m_headImage.SetActiveSafely(_1: true);
			m_emptyImage.SetActiveSafely(_1: false);
		}
		else
		{
			m_headImage.SetActiveSafely(_1: false);
			m_emptyImage.SetActiveSafely(_1: true);
		}
		m_selectCtrl.SetToUIStateExtra("Normal");
	}

	private void OnBtnClick()
	{
		if (m_onItemClickCb != null)
		{
			m_onItemClickCb(m_teamInfo, m_isLock, Slot);
		}
	}
}
