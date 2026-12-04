using CriWare;
using UnityEngine;

namespace IQIGame.Onigao.Game;

public class GameAutoAudioSource : CriAtomSource
{
	public enum AudioSourceAdapterType
	{
		Sound3D,
		AreaSphere,
		AreaCube
	}

	[SerializeField]
	private AudioSourceType _sourceType = AudioSourceType.LoopSource;

	[SerializeField]
	private bool _removeSheetOnDestroy;

	[SerializeField]
	[Header("播放声音的适配类型")]
	private AudioSourceAdapterType _adapterType;

	[SerializeField]
	[Header("播放声音的范围(3d表示播放范围，2d表示衰减范围)")]
	private float _playAudioDistance = 15f;

	[SerializeField]
	[Header("停止声音的额外范围，是在播放的范围上相加的值")]
	private float _stopAudioExtraDistance = 3f;

	[SerializeField]
	[Header("AISAC距离控制声音的名字")]
	private string _AISACDistanceName = "EnvDistanceVol";

	[SerializeField]
	[Header("球型区域范围(半径)")]
	private float _sphereRadius = 3f;

	[SerializeField]
	[Header("立方体区域范围(半个xyz)")]
	private Vector3 _cuebeHalfSize = Vector3.one;

	private bool _isPlaying;

	private string _retainedCueSheet;

	public AudioSourceType sourceType
	{
		get
		{
			return _sourceType;
		}
		set
		{
			_sourceType = value;
		}
	}

	public AudioSourceAdapterType adapterType
	{
		get
		{
			return _adapterType;
		}
		set
		{
			_adapterType = value;
		}
	}

	public float playAudioDistance
	{
		get
		{
			return _playAudioDistance;
		}
		set
		{
			_playAudioDistance = value;
		}
	}

	public float stopAudioExtraDistance
	{
		get
		{
			return _stopAudioExtraDistance;
		}
		set
		{
			_stopAudioExtraDistance = value;
		}
	}

	public float sphereRadius
	{
		get
		{
			return _sphereRadius;
		}
		set
		{
			_sphereRadius = value;
		}
	}

	public Vector3 cuebeHalfSize
	{
		get
		{
			return _cuebeHalfSize;
		}
		set
		{
			_cuebeHalfSize = value;
		}
	}

	public bool removeSheetOnDestroy
	{
		get
		{
			return _removeSheetOnDestroy;
		}
		set
		{
			_removeSheetOnDestroy = value;
		}
	}

	public string AISACDistanceName
	{
		get
		{
			return _AISACDistanceName;
		}
		set
		{
			_AISACDistanceName = value;
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		StopAudio();
		ReleaseRetainedCueSheet();
	}

	protected override void PlayOnStart()
	{
	}

	protected virtual void PlayAudio()
	{
		if (!_isPlaying && !string.IsNullOrEmpty(cueName) && !string.IsNullOrEmpty(cueSheet))
		{
			ManagerCenter.Audio.GetOrAddCueSheet(cueSheet, sourceType);
			if (_retainedCueSheet != cueSheet)
			{
				ReleaseRetainedCueSheet();
				ManagerCenter.Audio.RetainCueSheet(cueSheet);
				_retainedCueSheet = cueSheet;
			}
			Play();
			_isPlaying = true;
		}
	}

	private void ReleaseRetainedCueSheet()
	{
		string retainedCueSheet = _retainedCueSheet;
		_retainedCueSheet = null;
		if (retainedCueSheet != null)
		{
			ManagerCenter.Audio.ReleaseCueSheet(retainedCueSheet, _removeSheetOnDestroy);
		}
	}

	protected virtual void StopAudio()
	{
		if (_isPlaying)
		{
			_isPlaying = false;
			Stop();
		}
	}

	protected virtual void RefreshAISACDistanceValue(float value)
	{
		SetAisacControl(_AISACDistanceName, value);
	}

	protected override void UpdatePosition()
	{
		base.UpdatePosition();
		if (GameAudioListener.Instance == null)
		{
			StopAudio();
			return;
		}
		Vector3 position = transform.position;
		Vector3 position2 = GameAudioListener.Instance.transform.position;
		switch (_adapterType)
		{
		case AudioSourceAdapterType.Sound3D:
		{
			float num3 = Vector3.Distance(position, position2);
			if (_isPlaying)
			{
				if (num3 > _playAudioDistance + _stopAudioExtraDistance)
				{
					StopAudio();
				}
			}
			else if (num3 <= _playAudioDistance)
			{
				PlayAudio();
			}
			break;
		}
		case AudioSourceAdapterType.AreaSphere:
		{
			float num4 = Vector3.Distance(position, position2);
			if (_isPlaying)
			{
				if (num4 > _playAudioDistance + _stopAudioExtraDistance + _sphereRadius)
				{
					StopAudio();
				}
				float value2 = Mathf.Min(1f, Mathf.Max(num4 - _sphereRadius, 0f) / _playAudioDistance);
				RefreshAISACDistanceValue(value2);
			}
			else
			{
				float num5 = Mathf.Max(num4 - _sphereRadius, 0f) / _playAudioDistance;
				if (num5 <= 1f)
				{
					PlayAudio();
					RefreshAISACDistanceValue(num5);
				}
			}
			break;
		}
		case AudioSourceAdapterType.AreaCube:
		{
			float num = DistancePointToRectangle3D(position2, position, _cuebeHalfSize, transform.rotation);
			if (_isPlaying)
			{
				if (num > _playAudioDistance + _stopAudioExtraDistance)
				{
					StopAudio();
				}
				float value = Mathf.Min(1f, num / _playAudioDistance);
				RefreshAISACDistanceValue(value);
			}
			else
			{
				float num2 = num / _playAudioDistance;
				if (num2 <= 1f)
				{
					PlayAudio();
					RefreshAISACDistanceValue(num2);
				}
			}
			break;
		}
		}
	}

	private static float DistancePointToRectangle3D(Vector3 point, Vector3 cubeCenter, Vector3 halfSize, Quaternion rectangleRotation)
	{
		Vector3 vector = Quaternion.Inverse(rectangleRotation) * (point - cubeCenter);
		return new Vector3(Mathf.Max(Mathf.Abs(vector.x) - halfSize.x, 0f), Mathf.Max(Mathf.Abs(vector.y) - halfSize.y, 0f), Mathf.Max(Mathf.Abs(vector.z) - halfSize.z, 0f)).magnitude;
	}
}
