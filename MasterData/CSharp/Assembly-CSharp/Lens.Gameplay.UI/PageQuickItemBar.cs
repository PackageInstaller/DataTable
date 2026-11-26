using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("PageQuickItemBar")]
public class PageQuickItemBar : Page
{
	public ModuleQuickItemBar moduleQuickItemBar { get; private set; }

	private void InitBindComponents()
	{
		moduleQuickItemBar = AddModuleMulti<ModuleQuickItemBar, GameObject>(this, bind.GetComponent<UIBinding>("moduleQuickItemBar").gameObject);
	}

	private void DisposeBindComponents()
	{
		RemoveModuleMulti<ModuleQuickItemBar>(moduleQuickItemBar.gameObject);
		moduleQuickItemBar = null;
	}

	public override void Created()
	{
		InitBindComponents();
	}

	public override void OnPreOpen()
	{
	}

	public override void OnClose()
	{
		DisposeBindComponents();
	}

	public override void OnShow()
	{
		ShowSelf();
	}

	public override void OnHide()
	{
		HideSelf();
	}

	private void ShowSelf()
	{
		moduleQuickItemBar.ShowSelf();
	}

	private void HideSelf()
	{
		moduleQuickItemBar.HideSelf();
	}
}
