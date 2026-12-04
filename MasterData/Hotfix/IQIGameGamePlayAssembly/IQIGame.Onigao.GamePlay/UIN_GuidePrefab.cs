using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_GuidePrefab : UIBaseNode
{
	protected class UIB_UIN_GuidePrefab
	{
		public RectTransform prefabRoot { get; protected set; }

		public ExButton btnClose { get; protected set; }

		public ExButton right { get; protected set; }

		public ExButton left { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<RectTransform>("prefabRoot", out var value);
			prefabRoot = value;
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value2);
			btnClose = value2;
			__binding.TryGetVariableValue<ExButton>("right", out var value3);
			right = value3;
			__binding.TryGetVariableValue<ExButton>("left", out var value4);
			left = value4;
		}
	}

	private sealed class GuidePrefabPageController
	{
		private readonly Transform _modelRoot;

		private readonly ExButton _btnLeft;

		private readonly ExButton _btnRight;

		private readonly Action<bool> _onPageChanged;

		private int _pageIndex;

		private bool _isValid;

		public int PageCount
		{
			get
			{
				if (!(_modelRoot == null))
				{
					return _modelRoot.childCount;
				}
				return 0;
			}
		}

		public bool IsLastPage
		{
			get
			{
				if (_isValid && PageCount > 0)
				{
					return _pageIndex == PageCount - 1;
				}
				return false;
			}
		}

		private GuidePrefabPageController(Transform modelRoot, ExButton btnLeft, ExButton btnRight, Action<bool> onPageChanged)
		{
			_modelRoot = modelRoot;
			_btnLeft = btnLeft;
			_btnRight = btnRight;
			_onPageChanged = onPageChanged;
		}

		public static bool TryCreate(Transform modelRoot, ExButton leftButton, ExButton rightButton, Action<bool> onPageChanged, out GuidePrefabPageController controller)
		{
			if (modelRoot == null)
			{
				controller = null;
				return false;
			}
			controller = new GuidePrefabPageController(modelRoot, leftButton, rightButton, onPageChanged);
			return true;
		}

		public bool Initialize()
		{
			if (_modelRoot == null || _btnLeft == null || _btnRight == null)
			{
				LogGame.LogError("引导多页Prefab分页绑定不完整，需要存在 Modle 节点以及父级 left、right 按钮。");
				return false;
			}
			if (PageCount <= 0)
			{
				LogGame.LogError("引导多页Prefab的 Modle 节点没有页面子节点。");
				return false;
			}
			_isValid = true;
			_btnLeft.onClick.AddListener(OnLeftClick);
			_btnRight.onClick.AddListener(OnRightClick);
			SetPage(0);
			return true;
		}

		public void Dispose()
		{
			_btnLeft?.onClick.RemoveListener(OnLeftClick);
			_btnRight?.onClick.RemoveListener(OnRightClick);
		}

		private void OnLeftClick()
		{
			SetPage(_pageIndex - 1);
		}

		private void OnRightClick()
		{
			SetPage(_pageIndex + 1);
		}

		private void SetPage(int pageIndex)
		{
			if (!(_modelRoot == null) && PageCount > 0)
			{
				_pageIndex = Mathf.Clamp(pageIndex, 0, PageCount - 1);
				for (int i = 0; i < PageCount; i++)
				{
					_modelRoot.GetChild(i).gameObject.SetActive(i == _pageIndex);
				}
				if (_btnLeft != null)
				{
					_btnLeft.SetActive(_pageIndex > 0);
				}
				if (_btnRight != null)
				{
					_btnRight.SetActive(_pageIndex < PageCount - 1);
				}
				_onPageChanged?.Invoke(IsLastPage);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowPrefabBG_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UIN_GuidePrefab _003C_003E4__this;

		public int showVersion;

		private CfgGuideStep _003CcfgGuide_003E5__2;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIN_GuidePrefab uIN_GuidePrefab = _003C_003E4__this;
			bool result2;
			try
			{
				UniTask<GameObject>.Awaiter awaiter;
				if (num != 0)
				{
					_003CcfgGuide_003E5__2 = TableCenter.guideStep.Get(uIN_GuidePrefab.guideSubId);
					awaiter = uIN_GuidePrefab.resLoader.LoadABAssetAwait<GameObject>(_003CcfgGuide_003E5__2.ShowPrefab_fullPath).GetAwaiter();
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
				GameObject result = awaiter.GetResult();
				if (showVersion != uIN_GuidePrefab._showVersion)
				{
					result2 = false;
				}
				else if (result == null)
				{
					LogGame.LogError($"引导Prefab资源为空，资源路径：{_003CcfgGuide_003E5__2.ShowPrefab_fullPath}，引导ID：{uIN_GuidePrefab.guideId}，子引导ID：{uIN_GuidePrefab.guideSubId}");
					uIN_GuidePrefab.ui.btnClose.interactable = true;
					result2 = true;
				}
				else
				{
					uIN_GuidePrefab.ClearGuidePrefabInstance();
					uIN_GuidePrefab._guidePrefabInstance = UnityEngine.Object.Instantiate(result, uIN_GuidePrefab.ui.prefabRoot.transform);
					if (!GuidePrefabPageController.TryCreate(uIN_GuidePrefab._guidePrefabInstance.transform.Find("Modle"), uIN_GuidePrefab.ui.left, uIN_GuidePrefab.ui.right, uIN_GuidePrefab.OnGuidePageChanged, out uIN_GuidePrefab._guidePrefabPageController))
					{
						uIN_GuidePrefab.ui.left.SetActive(isActive: false);
						uIN_GuidePrefab.ui.right.SetActive(isActive: false);
						uIN_GuidePrefab.ui.btnClose.SetActive(isActive: true);
						goto IL_020c;
					}
					if (uIN_GuidePrefab._guidePrefabPageController.Initialize())
					{
						uIN_GuidePrefab.ui.btnClose.SetActive(uIN_GuidePrefab._guidePrefabPageController.IsLastPage);
						goto IL_020c;
					}
					uIN_GuidePrefab._guidePrefabPageController.Dispose();
					uIN_GuidePrefab._guidePrefabPageController = null;
					uIN_GuidePrefab.ui.left.SetActive(isActive: false);
					uIN_GuidePrefab.ui.right.SetActive(isActive: false);
					uIN_GuidePrefab.ui.btnClose.SetActive(isActive: true);
					result2 = true;
				}
				goto end_IL_000e;
				IL_020c:
				result2 = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcfgGuide_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcfgGuide_003E5__2 = null;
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

	private GameObject _guidePrefabInstance;

	private GuidePrefabPageController _guidePrefabPageController;

	private int _showVersion;

	private int guideId { get; set; }

	private int guideSubId { get; set; }

	protected UIB_UIN_GuidePrefab ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_GuidePrefab();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.left.SetActive(isActive: false);
		ui.right.SetActive(isActive: false);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		_showVersion++;
		ClearGuidePrefabInstance();
		ui.btnClose.interactable = true;
	}

	protected override void AddUGUIListener()
	{
		ui.btnClose.onClick.AddListener(OnCloseBtnClick);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_showVersion++;
		ClearGuidePrefabInstance();
	}

	[AsyncStateMachine(typeof(_003CShowPrefabBG_003Ed__25))]
	private UniTask<bool> ShowPrefabBG(int showVersion)
	{
		_003CShowPrefabBG_003Ed__25 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.showVersion = showVersion;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void OnGuidePageChanged(bool isLastPage)
	{
		if (_guidePrefabPageController != null)
		{
			ui.btnClose.SetActive(isLastPage);
		}
	}

	private void ClearGuidePrefabInstance()
	{
		_guidePrefabPageController?.Dispose();
		_guidePrefabPageController = null;
		ui.left.SetActive(isActive: false);
		ui.right.SetActive(isActive: false);
		if (_guidePrefabInstance != null)
		{
			UnityEngine.Object.Destroy(_guidePrefabInstance);
			_guidePrefabInstance = null;
		}
	}

	private void OnCloseBtnClick()
	{
		if (_guidePrefabPageController == null || _guidePrefabPageController.IsLastPage)
		{
			base.CloseParentWindow();
			Singleton<GuideModule>.Instance.GuideSubEnd(guideSubId).Forget();
		}
	}

	public async UniTask Show(int guideId, int guideSubId)
	{
		this.guideId = guideId;
		this.guideSubId = guideSubId;
		int showVersion = ++_showVersion;
		ClearGuidePrefabInstance();
		ui.btnClose.interactable = true;
		try
		{
			if (!(await ShowPrefabBG(showVersion)))
			{
				return;
			}
		}
		catch (Exception ex)
		{
			LogGame.LogError($"显示引导prefab模式错误: {ex.Message}，引导ID: {guideId} 子引导ID： {guideSubId}");
		}
		if (showVersion == _showVersion)
		{
			Show();
		}
	}
}
