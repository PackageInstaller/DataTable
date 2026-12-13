using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class EightDiagramActor : HomeActorBase, IPointerClickHandler, IEventSystemHandler
{
	public GameObject m_parent;

	public Transform m_hudRoot;

	public NormalSceneActor m_chrObj;

	public GameObject m_obj;

	private float m_curPlayActionTime;

	private bool m_isPlayInteractAnimation;

	public ConfigDataEightDiagramLevelInfo ConfLevelInfo { get; protected set; }

	protected void Init(ConfigDataEightDiagramLevelInfo _1, GameObject _1, NormalSceneActor _1)
	{
		ConfLevelInfo = _1;
		m_parent = _1;
		m_chrObj = _1;
		m_animator = gameObject.GetComponent<Animator>();
		gameObject.SetLayer(LayerMask.NameToLayer("3DUI"));
		gameObject.transform.localPosition = Vector3.zero;
	}

	public static EightDiagramActor Create(ConfigDataEightDiagramLevelInfo _1, GameObject _1)
	{
		int num = 0;
		int _2 = 0;
		bool flag = EightDiagramUtils.IsLevelPass(_1.ID, ref _2);
		if (_2 > 0)
		{
			num = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_2).EyeCharacter;
		}
		Transform transform = null;
		NormalSceneActor normalSceneActor = null;
		if ((_2 > 0 && num > 0) & flag)
		{
			normalSceneActor = SceneActorUtility.CreateNormalSceneActor(num, 0, 0, _1.transform);
			transform = normalSceneActor.transform;
			transform.name = transform.name.Replace("(Clone)", "");
			transform.transform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, 0f));
		}
		else
		{
			string text = _1.OriginPrefab;
			if (flag)
			{
				text = _1.CompletePrefabNoAssist;
			}
			GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>(text);
			if (resource != null)
			{
				transform = GameObjectUtility.CreateObject(resource, _1.transform).transform;
			}
			else
			{
				transform = GameObject.CreatePrimitive(PrimitiveType.Capsule).transform;
				transform.gameObject.SetParent(_1);
			}
			transform.transform.localRotation = Quaternion.Euler(Vector3.zero);
		}
		transform.name = transform.name.Replace("(Clone)", "");
		transform.transform.localPosition = Vector3.zero;
		transform.transform.localScale = Vector3.one;
		EightDiagramActor eightDiagramActor = GameObjectUtility.AddControllerToGameObject<EightDiagramActor>(transform.gameObject);
		eightDiagramActor.Init(_1, _1, normalSceneActor);
		return eightDiagramActor;
	}

	public void Refresh()
	{
	}

	public void OnPointerClick(PointerEventData _1)
	{
		PointClick();
	}

	public override void Stop()
	{
		if (m_chrObj != null)
		{
			m_chrObj.UnInitialize();
			SceneActorUtility.DespawnTransform(m_chrObj.transform);
		}
		m_chrObj = null;
		Object.DestroyImmediate(gameObject);
	}

	public virtual void PointClick()
	{
		m_isPlayInteractAnimation = true;
		Singleton<EventManager>.Instance._0024vNb(EventID.EightDiagram_Actor_Click);
	}

	protected override void OnTick()
	{
		base.OnTick();
	}

	public virtual Transform HudRoot()
	{
		return gameObject.transform;
	}
}
