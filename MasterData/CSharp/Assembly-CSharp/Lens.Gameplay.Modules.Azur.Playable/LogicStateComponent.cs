using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur.CommonUnitState;

namespace Lens.Gameplay.Modules.Azur.Playable;

public class LogicStateComponent : BaseObjectComponent, IUnitStateOwner
{
	private ECommonUnitStateType m_CurrentState;

	private BaseLogicStateHandler m_StateHandler;

	public event Action<ECommonUnitStateType> EventOnUnitStateChange;

	protected override void OnEntityCreated(PlayableObject playableObject)
	{
		m_StateHandler?.ChangeState(m_CurrentState, immediately: true);
	}

	protected override void OnCreate()
	{
		base.OnCreate();
		int spawnerID = BelongObject.SpawnerID;
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerID);
		if (data == null)
		{
			MJLog.LogError("玩法子对象{0}找不到Spawner{1}的配置。", BelongObject.id, spawnerID, ELogModule.Playable);
			return;
		}
		m_CurrentState = (BelongObject.Complete ? ECommonUnitStateType.Complete : ECommonUnitStateType.Init);
		EWorldObjectType objectType = data.GetObjectType();
		if (objectType == EWorldObjectType.PuzzleItem || objectType == EWorldObjectType.Item || objectType == EWorldObjectType.RepairItem || objectType == EWorldObjectType.PetPuzzleAttrItem || objectType == EWorldObjectType.PetPuzzleTalkItem || objectType == EWorldObjectType.PlatformItem || objectType == EWorldObjectType.PuzzleChestItem || objectType == EWorldObjectType.RepairVehicleItem)
		{
			m_StateHandler = ClassManager.Get<WorldItemLogicStateHandler>();
			m_StateHandler.Bind(this);
		}
		m_StateHandler?.ChangeState(m_CurrentState, immediately: true);
	}

	protected override void OnDispose()
	{
		if (m_StateHandler != null)
		{
			ClassManager.Free(m_StateHandler);
			m_StateHandler = null;
		}
		base.OnDispose();
	}

	public ECommonUnitStateType GetCurrentStateType()
	{
		return m_CurrentState;
	}

	public void ChangeUnitState(ECommonUnitStateType stateType)
	{
		m_CurrentState = stateType;
		EventOnUnitStateChange?.Invoke(stateType);
		m_StateHandler?.ChangeState(stateType);
	}

	public void RegisterStateChange(Action<ECommonUnitStateType> callback)
	{
		EventOnUnitStateChange -= callback;
		EventOnUnitStateChange += callback;
	}

	public void UnregisterStateChange(Action<ECommonUnitStateType> callback)
	{
		EventOnUnitStateChange -= callback;
	}
}
