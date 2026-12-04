using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("随机Int", 0)]
[Category("关卡装饰器")]
public class Flow_Decrator_RandomInt : Flow_Decrator_Base
{
	[Header("最小值")]
	public BBParameter<int> MinValue;

	[Header("最大值")]
	public BBParameter<int> MaxValue;

	[BlackboardOnly]
	[Header("存储目标")]
	public BBParameter<int> SaveTarget;

	public override string name
	{
		get
		{
			if (MinValue == null)
			{
				return "ERROR！！！没有设置最小值！！！";
			}
			if (MaxValue == null)
			{
				return "ERROR！！！没有设置最大值！！！";
			}
			if (SaveTarget == null)
			{
				return "ERROR！！！没有设置存储目标值！！！";
			}
			return $"从{MinValue.value}到{MaxValue.value}随机";
		}
	}
}
