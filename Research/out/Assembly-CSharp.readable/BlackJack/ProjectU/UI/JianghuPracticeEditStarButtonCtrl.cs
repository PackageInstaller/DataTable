using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeEditStarButtonCtrl : UIControllerBase
{
	private JianghuPracticeStarButtonAddPropCtrl m_propCtrl;

	private JianghuPracticeDataModel m_model;

	private CliqueChallengeCliqueType m_cliqueType;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_state;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button;

	[AutoBind("./PropPanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_propPanel;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_propCtrl = GameObjectUtility.AddControllerToGameObject<JianghuPracticeStarButtonAddPropCtrl>(m_propPanel);
		m_button.onClick.AddListener(() =>
		{
			m_state.SetToUIStateExtra("OnClick");
			m_propCtrl.RefreshPanel(m_model, m_cliqueType);
		});
	}

	public void InitView(JianghuPracticeDataModel p1, CliqueChallengeCliqueType p2)
	{
		m_model = p1;
		m_state.SetToUIStateExtra("Normal");
		m_cliqueType = p2;
	}

	public void ResetPanelState()
	{
		m_state.SetToUIStateExtra("Normal");
	}
}
