using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldItemMoveSystem : ISystem, IClass, IUpdate, ITransmit
{
	private EntityHandle m_EntityHandle;

	private ItemMoveNavigator m_Navigator;

	private ItemMoveEngine m_MoveEngine;

	private int m_IdGenerator;

	private Dictionary<int, ItemMoveNavigator> m_ExtraNavigator = new Dictionary<int, ItemMoveNavigator>();

	private Dictionary<int, ItemMoveEngine> m_ExtraMoveEngine = new Dictionary<int, ItemMoveEngine>();

	private TransformModifier m_TransformModifier;

	private SimulateModify m_SimulateModify;

	private Dictionary<int, Constrainter> m_Contrainters = new Dictionary<int, Constrainter>();

	private Dictionary<int, Action<bool>> m_MoveDoneCB = new Dictionary<int, Action<bool>>();

	private List<int> m_RemoveList = new List<int>();

	private AliveEntity m_Entity => m_EntityHandle?.GetEntity<AliveEntity>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public string className { get; set; } = "WorldItemMoveSystem";

	public bool isUpdateFrameAble { get; } = true;

	public void OnReset()
	{
		StopMove(-1, success: false, "SystemReset");
		if (m_ExtraNavigator.Count > 0)
		{
			foreach (int item in m_ExtraNavigator.Keys.ToList())
			{
				StopMove(item, success: false, "SystemReset");
			}
		}
		m_MoveDoneCB.Clear();
		ClassManager.Free(m_TransformModifier);
		m_TransformModifier = null;
		ClassManager.Free(m_SimulateModify);
		m_SimulateModify = null;
		foreach (Constrainter value in m_Contrainters.Values)
		{
			ClassManager.Free(value);
		}
		m_Contrainters.Clear();
		m_RemoveList.Clear();
		m_EntityHandle = null;
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		m_EntityHandle = entity;
		m_TransformModifier = ClassManager.Get<TransformModifier>();
		m_TransformModifier.Init(ItemMoveConst.ETransformModifyType.SetPosition, m_EntityHandle);
		m_SimulateModify = ClassManager.Get<SimulateModify>();
		m_SimulateModify.Init(m_EntityHandle);
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.WorldItemStartMove:
		{
			CommonArgs commonArgs = args as CommonArgs;
			bool valueOrDefault = commonArgs.GetValueOrDefault(ItemMoveConst.IS_MAIN, defaultT: true);
			ItemMoveConst.EMoveNavigatorType value7 = commonArgs.GetValue<ItemMoveConst.EMoveNavigatorType>(ItemMoveConst.NAVIGATOR_TYPE);
			NavigateInitData value8 = commonArgs.GetValue<NavigateInitData>(ItemMoveConst.NAVIGATOR_DATA);
			ItemMoveConst.EItemMoveEngineType value9 = commonArgs.GetValue<ItemMoveConst.EItemMoveEngineType>(ItemMoveConst.ENGINE_TYPE);
			MoveEngineInitData value10 = commonArgs.GetValue<MoveEngineInitData>(ItemMoveConst.ENGINE_DATA);
			Action<bool> value11 = commonArgs.GetValue<Action<bool>>(ItemMoveConst.MOVE_DONE_CB);
			ItemMoveNavigator itemMoveNavigator = CreateNavigator(value7, value8);
			ItemMoveEngine itemMoveEngine = CreateEngine(value9, value10);
			if (valueOrDefault)
			{
				StopMove(-1, success: false, "ReplacedByStartMove");
				m_Navigator = itemMoveNavigator;
				m_MoveEngine = itemMoveEngine;
				m_MoveDoneCB.set_Item(-1, value11);
				commonArgs.SetValue(ItemMoveConst.MOVE_ID, -1);
				if (m_MoveEngine is SimulateMoveEngine)
				{
					m_SimulateModify.Connect();
				}
			}
			else
			{
				m_ExtraNavigator.set_Item(m_IdGenerator, itemMoveNavigator);
				m_ExtraMoveEngine.set_Item(m_IdGenerator, itemMoveEngine);
				commonArgs.SetValue(ItemMoveConst.MOVE_ID, m_IdGenerator);
				m_MoveDoneCB.set_Item(m_IdGenerator, value11);
				m_IdGenerator++;
			}
			if (value7 == ItemMoveConst.EMoveNavigatorType.PolyLine)
			{
				_ = 1;
			}
			break;
		}
		case ETransmitType.WorldItemStopMove:
		{
			int value3 = (args as CommonArgs).GetValue<int>(ItemMoveConst.MOVE_ID);
			StopMove(value3, success: false, "StopMoveTransmit");
			Macro.IsAirTravel = false;
			break;
		}
		case ETransmitType.WorldItemStopAllMove:
			StopMove(-1, success: false, "StopAllMoveTransmit");
			if (m_ExtraNavigator.Count > 0)
			{
				foreach (int item in m_ExtraNavigator.Keys.ToList())
				{
					StopMove(item, success: false, "StopAllMoveTransmit");
				}
			}
			Macro.IsAirTravel = false;
			break;
		case ETransmitType.WorldItemAddContrainter:
		{
			CommonArgs obj = args as CommonArgs;
			ItemMoveConst.ConstraintType value4 = obj.GetValue<ItemMoveConst.ConstraintType>(ItemMoveConst.CONSTRAINTER_TYPE);
			ConstrainterData value5 = obj.GetValue<ConstrainterData>(ItemMoveConst.CONSTRAINTER_DATA);
			Constrainter value6 = CreateConstrainter(value4, value5);
			m_Contrainters.set_Item(m_IdGenerator, value6);
			obj.SetValue(ItemMoveConst.CONSTRAINTER_ID, m_IdGenerator);
			m_IdGenerator++;
			break;
		}
		case ETransmitType.WorldItemRemoveContrainter:
		{
			int value = (args as CommonArgs).GetValue<int>(ItemMoveConst.CONSTRAINTER_ID);
			if (m_Contrainters.Remove(value, out var value2))
			{
				ClassManager.Free(value2);
			}
			break;
		}
		}
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		if (m_MoveEngine != null && m_Navigator != null && m_Entity != null && m_Entity.data.active)
		{
			Tick(deltaTime);
		}
	}

	private void Tick(float dTime)
	{
		Vector3 vector = Vector3.zero;
		Vector3 vector2 = Vector3.zero;
		_ = Quaternion.identity;
		WorldNavigateGpsInfo gpsInfo = GetGpsInfo();
		m_Navigator.Update(gpsInfo, dTime);
		m_MoveEngine.Update(dTime);
		if (m_MoveEngine is SimulateMoveEngine)
		{
			vector2 = m_MoveEngine.GetMoveVector(m_Navigator);
			foreach (Constrainter value in m_Contrainters.Values)
			{
				vector2 = value.ModifyDisplacement(m_Navigator, vector2, ItemMoveConst.ConstraintStage.Main);
			}
		}
		else
		{
			vector = m_MoveEngine.GetMoveVector(m_Navigator);
			foreach (Constrainter value2 in m_Contrainters.Values)
			{
				vector = value2.ModifyDisplacement(m_Navigator, vector, ItemMoveConst.ConstraintStage.Main);
			}
		}
		foreach (int key in m_ExtraNavigator.Keys)
		{
			ItemMoveNavigator itemMoveNavigator = m_ExtraNavigator.get_Item(key);
			ItemMoveEngine itemMoveEngine = m_ExtraMoveEngine.get_Item(key);
			itemMoveNavigator.Update(gpsInfo, dTime);
			itemMoveEngine.Update(dTime);
			if (itemMoveEngine is SimulateMoveEngine)
			{
				vector2 += itemMoveEngine.GetMoveVector(itemMoveNavigator);
			}
			else
			{
				vector += itemMoveEngine.GetMoveVector(itemMoveNavigator);
			}
		}
		m_SimulateModify.ApplySimulateDir(vector2);
		m_TransformModifier.ApplyMoveVector(vector, dTime);
		m_TransformModifier.ApplyRotation(Quaternion.LookRotation(vector.toXZ()));
		Vector3 zero = Vector3.zero;
		foreach (Constrainter value3 in m_Contrainters.Values)
		{
			zero += value3.TickAndGetDisplacement(dTime);
		}
		m_TransformModifier.ApplyMoveVector(zero, dTime);
		if (m_MoveEngine.IsCompleted(m_Navigator))
		{
			m_RemoveList.Add(-1);
		}
		foreach (int key2 in m_ExtraMoveEngine.Keys)
		{
			ItemMoveEngine itemMoveEngine2 = m_ExtraMoveEngine.get_Item(key2);
			ItemMoveNavigator navigator = m_ExtraNavigator.get_Item(key2);
			if (itemMoveEngine2.IsCompleted(navigator))
			{
				m_RemoveList.Add(key2);
			}
		}
		foreach (int remove in m_RemoveList)
		{
			StopMove(remove, success: true, "NavigatorCompleted");
		}
		m_RemoveList.Clear();
	}

	private ItemMoveNavigator CreateNavigator(ItemMoveConst.EMoveNavigatorType type, NavigateInitData data)
	{
		ItemMoveNavigator itemMoveNavigator = null;
		WorldNavigateGpsInfo gpsInfo = GetGpsInfo();
		switch (type)
		{
		case ItemMoveConst.EMoveNavigatorType.PolyLine:
			itemMoveNavigator = ClassManager.Get<PolyLineNavigator>();
			break;
		case ItemMoveConst.EMoveNavigatorType.PolyLineWithNavMesh:
			itemMoveNavigator = ClassManager.Get<PolyLineNavigatorWithNavMesh>();
			break;
		}
		itemMoveNavigator.Init(gpsInfo, data);
		return itemMoveNavigator;
	}

	private ItemMoveEngine CreateEngine(ItemMoveConst.EItemMoveEngineType type, MoveEngineInitData data)
	{
		ItemMoveEngine itemMoveEngine = null;
		GetGpsInfo();
		switch (type)
		{
		case ItemMoveConst.EItemMoveEngineType.MoveByTime:
			itemMoveEngine = ClassManager.Get<LerpMoveEngine>();
			break;
		case ItemMoveConst.EItemMoveEngineType.Simulate:
			itemMoveEngine = ClassManager.Get<SimulateMoveEngine>();
			break;
		}
		itemMoveEngine.Init(data);
		return itemMoveEngine;
	}

	private Constrainter CreateConstrainter(ItemMoveConst.ConstraintType type, ConstrainterData data)
	{
		Constrainter constrainter = null;
		if (type == ItemMoveConst.ConstraintType.OrbitFixed)
		{
			constrainter = ClassManager.Get<OrbitConstrainter>();
		}
		constrainter.Init(m_EntityHandle, data);
		return constrainter;
	}

	private void StopMove(int moveId = -1, bool success = true, string reason = "Unspecified")
	{
		if (moveId == -1 && m_Navigator is PolyLineNavigator)
		{
			_ = m_MoveEngine is SimulateMoveEngine;
		}
		if (moveId == -1)
		{
			if (m_Navigator != null)
			{
				ClassManager.Free(m_Navigator);
			}
			m_Navigator = null;
			if (m_MoveEngine != null)
			{
				if (m_MoveEngine is SimulateMoveEngine)
				{
					m_SimulateModify.Disconnect();
				}
				ClassManager.Free(m_MoveEngine);
			}
			m_MoveEngine = null;
		}
		else
		{
			if (m_ExtraNavigator.Remove(moveId, out var value))
			{
				ClassManager.Free(value);
			}
			if (m_ExtraMoveEngine.Remove(moveId, out var value2))
			{
				ClassManager.Free(value2);
			}
		}
		OnMoveCompleted(moveId, success);
	}

	private void OnMoveCompleted(int id, bool success)
	{
		if (m_MoveDoneCB.Remove(id, out var value))
		{
			value?.Invoke(success);
		}
	}

	private WorldNavigateGpsInfo GetGpsInfo()
	{
		if (m_Entity != null)
		{
			return new WorldNavigateGpsInfo
			{
				CurrentPos = m_Entity.transform.position,
				CurrentRotation = m_Entity.transform.rotation,
				CurrentVelocity = ((m_Entity.characterMovement != null) ? m_Entity.characterMovement.velocity : Vector3.zero),
				EntityId = m_Entity.data.entityId
			};
		}
		return default;
	}

	public void OnLateUpdate()
	{
	}
}
