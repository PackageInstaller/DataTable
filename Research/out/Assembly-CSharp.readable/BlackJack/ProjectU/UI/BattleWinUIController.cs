using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleWinUIController : BattleResultProcessUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./ShowEndButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnBtn;

	private bool m_isClosing;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_returnBtn.onClick.AddListener(OnReturnBtnClicked);
		gameObject.SetActive(value: false);
	}

	protected override void OnStartProcess()
	{
		gameObject.SetActive(value: true);
		m_mainStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, OnShowStateEnd);
		AudioPlayUtility.PlayBackGroundMusic("BGM_Combat_Victory_0");
	}

	private void OnReturnBtnClicked()
	{
		m_isClosing = true;
		End();
		gameObject.SetActive(value: false);
	}

	private void OnShowStateEnd(bool p1)
	{
		StartClose();
	}

	private void StartClose()
	{
		if (!m_isClosing)
		{
			m_isClosing = true;
			m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
			{
				End();
			});
		}
	}
}
