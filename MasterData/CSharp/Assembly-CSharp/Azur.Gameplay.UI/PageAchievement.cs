using Lens.Framework.UI;

namespace Azur.Gameplay.UI;

[CSPage("pageAchievement")]
public class PageAchievement : Page, IUpdateSystem
{
	private LButton btnRecentAch;

	private TableComponent<CellAchieveGroup> m_AchieveGroupList;

	public override void Created()
	{
		btnRecentAch = bind.GetComponent<LButton>("btnRecentAch");
		btnRecentAch.onClick.AddListener(OnClick_btnRecentAch);
		m_AchieveGroupList = AddComponent<TableComponent<CellAchieveGroup>>();
	}

	public override void OnClose()
	{
		m_AchieveGroupList.Clear();
		m_AchieveGroupList = null;
		OnCloseCallback();
	}

	public override void OnOpen()
	{
	}

	public void OnUpdate(float time)
	{
	}

	public void OnClick_btnRecentAch()
	{
		UIManager.Open("PageRecentAchievement");
	}

	private void OnList_AddCell()
	{
	}
}
