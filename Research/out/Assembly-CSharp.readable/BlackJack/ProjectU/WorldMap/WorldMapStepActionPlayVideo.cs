using BlackJack.ConfigData;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapStepActionPlayVideo : WorldMapStepActionBase
{
	public int VideoPath;

	public WorldMapStepActionPlayVideo()
	{
		m_setp = HappeningStep.BattleEnd;
	}

	protected override void OnStart()
	{
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(VideoPath);
		if (configDataCutInVideo == null)
		{
			OnVideoEnd();
		}
		else
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, OnVideoEnd);
		}
	}

	private void OnVideoEnd()
	{
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(VideoPath);
		if (configDataCutInVideo != null && configDataCutInVideo.ID == 2)
		{
			Singleton<SDKProxy>.Instance.Event(173);
		}
		End();
		m_happeningManager.NextHappeningStep();
	}
}
