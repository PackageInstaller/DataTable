using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XYSTreasureDescUIController : UIControllerBase
{
	[AutoBind("./Detail/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Detail/QaulityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./Detail/TextScrollView/Viewport/Content/DetailText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_desText;

	[AutoBind("./Detail/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_storyText;

	[AutoBind("./ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateController;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backButton.onClick.AddListener(() =>
		{
			m_uiStateController.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
			{
				this.SetActiveSafely(p2: false);
			});
		});
	}

	public void UpdateView(XYSTreasureItem p1)
	{
		m_iconImage.sprite = p1.TreasureIconImage;
		m_qualityImage.sprite = p1.TreasureQualityImage;
		m_desText.text = p1.TreasureDes;
		m_nameText.text = p1.TreasureName;
		m_storyText.text = p1.TreasureStory;
		m_uiStateController.SetToUIStateExtra("Show");
	}
}
