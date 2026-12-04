#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.SceneManagement;
using com.csnap.framework.asset;

namespace CSnap.Client;

public class ClientEditor3CLoadSceneSystem : ReactiveSystemBase<Game>
{
	private IUserAsset mCurrentScene;

	private IMonitor mEcsWorldInitialCompleteMonitor;

	private string pendingSceneToActivate;

	protected override void OnCreate()
	{
		mEcsWorldInitialCompleteMonitor = GetContext<Singleton>().GetGroup(Matcher.AllOfTags(new int[1])).OnAdded(OnECSWorldInitialComplete);
		monitors += mEcsWorldInitialCompleteMonitor;
		monitors += GetContext<Singleton>().GetGroup(Matcher.AllOfTags(7)).OnAdded(OnLoadSceneTag);
	}

	private void OnSceneLoadedEventHandler(Scene scene, LoadSceneMode mode)
	{
		if (pendingSceneToActivate != null && scene.name == pendingSceneToActivate)
		{
			SceneManager.sceneLoaded -= OnSceneLoadedEventHandler;
			pendingSceneToActivate = null;
			if (!scene.IsValid() || !scene.isLoaded)
			{
				Log.Error("[LevelProcess][SceneProcess] Loaded scene '" + scene.name + "' is invalid or not fully loaded!");
				return;
			}
			if (SceneManager.SetActiveScene(scene))
			{
				Log.Publish("[LevelProcess][SceneProcess] Successfully set active scene: " + scene.name);
			}
			else
			{
				Log.Error("[LevelProcess][SceneProcess] Failed to set active scene: " + scene.name + ".");
			}
			HideUI();
			Log.Publish("[LevelProcess][SceneProcess]ClientLoadSceneSystem OnNewSceneLoaded SceneName : 【" + scene.name + "】");
			CustomGamePlay.EntityUtil.TryAddSingletonTagEnumFlag(GetWorld(), SingletonTagEnum.ClientSceneLoadComplete);
			CustomGamePlay.EntityUtil.TryAddSingletonTagEnumExtendFlag(GetWorld(), SingletonTagEnumExtend.KccReinitTag);
		}
		else
		{
			Log.Error("[LevelProcess][SceneProcess] Scene '" + scene.name + "' loaded, but we are waiting for '" + pendingSceneToActivate + "'. Ignoring this event.");
		}
	}

	private static void HideUI()
	{
		GameObject gameObject = GameObject.Find("Camera");
		if (gameObject != null)
		{
			Object.Destroy(gameObject);
		}
		GameObject gameObject2 = GameObject.Find("camera");
		if (gameObject2 != null)
		{
			Object.Destroy(gameObject2);
		}
		GameObject gameObject3 = GameObject.Find("ping");
		if (gameObject3 != null)
		{
			Object.Destroy(gameObject3);
		}
		GameObject gameObject4 = GameObject.Find("frame");
		if (gameObject4 != null)
		{
			Object.Destroy(gameObject4);
		}
	}

	private void OnLoadSceneTag(List<Entity> entities)
	{
	}

	private void OnECSWorldInitialComplete(List<Entity> entities)
	{
		World world = GetWorld();
		LevelUtils.GetSceneAndModeId(world);
		string editorSceneName = DSConnectionBlackBoard.EditorSceneName;
		world.GetSingletonEntity().RemoveTag(7);
		MonoSingleton<GuideManager>.Instance.WaitLoad(FlowPrepareCompleteEnum.SceneComplete);
		SceneManager.sceneLoaded += OnSceneLoadedEventHandler;
		pendingSceneToActivate = editorSceneName;
		LoadScene(editorSceneName, LoadSceneMode.Additive);
	}

	public static Scene LoadScene(string sceneName, LoadSceneMode loadMode)
	{
		Log.Error("Runtime scene loading not implemented in this example.");
		return default;
	}

	private static Scene LoadSceneEditor(string sceneNameOrPath, LoadSceneMode loadMode)
	{
		return default;
	}
}
