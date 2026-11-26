using AK.Wwise;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World.Proxy;

public class AudioSPC : SProxyComponent
{
	private AudioSourceWrap m_AmbAudioWrap;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		AudioManager.StopBackground();
		if (m_AmbAudioWrap.IsValid())
		{
			m_AmbAudioWrap.StopByEventName();
		}
		AudioManager.FreeAllLoopAudioEffect();
	}

	public void PlaySceneAudio()
	{
		AudioManager.StopBackground();
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(AzurWorld.Instance.CurWorldId);
		string bgm = data.bgm;
		if (!string.IsNullOrEmpty(bgm))
		{
			AudioManager.PlayBackground(bgm, 0L);
		}
		string amb = data.amb;
		if (!string.IsNullOrEmpty(amb))
		{
			m_AmbAudioWrap = AudioManager.Play(amb);
		}
	}
}
