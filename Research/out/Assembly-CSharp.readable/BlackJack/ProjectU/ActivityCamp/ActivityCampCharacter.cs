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

namespace BlackJack.ProjectU.ActivityCamp;

public class ActivityCampCharacter
{
	private CapsuleCollider mCollider;

	private int mCurSkinID;

	private List<int> m_RandomPopDlgMsg = new List<int>();

	private List<ConfigDataActivityOperationInCamp> m_PopDlgMsg = new List<ConfigDataActivityOperationInCamp>();

	public ConfigDataActivityCharacterInCamp Conf;

	public ConfigDataActivityInteractAction CurPlayingAction;

	public GameObject mEffectObject;

	public float mEffectElapseTime;

	public float mCurPlayActionTime;

	public int mChrID;

	public List<ConfigDataActivityOperationInCamp> m_availableOpes = new List<ConfigDataActivityOperationInCamp>();

	public ConfigDataActivityOperationInCamp m_opeConf;

	public ActivityCampCharacterHud m_hudUI;

	public Transform m_hudRoot;

	public ActivityCharacterSlotSetting m_chrParent;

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

	public int CharacterID
	{
		get
		{
			if (Conf == null)
			{
				return mChrID;
			}
			return Conf.CharacterID;
		}
	}

	public bool HasMainTaskDlg
	{
		get
		{
			if (m_availableOpes == null)
			{
				return false;
			}
			foreach (ConfigDataActivityOperationInCamp availableOpe in m_availableOpes)
			{
				if (availableOpe.ShowType == ActivityDialogueShowTypeEnum.ActivityDialogueShowTypeEnum_Master)
				{
					return true;
				}
			}
			return false;
		}
	}

	public ActivityCampCharacterHud Hud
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

	public virtual List<ConfigDataActivityOperationInCamp> InteractPopMsgs => m_PopDlgMsg;

	public ConfigDataActivityOperationInCamp OperationConf => m_opeConf;

	public List<ConfigDataActivityOperationInCamp> AvailableOpes => m_availableOpes;

	public bool IsPlayInteractAction => CurPlayingAction != null;

	public ConfigDataActivityCharacterInCamp Config => Conf;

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

	public void SetParent(ActivityCharacterSlotSetting p1)
	{
		m_chrParent = p1;
	}

	public virtual bool CreateCharacter(ConfigDataActivityCharacterInCamp p1)
	{
		if (ChrObj != null)
		{
			if (Conf == p1)
			{
				return true;
			}
			Destroy();
		}
		Conf = p1;
		m_PopDlgMsg.Clear();
		m_RandomPopDlgMsg.Clear();
		m_RandomPopDlgMsg.AddRange(Conf.DefRandomDialogueID);
		mChrID = p1.CharacterID;
		mCurSkinID = PlayerContext.GetSkinId(CharacterID);
		Transform transform = SceneActorUtility.CreateNormalSceneActorGameObject(CharacterID, mCurSkinID, m_chrParent.transform);
		ChrObj = transform.gameObject.GetOrAddComponent<NormalSceneActor>();
		ChrObj.Initialize(mChrID, PlayerContext.GetWeaponGrade(mChrID), mCurSkinID);
		transform.localPosition = Vector3.zero;
		Initial();
		return ChrObj != null;
	}

	public bool CreateCharacterByID(int p1)
	{
		if (ChrObj != null)
		{
			if (mChrID == p1)
			{
				return true;
			}
			Destroy();
		}
		mChrID = p1;
		mCurSkinID = PlayerContext.GetSkinId(CharacterID);
		Transform transform = SceneActorUtility.CreateNormalSceneActorGameObject(CharacterID, mCurSkinID, m_chrParent.transform);
		ChrObj = transform.gameObject.GetOrAddComponent<NormalSceneActor>();
		ChrObj.Initialize(mChrID, PlayerContext.GetWeaponGrade(mChrID), mCurSkinID);
		transform.localPosition = Vector3.zero;
		Initial();
		if (ActivityCampMapTask.Instance != null)
		{
			ActivityCampMapTask.Instance.NewCharacterManager.AddActor(mChrID, ChrObj);
		}
		return ChrObj != null;
	}

	public void UpdateCharacter()
	{
		DestroyChrObj();
		mCurSkinID = PlayerContext.GetSkinId(CharacterID);
		Transform transform = SceneActorUtility.CreateNormalSceneActorGameObject(CharacterID, mCurSkinID, m_chrParent.transform);
		ChrObj = transform.gameObject.GetOrAddComponent<NormalSceneActor>();
		ChrObj.Initialize(mChrID, PlayerContext.GetWeaponGrade(mChrID), mCurSkinID);
		transform.localPosition = Vector3.zero;
		if (ActivityCampMapTask.Instance != null)
		{
			ActivityCampMapTask.Instance.NewCharacterManager.AddActor(mChrID, ChrObj);
		}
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
		if (ChrObj != null)
		{
			ChrObj.UnInitialize();
			SceneActorUtility.DespawnTransform(ChrObj.transform);
			if (ActivityCampMapTask.Instance != null)
			{
				ActivityCampMapTask.Instance.NewCharacterManager.RemoveActor(mChrID);
			}
		}
		ChrObj = null;
	}

	public virtual void Destroy()
	{
		DestroyChrObj();
	}

	private void SortDlgs()
	{
		m_PopDlgMsg.Sort((ConfigDataActivityOperationInCamp p1, ConfigDataActivityOperationInCamp p2) =>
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
		m_availableOpes.Sort((ConfigDataActivityOperationInCamp p1, ConfigDataActivityOperationInCamp p2) =>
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
				if (!PlayerContext.GamePlayer._0024PhD(Conf.ID, Conf.OperationIDs.get_Item(i), out var _))
				{
					continue;
				}
				ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(Conf.OperationIDs.get_Item(i));
				if (configDataActivityOperationInCamp != null)
				{
					if (configDataActivityOperationInCamp.ShowType != ActivityDialogueShowTypeEnum.ActivityDialogueShowTypeEnum_Bubble)
					{
						m_availableOpes.Add(configDataActivityOperationInCamp);
					}
					else
					{
						m_PopDlgMsg.Add(configDataActivityOperationInCamp);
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
					ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(Conf.OperationIDs.get_Item(i));
					if (configDataActivityOperationInCamp != null)
					{
						m_availableOpes.Add(configDataActivityOperationInCamp);
					}
				}
				else
				{
					ConfigDataActivityOperationInCamp configDataActivityOperationInCamp2 = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(Conf.OperationIDs.get_Item(i));
					if (configDataActivityOperationInCamp2 != null)
					{
						m_availableOpes.Add(configDataActivityOperationInCamp2);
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
		if (!ActivityCampMapTask.Instance.CanInteractionWithScene(p1: true))
		{
			return;
		}
		ActivityCampMapTask.Instance.HideFocusUI();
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
			if (m_availableOpes.get_Item(0).ShowType == ActivityDialogueShowTypeEnum.ActivityDialogueShowTypeEnum_Master || m_availableOpes.get_Item(0).ShowType == ActivityDialogueShowTypeEnum.ActivityDialogueShowTypeEnum_Branch || m_availableOpes.get_Item(0).ShowType == ActivityDialogueShowTypeEnum.ActivityDialogueShowTypeEnum_Think)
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
			ActivityCampMapTask.Instance.HudUITask.ShowInteractPopMsg(this);
		}
		TriggerInteractAction();
	}

	protected virtual void ShowDlgListTask()
	{
		ActivityCampMapTask.Instance.StartDlgListTask(this);
	}

	public void StopEffect()
	{
		if (m_hudUI != null)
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
		ActivityCampMapTask.Instance.LockInteraction(p1: true);
		m_opeConf = m_availableOpes.get_Item(p1);
		if (m_opeConf.TriggerTimeLine > 0)
		{
			ActivityCampMapTask.Instance.PlayTimeLine(m_chrParent, m_opeConf.TriggerTimeLine, () =>
			{
				OnOperationEnd(0);
			});
		}
		else if (m_opeConf.DialogueID > 0)
		{
			ActivityCampMapTask.Instance.HideUI();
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
		ConfigDataActivityInteractAction configDataActivityInteractAction = null;
		if (p1 == 0)
		{
			if (Conf.InteractAction.Count == 0)
			{
				return;
			}
			List<ConfigDataActivityInteractAction> list = new List<ConfigDataActivityInteractAction>();
			for (int i = 0; i < Conf.InteractAction.Count; i++)
			{
				ConfigDataActivityInteractAction configDataActivityInteractAction2 = ConfigDataLoader.Instance.GetConfigDataActivityInteractAction(Conf.InteractAction.get_Item(i));
				if (configDataActivityInteractAction2 != null && (configDataActivityInteractAction2.ValidStayAnimation.Count == 0 || configDataActivityInteractAction2.ValidStayAnimation.Contains(m_chrParent.StayAnimation)))
				{
					list.Add(configDataActivityInteractAction2);
				}
			}
			if (list.Count > 0)
			{
				int index = UnityEngine.Random.Range(0, list.Count);
				configDataActivityInteractAction = list.get_Item(index);
			}
		}
		else
		{
			configDataActivityInteractAction = ConfigDataLoader.Instance.GetConfigDataActivityInteractAction(p1);
		}
		if (configDataActivityInteractAction != null)
		{
			CurPlayingAction = configDataActivityInteractAction;
			mCurPlayActionTime = PlayInteractAnimation();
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
		float val = 0f;
		if (!string.IsNullOrEmpty(CurPlayingAction.Name))
		{
			component.CrossFade(CurPlayingAction.Name, 0.2f);
			component.Update(0f);
			val = component.GetCurrentAnimatorStateInfo(0).length;
		}
		if (!string.IsNullOrEmpty(CurPlayingAction.Sound))
		{
			AudioPlayUtility.Play3DSound(CurPlayingAction.Sound, ChrObj.soundRoot);
		}
		return Math.Max(val, CurPlayingAction.Time);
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
		if (ActivityCampMapTask.Instance != null)
		{
			ActivityCampMapTask.Instance.m_netTask.SendOpe(Conf.ID, m_opeConf.ID, Math.Min(m_opeConf.FuncInfos.Count - 1, p1));
		}
		return true;
	}

	protected void OnOperationEnd(int p1)
	{
		if (ActivityCampMapTask.Instance != null)
		{
			ActivityCampMapTask.Instance.LockInteraction(p1: false);
			if (p1 < 0)
			{
				p1 = 0;
			}
			Debug.Log("OnOperationEnd:" + p1);
			bool flag = true;
			if (m_opeConf != null && Conf != null)
			{
				flag = OnOperationSelectedEnd(p1);
			}
			if (flag)
			{
				ActivityCampMapTask.Instance.ShowUI(0.5f);
			}
		}
	}
}
