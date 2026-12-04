using IQIGame.Onigao.Framework;
using UnityEngine;
using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public class StoryHideBehaviour : PlayableBehaviour
{
	private GameObject _gameObject;

	public static ScriptPlayable<StoryHideBehaviour> Create(PlayableGraph graph, GameObject gameObject)
	{
		if (gameObject == null)
		{
			return ScriptPlayable<StoryHideBehaviour>.Null;
		}
		return ScriptPlayable<StoryHideBehaviour>.Create(graph);
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		if (_gameObject == null && playerData is GameObject gameObject && Singleton<StoryManager>.Instance.playController != null)
		{
			_gameObject = gameObject;
			StoryNpc npc;
			if (Singleton<StoryManager>.Instance.playController.timelineCtrl.TryGetEntityByDriver(_gameObject, out var entity))
			{
				entity.Hide();
			}
			else if (Singleton<StoryManager>.Instance.playController.timelineCtrl.TryGetNpcByDriver(_gameObject.gameObject, out npc))
			{
				npc.Hide();
			}
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		if (_gameObject != null && Singleton<StoryManager>.Instance.playController != null)
		{
			StoryNpc npc;
			if (Singleton<StoryManager>.Instance.playController.timelineCtrl.TryGetEntityByDriver(_gameObject, out var entity))
			{
				entity.Show();
			}
			else if (Singleton<StoryManager>.Instance.playController.timelineCtrl.TryGetNpcByDriver(_gameObject, out npc))
			{
				npc.Show();
			}
			_gameObject = null;
		}
	}
}
