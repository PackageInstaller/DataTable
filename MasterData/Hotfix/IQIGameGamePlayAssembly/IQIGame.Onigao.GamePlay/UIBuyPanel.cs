using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using IQIGame.USDK;
using NetProtocol.Client;
using NetProtocol.Enum;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIBuyPanel : UIInteractTaskWindow<int>
{
	protected class UIB_UIBuyPanel
	{
		public ExText textDesc { get; protected set; }

		public ExButton btnCancel { get; protected set; }

		public ExButton btnConfirm { get; protected set; }

		public GameObject waitToPayNode { get; protected set; }

		public GameObject selectUnit { get; protected set; }

		public GameObject costMoney { get; protected set; }

		public GameObject rechargeNode { get; protected set; }

		public ExText textBtnBuy { get; protected set; }

		public GameObject iconItem { get; protected set; }

		public GameObject rawItem { get; protected set; }

		public ExText textRechargeTitle { get; protected set; }

		public ExText textRechargeValue { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textDesc", out var value);
			textDesc = value;
			__binding.TryGetVariableValue<ExButton>("btnCancel", out var value2);
			btnCancel = value2;
			__binding.TryGetVariableValue<ExButton>("btnConfirm", out var value3);
			btnConfirm = value3;
			__binding.TryGetVariableValue<GameObject>("waitToPayNode", out var value4);
			waitToPayNode = value4;
			__binding.TryGetVariableValue<GameObject>("selectUnit", out var value5);
			selectUnit = value5;
			__binding.TryGetVariableValue<GameObject>("costMoney", out var value6);
			costMoney = value6;
			__binding.TryGetVariableValue<GameObject>("rechargeNode", out var value7);
			rechargeNode = value7;
			__binding.TryGetVariableValue<ExText>("textBtnBuy", out var value8);
			textBtnBuy = value8;
			__binding.TryGetVariableValue<GameObject>("iconItem", out var value9);
			iconItem = value9;
			__binding.TryGetVariableValue<GameObject>("rawItem", out var value10);
			rawItem = value10;
			__binding.TryGetVariableValue<ExText>("textRechargeTitle", out var value11);
			textRechargeTitle = value11;
			__binding.TryGetVariableValue<ExText>("textRechargeValue", out var value12);
			textRechargeValue = value12;
		}
	}

	private enum RechargeResult
	{
		Success,
		Failed,
		Cancel
	}

	private sealed class RechargeRequest
	{
		public int mallItemId;

		public readonly UniTaskCompletionSource<RechargeResult> completion = new UniTaskCompletionSource<RechargeResult>();

		public uint timeoutTimer;

		public bool sdkStarted;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendBuy_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UIBuyPanel _003C_003E4__this;

		public int num;

		private UniTask<CNetMall.BuyResultData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIBuyPanel uIBuyPanel = _003C_003E4__this;
			bool result;
			try
			{
				UniTask<CNetMall.BuyResultData>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009a;
				}
				if (uIBuyPanel.costMoney.CheckIsEnough())
				{
					uIBuyPanel.SetWaitToPayActiveSafe(isBlock: true);
					awaiter = MallModule.NetCore.CS_buy(uIBuyPanel.cfgMallItem.Id, this.num).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_009a;
				}
				result = false;
				goto end_IL_000e;
				IL_009a:
				CNetMall.BuyResultData result2 = awaiter.GetResult();
				uIBuyPanel.SetWaitToPayActiveSafe(isBlock: false);
				if (result2.IsSuccess && uIBuyPanel._showItemGet)
				{
					NoticeModule.ShowUIItemGet(result2.getItems);
				}
				result = result2.IsSuccess;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendRecharge_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<RechargeResult> _003C_003Et__builder;

		public UIBuyPanel _003C_003E4__this;

		private UniTask<RechargeResult>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIBuyPanel uIBuyPanel = _003C_003E4__this;
			RechargeResult result;
			try
			{
				UniTask<RechargeResult>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c8;
				}
				if (uIBuyPanel._rechargeRequest != null)
				{
					result = RechargeResult.Cancel;
				}
				else
				{
					if (Singleton<SDKModule>.Instance.IsSDKMode())
					{
						RechargeRequest rechargeRequest = (uIBuyPanel._rechargeRequest = new RechargeRequest
						{
							mallItemId = uIBuyPanel.cfgMallItem.Id
						});
						uIBuyPanel.Pay(rechargeRequest).Forget();
						awaiter = rechargeRequest.completion.Task.GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00c8;
					}
					NoticeModule.ShowNoticeNoCall(11);
					result = RechargeResult.Failed;
				}
				goto end_IL_000e;
				IL_00c8:
				result = awaiter.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreatePayOrder_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<LoginResponseCreateOrder> _003C_003Et__builder;

		public int mallItemCid;

		private UniTask<LoginResponseCreateOrder>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LoginResponseCreateOrder result;
			try
			{
				UniTask<LoginResponseCreateOrder>.Awaiter awaiter;
				if (num != 0)
				{
					LoginRequesCreateOrderData data = new LoginRequesCreateOrderData
					{
						serverId = GameDataCenter.CurrGameServerInfo.serverId,
						areaId = GameDataCenter.CurrGameServerInfo.areaId,
						uid = GameDataCenter.PlayerData.uid,
						pid = GameDataCenter.PlayerData.pid.ToString(),
						pname = GameDataCenter.PlayerData.playerName,
						goodsId = mallItemCid,
						extraParams = ""
					};
					awaiter = new LoginWebRequest<LoginResponseCreateOrder>().SendRequest(data).GetAwaiter();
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
		prefabName = "UIBuyPanel",
		layer = EUILayer.Pop
	};

	private const float ChargeTimeOutDuration = 11f;

	private CfgMallItem cfgMallItem;

	private bool _showItemGet;

	private UIN_CommonSelectUnit commonSelectUnit;

	private UIN_CostMoney costMoney;

	private UIN_BuyIconItem singleItemInfo;

	private UIN_BuyRawItem singleIconInfo;

	private RechargeRequest _rechargeRequest;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIBuyPanel ui { get; private set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIBuyPanel();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		commonSelectUnit = InitChildNode<UIN_CommonSelectUnit>(ui.selectUnit);
		costMoney = InitChildNode<UIN_CostMoney>(ui.costMoney);
		singleItemInfo = InitChildNode<UIN_BuyIconItem>(ui.iconItem);
		singleIconInfo = InitChildNode<UIN_BuyRawItem>(ui.rawItem);
		ui.btnCancel.AddClickEvent(OnClickBtnCancel);
		ui.btnConfirm.AddClickEvent(OnClickBtnConfirm);
		HideUINodes();
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_BuyPanel uD_BuyPanel = data as UD_BuyPanel;
		Refresh(uD_BuyPanel.mallItemId, uD_BuyPanel.showItemGet, uD_BuyPanel.initialCount);
	}

	protected override void OnHide()
	{
		cfgMallItem = null;
		if (_rechargeRequest != null)
		{
			EndRechargeTask(_rechargeRequest, RechargeResult.Cancel);
		}
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<int>(MsgEventType.MallItemRechargeSuccess, OnMsgRechargeSuccess);
		uiMsgDispatcher.AddListener(MsgEventType.MallItemUpdateBuyCountRecords, OnMsgUpdateBuyCountRecords);
		uiMsgDispatcher.AddListener(MsgEventType.ItemChanged, OnMsgItemChanged);
		uiMsgDispatcher.AddListener<PlayerInfoKey>(MsgEventType.PlayerInfoChanged, OnMsgPlayerInfoChanged);
	}

	protected override void OnDispose()
	{
	}

	private void HideUINodes()
	{
		SetWaitToPayActiveSafe(isBlock: false);
		ui.rechargeNode.SetActive(value: false);
		costMoney.Hide();
		singleIconInfo.Hide();
		singleItemInfo.Hide();
	}

	private void SetWaitToPayActiveSafe(bool isBlock)
	{
		ui.waitToPayNode.SetActive(isBlock);
	}

	private void Refresh(int mallItemId, bool showItemGet, int initialCount)
	{
		HideUINodes();
		cfgMallItem = TableCenter.mallItem.Get(mallItemId);
		_showItemGet = showItemGet;
		ui.textDesc.text = cfgMallItem.Desc;
		RefreshBuyCount(initialCount);
		if (cfgMallItem.ShowItem == MallShowItemType.SingleItem)
		{
			singleItemInfo.Show(cfgMallItem.Item.get_Item(0), cfgMallItem.ItemNum.get_Item(0));
		}
		else
		{
			singleIconInfo.Show(cfgMallItem);
		}
	}

	private void OnNumChanged(int num)
	{
		ShowPrice(num);
	}

	private int GetMaxBuyNum()
	{
		int num = Math.Max(0, cfgMallItem.SingleBuyLimits);
		if (cfgMallItem.LimitType != MallLimitBuyCountType.None && cfgMallItem.LimitTimes > 0)
		{
			int val = Math.Max(0, cfgMallItem.LimitTimes - Singleton<MallModule>.Instance.GetBuyCount(cfgMallItem.Id));
			num = Math.Min(num, val);
		}
		return num;
	}

	private bool TryGetPurchaseCost(out int itemCid, out int unitPrice)
	{
		switch (cfgMallItem.SellType)
		{
		case MallSellType.Item:
			itemCid = cfgMallItem.Price.get_Item(0);
			unitPrice = cfgMallItem.Price.get_Item(1);
			return true;
		case MallSellType.PayPoint:
			itemCid = 3;
			unitPrice = cfgMallItem.CostPayPoint;
			return true;
		default:
			itemCid = 0;
			unitPrice = 0;
			return false;
		}
	}

	private int GetMaxSelectNum()
	{
		int maxBuyNum = GetMaxBuyNum();
		if (maxBuyNum == 0)
		{
			return 0;
		}
		if (!TryGetPurchaseCost(out var itemCid, out var unitPrice) || unitPrice == 0)
		{
			return maxBuyNum;
		}
		return Math.Clamp(Singleton<ItemModule>.Instance.GetNum(itemCid) / unitPrice, 1, maxBuyNum);
	}

	private void RefreshBuyCount(int? initialCount = null)
	{
		int maxSelectNum = GetMaxSelectNum();
		int num = ((maxSelectNum > 0) ? 1 : 0);
		int num2 = Math.Clamp(initialCount ?? commonSelectUnit.SelectNum, num, maxSelectNum);
		commonSelectUnit.Show(num2, num, maxSelectNum, OnNumChanged, cfgMallItem.SingleBuyLimits);
		ui.btnConfirm.interactable = maxSelectNum > 0;
		ShowPrice(num2);
	}

	private void OnMsgUpdateBuyCountRecords()
	{
		if (cfgMallItem != null && _rechargeRequest == null)
		{
			RefreshBuyCount();
		}
	}

	private void OnMsgItemChanged()
	{
		if (cfgMallItem != null && TryGetPurchaseCost(out var _, out var _))
		{
			RefreshBuyCount();
		}
	}

	private void OnMsgPlayerInfoChanged(PlayerInfoKey key)
	{
		if (key == PlayerInfoKey.PayPoint && cfgMallItem != null && TryGetPurchaseCost(out var itemCid, out var _) && itemCid == 3)
		{
			RefreshBuyCount();
		}
	}

	private void ShowPrice(int num)
	{
		if (TryGetPurchaseCost(out var itemCid, out var unitPrice))
		{
			costMoney.Show(itemCid, unitPrice * num);
		}
		else if (cfgMallItem.SellType == MallSellType.Recharge)
		{
			ui.rechargeNode.SetActive(value: true);
			ui.textRechargeTitle.text = APIUIMall.RechargeTitle;
			ui.textRechargeValue.text = cfgMallItem.Amount.ToString();
		}
	}

	private void OnClickBtnConfirm()
	{
		ConfirmBuy().Forget();
	}

	private void OnClickBtnCancel()
	{
		CallTaskComplete(isOK: false, 0, muteErr: true);
	}

	private async UniTaskVoid ConfirmBuy()
	{
		if (cfgMallItem == null)
		{
			return;
		}
		int maxBuyNum = GetMaxBuyNum();
		if (commonSelectUnit.SelectNum < 1 || commonSelectUnit.SelectNum > maxBuyNum)
		{
			RefreshBuyCount();
			return;
		}
		bool isOK;
		bool flag;
		if (cfgMallItem.SellType == MallSellType.Recharge)
		{
			RechargeResult rechargeResult = await SendRecharge();
			isOK = rechargeResult == RechargeResult.Success;
			flag = rechargeResult == RechargeResult.Cancel;
		}
		else
		{
			isOK = await SendBuy(commonSelectUnit.SelectNum);
			flag = false;
		}
		if (!flag)
		{
			CallTaskComplete(isOK, 0, muteErr: true);
		}
	}

	[AsyncStateMachine(typeof(_003CSendBuy_003Ed__42))]
	private UniTask<bool> SendBuy(int num)
	{
		_003CSendBuy_003Ed__42 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.num = num;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSendRecharge_003Ed__43))]
	private UniTask<RechargeResult> SendRecharge()
	{
		_003CSendRecharge_003Ed__43 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<RechargeResult>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private async UniTaskVoid Pay(RechargeRequest request)
	{
		_ = 1;
		try
		{
			SetWaitToPayActiveSafe(isBlock: true);
			LoginResponseCreateOrder loginResponseCreateOrder = await CreatePayOrder(request.mallItemId);
			if (_rechargeRequest != request)
			{
				return;
			}
			if (loginResponseCreateOrder == null || loginResponseCreateOrder.code != 0 || loginResponseCreateOrder.data == null)
			{
				EndRechargeTask(request, RechargeResult.Failed);
				return;
			}
			request.sdkStarted = true;
			PaySDK(loginResponseCreateOrder);
			if (_rechargeRequest == request)
			{
				request.timeoutTimer = ManagerCenter.Timer.StartOneTimer(11f);
				await request.timeoutTimer.AwaitTimer();
				request.timeoutTimer = 0u;
				EndRechargeTask(request, RechargeResult.Failed);
			}
		}
		catch (OperationCanceledException)
		{
			EndRechargeTask(request, RechargeResult.Failed);
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
			EndRechargeTask(request, RechargeResult.Failed);
		}
	}

	private void EndRechargeTask(RechargeRequest request, RechargeResult result)
	{
		if (_rechargeRequest == request)
		{
			_rechargeRequest = null;
			uint timeoutTimer = request.timeoutTimer;
			request.timeoutTimer = 0u;
			if (timeoutTimer != 0)
			{
				timeoutTimer.StopTimer();
			}
			SetWaitToPayActiveSafe(isBlock: false);
			request.completion.TrySetResult(result);
		}
	}

	[AsyncStateMachine(typeof(_003CCreatePayOrder_003Ed__46))]
	private UniTask<LoginResponseCreateOrder> CreatePayOrder(int mallItemCid)
	{
		_003CCreatePayOrder_003Ed__46 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<LoginResponseCreateOrder>.Create();
		stateMachine.mallItemCid = mallItemCid;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void PaySDK(LoginResponseCreateOrder payOrder)
	{
		PaymentParameters orderInfo = new PaymentParameters
		{
			productId = payOrder.data.goodsId.ToString(),
			cpOrderId = payOrder.data.orderId,
			cpExtras = payOrder.data.extraParams
		};
		IQIUSDK.Instance.pay(orderInfo, Singleton<SDKModule>.Instance.GetRoleInfo());
	}

	private void OnMsgRechargeSuccess(int mallItemId)
	{
		RechargeRequest rechargeRequest = _rechargeRequest;
		if (rechargeRequest != null && rechargeRequest.sdkStarted && rechargeRequest.mallItemId == mallItemId)
		{
			EndRechargeTask(rechargeRequest, RechargeResult.Success);
		}
	}
}
