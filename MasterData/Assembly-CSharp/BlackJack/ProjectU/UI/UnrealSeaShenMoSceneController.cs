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

		public DelayReleaseItem(float _1, GameObject _1, GameObjectPoolIns _1)
		{
			Time = _1;
			ReleaseItem = _1;
			Pool = _1;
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

	public void SetSceneLayer(UnitySceneLayer _1, string _1, string _1)
	{
		m_sceneLayer = _1;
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
				child2.SetActiveSafely(_1: false);
				m_titleRootDic.Add(child2.transform.name, child2);
			}
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(_1), m_actorRoot.transform);
		m_actorAppearFxPool.Setup(gameObject, m_actorRoot);
		gameObject.SetActiveSafely(_1: false);
		if (gameObject.FindChild("Efx").GetComponent<ParticleSystem>() != null)
		{
			m_actorAppearFxTime = 1.7f;
		}
		GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(_1), m_actorRoot.transform);
		m_actorDisappearFxPool.Setup(gameObject2, m_actorRoot);
		gameObject2.SetActiveSafely(_1: false);
		if (gameObject2.FindChild("Efx").GetComponent<ParticleSystem>() != null)
		{
			m_actorDisappearFxTime = 1.5f;
		}
		m_clipContainer = AssetUtility.GetAsset<AnimationClipContainer>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/AybssOfSoul_ABS/YiYiClip.asset");
	}

	public void SwitchScene(int _1, int _1, Action _1)
	{
		m_unrealSeaId = _1;
		StopAllCoroutines();
		ConfigDataUnrealSeaShenMoUIComplement extraInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaShenMoUIComplement(_1);
		if (extraInfo == null)
		{
			_1?.Invoke();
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
		bool flag = _1 != 0;
		foreach (int key2 in m_titleAppearFxObjDic.Keys)
		{
			if (m_titleAppearFxObjDic.ContainsKey(key2) && m_titleAppearFxObjDic.get_Item(key2) != null && m_titleAppearFxObjDic.get_Item(key2).activeSelf)
			{
				m_titleAppearFxObjDic.get_Item(key2).SetActiveSafely(_1: false);
			}
		}
		ConfigDataUnrealSeaShenMoUIComplement configDataUnrealSeaShenMoUIComplement = ConfigDataLoader.Instance.GetConfigDataUnrealSeaShenMoUIComplement(_1);
		if (configDataUnrealSeaShenMoUIComplement != null)
		{
			ShowTitleFx(_1, configDataUnrealSeaShenMoUIComplement.CharpterDescDisappearFxPath, configDataUnrealSeaShenMoUIComplement.CharpterDescName, m_titleDisappearFxObjDic);
		}
		if (flag)
		{
			StartCoroutine(ExtActionAfterTime(m_chapterDisappearFxTime, () =>
			{
				ShowTitleFx(_1, extraInfo.CharpterDescAppearFxPath, extraInfo.CharpterDescName, m_titleAppearFxObjDic);
			}));
		}
		else
		{
			ShowTitleFx(_1, extraInfo.CharpterDescAppearFxPath, extraInfo.CharpterDescName, m_titleAppearFxObjDic);
		}
		StartCoroutine(ExtActionAfterTime(num, _1));
	}

	private void ShowTitleFx(int _1, string _1, string _1, Dictionary<int, GameObject> _1)
	{
		if (m_titleRootDic.ContainsKey(_1))
		{
			m_titleRootDic.get_Item(_1).SetActiveSafely(_1: true);
			GameObject gameObject = CreateTitleFxObj(_1, _1, _1, _1);
			PlayFx(gameObject);
		}
	}

	private GameObject CreateTitleFxObj(int _1, string _1, string _1, Dictionary<int, GameObject> _1)
	{
		if (_1.ContainsKey(_1) && _1.get_Item(_1) != null)
		{
			_1.get_Item(_1).SetActiveSafely(_1: true);
			return _1.get_Item(_1);
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(_1), m_titleRootDic.get_Item(_1).transform);
		gameObject.transform.localPosition = Vector3.zero;
		_1.set_Item(_1, gameObject);
		gameObject.SetActiveSafely(_1: true);
		return gameObject;
	}

	private IEnumerator ExtActionAfterTime(float _1, Action _1)
	{
		float time = 0f;
		if (_1 > float.Epsilon)
		{
			while (time < _1)
			{
				time += Time.deltaTime;
				yield return null;
			}
			_1?.Invoke();
		}
		else
		{
			_1?.Invoke();
		}
	}

	private IEnumerator SetFxAlpha(bool _1, float _1, Action<float> _1)
	{
		if (_1 == null)
		{
			yield break;
		}
		float time = 0f;
		if (_1 > float.Epsilon)
		{
			while (time < _1)
			{
				time += Time.deltaTime;
				float time2 = Mathf.Clamp01(time / _1);
				time2 = m_parabolaCurve.Evaluate(time2);
				_1(_1 ? time2 : (1f - time2));
				yield return null;
			}
		}
		else
		{
			_1(_1 ? 1f : 0f);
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
			if (configDataUnrealSeaShenMoUIComplement.ActorList.Find((ShenMoActorInfo shenMoActorInfo) => shenMoActorInfo.ActorId == actor.ActorId && shenMoActorInfo.Animation == actor.Animation && shenMoActorInfo.PosName == actor.PosName) == null)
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

	private void HideActors(List<UnrealSeaShenMoSceneActorController> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		foreach (UnrealSeaShenMoSceneActorController item in _1)
		{
			bool _2 = false;
			GameObject gameObject = m_actorDisappearFxPool.Allocate(out _2);
			gameObject.SetParent(m_actorRootDic.get_Item(item.PosName));
			float num = PlayFx(gameObject);
			HideActor(item);
			m_delayReleaseItems.Add(new DelayReleaseItem(num, gameObject, m_actorDisappearFxPool));
		}
	}

	private void HideActor(UnrealSeaShenMoSceneActorController _1)
	{
		BattleSceneActorChangeMaterial[] componentsInChildren = _1.Actor.GetComponentsInChildren<BattleSceneActorChangeMaterial>();
		StartCoroutine(SetFxAlpha(_1: false, 1f, _1.SetFxAlphaValue));
		BattleSceneActorChangeMaterial[] array = componentsInChildren;
		foreach (BattleSceneActorChangeMaterial obj in array)
		{
			UnrealSeaShenMoSceneActorController actor1 = _1;
			obj.SetTransparentAlpha(0f, _1: true, 1f, () =>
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
				bool  = false;
				GameObject gameObject = m_actorAppearFxPool.Allocate(out );
				gameObject.SetParent(m_actorRootDic.get_Item(actorInfo.PosName));
				float num = PlayFx(gameObject);
				ShenMoActorInfo shenMoActorInfo = actorInfo;
				CreateActor(shenMoActorInfo);
				m_delayReleaseItems.Add(new DelayReleaseItem(num, gameObject, m_actorAppearFxPool));
			}
		}
	}

	private void CreateActor(ShenMoActorInfo _1)
	{
		NormalSceneActor normalSceneActor = CreateActor(_1.ActorId, m_actorRootDic.get_Item(_1.PosName).transform);
		UnrealSeaShenMoSceneActorController unrealSeaShenMoSceneActorController = new UnrealSeaShenMoSceneActorController(_1, normalSceneActor);
		m_actorObjList.Add(unrealSeaShenMoSceneActorController);
		normalSceneActor.GetComponent<Animator>();
		unrealSeaShenMoSceneActorController.Play(GetAnimationClip(_1));
		StartCoroutine(SetFxAlpha(_1: true, 1f, unrealSeaShenMoSceneActorController.SetFxAlphaValue));
		BattleSceneActorChangeMaterial[] componentsInChildren = normalSceneActor.GetComponentsInChildren<BattleSceneActorChangeMaterial>();
		foreach (BattleSceneActorChangeMaterial obj in componentsInChildren)
		{
			obj.SetTransparentAlpha(0f, true);
			obj.SetTransparentAlpha(1f, _1: true, 1f);
		}
	}

	private AnimationClip GetAnimationClip(ShenMoActorInfo _1)
	{
		if (m_clipContainer == null)
		{
			return null;
		}
		foreach (AnimationClipContainerParam motion in m_clipContainer.m_motions)
		{
			if (motion.Param1 == _1.ActorId.ToString() && motion.Param2 == _1.Animation)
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

	private NormalSceneActor CreateActor(int _1, Transform _1)
	{
		int ownerCharId = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(_1).OwnerCharId;
		Transform transform = SceneActorUtility.CreateNormalSceneActorGameObject(ownerCharId, _1, _1, _1: false);
		transform.name = transform.name.Replace("(Clone)", "");
		NormalSceneActor normalSceneActor = transform.gameObject.AddComponent<NormalSceneActor>();
		normalSceneActor.Initialize(ownerCharId, GameStaticVar.playerContext.GetWeaponGrade(ownerCharId), _1);
		normalSceneActor.transform.localPosition = Vector3.zero;
		return normalSceneActor;
	}

	private float PlayFx(GameObject _1)
	{
		_1.transform.localPosition = Vector3.zero;
		ParticleSystem component = _1.FindChild("Efx").GetComponent<ParticleSystem>();
		if (component != null)
		{
			component.Play(withChildren: true);
			return component.main.duration;
		}
		return 0f;
	}
}
