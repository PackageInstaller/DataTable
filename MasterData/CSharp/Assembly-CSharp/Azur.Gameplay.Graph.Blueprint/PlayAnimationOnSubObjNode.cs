using Azur.Gameplay.EditorTool.NpcAnimation;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("播放动画(指定玩法子对象)", 0)]
[Category("世界/通用/表现")]
[Description("选择玩法子对象为目标Entity播放动画状态")]
public class PlayAnimationOnSubObjNode : BasePlayableObjNode
{
	public enum EAnimStateType
	{
		NPC,
		Kibo
	}

	[Name("动画状态类型", 0)]
	public EAnimStateType animStateType;

	[Name("NPC动画状态名", 0)]
	[ShowIf("animStateType", 0, false)]
	[NpcAnimationCanvas]
	public BBParameter<string> npcAnimName;

	[Name("奇波动画状态名", 0)]
	[ShowIf("animStateType", 1, false)]
	[NpcKiboAnimationCanvas]
	public BBParameter<string> kiboAnimName;

	[Name("最大时间", 0)]
	public BBParameter<float> maxTime = 0f;

	[Name("正在播放时不重播", 0)]
	public BBParameter<bool> lazyRestart = false;

	private FlowOutput m_Out;

	private FlowOutput m_Complete;

	private Flow m_CurrentFlow;

	private int m_AnimPlayRID;

	private string m_PlayingAnimName;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_Out = AddFlowOutput("Out");
		m_Complete = AddFlowOutput("Complete");
	}

	protected override void OnStop()
	{
		OnAnimationEnd(isSuccess: true);
		base.OnStop();
	}

	private void OnFlowInput(Flow f)
	{
		m_CurrentFlow = f;
		m_Out?.Call(m_CurrentFlow);
		BBParameter<bool> bBParameter = lazyRestart;
		if (bBParameter != null && bBParameter.value && m_AnimPlayRID != 0 && m_PlayingAnimName == npcAnimName.value)
		{
			return;
		}
		WorldEntity worldEntity = null;
		if (selectMode == EObjectSelectMode.Id)
		{
			BBParameter<int> bBParameter2 = subObjectId;
			if (bBParameter2 != null && bBParameter2.value == -1)
			{
				if (entity?.entity is WorldEntity)
				{
					worldEntity = entity?.entity as WorldEntity;
				}
				goto IL_00bc;
			}
		}
		if (GetPlayableObject().TryGetWorldEntity(out var entityHandle))
		{
			worldEntity = entityHandle.GetEntity<WorldEntity>();
		}
		goto IL_00bc;
		IL_00bc:
		if (worldEntity != null)
		{
			string currentAnimationName = GetCurrentAnimationName();
			if (animStateType == EAnimStateType.NPC)
			{
				worldEntity.PlayWorldAnimation(currentAnimationName, maxTime.value, OnAnimationEnd, OnAnimationStart);
			}
			else if (animStateType == EAnimStateType.Kibo)
			{
				int actionActId = TDWorldMonsterActionMapTable.GetActionActId(worldEntity.data.unitConfig.id, currentAnimationName);
				worldEntity.data.animator.SetInteger(AnimParamHash.WorldAct, actionActId);
			}
		}
	}

	private void OnAnimationStart(int animRID)
	{
		m_AnimPlayRID = animRID;
		if (m_AnimPlayRID != 0)
		{
			m_PlayingAnimName = npcAnimName.value;
		}
	}

	private void OnAnimationEnd(bool isSuccess)
	{
		m_AnimPlayRID = 0;
		m_PlayingAnimName = null;
		if (isSuccess)
		{
			m_Complete.Call(m_CurrentFlow);
		}
	}

	private string GetCurrentAnimationName()
	{
		return animStateType switch
		{
			EAnimStateType.NPC => npcAnimName.value, 
			EAnimStateType.Kibo => kiboAnimName.value, 
			_ => "Idle", 
		};
	}
}
