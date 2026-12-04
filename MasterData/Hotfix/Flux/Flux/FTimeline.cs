using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Flux;

public class FTimeline : FObject
{
	[SerializeField]
	private FContainer _container;

	[SerializeField]
	public Transform _owner;

	public OwnerFind ownerFind;

	[SerializeField]
	private string _ownerPath;

	[SerializeField]
	private List<FTrack> _tracks = new List<FTrack>();

	public FContainer Container
	{
		get
		{
			return _container;
		}
		set
		{
			_container = value;
		}
	}

	public string OwnerPath => _ownerPath;

	public override FSequence Sequence => _container.Sequence;

	public override Transform Owner => _owner;

	public List<FTrack> Tracks => _tracks;

	public void Awake()
	{
		if (_owner == null && !string.IsNullOrEmpty(_ownerPath))
		{
			_owner = transform.Find(_ownerPath);
		}
	}

	public void SetOwner(Transform owner)
	{
		_owner = owner;
		if (_owner != null)
		{
			name = _owner.name;
		}
		OnValidate();
		if (Container != null && Sequence.IsInit)
		{
			Init();
		}
	}

	internal void SetContainer(FContainer container)
	{
		_container = container;
		if ((bool)_container)
		{
			transform.parent = container.transform;
		}
		else
		{
			transform.parent = null;
		}
		OnValidate();
	}

	public static FTimeline Create(Transform owner)
	{
		FTimeline fTimeline = new GameObject(owner.name).AddComponent<FTimeline>();
		fTimeline.SetOwner(owner);
		return fTimeline;
	}

	public override void Init()
	{
		if (_owner == null)
		{
			Awake();
		}
		enabled = Owner != null;
		if (enabled)
		{
			for (int i = 0; i != _tracks.Count; i++)
			{
				_tracks.get_Item(i).Init();
			}
		}
	}

	public void Pause()
	{
		for (int i = 0; i != _tracks.Count; i++)
		{
			_tracks.get_Item(i).Pause();
		}
	}

	public void Resume()
	{
		for (int i = 0; i != _tracks.Count; i++)
		{
			_tracks.get_Item(i).Resume();
		}
	}

	public override void Stop()
	{
		for (int i = 0; i != _tracks.Count; i++)
		{
			_tracks.get_Item(i).Stop();
		}
	}

	public bool IsEmpty()
	{
		foreach (FTrack track in _tracks)
		{
			if (!track.IsEmpty())
			{
				return false;
			}
		}
		return true;
	}

	public FTrack Add<T>(FrameRange range) where T : FEvent
	{
		FTrack fTrack = FTrack.Create<T>();
		Add(fTrack);
		FEvent fEvent = FEvent.Create<T>(range);
		fEvent.Start = Mathf.Clamp(Sequence.Sequence.CurrentFrame, 0, Sequence.Sequence.Length);
		fEvent.End = Mathf.Clamp(Sequence.Sequence.CurrentFrame + 20, 0, Sequence.Sequence.Length);
		fTrack.Add(fEvent);
		return fTrack;
	}

	public void Add(FTrack track)
	{
		int count = _tracks.Count;
		_tracks.Add(track);
		track.SetTimeline(this);
		track.SetId(count);
		if (!Sequence.IsStopped)
		{
			track.Init();
		}
	}

	public void Remove(FTrack track)
	{
		if (_tracks.Remove(track))
		{
			track.SetTimeline(null);
			UpdateTrackIds();
		}
	}

	public void UpdateTracks(int frame, float time)
	{
		for (int i = 0; i != _tracks.Count; i++)
		{
			if (_tracks.get_Item(i).enabled)
			{
				_tracks.get_Item(i).UpdateEvents(frame, time);
			}
		}
	}

	public void UpdateTracksEditor(int frame, float time)
	{
		for (int i = 0; i != _tracks.Count; i++)
		{
			if (_tracks.get_Item(i).enabled)
			{
				_tracks.get_Item(i).UpdateEventsEditor(frame, time);
			}
		}
	}

	public void Rebuild()
	{
		Transform transform = base.transform;
		_tracks.Clear();
		for (int i = 0; i != transform.childCount; i++)
		{
			FTrack component = transform.GetChild(i).GetComponent<FTrack>();
			if ((bool)component)
			{
				_tracks.Add(component);
				component.SetTimeline(this);
				component.Rebuild();
			}
		}
		UpdateTrackIds();
	}

	private void UpdateTrackIds()
	{
		for (int i = 0; i != _tracks.Count; i++)
		{
			_tracks.get_Item(i).SetId(i);
		}
	}

	protected virtual void OnValidate()
	{
		if (!(_owner != null))
		{
			return;
		}
		string transformPath = GetTransformPath(_owner);
		if (_ownerPath != transformPath)
		{
			foreach (FTrack track in Tracks)
			{
				track.OnOwnerChange(_owner);
			}
		}
		_ownerPath = transformPath;
	}

	private string GetTransformPath(Transform t)
	{
		StringBuilder stringBuilder = new StringBuilder(t.name);
		if (Container == null || Sequence == null)
		{
			return string.Empty;
		}
		Transform transform = Sequence.transform;
		t = t.parent;
		while (t != null)
		{
			if (t == transform)
			{
				return stringBuilder.ToString();
			}
			stringBuilder.Insert(0, $"{t.name}/");
			t = t.parent;
		}
		stringBuilder.Insert(0, '/');
		return stringBuilder.ToString();
	}
}
