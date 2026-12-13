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
		RefreshState(_1: true);
		m_fShowUITimer = 0f;
		PlayerContext.GamePlayer._0024kOd(OnItemGet, ItemType.ItemType_Material, 0);
		Singleton<EventManager>.Instance._0024qNb(EventID.WorldMap_OnPetChg, WorldPetChg);
	}

	public override void Destroy()
	{
		base.Destroy();
		PlayerContext.GamePlayer._0024KOd(OnItemGet, ItemType.ItemType_Material, 0);
		Singleton<EventManager>.Instance._0024SNb(EventID.WorldMap_OnPetChg, WorldPetChg);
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

	public override bool CreateCharacter(ConfigDataCharacterRefreshInCamp _1, ConfigDataCharacterInCamp _1, bool _1)
	{
		bool result = base.CreateCharacter(_1, _1, _1);
		CreateModelByPet();
		return result;
	}

	public void CreateModelByPet()
	{
		int num = PlayerContext.GamePlayer._0024JID();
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
			ChrObj.SetActiveSafely(_1: true);
		}
		m_bcharState = true;
		if (!SwitchModel(false, false))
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

	public override void Show(bool _1)
	{
		if (m_replaceModel == null)
		{
			base.Show(_1);
			return;
		}
		ChrObj.SetActiveSafely(_1: false);
		bool activeSelf = m_replaceModel.gameObject.activeSelf;
		m_replaceModel.SetActiveSafely(_1);
		if ((activeSelf != _1) & _1)
		{
			PlayAnimation(m_chrParent.StayAnimation, _1: false);
		}
		if (Hud != null)
		{
			Hud.SetActiveSafely(_1);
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

	private void OnItemGet(BagItem _1)
	{
		RefreshState(_1: false);
	}

	public override void OnInteraction()
	{
		if (!CampMapTask.Instance.CanInteractionWithScene(_1: true))
		{
			return;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Halloween, _1: false))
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
			CampMapTask.Instance.LockInteraction(_1: true);
			UIManager.Instance.GlobalUIInputEnable(s_strUILockName, _1: false);
			m_fShowUITimer = 0.5f;
			SwitchModel(true, true);
			m_ActionOnEndChangeMdl = OpenDlgListTask;
		}
		else
		{
			OpenDlgListTask();
		}
	}

	public override void OnDlgSelectRet(int _1)
	{
		m_icharStateSwitch = 0;
		OnSelectOpe(_1);
		if (m_icharStateSwitch >= 0)
		{
			SwitchModel(m_icharStateSwitch != 0);
		}
	}

	public override void StartOpeDialog(int _1)
	{
		if (SwitchModel(true, true))
		{
			CampMapTask.Instance.LockInteraction(_1: true);
			UIManager.Instance.GlobalUIInputEnable(s_strUILockName, _1: false);
			m_fShowUITimer = 0.5f;
			m_ActionOnEndChangeMdl = () =>
			{
				OpenDlg(_1);
			};
		}
		else
		{
			OpenDlg(_1);
		}
		m_icharStateSwitch = -1;
	}

	public void OpenDlg(int _1)
	{
		DialogUITask.StartDialogUITask(_1, DialogCallType.Normal, OnDlgEnd);
	}

	public void OnDlgEnd(int _1)
	{
		SwitchModel(false, true);
		OnOperationEnd(_1);
	}

	public void OpenDlgListTask()
	{
		CampMapTask.Instance.StartDlgListTask(this);
	}

	public void StartOpenDreamSealUI()
	{
		if (m_replaceModel != null)
		{
			CampMapTask.Instance.LockInteraction(_1: true);
			UIManager.Instance.GlobalUIInputEnable(s_strUILockName, _1: false);
			m_fShowUITimer = 0.5f;
			SwitchModel(true, true);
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
			SwitchModel(false, true);
		});
	}

	public bool SwitchModel(bool _1, bool _1 = false)
	{
		if (m_replaceModel == null)
		{
			return false;
		}
		if (m_bcharState == _1)
		{
			return false;
		}
		m_bcharState = _1;
		if (_1)
		{
			m_goSfx.SetActiveSafely(_1: false);
			m_chrParent.StartCoroutine(CoSwitchModle(_1));
		}
		else
		{
			m_goSfx.SetActiveSafely(_1: false);
			if (ChrObj != null)
			{
				ChrObj.SetActiveSafely(_1);
			}
			if (m_replaceModel != null)
			{
				m_replaceModel.SetActive(!_1);
			}
			PlayAnimation(null, _1: false);
			RefreshModelHudRoot();
		}
		return true;
	}

	private IEnumerator CoSwitchModle(bool _1)
	{
		if (_1)
		{
			if (m_replaceModel != null)
			{
				m_replaceModel.SetActive(value: false);
			}
		}
		else if (ChrObj != null)
		{
			ChrObj.SetActiveSafely(_1: false);
		}
		if (m_goSfx != null)
		{
			m_goSfx.SetActiveSafely(_1: true);
		}
		yield return new WaitForSeconds(0.3f);
		if (!_1)
		{
			if (m_replaceModel != null)
			{
				m_replaceModel.SetActive(value: true);
			}
		}
		else if (ChrObj != null)
		{
			ChrObj.SetActiveSafely(_1: true);
		}
		PlayAnimation(null, _1: false);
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
			if (!PlayerContext.GamePlayer._0024uxd().Contains(item.Value.ID) && PlayerContext.GamePlayer._0024jhD<BagItem>(ItemType.ItemType_Material, item.Value.NeedItemId) != null)
			{
				return true;
			}
		}
		return false;
	}

	public override void Update(float _1)
	{
		base.Update(_1);
		m_fRefreshTimer += _1;
		if (m_fRefreshTimer > 5f)
		{
			RefreshState(_1: false);
			m_fRefreshTimer = 0f;
		}
		if (!(m_fShowUITimer > 0f))
		{
			return;
		}
		m_fShowUITimer -= _1;
		if (m_fShowUITimer <= 0f)
		{
			UIManager.Instance.GlobalUIInputEnable(s_strUILockName, _1: true);
			CampMapTask.Instance.LockInteraction(_1: false);
			if (m_ActionOnEndChangeMdl != null)
			{
				m_ActionOnEndChangeMdl();
			}
		}
	}

	public void RefreshState(bool _1)
	{
		bool flag = CheckHasActiveDreamLevel();
		if (_1 || flag != m_bcurActiveState)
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
				m_hudUI.StartShow(_1: false);
			}
		}
	}
}
