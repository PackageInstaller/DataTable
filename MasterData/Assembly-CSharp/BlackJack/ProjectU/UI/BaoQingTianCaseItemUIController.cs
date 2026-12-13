using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BaoQingTianCaseItemUIController : UIControllerBase
{
	private int m_caseId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redMaskObj;

	private bool IsUnlock
	{
		get
		{
			ConfigDataBaoQingTianCaseInfo configDataBaoQingTianCaseInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianCaseInfo(m_caseId);
			if (configDataBaoQingTianCaseInfo == null)
			{
				return false;
			}
			if (GameStaticVar.gamePlayer._0024aPD(configDataBaoQingTianCaseInfo.UnlockCond, out var ))
			{
				return true;
			}
			if (configDataBaoQingTianCaseInfo.DescriptConfs.Count > 0)
			{
				foreach (ConfigDataBaoQingTianCaseDescriptInfo descriptConf in configDataBaoQingTianCaseInfo.DescriptConfs)
				{
					if (GameStaticVar.gamePlayer._0024aPD(descriptConf.UnlockCond, out ))
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	private event Action<int> EventOnButtonClick;

	public void InitItem(int _1, Action<int> _1)
	{
		m_caseId = _1;
		m_button.OnClick.RemoveListener(OnButtonClick);
		m_button.OnClick.AddListener(OnButtonClick);
		EventOnButtonClick = null;
		EventOnButtonClick += _1;
	}

	private void UpdateRedMask()
	{
		List<int> caseDescReadList = BaoQTUtilty.GetCaseDescReadList(m_caseId);
		m_redMaskObj.SetActiveSafely(BaoQTUtilty.GetCaseDesList(m_caseId).Count != caseDescReadList.Count);
	}

	public void UpdateItem(int _1)
	{
		m_stateCtrl.SetToUIStateExtra((_1 == m_caseId) ? "Selected" : "Gray");
		gameObject.SetActiveSafely(IsUnlock);
		UpdateRedMask();
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_caseId);
		}
	}
}
