using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class cellLibraryTag : UIModule
{
	protected const string TXT_TAG = "txt_tag";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTag;

	private int m_tagId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTag = new LTextMeshProUGUIBinderWrap<string>("txt_tag", bind);
	}

	public override void Created()
	{
	}

	public void SetData(int tagId)
	{
		m_tagId = tagId;
		RefreshTag();
	}

	private void RefreshTag()
	{
		TDLibraryCategory data = TDBaseTable<TDLibraryCategoryTable, TDLibraryCategory, int>.GetData(m_tagId);
		if (!(data == null))
		{
			bind.SetString("txt_tag", data.name?.value ?? string.Empty);
		}
	}
}
