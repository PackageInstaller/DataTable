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

	protected void Init(ConfigDataEightDiagramLevelInfo p1, GameObject p2, NormalSceneActor p3)
	{
		ConfLevelInfo = p1;
		m_parent = p2;
		m_chrObj = p3;
		m_animator = gameObject.GetComponent<Animator>();
		gameObject.SetLayer(LayerMask.NameToLayer("3DUI"));
		gameObject.transform.localPosition = Vector3.zero;
	}

	public static EightDiagramActor Create(ConfigDataEightDiagramLevelInfo p1, GameObject p2)
	{
		int num = 0;
		int p3 = 0;
		bool flag = EightDiagramUtils.IsLevelPass(p1.ID, ref p3);
		if (p3 > 0)
		{
			num = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(p3).EyeCharacter;
		}
		Transform transform = null;
		NormalSceneActor normalSceneActor = null;
		if ((p3 > 0 && num > 0) & flag)
		{
			normalSceneActor = SceneActorUtility.CreateNormalSceneActor(num, 0, 0, p2.transform);
			transform = normalSceneActor.transform;
			transform.name = transform.name.Replace("(Clone)", "");
			transform.transform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, 0f));
		}
		else
		{
			string p4 = p1.OriginPrefab;
			if (flag)
			{
				p4 = p1.CompletePrefabNoAssist;
			}
			GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>(p4);
			if (resource != null)
			{
				transform = GameObjectUtility.CreateObject(resource, p2.transform).transform;
			}
			else
			{
				transform = GameObject.CreatePrimitive(PrimitiveType.Capsule).transform;
				transform.gameObject.SetParent(p2);
			}
			transform.transform.localRotation = Quaternion.Euler(Vector3.zero);
		}
		transform.name = transform.name.Replace("(Clone)", "");
		transform.transform.localPosition = Vector3.zero;
		transform.transform.localScale = Vector3.one;
		EightDiagramActor eightDiagramActor = GameObjectUtility.AddControllerToGameObject<EightDiagramActor>(transform.gameObject);
		eightDiagramActor.Init(p1, p2, normalSceneActor);
		return eightDiagramActor;
	}

	public void Refresh()
	{
	}

	public void OnPointerClick(PointerEventData p1)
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
		Singleton<EventManager>.Instance._0024bOb(EventID.EightDiagram_Actor_Click);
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
