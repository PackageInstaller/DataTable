using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Azur.Gameplay.UI;

public abstract class Page : UIEntity, IInitSystem<PageConfig>, IUISystem, IBevSystem
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGenerate_003Ed__107 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public Page _003C_003E4__this;

		public bool isSync;

		public string path;

		public Transform root;

		public bool defaultActive;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<GameObject>.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			Page page = _003C_003E4__this;
			bool result;
			try
			{
				UniTask.Awaiter awaiter;
				switch (num)
				{
				default:
					if (!page.gameObject)
					{
						page.loader = page.AddComponent<LoadComponent>();
						if (isSync)
						{
							if (page.name != "pageCommonCutIn")
							{
								awaiter = UIManager.WaitForCutin().GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = awaiter;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_00e2;
							}
							goto IL_00ea;
						}
						awaiter = page.loader.Preload(path, AssetLoadPriority.GetPriority("UI_Page_NonConfig")).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_018f;
					}
					page.ReCreated();
					if (!page.gameObject.activeInHierarchy)
					{
						BlurBackgroundFeatureStack.ClearRenderTexturByInstanceId(page.gameObject.GetInstanceID());
					}
					result = true;
					goto end_IL_000e;
				case 0:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e2;
				case 1:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018f;
				case 2:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0202;
				case 3:
					try
					{
						UniTask<GameObject>.Awaiter awaiter2;
						if (num == 3)
						{
							awaiter2 = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0296;
						}
						if (UIManager.isAsyncInstantiate)
						{
							awaiter2 = page.loader.LoadInstantiateAsync(path, root, defaultActive, AssetLoadPriority.GetPriority("UI_Page_NonConfig"), bSetScaleZero: true, isUI: true).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_0296;
						}
						page.gameObject = page.loader.Load(path, root);
						goto end_IL_020a;
						IL_0296:
						GameObject result2 = awaiter2.GetResult();
						page.gameObject = result2;
						end_IL_020a:;
					}
					catch (Exception ex)
					{
						MJLog.LogException(ex);
						result = false;
						goto end_IL_000e;
					}
					goto IL_02d6;
				case 4:
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03b1;
					}
					IL_00e2:
					awaiter.GetResult();
					goto IL_00ea;
					IL_02d6:
					if ((bool)page.gameObject)
					{
						page.blurBackground = page.gameObject.GetComponent<LBlurBackground>();
						if ((bool)page.blurBackground)
						{
							page.isBlurBackgroundEnabled = page.blurBackground.enabled;
						}
						page.rectTransform = page.gameObject.GetComponent<RectTransform>();
						page.rectTransform.localScale = new Vector3(0f, 1f, 1f);
					}
					if (isSync)
					{
						break;
					}
					awaiter = UniTask.DelayFrame(1).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_03b1;
					IL_00ea:
					try
					{
						page.gameObject = page.loader.Load(path, root, defaultActive);
					}
					catch (Exception ex2)
					{
						MJLog.LogException(ex2);
						result = false;
						goto end_IL_000e;
					}
					goto IL_02d6;
					IL_018f:
					awaiter.GetResult();
					if (page.name != "pageCommonCutIn")
					{
						awaiter = UIManager.WaitForCutin().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0202;
					}
					goto case 3;
					IL_03b1:
					awaiter.GetResult();
					break;
					IL_0202:
					awaiter.GetResult();
					goto case 3;
				}
				bool flag = page.gameObject;
				if (flag)
				{
					try
					{
						page.gameObject.name = page.config.name;
						page.canvas = page.gameObject.GetOrAddComponent<Canvas>();
						page.canvas.overrideSorting = true;
						page.raycaster = page.gameObject.GetOrAddComponent<GraphicRaycaster>();
						page.transition = page.AddComponent<TransitionComponent, GameObject>(page.gameObject);
						page.bind = page.AddComponent<BindDataComponent, GameObject>(page.gameObject);
						page.BindGamepadComponent();
						page.BindComponent();
						page.Created();
					}
					catch (Exception ex3)
					{
						MJLog.LogException(ex3);
						result = false;
						goto end_IL_000e;
					}
				}
				result = flag;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	internal int m_iOpenRequestVersion;

	public bool IsImmediatelyDestroyUIOptions;

	public EInputMapType overrideInputMap;

	public string name => config.name;

	public EUIStatus status { get; set; }

	public bool bOpen { get; set; }

	public bool bShow { get; set; }

	internal virtual bool bShowMouse => true;

	public PageConfig config { get; set; }

	public bool needCutback { get; set; }

	public UIOptions options { get; protected set; }

	public UIOptions closeOptions { get; protected set; }

	public Action csCloseCallback { get; set; }

	public GameObject gameObject { get; protected set; }

	public Canvas canvas { get; protected set; }

	public GraphicRaycaster raycaster { get; protected set; }

	public virtual Transform topBarRoot => gameObject.transform;

	public BindDataComponent bind { get; protected set; }

	public TransitionComponent transition { get; protected set; }

	public LoadComponent loader { get; protected set; }

	public AspectComponent aspect { get; protected set; }

	public LBlurBackground blurBackground { get; protected set; }

	public bool isBlurBackgroundEnabled { get; protected set; }

	public RectTransform rectTransform { get; protected set; }

	public UIInputActionBinding inputActionBinding { get; protected set; }

	public UINavigationBinding navigationBinding { get; protected set; }

	public bool isShowed
	{
		get
		{
			if (status != EUIStatus.PreOpen && status != EUIStatus.Opened)
			{
				return status == EUIStatus.Showed;
			}
			return true;
		}
	}

	public bool isHidden
	{
		get
		{
			if (status != EUIStatus.Hide && status != EUIStatus.Closed)
			{
				return status == EUIStatus.None;
			}
			return true;
		}
	}

	public bool isOnTop => UIManager.GetGroup(EUIGroup.Stack).IsPageOnTop(this);

	public bool lastIsOnTop => UIManager.GetGroup(EUIGroup.Stack).IsPageOnTop(this, isLastState: true);

	public int pageTopIndex => UIManager.GetGroup(EUIGroup.Stack).GetPageTopIndex(this);

	public int topLv => UIManager.GetGroup(EUIGroup.Stack).GetPageTopLv(this);

	public int lastTopLv => UIManager.GetGroup(EUIGroup.Stack).GetPageTopLv(this, isLastState: true);

	public virtual void Initialize(PageConfig config)
	{
		this.config = config;
	}

	public virtual void SetOptions(UIOptions options)
	{
		this.options = options;
	}

	public virtual void SetCloseOptions(UIOptions options)
	{
		closeOptions = options;
	}

	public virtual void RefreshPagePanel()
	{
	}

	[AsyncStateMachine(typeof(_003CGenerate_003Ed__107))]
	public UniTask<bool> Generate(string path, Transform root, bool isSync, bool defaultActive)
	{
		_003CGenerate_003Ed__107 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.path = path;
		stateMachine.root = root;
		stateMachine.isSync = isSync;
		stateMachine.defaultActive = defaultActive;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public abstract void Created();

	public virtual void ReCreated()
	{
	}

	private void BindGamepadComponent()
	{
		navigationBinding = bind.GetComponent<UINavigationBinding>("UINavigationBinding");
		inputActionBinding = bind.GetComponent<UIInputActionBinding>("UIInputActionBinding");
		GamepadBindingHostPageLifecycle.ApplyPageGamepadBindings(this);
	}

	private void UnbindGamepadComponent()
	{
		navigationBinding = null;
		inputActionBinding = null;
	}

	public virtual bool GamepadEsc()
	{
		if (!InputManager.IsEnableGamePad || inputActionBinding == null)
		{
			return false;
		}
		string pageName = (inputActionBinding.m_IsPage ? name : inputActionBinding.m_SpecifiedHostPageName);
		return UIPageAreaStateMachine.instance.OnPageEsc(pageName);
	}

	public virtual bool HasBanDefaultESC()
	{
		if (!InputManager.IsEnableGamePad)
		{
			return false;
		}
		return UIPageAreaStateMachine.instance.HasBanDefaultESC(name);
	}

	public virtual void BindComponent()
	{
	}

	public virtual void UnBindComponent()
	{
	}

	public virtual void PlayTransition(EUITransitionType type)
	{
	}

	public void PlayAnimation(string animationName)
	{
		bind.uiBinding.PlayAnimation(animationName);
	}

	public void StopAnimation(string animationName)
	{
		bind.uiBinding.StopAnimation(animationName);
	}

	public virtual void OnPreOpen()
	{
	}

	public virtual void OnOpen()
	{
	}

	public virtual void OnShow()
	{
		needCutback = false;
	}

	public virtual void OnHide()
	{
	}

	public virtual void OnClose()
	{
		OnCloseCallback();
	}

	public virtual void OnTopChange()
	{
	}

	public void OnCloseCallback()
	{
		try
		{
			csCloseCallback?.Invoke();
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.ToString(), ELogModule.UIMgr);
		}
		csCloseCallback = null;
	}

	public void SetCSharpCloseCallback(Action callback)
	{
		csCloseCallback = callback;
	}

	public virtual bool CheckCanFindTargetCellItem(int guideSerializeId, int guideParam)
	{
		return true;
	}

	public virtual GameObject FindTargetCellItem(int guideSerializeId, int guideParam)
	{
		return null;
	}

	public override void Destroy()
	{
		try
		{
			base.Destroy();
			UnbindGamepadComponent();
			UnBindComponent();
			status = EUIStatus.None;
			if (!IsImmediatelyDestroyUIOptions && options != null)
			{
				if (options.objIndex != 0)
				{
					ClassManager.Free(options);
				}
				options = null;
			}
			if (closeOptions != null)
			{
				if (closeOptions.objIndex != 0)
				{
					ClassManager.Free(closeOptions);
				}
				closeOptions = null;
			}
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.ToString(), ELogModule.UIMgr);
		}
		finally
		{
			status = EUIStatus.None;
			if ((bool)gameObject)
			{
				BlurBackgroundFeatureStack.ClearRenderTexturByInstanceId(gameObject.GetInstanceID());
				BoundGameObject.Destroy(gameObject, byUIBind: true);
			}
			gameObject = null;
			canvas = null;
			raycaster = null;
		}
	}
}
