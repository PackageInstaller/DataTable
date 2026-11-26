using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Category("WorldUnit")]
[Name("WorldUnit怪物动画状态设置Int值", 0)]
[Description("怪物动画状态设置Int值")]
public class UnitAnimationSetIntByNameAction : CommonUpdateBaseAction
{
	private enum EAnimStatus
	{
		ENone,
		EStart,
		ERunning,
		EEnd
	}

	private const string ANIM_NAME = "WorldAct";

	[Name("需要设置动画状态参数的名字", 0)]
	public BBParameter<string> triggerName;

	[Name("等待时间", 0)]
	public BBParameter<float> waitTime;

	[Name("隐藏Hud", 0)]
	public BBParameter<bool> hideHud;

	[Name("是否要自动结束", 0)]
	public bool needAutoStop = true;

	private bool isAddState;

	private EAnimStatus m_AnimStatus;

	private float m_CurrentTime;

	private bool m_IsLoop;

	private bool m_IsAnimLoop;

	private bool m_IsIdle;

	private string m_AnimName;

	private bool m_IsExitIdle;

	protected override EStartStatus OnStart()
	{
		if (triggerName == null || string.IsNullOrEmpty(triggerName.value))
		{
			return EStartStatus.Failure;
		}
		if (!(AzurWorld.worldUnitMgr.GetWorldUnit(unitId) is WorldNpc worldNpc))
		{
			return EStartStatus.Failure;
		}
		if (!worldNpc.IsVATNPC)
		{
			return EStartStatus.Failure;
		}
		if (worldNpc.WorldInstance is VATInstance { UsesVATAnimator: not false } vATInstance)
		{
			m_CurrentTime = 0f;
			vATInstance.VATAnimator.SetInteger("WorldAct", GetAnimInt());
			return EStartStatus.Running;
		}
		return EStartStatus.Failure;
	}

	protected override void OnEnd(bool interrupted)
	{
		if (AzurWorld.worldUnitMgr.GetWorldUnit(unitId) is WorldNpc { IsVATNPC: not false, WorldInstance: VATInstance { UsesVATAnimator: not false } worldInstance })
		{
			m_CurrentTime = 0f;
			worldInstance.VATAnimator.SetInteger("WorldAct", 0);
		}
	}

	protected override bool OnPlay()
	{
		if (elapsedTime > waitTime.GetValue())
		{
			EndAction(success: true);
		}
		return true;
	}

	private int GetAnimInt()
	{
		string value = triggerName.value;
		if (string.IsNullOrEmpty(value))
		{
			return 0;
		}
		int actionActId = TDWorldMonsterActionMapTable.GetActionActId(TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData((AzurWorld.worldUnitMgr.GetWorldUnit(unitId) as WorldNpc).SpawnerId).resourceId, value);
		if (actionActId <= 100)
		{
			m_IsAnimLoop = true;
		}
		else
		{
			m_IsLoop = true;
		}
		if (actionActId == 0)
		{
			m_IsLoop = true;
			m_IsIdle = true;
			m_IsExitIdle = true;
		}
		return actionActId;
	}
}
