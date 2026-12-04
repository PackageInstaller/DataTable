using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("设置场景氛围音", 0)]
[Category("服务端/关卡/关卡Action/音效")]
public class Flow_Action_SetAMBAudio : Flow_Action_Base
{
	public string playAudioName;

	public override string name => "设置[" + TargetEventName + "] \n场景氛围音:" + playAudioName;
}
