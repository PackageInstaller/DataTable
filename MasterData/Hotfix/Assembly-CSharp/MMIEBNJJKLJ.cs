using System;
using System.Collections.Generic;
using System.Text;

public sealed class MMIEBNJJKLJ
{
	public static readonly MMIEBNJJKLJ IMEHFOJFKKB = new MMIEBNJJKLJ();

	private static readonly Dictionary<string, string> DIGKPNAENII = new Dictionary<string, string>
	{
		{ "bt.load", "行为树已加载" },
		{ "fsm.state", "FSM 状态发生切换" },
		{ "face.call", "已请求面向目标" },
		{ "facing", "正在检查面向角度" },
		{ "skill.cast", "尝试释放技能" },
		{ "turn.gate", "正在检查转向门" },
		{ "precise.gate", "正在检查精准转向门" },
		{ "turn.seg", "已进入转向动画段" },
		{ "turn.segEnd", "转向动画段已结束" },
		{ "turn.speedSet", "已写入转向速度" },
		{ "ani.decl", "动画播放声明异常" },
		{ "ani.miss", "动画句柄操作未命中" },
		{ "ani.onEnd", "动画结束回调已触发" },
		{ "ani.zombie", "动画回调疑似卡死" },
		{ "move.cmd", "移动命令状态变化" },
		{ "move.phase", "移动执行阶段变化" },
		{ "move.drive", "移动链路进度" },
		{ "move.blocked", "移动持续无进展" },
		{ "move.failure", "移动请求失败" },
		{ "move.recovery", "移动恢复事件" },
		{ "bt.target_lost", "战斗目标失效" },
		{ "move.anim", "移动动画状态变化" },
		{ "move.branch", "移动方向分支变化" },
		{ "move.scale", "移动速度倍率变化" },
		{ "run.evt", "跑步动作状态变化" }
	};

	public string ONBIJENIKMJ(OFJDAIFPGKK LHKIBIICEFP)
	{
		return "# AI 日志\n# EnemyId=" + LHKIBIICEFP.OMLJOLDNBOE.JMMBCAFFMFE + "，怪物配置=" + LHKIBIICEFP.OMLJOLDNBOE.EEIHHPDOLBF + "，实例=" + LHKIBIICEFP.OMLJOLDNBOE.DECAHODEMEC + "，会话=" + LHKIBIICEFP.OMLJOLDNBOE.FELIKKDCHBJ + "，保留条数=" + LHKIBIICEFP.PLOJGEPEHHL + "/" + 1000 + "，状态=" + ((LHKIBIICEFP.BFNMHCFDELN == IHJNDLNKEPK.Active) ? "采集中" : "已冻结") + "\n";
	}

	public string MDBJCHFKAGE(NEBHGIIIPAJ HBPIDIGCCAA)
	{
		if (HBPIDIGCCAA == null)
		{
			return string.Empty;
		}
		string text = MFMOKINNGEC(HBPIDIGCCAA);
		return HBPIDIGCCAA.FJGEBJEBPJG.ToString("HH:mm:ss.fff") + " #" + HBPIDIGCCAA.EJINJNLEOFD + " [" + DODMFKKEDMF(HBPIDIGCCAA.MPGDGALNHOB) + "]" + (string.IsNullOrEmpty(HBPIDIGCCAA.FKDGELDHGHP) ? string.Empty : (" [" + HBPIDIGCCAA.FKDGELDHGHP + "]")) + " " + text;
	}

	public string BIPKKPNHPEL(string AJNPHCGIAKE, string DMLAAAJAFLL)
	{
		string text = (DIGKPNAENII.TryGetValue(AJNPHCGIAKE ?? string.Empty, out var value) ? value : "AI 执行状态变化");
		switch (AJNPHCGIAKE)
		{
		case "move.blocked":
		case "move.failure":
		case "move.recovery":
		case "bt.target_lost":
			return text + "：" + DMLAAAJAFLL;
		default:
			return text + "：" + GHJFMNEJJEP(HJLFDFOAFFH(DMLAAAJAFLL));
		}
	}

	private string MFMOKINNGEC(NEBHGIIIPAJ HBPIDIGCCAA)
	{
		switch (HBPIDIGCCAA.FOGGPDJOKBP)
		{
		case CIMGEFIEKLF.AiSysCore:
			return IMDLECEENPE(HBPIDIGCCAA.FDGEILFLDCM);
		case CIMGEFIEKLF.TurnMoveProbe:
			return BIPKKPNHPEL(HBPIDIGCCAA.FKDGELDHGHP, HBPIDIGCCAA.FDGEILFLDCM);
		case CIMGEFIEKLF.ActionNode:
			return NOMDFNODDDB(HBPIDIGCCAA.FDGEILFLDCM);
		default:
			if (!(HBPIDIGCCAA.FKDGELDHGHP == "BT_PERF"))
			{
				if (!string.IsNullOrEmpty(HBPIDIGCCAA.FDGEILFLDCM))
				{
					return HBPIDIGCCAA.FDGEILFLDCM;
				}
				return "未提供日志内容。";
			}
			return BPCOHNGGJIG(HBPIDIGCCAA.FDGEILFLDCM);
		}
	}

	private MMIEBNJJKLJ()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private static string BPCOHNGGJIG(string ODKPJDPIGOE)
	{
		if (string.IsNullOrEmpty(ODKPJDPIGOE))
		{
			return "BT 性能统计未提供数据。";
		}
		return ODKPJDPIGOE.Replace("[Perf]", "BT 性能统计：").Replace("window=", "统计窗口=").Replace("execs=", "执行次数=")
			.Replace("ai=", "AI 耗时=")
			.Replace("ratio=", "时间占比=")
			.Replace("maxExec=", "单次最大耗时=")
			.Replace("avgExec=", "单次平均耗时=")
			.Replace(" | total ", "；累计 ");
	}

	private static string HJLFDFOAFFH(string EFAOABPGIJN)
	{
		if (string.IsNullOrEmpty(EFAOABPGIJN))
		{
			return "无附加数据";
		}
		return EFAOABPGIJN.Replace("compNull=", "转向组件缺失=").Replace("dYaw=", "角度差=").Replace("tol=", "容差=")
			.Replace("turning=", "转向中=")
			.Replace("stalled=", "停滞=")
			.Replace("skillId=", "技能编号=")
			.Replace("ok=", "成功=")
			.Replace("rej=", "拒绝码=")
			.Replace("rotScale=", "转向倍率=")
			.Replace("step=", "单段角度=")
			.Replace("applied=", "实际写入值=")
			.Replace("speed=", "速度=")
			.Replace("spd=", "速度=")
			.Replace("stateNull=", "动画状态缺失=")
			.Replace("natural=", "自然结束=")
			.Replace("baseClip=", "基础动画=")
			.Replace("clip=", "动画=")
			.Replace("layer=", "层=")
			.Replace("elapsed=", "已等待秒数=")
			.Replace("timer=", "计时秒数=")
			.Replace("len=", "时长秒数=")
			.Replace("loop=", "循环=")
			.Replace("cb=", "结束回调=")
			.Replace("kind=", "类型=")
			.Replace("api=", "接口=")
			.Replace("val=", "数值=")
			.Replace("tree=", "行为树=")
			.Replace("goal=", "目标点=")
			.Replace("dist=", "距离=")
			.Replace("nav=", "寻路速度=")
			.Replace("cfg=", "属性速度=")
			.Replace("measured=", "实测速度=")
			.Replace("desire=", "期望速度=")
			.Replace("simVel=", "模拟速度=")
			.Replace("remain=", "剩余距离=")
			.Replace("stop=", "停止距离=")
			.Replace("path=", "路径状态=")
			.Replace("rootM=", "RootMotion=")
			.Replace("animVel=", "动画根速度=")
			.Replace("aniSpd=", "动画图速度=")
			.Replace("forward=", "前向模式=")
			.Replace("scale=", "倍率=")
			.Replace("phase=", "阶段=")
			.Replace("target=", "目标=")
			.Replace("move=", "移动状态=")
			.Replace("run=", "跑步状态=")
			.Replace("tag=", "动画标签=")
			.Replace("yaw=", "当前朝向角=")
			.Replace("rot=", "实测转角=")
			.Replace("action=", "动作=")
			.Replace("result=", "结果=")
			.Replace("RUNNING", "运行中")
			.Replace("SUCC", "成功")
			.Replace("FAIL", "失败")
			.Replace("true", "是")
			.Replace("false", "否");
	}

	private static string DODMFKKEDMF(BHOCEFCGHKB MOOIAKONNFG)
	{
		return MOOIAKONNFG switch
		{
			BHOCEFCGHKB.Perception => "感知", 
			BHOCEFCGHKB.Decision => "决策", 
			BHOCEFCGHKB.Execution => "执行", 
			BHOCEFCGHKB.Animation => "动画", 
			BHOCEFCGHKB.Navigation => "寻路", 
			_ => "系统", 
		};
	}

	public string KMNGABNNAEK(OFJDAIFPGKK LHKIBIICEFP, IList<NEBHGIIIPAJ> ENJBHIMCLOE, bool LNMPNOJOAPK)
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		stringBuilder.Append(ONBIJENIKMJ(LHKIBIICEFP));
		if (ENJBHIMCLOE == null)
		{
			return stringBuilder.ToString();
		}
		if (LNMPNOJOAPK)
		{
			for (int num = ENJBHIMCLOE.Count - 1; num >= 0; num--)
			{
				stringBuilder.AppendLine(MDBJCHFKAGE(ENJBHIMCLOE.get_Item(num)));
			}
		}
		else
		{
			for (int i = 0; i < ENJBHIMCLOE.Count; i++)
			{
				stringBuilder.AppendLine(MDBJCHFKAGE(ENJBHIMCLOE.get_Item(i)));
			}
		}
		return stringBuilder.ToString();
	}

	private static string NOMDFNODDDB(string ODKPJDPIGOE)
	{
		if (string.IsNullOrEmpty(ODKPJDPIGOE))
		{
			return "执行节点未提供日志内容。";
		}
		return HJLFDFOAFFH(ODKPJDPIGOE).Replace(" -> 运行中", "，结果=运行中").Replace(" -> 成功", "，结果=成功").Replace(" -> 失败", "，结果=失败")
			.Replace("Raising gun (timer paused, fire held)", "正在据枪，计时暂停且保持停火")
			.Replace("phase ", "阶段 ")
			.Replace("clear threat", "清空威胁值")
			.Replace("share threat to squad", "向小队共享威胁值")
			.Replace("threat", "威胁值")
			.Replace("reason", "原因")
			.Replace("RUNNING", "运行中")
			.Replace("SUCC", "成功")
			.Replace("FAIL", "失败")
			.Replace("us)", "微秒)");
	}

	private static string GHJFMNEJJEP(string EFAOABPGIJN)
	{
		return EFAOABPGIJN.Replace("frame.invalid", "模拟帧无效").Replace("aniMoveEnd", "移动动画结束").Replace("navfail", "寻路失败")
			.Replace("goal.direct", "直线移动目标")
			.Replace("reached", "已到达目标")
			.Replace("offmesh", "已脱离 NavMesh")
			.Replace("repath", "等待重新寻路")
			.Replace("pending", "等待路径计算")
			.Replace("desync", "模拟位置脱节")
			.Replace("goal", "移动目标")
			.Replace("action", "动作位移")
			.Replace("idle", "待机")
			.Replace("stop", "停止移动");
	}

	private static string IMDLECEENPE(string ODKPJDPIGOE)
	{
		if (string.IsNullOrEmpty(ODKPJDPIGOE))
		{
			return "BT 核心未提供日志内容。";
		}
		int num = ODKPJDPIGOE.IndexOf("[Core/", StringComparison.Ordinal);
		return ((num >= 0) ? ODKPJDPIGOE.Substring(num) : ODKPJDPIGOE).Replace("[Core/Switch]", "BT 核心切换：").Replace("[Core/UtilityScore]", "BT 效用评分：").Replace("[Core/NodeResult]", "BT 节点结果：")
			.Replace("[Core/Tick]", "BT 整树更新：")
			.Replace(" node=", " 节点=")
			.Replace(" type=", " 类型=")
			.Replace("tick result=", "整树更新结果=")
			.Replace("select candidate=", "选择候选=")
			.Replace("evaluate nodeIndex=", "评估节点序号=")
			.Replace("abort candidate=", "中止候选=")
			.Replace("abort child=", "中止子节点=")
			.Replace("abort action=", "中止动作=")
			.Replace("abort child", "中止子节点")
			.Replace("childResult=", "子节点结果=")
			.Replace("condition=", "条件结果=")
			.Replace("candidate=", "候选=")
			.Replace("score=", "评分=")
			.Replace("result=", "结果=")
			.Replace("action=", "动作=")
			.Replace("child=", "子节点=")
			.Replace("RUNNING", "运行中")
			.Replace("SUCC", "成功")
			.Replace("FAIL", "失败")
			.Replace("unknown", "未知");
	}
}
