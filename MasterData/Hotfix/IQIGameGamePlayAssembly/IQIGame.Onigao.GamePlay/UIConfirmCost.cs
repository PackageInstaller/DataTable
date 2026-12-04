using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIConfirmCost : BaseNoticeEntityUI
{
	protected class UIB_UIConfirmCost
	{
		public GameObject confirmPublicBinding { get; protected set; }

		public ExText textCostTitle { get; protected set; }

		public GameObject costMoney { get; protected set; }

		public GameObject commonItem { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("confirmPublicBinding", out var value);
			confirmPublicBinding = value;
			__binding.TryGetVariableValue<ExText>("textCostTitle", out var value2);
			textCostTitle = value2;
			__binding.TryGetVariableValue<GameObject>("costMoney", out var value3);
			costMoney = value3;
			__binding.TryGetVariableValue<GameObject>("commonItem", out var value4);
			commonItem = value4;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPopWindow_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<NoticeResultType> _003C_003Et__builder;

		public UIConfirmCost _003C_003E4__this;

		public UIBaseData data;

		private UniTask<NoticeResultType>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIConfirmCost uIConfirmCost = _003C_003E4__this;
			NoticeResultType result;
			try
			{
				UniTask<NoticeResultType>.Awaiter awaiter;
				if (num != 0)
				{
					uIConfirmCost.InnerShow(data);
					awaiter = uIConfirmCost.CreateAndAwaitTask().GetAwaiter();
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
		prefabName = "UIConfirmCost",
		layer = EUILayer.Pop,
		businessType = 2
	};

	private UIN_CostMoney costMoney;

	private UIN_Confirm confirmPublic;

	private UIN_OneItem commonItem;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIConfirmCost ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIConfirmCost();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		confirmPublic = InitChildNode<UIN_Confirm>(ui.confirmPublicBinding);
		costMoney = InitChildNode<UIN_CostMoney>(ui.costMoney);
		commonItem = InitChildNode<UIN_OneItem>(ui.commonItem);
	}

	protected override void OnShow(UIBaseData data)
	{
		if (data != null)
		{
			InnerShow(data);
		}
	}

	[AsyncStateMachine(typeof(_003CPopWindow_003Ed__14))]
	public override UniTask<NoticeResultType> PopWindow(UIBaseData data)
	{
		_003CPopWindow_003Ed__14 stateMachine = default;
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
		confirmPublic.Show(0, uD_ConfirmItem.cfgNotice, uD_ConfirmItem.finalDesc, uD_ConfirmItem.callBtnConfirm, uD_ConfirmItem.callBtnCancel, uD_ConfirmItem.callBtnClose, OnCallClickConfirmPublic);
		ui.textCostTitle.text = uD_ConfirmItem.cfgNotice.Subtext;
		costMoney.Show(uD_ConfirmItem.costItemCidNums.get_Item(0), uD_ConfirmItem.costItemCidNums.get_Item(1), uD_ConfirmItem.cfgNotice.IsChangeColor);
		if (uD_ConfirmItem.costItemCidNums.get_Item(0) > 0)
		{
			commonItem.Show(uD_ConfirmItem.costItemCidNums.get_Item(0), uD_ConfirmItem.costItemCidNums.get_Item(1));
		}
		else
		{
			commonItem.Hide();
		}
	}

	private void OnCallClickConfirmPublic(UIN_Confirm confirm, NoticeResultType type)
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
}
