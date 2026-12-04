#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class WeaponFSM
{
	protected Entity WeaponEntity;

	protected World AttachedWorld;

	protected CombatActorWeapon AttachedCombatActorWeapon;

	private List<WeaponLayerFSM> LayerFsms;

	public WeaponFSM(World world)
	{
		AttachedWorld = world;
		LayerFsms = new List<WeaponLayerFSM>(2);
		for (int i = 0; i < LayerFsms.Count; i++)
		{
			LayerFsms[i] = new WeaponLayerFSM();
			LayerFsms[i].EnableLog(CustomFSMCfg.EnableFSMLOG, WeaponEntity.ID);
		}
	}

	public void Initialize(Entity weaponEntity, CombatActorWeapon combatActorWeapon)
	{
		WeaponEntity = weaponEntity;
		AttachedCombatActorWeapon = combatActorWeapon;
		InitializeAllStates();
	}

	protected virtual void InitializeAllStates()
	{
	}

	public void OnClear()
	{
		(GetLayerFsm(EWeaponLayer.BaseLayer)?.ActiveState as WeaponFSMState_Base)?.OnClear();
		(GetLayerFsm(EWeaponLayer.UpperAdditiveLayer)?.ActiveState as WeaponFSMState_Base)?.OnClear();
	}

	public WeaponLayerFSM? GetLayerFsm(EWeaponLayer layer)
	{
		return GetLayerFsm((int)layer);
	}

	public WeaponLayerFSM? GetLayerFsm(int index)
	{
		if (index <= LayerFsms.Count - 1)
		{
			return LayerFsms[index];
		}
		return null;
	}

	public void Init()
	{
		for (int i = 0; i < LayerFsms.Count; i++)
		{
			LayerFsms[i].Init();
		}
	}

	public void OnLogic(float deltaTime)
	{
		for (int i = 0; i < LayerFsms.Count; i++)
		{
			LayerFsms[i].OnLogic(deltaTime);
		}
	}

	public void SetLayerFSMList(List<WeaponLayerFSM> layerFsms)
	{
		if (layerFsms != null && layerFsms.Count > 2)
		{
			Log.Error("layerFsms.Count > EWeaponLayer.WeaponLayerMax");
		}
		LayerFsms = layerFsms;
	}
}
