using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public abstract class LotteryItemBase : AUIItemView
{
	protected ModelLottery _modelLottery;

	public int curLotteryID;

	public int curCollectLottertID;

	public bool showWeaponModel;

	private uint _timerId;

	protected bool _isPassive;

	private bool hasInit;

	private GameObject rolePrefab;

	protected override void OnOpen()
	{
		base.OnOpen();
		Signals.Get<UpdateLotterySignal>().AddListener(OnUpdateLotterySignal);
		Signals.Get<UpdateLotteryDrawSignal>().AddListener(OnUpdateLotteryDrawSignal);
		Signals.Get<OnSubPackageLoaded>().AddListener(OnRoleAssetLoaded);
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnRefreshTime, 0f, -1, 1f);
	}

	protected override void OnClose()
	{
		base.OnClose();
		Signals.Get<UpdateLotterySignal>().RemoveListener(OnUpdateLotterySignal);
		Signals.Get<UpdateLotteryDrawSignal>().RemoveListener(OnUpdateLotteryDrawSignal);
		Signals.Get<OnSubPackageLoaded>().RemoveListener(OnRoleAssetLoaded);
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		if (rolePrefab != null)
		{
			AssetFacade4Lobby.DestroyGameObject(rolePrefab);
		}
		RoleDetailsGoController.Instance.SetRotEnable(bValue: true);
		RoleDetailsGoController.Instance.ChangeRoleAnimatorType(ERoleAnimatorType.Origin);
	}

	private void OnUpdateLotterySignal(int id)
	{
		OnRefreshUI();
	}

	private void OnUpdateLotteryDrawSignal(int id, int index, List<int> indexList)
	{
		if (curLotteryID == id)
		{
			OnRewardShow(index, indexList);
		}
	}

	private void OnRoleAssetLoaded(string subTag)
	{
		RefreshVideo(showWeaponModel);
	}

	public void SetParentID(int parentCollectid)
	{
		curCollectLottertID = parentCollectid;
	}

	public void SetItemID(int id, bool isPassive, int parentid, bool showModel = false)
	{
		hasInit = true;
		_isPassive = isPassive;
		if (_modelLottery == null)
		{
			_modelLottery = ModelFacade4Lobby.GetModel<ModelLottery>();
		}
		curLotteryID = id;
		curCollectLottertID = parentid;
		showWeaponModel = showModel;
		RefreshVideo(showModel);
		OnRefreshUI();
	}

	private void RefreshVideo(bool showModel = false)
	{
		if (hasInit)
		{
			PbConfigManager.GetTables().TbLotteryMould.Get(curLotteryID);
			LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
			if (showModel)
			{
				SetDataByLottery(lotteryTable.RewardPool[0][0], lotteryTable.RewardPool[1][0]);
			}
		}
	}

	public void SetDataByLottery(int roleid, int weaponId)
	{
		LotteryTable configData = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		FormationCamera lotteryCameraData = TbFormationCamera.Instance.GetLotteryCameraData();
		FormationCamera tbCamera = TbFormationCamera.Instance.GetLotteryRoleData();
		if (configData.SkinDisplayTransform != 0)
		{
			tbCamera = TbFormationCamera.Instance.GetData(configData.SkinDisplayTransform);
		}
		RoleDetailsGoController.Instance.SetCameraPos(lotteryCameraData, 0f);
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(roleid);
		RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(itemsBase.Param1);
		ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(weaponId);
		WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(itemsBase2.Param1);
		RoleDetailsGoController.Instance.ChangeRoleSkin(roleSkin.RoleId, roleSkin.Id, weaponSkin.Id, tbCamera, () =>
		{
			if (configData != null && !string.IsNullOrEmpty(configData.SkinDisplayContronller))
			{
				RoleDetailsGoController.Instance.ChangeRoleAnimatorType(ERoleAnimatorType.ExtraUI, configData.SkinDisplayContronller);
			}
			ModelFacade4Lobby.GetModel<ModelLobby>().SwitchScenePrefabVideoByVideoId(E_LobbyScene_Type.Lobby, configData.BackgroundImg);
		}, loadRoleSubpackage: true, loadWeaponSubpackage: true);
		RoleDetailsGoController.Instance.SetRotEnable(bValue: false);
	}

	public void SetRoleModel(string name)
	{
		FormationCamera lotteryCameraData = TbFormationCamera.Instance.GetLotteryCameraData();
		FormationCamera lotteryRoleData = TbFormationCamera.Instance.GetLotteryRoleData();
		RoleDetailsGoController.Instance.SetCameraPos(lotteryCameraData, 0f);
		RoleDetailsGoController.Instance.UpdateRolePos(lotteryRoleData);
		if (rolePrefab == null)
		{
			rolePrefab = AssetFacade4Lobby.InstantiateGameObject(name);
			rolePrefab.transform.GetChild(0).GetComponent<Animator>().Play("Idle");
			rolePrefab.transform.localScale = Vector3.one * 1.7f;
			rolePrefab.transform.position = new Vector3(0f, -0.75f, 0f);
		}
		else
		{
			rolePrefab.SetActive(value: true);
		}
	}

	protected abstract void OnRefreshUI();

	protected abstract void OnRewardShow(int index, List<int> indexList);

	protected virtual void OnRefreshTime()
	{
	}

	protected bool CheckIsEnoughOrDarw(bool isDarw = false, bool isTen = false)
	{
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		LotteryCollectReward lotteryCollectReward = PbConfigManager.GetTables().TbLotteryCollectReward.Get(curCollectLottertID);
		if (lotteryTable.Typ == 3)
		{
			ModelItem model = ModelFacade4All.GetModel<ModelItem>();
			int num = (int)model.GetItemCount(lotteryTable.TicketCost[0][0]);
			int[] array = lotteryTable.TicketCost[0];
			int num2 = array[1];
			if (isTen)
			{
				num2 *= 10;
			}
			if (lotteryCollectReward.FirstGift.Count > 0)
			{
				num += (int)model.GetItemCount(lotteryCollectReward.FirstGift.get_Item(0));
			}
			int num3 = num - num2;
			if (num3 >= 0)
			{
				if (isDarw)
				{
					_modelLottery.ReqDrawLotteryTable(curLotteryID, isTen);
				}
				return true;
			}
			if (isDarw)
			{
				Action action = () =>
				{
					_modelLottery.ReqDrawLotteryTable(curLotteryID, isTen);
				};
				if (!model.TrySimpleExchangeItem(array[0], -num3, action))
				{
					model.ShowItemDetailsTips(array[0], 0L, transform);
				}
			}
			return false;
		}
		int lotteryDataNum = _modelLottery.GetLotteryDataNum(curLotteryID);
		if (lotteryDataNum < lotteryTable.TicketCost.Length)
		{
			int[] array2 = lotteryTable.TicketCost[lotteryDataNum];
			ModelItem model2 = ModelFacade4All.GetModel<ModelItem>();
			int num4 = array2[1];
			int num5 = (int)model2.GetItemCount(array2[0]);
			if (lotteryCollectReward.FirstGift.Count > 0)
			{
				num5 += (int)model2.GetItemCount(lotteryCollectReward.FirstGift.get_Item(0));
			}
			int num6 = num5 - num4;
			if (num6 >= 0)
			{
				if (isDarw)
				{
					_modelLottery.ReqDrawLotteryTable(curLotteryID);
				}
				return true;
			}
			if (isDarw)
			{
				Action action2 = () =>
				{
					_modelLottery.ReqDrawLotteryTable(curLotteryID);
				};
				if (!model2.TrySimpleExchangeItem(array2[0], -num6, action2))
				{
					model2.ShowItemDetailsTips(array2[0], 0L, transform);
				}
			}
			return false;
		}
		return true;
	}
}
