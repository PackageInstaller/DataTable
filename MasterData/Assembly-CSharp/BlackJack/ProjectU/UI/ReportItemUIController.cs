using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ReportItemUIController : UIControllerBase
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	private ToggleEx m_toggle;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text;

	public bool ToggleIsOn { get; private set; }

	public int ItemId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_toggle.onValueChanged.AddListener((bool p1) =>
		{
			ToggleIsOn = p1;
		});
	}

	public void UpdateView(ConfigDataReportItemInfo p1)
	{
		gameObject.SetActiveSafely(p2: true);
		ItemId = p1.ID;
		m_text.text = p1.Desc;
		m_toggle.isOn = false;
		ToggleIsOn = false;
	}
}
