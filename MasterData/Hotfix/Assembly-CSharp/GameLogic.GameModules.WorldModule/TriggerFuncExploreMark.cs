using Framework.Helper;
using Framework.Signal;
using UnityEngine;

namespace GameLogic.GameModules.WorldModule;

public class TriggerFuncExploreMark : TriggerFunc
{
	public int ExploreType => _param.GetInt(1);

	private bool isManualTrigger => _param.GetInt(2) == 1;

	private int exploreSceneId_enter => _param.GetInt(0);

	private int exploreSceneId_exit => _param.GetInt(3);

	public override void Dispose()
	{
	}

	public override void Update()
	{
	}

	public override bool CharacterEnter(Character character, Collider other)
	{
		if (isManualTrigger)
		{
			Singleton<SignalManager>.Get().Subscribe<Signal_Explore__sendSceneExplore>(sig_Explore__sendSceneExplore);
			Singleton<SignalManager>.Get().Find<Signal_Combat__CommonUseMessage>()?.Invoke(5, exploreSceneId_enter, "true|" + ExploreType);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Explore__sendSceneExplore>()?.Invoke(exploreSceneId_enter);
			GameObject gameObject = _param.GetGameObject(0);
			if (gameObject != null)
			{
				gameObject.SendMessage("TryExecuteEnter", SendMessageOptions.DontRequireReceiver);
			}
		}
		return true;
	}

	public override void CharacterExit(Character character, Collider other)
	{
		if (isManualTrigger)
		{
			Singleton<SignalManager>.Get().Subscribe<Signal_Explore__sendSceneExplore>(sig_Explore__sendSceneExplore);
			Singleton<SignalManager>.Get().Find<Signal_Combat__CommonUseMessage>()?.Invoke(5, exploreSceneId_enter, "false|" + ExploreType);
			return;
		}
		Singleton<SignalManager>.Get().Find<Signal_Explore__sendSceneExplore>()?.Invoke(exploreSceneId_exit);
		GameObject gameObject = _param.GetGameObject(0);
		if (gameObject != null)
		{
			gameObject.SendMessage("TryExecuteExit", SendMessageOptions.DontRequireReceiver);
		}
	}

	public override void ColliderEnter(Collider other)
	{
	}

	public override void ColliderExit(Collider other)
	{
	}

	private void sig_Explore__sendSceneExplore(int in_exploreId)
	{
		if (in_exploreId == exploreSceneId_enter)
		{
			GameObject gameObject = _param.GetGameObject(0);
			if (gameObject != null)
			{
				gameObject.SendMessage("TryExecuteInteract", SendMessageOptions.DontRequireReceiver);
			}
		}
	}
}
