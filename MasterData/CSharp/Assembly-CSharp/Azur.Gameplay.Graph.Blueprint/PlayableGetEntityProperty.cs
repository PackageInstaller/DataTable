using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 操作目标对象", 0)]
[Category("世界/玩法")]
[Description("可以获取玩法创建的目标对象的相关属性(血量、当前血量百分比等相关的属性)，受击时触发抖动")]
public class PlayableGetEntityProperty : WorldFlowNode
{
	[Name("是否为初始化", 0)]
	public BBParameter<bool> m_IsInit;

	[Name("目标对象最大血量", 0)]
	public BBParameter<int> m_MaxHp;

	[Name("目标对象单次承受的伤害值", 0)]
	public BBParameter<int> m_AttackedValue;

	[Name("触发受击抖动", 0)]
	public BBParameter<bool> m_TriggerShake;

	[Name("显示血量HUD", 0)]
	public BBParameter<bool> m_ShuwHUD;

	[Name("使用单个index去查找玩法对象", 0)]
	[GatherPortsCallback]
	public bool IsFindSingleIndex;

	private FlowOutput m_Out;

	private EntityInput<EntityHandle> m_entityInput;

	private ValueInput<int> m_PuzzleObjectId;

	private int m_CurEntityHpPercent;

	private float m_CurEntityHp;

	private PlayableUnit m_PlayableUnit;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_Out = AddFlowOutput("Out");
		if (IsFindSingleIndex)
		{
			m_PuzzleObjectId = AddValueInput<int>("index");
			m_PuzzleObjectId.SetDefaultAndSerializedValue(-1);
		}
		else
		{
			m_entityInput = AddEntityInput<EntityHandle>("目标Entity");
		}
		m_CurEntityHp = m_MaxHp.value;
		AddValueOutput("当前对象的血量", () => m_CurEntityHp);
		AddValueOutput("当前对象的血量百分比", () => m_CurEntityHpPercent);
	}

	private WorldItemEntity FindWorldItemEntity()
	{
		if (IsFindSingleIndex && m_PuzzleObjectId != null && m_PuzzleObjectId.value != -1)
		{
			PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
			if (playableUnit == null)
			{
				return null;
			}
			return playableUnit.FindPlayableObject(m_PuzzleObjectId.value)?.entity as WorldItemEntity;
		}
		return m_entityInput.value.entity as WorldItemEntity;
	}

	private void OnFlowInput(Flow flow)
	{
		WorldItemEntity worldItemEntity = FindWorldItemEntity();
		if (worldItemEntity != null)
		{
			if (!m_IsInit.value)
			{
				TriggerShakeShow(worldItemEntity);
				m_CurEntityHp -= m_AttackedValue.value;
			}
			else
			{
				worldItemEntity.data.SetCampType(ECampType.Player);
			}
			ShowHUD(worldItemEntity);
			m_CurEntityHpPercent = (int)(m_CurEntityHp / (float)m_MaxHp.value * 100f);
			m_Out.Call(flow);
		}
	}

	private void ShowHUD(WorldItemEntity itemEntity)
	{
		using WorldItemBreakAttackArgs worldItemBreakAttackArgs = ClassManager.Get<WorldItemBreakAttackArgs>();
		worldItemBreakAttackArgs.maxHp = m_MaxHp.value;
		worldItemBreakAttackArgs.nowHp = (int)m_CurEntityHp;
		worldItemBreakAttackArgs.reduceHp = ((!m_IsInit.value) ? m_AttackedValue.value : 0);
		worldItemBreakAttackArgs.step = 0;
		worldItemBreakAttackArgs.isShow = m_ShuwHUD.value;
		itemEntity.Transmit(ETransmitType.WorldItemBreakAttackEvent, worldItemBreakAttackArgs);
	}

	private void TriggerShakeShow(WorldItemEntity itemEntity)
	{
		_ = m_TriggerShake.value;
	}
}
