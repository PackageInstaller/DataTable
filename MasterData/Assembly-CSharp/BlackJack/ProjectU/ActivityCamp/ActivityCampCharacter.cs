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

	public void SetParent(ActivityCharacterSlotSetting _1)
	{
		m_chrParent = _1;
	}

	public virtual bool CreateCharacter(ConfigDataActivityCharacterInCamp _1)
	{
		if (ChrObj != null)
		{
			if (Conf == _1)
			{
				return true;
			}
			Destroy();
		}
		Conf = _1;
		m_PopDlgMsg.Clear();
		m_RandomPopDlgMsg.Clear();
		m_RandomPopDlgMsg.AddRange(Conf.DefRandomDialogueID);
		mChrID = _1.CharacterID;
		mCurSkinID = PlayerContext.GetSkinId(CharacterID);
		Transform transform = SceneActorUtility.CreateNormalSceneActorGameObject(CharacterID, mCurSkinID, m_chrParent.transform);
		ChrObj = transform.gameObject.GetOrAddComponent<NormalSceneActor>();
		ChrObj.Initialize(mChrID, PlayerContext.GetWeaponGrade(mChrID), mCurSkinID);
		transform.localPosition = Vector3.zero;
		Initial();
		return ChrObj != null;
	}

	public bool CreateCharacterByID(int _1)
	{
		if (ChrObj != null)
		{
			if (mChrID == _1)
			{
				return true;
			}
			Destroy();
		}
		mChrID = _1;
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
			PlayAnimation(m_chrParent.StayAnimation, _1: false);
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
		m_PopDlgMsg.Sort((ConfigDataActivityOperationInCamp configDataActivityOperationInCamp2, ConfigDataActivityOperationInCamp configDataActivityOperationInCamp) =>
		{
			int num = 0;
			int num2 = 0;
			if ((int)configDataActivityOperationInCamp.ShowType < DlgPriority.Length)
			{
				num = DlgPriority[(int)configDataActivityOperationInCamp.ShowType];
			}
			if ((int)configDataActivityOperationInCamp2.ShowType < DlgPriority.Length)
			{
				num2 = DlgPriority[(int)configDataActivityOperationInCamp2.ShowType];
			}
			return num - num2;
		});
		m_availableOpes.Sort((ConfigDataActivityOperationInCamp configDataActivityOperationInCamp2, ConfigDataActivityOperationInCamp configDataActivityOperationInCamp) =>
		{
			int num = 0;
			int num2 = 0;
			if ((int)configDataActivityOperationInCamp.ShowType < DlgPriority.Length)
			{
				num = DlgPriority[(int)configDataActivityOperationInCamp.ShowType];
			}
			if ((int)configDataActivityOperationInCamp2.ShowType < DlgPriority.Length)
			{
				num2 = DlgPriority[(int)configDataActivityOperationInCamp2.ShowType];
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
				if (!PlayerContext.GamePlayer._0024pbD(Conf.ID, Conf.OperationIDs.get_Item(i), out var _))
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

	public float PlayAnimation(string _1, bool _1 = true)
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
		if (_1)
		{
			if (string.IsNullOrEmpty(_1))
			{
				animator.CrossFade(DefaultAnimation, 0.2f);
			}
			else
			{
				animator.CrossFade(_1, 0.2f);
			}
			animator.Update(0f);
			return animator.GetNextAnimatorStateInfo(0).length;
		}
		if (string.IsNullOrEmpty(_1))
		{
			animator.Play(DefaultAnimation);
		}
		else
		{
			animator.Play(_1);
		}
		return animator.GetCurrentAnimatorStateInfo(0).length;
	}

	public void PlayMorphAnimation(string _1)
	{
		if (!(ChrObj == null))
		{
			ActorMorphAnimator componentInChildren = ChrObj.GetComponentInChildren<ActorMorphAnimator>();
			if (!(componentInChildren == null))
			{
				componentInChildren.Play(_1, 0.2f);
			}
		}
	}

	public void SetAnimationStateParam(string _1)
	{
		if (!(ChrObj == null))
		{
			Animator component = ChrObj.GetComponent<Animator>();
			if (!(component == null))
			{
				component.SetTrigger(_1);
			}
		}
	}

	public virtual void OnInteraction()
	{
		if (!ActivityCampMapTask.Instance.CanInteractionWithScene(_1: true))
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
			m_hudUI.Show(_1: true);
		}
		if (mEffectObject != null)
		{
			EZ_PoolManager.Despawn(mEffectObject.transform);
			mEffectObject = null;
		}
	}

	public void PlayEffect(ConfigDataCharacterEffectInfo _1, float _1)
	{
		if (_1 == null)
		{
			return;
		}
		StopEffect();
		if (m_hudUI != null)
		{
			m_hudUI.Show(_1: false);
		}
		GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>(_1.ResPath);
		if (gameObject != null)
		{
			Transform transform = EZ_PoolManager.Spawn(gameObject.transform, Vector3.zero, Quaternion.identity);
			Transform transform2 = null;
			if (m_boneBinder != null)
			{
				transform2 = m_boneBinder._0024fub(_1.CharacterSocketType);
			}
			if (transform2 == null)
			{
				transform2 = ChrObj.transform;
			}
			mEffectObject = transform.gameObject;
			mEffectObject.SetParent(m_chrParent.gameObject);
			transform.position = transform2.position;
			transform.rotation = transform2.rotation;
			mEffectElapseTime = _1;
		}
	}

	public void OnSelectOpe(int _1)
	{
		if (_1 < 0 || m_availableOpes.Count <= _1)
		{
			return;
		}
		ActivityCampMapTask.Instance.LockInteraction(_1: true);
		m_opeConf = m_availableOpes.get_Item(_1);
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

	public virtual void OnDlgSelectRet(int _1)
	{
		if (_1 >= 0)
		{
			OnSelectOpe(_1);
		}
	}

	public virtual void StartOpeDialog(int _1)
	{
		DialogUITask.StartDialogUITask(m_opeConf.DialogueID, DialogCallType.Normal, OnOperationEnd);
	}

	public virtual void OnCurShowHudChange()
	{
	}

	public virtual void OnCurShowHudSet()
	{
	}

	public virtual void Show(bool _1)
	{
		if (ChrObj != null)
		{
			bool activeSelf = ChrObj.gameObject.activeSelf;
			ChrObj.SetActiveSafely(_1);
			if ((activeSelf != _1) & _1)
			{
				PlayAnimation(m_chrParent.StayAnimation, _1: false);
			}
			if (Hud != null)
			{
				Hud.SetActiveSafely(_1);
			}
		}
	}

	public void PlayerTimelineAnimation(string _1)
	{
		if (!(ChrObj == null))
		{
			CurPlayingAction = null;
			Animator component = ChrObj.GetComponent<Animator>();
			if (!(component == null))
			{
				component.CrossFade(_1, 0.2f);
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

	public void TriggerInteractAction(int _1 = 0)
	{
		if (CurPlayingAction != null || Conf == null)
		{
			return;
		}
		ConfigDataActivityInteractAction configDataActivityInteractAction = null;
		if (_1 == 0)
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
			configDataActivityInteractAction = ConfigDataLoader.Instance.GetConfigDataActivityInteractAction(_1);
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

	public virtual void Update(float _1)
	{
		if (ChrObj != null && mCurSkinID != PlayerContext.GetSkinId(CharacterID))
		{
			UpdateCharacter();
		}
		if (CurPlayingAction != null)
		{
			mCurPlayActionTime -= _1;
			if (mCurPlayActionTime <= 0f)
			{
				CurPlayingAction = null;
				PlayAnimation(m_chrParent.StayAnimation);
			}
		}
		if (mEffectObject != null)
		{
			mEffectElapseTime -= _1;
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

	protected virtual bool OnOperationSelectedEnd(int _1)
	{
		if (ActivityCampMapTask.Instance != null)
		{
			ActivityCampMapTask.Instance.m_netTask.SendOpe(Conf.ID, m_opeConf.ID, Math.Min(m_opeConf.FuncInfos.Count - 1, _1));
		}
		return true;
	}

	protected void OnOperationEnd(int _1)
	{
		if (ActivityCampMapTask.Instance != null)
		{
			ActivityCampMapTask.Instance.LockInteraction(_1: false);
			if (_1 < 0)
			{
				_1 = 0;
			}
			Debug.Log("OnOperationEnd:" + _1);
			bool flag = true;
			if (m_opeConf != null && Conf != null)
			{
				flag = OnOperationSelectedEnd(_1);
			}
			if (flag)
			{
				ActivityCampMapTask.Instance.ShowUI(0.5f);
			}
		}
	}
}
