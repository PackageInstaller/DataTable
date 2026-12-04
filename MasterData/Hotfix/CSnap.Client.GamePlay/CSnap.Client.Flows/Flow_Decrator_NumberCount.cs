using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("计数器", 0)]
[Category("关卡装饰器")]
public class Flow_Decrator_NumberCount : Flow_Decrator_Base
{
	[Header("目标次数")]
	public BBParameter<int> TargetNum = 1;

	private int mCurNum;

	public override string name => $"监听计数达到:{TargetNum}";
}
