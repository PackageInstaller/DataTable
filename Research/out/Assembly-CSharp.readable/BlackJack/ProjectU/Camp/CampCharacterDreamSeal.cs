using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using Cinemachine;
using UnityEngine;

namespace BlackJack.ProjectU.Camp;

public class CampCharacterDreamSeal : CampCharacter
{
	public Action m_ActionOnEndChangeMdl;

	public bool m_bcurActiveState;

	public float m_fRefreshTimer;

	public float m_fShowUITimer;

	public static string s_strUILockName = "CampCharacterDreamSeal";

	public bool m_bcharState;

	public int m_icharStateSwitch = -1;

	public GameObject m_replaceModel;

	public GameObject m_goSfx;

	public ConfigDataPetInfo m_petCfg;

	public override GameObject GetShowCharObj
	{
		get
		{
			if (m_replaceModel != null)
			{
				return m_replaceModel;
			}
			return base.GetShowCharObj;
		}
	}

	public bool ActiveState => m_bcurActiveState;

	protected override void Initial()
	{
		base.Initial();
		CinemachineVirtualCamera componentInChildren = ChrObj.GetComponentInChildren<CinemachineVirtualCamera>();
		if (componentInChildren != null)
		{
			componentInChildren.enabled = false;
		}
		RefreshState(p1: true);
		m_fShowUITimer = 0f;
		PlayerContext.GamePlayer._0024mPd(OnItemGet, ItemType.ItemType_Material, 0);
		Singleton<EventManager>.Instance._0024wob(EventID.WorldMap_OnPetChg, WorldPetChg);
	}

	public override void Destroy()
	{
		base.Destroy();
		PlayerContext.GamePlayer._0024MPd(OnItemGet, ItemType.ItemType_Material, 0);
		Singleton<EventManager>.Instance._0024Yob(EventID.WorldMap_OnPetChg, WorldPetChg);
		DestroyPetModel();
	}

	public void WorldPetChg()
	{
		CreateModelByPet();
	}

	public void DestroyPetModel()
	{
		if (m_replaceModel != null)
		{
			UnityEngine.Object.Destroy(m_replaceModel);
			m_replaceModel = null;
		}
		if (m_goSfx != null)
		{
			UnityEngine.Object.Destroy(m_goSfx);
			m_goSfx = null;
		}
	}

	public override bool CreateCharacter(ConfigDataCharacterRefreshInCamp p1, ConfigDataCharacterInCamp p2, bool p3)
	{
		bool result = base.CreateCharacter(p1, p2, p3);
		CreateModelByPet();
		return result;
	}

	public void CreateModelByPet()
	{
		int num = PlayerContext.GamePlayer._0024LJD();
		if (num > 0 && num != ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DefaultPetId))
		{
			ConfigDataPetInfo configDataPetInfo = ConfigDataLoader.Instance.GetConfigDataPetInfo(num);
			if (configDataPetInfo != null && !string.IsNullOrEmpty(configDataPetInfo.Mode) && (m_replaceModel == null || m_petCfg != configDataPetInfo))
			{
				if (m_replaceModel != null)
				{
					DestroyPetModel();
				}
				GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>(configDataPetInfo.Mode);
				if (resource != null)
				{
					m_replaceModel = GameObjectInstanteUtil.Instantiate(resource);
					m_replaceModel.transform.SetParent(m_chrParent.transform, worldPositionStays: false);
					m_petCfg = configDataPetInfo;
					GameObject resource2 = Singleton<LoaderManager>.Instance.GetResource<GameObject>(ConfigDataLoader.Instance.GetConfigDataConfigableConst(255).StringValue);
					if (resource2 != null)
					{
						m_goSfx = GameObjectInstanteUtil.Instantiate(resource2);
						m_goSfx.transform.SetParent(m_chrParent.transform, worldPositionStays: false);
					}
				}
			}
		}
		else
		{
			if (m_replaceModel != null)
			{
				DestroyPetModel();
			}
			m_petCfg = null;
		}
		if (ChrObj != null)
		{
			ChrObj.SetActiveSafely(p2: true);
		}
		m_bcharState = true;
		if (!SwitchModel(p1: false))
		{
			RefreshModelHudRoot();
		}
	}

	private void RefreshModelHudRoot()
	{
		m_hudRoot = null;
		GameObject gameObject;
		if (!m_bcharState && m_replaceModel != null)
		{
			gameObject = m_replaceModel;
		}
		else
		{
			gameObject = ((ChrObj != null) ? ChrObj.gameObject : null);
		}
		if (gameObject == null)
		{
			return;
		}
		CharacterBoneBinder component = gameObject.GetComponent<CharacterBoneBinder>();
		if (component != null)
		{
			m_hudRoot = component.Head;
		}
		if (m_hudRoot == null)
		{
			m_hudRoot = gameObject.transform.Find("HudRoot");
		}
		if (m_hudRoot == null)
		{
			GameObject gameObject2 = GameObjectUtility.FindChildGameObject_R(gameObject, "HudRoot");
			if (gameObject2 != null)
			{
				m_hudRoot = gameObject2.transform;
			}
		}
		if (m_hudRoot == null)
		{
			m_hudRoot = gameObject.transform;
		}
		if (Hud != null)
		{
			Hud.RefreshPositionImmediately();
		}
	}

	public override void Show(bool p1)
	{
		if (m_replaceModel == null)
		{
			base.Show(p1);
			return;
		}
		ChrObj.SetActiveSafely(p2: false);
		bool activeSelf = m_replaceModel.gameObject.activeSelf;
		m_replaceModel.SetActiveSafely(p1);
		if ((activeSelf != p1) & p1)
		{
			PlayAnimation(m_chrParent.StayAnimation, p2: false);
		}
		if (Hud != null)
		{
			Hud.SetActiveSafely(p1);
		}
	}

	protected override Animator GetAnimator()
	{
		if (m_replaceModel == null)
		{
			return base.GetAnimator();
		}
		return m_replaceModel.GetComponent<Animator>();
	}

	private void OnItemGet(BagItem p1)
	{
		RefreshState(p1: false);
	}

	public override void OnInteraction()
	{
		if (!CampMapTask.Instance.CanInteractionWithScene(p1: true))
		{
			return;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Halloween, p2: false))
		{
			base.OnInteraction();
			return;
		}
		if (m_availableOpes.Count > 0)
		{
			base.OnInteraction();
			return;
		}
		CinemachineVirtualCamera componentInChildren = ChrObj.GetComponentInChildren<CinemachineVirtualCamera>();
		if (componentInChildren != null)
		{
			componentInChildren.enabled = true;
		}
		StartOpenDreamSealUI();
	}

	protected override void ShowDlgListTask()
	{
		if (m_replaceModel != null)
		{
			CampMapTask.Instance.LockInteraction(p1: true);
			UIManager.Instance.GlobalUIInputEnable(s_strUILockName, p2: false);
			m_fShowUITimer = 0.5f;
			SwitchModel(p1: true, p2: true);
			m_ActionOnEndChangeMdl = OpenDlgListTask;
		}
		else
		{
			OpenDlgListTask();
		}
	}

	public override void OnDlgSelectRet(int p1)
	{
		m_icharStateSwitch = 0;
		OnSelectOpe(p1);
		if (m_icharStateSwitch >= 0)
		{
			SwitchModel(m_icharStateSwitch != 0);
		}
	}

	public override void StartOpeDialog(int p1)
	{
		if (SwitchModel(p1: true, p2: true))
		{
			CampMapTask.Instance.LockInteraction(p1: true);
			UIManager.Instance.GlobalUIInputEnable(s_strUILockName, p2: false);
			m_fShowUITimer = 0.5f;
			m_ActionOnEndChangeMdl = () =>
			{
				OpenDlg(p1);
			};
		}
		else
		{
			OpenDlg(p1);
		}
		m_icharStateSwitch = -1;
	}

	public void OpenDlg(int p1)
	{
		DialogUITask.StartDialogUITask(p1, DialogCallType.Normal, OnDlgEnd);
	}

	public void OnDlgEnd(int p1)
	{
		SwitchModel(p1: false, p2: true);
		OnOperationEnd(p1);
	}

	public void OpenDlgListTask()
	{
		CampMapTask.Instance.StartDlgListTask(this);
	}

	public void StartOpenDreamSealUI()
	{
		if (m_replaceModel != null)
		{
			CampMapTask.Instance.LockInteraction(p1: true);
			UIManager.Instance.GlobalUIInputEnable(s_strUILockName, p2: false);
			m_fShowUITimer = 0.5f;
			SwitchModel(p1: true, p2: true);
			m_ActionOnEndChangeMdl = OpenDreamSealUI;
		}
		else
		{
			OpenDreamSealUI();
		}
	}

	public void OpenDreamSealUI()
	{
		DreamSealUITask.StartUITask(null, () =>
		{
			CinemachineVirtualCamera componentInChildren = ChrObj.GetComponentInChildren<CinemachineVirtualCamera>();
			if (componentInChildren != null)
			{
				componentInChildren.enabled = false;
			}
			SwitchModel(p1: false, p2: true);
		});
	}

	public bool SwitchModel(bool p1, bool p2 = false)
	{
		if (m_replaceModel == null)
		{
			return false;
		}
		if (m_bcharState == p1)
		{
			return false;
		}
		m_bcharState = p1;
		if (p2)
		{
			m_goSfx.SetActiveSafely(p2: false);
			m_chrParent.StartCoroutine(CoSwitchModle(p1));
		}
		else
		{
			m_goSfx.SetActiveSafely(p2: false);
			if (ChrObj != null)
			{
				ChrObj.SetActiveSafely(p1);
			}
			if (m_replaceModel != null)
			{
				m_replaceModel.SetActive(!p1);
			}
			PlayAnimation(null, p2: false);
			RefreshModelHudRoot();
		}
		return true;
	}

	private IEnumerator CoSwitchModle(bool p1)
	{
		if (p1)
		{
			if (m_replaceModel != null)
			{
				m_replaceModel.SetActive(value: false);
			}
		}
		else if (ChrObj != null)
		{
			ChrObj.SetActiveSafely(p2: false);
		}
		if (m_goSfx != null)
		{
			m_goSfx.SetActiveSafely(p2: true);
		}
		yield return new WaitForSeconds(0.3f);
		if (!p1)
		{
			if (m_replaceModel != null)
			{
				m_replaceModel.SetActive(value: true);
			}
		}
		else if (ChrObj != null)
		{
			ChrObj.SetActiveSafely(p2: true);
		}
		PlayAnimation(null, p2: false);
		RefreshModelHudRoot();
	}

	public void ToActiveState()
	{
		m_bcurActiveState = true;
	}

	public void ToSleepState()
	{
		m_bcurActiveState = false;
	}

	public bool CheckHasActiveDreamLevel()
	{
		if (PlayerContext == null)
		{
			return false;
		}
		if (PlayerContext.GamePlayer == null)
		{
			return false;
		}
		foreach (KeyValuePair<int, ConfigDataHalloweenLevel> item in ConfigDataLoader.Instance.GetAllConfigDataHalloweenLevel())
		{
			if (!PlayerContext.GamePlayer._0024wyd().Contains(item.Value.ID) && PlayerContext.GamePlayer._0024liD<BagItem>(ItemType.ItemType_Material, item.Value.NeedItemId) != null)
			{
				return true;
			}
		}
		return false;
	}

	public override void Update(float p1)
	{
		base.Update(p1);
		m_fRefreshTimer += p1;
		if (m_fRefreshTimer > 5f)
		{
			RefreshState(p1: false);
			m_fRefreshTimer = 0f;
		}
		if (!(m_fShowUITimer > 0f))
		{
			return;
		}
		m_fShowUITimer -= p1;
		if (m_fShowUITimer <= 0f)
		{
			UIManager.Instance.GlobalUIInputEnable(s_strUILockName, p2: true);
			CampMapTask.Instance.LockInteraction(p1: false);
			if (m_ActionOnEndChangeMdl != null)
			{
				m_ActionOnEndChangeMdl();
			}
		}
	}

	public void RefreshState(bool p1)
	{
		bool flag = CheckHasActiveDreamLevel();
		if (p1 || flag != m_bcurActiveState)
		{
			if (flag)
			{
				ToActiveState();
			}
			else
			{
				ToSleepState();
			}
			if (m_hudUI != null)
			{
				m_hudUI.UpdateDialogHud();
				m_hudUI.StartShow(p1: false);
			}
		}
	}
}
