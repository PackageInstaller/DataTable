using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class PlayVideoProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (isInstant)
		{
			End();
			return;
		}
		if (!(m_actionProcess is ActionProcessPlayVideo actionProcessPlayVideo))
		{
			End();
			return;
		}
		VideoCtrl videoCtrl = CommonUITask.Instance.m_videoCtrl;
		if (actionProcessPlayVideo.m_isClose)
		{
			videoCtrl.TryEnd();
			End();
			return;
		}
		int videoId = actionProcessPlayVideo.m_videoId;
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(videoId);
		if (configDataCutInVideo == null)
		{
			End();
			return;
		}
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.PlayVideo, p3: false);
		videoCtrl.CanSkip = actionProcessPlayVideo.m_canSkip;
		videoCtrl.StartPlayVideo(configDataCutInVideo, PlayEnd);
		if (actionProcessPlayVideo.m_immEndEvent == 1)
		{
			End();
		}
	}

	private void PlayEnd()
	{
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.PlayVideo, p3: true);
		End();
	}
}
