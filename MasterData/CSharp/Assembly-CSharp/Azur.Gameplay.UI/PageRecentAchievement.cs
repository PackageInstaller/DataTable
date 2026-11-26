namespace Azur.Gameplay.UI;

[CSPage("PageRecentAchievement")]
public class PageRecentAchievement : Page, IUpdateSystem
{
	public override void Created()
	{
	}

	public override void OnClose()
	{
		OnCloseCallback();
	}

	public override void OnOpen()
	{
	}

	public void OnUpdate(float time)
	{
	}
}
