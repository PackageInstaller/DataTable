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

	public void UpdateModel(ConfigDataULRBoxOtherInfo _1)
	{
		m_mainStateController.SetToUIStateExtra("Show");
		ClearActor();
		m_actorIns = AddActor(_1);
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

	private GameObject AddActor(ConfigDataULRBoxOtherInfo _1)
	{
		if (_1 == null || string.IsNullOrEmpty(_1.BoxAsset))
		{
			Debug.LogError("in the AddActor , confBox is null !");
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
			gameObject.transform.SetParent(m_actorDummy.transform, worldPositionStays: false);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.SetLayer(LayerMask.NameToLayer("3DUI"));
			return gameObject;
		}
		GameObject gameObject2 = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(_1.BoxAsset), m_actorDummy);
		gameObject2.SetLayer(LayerMask.NameToLayer("3DUI"));
		return gameObject2;
	}

	private NormalSceneActor AddActor(int _1, int _1, int _1, Transform _1)
	{
		NormalSceneActor normalSceneActor = SceneActorUtility.CreateNormalSceneActor(_1, _1, _1, _1);
		normalSceneActor.gameObject.SetLayer(LayerMask.NameToLayer("3DUI"));
		normalSceneActor.transform.localPosition = Vector3.zero;
		normalSceneActor.transform.localRotation = Quaternion.Euler(Vector3.zero);
		normalSceneActor.SetStandByEnable(_1: true);
		UIUtility.SetColliderEnable(normalSceneActor.gameObject, _1: false);
		return normalSceneActor;
	}

	public void AdjustActorPos(GameObject _1)
	{
		if (!(m_actorIns == null) && !(_1 == null))
		{
			Camera componentInParent = _1.GetComponentInParent<Camera>();
			if (componentInParent == null)
			{
				Debug.LogError("in the AdjustActorPos , get camera error !");
				return;
			}
			Vector3 position = componentInParent.WorldToScreenPoint(_1.transform.position);
			m_camera.ScreenToWorldPoint(position);
		}
	}

	public void UpdateRaoation(Vector3 _1)
	{
		Quaternion localRotation = Quaternion.Euler(0f, m_actorIns.transform.localEulerAngles.y - _1.x * m_deltRotation, 0f);
		m_actorIns.transform.localRotation = localRotation;
	}
}
