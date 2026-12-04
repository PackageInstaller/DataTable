using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("Bot 获取关卡剩余时间", 0)]
[Category("行为树/Bot")]
public class BTAT_GetLevelLeftTime : BT_ActionTask
{
	[Name("剩余秒", 0)]
	public BBParameter<float> LeftTime;

	protected override void OnExecute()
	{
		base.OnExecute();
		BaseGameFace baseGameFace = Context.AttachedEntityWorld.GetSingletonComponent<GameFaceComponent>()?.GameFace;
		if (baseGameFace == null)
		{
			EndAction(success: true);
			return;
		}
		LeftTime.value = baseGameFace._gameModeCommon.GetNextPhaseLeftTime();
		EndAction(success: true);
	}
}
