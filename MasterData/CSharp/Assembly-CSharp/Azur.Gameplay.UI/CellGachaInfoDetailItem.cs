namespace Azur.Gameplay.UI;

public class CellGachaInfoDetailItem : UIModule
{
	private const string TXT_DETAIL = "txt_detail";

	private LTextMeshProUGUIBinderWrap<string> m_txtDetail;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtDetail = new LTextMeshProUGUIBinderWrap<string>("txt_detail", bind);
	}

	public override void Created()
	{
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public void SetData(string content)
	{
		m_txtDetail.Value = content;
	}
}
