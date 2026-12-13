using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ProjectU.Utility;
using CriMana;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class TimelineVideoPlayer : MonoBehaviour
{
	private CriManaMovieControllerForUI _0024EYA;

	public string mFileName;

	private void Awake()
	{
		Singleton<EventManager>.Instance._0024qNb(EventID.Timeline_Video_Play, () =>
		{
			if (_0024EYA != null)
			{
				_0024EYA.Play();
			}
		});
		Singleton<EventManager>.Instance._0024qNb(EventID.Timeline_Video_Pause, () =>
		{
			if (_0024EYA != null && _0024EYA.player.status == Player.Status.Playing)
			{
				_0024EYA.Pause(sw: true);
			}
		});
		Singleton<EventManager>.Instance._0024qNb(EventID.Timeline_Video_Stop, () =>
		{
			if (_0024EYA != null)
			{
				_0024EYA.Stop();
			}
		});
	}

	private void Start()
	{
		_0024VPb();
	}

	private void OnDestroy()
	{
		Singleton<EventManager>.Instance._0024SNb(EventID.Timeline_Video_Play, () =>
		{
			if (_0024EYA != null)
			{
				_0024EYA.Play();
			}
		});
		Singleton<EventManager>.Instance._0024SNb(EventID.Timeline_Video_Pause, () =>
		{
			if (_0024EYA != null && _0024EYA.player.status == Player.Status.Playing)
			{
				_0024EYA.Pause(sw: true);
			}
		});
		Singleton<EventManager>.Instance._0024SNb(EventID.Timeline_Video_Stop, () =>
		{
			if (_0024EYA != null)
			{
				_0024EYA.Stop();
			}
		});
	}

	public void _0024uPb()
	{
		if (_0024EYA != null)
		{
			_0024EYA.Play();
		}
	}

	public void _0024UPb()
	{
		if (_0024EYA != null && _0024EYA.player.status == Player.Status.Playing)
		{
			_0024EYA.Pause(sw: true);
		}
	}

	public void _0024vPb()
	{
		if (_0024EYA != null)
		{
			_0024EYA.Stop();
		}
	}

	private void Update()
	{
		if (_0024EYA != null)
		{
			_0024EYA.player.Update();
		}
	}

	private void _0024VPb()
	{
		if (ResourceManager.Instance != null && ResourceManager.Instance.CollectResourceLogOpen)
		{
			Debug.Log($"collection usm path = {mFileName}");
		}
		_0024EYA = gameObject.GetOrAddComponent<CriManaMovieControllerForUI>();
		CommonUtility.ConfigureVideoPlayback(_0024EYA);
		_0024EYA.player.SetFile(null, $"{Application.streamingAssetsPath}/{mFileName}.usm");
	}
}
