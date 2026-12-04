using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("怪物投放PassiveSkill", 0)]
[Category("服务端/关卡/关卡Action/怪物")]
public class Flow_Action_AddBuffAI : Flow_Action_Base
{
	[Header("目标buff")]
	public int TargetPassiveSkillId = -1;

	[Header("投放或移除")]
	public bool Add = true;

	public override string name => string.Concat(str2: (!Add) ? " 移除" : " 投放", str0: "目标怪物：", str1: TargetEventName, str3: $"PassiveSkillId:{TargetPassiveSkillId}");
}
