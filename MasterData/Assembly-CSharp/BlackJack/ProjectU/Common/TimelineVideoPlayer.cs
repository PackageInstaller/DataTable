using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ProjectU.Utility;
using CriMana;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class TimelineVideoPlayer : MonoBehaviour
{
	private CriManaMovieControllerForUI _0024NWA;

	public string mFileName;

	private void Awake()
	{
		Singleton<EventManager>.Instance._0024MNb(EventID.Timeline_Video_Play, () =>
		{
			if (_0024NWA != null)
			{
				_0024NWA.Play();
			}
		});
		Singleton<EventManager>.Instance._0024MNb(EventID.Timeline_Video_Pause, () =>
		{
			if (_0024NWA != null && _0024NWA.player.status == Player.Status.Playing)
			{
				_0024NWA.Pause(sw: true);
			}
		});
		Singleton<EventManager>.Instance._0024MNb(EventID.Timeline_Video_Stop, () =>
		{
			if (_0024NWA != null)
			{
				_0024NWA.Stop();
			}
		});
	}

	private void Start()
	{
		_0024sPb();
	}

	private void OnDestroy()
	{
		Singleton<EventManager>.Instance._0024pNb(EventID.Timeline_Video_Play, () =>
		{
			if (_0024NWA != null)
			{
				_0024NWA.Play();
			}
		});
		Singleton<EventManager>.Instance._0024pNb(EventID.Timeline_Video_Pause, () =>
		{
			if (_0024NWA != null && _0024NWA.player.status == Player.Status.Playing)
			{
				_0024NWA.Pause(sw: true);
			}
		});
		Singleton<EventManager>.Instance._0024pNb(EventID.Timeline_Video_Stop, () =>
		{
			if (_0024NWA != null)
			{
				_0024NWA.Stop();
			}
		});
	}

	public void _0024QPb()
	{
		if (_0024NWA != null)
		{
			_0024NWA.Play();
		}
	}

	public void _0024rPb()
	{
		if (_0024NWA != null && _0024NWA.player.status == Player.Status.Playing)
		{
			_0024NWA.Pause(sw: true);
		}
	}

	public void _0024RPb()
	{
		if (_0024NWA != null)
		{
			_0024NWA.Stop();
		}
	}

	private void Update()
	{
		if (_0024NWA != null)
		{
			_0024NWA.player.Update();
		}
	}

	private void _0024sPb()
	{
		if (ResourceManager.Instance != null && ResourceManager.Instance.CollectResourceLogOpen)
		{
			Debug.Log($"collection usm path = {mFileName}");
		}
		_0024NWA = gameObject.GetOrAddComponent<CriManaMovieControllerForUI>();
		CommonUtility.ConfigureVideoPlayback(_0024NWA);
		_0024NWA.player.SetFile(null, $"{Application.streamingAssetsPath}/{mFileName}.usm");
	}
}
