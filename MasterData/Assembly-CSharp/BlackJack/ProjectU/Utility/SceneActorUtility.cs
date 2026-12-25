using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Utility;

public class SceneActorUtility
{
	public static GameObject CreateBattleSceneActorObject(int p1, int p2, Transform p3)
	{
		string text = string.Empty;
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ((p2 > 0) ? ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(p2) : null);
		if (configDataCharacterShowInfo == null)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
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
			Debug.LogError($"[SceneActorUtility] 加载资源失败 ResPath: [{text}], charId: [{p1}],");
			return CreatePrimitive($"{p1}_{p2}", p3).gameObject;
		}
		GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(gameObject, p3);
		Util.RemoveCloneFromGameObjectName(gameObject2);
		return gameObject2;
	}

	public static Transform CreateNormalSceneActorGameObject(int p1, int p2, Transform p3, bool p4 = true, bool p5 = false)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ((p2 > 0) ? ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(p2) : null);
		if (configDataCharacterShowInfo == null)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
			if (configDataCharacterInfo != null)
			{
				configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
			}
		}
		if (configDataCharacterShowInfo != null)
		{
			if (p5 && configDataCharacterShowInfo.CharacterIDInDoor > 0)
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
			Debug.LogError($"[SceneActorUtility] 加载资源失败 simpleResPath: [{text}], charId: [{p1}],");
			gameObject = Singleton<LoaderManager>.Instance.GetResource(text2) as GameObject;
		}
		Transform transform;
		if (gameObject == null)
		{
			Debug.LogError($"[SceneActorUtility] 加载资源失败 ResPath: [{text2}], charId: [{p1}],");
			transform = CreatePrimitive($"{p1}_{p2}", p3);
		}
		else
		{
			transform = MonoSingleton<CharacterPrefabPoolManager>.Instance.Spawn(text2, gameObject.transform, p3, CharResType.NormalCharacter);
			DynamicBoneGroupController componentInChildren = transform.GetComponentInChildren<DynamicBoneGroupController>();
			if ((bool)componentInChildren)
			{
				componentInChildren.SetStandByEnable(p1: false);
			}
		}
		return transform;
	}

	public static NormalSceneActor CreateNormalSceneActor(int p1, int p2, int p3, Transform p4, bool p5 = false)
	{
		Transform transform = null;
		string text = string.Empty;
		string text2 = string.Empty;
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ((p3 > 0) ? ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(p3) : null);
		if (configDataCharacterShowInfo == null)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
			if (configDataCharacterInfo != null)
			{
				configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
			}
		}
		if (configDataCharacterShowInfo != null)
		{
			if (p5 && configDataCharacterShowInfo.CharacterIDInDoor > 0)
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
			Debug.LogError($"[SceneActorUtility] 加载资源失败 simpleResPath: [{text}], charId: [{p1}],");
			gameObject = Singleton<LoaderManager>.Instance.GetResource(text2) as GameObject;
		}
		if (gameObject == null)
		{
			Debug.LogError($"[SceneActorUtility] 加载资源失败 ResPath: [{text2}], charId: [{p1}],");
			transform = CreatePrimitive($"{p1}_{p3}", p4);
		}
		else
		{
			transform = MonoSingleton<CharacterPrefabPoolManager>.Instance.Spawn(text2, gameObject.transform, p4, CharResType.NormalCharacter);
		}
		NormalSceneActor orAddComponent = transform.gameObject.GetOrAddComponent<NormalSceneActor>();
		orAddComponent.Initialize(p1, p2, p3);
		return orAddComponent;
	}

	public static void RemoveNormalSceneActor(NormalSceneActor p1)
	{
		p1.UnInitialize();
		Object.Destroy(p1.gameObject);
	}

	public static void DespawnTransform(Transform p1)
	{
		MonoSingleton<CharacterPrefabPoolManager>.Instance.DeSpawn(p1);
	}

	private static Transform CreatePrimitive(string p1, Transform p2)
	{
		GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Capsule);
		gameObject.SetParent(p2.gameObject);
		gameObject.name = p1;
		return gameObject.transform;
	}
}
