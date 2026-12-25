using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ULRCollectUnLock3DUICtrl : UIControllerBase
{
	public float m_deltRotation = 0.5f;

	private GameObject m_actorIns;

	private float m_dajPos;

	[AutoBind("./Camera", AutoBindAttribute.InitState.NotInit, false)]
	protected Camera m_camera;

	[AutoBind("./Camera", AutoBindAttribute.InitState.NotInit, false)]
	protected BattleSceneOverlay m_sceneOverlay;

	[AutoBind("./PlatformRoot/Dummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_actorDummy;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	public void UpdateModel(ConfigDataULRBoxOtherInfo p1)
	{
		m_mainStateController.SetToUIStateExtra("Show");
		ClearActor();
		m_actorIns = AddActor(p1);
		m_sceneOverlay.UpdateSceneGlobalParam();
	}

	private void ClearActor()
	{
		if (m_actorIns != null)
		{
			Object.DestroyImmediate(m_actorIns);
			m_actorIns = null;
		}
	}

	public override void Clear()
	{
		base.Clear();
		ClearActor();
	}

	private GameObject AddActor(ConfigDataULRBoxOtherInfo p1)
	{
		if (p1 == null || string.IsNullOrEmpty(p1.BoxAsset))
		{
			Debug.LogError("in the AddActor , confBox is null !");
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
			gameObject.transform.SetParent(m_actorDummy.transform, worldPositionStays: false);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.SetLayer(LayerMask.NameToLayer("3DUI"));
			return gameObject;
		}
		GameObject gameObject2 = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(p1.BoxAsset), m_actorDummy);
		gameObject2.SetLayer(LayerMask.NameToLayer("3DUI"));
		return gameObject2;
	}

	private NormalSceneActor AddActor(int p1, int p2, int p3, Transform p4)
	{
		NormalSceneActor normalSceneActor = SceneActorUtility.CreateNormalSceneActor(p1, p3, p2, p4);
		normalSceneActor.gameObject.SetLayer(LayerMask.NameToLayer("3DUI"));
		normalSceneActor.transform.localPosition = Vector3.zero;
		normalSceneActor.transform.localRotation = Quaternion.Euler(Vector3.zero);
		normalSceneActor.SetStandByEnable(p1: true);
		UIUtility.SetColliderEnable(normalSceneActor.gameObject, p2: false);
		return normalSceneActor;
	}

	public void AdjustActorPos(GameObject p1)
	{
		if (!(m_actorIns == null) && !(p1 == null))
		{
			Camera componentInParent = p1.GetComponentInParent<Camera>();
			if (componentInParent == null)
			{
				Debug.LogError("in the AdjustActorPos , get camera error !");
				return;
			}
			Vector3 position = componentInParent.WorldToScreenPoint(p1.transform.position);
			m_camera.ScreenToWorldPoint(position);
		}
	}

	public void UpdateRaoation(Vector3 p1)
	{
		Quaternion localRotation = Quaternion.Euler(0f, m_actorIns.transform.localEulerAngles.y - p1.x * m_deltRotation, 0f);
		m_actorIns.transform.localRotation = localRotation;
	}
}
