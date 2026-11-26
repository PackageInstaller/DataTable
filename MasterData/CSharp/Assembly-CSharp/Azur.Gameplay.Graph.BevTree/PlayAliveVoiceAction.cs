using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

[Name("播放语音", 0)]
[Description("播放一段配置好的语音消息")]
public class PlayAliveVoiceAction : CommonOneBaseAction
{
	public List<AliveVoiceManager.VoiceType> voiceTypeList;

	protected override bool OnPlay()
	{
		if (voiceTypeList != null)
		{
			for (int i = 0; i < voiceTypeList.Count; i++)
			{
				AliveVoiceManager.VoiceType eventID = voiceTypeList.get_Item(i);
				EventAdapter<AliveVoiceManager.VoiceType>.instance.Dispatch(eventID);
			}
		}
		return true;
	}
}
