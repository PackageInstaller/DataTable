using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("开关奇波擂台AI")]
[Name("开关奇波擂台AI", 0)]
public class EnableKiboArenaAI : ActionTask
{
	[Name("停止敌方AI", 0)]
	public bool stopAI;

	[Name("目标类型", 0)]
	public CSControlMapAI.ControlObjType controlObjType;

	protected override void OnExecute()
	{
		CSControlMapAI cSControlMapAI = ProtoFactory.Get<CSControlMapAI>();
		cSControlMapAI.controlType = controlObjType;
		cSControlMapAI.status = (stopAI ? 1u : 2u);
		NetManager.SendMessage(CSProtoIDType.CSProtoControlMapAI, cSControlMapAI, Callback, isMask: false);
	}

	private void Callback(int errorCode, object msgData)
	{
		EndAction(success: true);
	}
}
