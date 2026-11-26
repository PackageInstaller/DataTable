using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("怪物变身", 0)]
[Category("世界/解谜")]
[Description("怪物变身")]
public class TransformIntoMonsterFlowNode : WorldFlowNode
{
	private FlowInput m_EnterInput;

	private FlowInput m_LeaveInput;

	private FlowOutput m_Success;

	private FlowOutput m_Fail;

	private ValueInput<int> m_MonsterID;

	private int m_WaitChangeMonsterID;

	private Flow m_Flow;

	private bool m_Changed;

	public override string name => "开始变身/退出变身";

	protected override void RegisterPorts()
	{
		m_EnterInput = AddFlowInput("开始变身", OnEnterInput);
		m_LeaveInput = AddFlowInput("退出变身", OnLeaveInput);
		m_Success = AddFlowOutput("Success");
		m_Fail = AddFlowOutput("Fail");
		m_MonsterID = AddValueInput<int>("怪物ID");
		m_Changed = false;
	}

	protected override void OnStop()
	{
		RemoveListener();
		if (m_Changed)
		{
			AzurWorld.playerMgr.ReqEndKiBoTransform();
			m_Changed = false;
		}
		m_WaitChangeMonsterID = 0;
		m_Flow = default;
	}

	private void OnEnterInput(Flow f)
	{
		AddListener();
		m_WaitChangeMonsterID = m_MonsterID.value;
		m_Flow = f;
		if (!AzurWorld.playerMgr.ReqStartKiBoTransform((uint)m_WaitChangeMonsterID))
		{
			RemoveListener();
			m_WaitChangeMonsterID = 0;
			m_Flow = default;
			m_Fail.Call(f);
		}
	}

	private void OnLeaveInput(Flow f)
	{
		AddListener();
		m_WaitChangeMonsterID = 0;
		m_Flow = f;
		AzurWorld.playerMgr.ReqEndKiBoTransform();
	}

	private void AddListener()
	{
		RemoveListener();
		AzurWorld.playerMgr?.RegisterEvent(EPlayerEvent.EKIBoTransformServerEvent, OnTransformMonsterStart);
		AzurWorld.playerMgr?.RegisterEvent(EPlayerEvent.ETransformMonsterEvent, OnTransformMonster);
	}

	private void RemoveListener()
	{
		AzurWorld.playerMgr?.UnregisterEvent(EPlayerEvent.EKIBoTransformServerEvent, OnTransformMonsterStart);
		AzurWorld.playerMgr?.UnregisterEvent(EPlayerEvent.ETransformMonsterEvent, OnTransformMonster);
	}

	private void OnTransformMonster(EPlayerEvent id, VarList args = null)
	{
		if (id == EPlayerEvent.ETransformMonsterEvent && args != null)
		{
			RemoveListener();
			int num = args.GetInt(0);
			bool flag = m_WaitChangeMonsterID == num;
			m_Changed = num != 0;
			m_WaitChangeMonsterID = 0;
			if (flag)
			{
				m_Success.Call(m_Flow);
			}
			else
			{
				m_Fail.Call(m_Flow);
			}
		}
	}

	private void OnTransformMonsterStart(EPlayerEvent id, VarList args = null)
	{
		if (id == EPlayerEvent.EKIBoTransformServerEvent && args != null && args.GetBool(0))
		{
			m_Changed = true;
		}
	}
}
