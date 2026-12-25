using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.PostProcessing;

namespace BlackJack.ProjectU.UI;

public class UnrealSeaShenMoSceneController : MonoBehaviour
{
	private class DelayReleaseItem
	{
		public float Time { get; set; }

		public GameObject ReleaseItem { get; private set; }

		public GameObjectPoolIns Pool { get; private set; }

		public DelayReleaseItem(float p1, GameObject p2, GameObjectPoolIns p3)
		{
			Time = p1;
			ReleaseItem = p2;
			Pool = p3;
		}

		public void Clear()
		{
			ReleaseItem = null;
			Pool = null;
		}
	}

	private UnitySceneLayer m_sceneLayer;

	private int m_unrealSeaId;

	private string m_screenSpaceResPath;

	private ScreenSpaceDissolveManager m_screenSpaceManager;

	private int m_timelineId;

	private GameObject m_actorRoot;

	private Dictionary<string, GameObject> m_actorRootDic = new Dictionary<string, GameObject>();

	private List<UnrealSeaShenMoSceneActorController> m_actorObjList = new List<UnrealSeaShenMoSceneActorController>();

	private float m_chapterAppearFxTime = 1f;

	private float m_chapterDisappearFxTime = 1f;

	private GameObject m_titleRoot;

	private Dictionary<string, GameObject> m_titleRootDic = new Dictionary<string, GameObject>();

	private Dictionary<int, GameObject> m_titleAppearFxObjDic = new Dictionary<int, GameObject>();

	private Dictionary<int, GameObject> m_titleDisappearFxObjDic = new Dictionary<int, GameObject>();

	private GameObject m_timeLineRoot;

	private Dictionary<int, Transform> m_timeLineDic = new Dictionary<int, Transform>();

	private float m_actorAppearFxTime = 1f;

	private float m_actorDisappearFxTime = 1f;

	private float m_actorAppearTime = 1f;

	private GameObjectPoolIns m_actorAppearFxPool = new GameObjectPoolIns();

	private GameObjectPoolIns m_actorDisappearFxPool = new GameObjectPoolIns();

	private List<DelayReleaseItem> m_delayReleaseItems = new List<DelayReleaseItem>();

	private AnimationCurve m_parabolaCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));

	private AnimationClipContainer m_clipContainer;

	public void SetSceneLayer(UnitySceneLayer p1, string p2, string p3)
	{
		m_sceneLayer = p1;
		foreach (GameObject unitySceneRootObj in m_sceneLayer.UnitySceneRootObjs)
		{
			if (unitySceneRootObj.GetComponent<ScreenSpaceDissolveManager>() != null)
			{
				m_screenSpaceManager = unitySceneRootObj.GetComponent<ScreenSpaceDissolveManager>();
			}
			if (unitySceneRootObj.transform.name == "CampConfig")
			{
				m_actorRoot = unitySceneRootObj;
			}
			if (unitySceneRootObj.transform.name == "ChapterDescRoot")
			{
				m_titleRoot = unitySceneRootObj;
			}
			if (unitySceneRootObj.transform.name == "TimelineRoot")
			{
				m_timeLineRoot = unitySceneRootObj;
			}
		}
		if (m_screenSpaceManager != null)
		{
			m_screenSpaceManager.enabled = false;
		}
		m_screenSpaceResPath = string.Empty;
		m_actorRootDic.Clear();
		if (m_actorRoot != null)
		{
			foreach (GameObject child in m_actorRoot.GetChildren())
			{
				m_actorRootDic.Add(child.transform.name, child);
			}
		}
		m_titleRootDic.Clear();
		if (m_titleRoot != null)
		{
			foreach (GameObject child2 in m_titleRoot.GetChildren())
			{
				child2.SetActiveSafely(p2: false);
				m_titleRootDic.Add(child2.transform.name, child2);
			}
		}
		GameObject p4 = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(p2), m_actorRoot.transform);
		m_actorAppearFxPool.Setup(p4, m_actorRoot);
		p4.SetActiveSafely(p2: false);
		if (p4.FindChild("Efx").GetComponent<ParticleSystem>() != null)
		{
			m_actorAppearFxTime = 1.7f;
		}
		GameObject p5 = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(p3), m_actorRoot.transform);
		m_actorDisappearFxPool.Setup(p5, m_actorRoot);
		p5.SetActiveSafely(p2: false);
		if (p5.FindChild("Efx").GetComponent<ParticleSystem>() != null)
		{
			m_actorDisappearFxTime = 1.5f;
		}
		m_clipContainer = AssetUtility.GetAsset<AnimationClipContainer>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/AybssOfSoul_ABS/YiYiClip.asset");
	}

	public void SwitchScene(int p1, int p2, Action p3)
	{
		m_unrealSeaId = p2;
		StopAllCoroutines();
		ConfigDataUnrealSeaShenMoUIComplement extraInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaShenMoUIComplement(p2);
		if (extraInfo == null)
		{
			p3?.Invoke();
			return;
		}
		float num = 0f;
		if (extraInfo.TimeLineID != m_timelineId)
		{
			m_timelineId = extraInfo.TimeLineID;
			ConfigDataTimeLineInfo configDataTimeLineInfo = ConfigDataLoader.Instance.GetConfigDataTimeLineInfo(m_timelineId);
			if (!m_timeLineDic.ContainsKey(m_timelineId))
			{
				Transform component = AssetUtility.GetAsset<GameObject>(configDataTimeLineInfo.ResPath).GetComponent<Transform>();
				m_timeLineDic.set_Item(m_timelineId, GameObjectInstanteUtil.Instantiate(component, m_timeLineRoot.transform));
			}
			foreach (int key in m_timeLineDic.Keys)
			{
				m_timeLineDic.get_Item(key).SetActiveSafely(key == m_timelineId);
			}
			PlayableDirector component2 = m_timeLineDic.get_Item(m_timelineId).GetComponent<PlayableDirector>();
			component2.Play();
			TimelineSyncController component3 = component2.GetComponent<TimelineSyncController>();
			if (component3 != null)
			{
				component3.StartSync();
			}
			if ((double)num < component2.duration)
			{
				num = (float)component2.duration;
			}
		}
		if (m_screenSpaceManager != null)
		{
			string screenSpaceDissolveSettingPath = extraInfo.ScreenSpaceDissolveSettingPath;
			if (m_screenSpaceResPath == string.Empty || m_screenSpaceResPath != screenSpaceDissolveSettingPath)
			{
				m_screenSpaceResPath = screenSpaceDissolveSettingPath;
				ScreenSpaceDissolveSetting asset = AssetUtility.GetAsset<ScreenSpaceDissolveSetting>(screenSpaceDissolveSettingPath);
				if (asset != null)
				{
					m_screenSpaceManager.enabled = true;
					m_screenSpaceManager.SetScreenSpaceDissolveSetting(asset);
				}
				else
				{
					m_screenSpaceManager.enabled = false;
				}
			}
		}
		float num2 = SwitchActors();
		if (num < num2)
		{
			num = num2;
		}
		bool flag = p1 != 0;
		foreach (int key2 in m_titleAppearFxObjDic.Keys)
		{
			if (m_titleAppearFxObjDic.ContainsKey(key2) && m_titleAppearFxObjDic.get_Item(key2) != null && m_titleAppearFxObjDic.get_Item(key2).activeSelf)
			{
				m_titleAppearFxObjDic.get_Item(key2).SetActiveSafely(p2: false);
			}
		}
		ConfigDataUnrealSeaShenMoUIComplement configDataUnrealSeaShenMoUIComplement = ConfigDataLoader.Instance.GetConfigDataUnrealSeaShenMoUIComplement(p1);
		if (configDataUnrealSeaShenMoUIComplement != null)
		{
			ShowTitleFx(p1, configDataUnrealSeaShenMoUIComplement.CharpterDescDisappearFxPath, configDataUnrealSeaShenMoUIComplement.CharpterDescName, m_titleDisappearFxObjDic);
		}
		if (flag)
		{
			StartCoroutine(ExtActionAfterTime(m_chapterDisappearFxTime, () =>
			{
				ShowTitleFx(p2, extraInfo.CharpterDescAppearFxPath, extraInfo.CharpterDescName, m_titleAppearFxObjDic);
			}));
		}
		else
		{
			ShowTitleFx(p2, extraInfo.CharpterDescAppearFxPath, extraInfo.CharpterDescName, m_titleAppearFxObjDic);
		}
		StartCoroutine(ExtActionAfterTime(num, p3));
	}

	private void ShowTitleFx(int p1, string p2, string p3, Dictionary<int, GameObject> p4)
	{
		if (m_titleRootDic.ContainsKey(p3))
		{
			m_titleRootDic.get_Item(p3).SetActiveSafely(p2: true);
			GameObject p5 = CreateTitleFxObj(p1, p2, p3, p4);
			PlayFx(p5);
		}
	}

	private GameObject CreateTitleFxObj(int p1, string p2, string p3, Dictionary<int, GameObject> p4)
	{
		if (p4.ContainsKey(p1) && p4.get_Item(p1) != null)
		{
			p4.get_Item(p1).SetActiveSafely(p2: true);
			return p4.get_Item(p1);
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(p2), m_titleRootDic.get_Item(p3).transform);
		gameObject.transform.localPosition = Vector3.zero;
		p4.set_Item(p1, gameObject);
		gameObject.SetActiveSafely(p2: true);
		return gameObject;
	}

	private IEnumerator ExtActionAfterTime(float p1, Action p2)
	{
		float time = 0f;
		if (p1 > float.Epsilon)
		{
			while (time < p1)
			{
				time += Time.deltaTime;
				yield return null;
			}
			p2?.Invoke();
		}
		else
		{
			p2?.Invoke();
		}
	}

	private IEnumerator SetFxAlpha(bool p1, float p2, Action<float> p3)
	{
		if (p3 == null)
		{
			yield break;
		}
		float time = 0f;
		if (p2 > float.Epsilon)
		{
			while (time < p2)
			{
				time += Time.deltaTime;
				float time2 = Mathf.Clamp01(time / p2);
				time2 = m_parabolaCurve.Evaluate(time2);
				p3(p1 ? time2 : (1f - time2));
				yield return null;
			}
		}
		else
		{
			p3(p1 ? 1f : 0f);
		}
	}

	public void Clear()
	{
		ClearActors();
		m_actorRootDic.Clear();
		foreach (DelayReleaseItem delayReleaseItem in m_delayReleaseItems)
		{
			delayReleaseItem.Pool.Return(delayReleaseItem.ReleaseItem);
			delayReleaseItem.Clear();
		}
		m_delayReleaseItems.Clear();
		foreach (Transform value in m_timeLineDic.Values)
		{
			UnityEngine.Object.Destroy(value.gameObject);
		}
		m_timeLineDic.Clear();
	}

	public void OnTick()
	{
		List<DelayReleaseItem> list = new List<DelayReleaseItem>();
		foreach (DelayReleaseItem delayReleaseItem in m_delayReleaseItems)
		{
			delayReleaseItem.Time -= Time.unscaledDeltaTime;
			if (delayReleaseItem.Time < 0f)
			{
				delayReleaseItem.Pool.Return(delayReleaseItem.ReleaseItem);
				delayReleaseItem.Clear();
			}
			else
			{
				list.Add(delayReleaseItem);
			}
		}
		m_delayReleaseItems = list;
	}

	private float SwitchActors()
	{
		ConfigDataUnrealSeaShenMoUIComplement configDataUnrealSeaShenMoUIComplement = ConfigDataLoader.Instance.GetConfigDataUnrealSeaShenMoUIComplement(m_unrealSeaId);
		List<UnrealSeaShenMoSceneActorController> list = new List<UnrealSeaShenMoSceneActorController>();
		List<UnrealSeaShenMoSceneActorController> list2 = new List<UnrealSeaShenMoSceneActorController>();
		foreach (UnrealSeaShenMoSceneActorController actor in m_actorObjList)
		{
			if (configDataUnrealSeaShenMoUIComplement.ActorList.Find((ShenMoActorInfo p1) => p1.ActorId == actor.ActorId && p1.Animation == actor.Animation && p1.PosName == actor.PosName) == null)
			{
				list.Add(actor);
			}
			else
			{
				list2.Add(actor);
			}
		}
		HideActors(list);
		m_actorObjList = list2;
		if (list.Count == 0)
		{
			CreateActors();
			return m_actorAppearTime;
		}
		StartCoroutine(ExtActionAfterTime(m_actorDisappearFxTime, CreateActors));
		return m_actorAppearFxTime + m_actorDisappearFxTime;
	}

	private void HideActors(List<UnrealSeaShenMoSceneActorController> p1)
	{
		if (p1 == null || p1.Count == 0)
		{
			return;
		}
		foreach (UnrealSeaShenMoSceneActorController item in p1)
		{
			bool p2 = false;
			GameObject gameObject = m_actorDisappearFxPool.Allocate(out p2);
			gameObject.SetParent(m_actorRootDic.get_Item(item.PosName));
			float p3 = PlayFx(gameObject);
			HideActor(item);
			m_delayReleaseItems.Add(new DelayReleaseItem(p3, gameObject, m_actorDisappearFxPool));
		}
	}

	private void HideActor(UnrealSeaShenMoSceneActorController p1)
	{
		BattleSceneActorChangeMaterial[] componentsInChildren = p1.Actor.GetComponentsInChildren<BattleSceneActorChangeMaterial>();
		StartCoroutine(SetFxAlpha(p1: false, 1f, p1.SetFxAlphaValue));
		BattleSceneActorChangeMaterial[] array = componentsInChildren;
		foreach (BattleSceneActorChangeMaterial obj in array)
		{
			UnrealSeaShenMoSceneActorController actor1 = p1;
			obj.SetTransparentAlpha(0f, p2: true, 1f, () =>
			{
				actor1.Reset();
				SceneActorUtility.DespawnTransform(actor1.Actor.transform);
			});
		}
	}

	private void CreateActors()
	{
		foreach (ShenMoActorInfo actorInfo in ConfigDataLoader.Instance.GetConfigDataUnrealSeaShenMoUIComplement(m_unrealSeaId).ActorList)
		{
			if (m_actorRootDic.ContainsKey(actorInfo.PosName) && m_actorObjList.Find((UnrealSeaShenMoSceneActorController unrealSeaShenMoSceneActorController) => unrealSeaShenMoSceneActorController.ActorId == actorInfo.ActorId && unrealSeaShenMoSceneActorController.Animation == actorInfo.Animation && unrealSeaShenMoSceneActorController.PosName == actorInfo.PosName) == null)
			{
				bool p = false;
				GameObject gameObject = m_actorAppearFxPool.Allocate(out p);
				gameObject.SetParent(m_actorRootDic.get_Item(actorInfo.PosName));
				float p2 = PlayFx(gameObject);
				ShenMoActorInfo p3 = actorInfo;
				CreateActor(p3);
				m_delayReleaseItems.Add(new DelayReleaseItem(p2, gameObject, m_actorAppearFxPool));
			}
		}
	}

	private void CreateActor(ShenMoActorInfo p1)
	{
		NormalSceneActor normalSceneActor = CreateActor(p1.ActorId, m_actorRootDic.get_Item(p1.PosName).transform);
		UnrealSeaShenMoSceneActorController unrealSeaShenMoSceneActorController = new UnrealSeaShenMoSceneActorController(p1, normalSceneActor);
		m_actorObjList.Add(unrealSeaShenMoSceneActorController);
		normalSceneActor.GetComponent<Animator>();
		unrealSeaShenMoSceneActorController.Play(GetAnimationClip(p1));
		StartCoroutine(SetFxAlpha(p1: true, 1f, unrealSeaShenMoSceneActorController.SetFxAlphaValue));
		BattleSceneActorChangeMaterial[] componentsInChildren = normalSceneActor.GetComponentsInChildren<BattleSceneActorChangeMaterial>();
		foreach (BattleSceneActorChangeMaterial obj in componentsInChildren)
		{
			obj.SetTransparentAlpha(0f, p2: true);
			obj.SetTransparentAlpha(1f, p2: true, 1f);
		}
	}

	private AnimationClip GetAnimationClip(ShenMoActorInfo p1)
	{
		if (m_clipContainer == null)
		{
			return null;
		}
		foreach (AnimationClipContainerParam motion in m_clipContainer.m_motions)
		{
			if (motion.Param1 == p1.ActorId.ToString() && motion.Param2 == p1.Animation)
			{
				return motion.m_clip;
			}
		}
		return null;
	}

	private void ClearActors()
	{
		foreach (UnrealSeaShenMoSceneActorController actorObj in m_actorObjList)
		{
			actorObj.Reset();
			SceneActorUtility.DespawnTransform(actorObj.Actor.transform);
		}
		m_actorObjList.Clear();
	}

	private NormalSceneActor CreateActor(int p1, Transform p2)
	{
		int ownerCharId = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(p1).OwnerCharId;
		Transform transform = SceneActorUtility.CreateNormalSceneActorGameObject(ownerCharId, p1, p2, p4: false);
		transform.name = transform.name.Replace("(Clone)", "");
		NormalSceneActor normalSceneActor = transform.gameObject.AddComponent<NormalSceneActor>();
		normalSceneActor.Initialize(ownerCharId, GameStaticVar.playerContext.GetWeaponGrade(ownerCharId), p1);
		normalSceneActor.transform.localPosition = Vector3.zero;
		return normalSceneActor;
	}

	private float PlayFx(GameObject p1)
	{
		p1.transform.localPosition = Vector3.zero;
		ParticleSystem component = p1.FindChild("Efx").GetComponent<ParticleSystem>();
		if (component != null)
		{
			component.Play(withChildren: true);
			return component.main.duration;
		}
		return 0f;
	}
}
