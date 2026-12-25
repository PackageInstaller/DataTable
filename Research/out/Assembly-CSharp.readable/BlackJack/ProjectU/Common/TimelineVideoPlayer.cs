using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ProjectU.Utility;
using CriMana;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class TimelineVideoPlayer : MonoBehaviour
{
	private CriManaMovieControllerForUI _0024czA;

	public string mFileName;

	private void Awake()
	{
		Singleton<EventManager>.Instance._0024wob(EventID.Timeline_Video_Play, () =>
		{
			if (_0024czA != null)
			{
				_0024czA.Play();
			}
		});
		Singleton<EventManager>.Instance._0024wob(EventID.Timeline_Video_Pause, () =>
		{
			if (_0024czA != null && _0024czA.player.status == Player.Status.Playing)
			{
				_0024czA.Pause(sw: true);
			}
		});
		Singleton<EventManager>.Instance._0024wob(EventID.Timeline_Video_Stop, () =>
		{
			if (_0024czA != null)
			{
				_0024czA.Stop();
			}
		});
	}

	private void Start()
	{
		_0024dQb();
	}

	private void OnDestroy()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.Timeline_Video_Play, () =>
		{
			if (_0024czA != null)
			{
				_0024czA.Play();
			}
		});
		Singleton<EventManager>.Instance._0024Yob(EventID.Timeline_Video_Pause, () =>
		{
			if (_0024czA != null && _0024czA.player.status == Player.Status.Playing)
			{
				_0024czA.Pause(sw: true);
			}
		});
		Singleton<EventManager>.Instance._0024Yob(EventID.Timeline_Video_Stop, () =>
		{
			if (_0024czA != null)
			{
				_0024czA.Stop();
			}
		});
	}

	public void _0024BQb()
	{
		if (_0024czA != null)
		{
			_0024czA.Play();
		}
	}

	public void _0024cQb()
	{
		if (_0024czA != null && _0024czA.player.status == Player.Status.Playing)
		{
			_0024czA.Pause(sw: true);
		}
	}

	public void _0024CQb()
	{
		if (_0024czA != null)
		{
			_0024czA.Stop();
		}
	}

	private void Update()
	{
		if (_0024czA != null)
		{
			_0024czA.player.Update();
		}
	}

	private void _0024dQb()
	{
		if (ResourceManager.Instance != null && ResourceManager.Instance.CollectResourceLogOpen)
		{
			Debug.Log($"collection usm path = {mFileName}");
		}
		_0024czA = gameObject.GetOrAddComponent<CriManaMovieControllerForUI>();
		CommonUtility.ConfigureVideoPlayback(_0024czA);
		_0024czA.player.SetFile(null, $"{Application.streamingAssetsPath}/{mFileName}.usm");
	}
}
