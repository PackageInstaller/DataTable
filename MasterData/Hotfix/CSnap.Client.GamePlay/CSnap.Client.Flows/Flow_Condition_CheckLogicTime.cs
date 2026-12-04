using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查关卡时间", 0)]
[Category("关卡Trigger/任务")]
public class Flow_Condition_CheckLogicTime : Flow_Condition_Base
{
	[Header("时间（单位毫秒）")]
	public BBParameter<int> CheckTime = 1000;

	[Header("是否为剩余时间")]
	public bool IsRevert = true;

	public override string name
	{
		get
		{
			if (CheckTime == null)
			{
				return "Error！！！ 没有设置时间！！！";
			}
			if (IsRevert)
			{
				return $"检查POI还剩余 {CheckTime.value} 毫秒 （{(float)CheckTime.value * 0.001f}秒）";
			}
			return $"检查POI进行了 {CheckTime.value} 毫秒 （{(float)CheckTime.value * 0.001f}秒）";
		}
	}
}
