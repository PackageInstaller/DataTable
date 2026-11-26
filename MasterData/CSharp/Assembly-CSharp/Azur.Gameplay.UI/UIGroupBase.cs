using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Lens.Framework.Managers;
using Lens.Framework.UI.Utility;

namespace Azur.Gameplay.UI;

public abstract class UIGroupBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInternalOpenAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ScriptablePageMode mode;

		public UIOptions options;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				UniTask<bool>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = mode.OpenAsync(options).GetAwaiter();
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
				result = awaiter.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UIGroupBase _003C_003E4__this;

		public UIOpenData openData;

		private UIListenerMiddleware _003Clistener_003E5__2;

		private Page _003CoPage_003E5__3;

		private int _003CiOpenRequestVersion_003E5__4;

		private bool _003CbWasOpen_003E5__5;

		private bool _003CbHadCameraLock_003E5__6;

		private MouseControlToken _003CoPreviousMouseRequest_003E5__7;

		private MouseControlToken _003CoMouseRequest_003E5__8;

		private bool _003Csucc_003E5__9;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIGroupBase uIGroupBase = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_011e;
				}
				ScriptablePageMode scriptablePageMode = uIGroupBase.Spawn(openData.config);
				if (scriptablePageMode != null)
				{
					_003Clistener_003E5__2 = UIManager.uiListenerMiddleware;
					_003CoPage_003E5__3 = scriptablePageMode.page;
					_003CiOpenRequestVersion_003E5__4 = ++_003CoPage_003E5__3.m_iOpenRequestVersion;
					_003CbWasOpen_003E5__5 = _003CoPage_003E5__3.bOpen;
					_003CbHadCameraLock_003E5__6 = _003Clistener_003E5__2?.CheckCameraLock(_003CoPage_003E5__3.name) ?? false;
					_003CoPreviousMouseRequest_003E5__7 = _003Clistener_003E5__2?.GetPageMouseControlToken(_003CoPage_003E5__3);
					_003Clistener_003E5__2?.SetPageMouseControl(_003CoPage_003E5__3, bActive: true, !UIManager.GetPageConfig(_003CoPage_003E5__3.name, openData.options).control.controlMove);
					_003CoMouseRequest_003E5__8 = _003Clistener_003E5__2?.GetPageMouseControlToken(_003CoPage_003E5__3);
					_003Csucc_003E5__9 = false;
					goto IL_011e;
				}
				result = false;
				goto end_IL_000e;
				IL_011e:
				try
				{
					UniTask<bool>.Awaiter awaiter;
					if (num != 0)
					{
						UIManager.TriggerBehaviour(EUIStatus.ReqOpen, scriptablePageMode.page);
						awaiter = uIGroupBase.InternalOpenAsync(scriptablePageMode, openData.options).GetAwaiter();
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
					bool result2 = awaiter.GetResult();
					_003Csucc_003E5__9 = result2;
					result = _003Csucc_003E5__9;
				}
				finally
				{
					if (num < 0 && !_003Csucc_003E5__9 && _003CoPage_003E5__3.m_iOpenRequestVersion == _003CiOpenRequestVersion_003E5__4)
					{
						if ((!_003CbWasOpen_003E5__5 || _003CoPreviousMouseRequest_003E5__7 != _003CoMouseRequest_003E5__8) && _003Clistener_003E5__2?.GetPageMouseControlToken(_003CoPage_003E5__3) == _003CoMouseRequest_003E5__8)
						{
							_003Clistener_003E5__2?.ReleasePageMouseControl(_003CoPage_003E5__3, _003CoMouseRequest_003E5__8);
						}
						if ((!_003CbWasOpen_003E5__5 || !_003CbHadCameraLock_003E5__6) && _003Clistener_003E5__2?.GetPageMouseControlToken(_003CoPage_003E5__3) == null)
						{
							_003Clistener_003E5__2?.ControlCameraLock(_003CoPage_003E5__3.name, isLock: false);
						}
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Clistener_003E5__2 = null;
				_003CoPage_003E5__3 = null;
				_003CoPreviousMouseRequest_003E5__7 = null;
				_003CoMouseRequest_003E5__8 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Clistener_003E5__2 = null;
			_003CoPage_003E5__3 = null;
			_003CoPreviousMouseRequest_003E5__7 = null;
			_003CoMouseRequest_003E5__8 = null;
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

	protected List<ScriptablePageMode> dataList = new List<ScriptablePageMode>();

	private Dictionary<Page, int> pageTopLvDic = new Dictionary<Page, int>(10);

	private Dictionary<Page, int> lastPageTopLvDic = new Dictionary<Page, int>(10);

	protected bool isInBackAllFlag;

	public abstract GroupConfig config { get; }

	public ScriptablePageMode root
	{
		get
		{
			if (dataList.Count <= 0)
			{
				return null;
			}
			return dataList.get_Item(0);
		}
	}

	public ScriptablePageMode rootNext
	{
		get
		{
			if (dataList.Count <= 1)
			{
				return null;
			}
			return dataList.get_Item(1);
		}
	}

	public ScriptablePageMode top
	{
		get
		{
			if (dataList.Count <= 0)
			{
				return null;
			}
			List<ScriptablePageMode> list = dataList;
			return list.get_Item(list.Count - 1);
		}
	}

	public ScriptablePageMode preTop
	{
		get
		{
			if (dataList.Count <= 1)
			{
				return null;
			}
			List<ScriptablePageMode> list = dataList;
			return list.get_Item(list.Count - 2);
		}
	}

	public ScriptablePageMode showedTop
	{
		get
		{
			for (int i = 0; i < dataList.Count; i++)
			{
				ScriptablePageMode scriptablePageMode = dataList.get_Item(i);
				if (scriptablePageMode.page.isShowed)
				{
					return scriptablePageMode;
				}
			}
			return null;
		}
	}

	public int pageCount => dataList.Count;

	[AsyncStateMachine(typeof(_003COpenAsync_003Ed__16))]
	public virtual UniTask<bool> OpenAsync(UIOpenData openData)
	{
		_003COpenAsync_003Ed__16 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.openData = openData;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInternalOpenAsync_003Ed__17))]
	protected virtual UniTask<bool> InternalOpenAsync(ScriptablePageMode mode, UIOptions options)
	{
		_003CInternalOpenAsync_003Ed__17 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.mode = mode;
		stateMachine.options = options;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public async UniTask CloseAsync(PageConfig config, UIOptions options = null, bool isTransition = true, bool isBackTo = false)
	{
		if (!config.isValid)
		{
			await BackAsync(isTransition);
			return;
		}
		string name = config.name;
		UIManager.ClosePageFunctionJump(name);
		ScriptablePageMode scriptablePageMode = Get(name);
		if (scriptablePageMode != null)
		{
			bool isTop = scriptablePageMode == top;
			dataList.Remove(scriptablePageMode);
			await InternalCloseAsync(scriptablePageMode, isTop, isTransition, isBackTo);
			ScriptablePageMode cur_top = top;
			if (cur_top != null && cur_top.m_IsOnlyCloseUI)
			{
				dataList.Remove(cur_top);
				ScriptablePageMode scriptablePageMode2 = Spawn(cur_top.config);
				UIManager.TriggerBehaviour(EUIStatus.ReqOpen, scriptablePageMode2.page);
				await InternalOpenAsync(scriptablePageMode2, cur_top.m_UIOptions);
				cur_top.m_IsOnlyCloseUI = false;
				await cur_top.CloseAsync(isTransition, isDestroy: true);
			}
		}
	}

	public async UniTask CloseInstanceAsync(PageConfig config, UIOptions options = null, bool isTransition = true)
	{
		if (config.isValid)
		{
			string name = config.name;
			ScriptablePageMode scriptablePageMode = Get(name);
			if (scriptablePageMode != null)
			{
				bool isTop = scriptablePageMode == top;
				scriptablePageMode.m_IsOnlyCloseUI = true;
				scriptablePageMode.m_UIOptions = options;
				scriptablePageMode.page.IsImmediatelyDestroyUIOptions = true;
				await InternalCloseAsync(scriptablePageMode, isTop, isTransition);
			}
		}
	}

	protected virtual async UniTask InternalCloseAsync(ScriptablePageMode mode, bool isTop, bool isTransition, bool isBackTo = false)
	{
		await mode.CloseAsync(isTransition, isDestroy: true, isBackTo);
	}

	public async UniTask BackAsync(bool isTransition, bool isBackTo = false)
	{
		ScriptablePageMode scriptablePageMode = top;
		if (scriptablePageMode != null)
		{
			await CloseAsync(scriptablePageMode.config, null, isTransition, isBackTo);
		}
	}

	protected virtual ScriptablePageMode Spawn(PageConfig config)
	{
		ScriptablePageMode scriptablePageMode = Get(config.name);
		if (scriptablePageMode == null)
		{
			scriptablePageMode = ScriptablePageMode.Create(config, this);
		}
		else
		{
			dataList.Remove(scriptablePageMode);
		}
		if (UIPerformanceMgr.Instance.IsCollecting)
		{
			scriptablePageMode.StartPerformanceCollect();
		}
		dataList.Add(scriptablePageMode);
		return scriptablePageMode;
	}

	protected ScriptablePageMode Get(string pageName)
	{
		ScriptablePageMode result = null;
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).name.Equals(pageName))
			{
				result = dataList.get_Item(i);
				break;
			}
		}
		return result;
	}

	protected ScriptablePageMode Find(int modeMask = 65535)
	{
		for (int i = 0; i < dataList.Count; i++)
		{
			ScriptablePageMode scriptablePageMode = dataList.get_Item(i);
			if (((uint)scriptablePageMode.config.mode & (uint)modeMask) != 0)
			{
				return scriptablePageMode;
			}
		}
		return null;
	}

	public Page GetPage(string name)
	{
		return Get(name)?.page;
	}

	public Page FindPage(Predicate<Page> match)
	{
		for (int num = dataList.Count - 1; num >= 0; num--)
		{
			Page page = dataList.get_Item(num).page;
			if (match(page))
			{
				return page;
			}
		}
		return null;
	}

	public List<Page> GetAllPages(List<Page> list = null)
	{
		if (list == null)
		{
			list = new List<Page>(dataList.Count);
		}
		else
		{
			list.Clear();
		}
		foreach (ScriptablePageMode data in dataList)
		{
			list.Add(data.page);
		}
		return list;
	}

	public int GetAllPagesCount()
	{
		return dataList.Count;
	}

	public void ForeachPage_Unsafe(Predicate<Page> walk)
	{
		foreach (ScriptablePageMode data in dataList)
		{
			if (walk(data.page))
			{
				break;
			}
		}
	}

	public bool IsPageOnTop(Page page, bool isLastState = false)
	{
		Dictionary<Page, int> dictionary = (isLastState ? lastPageTopLvDic : pageTopLvDic);
		if (dictionary.ContainsKey(page))
		{
			return dictionary.get_Item(page) == 0;
		}
		return false;
	}

	public int GetPageTopLv(Page page, bool isLastState = false)
	{
		Dictionary<Page, int> dictionary = (isLastState ? lastPageTopLvDic : pageTopLvDic);
		if (dictionary.ContainsKey(page))
		{
			return dictionary.get_Item(page);
		}
		return -1;
	}

	public int GetPageTopIndex(Page page)
	{
		if (!pageTopLvDic.TryGetValue(page, out var value) || value != 0)
		{
			return -1;
		}
		int num = 0;
		for (int num2 = dataList.Count - 1; num2 >= 0; num2--)
		{
			ScriptablePageMode scriptablePageMode = dataList.get_Item(num2);
			if (scriptablePageMode.status != EUIStatus.None)
			{
				if (!pageTopLvDic.TryGetValue(scriptablePageMode.page, out var value2) || value2 != 0)
				{
					break;
				}
				if (scriptablePageMode.page == page)
				{
					return num;
				}
				num++;
			}
		}
		return -1;
	}

	private void RefreshUITopLvCache(int continueMask = 1)
	{
		int num = 0;
		lastPageTopLvDic.Clear();
		foreach (KeyValuePair<Page, int> item in pageTopLvDic)
		{
			lastPageTopLvDic.Add(item.Key, item.Value);
		}
		pageTopLvDic.Clear();
		for (int num2 = dataList.Count - 1; num2 >= 0; num2--)
		{
			ScriptablePageMode scriptablePageMode = dataList.get_Item(num2);
			if (scriptablePageMode.status != EUIStatus.None)
			{
				int value = num;
				pageTopLvDic.set_Item(scriptablePageMode.page, value);
				if (((uint)scriptablePageMode.config.mode & (uint)continueMask) == 0)
				{
					num++;
				}
			}
		}
	}

	public void OnTopUIChange()
	{
		RefreshUITopLvCache();
		for (int num = dataList.Count - 1; num >= 0; num--)
		{
			dataList.get_Item(num).onTopChange();
		}
	}

	public void TransitionShowOrHideAll(bool showOrHide, ScriptablePageMode ignoreMode = null, int continueMask = 65535, ScriptablePageMode selfMode = null, bool isTransition = true)
	{
		List<ScriptablePageMode> list = ListPool2<ScriptablePageMode>.Get();
		bool flag = ignoreMode == null;
		for (int num = dataList.Count - 1; num >= 0; num--)
		{
			ScriptablePageMode scriptablePageMode = dataList.get_Item(num);
			if (scriptablePageMode == selfMode)
			{
				flag = true;
			}
			if (scriptablePageMode != ignoreMode && flag)
			{
				list.Add(scriptablePageMode);
				if (((uint)scriptablePageMode.config.mode & (uint)continueMask) == 0)
				{
					break;
				}
			}
		}
		for (int num2 = list.Count - 1; num2 >= 0; num2--)
		{
			ScriptablePageMode scriptablePageMode2 = list.get_Item(num2);
			if (dataList.Contains(scriptablePageMode2))
			{
				scriptablePageMode2.ShowOrHideAsync(showOrHide, isTransition).Forget();
			}
		}
		ListPool2<ScriptablePageMode>.Release(list);
	}

	public void TransitionShowOrHide(string name, bool showOrHide, bool isTransition = true)
	{
		Get(name)?.ShowOrHideAsync(showOrHide, isTransition).Forget();
	}

	public void BackTo(int remain = 0)
	{
		if (dataList.Count > remain)
		{
			isInBackAllFlag = true;
			while (top != null && dataList.Count > remain && (remain <= 0 || top.config.backRootMode != EUIBackRoot.Interrupt))
			{
				BackAsync(isTransition: false, isBackTo: true).Forget();
			}
			isInBackAllFlag = false;
		}
	}

	public void BackToWithExclusion(List<string> exclusionList)
	{
		int count = dataList.Count;
		if (count <= 0)
		{
			return;
		}
		isInBackAllFlag = true;
		for (int num = count - 1; num >= 0; num--)
		{
			if (num < dataList.Count)
			{
				ScriptablePageMode scriptablePageMode = dataList.get_Item(num);
				if (exclusionList.Count <= 0 || !exclusionList.Contains(scriptablePageMode.name))
				{
					CloseAsync(scriptablePageMode.config, null, isTransition: false, isBackTo: true).Forget();
				}
			}
		}
		isInBackAllFlag = false;
	}

	public void BackToPage(string pageName = null, bool closeSelf = false)
	{
		if (!closeSelf && top != null && top.name.Equals(pageName))
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).name.Equals(pageName))
			{
				num = (closeSelf ? i : (i + 1));
				break;
			}
		}
		if (num >= 0)
		{
			isInBackAllFlag = true;
			while (top != null && dataList.Count > num)
			{
				BackAsync(isTransition: false, isBackTo: true).Forget();
			}
			isInBackAllFlag = false;
		}
	}

	public bool IsInBackAllFlag()
	{
		return isInBackAllFlag;
	}

	public int GetDataListCount()
	{
		return dataList.Count;
	}

	public abstract void RefreshSortingOrder();
}
