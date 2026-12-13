using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public abstract class UnchartedDailyTrainItemUIController : UIControllerBase
{
	public Action<UnchartedDailyGroupItemInfo> actionOnStartBtnClicked;

	public Action<UnchartedDailyGroupItemInfo> actionOnSweepBtnClicked;

	public Action<int> actionOnStartOrSweepError;

	protected EntrustIconButtonUIController m_entrustCtrl;

	protected UnchartedDailyGroupItemInfo m_info;

	protected EntrustInfo m_entrustInfo;

	private List<CommonItemIconUIController> m_itemSlotList = new List<CommonItemIconUIController>();

	private List<ItemInfo> m_tempItemInfoList = new List<ItemInfo>();

	private List<int> m_dropGroupIdList = new List<int>();

	private GameObject m_itemPrefab;

	protected abstract CommonUIStateController mainStateCtrl { get; }

	protected abstract Button sweepBtn { get; }

	protected abstract Button startBtn { get; }

	protected abstract Text energyCostText { get; }

	protected abstract Text levelText { get; }

	protected abstract Text nameText { get; }

	protected abstract Button blessBtn { get; }

	protected abstract GameObject entrustObj { get; }

	protected abstract CommonUIStateController tipStateCtrl { get; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		sweepBtn.AddClickListener(OnSweepBtnClicked);
		startBtn.AddClickListener(OnStartBtnClicked);
		blessBtn.AddClickListener(OnBlessBtnClicked);
		if (entrustObj != null)
		{
			m_entrustCtrl = GameObjectUtility.AddControllerToGameObject<EntrustIconButtonUIController>(entrustObj);
		}
	}

	protected void InstantiateItemCtrl(GameObject _1)
	{
		if (m_itemPrefab == null)
		{
			m_itemPrefab = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		}
		if (!(m_itemPrefab == null))
		{
			CommonItemIconUIController commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(GameObjectInstanteUtil.Instantiate(m_itemPrefab, _1.transform));
			commonItemIconUIController.RegisterDefaultItemClick();
			m_itemSlotList.Add(commonItemIconUIController);
		}
	}

	public virtual void UpdateView(UnchartedDailyGroupItemInfo _1)
	{
		m_info = _1;
		nameText.SetTextSafely(_1.name);
		levelText.SetTextSafely(m_info.level.ToString());
		energyCostText.SetTextSafely(m_info.energyCost.ToString());
		blessBtn.SetActiveSafely(_1.isCompleted);
		SetLockState(!_1.isUnlocked);
		m_entrustInfo = Singleton<UnchartedManager>.Instance.GetOpenedEntrustInfoByUnchartedItem(_1);
		if (m_entrustCtrl != null)
		{
			m_entrustCtrl.UpdateView(m_entrustInfo);
		}
		sweepBtn.SetActiveSafely(_1.isCompleted);
		RefreshByState();
	}

	public void RefreshByState()
	{
		bool flag = GameStaticVar.gamePlayer._0024iSD(m_info.secretsType) > 0;
		string tipState = string.Empty;
		m_dropGroupIdList.Clear();
		if (!m_info.isCompleted)
		{
			tipState = "First";
			m_dropGroupIdList.Add(m_info.firstDrop);
		}
		else if (flag)
		{
			tipState = "Daily";
			m_dropGroupIdList.Add(m_info.dailyDrop);
		}
		else
		{
			m_dropGroupIdList.Add(m_info.normalDrop);
		}
		Action<CommonItemIconUIController, ItemInfo> action = null;
		if (GameStaticVar.gamePlayer._0024KeD())
		{
			m_tempItemInfoList.Clear();
			m_dropGroupIdList.Add(m_info.newbeeDrop);
			UIUtility.AddItemInfoToListByDropGroup(m_info.newbeeDrop, m_tempItemInfoList);
			action = (CommonItemIconUIController commonItemIconUIController, ItemInfo itemInfo) =>
			{
				commonItemIconUIController.SetUpImage(m_tempItemInfoList.Find((ItemInfo itemInfo2) => itemInfo2.ItemType == itemInfo.ItemType && itemInfo2.ItemId == itemInfo.ItemId) != null);
			};
		}
		UIUtility.RefreshItemCtrlListByDropGroupList(m_itemSlotList, m_dropGroupIdList, _1: false, null, 0, action);
		m_tempItemInfoList.Clear();
		if (!m_info.isUnlocked)
		{
			tipState = string.Empty;
		}
		SetTipState(tipState);
	}

	protected virtual void OnSweepBtnClicked()
	{
		if (!UnchartedUIUtility.CanSweepSecretsDailyCopy(m_info.secretsType, m_info.id, out var _, out var _2))
		{
			NotifyStartOrSweepErrorEvent(_2);
		}
		else if (actionOnSweepBtnClicked != null)
		{
			actionOnSweepBtnClicked(m_info);
		}
	}

	protected virtual void OnStartBtnClicked()
	{
		if (!GameStaticVar.gamePlayer._0024gSD(m_info.secretsType, m_info.id, out var ))
		{
			NotifyStartOrSweepErrorEvent();
		}
		else if (m_entrustInfo != null && MessageBox.NeedConfirm(ENMessageBoxConfirmMask.UnchartedEntrust))
		{
			MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_UnchartedMissionRequestMsgBox), () =>
			{
				UnchartedUIUtility.ShowEntrustLevelInfo(m_entrustInfo);
			}, NotifyStartBtnClicked, (bool flag) =>
			{
				MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.UnchartedEntrust, !flag);
			}, ConfigDataUtils._0024KGb(StringTableId.StringTableId_InnerNotHint), MessageBoxType.Normal, _1: true);
		}
		else
		{
			NotifyStartBtnClicked();
		}
	}

	protected virtual void OnBlessBtnClicked()
	{
		UnchartedBlessTipUITask.StartTask(blessBtn.transform as RectTransform);
	}

	protected void SetPropertyImage(Image _1, ActorSign _1)
	{
		if (!(_1 == null))
		{
			string text = string.Empty;
			ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)_1);
			if (configDataActorSignInfo != null)
			{
				text = configDataActorSignInfo.RectIconPath;
			}
			_1.sprite = AssetUtility.GetAsset<Sprite>(text);
		}
	}

	protected void NotifyStartBtnClicked()
	{
		if (actionOnStartBtnClicked != null)
		{
			actionOnStartBtnClicked(m_info);
		}
	}

	protected void NotifyStartOrSweepErrorEvent(int _1)
	{
		if (actionOnStartOrSweepError != null)
		{
			actionOnStartOrSweepError(_1);
		}
	}

	private void SetLockState(bool _1)
	{
		string text = (_1 ? GetLockStateName() : "Normal");
		mainStateCtrl.SetToUIStateExtra(text);
	}

	private void SetTipState(string _1)
	{
		if (!(tipStateCtrl == null))
		{
			if (string.IsNullOrEmpty(_1))
			{
				tipStateCtrl.SetActiveSafely(_1: false);
				return;
			}
			tipStateCtrl.SetActiveSafely(_1: true);
			tipStateCtrl.SetToUIStateExtra(_1);
		}
	}

	protected virtual string GetLockStateName()
	{
		return "Lock";
	}
}
