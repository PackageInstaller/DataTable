using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("获取当前POI层", 0)]
[Category("关卡Action/关卡")]
public class Flow_Action_GetCurPoiFloor : Flow_Action_Base
{
	[Header("保存到变量")]
	public BBParameter<int> TargetParam;

	public override string name
	{
		get
		{
			if (TargetParam == null)
			{
				return "ERROR!!! 没有设置目标变量！！！";
			}
			return "将当前所处POI层数保存至变量【" + TargetParam.name + "】";
		}
	}
}
