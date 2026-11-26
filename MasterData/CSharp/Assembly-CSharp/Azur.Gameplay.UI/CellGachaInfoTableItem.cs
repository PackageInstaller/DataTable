using Azur.Gameplay.PlayerModule;

namespace Azur.Gameplay.UI;

public class CellGachaInfoTableItem : UIModule
{
	private const string TXT_ROLE1 = "txt_role1";

	private const string TXT_ROLE2 = "txt_role2";

	private const string TXT_ROLE3 = "txt_role3";

	private LTextMeshProUGUIBinderWrap<string> m_txtRole1;

	private LTextMeshProUGUIBinderWrap<string> m_txtRole2;

	private LTextMeshProUGUIBinderWrap<string> m_txtRole3;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtRole1 = new LTextMeshProUGUIBinderWrap<string>("txt_role1", bind);
		m_txtRole2 = new LTextMeshProUGUIBinderWrap<string>("txt_role2", bind);
		m_txtRole3 = new LTextMeshProUGUIBinderWrap<string>("txt_role3", bind);
	}

	public override void Created()
	{
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public void SetData(ProbDetailObject role1, ProbDetailObject role2, ProbDetailObject role3)
	{
		m_txtRole1.Value = role1?.name;
		m_txtRole2.Value = role2?.name;
		m_txtRole3.Value = role3?.name;
		if (role1 != null && role1.is_up)
		{
			m_txtRole1.Value += "(UP)";
		}
		if (role2 != null && role2.is_up)
		{
			m_txtRole2.Value += "(UP)";
		}
		if (role3 != null && role3.is_up)
		{
			m_txtRole3.Value += "(UP)";
		}
	}
}
