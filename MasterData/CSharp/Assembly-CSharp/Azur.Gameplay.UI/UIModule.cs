using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

public abstract class UIModule : UIEntity, IInitSystem<GameObject>, IUISystem, IInitSystem<GameObject, UIModuleOptions>, IBevSystem
{
	public GameObject gameObject { get; protected set; }

	public BindDataComponent bind { get; protected set; }

	public UIBinding uiBinding => bind?.uiBinding;

	public TransitionComponent transition { get; protected set; }

	public UIModuleOptions options { get; protected set; }

	public UIInputActionBinding inputActionBinding { get; protected set; }

	public UINavigationBinding navigationBinding { get; protected set; }

	public EUIStatus status { get; set; }

	public bool bOpen { get; set; }

	public bool bShow { get; set; }

	public virtual void Initialize(GameObject p1, UIModuleOptions options)
	{
		gameObject = p1;
		this.options = options;
		bind = AddComponent<BindDataComponent, GameObject>(p1);
		if (gameObject.GetComponent<LBlendDefinition>() != null)
		{
			transition = AddComponent<TransitionComponent, GameObject>(p1);
		}
		BindGamepadComponent();
		BindComponent();
		Created();
		RunInitialBev();
	}

	public virtual void Initialize(GameObject p1)
	{
		gameObject = p1;
		bind = AddComponent<BindDataComponent, GameObject>(p1);
		if (gameObject.GetComponent<LBlendDefinition>() != null)
		{
			transition = AddComponent<TransitionComponent, GameObject>(p1);
		}
		BindGamepadComponent();
		BindComponent();
		Created();
		RunInitialBev();
	}

	private void RunInitialBev()
	{
		if (parent != null && parent is IBevSystem bevSystem)
		{
			switch (bevSystem.status)
			{
			case EUIStatus.Opened:
				UIEntityRegistry.RunBevSystem(this, EUIStatus.Opened);
				break;
			case EUIStatus.Showed:
				UIEntityRegistry.RunBevSystem(this, EUIStatus.Opened);
				UIEntityRegistry.RunBevSystem(this, EUIStatus.Showed);
				break;
			case EUIStatus.Hide:
				UIEntityRegistry.RunBevSystem(this, EUIStatus.Opened);
				UIEntityRegistry.RunBevSystem(this, EUIStatus.Showed);
				UIEntityRegistry.RunBevSystem(this, EUIStatus.Hide);
				break;
			case EUIStatus.Closed:
				break;
			}
		}
	}

	public virtual void SetOptions(UIModuleOptions options)
	{
		if (this.options != null && this.options.takenByModule && this.options.objIndex != 0 && this.options != options)
		{
			ClassManager.Free(this.options);
		}
		this.options = options;
		if (options != null)
		{
			options.takenByModule = true;
		}
	}

	public void BindGamepadComponent()
	{
		string parentPageName = GetParentPageName();
		if (!navigationBinding)
		{
			navigationBinding = bind.GetComponent<UINavigationBinding>("UINavigationBinding");
		}
		if (!inputActionBinding)
		{
			inputActionBinding = bind.GetComponent<UIInputActionBinding>("UIInputActionBinding");
		}
		GamepadBindingHostPageLifecycle.ApplyModuleGamepadBindings(this, parentPageName);
	}

	public void ReBindGamepadComponent(string specificPageName = null)
	{
		string ownerPageName = (string.IsNullOrEmpty(specificPageName) ? GetParentPageName() : specificPageName);
		if (!navigationBinding)
		{
			navigationBinding = bind.GetComponent<UINavigationBinding>("UINavigationBinding");
		}
		if ((bool)navigationBinding)
		{
			navigationBinding.OnModuleDestroyed();
		}
		if (!inputActionBinding)
		{
			inputActionBinding = bind.GetComponent<UIInputActionBinding>("UIInputActionBinding");
		}
		if ((bool)inputActionBinding)
		{
			inputActionBinding.OnModuleDestroyed();
		}
		GamepadBindingHostPageLifecycle.ApplyModuleGamepadBindings(this, ownerPageName);
	}

	private void UnbindGamepadComponent()
	{
		navigationBinding?.OnModuleDestroyed();
		inputActionBinding?.OnModuleDestroyed();
		navigationBinding = null;
		inputActionBinding = null;
	}

	protected Page GetParentPage()
	{
		IUIEntity iUIEntity = parent;
		while (!(iUIEntity is Page) && iUIEntity != null)
		{
			iUIEntity = iUIEntity.parent;
		}
		return iUIEntity as Page;
	}

	protected string GetParentPageName()
	{
		string result = "";
		Page parentPage = GetParentPage();
		if (parentPage != null)
		{
			result = parentPage.name;
		}
		return result;
	}

	public virtual void BindComponent()
	{
	}

	public virtual void UnBindComponent()
	{
	}

	public abstract void Created();

	public virtual void OnPreOpen()
	{
	}

	public virtual void OnOpen()
	{
	}

	public virtual void OnShow()
	{
	}

	public virtual void OnHide()
	{
	}

	public virtual void OnClose()
	{
	}

	public void OnTopChange()
	{
	}

	public override void Destroy()
	{
		base.Destroy();
		UnbindGamepadComponent();
		UnBindComponent();
		BoundGameObject.UnbindByUIBinding(gameObject);
		if (options != null)
		{
			if (options.objIndex != 0)
			{
				ClassManager.Free(options);
			}
			options = null;
		}
		gameObject = null;
	}

	public async UniTask SetActive(bool isActive, bool isTransition = true)
	{
		if (transition == null || !isTransition)
		{
			gameObject.ActiveTrans(isActive);
		}
		else if (isActive)
		{
			gameObject.ActiveTrans(isActive);
			await transition.PlayTransition(EUITransitionType.Show);
		}
		else
		{
			await transition.PlayTransition(EUITransitionType.Hide);
			gameObject.ActiveTrans(isActive);
		}
	}

	public void PlayAnimation(string animationName)
	{
		uiBinding.PlayAnimation(animationName);
	}

	public void StopAnimation(string animationName)
	{
		uiBinding.StopAnimation(animationName);
	}

	public bool SourcePageBlockJump()
	{
		return (GetParentPage() as IBlockJump)?.IsBlockJump ?? false;
	}
}
