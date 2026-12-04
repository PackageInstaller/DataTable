using CriWare;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Game;

public class AudioPlayback : IReusableClass
{
	private CriAtomExPlayback _exPlayback;

	private AutoResetUniTaskCompletionSource _unitaskCompletionSource;

	public bool isInit { get; private set; }

	public string cueSheet { get; private set; }

	public string cueName { get; private set; }

	public int criAtomSourceInstanceId { get; private set; }

	public CriAtomExPlayback.Status status
	{
		get
		{
			if (!isInit)
			{
				return CriAtomExPlayback.Status.Removed;
			}
			return _exPlayback.status;
		}
	}

	public bool isRemoved
	{
		get
		{
			if (isInit)
			{
				return status == CriAtomExPlayback.Status.Removed;
			}
			return true;
		}
	}

	public uint MaxStore => 30u;

	public void Initialize(CriAtomExPlayback playback, CriAtomSource source)
	{
		_exPlayback = playback;
		cueSheet = source.cueSheet;
		cueName = source.cueName;
		criAtomSourceInstanceId = source.GetInstanceID();
		isInit = true;
	}

	public UniTask ToUniTask()
	{
		if (_unitaskCompletionSource != null)
		{
			return _unitaskCompletionSource.Task;
		}
		_unitaskCompletionSource = AutoResetUniTaskCompletionSource.Create();
		return _unitaskCompletionSource.Task;
	}

	public void OnReset()
	{
		Stop();
		isInit = false;
		_exPlayback = default;
		cueName = null;
		cueSheet = null;
		criAtomSourceInstanceId = 0;
	}

	public long GetPlayedTime()
	{
		if (!isInit)
		{
			return 0L;
		}
		return _exPlayback.GetTime();
	}

	public void Pause(bool sw)
	{
		if (isInit)
		{
			_exPlayback.Pause(sw);
		}
	}

	public void SetNextBlockIndex(int blockIndex)
	{
		if (isInit && status != CriAtomExPlayback.Status.Removed)
		{
			_exPlayback.SetNextBlockIndex(blockIndex);
		}
	}

	public void ReleaseSource()
	{
		_exPlayback.Stop(ignoresReleaseTime: false);
		ManagerCenter.Audio.WaitFadeout(this);
	}

	public void Stop()
	{
		if (isInit)
		{
			if (status != CriAtomExPlayback.Status.Removed)
			{
				_exPlayback.Stop();
			}
			if (_unitaskCompletionSource != null)
			{
				AutoResetUniTaskCompletionSource unitaskCompletionSource = _unitaskCompletionSource;
				_unitaskCompletionSource = null;
				unitaskCompletionSource.TrySetCanceled();
			}
		}
	}

	public void InvokeComplete()
	{
		if (_unitaskCompletionSource != null)
		{
			AutoResetUniTaskCompletionSource unitaskCompletionSource = _unitaskCompletionSource;
			_unitaskCompletionSource = null;
			unitaskCompletionSource.TrySetResult();
		}
	}
}
