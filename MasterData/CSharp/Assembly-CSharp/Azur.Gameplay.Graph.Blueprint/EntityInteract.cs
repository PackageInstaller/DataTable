using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.WorldInteract;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("Entity触发交互", 0)]
[Category("WorldNodes/Functions/Entity")]
[Description("到这个节点时，把交互数据挂到entity上，根据每个交互的触发情况，决定后面走哪个分支")]
public class EntityInteract : WorldFlowNode
{
	[Name("表格id交互数量", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	[MinValue(0)]
	private int m_InteractCount = 1;

	[Name("自定义交互数量", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	[MinValue(0)]
	private int m_CustomInteractCount = 1;

	private EntityInput<EntityHandle> m_Entity;

	private ValueInput<int> m_EntityId;

	private List<ValueInput<int>> m_InteractIds = new List<ValueInput<int>>();

	private List<ValueInput<List<List<string>>>> m_InteractValues = new List<ValueInput<List<List<string>>>>();

	private List<ValueInput<InteractData>> m_CustomInteractDatas = new List<ValueInput<InteractData>>();

	private List<ValueInput<bool>> m_HideValueList = new List<ValueInput<bool>>();

	private ValueInput<List<string>> m_btnNameInput;

	private ValueInput<bool> m_ClickHideAllBtnInput;

	private List<FlowOutput> m_Success = new List<FlowOutput>();

	private FlowOutput m_ClickOutput;

	private List<int> m_RegInteractIdList = new List<int>();

	private int m_ClickBtnIndex;

	private int m_OutputEntityId;

	protected override void RegisterPorts()
	{
		AddFlowInput("添加交互", OnInput);
		m_ClickOutput = AddFlowOutput("任意按钮点击");
		m_Entity = AddEntityInput<EntityHandle>("InputEntity", "input");
		m_EntityId = AddValueInput<int>("InputEntityId", "inputId");
		m_btnNameInput = AddValueInput<List<string>>("InputBtnName", "btnNames");
		AddValueOutput("Entity", GetEntity);
		AddValueOutput("EntityId", () => m_OutputEntityId);
		for (int num = 0; num < m_InteractCount; num++)
		{
			m_InteractIds.Add(AddValueInput<int>($"交互id {num}"));
		}
		for (int num2 = 0; num2 < m_InteractCount; num2++)
		{
			m_InteractValues.Add(AddValueInput<List<List<string>>>($"交互参数 {num2}"));
		}
		for (int num3 = 0; num3 < m_CustomInteractCount; num3++)
		{
			m_CustomInteractDatas.Add(AddValueInput<InteractData>($"自定义交互数据 {num3}"));
		}
		for (int num4 = 0; num4 < m_InteractCount + m_CustomInteractCount; num4++)
		{
			m_HideValueList.Add(AddValueInput<bool>($"点击之后隐藏按钮 {num4}"));
		}
		for (int num5 = 0; num5 < m_InteractCount + m_CustomInteractCount; num5++)
		{
			m_Success.Add(AddFlowOutput($"交互{num5}触发"));
		}
		m_ClickHideAllBtnInput = AddValueInput<bool>("点击后隐藏所有按钮");
	}

	protected override void OnStop()
	{
		ClearRegist(GetEntity());
	}

	private void ClearRegist(EntityHandle tarEntity)
	{
		if (tarEntity?.entity == null || !tarEntity.entity.IsValid())
		{
			_ = m_RegInteractIdList.Count;
			_ = 0;
			return;
		}
		foreach (int regInteractId in m_RegInteractIdList)
		{
			AzurWorld.InteractMgr.RemoveMonoInteractBySId(tarEntity.entity.transform.gameObject, regInteractId);
		}
		m_RegInteractIdList.Clear();
	}

	private EntityHandle GetEntity()
	{
		if (m_Entity != null && m_Entity.value != null)
		{
			EntityHandle value = m_Entity.value;
			if (value.entity != null)
			{
				value.entity.IsValid();
			}
			return m_Entity.value;
		}
		if (m_EntityId != null)
		{
			EntityHandle entityHandle = EntityManager.GetEntity(m_EntityId.value);
			if (entityHandle == null || entityHandle.entity == null)
			{
				return null;
			}
			return entityHandle;
		}
		return entity;
	}

	private bool IsRegisteredInteractsSame()
	{
		if (m_RegInteractIdList.Count == 0)
		{
			return false;
		}
		int num = 0;
		for (int i = 0; i < m_InteractIds.Count; i++)
		{
			int value = m_InteractIds.get_Item(i).value;
			if (value > 0)
			{
				if (num >= m_RegInteractIdList.Count)
				{
					return false;
				}
				WorldInteractObject worldInteract = AzurWorld.InteractMgr.GetWorldInteract(m_RegInteractIdList.get_Item(num));
				if (worldInteract == null || worldInteract.GetConfigId() != value)
				{
					return false;
				}
				num++;
			}
		}
		for (int j = 0; j < m_CustomInteractDatas.Count; j++)
		{
			int value2 = m_CustomInteractDatas.get_Item(j).value.id.value;
			if (value2 > 0)
			{
				if (num >= m_RegInteractIdList.Count)
				{
					return false;
				}
				WorldInteractObject worldInteract2 = AzurWorld.InteractMgr.GetWorldInteract(m_RegInteractIdList.get_Item(num));
				if (worldInteract2 == null || worldInteract2.GetConfigId() != value2)
				{
					return false;
				}
				num++;
			}
		}
		return num == m_RegInteractIdList.Count;
	}

	private void OnInput(Flow f)
	{
		EntityHandle entityHandle = GetEntity();
		if (entityHandle == null)
		{
			return;
		}
		if (IsRegisteredInteractsSame())
		{
			if (m_InteractIds.Count > 0)
			{
				_ = m_InteractIds.get_Item(0).value;
			}
			if (m_CustomInteractDatas.Count > 0 && m_CustomInteractDatas.get_Item(0).value != null)
			{
				_ = m_CustomInteractDatas.get_Item(0).value.id.value;
			}
			return;
		}
		ClearRegist(entityHandle);
		int count = m_InteractIds.Count;
		for (int i = 0; i < count; i++)
		{
			int index = i;
			int value = m_InteractIds.get_Item(i).value;
			if (value > 0)
			{
				string param = string.Empty;
				ValueInput<List<List<string>>> valueInput = m_InteractValues.SafeGetData(i);
				if (valueInput != null && valueInput.value != null && valueInput.value.Count > 0)
				{
					param = valueInput.value.get_Item(0).SafeGetDataSlient(0);
				}
				WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddMonoInteractByConfigId(entityHandle.entity.transform.gameObject, value, entityHandle, param);
				if (worldInteractObject == null)
				{
					return;
				}
				WorldInteractData data = worldInteractObject.GetData();
				TryGetInputBtnName(data, index);
				int entityId = GetEntity().entity.data.entityId;
				worldInteractObject.SetInteractionAction(() =>
				{
					OnClickInteractBtn(index, f, entityId);
				});
				m_RegInteractIdList.Add(data.sId);
			}
		}
		for (int num = 0; num < m_CustomInteractDatas.Count; num++)
		{
			int index2 = num + count;
			InteractData value2 = m_CustomInteractDatas.get_Item(num).value;
			int value3 = value2.id.value;
			if (value3 <= 0)
			{
				continue;
			}
			string param2 = string.Empty;
			List<List<string>> overrideParams = value2.overrideParams;
			if (overrideParams != null && overrideParams.Count > 0)
			{
				param2 = overrideParams.get_Item(0).SafeGetDataSlient(0);
			}
			WorldInteractObject worldInteractObject2 = AzurWorld.InteractMgr.AddMonoInteractByConfigId(entityHandle.entity.transform.gameObject, value3, entityHandle, param2);
			if (worldInteractObject2 == null)
			{
				break;
			}
			WorldInteractData data2 = worldInteractObject2.GetData();
			if (!string.IsNullOrEmpty(value2.btnName.value))
			{
				TDWords data3 = TDWordsTable.GetData(value2.btnName.value);
				if (data3 != null)
				{
					data2.SetLangString(data3.words);
				}
				else
				{
					data2.SetCustomBtnName(value2.btnName.value);
				}
			}
			TryGetInputBtnName(data2, index2);
			if (!string.IsNullOrEmpty(value2.btnIcon.value))
			{
				data2.OverrideBtnIcon = value2.btnIcon.value;
			}
			int entityId2 = GetEntity().entity.data.entityId;
			worldInteractObject2.SetInteractionAction(() =>
			{
				OnClickInteractBtn(index2, f, entityId2);
			});
			data2.playAnimation = value2.playAnim.value;
			if (value2.range.value > 0.01f)
			{
				worldInteractObject2.UpdateCheckRange(value2.range.value);
			}
			m_RegInteractIdList.Add(data2.sId);
		}
	}

	private void TryGetInputBtnName(WorldInteractData data, int index)
	{
		if (data == null || m_btnNameInput == null || m_btnNameInput.value == null)
		{
			return;
		}
		string text = m_btnNameInput.value.SafeGetDataSlient(index);
		if (!string.IsNullOrEmpty(text))
		{
			TDWords data2 = TDWordsTable.GetData(text);
			if (null != data2)
			{
				data.SetLangString(data2.words);
			}
			else
			{
				data.SetCustomBtnName(text);
			}
		}
	}

	private void OnClickInteractBtn(int index, Flow f, int entityId)
	{
		FlowOutput flowOutput = m_Success.SafeGetData(index);
		if (flowOutput == null)
		{
			return;
		}
		EntityHandle entityHandle = GetEntity();
		if (entityHandle == null)
		{
			return;
		}
		if (m_ClickHideAllBtnInput.value)
		{
			foreach (int regInteractId in m_RegInteractIdList)
			{
				AzurWorld.InteractMgr.RemoveMonoInteractBySId(entityHandle.entity.transform.gameObject, regInteractId);
			}
			m_RegInteractIdList.Clear();
		}
		else
		{
			ValueInput<bool> valueInput = m_HideValueList.SafeGetData(index);
			if (valueInput != null && valueInput.value)
			{
				AzurWorld.InteractMgr.RemoveMonoInteractBySId(entityHandle.entity.transform.gameObject, m_RegInteractIdList.get_Item(index));
				m_RegInteractIdList.RemoveAt(index);
			}
		}
		f.WriteParameter("clickBtnIndex", index);
		m_ClickBtnIndex = index;
		m_OutputEntityId = entityId;
		flowOutput.Call(f);
		m_ClickOutput.Call(f);
	}
}
