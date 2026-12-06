using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using Naninovel;

public class cuEnd : Command
{
	public static float closeDelay = 0f;

	public static int closeReceiverId = -1;

	public static float fakeCloseDelay = 0f;

	public override async UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		if (closeReceiverId >= 0)
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__CommonUseMessage>()?.Invoke(0, closeReceiverId, "");
			closeReceiverId = -1;
		}
		if (fakeCloseDelay > 0f)
		{
			float num = fakeCloseDelay;
			fakeCloseDelay = 0f;
			Singleton<SignalManager>.Get().Find<Signal_Scenario__fakeEnd>()?.Invoke();
			await UniTask.Delay(TimeSpan.FromSeconds(num));
		}
		else if (closeDelay > 0f)
		{
			float num2 = closeDelay;
			closeDelay = 0f;
			await UniTask.Delay(TimeSpan.FromSeconds(num2));
		}
		Singleton<SignalManager>.Get().Find<Signal_Scenario__end>()?.Invoke();
	}
}
