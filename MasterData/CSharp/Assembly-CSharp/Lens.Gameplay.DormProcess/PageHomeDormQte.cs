using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.DormProcess;

[CSPage("PageHomeDormQte")]
public class PageHomeDormQte : Page, IEscSystem, IUISystem
{
	public RectTransform board { get; private set; }

	private void InitBind()
	{
		board = bind.GetComponent<RectTransform>("board");
	}

	private void DisposeBind()
	{
		board = null;
	}

	public override void Created()
	{
	}

	public override void OnPreOpen()
	{
		InitBind();
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_Option, OnOption);
	}

	public override void OnClose()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_Option, OnOption);
		DisposeBind();
	}

	private void OnOption(bool isPress)
	{
		if (UIManager.GetPage("PageHomeDormRoleInteraction") is PageHomeDormRoleInteraction pageHomeDormRoleInteraction)
		{
			pageHomeDormRoleInteraction.TryHideHud();
		}
	}

	public void OnEsc()
	{
		if (UIManager.GetPage("PageHomeDormRoleInteraction") is PageHomeDormRoleInteraction pageHomeDormRoleInteraction)
		{
			pageHomeDormRoleInteraction.TryShowHud();
		}
	}
}
