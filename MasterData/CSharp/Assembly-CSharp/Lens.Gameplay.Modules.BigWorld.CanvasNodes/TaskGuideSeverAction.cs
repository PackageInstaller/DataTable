using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("向服务器发送 解锁技能按键（引导")]
[Name("向服务器发送 解锁技能按键（引导", 0)]
public class TaskGuideSeverAction : ActionTask
{
	public struct TaskGuideSeverInfo
	{
		[Name("参数id", 0)]
		public int paramId;

		[Name("操作值", 0)]
		public int[] paramValue;
	}

	public TaskGuideSeverInfo[] paramList;

	protected override string info => "向服务器发送 解锁技能按键（引导）";

	protected override void OnExecute()
	{
		base.OnExecute();
		for (int i = 0; i < paramList.Length; i++)
		{
			CSClientBehaviourRecord cSClientBehaviourRecord = ProtoFactory.Get<CSClientBehaviourRecord>();
			cSClientBehaviourRecord.key = (uint)paramList[i].paramId;
			cSClientBehaviourRecord.args = new uint[2]
			{
				(uint)paramList[i].paramValue[0],
				1u
			};
			NetManager.SendMessage(CSProtoIDType.CSProtoClientBehaviourRecord, cSClientBehaviourRecord, null, isMask: false);
		}
		EndAction();
	}
}
