using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.TimeLimitGuard;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("守护玩法 主模块", 0)]
[Category("世界/玩法")]
[Description("在一定时限内多波怪物攻击下守护某个目标 玩法主要模块")]
public class ShieldProtectMainNode : BasePlayableFlowNode
{
	[Name("怪物子对象id配置", 0)]
	public BBParameter<string> monsterGroupsStringParam;

	[Name("怪物创建时间间隔配置", 0)]
	public BBParameter<string> spawnerIntervalsStringParam;

	[Name("守护目标tag", 0)]
	public BBParameter<string> guardTargetTagParam;

	[Name("守护目标假物体tag", 0)]
	public BBParameter<string> dummyGuardTargetTagParam;

	[Name("挑战目标文字key", 0)]
	public BBParameter<string> challengeTargetWordKey;

	[Name("守护目标动画状态名", 0)]
	public BBParameter<string> guardTargetAnimState;

	[Name("脱战范围", 0)]
	public BBParameter<float> leaveRange;

	private ShieldProtect m_ShieldProtect;

	private FlowOutput m_Success;

	private FlowOutput m_Fail;

	private FlowOutput m_BeforeFail;

	private FlowOutput m_End;

	public override bool autoStopUpdateRunningOnPaused => true;

	protected override void RegisterPorts()
	{
		AddFlowInput("初始化", OnInitInput);
		AddFlowInput("开始", OnStartInput);
		m_Success = AddFlowOutput("胜利时");
		m_BeforeFail = AddFlowOutput("失败前");
		m_Fail = AddFlowOutput("失败时");
		m_End = AddFlowOutput("结束时");
		AddValueOutput("是否胜利", GetIsSuccess);
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (Playable == null)
		{
			MJLog.LogError("TimeLimitGuardMainNode onStart找不到所属的玩法unit,这个节点只能被使用在玩法蓝图内!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
			return;
		}
		PlayableModuleComponent component = Playable.GetComponent<PlayableModuleComponent>();
		if (component == null)
		{
			MJLog.LogError("TimeLimitGuardMainNode onStart获取不到PlayableModuleComponent,添加玩法module失败!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
		}
		else
		{
			m_ShieldProtect = component.AddPlayableModule<ShieldProtect>();
		}
	}

	protected override void OnStop()
	{
		m_ShieldProtect = null;
	}

	private void OnInitInput(Flow f)
	{
		if (m_ShieldProtect != null && !m_ShieldProtect.initialized)
		{
			if (string.IsNullOrEmpty(monsterGroupsStringParam.value))
			{
				MJLog.LogError("[限时守护] 玩法未正确配置怪物组,初始化失败！", ELogModule.Playable);
				return;
			}
			List<int> resultList = new List<int>();
			resultList.Clear();
			monsterGroupsStringParam.value.ToListInt(ref resultList);
			List<float> list = new List<float>();
			list.Clear();
			spawnerIntervalsStringParam.value.ToListFloat(list);
			ShieldProtectInitData initData = new ShieldProtectInitData
			{
				guardTargetTag = guardTargetTagParam?.value,
				monsterGroupIdList = resultList,
				monsterSpawnIntervals = list,
				challengeTargetWordKey = challengeTargetWordKey?.value,
				guardTargetAnimState = guardTargetAnimState?.value,
				dummyGuardTargetTag = dummyGuardTargetTagParam?.value,
				leaveBattleRange = (leaveRange?.value ?? 10f),
				onSuccess = OnSuccess,
				onBeforeFail = OnBeforeFail,
				onEnd = OnEnd,
				onFail = OnFail
			};
			m_ShieldProtect.Initialize(initData);
		}
	}

	private void OnStartInput(Flow f)
	{
		if (m_ShieldProtect != null && !m_ShieldProtect.isGuardPlaying)
		{
			m_ShieldProtect.Start();
		}
	}

	private bool GetIsSuccess()
	{
		return m_ShieldProtect?.isSuccess ?? false;
	}

	private void OnSuccess(ShieldProtect shieldProtect)
	{
		if (m_ShieldProtect != null && shieldProtect == m_ShieldProtect)
		{
			m_Success.Call(default);
		}
	}

	private void OnBeforeFail(ShieldProtect shieldProtect)
	{
		if (m_ShieldProtect != null && shieldProtect == m_ShieldProtect)
		{
			m_BeforeFail.Call(default);
		}
	}

	private void OnFail(ShieldProtect shieldProtect)
	{
		if (m_ShieldProtect != null && shieldProtect == m_ShieldProtect)
		{
			m_Fail.Call(default);
		}
	}

	private void OnEnd(ShieldProtect shieldProtect)
	{
		if (m_ShieldProtect != null && shieldProtect == m_ShieldProtect)
		{
			m_End.Call(default);
		}
	}
}
