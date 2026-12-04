using CSnap.Core;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("打印日志", 0)]
[Category("行为树/实用节点")]
public class BTAT_PrintLog : BT_ActionTask
{
	[Name("日志类型", 0)]
	public EBTPrintLogType LogType = EBTPrintLogType.Error;

	[Name("日志内容", 0)]
	public BBParameter<string> Content;

	protected override void OnExecute()
	{
		EndAction(success: true);
	}
}
