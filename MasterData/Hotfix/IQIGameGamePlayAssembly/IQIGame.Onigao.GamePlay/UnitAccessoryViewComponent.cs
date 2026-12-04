using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UnitAccessoryViewComponent : TComponent
{
	private UnitView _unit;

	private readonly List<BattleSceneEntityView> _accessories = new List<BattleSceneEntityView>();

	protected override void OnDispose()
	{
		List<BattleSceneEntityView> list = ListPool<BattleSceneEntityView>.Get();
		list.AddRange(_accessories);
		_accessories.Clear();
		foreach (BattleSceneEntityView item in list)
		{
			item.Put();
		}
		ListPool<BattleSceneEntityView>.Put(list);
	}

	public override void OnCreate(TEntity entity)
	{
		_unit = entity as UnitView;
	}

	public void Initialize()
	{
		if (_unit == null)
		{
			return;
		}
		BattleViewBindPointComponent component = _unit.GetComponent<BattleViewBindPointComponent>(ETComponentType.BattleViewBindPointComponent);
		List<int> accessories = _unit.accessories;
		if (accessories == null)
		{
			return;
		}
		foreach (int item in accessories)
		{
			AddAccessory(item, component).Forget();
		}
	}

	private async UniTaskVoid AddAccessory(int cid, BattleViewBindPointComponent bindComp)
	{
		CfgSkinAccessory rConfig = TableCenter.skinAccessory.Get(cid);
		BattleSceneEntityView rEntity = ManagerCenter.Entity.Get(rConfig.EntityAsset_fullPath, 5) as BattleSceneEntityView;
		_accessories.Add(rEntity);
		if (await rEntity.Load() == EntityLoadState.Error)
		{
			if (_accessories.Remove(rEntity))
			{
				rEntity.Put();
			}
		}
		else if (_accessories.Contains(rEntity))
		{
			int bindPointByAccessoriesType = APICommon.GetBindPointByAccessoriesType((AccessoryType)rConfig.BodyParts);
			Transform bindPoint = bindComp.GetBindPoint(bindPointByAccessoriesType);
			if ((bool)rEntity.transform)
			{
				rEntity.transform.SetParent(bindPoint);
				rEntity.transform.localScale = Vector3.one;
				rEntity.transform.localPosition = Vector3.zero;
				rEntity.transform.localRotation = Quaternion.identity;
				rEntity.transform.SetLayer(7);
			}
		}
	}
}
