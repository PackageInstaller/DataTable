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

	public void UpdateView(int _1, int _1, Action<XuanYuanSelectRestrictItemUIController> _1)
	{
		m_eventOnClick = _1;
		m_assistId = _1;
		ConfigDataClimbTowerLimitatorInfo configDataClimbTowerLimitatorInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerLimitatorInfo(m_assistId);
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ((configDataClimbTowerLimitatorInfo != null) ? ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(configDataClimbTowerLimitatorInfo.Param) : null);
		if (configDataBattleAssistInfo != null)
		{
			m_image.sprite = AssetUtility.GetSprite(configDataBattleAssistInfo.Icon);
			UpdateState(_1);
		}
	}

	public void UpdateState(int _1)
	{
		List<int> selectRestrictIds = XuanYuanSwordTowerClimbData.Instance.SelectRestrictIds;
		if (selectRestrictIds != null && selectRestrictIds.Contains(m_assistId))
		{
			m_stateCtrl.SetToUIStateExtra((m_assistId == _1) ? "TipAndSelected" : "Tip", true, false);
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra((m_assistId == _1) ? "Selected" : "Normal", true, false);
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
