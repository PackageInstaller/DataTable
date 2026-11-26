using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

[CSPage("pageTaskSubmit")]
public class PageTaskSubmit : Page, IEscSystem, IUISystem
{
	public const string NAME = "pageTaskSubmit";

	private ModuleTaskSubmit m_ModuleTaskSubmit;

	public PageTaskSubmitReference mono { get; private set; }

	private PageTaskSubmitOptions openOptions => options as PageTaskSubmitOptions;

	public override void Created()
	{
	}

	public override void OnPreOpen()
	{
		SetupBind();
	}

	private void SetupBind()
	{
		mono = gameObject.GetComponent<PageTaskSubmitReference>();
		m_ModuleTaskSubmit = AddModule<ModuleTaskSubmit, GameObject>(this, mono.moduleTaskSubmit);
		m_ModuleTaskSubmit.InitModule(openOptions);
		BindButton(mono.closeButton, OnCloseClick);
	}

	public override void OnClose()
	{
		mono.closeButton.onClick.RemoveListener(OnCloseClick);
		m_ModuleTaskSubmit.gameObject.SetActive(value: false);
		m_ModuleTaskSubmit.UnregisterListener();
		UIEntityRegistry.RunBevSystem(m_ModuleTaskSubmit, EUIStatus.Hide);
		UIEntityRegistry.RunBevSystem(m_ModuleTaskSubmit, EUIStatus.Closed);
		OnCloseCallback();
	}

	private void OnCloseClick()
	{
		UIManager.Close("pageTaskSubmit");
	}

	private static void BindButton(LButton button, UnityAction action)
	{
		button.onClick.RemoveListener(action);
		button.onClick.AddListener(action);
	}

	public void OnEsc()
	{
		if (InputManager.IsEnableGamePad && UIPageAreaStateMachine.instance.CurrentState is PageAreaState { pageName: "pageTaskSubmit" } pageAreaState && pageAreaState.areaName != m_ModuleTaskSubmit.curMainArea)
		{
			UIPageAreaStateMachine.instance.Pop();
		}
		else
		{
			UIManager.Close("pageTaskSubmit");
		}
	}
}
