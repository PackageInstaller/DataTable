using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Gameplay.Modules.BigWorld.Core.Enum;
using Gameplay.Modules.BigWorld.Core.Synchronizing;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Gameplay.Modules.Service.BigWorld.AttributeService;

public class AttributeNetwork : BaseNetwork
{
	private IEntityControlStrategy_Attribute m_controlStrategyAttribute;

	public override void InitNetwork(EntityHandle entityHandle)
	{
		base.InitNetwork(entityHandle);
		UpdateControlStrategy();
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnOnlineModeChange, OnOnlineModeChange);
	}

	public override void ChangePlayerNetworkState()
	{
		base.ChangePlayerNetworkState();
		UpdateControlStrategy();
	}

	private void OnOnlineModeChange(EWorldEvent eventType, VarList varList)
	{
		AttributeService attributeService = ServiceProxy.Instance?.Get<AttributeService>();
		AliveData aliveData = m_entity?.data;
		if (attributeService != null && aliveData != null)
		{
			if (aliveData.isMainControl && AzurWorld.Instance.IsMulitPlayerOnlineMode)
			{
				attributeService.RegisterEntityWatchers(m_EntityHandle);
			}
			else
			{
				attributeService.UnregisterEntityWatchers(m_EntityHandle);
			}
		}
	}

	private void UpdateControlStrategy()
	{
		IEntityControlStrategy_Attribute controlStrategyAttribute;
		if (!m_entity.data.isMainControl)
		{
			IEntityControlStrategy_Attribute entityControlStrategy_Attribute = new RemoteControlStrategyAttribute(m_EntityHandle);
			controlStrategyAttribute = entityControlStrategy_Attribute;
		}
		else
		{
			IEntityControlStrategy_Attribute entityControlStrategy_Attribute = new MainControlStrategyAttribute(m_EntityHandle);
			controlStrategyAttribute = entityControlStrategy_Attribute;
		}
		m_controlStrategyAttribute = controlStrategyAttribute;
	}

	public void OnAttributeSync(AttributeEntry attributeEntry, EAttributeValueType valueType)
	{
		if (m_entity.data.playerNetworkState == EPlayerNetworkState.RemoteControlled)
		{
			switch (valueType)
			{
			case EAttributeValueType.Bool:
				NetSyncDebugRecord.DebugNetSync("AttributeNetwork.OnAttributeSync", m_entity.data.UUID, attributeEntry.key, attributeEntry.boolValue);
				m_controlStrategyAttribute.OnAttributeSync_Bool((EAttributeType)attributeEntry.key, attributeEntry.boolValue);
				break;
			case EAttributeValueType.Int:
				NetSyncDebugRecord.DebugNetSync("AttributeNetwork.OnAttributeSync", m_entity.data.UUID, attributeEntry.key, attributeEntry.i32Value);
				m_controlStrategyAttribute.OnAttributeSync_Int((EAttributeType)attributeEntry.key, attributeEntry.i32Value);
				break;
			case EAttributeValueType.Float:
				NetSyncDebugRecord.DebugNetSync("AttributeNetwork.OnAttributeSync", m_entity.data.UUID, attributeEntry.key, attributeEntry.f32Value);
				m_controlStrategyAttribute.OnAttributeSync_Float((EAttributeType)attributeEntry.key, attributeEntry.f32Value);
				break;
			case EAttributeValueType.String:
				NetSyncDebugRecord.DebugNetSync("AttributeNetwork.OnAttributeSync", m_entity.data.UUID, attributeEntry.key, attributeEntry.strValue);
				m_controlStrategyAttribute.OnAttributeSync_String((EAttributeType)attributeEntry.key, attributeEntry.strValue);
				break;
			case EAttributeValueType.Long:
				NetSyncDebugRecord.DebugNetSync("AttributeNetwork.OnAttributeSync", m_entity.data.UUID, attributeEntry.key, attributeEntry.i64Value);
				m_controlStrategyAttribute.OnAttributeSync_Long((EAttributeType)attributeEntry.key, attributeEntry.i64Value);
				break;
			}
		}
	}

	public void OnAttributeSync(EntryInfo attributeEntry, EAttributeValueType valueType)
	{
		if (m_entity.data.playerNetworkState == EPlayerNetworkState.RemoteControlled)
		{
			switch (valueType)
			{
			case EAttributeValueType.Bool:
				NetSyncDebugRecord.DebugNetSync("AttributeNetwork.OnAttributeSync", m_entity.data.UUID, attributeEntry.key, attributeEntry.boolValue);
				m_controlStrategyAttribute.OnAttributeSync_Bool((EAttributeType)attributeEntry.key, attributeEntry.boolValue);
				break;
			case EAttributeValueType.Int:
				NetSyncDebugRecord.DebugNetSync("AttributeNetwork.OnAttributeSync", m_entity.data.UUID, attributeEntry.key, attributeEntry.i32Value);
				m_controlStrategyAttribute.OnAttributeSync_Int((EAttributeType)attributeEntry.key, attributeEntry.i32Value);
				break;
			case EAttributeValueType.Float:
				m_controlStrategyAttribute.OnAttributeSync_Float((EAttributeType)attributeEntry.key, attributeEntry.f32Value);
				NetSyncDebugRecord.DebugNetSync("AttributeNetwork.OnAttributeSync", m_entity.data.UUID, attributeEntry.key, attributeEntry.f32Value);
				break;
			case EAttributeValueType.String:
				NetSyncDebugRecord.DebugNetSync("AttributeNetwork.OnAttributeSync", m_entity.data.UUID, attributeEntry.key, attributeEntry.strValue);
				m_controlStrategyAttribute.OnAttributeSync_String((EAttributeType)attributeEntry.key, attributeEntry.strValue);
				break;
			case EAttributeValueType.Long:
				NetSyncDebugRecord.DebugNetSync("AttributeNetwork.OnAttributeSync", m_entity.data.UUID, attributeEntry.key, attributeEntry.i64Value);
				m_controlStrategyAttribute.OnAttributeSync_Long((EAttributeType)attributeEntry.key, attributeEntry.i64Value);
				break;
			}
		}
	}

	public override void Dispose()
	{
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnOnlineModeChange, OnOnlineModeChange);
		base.Dispose();
		m_controlStrategyAttribute = null;
	}
}
