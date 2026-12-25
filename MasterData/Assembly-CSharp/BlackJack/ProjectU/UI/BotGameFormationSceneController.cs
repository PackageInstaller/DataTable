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

	private const string HiddenCharacterEffectPath = "Assets/GameProject/RuntimeAssets/Characters/Facilitie_ABS/Facilitie100125/Prefabs/Facilitie100125_shangyuan.prefab";

	private readonly Dictionary<int, GameObject> m_hiddenEffects = new Dictionary<int, GameObject>();

	private IReadOnlyDictionary<int, int> m_editableFormation;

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

	public void InitPanel(List<GameObject> p1)
	{
		m_camera = null;
		m_sceneOverlay = null;
		foreach (GameObject item in p1)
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
		GameObject p2 = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonFX59_ABS/PlotFX/Prefab/FX_chuxian_1.prefab"), gameObject.transform);
		m_actorAppearFxPool.Setup(p2, gameObject);
		p2.SetActiveSafely(p2: false);
		GameObject p3 = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonFX59_ABS/PlotFX/Prefab/FX_chuxian_2.prefab"), gameObject.transform);
		m_actorDisappearFxPool.Setup(p3, gameObject);
		p3.SetActiveSafely(p2: false);
		SetCameraFOV();
	}

	public void UpdateCharacters(List<CharSimplestInfo> p1, ICollection<int> p2 = null)
	{
		m_editableFormation = null;
		DespawnChar(new List<int>(m_actorDic.Keys));
		for (int i = 0; i < m_dummyParents.Count; i++)
		{
			CharSimplestInfo valueSafely = p1.GetValueSafely(i);
			bool flag = valueSafely != null && (valueSafely.CharId == 0 || (p2?.Contains(valueSafely.CharId) ?? false));
			UpdateHiddenEffect(i, flag);
			if (valueSafely != null && !flag)
			{
				CreateOrUpdateActor(valueSafely.CharId, valueSafely.SkinId, valueSafely.WeaponGrade, m_dummyParents.get_Item(i));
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
			setupEffect.SetActiveSafely(p2: false);
		}
		UpdateSceneOverLay();
	}

	public void ShowCharacter(int p1, CharSimplestInfo p2)
	{
		if (p1 >= 0 && p1 < m_dummyParents.Count && p2 != null)
		{
			UpdateHiddenEffect(p1, p2: false);
			CreateOrUpdateActor(p2.CharId, p2.SkinId, p2.WeaponGrade, m_dummyParents.get_Item(p1));
			m_setupEffects.get_Item(p1).SetActiveSafely(p2: false);
			UpdateSceneOverLay();
		}
	}

	public void UpdateCharacters(Dictionary<int, int> p1, ICollection<int> p2 = null)
	{
		m_editableFormation = ((p2 == null) ? null : p1);
		List<int> list = new List<int>(m_actorDic.Keys);
		for (int i = 0; i < m_dummyParents.Count; i++)
		{
			p1.TryGetValue(i, out var value);
			bool flag = value != 0 && (p2?.Contains(value) ?? false);
			UpdateHiddenEffect(i, flag, m_editableFormation != null);
			StaticActor staticActor = (flag ? null : (GameStaticVar.gamePlayer._0024ItD(BotGameUtility.GetCurEquipSeparatorType(), value) as StaticActor));
			if (staticActor != null)
			{
				list.Remove(value);
				CreateOrUpdateActor(value, staticActor._0024JJC(), staticActor._0024NjC(), m_dummyParents.get_Item(i));
			}
			m_setupEffects.get_Item(i).SetActiveSafely(!flag && staticActor == null);
		}
		DespawnChar(list);
		UpdateSceneOverLay();
	}

	private void UpdateHiddenEffect(int p1, bool p2, bool p3 = false)
	{
		m_hiddenEffects.TryGetValue(p1, out var value);
		if (!p2)
		{
			if (m_hiddenEffects.Remove(p1))
			{
				value.SetActiveSafely(p2: false);
				UnityEngine.Object.Destroy(value);
			}
		}
		else
		{
			if (value != null)
			{
				return;
			}
			GameObject asset = AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/Characters/Facilitie_ABS/Facilitie100125/Prefabs/Facilitie100125_shangyuan.prefab");
			if (asset != null)
			{
				value = GameObjectInstanteUtil.Instantiate(asset, m_dummyParents.get_Item(p1), p3: false);
				if (p3)
				{
					value.layer = LayerMask.NameToLayer("3DUI");
					BoxCollider boxCollider = value.AddComponent<BoxCollider>();
					boxCollider.center = new Vector3(0f, 0.6f, 0f);
					boxCollider.size = new Vector3(1f, 1.2f, 1f);
					boxCollider.isTrigger = true;
				}
				m_hiddenEffects.set_Item(p1, value);
			}
		}
	}

	private void CreateOrUpdateActor(int p1, int p2, int p3, Transform p4)
	{
		if (p1 == 0)
		{
			return;
		}
		Transform transform = null;
		if (!m_actorDic.ContainsKey(p1))
		{
			m_actorDic.Add(p1, AddActor(p1, p2, p3, p4));
			Collider componentInChildren = m_actorDic.get_Item(p1).GetComponentInChildren<Collider>();
			if (componentInChildren != null)
			{
				componentInChildren.enabled = true;
			}
		}
		else if (m_actorDic.ContainsKey(p1) && m_actorDic.get_Item(p1) != null)
		{
			transform = m_actorDic.get_Item(p1).transform.parent;
			m_actorDic.get_Item(p1).transform.SetParent(p4);
			m_actorDic.get_Item(p1).transform.localPosition = Vector3.zero;
			m_actorDic.get_Item(p1).transform.localRotation = Quaternion.identity;
			m_actorDic.get_Item(p1).transform.localScale = Vector3.one;
		}
		PlayActorAnimation(m_actorDic.get_Item(p1), p4.gameObject);
		if (transform == null || transform != p4)
		{
			bool p5 = false;
			GameObject gameObject = m_actorAppearFxPool.Allocate(out p5, p4.gameObject);
			float p6 = PlayFx(gameObject);
			m_delayReleaseItems.Add(new DelayReleaseItem(p6, gameObject, m_actorAppearFxPool));
		}
	}

	private void DespawnChar(List<int> p1)
	{
		foreach (int item in p1)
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
			m_newCharacterManager.RemoveActor(item);
			bool p2 = false;
			GameObject gameObject = m_actorDisappearFxPool.Allocate(out p2, parent.gameObject);
			float p3 = PlayFx(gameObject);
			m_delayReleaseItems.Add(new DelayReleaseItem(p3, gameObject, m_actorDisappearFxPool));
		}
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
		foreach (GameObject value in m_hiddenEffects.Values)
		{
			value.SetActiveSafely(p2: false);
			UnityEngine.Object.Destroy(value);
		}
		m_hiddenEffects.Clear();
		m_editableFormation = null;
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

	private void CastRay(Vector3 p1)
	{
		int layerMask = 1 << LayerMask.NameToLayer("3DUI");
		if (!Physics.Raycast(m_camera.ScreenPointToRay(p1), out var hitInfo, 1000f, layerMask))
		{
			return;
		}
		if (m_editableFormation != null)
		{
			foreach (KeyValuePair<int, GameObject> hiddenEffect in m_hiddenEffects)
			{
				if (hiddenEffect.Value != null && hitInfo.transform == hiddenEffect.Value.transform && m_editableFormation.TryGetValue(hiddenEffect.Key, out var value) && value != 0)
				{
					EventOnHeroClick?.Invoke(value);
					return;
				}
			}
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

	private NormalSceneActor AddActor(int p1, int p2, int p3, Transform p4)
	{
		Transform transform = SceneActorUtility.CreateNormalSceneActorGameObject(p1, p2, p4, p4: false);
		NormalSceneActor orAddComponent = transform.gameObject.GetOrAddComponent<NormalSceneActor>();
		orAddComponent.Initialize(p1, p3, p2);
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.Euler(Vector3.zero);
		UIUtility.SetColliderEnable(orAddComponent.gameObject, p2: false);
		orAddComponent.gameObject.SetLayer(LayerMask.NameToLayer("3DUI"));
		m_newCharacterManager.AddActor(p1, orAddComponent);
		return orAddComponent;
	}

	private void PlayActorAnimation(NormalSceneActor p1, GameObject p2)
	{
		CharacterSlotSetting component = p2.GetComponent<CharacterSlotSetting>();
		if (!(p1 == null) && !(p2 == null))
		{
			string animation = component.Animation;
			Animator componentInChildren = p1.transform.GetComponentInChildren<Animator>();
			if ((bool)componentInChildren)
			{
				componentInChildren.Play(animation);
			}
		}
	}
}
