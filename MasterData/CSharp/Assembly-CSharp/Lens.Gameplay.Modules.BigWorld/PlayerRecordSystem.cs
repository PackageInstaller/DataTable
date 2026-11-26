using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;

namespace Lens.Gameplay.Modules.BigWorld;

public class PlayerRecordSystem : BaseManualUpdateSystem, ITransmit
{
	private EntityHandle m_playerEntity;

	private List<PlayerInputAction> m_playerInputActions = new List<PlayerInputAction>(16);

	private ESkillSlotType attackSlotType;

	private InputShareData m_inputShareData;

	private Dictionary<int, InputManager.KeyCallback> m_keyCallback = new Dictionary<int, InputManager.KeyCallback>();

	private Dictionary<int, InputManager.AxisCallback> m_axisCallback = new Dictionary<int, InputManager.AxisCallback>();

	private Dictionary<int, InputManager.FloatCallback> m_singleAxisCallback = new Dictionary<int, InputManager.FloatCallback>();

	public override string className { get; set; } = "PlayerRecordSystem";

	public override bool isUpdateFrameAble { get; }

	public override void OnReset()
	{
		m_keyCallback.Clear();
		m_axisCallback.Clear();
		m_singleAxisCallback.Clear();
		for (int num = m_playerInputActions.Count - 1; num >= 0; num--)
		{
			ClassManager.Free(m_playerInputActions.get_Item(num));
		}
		m_playerInputActions.Clear();
		ClassManager.Free(m_inputShareData);
		m_inputShareData = null;
		attackSlotType = ESkillSlotType.None;
	}

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_playerEntity = entity;
		m_inputShareData = ClassManager.Get<InputShareData>();
		m_inputShareData.Init(entity);
		RegisterInputKey(EInputKeyType.None);
		RegisterInputKey(EInputKeyType.EMainJump);
		RegisterInputKey(EInputKeyType.EMainAttack);
		RegisterInputKey(EInputKeyType.EMainEvade);
		RegisterInputKey(EInputKeyType.EMainCountermeasures);
		RegisterInputKey(EInputKeyType.EMainSkill);
		RegisterInputKey(EInputKeyType.EMainUltimateSkill);
		RegisterInputKey(EInputKeyType.EMainSwimSprint);
		RegisterAxisInput(InputManager.EInputAxisType.EMainMoveMent);
	}

	public override bool CheckDirty()
	{
		return m_playerEntity != null;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type == ETransmitType.ReplayInputKeyAction && args is ReplayInputKeyArgs replayInputKeyArgs)
		{
			switch (replayInputKeyArgs.recordInfo.type)
			{
			case EIRecordValueType.SingleAxis:
				PlaybackSingleAxisValue(replayInputKeyArgs.recordInfo);
				break;
			case EIRecordValueType.Axis:
				PlaybackAxisValue(replayInputKeyArgs.recordInfo);
				break;
			case EIRecordValueType.Bool:
				PlaybackBoolValue(replayInputKeyArgs.recordInfo);
				break;
			case (EIRecordValueType)5:
				break;
			}
		}
	}

	private void PlaybackBoolValue(RecordInputManager.FrameOperaRecordInfo info)
	{
		if (info is RecordInputManager.FrameInputKeyInfo frameInputKeyInfo && m_keyCallback.TryGetValue((int)frameInputKeyInfo.inputType, out var value))
		{
			value?.Invoke(frameInputKeyInfo.value);
		}
	}

	private void PlaybackAxisValue(RecordInputManager.FrameOperaRecordInfo info)
	{
		if (info is RecordInputManager.FrameInputAxisInfo frameInputAxisInfo && m_axisCallback.TryGetValue((int)frameInputAxisInfo.inputType, out var value))
		{
			value?.Invoke(frameInputAxisInfo.value);
		}
	}

	private void PlaybackSingleAxisValue(RecordInputManager.FrameOperaRecordInfo info)
	{
		if (info is RecordInputManager.FrameInputSingleAxisInfo frameInputSingleAxisInfo && m_singleAxisCallback.TryGetValue((int)frameInputSingleAxisInfo.inputType, out var value))
		{
			value?.Invoke(frameInputSingleAxisInfo.value);
		}
	}

	private void RegisterInputKey(EInputKeyType inputKeyType)
	{
		InputTypeParama inputTypeParam = new InputTypeParama
		{
			inputKeyType = inputKeyType
		};
		PlayerInputAction playerInputAction = null;
		switch (inputKeyType)
		{
		case EInputKeyType.None:
			playerInputAction = ClassManager.Get<PlayerSkillInputAction>();
			break;
		case EInputKeyType.EMainJump:
			playerInputAction = ClassManager.Get<JumpInputAction>();
			break;
		case EInputKeyType.EMainAttack:
			playerInputAction = ClassManager.Get<AttackInputAction>();
			break;
		case EInputKeyType.EMainEvade:
			playerInputAction = ClassManager.Get<EvadeInputAction>();
			break;
		case EInputKeyType.EMainCountermeasures:
			playerInputAction = ClassManager.Get<CountermeasuresInputAction>();
			break;
		case EInputKeyType.EMainSkill:
			playerInputAction = ClassManager.Get<SkillTwoInputAction>();
			break;
		case EInputKeyType.EMainUltimateSkill:
			playerInputAction = ClassManager.Get<UltimateSkillInputAction>();
			break;
		case EInputKeyType.EMainSwimSprint:
			playerInputAction = ClassManager.Get<SwimSprintInputAction>();
			break;
		}
		if (playerInputAction != null)
		{
			playerInputAction.RegisterRecordInput(inputTypeParam, m_playerEntity, m_inputShareData);
			if (inputTypeParam.inputKeyType != EInputKeyType.None)
			{
				AddKeyListener(inputTypeParam.inputKeyType, playerInputAction.ManualInputKey);
			}
			m_playerInputActions.Add(playerInputAction);
		}
	}

	private void RegisterAxisInput(InputManager.EInputAxisType inputAxisType)
	{
		InputTypeParama inputTypeParam = new InputTypeParama
		{
			inputAxisType = inputAxisType
		};
		PlayerInputAction playerInputAction = null;
		switch (inputAxisType)
		{
		case InputManager.EInputAxisType.EMainMoveMent:
			playerInputAction = ClassManager.Get<MoveInputAction>();
			break;
		}
		if (playerInputAction != null)
		{
			playerInputAction.RegisterRecordInput(inputTypeParam, m_playerEntity, m_inputShareData);
			if (inputTypeParam.inputAxisType != InputManager.EInputAxisType.None)
			{
				AddAxisListener(inputTypeParam.inputAxisType, playerInputAction.ManualInputAxis);
			}
			m_playerInputActions.Add(playerInputAction);
		}
	}

	private void AddKeyListener(EInputKeyType type, InputManager.KeyCallback callback)
	{
		if (m_keyCallback.ContainsKey((int)type))
		{
			Dictionary<int, InputManager.KeyCallback> keyCallback = m_keyCallback;
			int key = (int)type;
			keyCallback.set_Item(key, (InputManager.KeyCallback)System.Delegate.Remove(keyCallback.get_Item(key), callback));
			keyCallback = m_keyCallback;
			key = (int)type;
			keyCallback.set_Item(key, (InputManager.KeyCallback)System.Delegate.Combine(keyCallback.get_Item(key), callback));
		}
		else
		{
			m_keyCallback.Add((int)type, callback);
		}
	}

	private void RemoveKeyListener(EInputKeyType type, InputManager.KeyCallback callback)
	{
		if (m_keyCallback.ContainsKey((int)type))
		{
			Dictionary<int, InputManager.KeyCallback> keyCallback = m_keyCallback;
			int key = (int)type;
			keyCallback.set_Item(key, (InputManager.KeyCallback)System.Delegate.Remove(keyCallback.get_Item(key), callback));
		}
	}

	private void AddAxisListener(InputManager.EInputAxisType type, InputManager.AxisCallback callback)
	{
		if (m_axisCallback.ContainsKey((int)type))
		{
			Dictionary<int, InputManager.AxisCallback> axisCallback = m_axisCallback;
			int key = (int)type;
			axisCallback.set_Item(key, (InputManager.AxisCallback)System.Delegate.Combine(axisCallback.get_Item(key), callback));
		}
		else
		{
			m_axisCallback.Add((int)type, callback);
		}
	}

	private void RemoveAxisListener(InputManager.EInputAxisType type, InputManager.AxisCallback callback)
	{
		if (m_axisCallback.ContainsKey((int)type))
		{
			Dictionary<int, InputManager.AxisCallback> axisCallback = m_axisCallback;
			int key = (int)type;
			axisCallback.set_Item(key, (InputManager.AxisCallback)System.Delegate.Remove(axisCallback.get_Item(key), callback));
		}
	}

	private void AddSingleAxisListener(InputManager.EInputSingleAxisType type, InputManager.FloatCallback callback)
	{
		if (m_singleAxisCallback.ContainsKey((int)type))
		{
			Dictionary<int, InputManager.FloatCallback> singleAxisCallback = m_singleAxisCallback;
			int key = (int)type;
			singleAxisCallback.set_Item(key, (InputManager.FloatCallback)System.Delegate.Combine(singleAxisCallback.get_Item(key), callback));
		}
		else
		{
			m_singleAxisCallback.set_Item((int)type, callback);
		}
	}

	private void RemoveSingleAxisListener(InputManager.EInputSingleAxisType type, InputManager.FloatCallback callback)
	{
		if (m_singleAxisCallback.ContainsKey((int)type))
		{
			Dictionary<int, InputManager.FloatCallback> singleAxisCallback = m_singleAxisCallback;
			int key = (int)type;
			singleAxisCallback.set_Item(key, (InputManager.FloatCallback)System.Delegate.Remove(singleAxisCallback.get_Item(key), callback));
		}
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		for (int i = 0; i < m_playerInputActions.Count; i++)
		{
			PlayerInputAction playerInputAction = m_playerInputActions.get_Item(i);
			if (playerInputAction is IInputUpdate inputUpdate)
			{
				using ((!(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is AliveEntity entity)) ? default(RecordInputManager.ReplayExecutionPointScope) : Singleton<RecordInputManager>.Instance.EnterInputUpdate(entity, playerInputAction.GetType().FullName))
				{
					inputUpdate.Update(deltaTime);
				}
			}
		}
		m_inputShareData.Update();
		RefreshAttackStatus();
	}

	private void RefreshAttackStatus()
	{
		if (!(m_playerEntity.GetEntity<PlayerEntity>().data.controllingEntity?.entity is AliveEntity aliveEntity))
		{
			return;
		}
		ESkillSlotType eSkillSlotType = ESkillSlotType.Attack;
		if (aliveEntity.state.GetCurrentStateType() == EFsmStateType.Evade)
		{
			eSkillSlotType = ESkillSlotType.EvadeAttack;
			if (aliveEntity.data.entityType == EEntityType.Hero && (aliveEntity.data as HeroData).InWitchTime)
			{
				eSkillSlotType = ESkillSlotType.EvadeBoostAttack;
			}
		}
		else if (aliveEntity.data.entityType == EEntityType.Hero && (aliveEntity.data as HeroData).InWitchTime)
		{
			eSkillSlotType = ESkillSlotType.EvadeBoostAttack;
		}
		if (eSkillSlotType != attackSlotType)
		{
			attackSlotType = eSkillSlotType;
			CommonIntEventArgs e = ClassManager.Get<CommonIntEventArgs>();
			e.intArg = (int)attackSlotType;
			ExternalManager.DispatchEvent(EExternalEventType.RefreshAttackStatus, e);
			ClassManager.Free(e);
		}
	}
}
