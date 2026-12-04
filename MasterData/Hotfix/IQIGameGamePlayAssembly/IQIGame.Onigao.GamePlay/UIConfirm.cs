using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIConfirm : UIEntityWindow
{
	protected class UIB_UIConfirm
	{
		public GameObject panels { get; protected set; }

		public GameObject confirm { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("panels", out var value);
			panels = value;
			__binding.TryGetVariableValue<GameObject>("confirm", out var value2);
			confirm = value2;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAwaitShowNode_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<NoticeResultType> _003C_003Et__builder;

		public UIConfirm _003C_003E4__this;

		public UIConfirmInnerData d;

		private UniTask<NoticeResultType>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIConfirm uIConfirm = _003C_003E4__this;
			NoticeResultType result;
			try
			{
				NoticeResultType noticeResultType;
				AutoResetUniTaskCompletionSource<NoticeResultType> autoResetUniTaskCompletionSource = default;
				if (num != 0)
				{
					uIConfirm.confirmPool.GetOne(isShow: false).Show(d.id, d.cfgNotice, d.finalDesc, d.callBtnConfirm, d.callBtnCancel, d.callBtnClose, uIConfirm.OnOperationComplete);
					noticeResultType = NoticeResultType.None;
					if (!d.canAwait)
					{
						goto IL_0119;
					}
					autoResetUniTaskCompletionSource = AutoResetUniTaskCompletionSource<NoticeResultType>.Create();
					uIConfirm._taskSourceMap.Add(d.id, autoResetUniTaskCompletionSource);
				}
				try
				{
					UniTask<NoticeResultType>.Awaiter awaiter;
					if (num != 0)
					{
						awaiter = autoResetUniTaskCompletionSource.Task.GetAwaiter();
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
					noticeResultType = awaiter.GetResult();
				}
				catch (OperationCanceledException)
				{
					noticeResultType = NoticeResultType.CancelBySystem;
				}
				catch (Exception e)
				{
					LogGame.LogException(e);
					noticeResultType = NoticeResultType.Exception;
				}
				goto IL_0119;
				IL_0119:
				result = noticeResultType;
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

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIConfirm",
		layer = EUILayer.Pop,
		permanent = true,
		businessType = 2
	};

	private const int DefaultCapacity = 2;

	private static int IDGenerator;

	private UIItemPool<UIN_Confirm> confirmPool;

	private Dictionary<int, UIConfirmInnerData> datas = new Dictionary<int, UIConfirmInnerData>(2);

	private Dictionary<int, AutoResetUniTaskCompletionSource<NoticeResultType>> _taskSourceMap = new Dictionary<int, AutoResetUniTaskCompletionSource<NoticeResultType>>(2);

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIConfirm ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIConfirm();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		isUpdate = true;
		confirmPool = InitPool<UIN_Confirm>(ui.confirm);
	}

	protected override void OnShow(UIBaseData data)
	{
		if (data != null)
		{
			UIConfirmInnerData d = PushData(data as UD_Confirm, canAwait: false);
			AwaitShowNode(d).Forget();
		}
	}

	private UIConfirmInnerData PushData(UD_Confirm ud, bool canAwait)
	{
		UIConfirmInnerData uIConfirmInnerData = ClassPool<UIConfirmInnerData>.Get();
		uIConfirmInnerData.id = ++IDGenerator;
		uIConfirmInnerData.cfgNotice = ud.cfgNotice;
		uIConfirmInnerData.finalDesc = ud.finalDesc;
		uIConfirmInnerData.callBtnConfirm = ud.callBtnConfirm;
		uIConfirmInnerData.callBtnCancel = ud.callBtnCancel;
		uIConfirmInnerData.callBtnClose = ud.callBtnClose;
		uIConfirmInnerData.canAwait = canAwait;
		uIConfirmInnerData.playerId = GameDataCenter.PlayerData?.pid ?? 0;
		datas.Add(uIConfirmInnerData.id, uIConfirmInnerData);
		return uIConfirmInnerData;
	}

	protected override void OnHide()
	{
		confirmPool?.HideAll();
		foreach (UIConfirmInnerData value in datas.Values)
		{
			ClassPool<UIConfirmInnerData>.Put(value);
		}
		datas.Clear();
		if (_taskSourceMap.Count <= 0)
		{
			return;
		}
		List<AutoResetUniTaskCompletionSource<NoticeResultType>> list = ListPool<AutoResetUniTaskCompletionSource<NoticeResultType>>.Get();
		list.AddRange(_taskSourceMap.Values);
		_taskSourceMap.Clear();
		foreach (AutoResetUniTaskCompletionSource<NoticeResultType> item in list)
		{
			item.TrySetCanceled();
		}
		ListPool<AutoResetUniTaskCompletionSource<NoticeResultType>>.Put(list);
	}

	protected override void OnDispose()
	{
	}

	public UniTask<NoticeResultType> PopWindow(UIBaseData data)
	{
		UD_Confirm ud = data as UD_Confirm;
		UIConfirmInnerData d = PushData(ud, canAwait: true);
		return AwaitShowNode(d);
	}

	[AsyncStateMachine(typeof(_003CAwaitShowNode_003Ed__20))]
	private UniTask<NoticeResultType> AwaitShowNode(UIConfirmInnerData d)
	{
		_003CAwaitShowNode_003Ed__20 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<NoticeResultType>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.d = d;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void OnOperationComplete(UIN_Confirm node, NoticeResultType type)
	{
		int id = node.id;
		if (type == NoticeResultType.Confirm && node.isIgnoreSelected && datas.TryGetValue(id, out var value) && value.cfgNotice.CanBeIgnored && value.playerId == (GameDataCenter.PlayerData?.pid ?? 0))
		{
			PlayerPreferenceBool noticeIgnorePreference = NoticeModule.GetNoticeIgnorePreference(value.cfgNotice.Id, value.playerId);
			if (noticeIgnorePreference != null)
			{
				noticeIgnorePreference.Value = true;
				PlayerPrefs.Save();
			}
		}
		confirmPool.HideOne(node);
		if (datas.TryGetValue(id, out var value2))
		{
			datas.Remove(id);
			ClassPool<UIConfirmInnerData>.Put(value2);
			if (_taskSourceMap.TryGetValue(id, out var value3))
			{
				_taskSourceMap.Remove(id);
				value3.TrySetResult(type);
			}
		}
		if (datas.Count == 0)
		{
			Close();
		}
	}
}
