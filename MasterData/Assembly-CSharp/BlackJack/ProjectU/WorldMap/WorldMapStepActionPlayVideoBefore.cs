using BlackJack.ConfigData;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapStepActionPlayVideoBefore : WorldMapStepActionBase
{
	protected int m_videoPatn;

	public WorldMapStepActionPlayVideoBefore()
	{
		m_setp = HappeningStep.PlayVideoBefore;
	}

	protected override void OnStart()
	{
		m_videoPatn = GetStructParam<int>("VideoPath");
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(m_videoPatn);
		if (configDataCutInVideo == null)
		{
			OnVideoEnd();
		}
		else
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, OnVideoEnd);
		}
	}

	protected void OnVideoEnd()
	{
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(m_videoPatn);
		if (configDataCutInVideo != null && configDataCutInVideo.ID == 2)
		{
			Singleton<SDKProxy>.Instance.Event(173);
		}
		End();
		m_happeningManager.NextHappeningStep();
	}

	protected override void OnEnd()
	{
		m_videoPatn = 0;
	}
}
