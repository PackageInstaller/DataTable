using System.Collections.Generic;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.ActivityCamp;

public class ActivityCharacterSlotSetting : MonoBehaviour
{
	[Tooltip("插槽类型")]
	public ActivityCampSlotType SlotType;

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

	private ConfigDataActivityCharacterInCamp mOldConfig;

	private ConfigDataActivityCharacterInCamp mSelectConfig;

	private ActivityCampCharacter mCharacterShow;

	private int mChrID;

	public int CurAnimationID
	{
		get
		{
			if (mCharacterShow.OperationConf != null && OperationAnimationID > 0)
			{
				return OperationAnimationID;
			}
			if (mCharacterShow != null && mCharacterShow.Conf != null && mCharacterShow.Conf.StayAnimation > 0)
			{
				return mCharacterShow.Conf.StayAnimation;
			}
			return AnimationID;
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
				ConfigDataActivityCampAnimation configDataActivityCampAnimation = ConfigDataLoader.Instance.GetConfigDataActivityCampAnimation(curAnimationID);
				if (configDataActivityCampAnimation != null)
				{
					animation = configDataActivityCampAnimation.Name;
				}
			}
			return animation;
		}
	}

	public ActivityCampCharacter Character => mCharacterShow;

	public ConfigDataActivityCharacterInCamp RefreshChrConf => mSelectConfig;

	private void Awake()
	{
		if (mCharacterShow == null)
		{
			if (IsValid(11))
			{
				mCharacterShow = new ActivityCampCharacterChest();
			}
			else
			{
				mCharacterShow = new ActivityCampCharacter();
			}
		}
		mCharacterShow.SetParent(this);
	}

	public void Clear()
	{
		mCharacterShow.Destroy();
	}

	public bool IsValid(ConfigDataActivityCharacterInCamp p1, int p2 = 0)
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

	public static bool IsSameCharacter(ConfigDataActivityCharacterInCamp p1, ConfigDataActivityCharacterInCamp p2)
	{
		if (p1 == p2)
		{
			return true;
		}
		return p1.CharacterID == p2.CharacterID;
	}

	public bool TrySetRefreshCfg(ConfigDataActivityCharacterInCamp p1, ConfigDataActivityCharacterInCamp p2, List<ConfigDataActivityCharacterInCamp> p3 = null, int p4 = 0)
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

	public void SetRefreshCfg(ConfigDataActivityCharacterInCamp p1)
	{
		mSelectConfig = p1;
		ConfigID = p1.ID;
	}

	public void SetCharacterID(int p1)
	{
		mChrID = p1;
	}

	public static int CaculateRefreshCfgPriority(ConfigDataActivityCharacterInCamp p1)
	{
		int priority = p1.Priority;
		priority += ActivityCampMapTask.FuncDialogPriority(p1);
		List<int> customCharIds = ActivityCampMapTask.GetCustomCharIds();
		if (customCharIds != null && customCharIds.Count > 0 && customCharIds.Contains(p1.CharacterID))
		{
			priority += 10;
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

	public void CreateChr()
	{
		if (mSelectConfig == null)
		{
			if (mChrID > 0)
			{
				if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(mChrID) != null)
				{
					mCharacterShow.CreateCharacterByID(mChrID);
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
		else
		{
			mChrID = mSelectConfig.CharacterID;
			mCharacterShow.CreateCharacter(mSelectConfig);
			mCharacterShow.RefreshDialogue();
			mCharacterShow.PlayAnimation(StayAnimation, p2: false);
		}
	}

	public ActivityCampCharacter GetClickChr(Transform p1)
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
		if (ActivityCampMapTask.Instance != null)
		{
			mCharacterShow.Update(Time.deltaTime);
		}
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(transform.position, 0.2f);
	}
}
