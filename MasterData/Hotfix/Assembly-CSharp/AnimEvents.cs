using Framework.Helper;
using Framework.Signal;
using GameLogic;
using UnityEngine;

public class AnimEvents : MonoBehaviour
{
	public void Anim_DungeonEntrance_closeDetail()
	{
		Singleton<SignalManager>.Get().Find<Signal_AnimEvent_DungeonEntrance_CloseDetail>()?.Invoke();
	}

	public void Anim_DungeonEntrance_enterDungeon()
	{
		Singleton<SignalManager>.Get().Find<Signal_AnimEvent_DungeonEntrance_EnterStory>()?.Invoke();
	}
}
