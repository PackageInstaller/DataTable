using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FestivalSceneController : UIControllerBase
{
	public UnitySceneLayer m_sceneLayer;

	private List<NormalSceneActor> m_normalSceneActors = new List<NormalSceneActor>();

	private List<CharacterSlotSetting> m_charSlotSettings = new List<CharacterSlotSetting>();

	private NewCharacterManager m_newCharacterManager;

	public List<GameObject> m_dummysTra = new List<GameObject>();

	private List<FestivalSubEntryParam> m_funDescs = new List<FestivalSubEntryParam>();

	private GameObject m_petObj;

	public CampCamera mCameraCtrl;

	public CampTimeLinePlayer mTimelinePlayer = new CampTimeLinePlayer();

	public GameObject mCameraCtrlObj;

	public BattleSceneOverlay m_sceneOverlay;

	public GameObject DummyParent { get; private set; }

	public Camera CampCamera { get; private set; }

	public void Init(UnitySceneLayer _1)
	{
		m_funDescs.Clear();
		m_dummysTra.Clear();
		m_sceneLayer = _1;
		if (_1 != null)
		{
			foreach (GameObject unitySceneRootObj in _1.UnitySceneRootObjs)
			{
				if (unitySceneRootObj.name.Equals("CampMapCinemachineCamera"))
				{
					mCameraCtrlObj = unitySceneRootObj;
				}
				else if (unitySceneRootObj.name == "MainCamera")
				{
					CampCamera = unitySceneRootObj.GetComponent<Camera>();
					m_sceneOverlay = unitySceneRootObj.GetComponent<BattleSceneOverlay>();
					SceneUtility.IgnoreCameraCullMask(CampCamera);
				}
				else if (unitySceneRootObj.name == "GameFun")
				{
					UpdateGameFunObj(unitySceneRootObj);
				}
				else
				{
					if (!(unitySceneRootObj.name == "Char"))
					{
						continue;
					}
					DummyParent = unitySceneRootObj;
					unitySceneRootObj.GetChildren().ToList();
					if (unitySceneRootObj.GetChildren() == null && unitySceneRootObj.GetChildren().ToList().Count <= 0)
					{
						continue;
					}
					m_charSlotSettings = unitySceneRootObj.GetComponentsInChildren<CharacterSlotSetting>(includeInactive: true).ToList();
					foreach (GameObject child in unitySceneRootObj.GetChildren())
					{
						if (child.name.StartsWith("Dummy"))
						{
							m_dummysTra.Add(child);
						}
					}
				}
			}
		}
		if (mCameraCtrlObj != null)
		{
			mCameraCtrl = new CampCamera(mCameraCtrlObj);
			mCameraCtrl.Init();
		}
		m_newCharacterManager = new NewCharacterManager();
		m_newCharacterManager.Init(null, CampCamera);
		UpdateSlotSetting();
	}

	private void UpdateGameFunObj(GameObject _1)
	{
		IEnumerable<GameObject> children = _1.GetChildren();
		if (children == null)
		{
			return;
		}
		foreach (GameObject item in children)
		{
			FestivalSubEntryParam component = item.GetComponent<FestivalSubEntryParam>();
			if (component != null)
			{
				m_funDescs.Add(component);
			}
		}
	}

	public void Tick()
	{
		if (mCameraCtrl != null)
		{
			mCameraCtrl.Tick(Time.deltaTime);
		}
		if (m_newCharacterManager != null)
		{
			m_newCharacterManager.Update();
		}
	}

	private void UpdateSlotSetting()
	{
		if (m_charSlotSettings == null || m_charSlotSettings.Count == 0)
		{
			return;
		}
		foreach (CharacterSlotSetting charSlotSetting in m_charSlotSettings)
		{
			string animation = charSlotSetting.Animation;
			Animator componentInChildren = charSlotSetting.GetComponentInChildren<Animator>();
			if ((bool)componentInChildren)
			{
				componentInChildren.Play(animation);
			}
		}
	}

	public List<FestivalSubEntryParam> GetFunDesc()
	{
		return m_funDescs;
	}

	public void UpdateCharacter()
	{
		ClearActor();
		List<ReceiveWordInfo> list = GameStaticVar.gamePlayer._0024BpD().ToList();
		int num = 0;
		int num2 = GameStaticVar.gamePlayer._0024FpD();
		ConfigDataSpringFestivalInfo configDataSpringFestivalInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(num2);
		foreach (ReceiveWordInfo item2 in list)
		{
			if (num >= m_dummysTra.Count)
			{
				break;
			}
			if (item2.m_source == ReceiveWordSource.System && m_petObj == null)
			{
				m_petObj = AddPetObj(configDataSpringFestivalInfo.WordsAuspiciousShowPet, m_dummysTra.get_Item(num).transform);
				num++;
				continue;
			}
			UserSummary userById = FestivalStaticVar.GetUserById(item2.m_friendUserId);
			if (userById != null)
			{
				ConfigDataCharacterShowInfo characterShowInfoByHeadIcon = UIUtility.GetCharacterShowInfoByHeadIcon(userById.HeadIcon, userById.BattleShowIcon);
				NormalSceneActor item = AddActor(characterShowInfoByHeadIcon.OwnerCharId, characterShowInfoByHeadIcon.ID, 0, m_dummysTra.get_Item(num).transform);
				num++;
				m_normalSceneActors.Add(item);
			}
		}
	}

	public bool IsCameraMove()
	{
		if (mCameraCtrl == null)
		{
			return false;
		}
		return mCameraCtrl.IsSmoothZooming();
	}

	private void ClearActor()
	{
		foreach (NormalSceneActor normalSceneActor in m_normalSceneActors)
		{
			SceneActorUtility.RemoveNormalSceneActor(normalSceneActor);
		}
		m_normalSceneActors.Clear();
		m_newCharacterManager.RemoveAll();
		if (m_petObj != null)
		{
			Object.DestroyImmediate(m_petObj);
		}
	}

	private NormalSceneActor AddActor(int _1, int _1, int _1, Transform _1)
	{
		NormalSceneActor normalSceneActor = SceneActorUtility.CreateNormalSceneActor(_1, _1, _1, _1);
		normalSceneActor.transform.localPosition = Vector3.zero;
		normalSceneActor.transform.localRotation = Quaternion.Euler(Vector3.zero);
		normalSceneActor.SetStandByEnable(_1: true);
		UIUtility.SetColliderEnable(normalSceneActor.gameObject, _1: false);
		m_newCharacterManager.AddActor(_1, normalSceneActor);
		return normalSceneActor;
	}

	private GameObject AddPetObj(int _1, Transform _1)
	{
		ConfigDataPetInfo configDataPetInfo = ConfigDataLoader.Instance.GetConfigDataPetInfo(_1);
		if (configDataPetInfo == null || string.IsNullOrEmpty(configDataPetInfo.Mode))
		{
			return null;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(configDataPetInfo.Mode);
		if (asset == null)
		{
			return null;
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset);
		gameObject.transform.SetParent(_1, worldPositionStays: false);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		return gameObject;
	}
}
