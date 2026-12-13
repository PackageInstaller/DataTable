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

	public void SetData(int _1, int _1)
	{
		m_areaId = _1;
		m_muralRegionId = _1;
	}

	public void SetSelect(bool _1)
	{
		if (gameObject.activeSelf)
		{
			m_mainUIState.SetToUIStateExtra(_1 ? "SelectedImage" : "Unselected", true, false);
		}
	}
}
