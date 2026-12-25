using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using EZ_Pooling;
using UnityEngine;

namespace BlackJack.ProjectU.Camp;

public class CampCharacter
{
	private CapsuleCollider mCollider;

	private int mCurSkinID;

	private List<int> m_RandomPopDlgMsg = new List<int>();

	private List<ConfigDataOperationInCamp> m_PopDlgMsg = new List<ConfigDataOperationInCamp>();

	public ConfigDataCharacterRefreshInCamp ConfRefresh;

	public ConfigDataCharacterInCamp Conf;

	public ConfigDataInteractAction CurPlayingAction;

	public GameObject mEffectObject;

	public float mEffectElapseTime;

	public float mCurPlayActionTime;

	public int mChrID;

	protected bool m_isInDoorCamp;

	public List<ConfigDataOperationInCamp> m_availableOpes = new List<ConfigDataOperationInCamp>();

	public ConfigDataOperationInCamp m_opeConf;

	public CampCharacterHud m_hudUI;

	public Transform m_hudRoot;

	public CharacterSlotSetting m_chrParent;

	public CharacterBoneBinder m_boneBinder;

	public NormalSceneActor ChrObj;

	public static int[] DlgPriority = new int[8] { 2, 300, 200, 50, 100, 1, 0, 1 };

	protected virtual string DefaultAnimation => "NormalIdle";

	public Transform HudRoot
	{
		get
		{
			if (ChrObj == null)
			{
				return null;
			}
			if (m_hudRoot == null)
			{
				if (ChrObj.isActiveAndEnabled)
				{
					CharacterBoneBinder boneBinder = ChrObj.BoneBinder;
					if (boneBinder != null)
					{
						m_hudRoot = boneBinder.Head;
					}
				}
				if (m_hudRoot == null)
				{
					m_hudRoot = GetShowCharObj.transform.Find("HudRoot");
					if (m_hudRoot == null)
					{
						GameObject gameObject = GameObjectUtility.FindChildGameObject_R(GetShowCharObj, "HudRoot");
						if (gameObject != null)
						{
							m_hudRoot = gameObject.transform;
						}
					}
				}
			}
			if (m_hudRoot == null)
			{
				m_hudRoot = ChrObj.transform;
			}
			return m_hudRoot;
		}
	}

	public int CharacterID => mChrID;

	public bool HasMainTaskDlg
	{
		get
		{
			if (m_availableOpes == null)
			{
				return false;
			}
			foreach (ConfigDataOperationInCamp availableOpe in m_availableOpes)
			{
				if (availableOpe.ShowType == DialogueShowTypeEnum.DialogueShowTypeEnum_Master)
				{
					return true;
				}
			}
			return false;
		}
	}

	public CampCharacterHud Hud
	{
		get
		{
			return m_hudUI;
		}
		set
		{
			m_hudUI = value;
			OnCurShowHudSet();
		}
	}

	public virtual List<int> PopMsgs => m_RandomPopDlgMsg;

	public virtual List<ConfigDataOperationInCamp> InteractPopMsgs => m_PopDlgMsg;

	public ConfigDataOperationInCamp OperationConf => m_opeConf;

	public List<ConfigDataOperationInCamp> AvailableOpes => m_availableOpes;

	public bool IsPlayInteractAction => CurPlayingAction != null;

	public ConfigDataCharacterInCamp Config => Conf;

	public virtual GameObject GetShowCharObj
	{
		get
		{
			if (ChrObj == null)
			{
				return null;
			}
			return ChrObj.gameObject;
		}
	}

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public void SetParent(CharacterSlotSetting p1)
	{
		m_chrParent = p1;
	}

	protected virtual int GetReplaceCharID(ConfigDataCharacterInCamp p1)
	{
		CharacterSlotParamSetting component = m_chrParent.GetComponent<CharacterSlotParamSetting>();
		if (component != null && p1 != null)
		{
			return component.GetReplaceCharID(p1.CharacterID);
		}
		return 0;
	}

	public virtual bool CreateCharacter(ConfigDataCharacterRefreshInCamp p1, ConfigDataCharacterInCamp p2, bool p3)
	{
		ConfRefresh = p1;
		if (ChrObj != null)
		{
			if (Conf == p2)
			{
				return true;
			}
			Destroy();
		}
		Conf = p2;
		m_PopDlgMsg.Clear();
		m_RandomPopDlgMsg.Clear();
		m_RandomPopDlgMsg.AddRange(Conf.DefRandomDialogueID);
		int replaceCharID = GetReplaceCharID(p2);
		mChrID = ((replaceCharID > 0) ? replaceCharID : p2.CharacterID);
		m_isInDoorCamp = p3;
		mCurSkinID = PlayerContext.GetSkinId(mChrID);
		Transform transform = SceneActorUtility.CreateNormalSceneActorGameObject(CharacterID, mCurSkinID, m_chrParent.transform, p4: true, p3);
		ChrObj = transform.gameObject.GetOrAddComponent<NormalSceneActor>();
		ChrObj.Initialize(mChrID, PlayerContext.GetWeaponGrade(mChrID), mCurSkinID);
		transform.localPosition = Vector3.zero;
		Initial();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.NewCharacterManager.AddActor(CharacterID, ChrObj);
		}
		return ChrObj != null;
	}

	public bool CreateCharacterByID(int p1, bool p2)
	{
		int num = p1;
		CharacterSlotParamSetting component = m_chrParent.GetComponent<CharacterSlotParamSetting>();
		if (component != null)
		{
			num = component.GetReplaceCharID(p1);
		}
		if (ChrObj != null)
		{
			if (mChrID == num)
			{
				return true;
			}
			Destroy();
		}
		m_isInDoorCamp = p2;
		mChrID = num;
		mCurSkinID = PlayerContext.GetSkinId(CharacterID);
		Transform transform = SceneActorUtility.CreateNormalSceneActorGameObject(CharacterID, mCurSkinID, m_chrParent.transform, p4: true, p2);
		ChrObj = transform.gameObject.GetOrAddComponent<NormalSceneActor>();
		ChrObj.Initialize(mChrID, PlayerContext.GetWeaponGrade(mChrID), mCurSkinID);
		transform.localPosition = Vector3.zero;
		Initial();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.NewCharacterManager.AddActor(CharacterID, ChrObj);
		}
		return ChrObj != null;
	}

	public void UpdateCharacter()
	{
		DestroyChrObj();
		mCurSkinID = PlayerContext.GetSkinId(CharacterID);
		Transform transform = SceneActorUtility.CreateNormalSceneActorGameObject(CharacterID, mCurSkinID, m_chrParent.transform, p4: true, m_isInDoorCamp);
		ChrObj = transform.gameObject.GetOrAddComponent<NormalSceneActor>();
		ChrObj.Initialize(mChrID, PlayerContext.GetWeaponGrade(mChrID), mCurSkinID);
		transform.localPosition = Vector3.zero;
		m_hudRoot = null;
		if (ChrObj != null)
		{
			m_boneBinder = ChrObj.GetComponent<CharacterBoneBinder>();
			mCollider = ChrObj.GetComponentInChildren<CapsuleCollider>();
			ChrObj.gameObject.SetLayer(LayerMask.NameToLayer("Character"));
			if (mCollider != null)
			{
				mCollider.enabled = true;
			}
			PlayAnimation(m_chrParent.StayAnimation, p2: false);
		}
	}

	protected virtual void Initial()
	{
		m_hudRoot = null;
		m_opeConf = null;
		m_availableOpes.Clear();
		if (ChrObj != null)
		{
			m_boneBinder = ChrObj.GetComponent<CharacterBoneBinder>();
			mCollider = ChrObj.GetComponentInChildren<CapsuleCollider>();
			ChrObj.gameObject.SetLayer(LayerMask.NameToLayer("Character"));
			if (mCollider != null)
			{
				mCollider.enabled = true;
			}
		}
	}

	public void DestroyChrObj()
	{
		ClearBinder();
		if (ChrObj != null)
		{
			ChrObj.UnInitialize();
			SceneActorUtility.DespawnTransform(ChrObj.transform);
			if (CampMapTask.IsActive)
			{
				CampMapTask.Instance.NewCharacterManager.RemoveActor(CharacterID);
			}
		}
		ChrObj = null;
	}

	public virtual void Destroy()
	{
		DestroyChrObj();
	}

	public virtual void Sleep()
	{
	}

	private void SortDlgs()
	{
		m_PopDlgMsg.Sort((ConfigDataOperationInCamp p1, ConfigDataOperationInCamp p2) =>
		{
			int num = 0;
			int num2 = 0;
			if ((int)p2.ShowType < DlgPriority.Length)
			{
				num = DlgPriority[(int)p2.ShowType];
			}
			if ((int)p1.ShowType < DlgPriority.Length)
			{
				num2 = DlgPriority[(int)p1.ShowType];
			}
			return num - num2;
		});
		m_availableOpes.Sort((ConfigDataOperationInCamp p1, ConfigDataOperationInCamp p2) =>
		{
			int num = 0;
			int num2 = 0;
			if ((int)p2.ShowType < DlgPriority.Length)
			{
				num = DlgPriority[(int)p2.ShowType];
			}
			if ((int)p1.ShowType < DlgPriority.Length)
			{
				num2 = DlgPriority[(int)p1.ShowType];
			}
			return num - num2;
		});
		if (m_availableOpes.Count > 0)
		{
			m_opeConf = m_availableOpes.get_Item(0);
		}
	}

	public virtual void RefreshDialogue()
	{
		m_opeConf = null;
		if (Conf == null)
		{
			return;
		}
		m_availableOpes.Clear();
		if (Conf.OperationIDs.Count > 0)
		{
			for (int i = 0; i < Conf.OperationIDs.Count; i++)
			{
				if (m_chrParent.IsValid(8))
				{
					ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(Conf.OperationIDs.get_Item(i));
					if (configDataOperationInCamp != null)
					{
						m_availableOpes.Add(configDataOperationInCamp);
					}
				}
				else
				{
					if (!PlayerContext.GamePlayer._0024YmD(Conf.ID, Conf.OperationIDs.get_Item(i), out var _))
					{
						continue;
					}
					ConfigDataOperationInCamp configDataOperationInCamp2 = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(Conf.OperationIDs.get_Item(i));
					if (configDataOperationInCamp2 != null)
					{
						if (configDataOperationInCamp2.ShowType != DialogueShowTypeEnum.DialogueShowTypeEnum_Bubble)
						{
							m_availableOpes.Add(configDataOperationInCamp2);
						}
						else
						{
							m_PopDlgMsg.Add(configDataOperationInCamp2);
						}
					}
				}
			}
		}
		SortDlgs();
	}

	public void RefreshDialogueTest()
	{
		m_opeConf = null;
		if (Conf == null)
		{
			return;
		}
		m_availableOpes.Clear();
		if (Conf.OperationIDs.Count > 0)
		{
			for (int i = 0; i < Conf.OperationIDs.Count; i++)
			{
				if (m_chrParent.IsValid(8))
				{
					ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(Conf.OperationIDs.get_Item(i));
					if (configDataOperationInCamp != null)
					{
						m_availableOpes.Add(configDataOperationInCamp);
					}
				}
				else
				{
					ConfigDataOperationInCamp configDataOperationInCamp2 = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(Conf.OperationIDs.get_Item(i));
					if (configDataOperationInCamp2 != null)
					{
						m_availableOpes.Add(configDataOperationInCamp2);
					}
				}
			}
		}
		SortDlgs();
	}

	protected virtual Animator GetAnimator()
	{
		if (ChrObj == null)
		{
			return null;
		}
		return ChrObj.GetComponent<Animator>();
	}

	public float PlayAnimation(string p1, bool p2 = true)
	{
		if (ChrObj == null)
		{
			return 0f;
		}
		AudioManager4Wwise.Instance.GetProvider().StopSound(ChrObj.gameObject, "", 100);
		Animator animator = GetAnimator();
		if (animator == null)
		{
			return 0f;
		}
		if (string.IsNullOrEmpty(p1))
		{
			OnAnimationChange(DefaultAnimation);
		}
		else
		{
			OnAnimationChange(p1);
		}
		if (p2)
		{
			if (string.IsNullOrEmpty(p1))
			{
				animator.CrossFade(DefaultAnimation, 0.2f);
			}
			else
			{
				animator.CrossFade(p1, 0.2f);
			}
			animator.Update(0f);
			return animator.GetNextAnimatorStateInfo(0).length;
		}
		if (string.IsNullOrEmpty(p1))
		{
			animator.Play(DefaultAnimation);
		}
		else
		{
			animator.Play(p1);
		}
		return animator.GetCurrentAnimatorStateInfo(0).length;
	}

	public void PlayMorphAnimation(string p1)
	{
		if (!(ChrObj == null))
		{
			ActorMorphAnimator componentInChildren = ChrObj.GetComponentInChildren<ActorMorphAnimator>();
			if (!(componentInChildren == null))
			{
				componentInChildren.Play(p1, 0.2f);
			}
		}
	}

	public void SetAnimationStateParam(string p1)
	{
		if (!(ChrObj == null))
		{
			Animator component = ChrObj.GetComponent<Animator>();
			if (!(component == null))
			{
				component.SetTrigger(p1);
			}
		}
	}

	public virtual void OnInteraction()
	{
		if (!CampMapTask.Instance.CanInteractionWithScene(p1: true))
		{
			return;
		}
		CampMapTask.Instance.HideFocusUI();
		if (Config != null && Config.ID == 995003)
		{
			Singleton<SDKProxy>.Instance.Event(131);
		}
		if (m_opeConf != null && m_availableOpes.Count == 1)
		{
			OnSelectOpe(0);
			return;
		}
		if (m_availableOpes.Count > 0)
		{
			if (m_availableOpes.get_Item(0).ShowType == DialogueShowTypeEnum.DialogueShowTypeEnum_Master || m_availableOpes.get_Item(0).ShowType == DialogueShowTypeEnum.DialogueShowTypeEnum_Branch || m_availableOpes.get_Item(0).ShowType == DialogueShowTypeEnum.DialogueShowTypeEnum_Think)
			{
				OnSelectOpe(0);
			}
			else
			{
				ShowDlgListTask();
			}
			return;
		}
		if (m_hudUI != null && m_hudUI.NeedShowPopMsg)
		{
			CampMapTask.Instance.HudUITask.ShowInteractPopMsg(this);
		}
		if (!m_chrParent.IsMoving)
		{
			TriggerInteractAction();
		}
	}

	protected virtual void ShowDlgListTask()
	{
		CampMapTask.Instance.StartDlgListTask(this);
	}

	public void StopEffect()
	{
		if (m_hudUI != null && !m_chrParent.IsMoving)
		{
			m_hudUI.Show(p1: true);
		}
		if (mEffectObject != null)
		{
			EZ_PoolManager.Despawn(mEffectObject.transform);
			mEffectObject = null;
		}
	}

	public void PlayEffect(ConfigDataCharacterEffectInfo p1, float p2)
	{
		if (p1 == null)
		{
			return;
		}
		StopEffect();
		if (m_hudUI != null)
		{
			m_hudUI.Show(p1: false);
		}
		GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>(p1.ResPath);
		if (gameObject != null)
		{
			Transform transform = EZ_PoolManager.Spawn(gameObject.transform, Vector3.zero, Quaternion.identity);
			Transform transform2 = null;
			if (m_boneBinder != null)
			{
				transform2 = m_boneBinder._0024rUb(p1.CharacterSocketType);
			}
			if (transform2 == null)
			{
				transform2 = ChrObj.transform;
			}
			mEffectObject = transform.gameObject;
			mEffectObject.SetParent(m_chrParent.gameObject);
			transform.position = transform2.position;
			transform.rotation = transform2.rotation;
			mEffectElapseTime = p2;
		}
	}

	public void OnSelectOpe(int p1)
	{
		if (p1 < 0 || m_availableOpes.Count <= p1)
		{
			return;
		}
		CampMapTask.Instance.LockInteraction(p1: true);
		m_opeConf = m_availableOpes.get_Item(p1);
		if (m_opeConf.ID == 10000014)
		{
			Singleton<SDKProxy>.Instance.Event(42);
		}
		else if (m_opeConf.ID == 10000013)
		{
			Singleton<SDKProxy>.Instance.Event(43);
		}
		if (m_opeConf.TriggerTimeLine > 0)
		{
			CampMapTask.Instance.PlayTimeLine(m_chrParent, m_opeConf.TriggerTimeLine, () =>
			{
				OnOperationEnd(0);
			});
		}
		else if (m_opeConf.DialogueID > 0)
		{
			CampMapTask.Instance.HideUI();
			StartOpeDialog(m_opeConf.DialogueID);
		}
		else
		{
			OnOperationEnd(0);
		}
	}

	public virtual void OnDlgSelectRet(int p1)
	{
		if (p1 >= 0)
		{
			OnSelectOpe(p1);
		}
	}

	public virtual void StartOpeDialog(int p1)
	{
		DialogUITask.StartDialogUITask(m_opeConf.DialogueID, DialogCallType.Normal, OnOperationEnd);
	}

	public virtual void OnCurShowHudChange()
	{
	}

	public virtual void OnCurShowHudSet()
	{
	}

	public virtual void Show(bool p1)
	{
		if (ChrObj != null)
		{
			bool activeSelf = ChrObj.gameObject.activeSelf;
			ChrObj.SetActiveSafely(p1);
			if ((activeSelf != p1) & p1)
			{
				PlayAnimation(m_chrParent.StayAnimation, p2: false);
			}
			if (Hud != null)
			{
				Hud.SetActiveSafely(p1);
			}
		}
	}

	public void PlayerTimelineAnimation(string p1)
	{
		if (!(ChrObj == null))
		{
			CurPlayingAction = null;
			Animator component = ChrObj.GetComponent<Animator>();
			if (!(component == null))
			{
				component.CrossFade(p1, 0.2f);
			}
		}
	}

	public void RestoreTimelineAnimation()
	{
		if (!(ChrObj == null))
		{
			PlayAnimation(m_chrParent.StayAnimation);
		}
	}

	public void TriggerInteractAction(int p1 = 0)
	{
		if (CurPlayingAction != null || Conf == null)
		{
			return;
		}
		ConfigDataInteractAction configDataInteractAction = null;
		if (p1 == 0)
		{
			if (Conf.InteractAction.Count == 0)
			{
				return;
			}
			List<ConfigDataInteractAction> list = new List<ConfigDataInteractAction>();
			for (int i = 0; i < Conf.InteractAction.Count; i++)
			{
				ConfigDataInteractAction configDataInteractAction2 = ConfigDataLoader.Instance.GetConfigDataInteractAction(Conf.InteractAction.get_Item(i));
				if (configDataInteractAction2 != null && (configDataInteractAction2.ValidStayAnimation.Count == 0 || configDataInteractAction2.ValidStayAnimation.Contains(m_chrParent.StayAnimation)))
				{
					list.Add(configDataInteractAction2);
				}
			}
			if (list.Count > 0)
			{
				int index = UnityEngine.Random.Range(0, list.Count);
				configDataInteractAction = list.get_Item(index);
			}
		}
		else
		{
			configDataInteractAction = ConfigDataLoader.Instance.GetConfigDataInteractAction(p1);
		}
		if (configDataInteractAction != null)
		{
			CurPlayingAction = configDataInteractAction;
			mCurPlayActionTime = PlayInteractAnimation();
		}
	}

	public void ClearBinder()
	{
		CharacterSlotParamSetting component = m_chrParent.GetComponent<CharacterSlotParamSetting>();
		if (component != null)
		{
			component.ClearBinder();
		}
	}

	public void OnAnimationChange(string p1)
	{
		ClearBinder();
		if (m_chrParent == null || ChrObj.BoneBinder == null)
		{
			return;
		}
		CharacterSlotParamSetting component = m_chrParent.GetComponent<CharacterSlotParamSetting>();
		if (!(component != null))
		{
			return;
		}
		List<AnimationBinder> list = component.FindAnimationBinder(p1);
		if (list == null)
		{
			return;
		}
		foreach (AnimationBinder item in list)
		{
			Transform transform = m_boneBinder._0024rUb(item.BindNode);
			if (transform != null)
			{
				item.BindToTgt(transform);
			}
		}
	}

	public float PlayInteractAnimation()
	{
		if (ChrObj == null || CurPlayingAction == null)
		{
			return -1f;
		}
		AudioManager4Wwise.Instance.GetProvider().StopSound(ChrObj.gameObject, "", 100);
		Animator component = ChrObj.GetComponent<Animator>();
		if (component == null)
		{
			return -1f;
		}
		float num = 0f;
		if (!string.IsNullOrEmpty(CurPlayingAction.Name))
		{
			component.CrossFade(CurPlayingAction.Name, 0.2f);
			component.Update(0f);
			num = component.GetCurrentAnimatorStateInfo(0).length;
			if (num > 0f)
			{
				OnAnimationChange(CurPlayingAction.Name);
			}
		}
		if (!string.IsNullOrEmpty(CurPlayingAction.Sound))
		{
			AudioPlayUtility.Play3DSound(CurPlayingAction.Sound, ChrObj.soundRoot);
		}
		return Math.Max(num, CurPlayingAction.Time);
	}

	public virtual void Update(float p1)
	{
		if (ChrObj != null && mCurSkinID != PlayerContext.GetSkinId(CharacterID))
		{
			UpdateCharacter();
		}
		if (CurPlayingAction != null)
		{
			mCurPlayActionTime -= p1;
			if (mCurPlayActionTime <= 0f)
			{
				CurPlayingAction = null;
				PlayAnimation(m_chrParent.StayAnimation);
			}
		}
		if (mEffectObject != null)
		{
			mEffectElapseTime -= p1;
			if (mEffectElapseTime <= 0f)
			{
				StopEffect();
			}
		}
	}

	public virtual void LateUpdate(float p1)
	{
	}

	public void UpdateCollider()
	{
		if (!(ChrObj == null) && !(mCollider == null) && !(HudRoot == null))
		{
			float num = HudRoot.transform.position.y - ChrObj.transform.position.y;
			mCollider.height = num;
			mCollider.center = new Vector3(0f, num * 0.5f, 0f);
		}
	}

	protected virtual bool OnOperationSelectedEnd(int p1)
	{
		if (CampMapTask.Instance != null)
		{
			CampMapTask.Instance.m_netTask.SendOpe(ConfRefresh.ID, Conf.ID, m_opeConf.ID, Math.Min(m_opeConf.FuncInfos.Count - 1, p1));
		}
		return true;
	}

	protected void OnOperationEnd(int p1)
	{
		if (CampMapTask.Instance != null)
		{
			CampMapTask.Instance.LockInteraction(p1: false);
			if (p1 < 0)
			{
				p1 = 0;
			}
			Debug.Log("OnOperationEnd:" + p1);
			bool flag = true;
			if (m_opeConf != null && ConfRefresh != null)
			{
				flag = OnOperationSelectedEnd(p1);
			}
			if (flag)
			{
				CampMapTask.Instance.ShowUI(0.5f);
			}
		}
	}
}
