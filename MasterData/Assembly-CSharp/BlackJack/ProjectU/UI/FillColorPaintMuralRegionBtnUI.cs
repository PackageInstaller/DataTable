using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class FillColorPaintMuralRegionBtnUI : UIControllerBase
{
	public CommonUIStateController m_mainUIState;

	public ButtonEx m_btn;

	public int m_muralRegionId;

	public int m_areaId;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainUIState = GetComponent<CommonUIStateController>();
		m_btn = GetComponent<ButtonEx>();
	}

	public void SetData(int p1, int p2)
	{
		m_areaId = p1;
		m_muralRegionId = p2;
	}

	public void SetSelect(bool p1)
	{
		if (gameObject.activeSelf)
		{
			m_mainUIState.SetToUIStateExtra(p1 ? "SelectedImage" : "Unselected", p2: true, p3: false);
		}
	}
}
