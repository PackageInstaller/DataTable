using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.TimeLimitGuard;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("限时守护玩法 主模块", 0)]
[Category("世界/玩法")]
[Description("在一定时限内多波怪物攻击下守护某个目标 玩法主要模块")]
public class TimeLimitGuardMainNode : BasePlayableFlowNode
{
	[Header("------ 怪物 -------")]
	[Name("怪物子对象id配置", 0)]
	public BBParameter<string> monsterGroupsStringParam;

	[Name("怪物创建时间间隔配置", 0)]
	public BBParameter<string> spawnerIntervalsStringParam;

	[Header("------ 怪物击杀时间减少 -------")]
	[Name("普通怪物击杀时间减少值(秒)", 0)]
	public BBParameter<float> normalMonsterKillTimeReduction;

	[Name("精英怪物击杀时间减少值(秒)", 0)]
	public BBParameter<float> eliteMonsterKillTimeReduction;

	[Name("boss击杀时间减少值(秒)", 0)]
	public BBParameter<float> bossKillTimeReduction;

	[Header("------ 守护目标 -------")]
	[Name("守护目标tag", 0)]
	public BBParameter<string> guardTargetTagParam;

	[Name("守护目标假物体tag", 0)]
	public BBParameter<string> dummyGuardTargetTagParam;

	[Name("假物体是否有修复动画", 0)]
	[GatherPortsCallback]
	public bool playDummyTargetRepairAnim;

	[Header("------ 挑战目标 -------")]
	[Name("胜利时守护目标血量得分配置", 0)]
	public BBParameter<string> successTargetHpRatioScoreParam;

	[Name("挑战目标文字key", 0)]
	public BBParameter<string> challengeTargetWordKey;

	[Name("失败的hp比率(0~1)", 0)]
	public BBParameter<float> failHpRatioParam;

	[Name("守卫总时长", 0)]
	public BBParameter<int> guardTimeParam;

	[Name("警告时间", 0)]
	public BBParameter<int> warnTime;

	[Name("不使用守护目标追踪标记", 0)]
	public BBParameter<bool> disableBuiltinEntityTip;

	[Name("怪物全部杀死后自动胜利", 0)]
	public BBParameter<bool> autoSuccessAfterKillAllEnemy;

	[Name("计时开始显示提示key", 0)]
	public BBParameter<string> timeLimitStartTipKey;

	[Name("守护目标动画状态名", 0)]
	public BBParameter<string> guardTargetAnimState;

	[Name("挑战计时UI显示方式", 0)]
	public ETimerUIDisplayType timerUIDisplayType;

	private TimeLimitGuard m_TimeLimitGuard;

	private FlowOutput m_Success;

	private FlowOutput m_Fail;

	private FlowOutput m_GuardTargetDead;

	private FlowOutput m_BeforeFail;

	private FlowOutput m_End;

	public override bool autoStopUpdateRunningOnPaused => true;

	protected override void RegisterPorts()
	{
		AddFlowInput("初始化", OnInitInput);
		AddFlowInput("开始", OnStartInput);
		if (playDummyTargetRepairAnim)
		{
			AddFlowInput("假目标修复完成", OnDummyTargetRepairedInput);
		}
		m_Success = AddFlowOutput("胜利时");
		m_BeforeFail = AddFlowOutput("失败前");
		m_GuardTargetDead = AddFlowOutput("守护目标死亡时");
		m_Fail = AddFlowOutput("失败时");
		m_End = AddFlowOutput("结束时");
		AddValueOutput("守护目标动画时间", GetGuardTargetAnimNormalizedTime);
		AddValueOutput("胜利得分", GetSuccessScore);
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
			m_TimeLimitGuard = component.AddPlayableModule<TimeLimitGuard>();
		}
	}

	protected override void OnStop()
	{
		m_TimeLimitGuard = null;
	}

	private void OnInitInput(Flow f)
	{
		if (m_TimeLimitGuard == null || m_TimeLimitGuard.initialized)
		{
			return;
		}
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
		Dictionary<EMonsterType, float> dictionary = new Dictionary<EMonsterType, float>();
		dictionary.Add(EMonsterType.Normal, normalMonsterKillTimeReduction?.value ?? 0f);
		dictionary.Add(EMonsterType.Elite, eliteMonsterKillTimeReduction?.value ?? 0f);
		dictionary.Add(EMonsterType.BOSS, bossKillTimeReduction?.value ?? 0f);
		Dictionary<float, int> dictionary2 = null;
		if (!string.IsNullOrEmpty(successTargetHpRatioScoreParam.value))
		{
			dictionary2 = new Dictionary<float, int>();
			string[] array = successTargetHpRatioScoreParam.value.Split(';');
			foreach (string text in array)
			{
				if (!string.IsNullOrEmpty(text))
				{
					string[] array2 = text.Split(",");
					if (array2.Length >= 2 && (float.TryParse(array2[0], out var result) || !(result >= 0f) || !(result <= 1f)) && (int.TryParse(array2[1], out var result2) || result2 <= 0))
					{
						dictionary2.Add(result, result2);
					}
				}
			}
		}
		TimeLimitGuardInitData initData = new TimeLimitGuardInitData
		{
			guardTargetTag = guardTargetTagParam?.value,
			guardTime = (guardTimeParam?.value ?? 0),
			monsterGroupIdList = resultList,
			monsterSpawnIntervals = list,
			failHpRatio = (failHpRatioParam?.value ?? 0f),
			challengeTargetWordKey = challengeTargetWordKey?.value,
			timeLimitStartTipKey = timeLimitStartTipKey?.value,
			warnTime = (warnTime?.value ?? 0),
			disableBuiltinEntityTip = (disableBuiltinEntityTip?.value ?? false),
			autoSuccessAfterKillAllEnemy = (autoSuccessAfterKillAllEnemy?.value ?? false),
			guardTargetAnimState = guardTargetAnimState?.value,
			timerUIDisplayType = timerUIDisplayType,
			dummyGuardTargetTag = dummyGuardTargetTagParam?.value,
			playDummyTargetRepairAnim = playDummyTargetRepairAnim,
			monsterKillTimeReductions = dictionary,
			guardTargetHpRatioScoreDic = dictionary2,
			onSuccess = OnSuccess,
			onBeforeFail = OnBeforeFail,
			onGuardTargetDead = OnGuardTargetDead,
			onEnd = OnEnd,
			onFail = OnFail
		};
		m_TimeLimitGuard.Initialize(initData);
	}

	private void OnStartInput(Flow f)
	{
		if (m_TimeLimitGuard != null && !m_TimeLimitGuard.isGuardPlaying)
		{
			m_TimeLimitGuard.Start();
		}
	}

	private void OnDummyTargetRepairedInput(Flow f)
	{
		m_TimeLimitGuard.OnDummyTargetRepairedInput();
	}

	private bool GetIsSuccess()
	{
		return m_TimeLimitGuard?.isSuccess ?? false;
	}

	private float GetGuardTargetAnimNormalizedTime()
	{
		return (float)(m_TimeLimitGuard?.GetGuardTargetAnimNormalizedTime() ?? 0.0);
	}

	private int GetSuccessScore()
	{
		return m_TimeLimitGuard?.successScore ?? 0;
	}

	private void OnSuccess(TimeLimitGuard timeLimitGuard)
	{
		if (m_TimeLimitGuard != null && timeLimitGuard == m_TimeLimitGuard)
		{
			m_Success.Call(default);
		}
	}

	private void OnBeforeFail(TimeLimitGuard timeLimitGuard)
	{
		if (m_TimeLimitGuard != null && timeLimitGuard == m_TimeLimitGuard)
		{
			m_BeforeFail.Call(default);
		}
	}

	private void OnGuardTargetDead(TimeLimitGuard timeLimitGuard)
	{
		if (m_TimeLimitGuard != null && timeLimitGuard == m_TimeLimitGuard)
		{
			m_GuardTargetDead.Call(default);
		}
	}

	private void OnFail(TimeLimitGuard timeLimitGuard)
	{
		if (m_TimeLimitGuard != null && timeLimitGuard == m_TimeLimitGuard)
		{
			m_Fail.Call(default);
		}
	}

	private void OnEnd(TimeLimitGuard timeLimitGuard)
	{
		if (m_TimeLimitGuard != null && timeLimitGuard == m_TimeLimitGuard)
		{
			m_End.Call(default);
		}
	}
}
