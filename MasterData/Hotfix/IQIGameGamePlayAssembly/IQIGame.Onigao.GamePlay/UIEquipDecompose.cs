using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIEquipDecompose : UIBaseWindow
{
	protected class UIB_UIEquipDecompose
	{
		public ExButton btnCancel { get; protected set; }

		public ExButton btnConfirm { get; protected set; }

		public ExLoopHorizontalScrollRect loopHorizontalScrollRect { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnCancel", out var value);
			btnCancel = value;
			__binding.TryGetVariableValue<ExButton>("btnConfirm", out var value2);
			btnConfirm = value2;
			__binding.TryGetVariableValue<ExLoopHorizontalScrollRect>("loopHorizontalScrollRect", out var value3);
			loopHorizontalScrollRect = value3;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIEquipDecompose",
		layer = EUILayer.Pop,
		blurType = UIBlurType.All
	};

	private LoopScrollAdapter<UIN_OneItem> rewards;

	private Dictionary<int, int> dicRewardCidNum;

	private List<int> rewardCids;

	private bool isSubmitting;

	private int operationVersion;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIEquipDecompose ui { get; set; }

	private UIMsgDispatcher currMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	private UD_UIEquipDecompose uiData => _data as UD_UIEquipDecompose;

	protected override void BeforeInit()
	{
		ui = new UIB_UIEquipDecompose();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		rewards = InitLoopScroll<UIN_OneItem>(ui.loopHorizontalScrollRect, OnItemChanged);
		ui.btnConfirm.onClick.AddListener(OnClickConfirm);
		ui.btnCancel.onClick.AddListener(OnClickCancel);
	}

	protected override void OnShow(UIBaseData data)
	{
		operationVersion++;
		isSubmitting = false;
		ui.btnConfirm.interactable = true;
		UD_UIEquipDecompose uD_UIEquipDecompose = data as UD_UIEquipDecompose;
		RefreshData(uD_UIEquipDecompose.idList);
		View();
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnHide()
	{
		operationVersion++;
		isSubmitting = false;
	}

	protected override void OnDispose()
	{
		rewards = null;
		ClearData();
	}

	private void OnClickCancel()
	{
		Close();
	}

	private void OnClickConfirm()
	{
		if (!isSubmitting)
		{
			SendDecompose().Forget();
		}
	}

	private bool HasUpgradedEquipment(List<long> equipIds)
	{
		foreach (long equipId in equipIds)
		{
			if (Singleton<ItemModule>.Instance.GetItemById(equipId) is ItemEquipmentData itemEquipmentData && (itemEquipmentData.star > itemEquipmentData.cfgData.InitialStar || itemEquipmentData.level > itemEquipmentData.cfgData.InitialLevel))
			{
				return true;
			}
		}
		return false;
	}

	private async UniTaskVoid SendDecompose()
	{
		isSubmitting = true;
		ui.btnConfirm.interactable = false;
		int version = operationVersion;
		List<long> equipIds = ListPool<long>.Get();
		try
		{
			equipIds.AddRange(uiData.idList);
			if (equipIds.Count == 0)
			{
				NoticeModule.ShowNoticeNoCall(20041);
			}
			else
			{
				if (HasUpgradedEquipment(equipIds) && (await NoticeModule.ShowNotice(20187) != NoticeResultType.Confirm || version != operationVersion || !isActive))
				{
					return;
				}
				CNetEquip.DecomposeResultData decomposeResultData = await EquipmentModule.NetCore.CS_decompose(equipIds);
				if (decomposeResultData.IsSuccess)
				{
					NoticeModule.ShowUIItemGet(decomposeResultData.awardPods);
					MsgDispatcher.Broadcast(MsgEventType.EquipDecomposeSuccess);
					if (version == operationVersion && isActive)
					{
						Close();
					}
				}
			}
		}
		finally
		{
			ListPool<long>.Put(equipIds);
			if (version == operationVersion)
			{
				isSubmitting = false;
				ui.btnConfirm.interactable = true;
			}
		}
	}

	private void ClearData()
	{
		if (rewardCids != null)
		{
			ListPool<int>.Put(rewardCids);
		}
		rewardCids = null;
		if (dicRewardCidNum != null)
		{
			DictionaryPool<int, int>.Put(dicRewardCidNum);
		}
		dicRewardCidNum = null;
	}

	private void RefreshData(List<long> equipIds)
	{
		ClearData();
		rewardCids = ListPool<int>.Get();
		dicRewardCidNum = DictionaryPool<int, int>.Get();
		Singleton<EquipmentModule>.Instance.CalcDecomposeCosts(equipIds, ref dicRewardCidNum);
		rewardCids.AddRange(dicRewardCidNum.Keys);
	}

	private void View()
	{
		ViewRewards();
	}

	private void ViewRewards()
	{
		rewards.RefillCells(rewardCids.Count);
	}

	private void OnItemChanged(UIN_OneItem item, int index)
	{
		int key = rewardCids.get_Item(index);
		CfgItem cfg = TableCenter.item.Get(key);
		if (item.Show(cfg))
		{
			item.SetCount(dicRewardCidNum.get_Item(key), isActive: true);
		}
	}
}
