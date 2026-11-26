using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("解谜事件触发", 0)]
[Category("世界/解谜")]
[Description("解谜事件触发")]
public class PuzzleTriggerNode : WorldFlowNode
{
	private FlowOutput m_DamageSuccessOutput;

	private FlowOutput m_ElementTypeErrorOutput;

	private FlowOutput m_CheckRefreshOutput;

	private FlowOutput m_StateChangeOutput;

	private ValueOutput<EntityHandle> m_AttackerOutput;

	private EntityHandle m_AttackerEntity;

	protected override void RegisterPorts()
	{
		m_AttackerOutput = AddValueOutput("攻击者", OnGetAttacker);
		m_DamageSuccessOutput = AddFlowOutput("解谜技能命中");
		m_ElementTypeErrorOutput = AddFlowOutput("解谜技能元素错误");
		m_CheckRefreshOutput = AddFlowOutput("数据变动强制刷新(慎用)");
		m_StateChangeOutput = AddFlowOutput("状态改变");
	}

	protected override void OnStart()
	{
		WorldItemEntity worldItemEntity = entity.GetEntity<WorldItemEntity>();
		if (worldItemEntity != null)
		{
			worldItemEntity.handler.onPuzzleDamageHandler -= OnPuzzleTakenDamage;
			worldItemEntity.handler.onPuzzleDamageHandler += OnPuzzleTakenDamage;
			WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldItemEntity.data.worldUnitId);
			if (worldUnit != null)
			{
				WorldUnitStateComponent component = worldUnit.GetComponent<WorldUnitStateComponent>();
				if (component != null)
				{
					component.EventOnStateCompleteChange -= OnStateCompleteChange;
					component.EventOnStateCompleteChange += OnStateCompleteChange;
				}
			}
		}
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.EHaveTriggerInPuzzle, OnHaveTriggerInPuzzle);
	}

	protected override void OnStop()
	{
		m_AttackerEntity = null;
		WorldItemEntity worldItemEntity = entity.GetEntity<WorldItemEntity>();
		if (worldItemEntity != null)
		{
			worldItemEntity.handler.onPuzzleDamageHandler -= OnPuzzleTakenDamage;
			WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldItemEntity.data.worldUnitId);
			if (worldUnit != null)
			{
				WorldUnitStateComponent component = worldUnit.GetComponent<WorldUnitStateComponent>();
				if (component != null)
				{
					component.EventOnStateCompleteChange -= OnStateCompleteChange;
				}
			}
		}
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.EHaveTriggerInPuzzle, OnHaveTriggerInPuzzle);
	}

	private void OnPuzzleTakenDamage(VarList varList)
	{
		DamageRecord damageRecord = varList.GetObject(0) as DamageRecord;
		m_AttackerEntity = damageRecord.attacker;
		switch ((EPuzzleTakeDamageResult)varList.GetInt(1))
		{
		case EPuzzleTakeDamageResult.Success:
			if (entity != null && entity.GetEntity<WorldItemEntity>() != null)
			{
				WorldItemEntity worldItemEntity = entity.GetEntity<WorldItemEntity>();
				AzurWorld.PuzzleMgr.SaveSuccessData(worldItemEntity.data.worldMapId);
			}
			m_DamageSuccessOutput.Call(default);
			break;
		case EPuzzleTakeDamageResult.ElementTypeError:
			m_ElementTypeErrorOutput.Call(default);
			break;
		}
	}

	private EntityHandle OnGetAttacker()
	{
		return m_AttackerEntity;
	}

	private void OnHaveTriggerInPuzzle(EWorldEvent id, VarList args)
	{
		m_CheckRefreshOutput.Call(default);
	}

	private void OnStateCompleteChange(bool complete, int blood, int step)
	{
		m_StateChangeOutput.Call(default);
	}
}
