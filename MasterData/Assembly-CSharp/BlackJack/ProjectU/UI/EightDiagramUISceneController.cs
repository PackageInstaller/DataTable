using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Scene;
using Google.Protobuf.Collections;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class EightDiagramUISceneController : UIControllerBase
{
	private ConfigDataEightDiagramEntryInfo m_entryInfo;

	public UnitySceneLayer m_sceneLayer;

	public CampCamera mCameraCtrl;

	public GameObject mCameraCtrlObj;

	private List<EightDiagramActor> m_actors = new List<EightDiagramActor>();

	private List<GameObject> m_dummyObj = new List<GameObject>();

	public BattleSceneOverlay m_sceneOverlay;

	[AutoBind("./Camera", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_camera;

	[AutoBind("./PlatformRoot", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_platformRoot;

	public Camera CampCamera { get; private set; }

	public void Init(ConfigDataEightDiagramEntryInfo _1)
	{
		m_entryInfo = _1;
		InitRoot();
		if (mCameraCtrlObj != null)
		{
			mCameraCtrl = new CampCamera(mCameraCtrlObj);
			mCameraCtrl.Init();
		}
		OnInit();
	}

	public void Tick()
	{
		if (mCameraCtrl != null)
		{
			mCameraCtrl.Tick(Time.deltaTime);
		}
	}

	private void InitRoot()
	{
		for (int i = 0; i < m_platformRoot.transform.childCount; i++)
		{
			m_dummyObj.Add(m_platformRoot.transform.GetChild(i).gameObject);
		}
	}

	private void OnInit()
	{
	}

	public void UpdateChars()
	{
		foreach (EightDiagramActor actor in m_actors)
		{
			actor.Stop();
		}
		m_actors.Clear();
		RepeatedField<int> levelList = m_entryInfo.LevelList;
		for (int i = 0; i < m_dummyObj.Count; i++)
		{
			EightDiagramActor item = EightDiagramActor.Create(ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(levelList.get_Item(i)), m_dummyObj.get_Item(i));
			m_actors.Add(item);
		}
	}

	public void AdjustActorPos(List<EightDiagramEntryBtnUICtrl> _1)
	{
		if (m_actors.Count == 0)
		{
			return;
		}
		Camera componentInParent = _1.get_Item(0).GetComponentInParent<Camera>();
		if (componentInParent == null)
		{
			Debug.LogError("in the AdjustActorPos , get camera error !");
			return;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			GameObject gameObject = _1.get_Item(i).gameObject;
			EightDiagramActor valueSafely = m_actors.GetValueSafely(i);
			Vector3 position = componentInParent.WorldToScreenPoint(gameObject.transform.position);
			Vector3 vector = CampCamera.ScreenToWorldPoint(position);
			valueSafely.transform.position = new Vector3(vector.x, valueSafely.transform.position.y, valueSafely.transform.position.z);
		}
	}
}
