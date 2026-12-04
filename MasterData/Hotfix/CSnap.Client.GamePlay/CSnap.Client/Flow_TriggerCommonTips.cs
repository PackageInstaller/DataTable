using CSnap.Client.Flows;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client;

[Name("触发Tips", 0)]
[Category("服务端/关卡")]
public class Flow_TriggerCommonTips : Flow_Action_Base
{
	[Header("提示对应多语言表的Index")]
	public BBParameter<int> tipIndex = new BBParameter<int>();

	[Header("是否为关闭该Tips")]
	public bool IsBreakTips;

	[Header("检查的阵营,NoTeam则给所有人发")]
	public ETeam TeamId;

	public override string name
	{
		get
		{
			string result = $"触发客户端提示:{tipIndex.value}";
			if (IsBreakTips)
			{
				result = $"关闭客户端提示:{tipIndex.value}";
			}
			return result;
		}
	}
}
