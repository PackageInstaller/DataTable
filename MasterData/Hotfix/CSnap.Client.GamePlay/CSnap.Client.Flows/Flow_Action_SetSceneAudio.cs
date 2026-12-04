using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("设置场景音效", 0)]
[Category("服务端/关卡/关卡Action/音效")]
public class Flow_Action_SetSceneAudio : Flow_Action_Base
{
	public string playAudioName;

	public string stopAudioName;

	public bool isPlay = true;

	public bool force;

	public override string name
	{
		get
		{
			string arg = (isPlay ? playAudioName : stopAudioName);
			return $"设置[{TargetEventName}] \n场景音效:{arg} 强制:{force}";
		}
	}
}
