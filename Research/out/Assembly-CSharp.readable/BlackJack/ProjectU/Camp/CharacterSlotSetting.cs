using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.Camp;

public class CharacterSlotSetting : MonoBehaviour
{
	[Tooltip("插槽类型")]
	public CampSlotType SlotType;

	[Tooltip("停留动作")]
	public string Animation;

	[Tooltip("停留动作")]
	public int AnimationID;

	[Tooltip("存在互动时停留动作")]
	public int OperationAnimationID;

	[Tooltip("限定配置ID")]
	public int FixRefreshID;

	[Tooltip("停留权重")]
	public int StayWeight;

	[Tooltip("移动CD")]
	public float MoveCDTime = 10f;

	[Tooltip("当前配置ID")]
	public int ConfigID;

	[Tooltip("独占组")]
	public int OccupyGroup;

	private ConfigDataCharacterRefreshInCamp mOldConfig;

	private ConfigDataCharacterRefreshInCamp mSelectConfig;

	private int mSelectchrIdx;

	private CampCharacter mCharacterShow;

	private int mChrID;

	private CampMovePathSetting[] mMovePaths;

	private CampMovePathSetting mCurPath;

	private float mMoveCDTime;

	private float mSelectPathCDTime;

	private float mRandomAnimationCDTime;

	public int CurAnimationID
	{
		get
		{
			int result = AnimationID;
			if (mCharacterShow.OperationConf != null && OperationAnimationID > 0)
			{
				result = OperationAnimationID;
			}
			return result;
		}
	}

	public string StayAnimation
	{
		get
		{
			string animation = Animation;
			int curAnimationID = CurAnimationID;
			if (curAnimationID > 0)
			{
				ConfigDataCampAnimation configDataCampAnimation = ConfigDataLoader.Instance.GetConfigDataCampAnimation(curAnimationID);
				if (configDataCampAnimation != null)
				{
					animation = configDataCampAnimation.Name;
				}
			}
			return animation;
		}
	}

	public CampCharacter Character => mCharacterShow;

	public ConfigDataCharacterRefreshInCamp RefreshChrConf => mSelectConfig;

	public bool IsMoving => mCurPath != null;

	private void Awake()
	{
		mMovePaths = GetComponentsInChildren<CampMovePathSetting>();
		mCurPath = null;
		if (mCharacterShow == null)
		{
			if (IsValid(8))
			{
				mCharacterShow = new CampCharacterFood();
			}
			else if (IsValid(9))
			{
				mCharacterShow = new CampCharacterKite();
			}
			else if (IsValid(11))
			{
				mCharacterShow = new CampCharacterDreamSeal();
			}
			else if (IsValid(10))
			{
				mCharacterShow = new CampCharacterShrine();
			}
			else if (IsValid(12))
			{
				CampCharacterActivityEntry campCharacterActivityEntry = (CampCharacterActivityEntry)(mCharacterShow = new CampCharacterActivityEntry());
				CharacterSlotParamSetting component = GetComponent<CharacterSlotParamSetting>();
				if (component != null)
				{
					campCharacterActivityEntry.CreateByParamSetting(component);
				}
			}
			else
			{
				mCharacterShow = new CampCharacter();
			}
		}
		mCharacterShow.SetParent(this);
	}

	public void Clear()
	{
		mCharacterShow.Destroy();
		mCurPath = null;
	}

	public void Sleep()
	{
		mCharacterShow.Sleep();
	}

	public bool IsValid(ConfigDataCharacterRefreshInCamp p1, int p2 = 0)
	{
		return ((uint)((1 << (int)p1.ValidCampSlotType) | p2) & (uint)SlotType) != 0;
	}

	public bool IsValid(int p1)
	{
		return ((uint)(1 << p1) & (uint)SlotType) != 0;
	}

	public void InitialRefreshCfg(bool p1)
	{
		if (!p1)
		{
			mOldConfig = mSelectConfig;
		}
		mSelectConfig = null;
		ConfigID = 0;
		mChrID = 0;
	}

	public static bool IsSameCharacter(ConfigDataCharacterRefreshInCamp p1, ConfigDataCharacterRefreshInCamp p2)
	{
		if (p1 == p2)
		{
			return true;
		}
		if (p1.CharacterID.Count == 1 && p2.CharacterID.Count == 1)
		{
			ConfigDataCharacterInCamp configDataCharacterInCamp = ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(p1.CharacterID.get_Item(0));
			ConfigDataCharacterInCamp configDataCharacterInCamp2 = ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(p2.CharacterID.get_Item(0));
			if (configDataCharacterInCamp == configDataCharacterInCamp2 && configDataCharacterInCamp != null)
			{
				return true;
			}
			return configDataCharacterInCamp.CharacterID == configDataCharacterInCamp2.CharacterID;
		}
		return false;
	}

	public bool TrySetRefreshCfg(ConfigDataCharacterRefreshInCamp p1, ConfigDataCharacterRefreshInCamp p2, List<ConfigDataCharacterRefreshInCamp> p3 = null, int p4 = 0)
	{
		if (AnimationID > 0)
		{
			p4 = 0;
		}
		if (!string.IsNullOrEmpty(Animation))
		{
			p4 = 0;
		}
		if (!IsValid(p1, p4))
		{
			return false;
		}
		if (p2 == null)
		{
			return true;
		}
		int num = CaculateRefreshCfgPriority(p1);
		int num2 = CaculateRefreshCfgPriority(p2);
		if (mOldConfig != null)
		{
			if (IsSameCharacter(p1, mOldConfig))
			{
				num++;
			}
			if (IsSameCharacter(p2, mOldConfig))
			{
				num2++;
			}
		}
		if (num > num2)
		{
			p3?.Clear();
			return true;
		}
		if (num == num2 && p3 != null)
		{
			return true;
		}
		return false;
	}

	public void SetRefreshCfg(ConfigDataCharacterRefreshInCamp p1, int p2)
	{
		mSelectConfig = p1;
		mSelectchrIdx = p2;
		ConfigID = p1.ID;
	}

	public void SetCharacterID(int p1)
	{
		mChrID = p1;
	}

	public static int CaculateRefreshCfgPriority(ConfigDataCharacterRefreshInCamp p1)
	{
		int priority = p1.Priority;
		priority += CampMapTask.FuncDialogPriority(p1);
		List<int> customCharIds = CampMapTask.GetCustomCharIds();
		if (customCharIds != null && customCharIds.Count > 0)
		{
			for (int i = 0; i < p1.CharacterID.Count; i++)
			{
				ConfigDataCharacterInCamp configDataCharacterInCamp = ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(p1.CharacterID.get_Item(i));
				if (configDataCharacterInCamp != null && customCharIds.Contains(configDataCharacterInCamp.CharacterID))
				{
					priority += 10;
				}
			}
		}
		return priority;
	}

	private void OnEnable()
	{
		if (mCharacterShow != null)
		{
			mCharacterShow.PlayAnimation(StayAnimation, p2: false);
		}
	}

	public void CreateChr(bool p1 = false)
	{
		mCurPath = null;
		mMoveCDTime = 0f;
		mSelectPathCDTime = 0f;
		mRandomAnimationCDTime = UnityEngine.Random.Range(20, 30);
		if (mSelectConfig == null)
		{
			if (mChrID > 0)
			{
				if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(mChrID) != null)
				{
					mCharacterShow.CreateCharacterByID(mChrID, p1);
					mCharacterShow.RefreshDialogue();
					mCharacterShow.PlayAnimation(StayAnimation, p2: false);
				}
				else
				{
					Clear();
				}
			}
			else
			{
				Clear();
			}
		}
		else if (mSelectchrIdx <= mSelectConfig.CharacterID.Count)
		{
			ConfigDataCharacterInCamp configDataCharacterInCamp = ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(mSelectConfig.CharacterID.get_Item(mSelectchrIdx));
			if (configDataCharacterInCamp != null)
			{
				mChrID = configDataCharacterInCamp.CharacterID;
				mCharacterShow.CreateCharacter(mSelectConfig, configDataCharacterInCamp, p1);
				mCharacterShow.RefreshDialogue();
				mCharacterShow.PlayAnimation(StayAnimation, p2: false);
			}
			else
			{
				Clear();
			}
		}
		else
		{
			Clear();
		}
	}

	public CampCharacter GetClickChr(Transform p1)
	{
		if (mCharacterShow.GetShowCharObj == null)
		{
			return null;
		}
		if (transform == mCharacterShow.GetShowCharObj.transform || p1.IsChildOf(mCharacterShow.GetShowCharObj.transform))
		{
			return mCharacterShow;
		}
		return null;
	}

	private void Update()
	{
		if (CampMapTask.Instance == null)
		{
			return;
		}
		if (CampMapTask.Instance.IsTimelineEnd())
		{
			if (mMoveCDTime < 0f)
			{
				SelectMovePath(Time.deltaTime);
				UpdateMovePath(Time.deltaTime);
			}
			else
			{
				mMoveCDTime -= Time.deltaTime;
			}
		}
		else
		{
			UpdateMovePath(Time.deltaTime);
		}
		if (!mCharacterShow.IsPlayInteractAction && mCurPath == null && CurAnimationID > 0 && mRandomAnimationCDTime > 0f)
		{
			mRandomAnimationCDTime -= Time.deltaTime;
			if (mRandomAnimationCDTime <= 0f)
			{
				ConfigDataCampAnimation configDataCampAnimation = ConfigDataLoader.Instance.GetConfigDataCampAnimation(CurAnimationID);
				if (configDataCampAnimation != null && configDataCampAnimation.PhaseAnimation.Count > 0)
				{
					int num = UnityEngine.Random.Range(0, configDataCampAnimation.PhaseAnimation.Count);
					string p = configDataCampAnimation.PhaseAnimation.get_Item(num);
					mCharacterShow.PlayAnimation(p);
					if (num < configDataCampAnimation.PhaseAnimationTime.Count)
					{
						mRandomAnimationCDTime = UnityEngine.Random.Range((float)configDataCampAnimation.PhaseAnimationTime.get_Item(num) * 0.8f, (float)configDataCampAnimation.PhaseAnimationTime.get_Item(num) * 1.2f);
					}
					else
					{
						mRandomAnimationCDTime = UnityEngine.Random.Range(20f, 30f);
					}
				}
			}
		}
		mCharacterShow.Update(Time.deltaTime);
	}

	private void LateUpdate()
	{
		if (mCharacterShow != null)
		{
			mCharacterShow.LateUpdate(Time.deltaTime);
		}
	}

	public void StartPath(int p1)
	{
		if (mMovePaths == null)
		{
			return;
		}
		CampMovePathSetting[] array = mMovePaths;
		foreach (CampMovePathSetting campMovePathSetting in array)
		{
			if (campMovePathSetting.IdentityID == p1)
			{
				mCurPath = campMovePathSetting;
				mCurPath.Begin(Character.ChrObj.transform, OnStayBegin, OnMoveBegin);
				if (mCharacterShow.Hud != null)
				{
					mCharacterShow.Hud.Show(p1: false);
				}
				break;
			}
		}
	}

	private void SelectMovePath(float p1)
	{
		if (mCurPath != null || Character.ChrObj == null || Character.IsPlayInteractAction)
		{
			return;
		}
		if (mSelectPathCDTime >= 0f)
		{
			mSelectPathCDTime -= p1;
			return;
		}
		mSelectPathCDTime = 1f;
		if (mMovePaths == null)
		{
			return;
		}
		int num = StayWeight;
		CampMovePathSetting[] array = mMovePaths;
		foreach (CampMovePathSetting campMovePathSetting in array)
		{
			num += campMovePathSetting.Weight;
		}
		if (num == 0)
		{
			return;
		}
		int num2 = new System.Random().Next(num);
		if (num2 >= 0 && num2 < StayWeight)
		{
			return;
		}
		num = StayWeight;
		array = mMovePaths;
		foreach (CampMovePathSetting campMovePathSetting2 in array)
		{
			int num3 = num;
			num += campMovePathSetting2.Weight;
			int num4 = num;
			if (num2 >= num3 && num2 < num4)
			{
				mCurPath = campMovePathSetting2;
				mCurPath.Begin(Character.ChrObj.transform, OnStayBegin, OnMoveBegin);
				break;
			}
		}
	}

	private void UpdateMovePath(float p1)
	{
		if (!(mCurPath != null))
		{
			return;
		}
		mCurPath.UpdateMove(Character.ChrObj.transform, 1f, p1);
		if (mCurPath.IsFinish())
		{
			mCurPath = null;
			mMoveCDTime = MoveCDTime;
			mCharacterShow.PlayAnimation(StayAnimation);
			if (mCharacterShow.Hud != null)
			{
				mCharacterShow.Hud.Show(p1: true);
			}
		}
	}

	private void OnStayBegin(CampMovePathNode p1)
	{
		if (mCurPath != null && p1.StayTime > 0f)
		{
			mCharacterShow.PlayAnimation(p1.StayAnimation);
		}
	}

	private void OnMoveBegin(CampMovePathNode p1)
	{
		if (mCurPath != null)
		{
			mCharacterShow.PlayAnimation("Move");
		}
	}

	public void CreateTestChar(int p1)
	{
		ConfigDataCharacterRefreshInCamp configDataCharacterRefreshInCamp = ConfigDataLoader.Instance.GetConfigDataCharacterRefreshInCamp(p1);
		SetRefreshCfg(configDataCharacterRefreshInCamp, 0);
		CreateChr();
		Character.RefreshDialogueTest();
		if (Character.Hud != null)
		{
			Character.Hud.UpdateDialogHud();
		}
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(transform.position, 0.2f);
	}
}
