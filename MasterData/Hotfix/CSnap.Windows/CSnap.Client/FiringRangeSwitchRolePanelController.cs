#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine.UI;

namespace CSnap.Client;

public class FiringRangeSwitchRolePanelController : APanelController
{
	private MonoFiringRangeSwitchRolePanelController monoData;

	private List<FiringRangeSwitchRoleData> mAllRoleDataList;

	private List<FiringRoleListLayoutLoopCell> mAllCellCtrlList;

	protected override void OnOpen()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			CloseSelf();
			return;
		}
		Entity entity = PawnUtil.LocalPlayerEntity(world);
		if (entity == null)
		{
			CSnapLogInstance.ErrorAdditional("[FiringRange][SwitchRole]FiringRangeSwitchRolePanelController Close Self Because LocalPlayerEntity Is Null!!!");
			CloseSelf();
			return;
		}
		Entity entity2 = PawnUtil.LocalRoleEntity(world);
		if (entity2 == null)
		{
			Log.Publish("[FiringRange][SwitchRole]FiringRangeSwitchRolePanelController Close Self Because LocalRoleEntity Is Null!!!");
			CloseSelf();
			return;
		}
		CheckPlayerDataSelectRole(entity);
		monoData.scrollListRetract.InitScrollView();
		InitAllRoleData(entity);
		InitAllRoleCell(entity);
	}

	protected override void OnClose()
	{
		ClearCellControllers();
		ClearRoleData();
	}

	private void CloseSelf()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("FiringRangeSwitchRolePanelController");
	}

	private void CheckPlayerDataSelectRole(Entity localPlayer)
	{
		StandalonePlayerDataComponent component = localPlayer.GetComponent<StandalonePlayerDataComponent, Game>();
		if (component.SelectRoleInfo == null)
		{
			PlayerRoleConfigComponent component2 = localPlayer.GetComponent<PlayerRoleConfigComponent, Game>();
			component.SelectRoleInfo = component2.RoleDatas.get_Item(component2.initRoleIndex);
		}
	}

	private void InitAllRoleData(Entity localPlayer)
	{
		mAllRoleDataList = CollectionPool<List<FiringRangeSwitchRoleData>, FiringRangeSwitchRoleData>.Get();
		foreach (RoleInfo roleData in localPlayer.GetComponent<PlayerRoleConfigComponent, Game>().RoleDatas)
		{
			FiringRangeSwitchRoleData oneObject = CommonObjectPool.Instance().GetOneObject<FiringRangeSwitchRoleData>();
			oneObject.CachedRoleInfo = roleData;
			mAllRoleDataList.Add(oneObject);
		}
	}

	private void ClearRoleData()
	{
		if (mAllRoleDataList != null)
		{
			for (int num = mAllRoleDataList.Count - 1; num >= 0; num--)
			{
				FiringRangeSwitchRoleData obj = mAllRoleDataList.get_Item(num);
				CommonObjectPool.Instance().RecycleToPool(ref obj);
			}
			CollectionPool<List<FiringRangeSwitchRoleData>, FiringRangeSwitchRoleData>.Release(mAllRoleDataList);
			mAllRoleDataList = null;
		}
	}

	private void InitAllRoleCell(Entity localPlayer)
	{
		monoData.scrollListRetract.ClearSelect();
		monoData.scrollListRetract.UpdateScrollView(mAllRoleDataList);
		monoData.scrollListRetract.ScrollToBegin();
		InitializeCellControllers(localPlayer);
	}

	private void InitializeCellControllers(Entity localPlayer)
	{
		mAllCellCtrlList = CollectionPool<List<FiringRoleListLayoutLoopCell>, FiringRoleListLayoutLoopCell>.Get();
		StandalonePlayerDataComponent component = localPlayer.GetComponent<StandalonePlayerDataComponent, Game>();
		for (int i = 0; i < mAllRoleDataList.Count; i++)
		{
			int index = i;
			FiringRangeSwitchRoleData data = mAllRoleDataList.get_Item(i);
			FiringRoleListLayoutLoopCell firingRoleListLayoutLoopCell = monoData.scrollListRetract.GetItem(i) as FiringRoleListLayoutLoopCell;
			if (!(null == firingRoleListLayoutLoopCell))
			{
				SetupCellController(firingRoleListLayoutLoopCell, data, index, component);
			}
		}
	}

	private void SetupCellController(FiringRoleListLayoutLoopCell cellCtrl, FiringRangeSwitchRoleData data, int index, StandalonePlayerDataComponent com)
	{
		cellCtrl.canSelect = true;
		cellCtrl.SetSelect(isSelect: false);
		mAllCellCtrlList.Add(cellCtrl);
		Button component = cellCtrl.GetComponent<Button>();
		component.onClick.RemoveAllListeners();
		component.onClick.AddListener(() =>
		{
			OnItemClicked(mAllRoleDataList.get_Item(index), index, isInit: false);
		});
		if (com.SelectRoleInfo == data.CachedRoleInfo)
		{
			OnItemClicked(mAllRoleDataList.get_Item(index), index, isInit: true);
		}
	}

	private void ClearCellControllers()
	{
		if (mAllCellCtrlList != null)
		{
			foreach (FiringRoleListLayoutLoopCell mAllCellCtrl in mAllCellCtrlList)
			{
				mAllCellCtrl.ClearData();
			}
			CollectionPool<List<FiringRoleListLayoutLoopCell>, FiringRoleListLayoutLoopCell>.Release(mAllCellCtrlList);
			mAllCellCtrlList = null;
		}
		monoData.scrollListRetract.Clear();
	}

	private void OnItemClicked(FiringRangeSwitchRoleData data, int index, bool isInit)
	{
		if (data == null)
		{
			return;
		}
		Entity entity = PawnUtil.LocalPlayerEntity(MonoSingleton<UIViewManager>.Instance.GetWorld());
		if (entity == null)
		{
			CSnapLogInstance.Error("[FiringRange][SwitchRole]OnItemClicked Error!!! Local Player Is Null!!!");
			return;
		}
		if (!isInit)
		{
			entity.GetComponent<StandalonePlayerDataComponent, Game>().SelectRoleInfo = data.CachedRoleInfo;
			MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IMessageSystem>("MessageService").DoBroadCast(5000u, data.CachedRoleInfo.RoleId);
		}
		monoData.scrollListRetract.SetSelect(index);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoFiringRangeSwitchRolePanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnConfirm.onClick.AddListener(CloseSelf);
	}

	protected override void RemoveListeners()
	{
		monoData.btnConfirm.onClick.RemoveListener(CloseSelf);
	}
}
