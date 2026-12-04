#define LOG_PUBLISH
using CSnap.Core;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Client.Flows;

public class Flow_Guide_Action_UIBase : Flow_Action_Base
{
	[ParadoxNotion.Design.Header("对引导的一个描述，如果后续要导出统一内容查看的话，方便记录(可不写)")]
	public string Desc;

	protected void Log(string _str)
	{
		_ = PrintLog;
	}

	protected void LogError(string _str)
	{
		CSnapLogInstance.Error(_str);
	}

	public override void Invoke()
	{
		if (!GuideManager.FlowLegal)
		{
			Debug.Log("[Flow_Guide_Condition_Base] Flow is illegal!");
		}
		else
		{
			base.Invoke();
		}
	}
}
