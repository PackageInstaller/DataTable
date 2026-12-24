namespace CriWare.CriTimeline.Atom
{
	[Serializable]
	public class CriAtomBehaviour : PlayableBehaviour
	{
		[Range(0f, 1f)]
		public float volume = 1f;

		[Range(-1200f, 1200f)]
		public float pitch;

		[Range(0f, 1f)]
		public float AISACValue;

		private static int cPreviewStopTimeMs = 500;

		private CriAtomExAcb m_acb;

		private string m_lastCueSheetPath;

		private bool _IsClipPlaying;

		private double _CueLength;

		public CriAtomExPlayback playback { get; private set; }

		public bool IsClipPlaying
		{
			get
			{
				return _IsClipPlaying;
			}
			private set
			{
				_IsClipPlaying = value;
			}
		}

		public double CueLength
		{
			get
			{
				return _CueLength;
			}
			private set
			{
				_CueLength = value;
			}
		}

		public override void OnGraphStop(Playable playable)
		{
			base.OnGraphStop(playable);
			IsClipPlaying = false;
		}

		public void Play(CriAtomSourceBase atomSource, CriAtomClipPlayConfig config)
		{
			IsClipPlaying = true;
			if (atomSource == null)
			{
				return;
			}
			if (config.clip.AcbPath != m_lastCueSheetPath)
			{
				m_acb = config.clip.GetAcb();
			}
			if (m_acb != null)
			{
				atomSource.player.SetCue(m_acb, config.clip.CueName);
				CueLength = GetCueLengthSec(m_acb, config.clip.CueName);
				m_lastCueSheetPath = config.clip.AcbPath;
				if (playback.status != CriAtomExPlayback.Status.Removed)
				{
					playback.Stop();
				}
				if (CueLength > 0.0)
				{
					uint parameterUint = atomSource.player.GetParameterUint32(CriAtomEx.Parameter.StartTime);
					atomSource.player.SetStartTime(config.startTimeMs);
					atomSource.player.Loop(config.loop);
					playback = atomSource.player.Start();
					atomSource.player.SetStartTime(parameterUint);
				}
			}
		}

		public void PreviewPlay(Guid trackId, bool instantStop, CriAtomClipPlayConfig config)
		{
			IsClipPlaying = true;
			CriAtomExAcb acb = CriAtomTimelinePreviewer.Instance.GetAcb(config.clip.AcbPath, config.clip.AwbPath);
			if (acb == null)
			{
				return;
			}
			CriAtomTimelinePreviewer.Instance.SetCue(trackId, acb, config.clip.CueName);
			CueLength = GetCueLengthSec(acb, config.clip.CueName);
			if (playback.status != CriAtomExPlayback.Status.Removed)
			{
				playback.Stop();
			}
			if (CueLength > 0.0)
			{
				CriAtomTimelinePreviewer.Instance.SetStartTime(trackId, config.startTimeMs);
				CriAtomTimelinePreviewer.Instance.SetLoop(trackId, config.loop);
				playback = CriAtomTimelinePreviewer.Instance.Play(trackId);
				if (instantStop)
				{
					WaitAndStop();
				}
			}
		}

		private void WaitAndStop()
		{
			new Thread(() =>
			{
				Thread.Sleep(cPreviewStopTimeMs);
				Stop(noReleaseTime: true);
			}).Start();
		}

		public void Stop(bool noReleaseTime = false, bool flagResetOnly = false)
		{
			if (!flagResetOnly)
			{
				playback.Stop(noReleaseTime);
			}
			IsClipPlaying = false;
		}

		private double GetCueLengthSec(CriAtomExAcb acb, string cueName)
		{
			if (acb != null && acb.GetWaveFormInfo(cueName, out var info))
			{
				return (double)info.numSamples / (double)info.samplingRate;
			}
			return 0.0;
		}
	}
}
