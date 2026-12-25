using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSelectRestrictItemUIController : MonoBehaviour
{
	private Action<XuanYuanSelectRestrictItemUIController> m_eventOnClick;

	public int m_assistId;

	public CommonUIStateController m_stateCtrl;

	public Image m_image;

	private void Awake()
	{
		m_stateCtrl = transform.GetComponent<CommonUIStateController>();
		m_image = transform.Find("Image").GetComponent<Image>();
		ButtonEx component = transform.GetComponent<ButtonEx>();
		if (component != null)
		{
			component.OnClick.AddListener(OnBtnClick);
		}
	}

	public void UpdateView(int p1, int p2, Action<XuanYuanSelectRestrictItemUIController> p3)
	{
		m_eventOnClick = p3;
		m_assistId = p1;
		ConfigDataClimbTowerLimitatorInfo configDataClimbTowerLimitatorInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerLimitatorInfo(m_assistId);
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ((configDataClimbTowerLimitatorInfo != null) ? ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(configDataClimbTowerLimitatorInfo.Param) : null);
		if (configDataBattleAssistInfo != null)
		{
			m_image.sprite = AssetUtility.GetSprite(configDataBattleAssistInfo.Icon);
			UpdateState(p2);
		}
	}

	public void UpdateState(int p1)
	{
		List<int> selectRestrictIds = XuanYuanSwordTowerClimbData.Instance.SelectRestrictIds;
		if (selectRestrictIds != null && selectRestrictIds.Contains(m_assistId))
		{
			m_stateCtrl.SetToUIStateExtra((m_assistId == p1) ? "TipAndSelected" : "Tip", p2: true, p3: false);
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra((m_assistId == p1) ? "Selected" : "Normal", p2: true, p3: false);
		}
	}

	private void OnBtnClick()
	{
		if (m_eventOnClick != null)
		{
			m_eventOnClick(this);
		}
	}
}
