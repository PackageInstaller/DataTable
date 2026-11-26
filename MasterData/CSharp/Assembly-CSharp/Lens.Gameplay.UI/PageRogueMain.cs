using Azur.Gameplay;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

[CSPage("pageRogueMain")]
public class PageRogueMain : Page
{
	protected class Const
	{
	}

	public override void Created()
	{
	}

	public override void OnPreOpen()
	{
		RefreshPage();
	}

	public override void OnClose()
	{
		OnCloseCallback();
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		if (bind != null)
		{
			RefreshPage();
		}
	}

	private void RefreshPage()
	{
	}

	private void OnClick_Close()
	{
		UIManager.Close(name);
	}
}
