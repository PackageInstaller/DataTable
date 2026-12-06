using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Audio;
using UnityEngine.Playables;

namespace UnityEngine.Timeline;

[Serializable]
public class AudioPlayableAsset : PlayableAsset, ITimelineClipAsset
{
	[CompilerGenerated]
	private sealed class _003Cget_outputs_003Ed__16 : IEnumerable<PlayableBinding>, IEnumerable, IEnumerator<PlayableBinding>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private PlayableBinding _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public AudioPlayableAsset _003C_003E4__this;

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
		public _003Cget_outputs_003Ed__16(int _003C_003E1__state)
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
			AudioPlayableAsset audioPlayableAsset = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = AudioPlayableBinding.Create(audioPlayableAsset.name, audioPlayableAsset);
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
			_003Cget_outputs_003Ed__16 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003Cget_outputs_003Ed__16(0)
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
	private AudioClip m_Clip;

	[SerializeField]
	private bool m_Loop;

	[SerializeField]
	[HideInInspector]
	private float m_bufferingTime = 0.1f;

	[SerializeField]
	private AudioClipProperties m_ClipProperties = new AudioClipProperties();

	internal float bufferingTime
	{
		get
		{
			return m_bufferingTime;
		}
		set
		{
			m_bufferingTime = value;
		}
	}

	public AudioClip clip
	{
		get
		{
			return m_Clip;
		}
		set
		{
			m_Clip = value;
		}
	}

	public bool loop
	{
		get
		{
			return m_Loop;
		}
		set
		{
			m_Loop = value;
		}
	}

	public override double duration
	{
		get
		{
			if (m_Clip == null)
			{
				return base.duration;
			}
			return (double)m_Clip.samples / (double)m_Clip.frequency;
		}
	}

	public override IEnumerable<PlayableBinding> outputs
	{
		[IteratorStateMachine(typeof(_003Cget_outputs_003Ed__16))]
		get
		{
			//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
			return new _003Cget_outputs_003Ed__16(-2)
			{
				_003C_003E4__this = this
			};
		}
	}

	public ClipCaps clipCaps => (ClipCaps)(0x1C | (m_Loop ? 1 : 0));

	public override Playable CreatePlayable(PlayableGraph graph, GameObject go)
	{
		if (m_Clip == null)
		{
			return Playable.Null;
		}
		AudioClipPlayable audioClipPlayable = AudioClipPlayable.Create(graph, m_Clip, m_Loop);
		audioClipPlayable.GetHandle().SetScriptInstance(m_ClipProperties.Clone());
		return audioClipPlayable;
	}
}
