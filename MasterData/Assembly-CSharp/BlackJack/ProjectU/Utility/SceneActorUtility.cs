using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Utility;

public class SceneActorUtility
{
	public static GameObject CreateBattleSceneActorObject(int _1, int _1, Transform _1)
	{
		string text = string.Empty;
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ((_1 > 0) ? ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(_1) : null);
		if (configDataCharacterShowInfo == null)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
			if (configDataCharacterInfo != null)
			{
				configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
			}
		}
		if (configDataCharacterShowInfo != null)
		{
			text = configDataCharacterShowInfo.ResPath;
		}
		GameObject gameObject = Singleton<LoaderManager>.Instance.GetResource(text) as GameObject;
		if (gameObject == null)
		{
			Debug.LogError($"[SceneActorUtility] 加载资源失败 ResPath: [{text}], charId: [{_1}],");
			return CreatePrimitive($"{_1}_{_1}", _1).gameObject;
		}
		GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(gameObject, _1);
		Util.RemoveCloneFromGameObjectName(gameObject2);
		return gameObject2;
	}

	public static Transform CreateNormalSceneActorGameObject(int _1, int _1, Transform _1, bool _1 = true, bool _1 = false)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ((_1 > 0) ? ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(_1) : null);
		if (configDataCharacterShowInfo == null)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
			if (configDataCharacterInfo != null)
			{
				configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
			}
		}
		if (configDataCharacterShowInfo != null)
		{
			if (_1 && configDataCharacterShowInfo.CharacterIDInDoor > 0)
			{
				ConfigDataCharacterShowInfo configDataCharacterShowInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterShowInfo.CharacterIDInDoor);
				configDataCharacterShowInfo = ((configDataCharacterShowInfo2 != null) ? configDataCharacterShowInfo2 : configDataCharacterShowInfo);
			}
			text2 = configDataCharacterShowInfo.ResPath;
			text = configDataCharacterShowInfo.GetCharSimpleResourcePath();
		}
		GameObject gameObject = Singleton<LoaderManager>.Instance.GetResource(text) as GameObject;
		if (gameObject == null)
		{
			Debug.LogError($"[SceneActorUtility] 加载资源失败 simpleResPath: [{text}], charId: [{_1}],");
			gameObject = Singleton<LoaderManager>.Instance.GetResource(text2) as GameObject;
		}
		Transform transform;
		if (gameObject == null)
		{
			Debug.LogError($"[SceneActorUtility] 加载资源失败 ResPath: [{text2}], charId: [{_1}],");
			transform = CreatePrimitive($"{_1}_{_1}", _1);
		}
		else
		{
			transform = MonoSingleton<CharacterPrefabPoolManager>.Instance.Spawn(text2, gameObject.transform, _1, CharResType.NormalCharacter);
			DynamicBoneGroupController componentInChildren = transform.GetComponentInChildren<DynamicBoneGroupController>();
			if ((bool)componentInChildren)
			{
				componentInChildren.SetStandByEnable(_1: false);
			}
		}
		return transform;
	}

	public static NormalSceneActor CreateNormalSceneActor(int _1, int _1, int _1, Transform _1, bool _1 = false)
	{
		Transform transform = null;
		string text = string.Empty;
		string text2 = string.Empty;
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ((_1 > 0) ? ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(_1) : null);
		if (configDataCharacterShowInfo == null)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
			if (configDataCharacterInfo != null)
			{
				configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
			}
		}
		if (configDataCharacterShowInfo != null)
		{
			if (_1 && configDataCharacterShowInfo.CharacterIDInDoor > 0)
			{
				ConfigDataCharacterShowInfo configDataCharacterShowInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterShowInfo.CharacterIDInDoor);
				configDataCharacterShowInfo = ((configDataCharacterShowInfo2 != null) ? configDataCharacterShowInfo2 : configDataCharacterShowInfo);
			}
			text2 = configDataCharacterShowInfo.ResPath;
			text = configDataCharacterShowInfo.GetCharSimpleResourcePath();
		}
		GameObject gameObject = Singleton<LoaderManager>.Instance.GetResource(text) as GameObject;
		if (gameObject == null)
		{
			Debug.LogError($"[SceneActorUtility] 加载资源失败 simpleResPath: [{text}], charId: [{_1}],");
			gameObject = Singleton<LoaderManager>.Instance.GetResource(text2) as GameObject;
		}
		if (gameObject == null)
		{
			Debug.LogError($"[SceneActorUtility] 加载资源失败 ResPath: [{text2}], charId: [{_1}],");
			transform = CreatePrimitive($"{_1}_{_1}", _1);
		}
		else
		{
			transform = MonoSingleton<CharacterPrefabPoolManager>.Instance.Spawn(text2, gameObject.transform, _1, CharResType.NormalCharacter);
		}
		NormalSceneActor orAddComponent = transform.gameObject.GetOrAddComponent<NormalSceneActor>();
		orAddComponent.Initialize(_1, _1, _1);
		return orAddComponent;
	}

	public static void RemoveNormalSceneActor(NormalSceneActor _1)
	{
		_1.UnInitialize();
		Object.Destroy(_1.gameObject);
	}

	public static void DespawnTransform(Transform _1)
	{
		MonoSingleton<CharacterPrefabPoolManager>.Instance.DeSpawn(_1);
	}

	private static Transform CreatePrimitive(string _1, Transform _1)
	{
		GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Capsule);
		gameObject.SetParent(_1.gameObject);
		gameObject.name = _1;
		return gameObject.transform;
	}
}
