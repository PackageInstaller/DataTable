using Framework.Helper;
using Framework.Signal;
using GameLogic.UI;

namespace GameLogic.WorldModule;

public class DungeonContext_endCondition__timeOut : DungeonContext_endCondition
{
	private bool _timeOut;

	public DungeonContext_endCondition__timeOut()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon__EndEvent>(callBack_Signal_Level__EndEvent);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon__EndEvent>(callBack_Signal_Level__EndEvent);
	}

	public override bool IsTrue()
	{
		return _timeOut;
	}

	private void callBack_Signal_Level__EndEvent(DungeonEndEvent in_reason)
	{
		if (!IsTrue() && in_reason == DungeonEndEvent.TimeOut)
		{
			_timeOut = true;
			if (IsTrue())
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
				{
					Name_FloatText.TimeFinish,
					string.Empty
				});
				Singleton<SignalManager>.Get().Find<Signal_Dungeon__EndConditionCheck>()?.Invoke();
			}
		}
	}
}
