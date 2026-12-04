using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("关卡触发对话框", 0)]
[Category("关卡Action/关卡")]
public class Flow_Action_ShowDialog : Flow_Action_Base
{
	[Header("看板娘对话组Id")]
	public int dialogGroupId;

	[Header("看板娘对话Id")]
	public int dialogIndexId;

	[Header("看板娘坐标X")]
	public float X;

	[Header("看板娘坐标Y")]
	public float Y;

	[Header("看板娘对话选项index;如果是单纯要下一个对话的话值小于等于0")]
	public int indexOption;

	public override string name => $"关卡对话：对话组Id:{dialogGroupId},步骤Id:{dialogIndexId}\n 坐标X:{X} 坐标Y:{Y}";
}
