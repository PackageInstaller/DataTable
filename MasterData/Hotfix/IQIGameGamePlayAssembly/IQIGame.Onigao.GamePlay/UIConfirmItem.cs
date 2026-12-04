using System;
using System.Collections.Generic;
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

public class UIConfirmItem : BaseNoticeEntityUI
{
	protected class UIB_UIConfirmItem
	{
		public GameObject confirmPublicBinding { get; protected set; }

		public GameObject commonItem { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("confirmPublicBinding", out var value);
			confirmPublicBinding = value;
			__binding.TryGetVariableValue<GameObject>("commonItem", out var value2);
			commonItem = value2;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPopWindow_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<NoticeResultType> _003C_003Et__builder;

		public UIConfirmItem _003C_003E4__this;

		public UIBaseData data;

		private UniTask<NoticeResultType>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIConfirmItem uIConfirmItem = _003C_003E4__this;
			NoticeResultType result;
			try
			{
				UniTask<NoticeResultType>.Awaiter awaiter;
				if (num != 0)
				{
					uIConfirmItem.InnerShow(data);
					awaiter = uIConfirmItem.CreateAndAwaitTask().GetAwaiter();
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

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIConfirmItem",
		layer = EUILayer.Pop,
		businessType = 2
	};

	private ListScrollAdapter<UIN_CostItem> costItems;

	private UIN_Confirm confirmPublic;

	private CfgNotice cfgNotice;

	private List<int> costItemCidNums;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIConfirmItem ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIConfirmItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		confirmPublic = InitChildNode<UIN_Confirm>(ui.confirmPublicBinding);
		costItems = InitListScroll<UIN_CostItem>(ui.commonItem, OnCostItemChanged);
	}

	protected override void OnShow(UIBaseData data)
	{
		if (data != null)
		{
			InnerShow(data);
		}
	}

	[AsyncStateMachine(typeof(_003CPopWindow_003Ed__15))]
	public override UniTask<NoticeResultType> PopWindow(UIBaseData data)
	{
		_003CPopWindow_003Ed__15 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<NoticeResultType>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.data = data;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void InnerShow(UIBaseData data)
	{
		UD_ConfirmItem uD_ConfirmItem = data as UD_ConfirmItem;
		cfgNotice = uD_ConfirmItem.cfgNotice;
		confirmPublic.Show(0, cfgNotice, uD_ConfirmItem.finalDesc, uD_ConfirmItem.callBtnConfirm, uD_ConfirmItem.callBtnCancel, uD_ConfirmItem.callBtnClose, OnCallClickConfirmPublic);
		int totalCount = costItemCidNums.Count / 2;
		costItems.RefillCells(totalCount);
	}

	protected void OnCallClickConfirmPublic(UIN_Confirm confirm, NoticeResultType type)
	{
		CallTaskComplete(type);
	}

	protected override void OnNoticeComplete()
	{
		Close();
	}

	protected override void OnHide()
	{
		base.OnHide();
	}

	protected override void OnDispose()
	{
	}

	private void OnCostItemChanged(UIN_CostItem item, int index)
	{
		int itemCid = costItemCidNums.get_Item(index * 2);
		int numCost = costItemCidNums.get_Item(index * 2 + 1);
		if (cfgNotice.IsShowHavingNum)
		{
			item.Show(itemCid, numCost);
		}
		else
		{
			item.ShowCostAsCount(itemCid, numCost);
		}
	}
}
