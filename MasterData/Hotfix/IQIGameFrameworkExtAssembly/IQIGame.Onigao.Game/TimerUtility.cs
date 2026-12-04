using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Game;

public static class TimerUtility
{
	public static UniTask AwaitTimer(this uint timerId)
	{
		return Singleton<TimerManager>.Instance.AwaitTimer(timerId);
	}

	public static void StopTimer(this uint timerId, bool invokeComplete = false)
	{
		Singleton<TimerManager>.Instance.StopTimer(timerId, invokeComplete);
	}
}
