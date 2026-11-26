using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Managers.Avatar;
using Lens.Gameplay.Managers.Avatar.CharacterSystem;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class WeaponSystem : ISystem, IClass, IUpdate, ITransmit
{
	private EntityHandle m_aliveEntity;

	private AliveData m_aliveData;

	private List<WeaponFollow> m_weaponList = new List<WeaponFollow>();

	private DynamicCharacterAvatar avatar;

	private int m_weaponDefaultId;

	private List<string> tempWeaponPathStrList = new List<string>();

	public string className { get; set; } = "WeaponSystem";

	public bool isUpdateFrameAble { get; } = true;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public void OnReset()
	{
		foreach (WeaponFollow weapon in m_weaponList)
		{
			weapon.RestoreOriginalLayers();
			ClassManager.Free(weapon);
		}
		avatar?.CharacterDnaUpdated.RemoveListener(InitWeapon);
		m_weaponList.Clear();
		m_aliveData = null;
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		m_aliveEntity = entity;
		AliveEntity entity2 = m_aliveEntity.GetEntity<AliveEntity>();
		m_aliveData = entity2.data;
		avatar = entity2.model.Get<DynamicCharacterAvatar>();
		if (avatar != null)
		{
			if (avatar.isComplete)
			{
				InitWeapon();
			}
			else
			{
				avatar.CharacterDnaUpdated.AddListener(InitWeapon);
			}
		}
		else
		{
			InitWeapon(null);
		}
	}

	public void InitWeapon(AvatarData avatar)
	{
		InitWeapon();
	}

	private List<string> GetWeaponPathList()
	{
		WeaponSkinHelper.GetWeaponPathList(m_aliveData, m_weaponDefaultId, tempWeaponPathStrList);
		return tempWeaponPathStrList;
	}

	public void InitWeapon()
	{
		if (m_aliveData.entityType == EEntityType.Hero)
		{
			m_weaponDefaultId = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(AzurWorld.heroMgr.GetUsingClothingId(m_aliveData.UUID, m_aliveData.configId)).weaponDefault;
			if (m_weaponDefaultId > 0)
			{
				List<string> weaponPathList = GetWeaponPathList();
				for (int i = 0; i < weaponPathList.Count; i++)
				{
					AddWeapon(m_weaponDefaultId, i, weaponPathList.get_Item(i));
				}
			}
		}
		else
		{
			if (!(m_aliveData is MonsterData { config: { weaponDefault: var weaponDefault } }))
			{
				return;
			}
			m_weaponDefaultId = weaponDefault;
			if (weaponDefault > 0)
			{
				TDWeapon data = TDBaseTable<TDWeaponTable, TDWeapon, int>.GetData(weaponDefault);
				for (int j = 0; j < data.GetAvatar().Count; j++)
				{
					AddWeapon(weaponDefault, j, data.GetAvatar().get_Item(j).get_Item(0));
				}
			}
		}
	}

	private void AddWeapon(int weaponId, int index, string avatarName, Action<ModelControl> callback = null)
	{
		WeaponFollow weaponFollow = ClassManager.Get<WeaponFollow>();
		weaponFollow.Initialize(m_aliveEntity, weaponId, index, avatarName, callback);
		m_weaponList.Add(weaponFollow);
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		foreach (WeaponFollow weapon in m_weaponList)
		{
			weapon.OnUpdate();
		}
	}

	public void OnLateUpdate()
	{
	}

	public WeaponFollow GetWeaponAnimator(string weaponAvatar)
	{
		foreach (WeaponFollow weapon in m_weaponList)
		{
			if (weapon.weaponAvatar == weaponAvatar)
			{
				return weapon;
			}
		}
		return null;
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.ChangeWeaponActive:
			HandleChangeWeaponActive(args as WeaponActiveTransmitArgs);
			break;
		case ETransmitType.ChangeModelToTimeline:
			if (m_aliveData.controlProperty.timelineTarget)
			{
				OtherChangeWeaponLayer(Macro.timeLineLayer);
			}
			else
			{
				ClearOtherChangeWeaponLayer();
			}
			break;
		case ETransmitType.ChangeWeaponFade:
			ChangeWeaponFade((args as GenericFloatTransmitArgs).value);
			break;
		case ETransmitType.AddWeapon:
			HandleAddOrRemoveWeapon(args as WeaponAdditionTransmitArgs);
			break;
		case ETransmitType.PlayWeaponAnimation:
			HandlePlayWeaponAnimation(args as WeaponAnimationTransmitArgs);
			break;
		case ETransmitType.ChangeWeaponBindPoint:
			HandleChangeWeaponBindPoint(args as WeaponChangeBindPointTransmitArgs);
			break;
		case ETransmitType.ChangeModelActiveState:
		{
			AliveEntity entity = m_aliveEntity.GetEntity<AliveEntity>();
			ChangeModelActiveState(entity.data.controlProperty.show);
			break;
		}
		}
	}

	private void HandleChangeWeaponActive(WeaponActiveTransmitArgs args)
	{
		if (args.weaponId > 0)
		{
			foreach (WeaponFollow weapon in m_weaponList)
			{
				if (weapon.weaponId == args.weaponId)
				{
					weapon.SetWeaponActiveState(args.show, args.hideEffect);
				}
			}
			return;
		}
		if (args.weaponIndex == 0)
		{
			foreach (WeaponFollow weapon2 in m_weaponList)
			{
				EEntityType entityType = m_aliveData.entityType;
				if (entityType == EEntityType.Hero || entityType == EEntityType.Monster)
				{
					if (args.show && weapon2.weaponId == m_weaponDefaultId)
					{
						weapon2.SetWeaponActiveState(args.show, args.hideEffect);
					}
					else
					{
						weapon2.SetWeaponActiveState(operateShow: false, args.hideEffect);
					}
				}
				else
				{
					weapon2.SetWeaponActiveState(args.show, args.hideEffect);
				}
			}
			return;
		}
		m_weaponList.get_Item(args.weaponIndex - 1)?.SetWeaponActiveState(args.show, args.hideEffect);
	}

	private void OtherChangeWeaponLayer(int layer)
	{
		foreach (WeaponFollow weapon in m_weaponList)
		{
			weapon.OtherChangeLayer(layer);
		}
	}

	private void ClearOtherChangeWeaponLayer()
	{
		foreach (WeaponFollow weapon in m_weaponList)
		{
			weapon.ClearOtherChangeLayer();
		}
	}

	private void ChangeWeaponFade(float fadeValue)
	{
		foreach (WeaponFollow weapon in m_weaponList)
		{
			weapon.SetFade(fadeValue);
		}
	}

	private void HandleAddOrRemoveWeapon(WeaponAdditionTransmitArgs args)
	{
		if (args.add)
		{
			bool flag = false;
			for (int i = 0; i < m_weaponList.Count; i++)
			{
				if (m_weaponList.get_Item(i).weaponId == args.weaponId)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				TDWeapon data = TDBaseTable<TDWeaponTable, TDWeapon, int>.GetData(args.weaponId);
				for (int j = 0; j < data.GetAvatar().Count; j++)
				{
					AddWeapon(args.weaponId, j, data.GetAvatar().get_Item(j).get_Item(0), args.callback);
				}
			}
			return;
		}
		for (int num = m_weaponList.Count - 1; num >= 0; num--)
		{
			if (m_weaponList.get_Item(num).weaponId == args.weaponId)
			{
				ClassManager.Free(m_weaponList.get_Item(num));
				m_weaponList.Remove(m_weaponList.get_Item(num));
			}
		}
	}

	private void HandlePlayWeaponAnimation(WeaponAnimationTransmitArgs args)
	{
		for (int i = 0; i < m_weaponList.Count; i++)
		{
			if (m_weaponList.get_Item(i).weaponId == args.weaponId)
			{
				m_weaponList.get_Item(i).PlayWeaponAnimation(args.animationName);
			}
		}
	}

	private void HandleChangeWeaponBindPoint(WeaponChangeBindPointTransmitArgs args)
	{
		m_weaponList.get_Item(args.weaponIndex)?.ChangeWeaponBindPoint(args.reset, args.bindPoint);
	}

	private void ChangeModelActiveState(bool visible)
	{
		foreach (WeaponFollow weapon in m_weaponList)
		{
			weapon.SetWeaponActiveState(visible, hideEffect: false, WeaponFollow.WeaponVisibleLayer.EntityShow);
		}
	}
}
