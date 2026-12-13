using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BannerExplainPanelCtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Desc", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_desc;

	public void ShowDesc(string _1, string _1)
	{
		m_panelState.SetToUIStateExtra("Show");
		m_nameText.text = _1;
		m_desc.text = _1;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		PointDescComponent pointDescComponent = GameObjectUtility.AddControllerToGameObject<PointDescComponent>(gameObject);
		pointDescComponent.SetGameObject(gameObject, _1: true, null, m_panelState.gameObject);
		pointDescComponent.EventOnClose += () =>
		{
			gameObject.SetActiveSafely(_1: false);
		};
	}
}
