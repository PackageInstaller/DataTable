using System.Collections.Generic;
using UnityEngine;

namespace Flux;

public class FAnimationTrackCache : FTrackCache
{
	private Animator _animator;

	private bool _inPlayback;

	private List<FAnimationTrack> _tracksCached = new List<FAnimationTrack>();

	private List<FrameRange> _validFrameRanges = new List<FrameRange>();

	public Animator Animator
	{
		get
		{
			if (_animator == null)
			{
				_animator = Track.Owner.GetComponent<Animator>();
			}
			return _animator;
		}
	}

	public bool InPlayback => _inPlayback;

	public int NumberTracksCached => _tracksCached.Count;

	public FAnimationTrackCache(FTrack track)
		: base(track)
	{
	}

	protected override bool BuildInternal()
	{
		List<FTrack> tracksToUpdate = GetTracksToUpdate(out _tracksCached);
		_validFrameRanges.Clear();
		if (_tracksCached.Count == 0 || Animator == null || Animator.runtimeAnimatorController == null)
		{
			return false;
		}
		TransformSnapshot transformSnapshot = new TransformSnapshot(Track.Owner);
		FSequence sequence = Track.Sequence;
		if (_tracksCached.get_Item(0).Snapshot != null && !_tracksCached.get_Item(0).Snapshot.Restore())
		{
			_tracksCached = new List<FAnimationTrack>();
		}
		bool activeSelf = Track.Owner.gameObject.activeSelf;
		float speed = sequence.Speed;
		if (speed != 1f)
		{
			sequence.Speed = 1f;
		}
		Animator.speed = 1f;
		int currentFrame = sequence.CurrentFrame;
		bool isPlaying = sequence.IsPlaying;
		if (!sequence.IsStopped)
		{
			sequence.Stop();
		}
		if (!sequence.IsInit)
		{
			sequence.Init();
		}
		if (!activeSelf)
		{
			HideFlags hideFlags = Track.Owner.gameObject.hideFlags;
			Track.Owner.gameObject.hideFlags |= HideFlags.DontSave;
			Track.Owner.gameObject.SetActive(value: true);
			Track.Owner.gameObject.hideFlags = hideFlags;
		}
		FrameRange item = default;
		foreach (FAnimationTrack item2 in _tracksCached)
		{
			item2.Cache = null;
			item2.Stop();
		}
		AnimatorCullingMode cullingMode = Animator.cullingMode;
		Animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		Animator.enabled = true;
		for (int i = 0; i != Animator.layerCount; i++)
		{
			Animator.SetLayerWeight(i, 0f);
		}
		Animator.StartRecording(-1);
		bool flag = Animator.recorderMode == AnimatorRecorderMode.Record;
		if (flag)
		{
			Animator.enabled = false;
			float num = 1f / (float)sequence.FrameRate;
			for (int j = 0; j <= sequence.Length; j++)
			{
				bool enabled = Animator.enabled;
				foreach (FTrack item3 in tracksToUpdate)
				{
					item3.UpdateEvents(j, (float)j * num);
				}
				if (enabled)
				{
					item.End++;
					if (Animator.enabled)
					{
						Animator.Update(num);
						continue;
					}
					Animator.enabled = true;
					Animator.Update(num);
					Animator.enabled = false;
					_validFrameRanges.Add(item);
				}
				else if (Animator.enabled)
				{
					Animator.Update(0f);
					item = new FrameRange(j, j);
				}
			}
			foreach (FAnimationTrack item4 in _tracksCached)
			{
				item4.Cache = this;
			}
			Track = _tracksCached.get_Item(0);
			Animator.StopRecording();
		}
		if (!activeSelf)
		{
			HideFlags hideFlags2 = Track.Owner.gameObject.hideFlags;
			Track.Owner.gameObject.hideFlags |= HideFlags.DontSave;
			Track.Owner.gameObject.SetActive(value: false);
			Track.Owner.gameObject.hideFlags = hideFlags2;
		}
		if (speed != 1f)
		{
			sequence.Speed = speed;
		}
		Animator.cullingMode = cullingMode;
		sequence.Stop(reset: true);
		if (currentFrame >= 0)
		{
			if (isPlaying)
			{
				sequence.Play(currentFrame);
			}
			else
			{
				sequence.SetCurrentFrame(currentFrame);
			}
			transformSnapshot?.Restore();
		}
		return flag;
	}

	protected override bool ClearInternal()
	{
		StopPlayback();
		foreach (FAnimationTrack item in _tracksCached)
		{
			item.Cache = null;
		}
		_tracksCached.Clear();
		return true;
	}

	public void StartPlayback()
	{
		Animator.enabled = true;
		Animator.StartPlayback();
		_inPlayback = true;
	}

	public void StopPlayback()
	{
		if (_inPlayback)
		{
			Animator.StopPlayback();
			_inPlayback = false;
		}
	}

	public override void GetPlaybackAt(float sequenceTime)
	{
		if (Track.Owner.gameObject.activeInHierarchy)
		{
			StartPlayback();
			Animator.playbackTime = ConvertSequenceTime(sequenceTime);
			Animator.Update(0f);
		}
	}

	private float ConvertSequenceTime(float sequenceTime)
	{
		float num = 0f;
		for (int i = 0; i != _validFrameRanges.Count; i++)
		{
			float num2 = (float)_validFrameRanges.get_Item(i).Start * Track.Sequence.InverseFrameRate;
			if (num2 > sequenceTime)
			{
				num -= 0.0001f;
				break;
			}
			float num3 = (float)_validFrameRanges.get_Item(i).End * Track.Sequence.InverseFrameRate;
			if (num3 > sequenceTime)
			{
				num += sequenceTime - num2 + 0.0001f;
				break;
			}
			num += num3 - num2;
		}
		return Mathf.Clamp(num, Animator.recorderStartTime, Animator.recorderStopTime - 0.0001f);
	}

	private List<FTrack> GetTracksToUpdate(out List<FAnimationTrack> animTracks)
	{
		List<FTrack> list = new List<FTrack>();
		animTracks = new List<FAnimationTrack>();
		Transform owner = Track.Owner;
		foreach (FContainer container in Track.Sequence.Containers)
		{
			foreach (FTimeline timeline in container.Timelines)
			{
				if (timeline.Owner != owner)
				{
					continue;
				}
				foreach (FTrack track in timeline.Tracks)
				{
					if (track != null && track.enabled)
					{
						if (track is FAnimationTrack)
						{
							animTracks.Add((FAnimationTrack)track);
							list.Add(track);
						}
						else if (track is FTransformTrack)
						{
							list.Add(track);
						}
					}
				}
			}
		}
		return list;
	}
}
