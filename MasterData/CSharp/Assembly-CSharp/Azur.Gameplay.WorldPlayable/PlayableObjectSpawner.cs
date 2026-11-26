using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableObjectSpawner : PlayableObjectBase
{
	public class SealedUnitEventRegister : IClass
	{
		internal enum EEventRegisterType
		{
			None,
			InstanceCreate,
			InstanceDestroy
		}

		internal PlayableObjectSpawner spawner;

		public uint objIndex { get; set; }

		public int version { get; set; }

		internal EEventRegisterType registerType { get; private set; }

		public Action<AzurUnitInstanceComponentBase> unitInstanceCompCallback { get; private set; }

		public void OnReset()
		{
			registerType = EEventRegisterType.None;
			unitInstanceCompCallback = null;
			spawner = null;
		}

		public void RegisterInstanceCreateCallback(Action<AzurUnitInstanceComponentBase> callback)
		{
			if (spawner != null && registerType == EEventRegisterType.None)
			{
				registerType = EEventRegisterType.InstanceCreate;
				unitInstanceCompCallback = callback;
				if (TryRegisterInstanceCreateCb())
				{
					SelfDispose();
					return;
				}
				spawner.OnAzurUnitCreated -= OnAzurUnitCreated;
				spawner.OnAzurUnitCreated += OnAzurUnitCreated;
			}
		}

		public void RegisterInstanceDestroyCallback(Action<AzurUnitInstanceComponentBase> callback)
		{
			if (spawner != null && registerType == EEventRegisterType.None)
			{
				registerType = EEventRegisterType.InstanceDestroy;
				unitInstanceCompCallback = callback;
				if (TryRegisterInstanceDestroyCb())
				{
					SelfDispose();
					return;
				}
				spawner.OnAzurUnitCreated -= OnAzurUnitCreated;
				spawner.OnAzurUnitCreated += OnAzurUnitCreated;
			}
		}

		private void OnAzurUnitCreated(PlayableObjectSpawner unit)
		{
			switch (registerType)
			{
			case EEventRegisterType.InstanceCreate:
				TryRegisterInstanceCreateCb();
				break;
			case EEventRegisterType.InstanceDestroy:
				TryRegisterInstanceDestroyCb();
				break;
			}
			SelfDispose();
		}

		private bool TryRegisterInstanceCreateCb()
		{
			if (registerType != EEventRegisterType.InstanceCreate)
			{
				return false;
			}
			if (unitInstanceCompCallback == null)
			{
				return true;
			}
			AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = spawner?.sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
			if (azurUnitInstanceComponentBase != null)
			{
				azurUnitInstanceComponentBase.EventOnInstanceCreated -= unitInstanceCompCallback;
				azurUnitInstanceComponentBase.EventOnInstanceCreated += unitInstanceCompCallback;
				return true;
			}
			return false;
		}

		private bool TryRegisterInstanceDestroyCb()
		{
			if (registerType != EEventRegisterType.InstanceDestroy)
			{
				return false;
			}
			if (unitInstanceCompCallback == null)
			{
				return true;
			}
			AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = spawner?.sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
			if (azurUnitInstanceComponentBase != null)
			{
				azurUnitInstanceComponentBase.EventOnInstanceDestroy -= unitInstanceCompCallback;
				azurUnitInstanceComponentBase.EventOnInstanceDestroy += unitInstanceCompCallback;
				return true;
			}
			return false;
		}

		private void SelfDispose()
		{
			if (spawner != null)
			{
				spawner.RemoveSealedUnitEventRegister(this);
			}
			if (spawner != null)
			{
				ClassManager.Free(this);
			}
		}
	}

	private List<AzurUnitComponentBase> m_AddedSealedUnitComponents = new List<AzurUnitComponentBase>();

	private List<SealedUnitEventRegister> m_SealedUnitEventRegisters = new List<SealedUnitEventRegister>();

	public AzurUnit sealedUnit { get; private set; }

	public TDWorldSpawner spawnerTpl { get; private set; }

	public IReadOnlyList<AzurUnitComponentBase> addedSealedUnitComponents => m_AddedSealedUnitComponents;

	public IReadOnlyList<SealedUnitEventRegister> sealedUnitEventRegisters => m_SealedUnitEventRegisters;

	public event Action<PlayableObjectSpawner> OnAzurUnitCreated;

	public event Action<PlayableObjectSpawner> OnAzurUnitRemove;

	protected override void OnCreate(VarList varlist = null)
	{
		m_AddedSealedUnitComponents.Clear();
		base.OnCreate(varlist);
	}

	protected override void OnDispose(VarList varlist = null)
	{
		m_AddedSealedUnitComponents.Clear();
		OnAzurUnitCreated = null;
		OnAzurUnitRemove = null;
		sealedUnit = null;
		spawnerTpl = default;
		DisposeAllSealedUnitEventRegisters();
		base.OnDispose(varlist);
	}

	protected override void OnSetIgnoreAoi()
	{
		if (sealedUnit != null)
		{
			sealedUnit.GetComponent<AzurUnitInstanceComponentBase>()?.RefreshIgnoreAoi();
		}
	}

	protected override void InitConfigDataOnCreate()
	{
		if (Cfg == null || Cfg.spawnerId == 0)
		{
			MJLog.LogError("玩法Spawner子对象找不到配置或spawnerId为0,创建失败", ELogModule.Playable);
			return;
		}
		spawnerTpl = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(Cfg.spawnerId);
		if (spawnerTpl == null)
		{
			MJLog.LogError("玩法Spawner子对象找不到配置spawnerId{0}对应的spawner配置!创建失败", Cfg.spawnerId, ELogModule.Playable);
		}
	}

	protected override void AddComponentsOnCreate()
	{
		base.AddComponentsOnCreate();
		TryAddUnitCreateComponent();
	}

	public override bool CheckScan()
	{
		if (sealedUnit != null)
		{
			return sealedUnit.GetComponent<AzurUnitCheckScanComponent>().CheckCanScan();
		}
		return false;
	}

	public override Vector3 GetWorldPosition()
	{
		if (sealedUnit != null)
		{
			AzurUnitInstanceComponentBase component = sealedUnit.GetComponent<AzurUnitInstanceComponentBase>();
			if (component != null && component.TryGetWorldPosition(out var pos))
			{
				return pos;
			}
		}
		return base.GetWorldPosition();
	}

	public override Quaternion GetWorldRotation()
	{
		if (sealedUnit != null)
		{
			AzurUnitInstanceComponentBase component = sealedUnit.GetComponent<AzurUnitInstanceComponentBase>();
			if (component != null && component.TryGetWorldRotation(out var rot))
			{
				return rot;
			}
		}
		return base.GetWorldRotation();
	}

	internal virtual bool TryAddUnitCreateComponent()
	{
		if (spawnerTpl == null)
		{
			return false;
		}
		switch ((EWorldObjectType)spawnerTpl.objectType)
		{
		case EWorldObjectType.Npc:
		case EWorldObjectType.NpcKiBo:
		case EWorldObjectType.Item:
		case EWorldObjectType.Environment:
		case EWorldObjectType.PuzzleItem:
		case EWorldObjectType.PuzzleChestItem:
		case EWorldObjectType.Chest:
		case EWorldObjectType.ChestWooden:
		case EWorldObjectType.ChestSilver:
		case EWorldObjectType.ChestIron:
		case EWorldObjectType.ChestGold:
		case EWorldObjectType.CollisionAirWall:
		case EWorldObjectType.CommonAirWall:
		case EWorldObjectType.PetPuzzleAttrItem:
		case EWorldObjectType.PetPuzzleTalkItem:
		case EWorldObjectType.Wumi:
		case EWorldObjectType.GuideNavigator:
			AddComponent<WorldUnitCreateComponent>();
			break;
		case EWorldObjectType.PlayableBreakableItem:
			AddComponent<WorldUnitCreateComponent>();
			break;
		case EWorldObjectType.FixedEnemies:
		case EWorldObjectType.RandomEnemies:
		case EWorldObjectType.AffixBoss:
			AddComponent<EnemyGroupUnitCreateComponent>();
			break;
		default:
			MJLog.LogError("玩法spawner子对象创建unit失败,玩法id:{0}, spawnerId:{1}对应的大世界类型{2}尚不支持，创建失败", (belongUnit == null) ? (-1) : belongUnit.id, spawnerTpl.id, (EWorldObjectType)spawnerTpl.objectType, ELogModule.Playable);
			return false;
		}
		return true;
	}

	internal void SetAzurUnit(AzurUnit unit)
	{
		if (sealedUnit == unit)
		{
			return;
		}
		if (sealedUnit != null && unit != null)
		{
			MJLog.LogError("玩法子对象封装的azurUnit在设置前未清理！", ELogModule.Playable);
			return;
		}
		if (unit == null)
		{
			OnAzurUnitRemove?.Invoke(this);
		}
		sealedUnit = unit;
	}

	internal void TriggerAzurUnitCreateAction()
	{
		OnAzurUnitCreated?.Invoke(this);
	}

	internal T AddComponentToSealedUnit<T>() where T : AzurUnitComponentBase
	{
		if (sealedUnit != null)
		{
			T val = sealedUnit.AddComponent<T>();
			if (val != null)
			{
				m_AddedSealedUnitComponents.Add(val);
				val.SetPlayableObject(this);
			}
			return val;
		}
		return null;
	}

	internal void RemoveComponentFromSealedUnit<T>(T targetComp = null) where T : AzurUnitComponentBase
	{
		if (sealedUnit != null)
		{
			T component = sealedUnit.GetComponent<T>();
			if (component != null)
			{
				targetComp = component;
				sealedUnit.RemoveComponent<T>();
			}
		}
		int num = m_AddedSealedUnitComponents.IndexOf(targetComp);
		if (num >= 0)
		{
			m_AddedSealedUnitComponents.RemoveAt(num);
		}
	}

	internal void RemoveAllAddedComponentFromSealedUnit()
	{
		if (sealedUnit == null)
		{
			return;
		}
		foreach (AzurUnitComponentBase addedSealedUnitComponent in m_AddedSealedUnitComponents)
		{
			sealedUnit.RemoveComponent(addedSealedUnitComponent);
		}
		m_AddedSealedUnitComponents.Clear();
	}

	public void RemoveSealedUnitEventRegister(SealedUnitEventRegister register)
	{
		if (register != null && m_SealedUnitEventRegisters.Remove(register))
		{
			ClassManager.Free(register);
		}
	}

	public SealedUnitEventRegister GetSealedUnitEventRegister()
	{
		SealedUnitEventRegister sealedUnitEventRegister = ClassManager.Get<SealedUnitEventRegister>();
		sealedUnitEventRegister.spawner = this;
		m_SealedUnitEventRegisters.Add(sealedUnitEventRegister);
		return sealedUnitEventRegister;
	}

	private void DisposeAllSealedUnitEventRegisters()
	{
		foreach (SealedUnitEventRegister sealedUnitEventRegister in m_SealedUnitEventRegisters)
		{
			ClassManager.Free(sealedUnitEventRegister);
		}
		m_SealedUnitEventRegisters.Clear();
	}
}
