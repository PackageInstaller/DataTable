using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.UI;

public class CellEnemySkill : UIModule
{
	private const string TXT_TITLE = "Txt_Title";

	private const string TXT_CONTENT = "Txt_Content";

	private LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	private LTextMeshProUGUIBinderWrap<string> m_txtContent;

	public override void Created()
	{
	}

	public void Init(CellEnemySkillData data)
	{
		RefreshView(data.Name, data.Description);
	}

	private void RefreshView(LangString title, LangString content)
	{
		if (title != null)
		{
			SetTitle(title);
		}
		if (content != null)
		{
			SetContent(content);
		}
	}

	private void SetTitle(LangString title)
	{
		bind.SetLangString("Txt_Title", title);
	}

	private void SetContent(LangString content)
	{
		bind.SetLangString("Txt_Content", content);
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("Txt_Title", bind);
		m_txtContent = new LTextMeshProUGUIBinderWrap<string>("Txt_Content", bind);
	}
}
