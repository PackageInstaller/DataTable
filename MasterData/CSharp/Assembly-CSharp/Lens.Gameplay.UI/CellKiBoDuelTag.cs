using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellKiBoDuelTag : UIModule
{
	protected const string TAG_NAME_TEXT = "tagNameText";

	protected const string TAG_ICON = "tagIcon";

	protected const string TAG_DESC_TEXT = "tagDescText";

	protected LTextMeshProUGUIBinderWrap<string> m_tagNameText;

	protected LImageBinderWrap<string> m_tagIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_tagDescText;

	public override void Created()
	{
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_tagNameText = new LTextMeshProUGUIBinderWrap<string>("tagNameText", bind);
		m_tagIcon = new LImageBinderWrap<string>("tagIcon", bind);
		if (bind.HasBinder("tagDescText"))
		{
			m_tagDescText = new LTextMeshProUGUIBinderWrap<string>("tagDescText", bind);
		}
	}

	public void SetTagId(int tagId)
	{
		TDKiboDuelTag data = TDBaseTable<TDKiboDuelTagTable, TDKiboDuelTag, int>.GetData(tagId);
		if (!(data == null))
		{
			m_tagNameText.Value = data.tagName.value;
			string[] tagIcon = data.tagIcon;
			m_tagIcon.Value = ((tagIcon != null && tagIcon.Length != 0) ? tagIcon[0] : string.Empty);
			if (bind.HasBinder("tagDescText"))
			{
				m_tagDescText.Value = data.tagDesc.value;
			}
		}
	}
}
