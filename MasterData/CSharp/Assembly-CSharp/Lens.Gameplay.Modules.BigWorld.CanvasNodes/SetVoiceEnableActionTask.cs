using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/Common/Action")]
[Description("设置语音开关")]
[Name("设置语音开关", 0)]
public class SetVoiceEnableActionTask : ActionTask
{
	[RequiredField]
	public BBParameter<bool> VoiceEnabled;

	protected override void OnExecute()
	{
		AliveVoiceManager.EnableVoice += (VoiceEnabled.value ? 1 : (-1));
		EndAction();
	}
}
