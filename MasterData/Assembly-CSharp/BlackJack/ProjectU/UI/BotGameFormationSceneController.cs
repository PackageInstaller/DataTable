using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class BotGameFormationSceneController : UIControllerBase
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

	private Dictionary<int, int> m_characterShowInfos;

	private readonly Dictionary<int, NormalSceneActor> m_actorDic = new Dictionary<int, NormalSceneActor>();

	private readonly List<Transform> m_dummyParents = new List<Transform>();

	private readonly List<GameObject> m_setupEffects = new List<GameObject>();

	private NewCharacterManager m_newCharacterManager;

	private GameObjectPoolIns m_actorAppearFxPool = new GameObjectPoolIns();

	private GameObjectPoolIns m_actorDisappearFxPool = new GameObjectPoolIns();

	private List<DelayReleaseItem> m_delayReleaseItems = new List<DelayReleaseItem>();

	private float m_targetHorizontalFOV = 70f;

	private float m_lastWidth;

	private float m_lastHeight;

	protected Camera m_camera;

	protected BattleSceneOverlay m_sceneOverlay;

	[AutoBind("./1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_actorDummy1;

	[AutoBind("./2", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_actorDummy2;

	[AutoBind("./3", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_actorDummy3;

	[AutoBind("./4", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_actorDummy4;

	[AutoBind("./5", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_actorDummy5;

	[AutoBind("./6", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_actorDummy6;

	[AutoBind("./7", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_actorDummy7;

	[AutoBind("./8", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_actorDummy8;

	public event Action<int> EventOnHeroClick;

	public void InitPanel(List<GameObject> _1)
	{
		m_camera = null;
		m_sceneOverlay = null;
		foreach (GameObject item in _1)
		{
			if (m_camera == null)
			{
				Camera component = item.GetComponent<Camera>();
				if (component != null)
				{
					m_camera = component;
				}
			}
			if (m_sceneOverlay == null)
			{
				BattleSceneOverlay component2 = item.GetComponent<BattleSceneOverlay>();
				if (component2 != null)
				{
					m_sceneOverlay = component2;
				}
			}
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonFX59_ABS/PlotFX/Prefab/FX_chuxian_1.prefab"), base.gameObject.transform);
		m_actorAppearFxPool.Setup(gameObject, base.gameObject);
		gameObject.SetActiveSafely(_1: false);
		GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonFX59_ABS/PlotFX/Prefab/FX_chuxian_2.prefab"), base.gameObject.transform);
		m_actorDisappearFxPool.Setup(gameObject2, base.gameObject);
		gameObject2.SetActiveSafely(_1: false);
		SetCameraFOV();
	}

	public void UpdateCharacters(List<CharSimplestInfo> _1)
	{
		List<int> list = new List<int>();
		list.AddRange(m_actorDic.Keys);
		DespawnChar(list);
		for (int i = 0; i < m_dummyParents.Count && i < _1.Count; i++)
		{
			CharSimplestInfo valueSafely = _1.GetValueSafely(i);
			int num = ((valueSafely != null) ? _1.get_Item(i).CharId : 0);
			list.Remove(num);
			if (valueSafely != null)
			{
				CreateOrUpdateActor(num, valueSafely.SkinId, valueSafely.WeaponGrade, m_dummyParents.get_Item(i));
			}
			m_setupEffects.get_Item(i).SetActiveSafely(valueSafely == null);
		}
		UpdateSceneOverLay();
	}

	public void ClearCharacters()
	{
		CloseOpponent3DInfoPanel();
		foreach (GameObject setupEffect in m_setupEffects)
		{
			setupEffect.SetActiveSafely(_1: false);
		}
		UpdateSceneOverLay();
	}

	public void ShowCharacter(int _1, CharSimplestInfo _1)
	{
		if (_1 >= 0 && _1 < m_dummyParents.Count && _1 != null)
		{
			CreateOrUpdateActor(_1.CharId, _1.SkinId, _1.WeaponGrade, m_dummyParents.get_Item(_1));
			m_setupEffects.get_Item(_1).SetActiveSafely(_1: false);
			UpdateSceneOverLay();
		}
	}

	public void UpdateCharacters(Dictionary<int, int> _1)
	{
		m_characterShowInfos = _1;
		List<int> list = new List<int>();
		list.AddRange(m_actorDic.Keys);
		for (int i = 0; i < m_dummyParents.Count; i++)
		{
			int num = (_1.ContainsKey(i) ? _1.get_Item(i) : 0);
			list.Remove(num);
			StaticActor staticActor = GameStaticVar.gamePlayer._0024GsD(BotGameUtility.GetCurEquipSeparatorType(), num) as StaticActor;
			if (staticActor != null)
			{
				CreateOrUpdateActor(num, staticActor._0024NIC(), staticActor._0024RiC(), m_dummyParents.get_Item(i));
			}
			m_setupEffects.get_Item(i).SetActiveSafely(staticActor == null);
		}
		DespawnChar(list);
		UpdateSceneOverLay();
	}

	private void CreateOrUpdateActor(int _1, int _1, int _1, Transform _1)
	{
		if (_1 == 0)
		{
			return;
		}
		Transform transform = null;
		if (!m_actorDic.ContainsKey(_1))
		{
			m_actorDic.Add(_1, AddActor(_1, _1, _1, _1));
			Collider componentInChildren = m_actorDic.get_Item(_1).GetComponentInChildren<Collider>();
			if (componentInChildren != null)
			{
				componentInChildren.enabled = true;
			}
		}
		else if (m_actorDic.ContainsKey(_1) && m_actorDic.get_Item(_1) != null)
		{
			transform = m_actorDic.get_Item(_1).transform.parent;
			m_actorDic.get_Item(_1).transform.SetParent(_1);
			m_actorDic.get_Item(_1).transform.localPosition = Vector3.zero;
			m_actorDic.get_Item(_1).transform.localRotation = Quaternion.identity;
			m_actorDic.get_Item(_1).transform.localScale = Vector3.one;
		}
		PlayActorAnimation(m_actorDic.get_Item(_1), _1.gameObject);
		if (transform == null || transform != _1)
		{
			bool _2 = false;
			GameObject gameObject = m_actorAppearFxPool.Allocate(out _2, _1.gameObject);
			float num = PlayFx(gameObject);
			m_delayReleaseItems.Add(new DelayReleaseItem(num, gameObject, m_actorAppearFxPool));
		}
	}

	private void DespawnChar(List<int> _1)
	{
		foreach (int item in _1)
		{
			if (!m_actorDic.ContainsKey(item))
			{
				continue;
			}
			Transform parent = m_actorDic.get_Item(item).transform.parent;
			if (m_actorDic.get_Item(item) != null)
			{
				m_actorDic.get_Item(item).UnInitialize();
				Collider componentInChildren = m_actorDic.get_Item(item).GetComponentInChildren<Collider>();
				if (componentInChildren != null)
				{
					componentInChildren.enabled = false;
				}
				SceneActorUtility.DespawnTransform(m_actorDic.get_Item(item).transform);
			}
			m_actorDic.Remove(item);
			bool _2 = false;
			GameObject gameObject = m_actorDisappearFxPool.Allocate(out _2, parent.gameObject);
			float num = PlayFx(gameObject);
			m_delayReleaseItems.Add(new DelayReleaseItem(num, gameObject, m_actorDisappearFxPool));
		}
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

	public void UpdateSceneOverLay()
	{
		if (m_sceneOverlay != null)
		{
			m_sceneOverlay.UpdateSceneGlobalParam();
		}
	}

	public override void Clear()
	{
		base.Clear();
		CloseOpponent3DInfoPanel();
		m_dummyParents.Clear();
		foreach (DelayReleaseItem delayReleaseItem in m_delayReleaseItems)
		{
			delayReleaseItem.Pool.Return(delayReleaseItem.ReleaseItem);
			delayReleaseItem.Clear();
		}
		m_delayReleaseItems.Clear();
	}

	public void CloseOpponent3DInfoPanel()
	{
		if (m_actorDic.Count > 0)
		{
			foreach (KeyValuePair<int, NormalSceneActor> item in m_actorDic)
			{
				item.Value.UnInitialize();
				Collider componentInChildren = item.Value.GetComponentInChildren<Collider>();
				if (componentInChildren != null)
				{
					componentInChildren.enabled = false;
				}
				SceneActorUtility.DespawnTransform(item.Value.transform);
			}
		}
		m_actorDic.Clear();
		m_newCharacterManager.RemoveAll();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_dummyParents.Add(m_actorDummy1);
		m_dummyParents.Add(m_actorDummy2);
		m_dummyParents.Add(m_actorDummy3);
		m_dummyParents.Add(m_actorDummy4);
		m_dummyParents.Add(m_actorDummy5);
		m_dummyParents.Add(m_actorDummy6);
		m_dummyParents.Add(m_actorDummy7);
		m_dummyParents.Add(m_actorDummy8);
		m_newCharacterManager = new NewCharacterManager();
		m_newCharacterManager.Init(null, m_camera);
		GameObject asset = AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SetupPrefab_Mine.prefab");
		m_setupEffects.Clear();
		foreach (Transform dummyParent in m_dummyParents)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset, dummyParent);
			ParticleSystem[] componentsInChildren = gameObject.GetComponentsInChildren<ParticleSystem>();
			foreach (ParticleSystem particleSystem in componentsInChildren)
			{
				ParticleSystem.MainModule main = particleSystem.main;
				main.startSizeXMultiplier = particleSystem.main.startSizeXMultiplier * 2f / 3f;
				main.startSizeYMultiplier = particleSystem.main.startSizeYMultiplier * 2f / 3f;
				main.startSizeZMultiplier = particleSystem.main.startSizeZMultiplier * 2f / 3f;
			}
			m_setupEffects.Add(gameObject);
		}
	}

	private void Update()
	{
		if (m_newCharacterManager != null)
		{
			m_newCharacterManager.Update();
		}
		if (m_camera != null)
		{
			LayerMask.NameToLayer("3DUI");
			TouchFromMouse();
			TouchFromFinger();
			if (m_lastHeight != (float)Screen.height || m_lastWidth != (float)Screen.width)
			{
				SetCameraFOV();
			}
		}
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

	protected void TouchFromMouse()
	{
		if (Input.touchCount <= 0 && Input.GetMouseButtonDown(0) && (!(EventSystem.current != null) || !EventSystem.current.IsPointerOverGameObject()))
		{
			CastRay(Input.mousePosition);
		}
	}

	protected void TouchFromFinger()
	{
		if (Input.touchCount > 0)
		{
			Touch touch = Input.GetTouch(0);
			if ((!(EventSystem.current != null) || !EventSystem.current.IsPointerOverGameObject(touch.fingerId)) && touch.phase == TouchPhase.Ended)
			{
				CastRay(new Vector3(touch.position.x, touch.position.y, 0f));
			}
		}
	}

	private void CastRay(Vector3 _1)
	{
		int layerMask = 1 << LayerMask.NameToLayer("3DUI");
		if (!Physics.Raycast(m_camera.ScreenPointToRay(_1), out var hitInfo, 1000f, layerMask))
		{
			return;
		}
		foreach (KeyValuePair<int, NormalSceneActor> item in m_actorDic)
		{
			if (item.Value != null && (hitInfo.transform == item.Value.transform || hitInfo.transform.IsChildOf(item.Value.transform)))
			{
				if (EventOnHeroClick != null)
				{
					EventOnHeroClick(item.Key);
				}
				break;
			}
		}
	}

	private void SetCameraFOV()
	{
		if (!(m_camera == null))
		{
			m_lastWidth = Screen.width;
			m_lastHeight = Screen.height;
			if (!m_camera.orthographic)
			{
				float num = (float)Screen.width / (float)Screen.height;
				float num2 = Mathf.Tan(m_targetHorizontalFOV * ((float)Math.PI / 180f) / 2f);
				float b = 2f * Mathf.Atan(num2 / num) * 57.29578f;
				m_camera.fieldOfView = Mathf.Max(40f, b);
			}
		}
	}

	private NormalSceneActor AddActor(int _1, int _1, int _1, Transform _1)
	{
		Transform transform = SceneActorUtility.CreateNormalSceneActorGameObject(_1, _1, _1, _1: false);
		NormalSceneActor orAddComponent = transform.gameObject.GetOrAddComponent<NormalSceneActor>();
		orAddComponent.Initialize(_1, _1, _1);
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.Euler(Vector3.zero);
		UIUtility.SetColliderEnable(orAddComponent.gameObject, _1: false);
		orAddComponent.gameObject.SetLayer(LayerMask.NameToLayer("3DUI"));
		m_newCharacterManager.AddActor(_1, orAddComponent);
		return orAddComponent;
	}

	private void PlayActorAnimation(NormalSceneActor _1, GameObject _1)
	{
		CharacterSlotSetting component = _1.GetComponent<CharacterSlotSetting>();
		if (!(_1 == null) && !(_1 == null))
		{
			string animation = component.Animation;
			Animator componentInChildren = _1.transform.GetComponentInChildren<Animator>();
			if ((bool)componentInChildren)
			{
				componentInChildren.Play(animation);
			}
		}
	}
}
