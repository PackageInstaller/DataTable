using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Units.World;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldPuzzleSystem : ISystem, IClass, ITransmit
{
	private EntityHandle m_EntityHandle;

	private PuzzleDamageTrigger m_PuzzleDamageTrigger;

	private RangeEnterTrigger m_RangeEnterTrigger;

	private bool m_IsInRange;

	private bool m_IsFinished;

	private bool m_IsShowHud = true;

	private bool m_IsForbidSkillTrigger;

	private bool m_IsPuzzleInteractable = true;

	private bool m_IsInPhotograph;

	public string className { get; set; } = "WorldPuzzleSystem";

	public bool isUpdateFrameAble { get; } = true;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public async UniTask Initialize(EntityHandle handle)
	{
		m_EntityHandle = handle;
		AddListener();
		InitPuzzleData();
		RefreshPuzzleState();
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type == ETransmitType.PuzzleOperate && args is WorldPuzzleOperateArgs worldPuzzleOperateArgs)
		{
			if (worldPuzzleOperateArgs.operateType == EWorldPuzzleOperateType.CloseSkillTrigger)
			{
				m_IsForbidSkillTrigger = true;
			}
			else if (worldPuzzleOperateArgs.operateType == EWorldPuzzleOperateType.OpenSkillTrigger)
			{
				m_IsForbidSkillTrigger = false;
			}
			else if (worldPuzzleOperateArgs.operateType == EWorldPuzzleOperateType.DisablePuzzleInteract)
			{
				m_IsForbidSkillTrigger = true;
				m_IsPuzzleInteractable = false;
				RefreshCanLock();
				RefreshHUD();
			}
			else if (worldPuzzleOperateArgs.operateType == EWorldPuzzleOperateType.EnablePuzzleInteract)
			{
				m_IsPuzzleInteractable = true;
				m_IsForbidSkillTrigger = false;
				RefreshCanLock();
				RefreshHUD();
			}
		}
	}

	public void OnReset()
	{
		RemoveListener();
		m_IsInRange = false;
		m_IsFinished = false;
		m_IsShowHud = true;
		m_IsForbidSkillTrigger = false;
		m_IsPuzzleInteractable = true;
	}

	private void OnTakgeDamage(VarList varList)
	{
		if (!m_IsForbidSkillTrigger)
		{
			m_EntityHandle.GetEntity<WorldItemEntity>().handler.InvokeOnPuzzleDamageHandler(varList);
		}
	}

	private void OnInRangeChange(bool isInRange)
	{
		if (m_IsInRange != isInRange)
		{
			m_IsInRange = isInRange;
			RefreshCanLock();
			RefreshHUD();
		}
	}

	private void OnStateCompleteChange(bool complete, int blood, int step)
	{
		RefreshPuzzleState();
	}

	private void OnWorldEvent(EWorldEvent id, VarList args)
	{
		RefreshPuzzleState();
	}

	private void OnPhotographEvent(EWorldEvent id, VarList args)
	{
		m_IsInPhotograph = id == EWorldEvent.OnEnterPhotograph;
		RefreshPuzzleState();
	}

	private void OnControllingEntitySwitch(EntityHandle lastEntity, EntityHandle nextEntity)
	{
		RefreshPuzzleState();
	}

	private void InitPuzzleData()
	{
		WorldItemEntity entity = m_EntityHandle.GetEntity<WorldItemEntity>();
		entity.data.SetCampType(ECampType.Monster);
		entity.data.SetCanBeCollisionChecked(b: true);
		entity.data.SetCollisionType(64);
		entity.data.banishProperty.SetCanBeSelected(b: true);
	}

	private void AddListener()
	{
		WorldItemEntity entity = m_EntityHandle.GetEntity<WorldItemEntity>();
		if (m_PuzzleDamageTrigger != null || m_RangeEnterTrigger != null)
		{
			MJLog.LogError("{0}的WordPuzzleSystem未正确清理", entity);
		}
		m_PuzzleDamageTrigger = ClassManager.Get<PuzzleDamageTrigger>();
		m_PuzzleDamageTrigger.Init(m_EntityHandle, EEntityType.Pet, EElementTag.Puzzle);
		m_PuzzleDamageTrigger.EventOnTakeDamage += OnTakgeDamage;
		m_RangeEnterTrigger = ClassManager.Get<RangeEnterTrigger>();
		m_RangeEnterTrigger.Init(m_EntityHandle, EEntityType.Hero);
		m_RangeEnterTrigger.EventOnInRangeChange += OnInRangeChange;
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(entity.data.worldUnitId);
		if (worldUnit != null)
		{
			WorldUnitStateComponent component = worldUnit.GetComponent<WorldUnitStateComponent>();
			if (component != null)
			{
				component.EventOnStateCompleteChange -= OnStateCompleteChange;
				component.EventOnStateCompleteChange += OnStateCompleteChange;
			}
		}
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnEnterBattle, OnWorldEvent);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnExitBattle, OnWorldEvent);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnEnterPhotograph, OnPhotographEvent);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnExitPhotograph, OnPhotographEvent);
		(EntityManager.MainPlayer?.GetEntity<PlayerEntity>())?.handler.onControllingEntitySwitch.Add(OnControllingEntitySwitch);
	}

	private void RemoveListener()
	{
		ClassManager.Free(m_PuzzleDamageTrigger);
		m_PuzzleDamageTrigger = null;
		ClassManager.Free(m_RangeEnterTrigger);
		m_RangeEnterTrigger = null;
		WorldItemEntity entity = m_EntityHandle.GetEntity<WorldItemEntity>();
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(entity.data.worldUnitId);
		if (worldUnit != null)
		{
			WorldUnitStateComponent component = worldUnit.GetComponent<WorldUnitStateComponent>();
			if (component != null)
			{
				component.EventOnStateCompleteChange -= OnStateCompleteChange;
			}
		}
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnEnterBattle, OnWorldEvent);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnExitBattle, OnWorldEvent);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnEnterPhotograph, OnPhotographEvent);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnExitPhotograph, OnPhotographEvent);
		EntityManager.MainPlayer.GetEntity<PlayerEntity>()?.handler.onControllingEntitySwitch.Remove(OnControllingEntitySwitch);
	}

	private bool CanPuzzleInteract()
	{
		if (m_IsFinished)
		{
			return false;
		}
		if (!m_IsInRange)
		{
			return false;
		}
		if (!m_IsPuzzleInteractable)
		{
			return false;
		}
		m_EntityHandle.GetEntity<WorldItemEntity>();
		if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			return false;
		}
		if (m_IsInPhotograph)
		{
			return false;
		}
		return true;
	}

	private void RefreshPuzzleState()
	{
		m_IsFinished = GraphHelper.GetGraphContinerComplate(m_EntityHandle, null);
		RefreshHUD();
		RefreshCanLock();
	}

	private void RefreshHUD()
	{
		WorldItemEntity entity = m_EntityHandle.GetEntity<WorldItemEntity>();
		bool show = CanPuzzleInteract() && m_IsShowHud && WorldAdapter.CheckCanInteract(11);
		ChangePetPuzzleActiveArgs changePetPuzzleActiveArgs = ClassManager.Get<ChangePetPuzzleActiveArgs>();
		changePetPuzzleActiveArgs.show = show;
		entity.Transmit(ETransmitType.PetPuzzleHUD, changePetPuzzleActiveArgs);
		ClassManager.Free(changePetPuzzleActiveArgs);
	}

	private void RefreshCanLock()
	{
		if (CanPuzzleInteract())
		{
			PuzzleManager.SetTriggerPuzzle(m_EntityHandle);
		}
		else
		{
			PuzzleManager.ClearTriggerPuzzle(m_EntityHandle);
		}
	}
}
