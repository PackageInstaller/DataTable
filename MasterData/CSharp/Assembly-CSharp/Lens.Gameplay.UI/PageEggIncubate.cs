using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cinemachine;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageEggIncubate")]
public class PageEggIncubate : Page, ICheckable
{
	private const string BTN_SKIP = "btn_Skip";

	private LButtonBinderWrap<UnityAction> m_btnSkip;

	private const string MODULE_INJECTION_TRANS = "moduleInjectionTrans";

	private const string MODULE_INCUBATE_TRANS = "moduleIncubateTrans";

	private RectTransform m_moduleInjectionTrans;

	private RectTransform m_moduleIncubateTrans;

	private int m_entryNum;

	private ModuleEggIncubate m_moduleIncubate;

	private ModuleEggInjection m_moduleInjection;

	private LPrefabContainer m_heroMain;

	private ModelControl m_modelCtrl;

	private AvatarController m_avatarCtrl;

	private PlayableAnimator m_avatarAnim;

	private AvatarData m_tempAvatarData;

	private AvatarData m_initAvatarData;

	private string[] loadStateNames = new string[1] { "Idle" };

	private CinemachineVirtualCamera m_camRemote;

	private CinemachineVirtualCamera m_camNear;

	private CinemachineMixingCamera m_camMix;

	private ulong m_petGuid;

	private int m_eggUid;

	private Action m_closeCallback;

	public int entryNum => m_entryNum;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleInjectionTrans = bind.GetComponent<RectTransform>("moduleInjectionTrans");
		m_moduleIncubateTrans = bind.GetComponent<RectTransform>("moduleIncubateTrans");
		m_btnSkip = new LButtonBinderWrap<UnityAction>("btn_Skip", bind);
	}

	public override void Created()
	{
		UISceneManager.SetSceneVisible();
		m_entryNum = 3;
		m_btnSkip.Add = onClickSkip;
		if (m_moduleIncubateTrans != null)
		{
			m_moduleIncubate = AddModule<ModuleEggIncubate, GameObject>(this, m_moduleIncubateTrans.gameObject);
		}
		if (m_moduleInjectionTrans != null)
		{
			m_moduleInjection = AddModule<ModuleEggInjection, GameObject>(this, m_moduleInjectionTrans.gameObject);
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options is LuaUIOptions luaUIOptions)
		{
			if (luaUIOptions.table != null && luaUIOptions.table.ContainsKey("eggUid"))
			{
				m_eggUid = luaUIOptions.Get<int>("eggUid");
			}
			if (luaUIOptions.table != null && luaUIOptions.table.ContainsKey("closeCallback"))
			{
				m_closeCallback = luaUIOptions.Get<Action>("closeCallback");
			}
		}
		Canvas component = bind.GetComponent<Canvas>("SceneNode");
		component.transform.parent = null;
		component.worldCamera = CameraManager.mainCamera;
		component.transform.localScale = Vector3.one;
		component.transform.position = UIManager.SceneLoadDefaultPosition;
		InitCam();
		InitModel();
		Dictionary<ulong, PetData> ownPetDic = StoreManager.GetStore<PetStore>().GetOwnPetDic();
		if (ownPetDic.Count > 0)
		{
			PetData petData = ownPetDic.Values.First();
			m_petGuid = petData.guid;
		}
		Go2Stage(EIncubateStage.Injection);
	}

	private void InitCam()
	{
		m_camRemote = bind.GetComponent<CinemachineVirtualCamera>("camRemoteGirl");
		m_camNear = bind.GetComponent<CinemachineVirtualCamera>("camNearGirl");
		m_camMix = bind.GetComponent<CinemachineMixingCamera>("camMixGirl");
		m_camMix.SetWeight(m_camRemote, 0f);
		m_camMix.SetWeight(m_camNear, 10f);
	}

	private void InitModel()
	{
		string prefabName = TDGameTable.QueryString(ConstType.AVATAR_PREFAB_PATH_FEMALE);
		m_heroMain = bind.GetComponent<LPrefabContainer>("HeroMain");
		m_heroMain.prefabName = prefabName;
		m_heroMain.euler = Vector3.zero;
		m_modelCtrl = m_heroMain.prefab.GetComponent<ModelControl>();
		BiologyAvatar component = m_modelCtrl.transform.GetChild(0).GetComponent<BiologyAvatar>();
		component.isSync = true;
		component.UsePreviewLevel();
		m_initAvatarData = AzurWorld.avatarMgr.GetSelfData();
		if (m_initAvatarData.Sex != 2)
		{
			m_initAvatarData = AzurWorld.avatarMgr.GetDefaultData(2);
		}
		m_tempAvatarData = m_initAvatarData.Clone();
		int defaultHeroId = GameUtil.GetDefaultHeroId(DataConst.SexType.female);
		m_avatarCtrl = AzurWorld.avatarMgr.SetAvatarUIPreviewWithLoadStateNames(m_modelCtrl, m_tempAvatarData, defaultHeroId, loadStateNames);
		m_avatarAnim = component.GetComponent<PlayableAnimator>();
		m_avatarAnim.Play("Idle");
		m_avatarAnim.updateMode = PlayableAnimator.UpdateMode.Normal;
	}

	public bool Check(UIOptions options)
	{
		return true;
	}

	public override void OnClose()
	{
		bind.GetComponent<Canvas>("SceneNode").transform.parent = gameObject.transform;
		m_closeCallback = null;
		AzurWorld.avatarMgr.ReleaseAvatarController(m_avatarCtrl);
		m_avatarCtrl = null;
		m_avatarAnim = null;
		m_modelCtrl = null;
		m_initAvatarData = null;
		m_tempAvatarData = null;
		base.OnClose();
	}

	public override void Destroy()
	{
		base.Destroy();
		UISceneManager.SetSceneVisible();
	}

	private void onClickSkip()
	{
		Go2Stage(EIncubateStage.GetPet);
	}

	public void Go2Stage(EIncubateStage stage)
	{
		switch (stage)
		{
		case EIncubateStage.Injection:
			if (m_moduleIncubate != null)
			{
				m_moduleIncubate.gameObject.SetActive(value: false);
			}
			if (m_moduleInjection != null)
			{
				m_moduleInjection.gameObject.SetActive(value: true);
				m_moduleInjection.initEggIncubate(m_entryNum);
			}
			break;
		case EIncubateStage.Incubate:
			if (m_moduleIncubate != null)
			{
				m_moduleIncubate.gameObject.SetActive(value: true);
				m_moduleIncubate.initEggIncubate(m_petGuid);
			}
			if (m_moduleInjection != null)
			{
				m_moduleInjection.gameObject.SetActive(value: false);
			}
			break;
		case EIncubateStage.GetPet:
			m_closeCallback?.Invoke();
			UIManager.Close(name);
			break;
		}
	}
}
