using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("设置Entity对象显示隐藏", 0)]
[Category("世界/通用/entity")]
[Description("根据Id获取世界Entity对象,并且设置其显示或者隐藏,如果ID为空,隐藏自己")]
public class GetEntitySetShowState : WorldFlowNode
{
	private FlowInput m_setVisible;

	private FlowInput m_setInvisible;

	private FlowOutput m_out;

	private EntityInput<EntityHandle> m_entity;

	private FlowOutput m_success;

	private FlowOutput m_failure;

	private ValueInput<List<long>> m_entityIds;

	[Name("隐藏or显示原因", 0)]
	[GatherPortsCallback]
	public EEntityHideSource reason;

	[Name("是否包含其他NPC", 0)]
	[GatherPortsCallback]
	public bool isAddNpc = true;

	[Name("是否将输入的对象隐藏", 0)]
	[GatherPortsCallback]
	public bool isInput = true;

	[Name("隐藏or显示对象使用溶解效果", 0)]
	[GatherPortsCallback]
	public bool isDissolveEntity;

	[Name("溶解渐隐渐显时长", 0)]
	[GatherPortsCallback]
	public float dissolveEntityTime = 2f;

	public override string name => $"设置Entity对象显示隐藏(组处理模式:{isAddNpc})";

	protected override void RegisterPorts()
	{
		m_setVisible = AddFlowInput("Visible", OnInputVisible);
		m_setInvisible = AddFlowInput("Invisible", OnInputInvisible);
		if (!isInput)
		{
			m_entity = AddEntityInput<EntityHandle>("目标Entity");
		}
		m_success = AddFlowOutput("Success");
		m_failure = AddFlowOutput("Failure");
		if (isAddNpc)
		{
			m_entityIds = AddValueInput<List<long>>("NPCID List");
		}
	}

	private void OnInputVisible(Flow f)
	{
		OnInput(isShow: true, f);
	}

	private void OnInputInvisible(Flow f)
	{
		OnInput(isShow: false, f);
	}

	private void OnInput(bool isShow, Flow f)
	{
		bool flag = Check(isShow);
		bool flag2 = CheckSelf(isShow);
		if (flag | flag2)
		{
			m_success.Call(default);
		}
		else
		{
			m_failure.Call(default);
		}
	}

	public bool Check(bool isShow)
	{
		if (!isAddNpc)
		{
			return false;
		}
		if (m_entityIds.value == null)
		{
			return false;
		}
		bool result = false;
		List<long> value = m_entityIds.value;
		int i = 0;
		for (int count = value.Count; i < count; i++)
		{
			EntityHandle entityHandle = AzurWorld.WorldMapMgr.TryGetEntity((int)value.get_Item(i));
			if (entityHandle != null && entityHandle.entity != null)
			{
				if (isDissolveEntity)
				{
					WorldHelper.DissolveEntity(entityHandle, destroy: false, dissolveEntityTime, isShow);
				}
				else
				{
					AzurWorld.visbleMgr.SetEntityVisible(isShow, entityHandle.entity.data.entityId, reason);
				}
				result = true;
			}
		}
		return result;
	}

	public bool CheckSelf(bool isShow)
	{
		if (isInput)
		{
			return false;
		}
		bool flag = false;
		if (m_entity == null || m_entity.value == null)
		{
			return false;
		}
		if (isDissolveEntity)
		{
			WorldHelper.DissolveEntity(m_entity.value, destroy: false, dissolveEntityTime, isShow);
		}
		else
		{
			AzurWorld.visbleMgr.SetEntityVisible(isShow, m_entity.value.entity.data.entityId, reason);
		}
		return true;
	}
}
