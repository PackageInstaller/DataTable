using Assets.Scripts.Gameplay;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;

namespace Lens.Gameplay.UI;

[CSPage("PagePopperPartyPreStart")]
public class PagePopperPartyPreStart : Page, IEscSystem, IUISystem, ITopBarRefreshable
{
	public override void BindComponent()
	{
		base.BindComponent();
	}

	public override void Created()
	{
	}

	public void OnEsc()
	{
		(options as PagePopperPartyPreStartInfo).CloseCall();
	}

	public void OnRefreshTopBar()
	{
	}

	public void OnPopperPartyClickEsc(EPopperPartyEvent id, VarList varList)
	{
	}
}
