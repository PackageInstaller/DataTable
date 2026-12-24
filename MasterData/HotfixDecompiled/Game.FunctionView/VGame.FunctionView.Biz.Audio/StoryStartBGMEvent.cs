namespace VGame.FunctionView.Biz.Audio
{
	[Event(SceneType.Client)]
	public class StoryStartBGMEvent : AEvent<Evt_OnStoryGraphStart>
	{
		protected override void Run(Scene scene, Evt_OnStoryGraphStart evt)
		{
			int num = 2;
			AudioSignal audioSignal = default;
			CStoryAudioSignalTrigger cStoryAudioSignalTrigger = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					audioSignal = ((CStoryAudioSignalTrigger)(cStoryAudioSignalTrigger)).ESignal;
					num = ((evt.SystemType != (ESystemType)2) ? 3 : 0);
					continue;
				case 0:
					VGameAudioSignalSystem.TriggerCultivationSignal((AudioSignal)((int)audioSignal));
					return;
				case 3:
					VGameAudioSignalSystem.TriggerDefaultSignal((AudioSignal)((int)audioSignal));
					return;
				}
				cStoryAudioSignalTrigger = ((TbStoryAudioSignalTrigger)(((Tables)(CfgManager.tables)).TbStoryAudioSignalTrigger)).GetOrDefault((evt.StoryID));
				if (cStoryAudioSignalTrigger == null)
				{
					return;
				}
				num = 1;
			}
		}
	}
}
