using System;
using System.Collections.Generic;
using System.Linq;

public static class PHDMMBFCHDH
{
	private static readonly Dictionary<string, JPAIFIDFGDN> JGDNKMEEHAL;

	public static IEnumerable<JPAIFIDFGDN> LIHJJMOOKNP => from item in JGDNKMEEHAL.Values.Distinct()
		orderby item.MEEDAPJEEJI, item.HEAKDELLBPK
		select item;

	private static IGJEEDCFKLF PHEDDMOBEBD(string IHCHOJFOAAJ, string LOFOELMBDBM, string PAPJDGEPNMB = "string", string ILCDJPJKMIA = "")
	{
		Type iGBOMAGPHLB = PAPJDGEPNMB switch
		{
			"bool" => typeof(bool), 
			"int" => typeof(int), 
			"float" => typeof(float), 
			_ => typeof(string), 
		};
		return new IGJEEDCFKLF
		{
			BJHIGAPDGBP = IHCHOJFOAAJ,
			HEAKDELLBPK = LOFOELMBDBM,
			IGBOMAGPHLB = iGBOMAGPHLB,
			EAJIPAJNGOG = ILCDJPJKMIA
		};
	}

	public static void JDLLIEOFDGG(string IKELHLAOFBI, IEnumerable<IGJEEDCFKLF> BAGHMHCNPFB)
	{
		if (EJFKOLNJNDA(IKELHLAOFBI, out var LPKBAELNKLH))
		{
			LPKBAELNKLH.MLALMLBANCM.Clear();
			if (BAGHMHCNPFB != null)
			{
				LPKBAELNKLH.MLALMLBANCM.AddRange(BAGHMHCNPFB);
			}
		}
	}

	private static void OFGGLCDPNJB()
	{
		string[] array = new string[60]
		{
			"白色淡出", "白色淡入", "背景抖动", "背景抖动结束", "背景结束", "背景褪色", "背景褪色结束", "背景显示", "背景音播放", "背景音结束",
			"背景音音量改变", "地图结束", "地图显示", "对话UI格式", "二级平层通讯结束", "二级平层通讯开始", "二级平层通讯中", "黑屏转场", "黑屏转场（褪色）", "环境音播放",
			"环境音结束", "环境音音量改变", "角色出画", "角色结束", "角色入画", "角色褪色", "角色褪色结束", "角色遮罩（黑）", "角色显示", "角色表情",
			"镜头移动和缩放", "镜头移动和缩放测试", "剧情结束", "全局褪色", "全局褪色结束", "视频播放", "双层背景结束（指挥室）", "双层背景显示（指挥室）", "特效结束", "特效显示",
			"通讯结束", "通讯开始", "通讯中", "物品结束", "物品显示", "物体抖动", "物体抖动（撞击）", "物体抖动结束", "物体放大及移动", "物体透明度修改",
			"物体虚化", "物体虚化结束", "物体shader修改", "效果-正常开车", "音效播放", "音效结束", "音效音量改变", "CG切换", "效果-物体压暗开始", "效果-物体压暗结束"
		};
		foreach (string text in array)
		{
			LDLOOKIHCMO("Macro:" + text, text, "宏指令", true, PHEDDMOBEBD("Arg1", "Arg1"), PHEDDMOBEBD("Arg2", "Arg2"), PHEDDMOBEBD("Arg3", "Arg3"), PHEDDMOBEBD("Arg4", "Arg4"), PHEDDMOBEBD("Arg5", "Arg5"), PHEDDMOBEBD("Arg6", "Arg6"), PHEDDMOBEBD("Arg7", "Arg7"), PHEDDMOBEBD("Arg8", "Arg8"));
		}
	}

	private static void JAHGKHBLIMH()
	{
		LDLOOKIHCMO("Character", "Character", "角色", PHEDDMOBEBD("Arg1", "角色名"), PHEDDMOBEBD("Arg2", "表情/动作"), PHEDDMOBEBD("Arg3", "位置"), PHEDDMOBEBD("Arg6", "淡入时间", "float"), PHEDDMOBEBD("Arg7", "延迟时间", "float"));
		LDLOOKIHCMO("CharacterExpression", "CharacterExpression", "角色", PHEDDMOBEBD("Arg1", "角色名"), PHEDDMOBEBD("Arg2", "表情参数"), PHEDDMOBEBD("Arg3", "延迟时间", "float"));
		LDLOOKIHCMO("Ambient", "Ambient", "音频", PHEDDMOBEBD("Arg1", "音效名"), PHEDDMOBEBD("Arg2", "循环", "bool"), PHEDDMOBEBD("Arg3", "音量", "float"), PHEDDMOBEBD("Arg6", "淡入时间", "float"));
		LDLOOKIHCMO("StopAmbient", "StopAmbient", "音频", PHEDDMOBEBD("Arg1", "音效名"), PHEDDMOBEBD("Arg6", "淡出时间", "float"));
		LDLOOKIHCMO("GlobalFade", "GlobalFade", "转场", PHEDDMOBEBD("Arg1", "颜色"), PHEDDMOBEBD("Arg2", "目标Alpha", "float"), PHEDDMOBEBD("Arg6", "时间", "float"), PHEDDMOBEBD("Arg7", "延迟时间", "float"));
		LDLOOKIHCMO("Communication", "Communication", "UI", PHEDDMOBEBD("Arg1", "状态"), PHEDDMOBEBD("Arg2", "角色名"), PHEDDMOBEBD("Arg3", "位置"), PHEDDMOBEBD("Arg7", "延迟时间", "float"));
		LDLOOKIHCMO("SetUIFormat", "SetUIFormat", "UI", PHEDDMOBEBD("Arg1", "UI格式"));
		LDLOOKIHCMO("SetNarrationAvatar", "旁白头像", "UI", PHEDDMOBEBD("Arg1", "头像资源名"));
		LDLOOKIHCMO("SetItemAlpha", "SetItemAlpha", "图像", PHEDDMOBEBD("Arg1", "目标名称"), PHEDDMOBEBD("Arg2", "透明度", "float"), PHEDDMOBEBD("Arg6", "时间", "float"), PHEDDMOBEBD("Arg7", "延迟时间", "float"));
		LDLOOKIHCMO("SetItemBlur", "SetItemBlur", "图像", PHEDDMOBEBD("Arg1", "目标名称"), PHEDDMOBEBD("Arg2", "模糊程度", "float"), PHEDDMOBEBD("Arg6", "时间", "float"), PHEDDMOBEBD("Arg7", "延迟时间", "float"));
		LDLOOKIHCMO("PlotOver", "PlotOver", "流程");
	}

	static PHDMMBFCHDH()
	{
		JGDNKMEEHAL = new Dictionary<string, JPAIFIDFGDN>(StringComparer.OrdinalIgnoreCase);
		ABPNJIPMGEP();
		JAHGKHBLIMH();
		OFGGLCDPNJB();
		KOEEFKGADAB();
	}

	public static MKKDKGOLNNB COKLNKHMAIG(string IMBDBDFDNLH, MKKDKGOLNNB ILCDJPJKMIA = MKKDKGOLNNB.NoWait)
	{
		if (!Enum.TryParse<MKKDKGOLNNB>(IMBDBDFDNLH?.Trim(), ignoreCase: true, out var result))
		{
			return ILCDJPJKMIA;
		}
		return result;
	}

	private static void KOEEFKGADAB()
	{
		CNLDILDNFLA("AddEffect", PHEDDMOBEBD("Arg1", "角色名"), PHEDDMOBEBD("Arg2", "图片名称"), PHEDDMOBEBD("Arg7", "延迟时间"), PHEDDMOBEBD("WaitType", "等待类型"));
		CNLDILDNFLA("Bg", PHEDDMOBEBD("Arg1", "背景图片"), PHEDDMOBEBD("Arg3", "图层名称"), PHEDDMOBEBD("Arg6", "淡入时间", "float"), PHEDDMOBEBD("Arg7", "延迟时间"), PHEDDMOBEBD("Arg8", "缓动类型"));
		CNLDILDNFLA("BgOff", PHEDDMOBEBD("Arg1", "背景"), PHEDDMOBEBD("Arg6", "淡出时间", "float"), PHEDDMOBEBD("Arg7", "延迟时间", "string", "0"));
		CNLDILDNFLA("Bgm", PHEDDMOBEBD("Arg1", "音效名"), PHEDDMOBEBD("Arg3", "音量", "float"), PHEDDMOBEBD("Arg5", "淡出时间", "float"), PHEDDMOBEBD("Arg6", "淡入时间", "float"));
		CNLDILDNFLA("ChangeLayer", PHEDDMOBEBD("Arg1", "目标角色"), PHEDDMOBEBD("Arg3", "层级名称"), PHEDDMOBEBD("Arg6", "淡入时间", "float"), PHEDDMOBEBD("Arg7", "延迟时间"));
		CNLDILDNFLA("ChangeMessageWindow", PHEDDMOBEBD("Arg1", "名称"));
		CNLDILDNFLA("ChangeSoundVolume", PHEDDMOBEBD("Arg1", "group"), PHEDDMOBEBD("Arg2", "音量", "float"), PHEDDMOBEBD("Arg3", "ID"), PHEDDMOBEBD("Arg6", "渐变时间", "float"), PHEDDMOBEBD("Arg7", "延迟时间"));
		CNLDILDNFLA("CharacterOff", PHEDDMOBEBD("Arg1", "角色名"), PHEDDMOBEBD("Arg6", "渐变时间", "float"), PHEDDMOBEBD("Arg7", "延迟时间"));
		CNLDILDNFLA("CustomCharacter", PHEDDMOBEBD("Arg1", "角色名"), PHEDDMOBEBD("Arg3", "层级名称"), PHEDDMOBEBD("Arg4", "目标坐标X", "float"), PHEDDMOBEBD("Arg5", "目标坐标Y", "float"), PHEDDMOBEBD("Arg6", "渐变时间", "float"), PHEDDMOBEBD("Arg7", "延迟时间"));
		CNLDILDNFLA("DisableClick", PHEDDMOBEBD("Arg1", "是否需要恢复", "bool"), PHEDDMOBEBD("Arg6", "停留时长", "float"));
		CNLDILDNFLA("GuiActive", PHEDDMOBEBD("Arg1", "UI节点名称"), PHEDDMOBEBD("Arg2", "是否激活", "float"));
		CNLDILDNFLA("GuiFadeOut", PHEDDMOBEBD("Arg1", "UI节点名称"), PHEDDMOBEBD("Arg2", "淡出时长", "float"));
		CNLDILDNFLA("LipSync", PHEDDMOBEBD("Arg1", "目标名称"));
		CNLDILDNFLA("LipSyncOff", PHEDDMOBEBD("Arg1", "目标名称"), PHEDDMOBEBD("Arg2", "延迟时间"));
		CNLDILDNFLA("Param", PHEDDMOBEBD("Arg1", "表达式"));
		CNLDILDNFLA("Particle", PHEDDMOBEBD("Arg1", "名称"), PHEDDMOBEBD("Arg3", "层级名称"), PHEDDMOBEBD("Arg7", "延迟时间"));
		CNLDILDNFLA("ParticleOff", PHEDDMOBEBD("Arg1", "名称"), PHEDDMOBEBD("Arg2", "停止类型"), PHEDDMOBEBD("Arg6", "渐变时间", "float"), PHEDDMOBEBD("Arg7", "延迟时间"));
		CNLDILDNFLA("PlayCharAnim", PHEDDMOBEBD("Arg1", "角色名称"), PHEDDMOBEBD("Arg2", "状态名"));
		CNLDILDNFLA("RuleFadeIn", PHEDDMOBEBD("Arg1", "目标名称"), PHEDDMOBEBD("Arg4", "是否需要清除", "bool"), PHEDDMOBEBD("Arg5", "targetVar"), PHEDDMOBEBD("Arg6", "渐变时间", "float"));
		CNLDILDNFLA("RuleFadeOut", PHEDDMOBEBD("Arg1", "目标名称"), PHEDDMOBEBD("Arg4", "是否需要清除", "bool"), PHEDDMOBEBD("Arg5", "targetVar"), PHEDDMOBEBD("Arg6", "渐变时间", "float"), PHEDDMOBEBD("Arg7", "延迟时间"), PHEDDMOBEBD("WaitType", "等待类型"));
		CNLDILDNFLA("Se", PHEDDMOBEBD("Arg1", "音效名"), PHEDDMOBEBD("Arg2", "是否循环播放", "bool"), PHEDDMOBEBD("Arg3", "音量", "float"), PHEDDMOBEBD("Arg5", "淡出时间", "float"), PHEDDMOBEBD("Arg5", "延迟时间", "float"), PHEDDMOBEBD("Arg6", "淡入时间", "float"));
		CNLDILDNFLA("SetShader", PHEDDMOBEBD("Arg1", "目标名称"), PHEDDMOBEBD("Arg2", "shader变量名称"), PHEDDMOBEBD("Arg3", "shader变量值", "float"), PHEDDMOBEBD("Arg4", "所使用的默认值", "int"), PHEDDMOBEBD("Arg7", "延迟时间"), PHEDDMOBEBD("WaitType", "等待类型"));
		CNLDILDNFLA("SetShaderColor", PHEDDMOBEBD("Arg1", "目标名称"), PHEDDMOBEBD("Arg2", "shader变量名称"), PHEDDMOBEBD("Arg3", "from Color"), PHEDDMOBEBD("Arg4", "to Color"), PHEDDMOBEBD("WaitType", "等待类型"));
		CNLDILDNFLA("SetShaderFloat", PHEDDMOBEBD("Arg1", "目标名称"), PHEDDMOBEBD("Arg2", "shader变量名称"), PHEDDMOBEBD("Arg3", "from Value", "float"), PHEDDMOBEBD("Arg4", "to Value", "float"), PHEDDMOBEBD("WaitType", "等待类型"));
		CNLDILDNFLA("SetTrigger", PHEDDMOBEBD("Arg1", "目标名称"), PHEDDMOBEBD("Arg2", "触发器名称"), PHEDDMOBEBD("Arg3", "延迟时间"));
		CNLDILDNFLA("Shake", PHEDDMOBEBD("Arg1", "目标名称"), PHEDDMOBEBD("Arg3", "参数字符串"), PHEDDMOBEBD("WaitType", "等待类型"));
		CNLDILDNFLA("Sprite", PHEDDMOBEBD("Arg1", "物品名称"), PHEDDMOBEBD("Arg3", "层级名称"), PHEDDMOBEBD("Arg4", "X坐标", "float"), PHEDDMOBEBD("Arg5", "Y坐标", "float"), PHEDDMOBEBD("WaitType", "等待类型"));
		CNLDILDNFLA("SpriteOff", PHEDDMOBEBD("Arg1", "物品名称"));
		CNLDILDNFLA("StopBgm");
		CNLDILDNFLA("StopSe", PHEDDMOBEBD("Arg1", "音效名"));
		CNLDILDNFLA("Tween", PHEDDMOBEBD("Arg1", "特效名"), PHEDDMOBEBD("Arg2", "类型"), PHEDDMOBEBD("Arg3", "参数"), PHEDDMOBEBD("Arg4", "缓动类型"), PHEDDMOBEBD("Arg5", "循环类型"), PHEDDMOBEBD("Arg7", "延迟时间"), PHEDDMOBEBD("WaitType", "等待类型"));
		CNLDILDNFLA("TweenOff", PHEDDMOBEBD("Arg1", "名称"), PHEDDMOBEBD("Arg7", "延迟时间"));
		CNLDILDNFLA("Video", PHEDDMOBEBD("Arg1", "视频名称"), PHEDDMOBEBD("Arg2", "相机节点名称"));
		CNLDILDNFLA("Wait", PHEDDMOBEBD("Arg6", "等待时间", "float"));
		CNLDILDNFLA("ZoomCamera", PHEDDMOBEBD("Arg1", "目标名称"), PHEDDMOBEBD("Arg2", "缩放比例"), PHEDDMOBEBD("Arg3", "缩放中心X"), PHEDDMOBEBD("Arg4", "缩放中心Y"), PHEDDMOBEBD("Arg5", "缓动类型"), PHEDDMOBEBD("Arg6", "持续时间", "float"), PHEDDMOBEBD("Arg7", "延迟时间"), PHEDDMOBEBD("WaitType", "等待类型"));
		CNLDILDNFLA("Macro:CG切换", PHEDDMOBEBD("Arg1", "上一张CG名"), PHEDDMOBEBD("Arg2", "下一张CG名"), PHEDDMOBEBD("Arg3", "上一张CG淡出时间", "float"), PHEDDMOBEBD("Arg4", "下一张CG淡入时间", "float"));
		CNLDILDNFLA("Macro:二级平层通讯中", PHEDDMOBEBD("Arg1", "角色名"), PHEDDMOBEBD("Arg2", "延迟时间", "float"));
		CNLDILDNFLA("Macro:二级平层通讯开始", PHEDDMOBEBD("Arg1", "角色名"), PHEDDMOBEBD("Arg2", "位置（对应左、中、右）", "string", "中"), PHEDDMOBEBD("Arg3", "二级位置（对应左、中、右）", "string", "物品中-二级"), PHEDDMOBEBD("Arg4", "延迟时间", "float"));
		CNLDILDNFLA("Macro:二级平层通讯结束", PHEDDMOBEBD("Arg1", "角色名"), PHEDDMOBEBD("Arg2", "二级位置（对应左、中、右）", "string", "物品中-二级"), PHEDDMOBEBD("Arg3", "延迟时间", "float", "0.5"));
		CNLDILDNFLA("Macro:全局褪色", PHEDDMOBEBD("Arg1", "淡入时间", "float", "0.5"), PHEDDMOBEBD("Arg2", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:全局褪色结束", PHEDDMOBEBD("Arg1", "淡入时间", "float", "0.5"), PHEDDMOBEBD("Arg2", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:剧情结束", PHEDDMOBEBD("Arg1", "开始结束时间", "float", "4"));
		CNLDILDNFLA("Macro:双层背景显示（指挥室）", PHEDDMOBEBD("Arg1", "内景图", "string", "BG_None_Carriage_01"), PHEDDMOBEBD("Arg2", "外景图"), PHEDDMOBEBD("Arg3", "淡入时间", "float"), PHEDDMOBEBD("Arg4", "延迟时间", "float"), PHEDDMOBEBD("Arg5", "mask", "string", "BG_None_Carriage_01_Mask"));
		CNLDILDNFLA("Macro:双层背景结束（指挥室）", PHEDDMOBEBD("Arg1", "内景图"), PHEDDMOBEBD("Arg2", "外景图"), PHEDDMOBEBD("Arg3", "淡出时间", "float"), PHEDDMOBEBD("Arg4", "延迟时间", "float"));
		CNLDILDNFLA("Macro:地图显示", PHEDDMOBEBD("Arg1", "地图名"), PHEDDMOBEBD("Arg2", "淡入时间", "float", "0"), PHEDDMOBEBD("Arg3", "层级"), PHEDDMOBEBD("Arg4", "X轴位移", "float", "0"), PHEDDMOBEBD("Arg5", "Y轴位移", "float", "0"), PHEDDMOBEBD("Arg6", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:地图结束", PHEDDMOBEBD("Arg1", "物品名"), PHEDDMOBEBD("Arg2", "淡出时间", "float", "0"), PHEDDMOBEBD("Arg3", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:对话UI格式", PHEDDMOBEBD("Arg1", "UI格式"));
		CNLDILDNFLA("Macro:效果-正常开车", PHEDDMOBEBD("Arg1", "背景名"), PHEDDMOBEBD("Arg2", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:物体shader修改", PHEDDMOBEBD("Arg1", "物体名"), PHEDDMOBEBD("Arg2", "shader名"), PHEDDMOBEBD("Arg3", "初始值", "float"), PHEDDMOBEBD("Arg4", "结束值", "float"), PHEDDMOBEBD("Arg5", "变化时间", "float", "0"), PHEDDMOBEBD("Arg6", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:物体抖动", PHEDDMOBEBD("Arg1", "物体名"), PHEDDMOBEBD("Arg2", "抖动时间", "float", "1"), PHEDDMOBEBD("Arg3", "抖动间隔", "float", "0"), PHEDDMOBEBD("Arg4", "水平抖动幅度", "float", "15"), PHEDDMOBEBD("Arg5", "垂直抖动幅度", "float"), PHEDDMOBEBD("Arg6", "循环次数（0为无限）", "int"), PHEDDMOBEBD("Arg7", "延迟时间", "float"));
		CNLDILDNFLA("Macro:物体抖动结束", PHEDDMOBEBD("Arg1", "物体名"), PHEDDMOBEBD("Arg2", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:物体抖动（撞击）", PHEDDMOBEBD("Arg1", "物体名"), PHEDDMOBEBD("Arg2", "持续时间", "float", "1"), PHEDDMOBEBD("Arg3", "水平抖动幅度", "float", "0"), PHEDDMOBEBD("Arg4", "竖直抖动幅度", "float", "15"), PHEDDMOBEBD("Arg5", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:物体放大及移动", PHEDDMOBEBD("Arg1", "物体名"), PHEDDMOBEBD("Arg2", "放大倍率", "float", "1"), PHEDDMOBEBD("Arg3", "移动时间", "float", "0"), PHEDDMOBEBD("Arg4", "X轴位移", "float", "0"), PHEDDMOBEBD("Arg5", "Y轴位移", "float", "0"), PHEDDMOBEBD("Arg6", "移动模式"), PHEDDMOBEBD("Arg7", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:物体虚化", PHEDDMOBEBD("Arg1", "物体名"), PHEDDMOBEBD("Arg2", "模糊程度", "float", "0.8"), PHEDDMOBEBD("Arg3", "过渡时间", "float", "0.5"), PHEDDMOBEBD("Arg4", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:物体虚化结束", PHEDDMOBEBD("Arg1", "物体名"), PHEDDMOBEBD("Arg2", "过渡时间", "float", "0.5"), PHEDDMOBEBD("Arg3", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:物体透明度修改", PHEDDMOBEBD("Arg1", "物体名"), PHEDDMOBEBD("Arg2", "透明度", "float"), PHEDDMOBEBD("Arg3", "变化时间", "float"), PHEDDMOBEBD("Arg4", "延迟时间", "float"));
		CNLDILDNFLA("Macro:物品显示", PHEDDMOBEBD("Arg1", "物品名"), PHEDDMOBEBD("Arg2", "淡入时间", "float", "0"), PHEDDMOBEBD("Arg3", "层级（位置）"), PHEDDMOBEBD("Arg4", "X轴位移", "float", "0"), PHEDDMOBEBD("Arg5", "Y轴位移", "float", "0"), PHEDDMOBEBD("Arg6", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:物品结束", PHEDDMOBEBD("Arg1", "物品名"), PHEDDMOBEBD("Arg2", "淡出时间", "float", "0"), PHEDDMOBEBD("Arg3", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:特效显示", PHEDDMOBEBD("Arg1", "特效名"), PHEDDMOBEBD("Arg2", "X轴位置", "float"), PHEDDMOBEBD("Arg3", "Y轴位置", "float"), PHEDDMOBEBD("Arg4", "层级layer", "string", "EffectLayer"), PHEDDMOBEBD("Arg5", "延迟时间", "float"));
		CNLDILDNFLA("Macro:特效结束", PHEDDMOBEBD("Arg1", "特效名"), PHEDDMOBEBD("Arg2", "淡出时间", "float", "0"), PHEDDMOBEBD("Arg3", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:环境音播放", PHEDDMOBEBD("Arg1", "音效名"), PHEDDMOBEBD("Arg2", "淡入时间", "float", "2"), PHEDDMOBEBD("Arg3", "音量", "float", "1"), PHEDDMOBEBD("Arg4", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:环境音结束", PHEDDMOBEBD("Arg1", "音效名"), PHEDDMOBEBD("Arg2", "淡出时间", "float", "2"), PHEDDMOBEBD("Arg3", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:环境音音量改变", PHEDDMOBEBD("Arg1", "音效名"), PHEDDMOBEBD("Arg2", "变化时间", "float", "0"), PHEDDMOBEBD("Arg3", "音量", "float", "1"), PHEDDMOBEBD("Arg4", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:白色淡入", PHEDDMOBEBD("Arg1", "淡入的对象"), PHEDDMOBEBD("Arg2", "延迟时间", "float"), PHEDDMOBEBD("Arg3", "淡入时间", "float", "1"));
		CNLDILDNFLA("Macro:白色淡出", PHEDDMOBEBD("Arg1", "淡出的对象"), PHEDDMOBEBD("Arg2", "延迟时间", "float"), PHEDDMOBEBD("Arg3", "淡出时间", "float", "1"));
		CNLDILDNFLA("Macro:背景抖动", PHEDDMOBEBD("Arg1", "背景名"), PHEDDMOBEBD("Arg2", "抖动时间", "float", "1"), PHEDDMOBEBD("Arg3", "抖动间隔时间", "float"), PHEDDMOBEBD("Arg4", "水平抖动幅度", "float"), PHEDDMOBEBD("Arg5", "垂直抖动幅度", "float"), PHEDDMOBEBD("Arg6", "是否循环（0为无限）", "float"), PHEDDMOBEBD("Arg7", "延迟时间", "float"));
		CNLDILDNFLA("Macro:背景抖动结束", PHEDDMOBEBD("Arg1", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:背景显示", PHEDDMOBEBD("Arg1", "背景图片"), PHEDDMOBEBD("Arg2", "淡入时间", "float", "2"), PHEDDMOBEBD("Arg3", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:背景结束", PHEDDMOBEBD("Arg1", "背景名"), PHEDDMOBEBD("Arg2", "淡出时间", "float", "2"), PHEDDMOBEBD("Arg3", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:背景褪色", PHEDDMOBEBD("Arg1", "背景图片"), PHEDDMOBEBD("Arg2", "淡入时间", "float"), PHEDDMOBEBD("Arg3", "延迟时间", "float"));
		CNLDILDNFLA("Macro:背景褪色结束", PHEDDMOBEBD("Arg1", "淡入时间", "float"), PHEDDMOBEBD("Arg2", "延迟时间", "float"));
		CNLDILDNFLA("Macro:背景音播放", PHEDDMOBEBD("Arg1", "音效名"), PHEDDMOBEBD("Arg2", "淡入时间", "float", "2"), PHEDDMOBEBD("Arg3", "音量", "float", "1"), PHEDDMOBEBD("Arg4", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:背景音结束", PHEDDMOBEBD("Arg1", "淡出时间", "float", "2"), PHEDDMOBEBD("Arg2", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:背景音音量改变", PHEDDMOBEBD("Arg1", "音效名"), PHEDDMOBEBD("Arg2", "变化时间", "float", "0"), PHEDDMOBEBD("Arg3", "音量", "float", "1"), PHEDDMOBEBD("Arg4", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:视频播放", PHEDDMOBEBD("Arg1", "视频名"));
		CNLDILDNFLA("Macro:角色入画", PHEDDMOBEBD("Arg1", "角色名"), PHEDDMOBEBD("Arg2", "延迟时间", "float"));
		CNLDILDNFLA("Macro:角色出画", PHEDDMOBEBD("Arg1", "角色名"), PHEDDMOBEBD("Arg2", "延迟时间", "float"));
		CNLDILDNFLA("Macro:角色显示", PHEDDMOBEBD("Arg1", "角色名"), PHEDDMOBEBD("Arg2", "淡入时间", "float", "2"), PHEDDMOBEBD("Arg3", "层级（位置）"), PHEDDMOBEBD("Arg4", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:角色结束", PHEDDMOBEBD("Arg1", "角色名"), PHEDDMOBEBD("Arg2", "淡出时间", "float", "2"), PHEDDMOBEBD("Arg3", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:角色表情", PHEDDMOBEBD("Arg1", "角色名"), PHEDDMOBEBD("Arg2", "分组（包含表情、变化时间两个参数）"), PHEDDMOBEBD("Arg3", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:角色褪色", PHEDDMOBEBD("Arg1", "淡出时间", "float"), PHEDDMOBEBD("Arg2", "延迟时间", "float"));
		CNLDILDNFLA("Macro:角色褪色结束", PHEDDMOBEBD("Arg1", "淡出时间", "float"), PHEDDMOBEBD("Arg2", "延迟时间", "float"));
		CNLDILDNFLA("Macro:角色遮罩（黑）", PHEDDMOBEBD("Arg1", "角色名"), PHEDDMOBEBD("Arg2", "黑的程度", "float", "1"), PHEDDMOBEBD("Arg3", "覆盖范围（从上到下）", "float", "-0.27"), PHEDDMOBEBD("Arg4", "变化时间", "float", "0"), PHEDDMOBEBD("Arg5", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:效果-物体压暗开始", PHEDDMOBEBD("Arg1", "物体名"), PHEDDMOBEBD("Arg2", "压暗高度（从上到下）", "float", "-0.2"), PHEDDMOBEBD("Arg3", "压暗程度", "float", "0.85"), PHEDDMOBEBD("Arg4", "变化时间", "float", "0.4"), PHEDDMOBEBD("Arg5", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:效果-物体压暗结束", PHEDDMOBEBD("Arg1", "物体名"), PHEDDMOBEBD("Arg2", "原压暗程度", "float", "0.85"), PHEDDMOBEBD("Arg3", "变化时间", "float", "0.4"), PHEDDMOBEBD("Arg4", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:通讯中", PHEDDMOBEBD("Arg1", "角色名"), PHEDDMOBEBD("Arg2", "是否有二级平层效果", "bool", "false"), PHEDDMOBEBD("Arg3", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:通讯开始", PHEDDMOBEBD("Arg1", "角色名"), PHEDDMOBEBD("Arg2", "位置（物品中 或 物品左 或 物品右）", "string", "物品中"), PHEDDMOBEBD("Arg3", "延迟时间", "float"));
		CNLDILDNFLA("Macro:通讯结束", PHEDDMOBEBD("Arg1", "角色名"), PHEDDMOBEBD("Arg2", "位置（物品中 或 物品左 或 物品右）", "string", "物品中"), PHEDDMOBEBD("Arg3", "延迟时间", "float"));
		CNLDILDNFLA("Macro:镜头移动和缩放", PHEDDMOBEBD("Arg1", "缩放比例", "float", "1"), PHEDDMOBEBD("Arg2", "X轴位置", "float", "0"), PHEDDMOBEBD("Arg3", "Y轴位置", "float", "0"), PHEDDMOBEBD("Arg4", "移动模式"), PHEDDMOBEBD("Arg5", "移动时间", "float", "0.5"), PHEDDMOBEBD("Arg6", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:镜头移动和缩放测试", PHEDDMOBEBD("Arg1", "Size", "float", "1"), PHEDDMOBEBD("Arg2", "X轴坐标", "float", "0"), PHEDDMOBEBD("Arg3", "Y轴坐标", "float", "0"), PHEDDMOBEBD("Arg4", "移动时间", "float", "0"), PHEDDMOBEBD("Arg5", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:音效播放", PHEDDMOBEBD("Arg1", "音效名"), PHEDDMOBEBD("Arg2", "淡入时间", "float", "0"), PHEDDMOBEBD("Arg3", "音量", "float", "1"), PHEDDMOBEBD("Arg4", "是否循环", "bool", "false"), PHEDDMOBEBD("Arg5", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:音效结束", PHEDDMOBEBD("Arg1", "音效名"), PHEDDMOBEBD("Arg2", "淡出时间", "float", "0"), PHEDDMOBEBD("Arg3", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:音效音量改变", PHEDDMOBEBD("Arg1", "音效名"), PHEDDMOBEBD("Arg2", "变化时间", "float", "0"), PHEDDMOBEBD("Arg3", "音量", "float", "1"), PHEDDMOBEBD("Arg4", "延迟时间", "float", "0"));
		CNLDILDNFLA("Macro:黑屏转场", PHEDDMOBEBD("Arg1", "上一张背景图"), PHEDDMOBEBD("Arg2", "下一张背景图"), PHEDDMOBEBD("Arg3", "等待时间（≥0.8）", "float", "0.8"));
		CNLDILDNFLA("Macro:黑屏转场（褪色）", PHEDDMOBEBD("Arg1", "上一张背景图"), PHEDDMOBEBD("Arg2", "下一张背景图"), PHEDDMOBEBD("Arg3", "等待时间（≥0.8）", "float", "0.8"));
	}

	private static void LDLOOKIHCMO(string IHCHOJFOAAJ, string LOFOELMBDBM, string AOOKDDNLFPK, params IGJEEDCFKLF[] BAGHMHCNPFB)
	{
		LDLOOKIHCMO(IHCHOJFOAAJ, LOFOELMBDBM, AOOKDDNLFPK, OLNNAAKIJLI: false, BAGHMHCNPFB);
	}

	private static void CNLDILDNFLA(string IHCHOJFOAAJ, params IGJEEDCFKLF[] BAGHMHCNPFB)
	{
		if (EJFKOLNJNDA(IHCHOJFOAAJ, out var LPKBAELNKLH))
		{
			LPKBAELNKLH.MLALMLBANCM.Clear();
			LPKBAELNKLH.MLALMLBANCM.AddRange(BAGHMHCNPFB);
		}
	}

	private static void ABPNJIPMGEP()
	{
		LDLOOKIHCMO("AddEffect", "AddEffect", "图像", PHEDDMOBEBD("Arg1", "角色名"), PHEDDMOBEBD("Arg2", "图片名称"), PHEDDMOBEBD("Arg7", "延迟时间", "float"), PHEDDMOBEBD("WaitType", "等待类型"));
		LDLOOKIHCMO("Bg", "Bg", "背景", PHEDDMOBEBD("Arg1", "背景图片"), PHEDDMOBEBD("Arg3", "图层名称"), PHEDDMOBEBD("Arg6", "淡入时间", "float"), PHEDDMOBEBD("Arg7", "延迟时间", "float"), PHEDDMOBEBD("Arg8", "缓动类型"));
		LDLOOKIHCMO("Bgm", "Bgm", "音频", PHEDDMOBEBD("Arg1", "音效名"), PHEDDMOBEBD("Arg3", "音量", "float"), PHEDDMOBEBD("Arg5", "淡出时间", "float"), PHEDDMOBEBD("Arg6", "淡入时间", "float"));
		LDLOOKIHCMO("BgOff", "BgOff", "背景", PHEDDMOBEBD("Arg1", "背景"), PHEDDMOBEBD("Arg6", "淡出时间", "float"), PHEDDMOBEBD("Arg7", "延迟时间", "float"));
		LDLOOKIHCMO("ChangeLayer", "ChangeLayer", "图像", PHEDDMOBEBD("Arg1", "目标角色"), PHEDDMOBEBD("Arg3", "层级名称"), PHEDDMOBEBD("Arg6", "淡入时间", "float"), PHEDDMOBEBD("Arg7", "延迟时间", "float"));
		LDLOOKIHCMO("ChangeMessageWindow", "ChangeMessageWindow", "UI", PHEDDMOBEBD("Arg1", "名称"));
		LDLOOKIHCMO("ChangeSoundVolume", "ChangeSoundVolume", "音频", PHEDDMOBEBD("Arg1", "Group"), PHEDDMOBEBD("Arg2", "音量", "float"), PHEDDMOBEBD("Arg3", "ID"), PHEDDMOBEBD("Arg6", "渐变时间", "float"), PHEDDMOBEBD("Arg7", "延迟时间", "float"));
		LDLOOKIHCMO("CharacterOff", "CharacterOff", "角色", PHEDDMOBEBD("Arg1", "角色名"), PHEDDMOBEBD("Arg6", "渐变时间", "float"), PHEDDMOBEBD("Arg7", "延迟时间", "float"));
		LDLOOKIHCMO("CustomCharacter", "CustomCharacter", "角色", PHEDDMOBEBD("Arg1", "角色名"), PHEDDMOBEBD("Arg3", "层级名称"), PHEDDMOBEBD("Arg4", "目标坐标X", "float"), PHEDDMOBEBD("Arg5", "目标坐标Y", "float"), PHEDDMOBEBD("Arg6", "渐变时间", "float"), PHEDDMOBEBD("Arg7", "延迟时间", "float"));
		LDLOOKIHCMO("DisableClick", "DisableClick", "流程", PHEDDMOBEBD("Arg1", "是否恢复", "bool"), PHEDDMOBEBD("Arg6", "停留时长", "float"));
		LDLOOKIHCMO("GuiActive", "GuiActive", "UI", PHEDDMOBEBD("Arg1", "UI节点名称"), PHEDDMOBEBD("Arg2", "是否激活", "bool"));
		LDLOOKIHCMO("GuiFadeOut", "GuiFadeOut", "UI", PHEDDMOBEBD("Arg1", "UI节点名称"), PHEDDMOBEBD("Arg2", "淡出时长", "float"));
		LDLOOKIHCMO("LipSync", "LipSync", "角色", PHEDDMOBEBD("Arg1", "目标名称"));
		LDLOOKIHCMO("LipSyncOff", "LipSyncOff", "角色", PHEDDMOBEBD("Arg1", "目标名称"), PHEDDMOBEBD("Arg2", "延迟时间", "float"));
		LDLOOKIHCMO("Param", "Param", "流程", PHEDDMOBEBD("Arg1", "表达式"));
		LDLOOKIHCMO("Particle", "Particle", "图像", PHEDDMOBEBD("Arg1", "名称"), PHEDDMOBEBD("Arg3", "层级名称"), PHEDDMOBEBD("Arg7", "延迟时间", "float"));
		LDLOOKIHCMO("ParticleOff", "ParticleOff", "图像", PHEDDMOBEBD("Arg1", "名称"), PHEDDMOBEBD("Arg2", "停止类型"), PHEDDMOBEBD("Arg6", "渐变时间", "float"), PHEDDMOBEBD("Arg7", "延迟时间", "float"));
		LDLOOKIHCMO("PlayCharAnim", "PlayCharAnim", "角色", PHEDDMOBEBD("Arg1", "角色名称"), PHEDDMOBEBD("Arg2", "状态名"));
		LDLOOKIHCMO("RuleFadeIn", "RuleFadeIn", "转场", PHEDDMOBEBD("Arg1", "目标名称"), PHEDDMOBEBD("Arg4", "是否清除", "bool"), PHEDDMOBEBD("Arg5", "TargetVar"), PHEDDMOBEBD("Arg6", "渐变时间", "float"));
		LDLOOKIHCMO("RuleFadeOut", "RuleFadeOut", "转场", PHEDDMOBEBD("Arg1", "目标名称"), PHEDDMOBEBD("Arg4", "是否清除", "bool"), PHEDDMOBEBD("Arg5", "TargetVar"), PHEDDMOBEBD("Arg6", "渐变时间", "float"), PHEDDMOBEBD("Arg7", "延迟时间", "float"), PHEDDMOBEBD("WaitType", "等待类型"));
		LDLOOKIHCMO("Se", "Se", "音频", PHEDDMOBEBD("Arg1", "音效名"), PHEDDMOBEBD("Arg2", "循环", "bool"), PHEDDMOBEBD("Arg3", "音量", "float"), PHEDDMOBEBD("Arg5", "延迟时间", "float"), PHEDDMOBEBD("Arg6", "淡入时间", "float"));
		LDLOOKIHCMO("SetShader", "SetShader", "图像", PHEDDMOBEBD("Arg1", "目标名称"), PHEDDMOBEBD("Arg2", "变量名称"), PHEDDMOBEBD("Arg3", "变量值", "float"), PHEDDMOBEBD("Arg4", "默认值", "int"), PHEDDMOBEBD("Arg7", "延迟时间", "float"), PHEDDMOBEBD("WaitType", "等待类型"));
		LDLOOKIHCMO("SetShaderColor", "SetShaderColor", "图像", PHEDDMOBEBD("Arg1", "目标名称"), PHEDDMOBEBD("Arg2", "变量名称"), PHEDDMOBEBD("Arg3", "From Color"), PHEDDMOBEBD("Arg4", "To Color"), PHEDDMOBEBD("WaitType", "等待类型"));
		LDLOOKIHCMO("SetShaderFloat", "SetShaderFloat", "图像", PHEDDMOBEBD("Arg1", "目标名称"), PHEDDMOBEBD("Arg2", "变量名称"), PHEDDMOBEBD("Arg3", "From Value", "float"), PHEDDMOBEBD("Arg4", "To Value", "float"), PHEDDMOBEBD("WaitType", "等待类型"));
		LDLOOKIHCMO("SetTrigger", "SetTrigger", "图像", PHEDDMOBEBD("Arg1", "目标名称"), PHEDDMOBEBD("Arg2", "触发器名称"), PHEDDMOBEBD("Arg3", "延迟时间", "float"));
		LDLOOKIHCMO("Shake", "Shake", "图像", PHEDDMOBEBD("Arg1", "目标名称"), PHEDDMOBEBD("Arg3", "参数字符串"), PHEDDMOBEBD("WaitType", "等待类型"));
		LDLOOKIHCMO("Sprite", "Sprite", "图像", PHEDDMOBEBD("Arg1", "物品名称"), PHEDDMOBEBD("Arg3", "层级名称"), PHEDDMOBEBD("Arg4", "X坐标", "float"), PHEDDMOBEBD("Arg5", "Y坐标", "float"), PHEDDMOBEBD("WaitType", "等待类型"));
		LDLOOKIHCMO("SpriteOff", "SpriteOff", "图像", PHEDDMOBEBD("Arg1", "物品名称"));
		LDLOOKIHCMO("StopBgm", "StopBgm", "音频");
		LDLOOKIHCMO("StopSe", "StopSe", "音频", PHEDDMOBEBD("Arg1", "音效名"));
		LDLOOKIHCMO("Tween", "Tween", "图像", PHEDDMOBEBD("Arg1", "特效名"), PHEDDMOBEBD("Arg2", "类型"), PHEDDMOBEBD("Arg3", "参数"), PHEDDMOBEBD("Arg4", "缓动类型"), PHEDDMOBEBD("Arg5", "循环类型"), PHEDDMOBEBD("Arg7", "延迟时间", "float"), PHEDDMOBEBD("WaitType", "等待类型"));
		LDLOOKIHCMO("TweenOff", "TweenOff", "图像", PHEDDMOBEBD("Arg1", "名称"), PHEDDMOBEBD("Arg7", "延迟时间", "float"));
		LDLOOKIHCMO("Video", "Video", "视频", PHEDDMOBEBD("Arg1", "视频名称"), PHEDDMOBEBD("Arg2", "相机节点名称"));
		LDLOOKIHCMO("Wait", "Wait", "流程", PHEDDMOBEBD("Arg6", "等待时间", "float"));
		LDLOOKIHCMO("ZoomCamera", "ZoomCamera", "镜头", PHEDDMOBEBD("Arg1", "目标名称"), PHEDDMOBEBD("Arg2", "缩放比例", "float"), PHEDDMOBEBD("Arg3", "中心X", "float"), PHEDDMOBEBD("Arg4", "中心Y", "float"), PHEDDMOBEBD("Arg5", "缓动类型"), PHEDDMOBEBD("Arg6", "持续时间", "float"), PHEDDMOBEBD("Arg7", "延迟时间", "float"), PHEDDMOBEBD("WaitType", "等待类型"));
	}

	public static void NADLIDAKHLJ(string IHCHOJFOAAJ, string CDDHFHBBCMD, string AOOKDDNLFPK, bool OLNNAAKIJLI, IEnumerable<IGJEEDCFKLF> BAGHMHCNPFB)
	{
		if (!string.IsNullOrWhiteSpace(IHCHOJFOAAJ) && !string.IsNullOrWhiteSpace(CDDHFHBBCMD))
		{
			JPAIFIDFGDN jPAIFIDFGDN = new JPAIFIDFGDN
			{
				BJHIGAPDGBP = IHCHOJFOAAJ.Trim(),
				HEAKDELLBPK = CDDHFHBBCMD.Trim(),
				MEEDAPJEEJI = (AOOKDDNLFPK ?? string.Empty),
				EOKLMNLGMPJ = OLNNAAKIJLI
			};
			if (BAGHMHCNPFB != null)
			{
				jPAIFIDFGDN.MLALMLBANCM.AddRange(BAGHMHCNPFB);
			}
			JGDNKMEEHAL.set_Item(jPAIFIDFGDN.BJHIGAPDGBP, jPAIFIDFGDN);
			JGDNKMEEHAL.set_Item(jPAIFIDFGDN.HEAKDELLBPK, jPAIFIDFGDN);
		}
	}

	public static bool EJFKOLNJNDA(string IKELHLAOFBI, out JPAIFIDFGDN LPKBAELNKLH)
	{
		return JGDNKMEEHAL.TryGetValue((IKELHLAOFBI ?? string.Empty).Trim(), out LPKBAELNKLH);
	}

	private static void LDLOOKIHCMO(string IHCHOJFOAAJ, string LOFOELMBDBM, string AOOKDDNLFPK, bool OLNNAAKIJLI, params IGJEEDCFKLF[] BAGHMHCNPFB)
	{
		JPAIFIDFGDN jPAIFIDFGDN = new JPAIFIDFGDN
		{
			BJHIGAPDGBP = IHCHOJFOAAJ,
			HEAKDELLBPK = LOFOELMBDBM,
			MEEDAPJEEJI = AOOKDDNLFPK,
			EOKLMNLGMPJ = OLNNAAKIJLI
		};
		jPAIFIDFGDN.MLALMLBANCM.AddRange(BAGHMHCNPFB);
		JGDNKMEEHAL.set_Item(IHCHOJFOAAJ, jPAIFIDFGDN);
		JGDNKMEEHAL.set_Item(LOFOELMBDBM, jPAIFIDFGDN);
	}
}
