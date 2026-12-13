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
			int ;
			return GameStaticVar.gamePlayer._0024kkD(configDataBaoQingTianCaseInfo.UnlockCond, out );
		}
	}

	private event Action<int> EventOnButtonClick;

	public void InitItem(int _1, Action<int> _1)
	{
		m_caseId = _1;
		EventOnButtonClick = null;
		EventOnButtonClick += _1;
		m_button.onClick.RemoveAllListeners();
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void UpdateItem(int _1)
	{
		m_mainStateCtrl.SetToUIStateExtra((_1 == m_caseId) ? "Selected" : "Unselected");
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
