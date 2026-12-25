using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BaoQingTianClueNodeTabUIController : UIControllerBase
{
	private int m_caseId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	private bool IsUnlock
	{
		get
		{
			ConfigDataBaoQingTianCaseInfo configDataBaoQingTianCaseInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianCaseInfo(m_caseId);
			if (configDataBaoQingTianCaseInfo == null)
			{
				return false;
			}
			int p;
			return GameStaticVar.gamePlayer._0024cQD(configDataBaoQingTianCaseInfo.UnlockCond, out p);
		}
	}

	private event Action<int> EventOnButtonClick;

	public void InitItem(int p1, Action<int> p2)
	{
		m_caseId = p1;
		EventOnButtonClick = null;
		EventOnButtonClick += p2;
		m_button.onClick.RemoveAllListeners();
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void UpdateItem(int p1)
	{
		m_mainStateCtrl.SetToUIStateExtra((p1 == m_caseId) ? "Selected" : "Unselected");
		gameObject.SetActiveSafely(IsUnlock);
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_caseId);
		}
	}
}
