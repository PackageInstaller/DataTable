using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Audio;
using UnityEngine.Playables;

namespace UnityEngine.Timeline;

[Serializable]
[TrackClipType(typeof(AudioPlayableAsset), false)]
[TrackBindingType(typeof(AudioSource))]
[ExcludeFromPreset]
public class AudioTrack : TrackAsset
{
	[CompilerGenerated]
	private sealed class _003Cget_outputs_003Ed__4 : IEnumerable<PlayableBinding>, IEnumerable, IEnumerator<PlayableBinding>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private PlayableBinding _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public AudioTrack _003C_003E4__this;

		PlayableBinding IEnumerator<PlayableBinding>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003Cget_outputs_003Ed__4(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			AudioTrack audioTrack = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = AudioPlayableBinding.Create(audioTrack.name, audioTrack);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<PlayableBinding> IEnumerable<PlayableBinding>.GetEnumerator()
		{
			_003Cget_outputs_003Ed__4 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003Cget_outputs_003Ed__4(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			return result;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<PlayableBinding>)this).GetEnumerator();
		}
	}

	[SerializeField]
	private AudioMixerProperties m_TrackProperties = new AudioMixerProperties();

	public override IEnumerable<PlayableBinding> outputs
	{
		[IteratorStateMachine(typeof(_003Cget_outputs_003Ed__4))]
		get
		{
			//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
			return new _003Cget_outputs_003Ed__4(-2)
			{
				_003C_003E4__this = this
			};
		}
	}

	public TimelineClip CreateClip(AudioClip clip)
	{
		if (clip == null)
		{
			return null;
		}
		TimelineClip timelineClip = CreateDefaultClip();
		AudioPlayableAsset audioPlayableAsset = timelineClip.asset as AudioPlayableAsset;
		if (audioPlayableAsset != null)
		{
			audioPlayableAsset.clip = clip;
		}
		timelineClip.duration = clip.length;
		timelineClip.displayName = clip.name;
		return timelineClip;
	}

	internal override Playable CompileClips(PlayableGraph graph, GameObject go, IList<TimelineClip> timelineClips, IntervalTree<RuntimeElement> tree)
	{
		AudioMixerPlayable audioMixerPlayable = AudioMixerPlayable.Create(graph, timelineClips.Count);
		if (hasCurves)
		{
			audioMixerPlayable.GetHandle().SetScriptInstance(m_TrackProperties.Clone());
		}
		for (int i = 0; i < timelineClips.Count; i++)
		{
			TimelineClip timelineClip = timelineClips.get_Item(i);
			PlayableAsset playableAsset = timelineClip.asset as PlayableAsset;
			if (playableAsset == null)
			{
				continue;
			}
			float num = 0.1f;
			AudioPlayableAsset audioPlayableAsset = timelineClip.asset as AudioPlayableAsset;
			if (audioPlayableAsset != null)
			{
				num = audioPlayableAsset.bufferingTime;
			}
			Playable playable = playableAsset.CreatePlayable(graph, go);
			if (playable.IsValid())
			{
				if (playable.IsPlayableOfType<AudioClipPlayable>())
				{
					AudioClipPlayable audioClipPlayable = (AudioClipPlayable)playable;
					AudioClipProperties audioClipProperties = audioClipPlayable.GetHandle().GetObject<AudioClipProperties>();
					audioClipPlayable.SetVolume(Mathf.Clamp01(m_TrackProperties.volume * audioClipProperties.volume));
					audioClipPlayable.SetStereoPan(Mathf.Clamp(m_TrackProperties.stereoPan, -1f, 1f));
					audioClipPlayable.SetSpatialBlend(Mathf.Clamp01(m_TrackProperties.spatialBlend));
				}
				tree.Add(new ScheduleRuntimeClip(timelineClip, playable, audioMixerPlayable, num));
				graph.Connect(playable, 0, audioMixerPlayable, i);
				playable.SetSpeed(timelineClip.timeScale);
				playable.SetDuration(timelineClip.extrapolatedDuration);
				audioMixerPlayable.SetInputWeight(playable, 1f);
			}
		}
		ConfigureTrackAnimation(tree, go, audioMixerPlayable);
		return audioMixerPlayable;
	}

	private void OnValidate()
	{
		m_TrackProperties.volume = Mathf.Clamp01(m_TrackProperties.volume);
		m_TrackProperties.stereoPan = Mathf.Clamp(m_TrackProperties.stereoPan, -1f, 1f);
		m_TrackProperties.spatialBlend = Mathf.Clamp01(m_TrackProperties.spatialBlend);
	}
}
