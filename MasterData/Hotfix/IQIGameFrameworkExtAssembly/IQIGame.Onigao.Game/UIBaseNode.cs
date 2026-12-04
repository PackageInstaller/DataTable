using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using IQIGame.Onigao.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.Game;

public abstract class UIBaseNode : IDisposable
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitChildNodeAsync_003Ed__85<T> : IAsyncStateMachine where T : UIBaseNode, new()
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

		public UIBaseNode _003C_003E4__this;

		public string nodeAssetPath;

		public Transform nodeParent;

		public bool showFollowParent;

		private UniTask<T>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIBaseNode uIBaseNode = _003C_003E4__this;
			T result2;
			try
			{
				UniTask<T>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = uIBaseNode.uiChildNodeHelper.InitNodeAsync<T>(nodeAssetPath, nodeParent).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				T result = awaiter.GetResult();
				if (result == null)
				{
					result2 = null;
				}
				else
				{
					result.SetActive(showFollowParent);
					result.showFollowParent = showFollowParent;
					result2 = result;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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

	private UIAssetHelper _uiAssetHelper;

	private UIChildeNodeHelper _uiChildNodeHelper;

	private UIListHelper _uiListHelper;

	private UIBaseNode _rootNode;

	public bool isActive { get; private set; }

	public bool isDisposed { get; protected set; }

	public GameObject gameObject { get; protected set; }

	public RectTransform transform { get; protected set; }

	public bool isUpdate { get; set; }

	public bool isLateUpdate { get; set; }

	protected ObjectBinding csObjBind { get; private set; }

	public UIBaseWindow belongWindow => _rootNode as UIBaseWindow;

	public virtual ResLoader resLoader => belongWindow.resLoader;

	public UIBaseNode parentNode { get; private set; }

	protected virtual IUIGlobalEventController _msgDispatcher { get; set; }

	private UIAssetHelper uiAssetHelper
	{
		get
		{
			if (_uiAssetHelper == null)
			{
				_uiAssetHelper = new UIAssetHelper(resLoader, this);
			}
			return _uiAssetHelper;
		}
	}

	private UIChildeNodeHelper uiChildNodeHelper
	{
		get
		{
			if (_uiChildNodeHelper == null)
			{
				_uiChildNodeHelper = new UIChildeNodeHelper(belongWindow, this);
			}
			return _uiChildNodeHelper;
		}
	}

	private UIListHelper uiListHelper
	{
		get
		{
			if (_uiListHelper == null)
			{
				_uiListHelper = new UIListHelper(belongWindow);
			}
			return _uiListHelper;
		}
	}

	public bool showFollowParent { get; private set; }

	public virtual void Init(GameObject gameObject, UIBaseNode root = null, UIBaseNode parent = null)
	{
		if (_msgDispatcher != null)
		{
			LogGame.LogError("Init is be called");
		}
		_rootNode = root;
		parentNode = parent;
		_msgDispatcher = UIGlobalEventControllerFactory.Create();
		InitDisplay(gameObject);
		BeforeInit();
		OnInit();
		AddUGUIListener();
	}

	protected virtual void InitDisplay(GameObject go)
	{
		gameObject = go;
		transform = go.transform as RectTransform;
		csObjBind = go.GetComponent<ObjectBinding>();
	}

	protected abstract void BeforeInit();

	protected abstract void OnInit();

	public virtual void Dispose()
	{
		if (!isDisposed)
		{
			isDisposed = true;
			if (isActive)
			{
				InnerOnHide();
			}
			if (_uiAssetHelper != null)
			{
				_uiAssetHelper.Dispose();
				_uiAssetHelper = null;
			}
			if (_uiListHelper != null)
			{
				_uiListHelper.Dispose();
				_uiListHelper = null;
			}
			if (_uiChildNodeHelper != null)
			{
				_uiChildNodeHelper.Dispose();
				_uiChildNodeHelper = null;
			}
			if (_msgDispatcher != null)
			{
				UIGlobalEventControllerFactory.Release(_msgDispatcher);
				_msgDispatcher = null;
			}
			else
			{
				LogGame.LogError(GetType().Name + " 销毁出错，从未初始化过。");
			}
			OnDispose();
			OnDisposeEnd();
		}
	}

	protected abstract void OnDispose();

	private void OnDisposeEnd()
	{
		isActive = false;
		if (gameObject != null)
		{
			gameObject.transform.DOKill();
			UnityEngine.Object.Destroy(gameObject);
			gameObject = null;
		}
		transform = null;
		csObjBind = null;
		_rootNode = null;
		parentNode = null;
	}

	protected bool SetActive(bool isActive)
	{
		if (this.isActive != isActive)
		{
			this.isActive = isActive;
			gameObject.SetActive(isActive);
			return true;
		}
		return false;
	}

	public void Show()
	{
		if (SetActive(isActive: true))
		{
			ShowAfterActive();
		}
	}

	public void ShowAfterActive()
	{
		AddMsgListeners();
		InnerOnShow();
		uiChildNodeHelper?.TryShowAfterActive();
	}

	protected virtual void InnerOnShow()
	{
		OnShow();
	}

	protected abstract void OnShow();

	public virtual void Hide()
	{
		if (SetActive(isActive: false))
		{
			HideAfterDeactive();
		}
	}

	public void HideAfterDeactive()
	{
		InnerOnHide();
		_msgDispatcher?.Clear();
		uiChildNodeHelper?.TryHide();
	}

	protected virtual void InnerOnHide()
	{
		try
		{
			OnHide();
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
	}

	protected abstract void OnHide();

	public void Update(float dt, float unscaledDt)
	{
		try
		{
			if (isActive)
			{
				OnUpdate(dt, unscaledDt);
				_uiListHelper?.OnUpdate(dt, unscaledDt);
				_uiChildNodeHelper?.Update(dt, unscaledDt);
			}
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
	}

	protected virtual void OnUpdate(float dt, float unscaledDt)
	{
	}

	public void LateUpdate()
	{
		try
		{
			if (isActive)
			{
				OnLateUpdate();
				_uiChildNodeHelper?.LateUpdate();
			}
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
	}

	protected virtual void OnLateUpdate()
	{
	}

	protected virtual void AddUGUIListener()
	{
	}

	protected virtual void AddMsgListeners()
	{
	}

	protected void SetImageSprite(Image img, string spriteAssetPath)
	{
		uiAssetHelper.SetImageSprite(img, spriteAssetPath);
	}

	protected void SetRawImageTexture(RawImage img, string textureAssetPath)
	{
		uiAssetHelper.SetRawImageTexture(img, textureAssetPath);
	}

	protected UniTask SetImageSpriteAsync(Image img, string spriteAssetPath)
	{
		return uiAssetHelper.SetImageSpriteAsync(img, spriteAssetPath);
	}

	protected UniTask SetRawImageTextureAsync(RawImage img, string textureAssetPath)
	{
		return uiAssetHelper.SetRawImageTextureAsync(img, textureAssetPath);
	}

	protected UIItemPool<T> InitPool<T>(GameObject gobj) where T : UIBaseNode, new()
	{
		return uiListHelper.InitPool<T>(gobj);
	}

	protected ListScrollAdapter<T> InitListScroll<T>(GameObject itemGo, UIListRefreshCallack<T> onItemRefresh = null) where T : UIBaseNode, new()
	{
		return uiListHelper.InitListScroll(itemGo, onItemRefresh);
	}

	protected LoopScrollAdapter<T> InitLoopScroll<T>(IExLoopScrollRect scrollRect, UIListRefreshCallack<T> onItemRefresh = null) where T : UIBaseNode, new()
	{
		return uiListHelper.InitLoopScroll(scrollRect, onItemRefresh);
	}

	protected PrearrangedListAdapter<T> InitPrearrangedList<T>(GameObject rootGo, UIListRefreshCallack<T> onItemRefresh = null) where T : UIBaseNode, new()
	{
		return uiListHelper.InitPrearrangedList(rootGo, onItemRefresh);
	}

	protected T InitChildNode<T>(GameObject gameObject, bool showFollowParent = false) where T : UIBaseNode, new()
	{
		T val = uiChildNodeHelper.InitNode<T>(gameObject);
		val.SetActive(showFollowParent);
		val.showFollowParent = showFollowParent;
		return val;
	}

	[AsyncStateMachine(typeof(_003CInitChildNodeAsync_003Ed__85<>))]
	protected UniTask<T> InitChildNodeAsync<T>(string nodeAssetPath, Transform nodeParent = null, bool showFollowParent = false) where T : UIBaseNode, new()
	{
		_003CInitChildNodeAsync_003Ed__85<T> stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<T>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.nodeAssetPath = nodeAssetPath;
		stateMachine.nodeParent = nodeParent;
		stateMachine.showFollowParent = showFollowParent;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	protected void DestroyChildNode(UIBaseNode node)
	{
		uiChildNodeHelper.DestroyNode(node);
	}

	protected void OpenUI<T>(UIBaseData uData = null) where T : UIBaseWindow, new()
	{
		ManagerCenter.UI.ShowWindow<T>(uData);
	}

	protected UniTask OpenUIAsync<T>(UIBaseData uData = null) where T : UIBaseWindow, new()
	{
		return ManagerCenter.UI.ShowWindowAsync<T>(uData);
	}

	protected virtual void CloseParentWindow()
	{
		if (belongWindow == null)
		{
			LogGame.LogWarning("关闭UI出错，UI可能已被关闭。");
		}
		else
		{
			belongWindow.Close();
		}
	}

	public void SetParentNodeForFreeChild(UIBaseNode parentNode)
	{
		_rootNode = parentNode;
	}
}
