using AK.Wwise;
using Azur.Gameplay.World.AreaTrigger;

namespace Azur.Gameplay.CommonAction;

public class PlaySoundEvent : BaseCommonAction
{
	protected override void OnExecute()
	{
		PlaySoundEventData playSoundEventData = GetConfigData<PlaySoundEventData>();
		if (playSoundEventData == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		bool blackBoardValue = GetBlackBoardValue<IAreaTriggerSoundRef>("areaTriggerSoundRef", out var value);
		bool blackBoardValue2 = GetBlackBoardValue<int>("worldMapId", out var value2);
		bool blackBoardValue3 = GetBlackBoardValue<int>("entityIdTrigger", out var value3);
		bool blackBoardValue4 = GetBlackBoardValue<int>("entityIdTarget", out var value4);
		if ((blackBoardValue && value != null) & blackBoardValue2 & blackBoardValue3 & blackBoardValue4)
		{
			SoundRefContext context = new SoundRefContext
			{
				EventStr = playSoundEventData.eventStr,
				RepelEventStr = playSoundEventData.repelEventStr
			};
			value.HandleSoundRef(value2, value3, value4, context);
		}
		else if (!string.IsNullOrEmpty(playSoundEventData.eventStr))
		{
			AudioManager.Play(playSoundEventData.eventStr);
		}
		SetStatus(ECommonActionStatus.Success);
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	protected override void OnStop()
	{
	}
}
