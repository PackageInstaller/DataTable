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

	public bool IsValid(ConfigDataActivityCharacterInCamp _1, int _1 = 0)
	{
		return ((uint)((1 << (int)_1.ValidCampSlotType) | _1) & (uint)SlotType) != 0;
	}

	public bool IsValid(int _1)
	{
		return ((uint)(1 << _1) & (uint)SlotType) != 0;
	}

	public void InitialRefreshCfg(bool _1)
	{
		if (!_1)
		{
			mOldConfig = mSelectConfig;
		}
		mSelectConfig = null;
		ConfigID = 0;
		mChrID = 0;
	}

	public static bool IsSameCharacter(ConfigDataActivityCharacterInCamp _1, ConfigDataActivityCharacterInCamp _1)
	{
		if (_1 == _1)
		{
			return true;
		}
		return _1.CharacterID == _1.CharacterID;
	}

	public bool TrySetRefreshCfg(ConfigDataActivityCharacterInCamp _1, ConfigDataActivityCharacterInCamp _1, List<ConfigDataActivityCharacterInCamp> _1 = null, int _1 = 0)
	{
		if (AnimationID > 0)
		{
			_1 = 0;
		}
		if (!string.IsNullOrEmpty(Animation))
		{
			_1 = 0;
		}
		if (!IsValid(_1, _1))
		{
			return false;
		}
		if (_1 == null)
		{
			return true;
		}
		int num = CaculateRefreshCfgPriority(_1);
		int num2 = CaculateRefreshCfgPriority(_1);
		if (mOldConfig != null)
		{
			if (IsSameCharacter(_1, mOldConfig))
			{
				num++;
			}
			if (IsSameCharacter(_1, mOldConfig))
			{
				num2++;
			}
		}
		if (num > num2)
		{
			_1?.Clear();
			return true;
		}
		if (num == num2 && _1 != null)
		{
			return true;
		}
		return false;
	}

	public void SetRefreshCfg(ConfigDataActivityCharacterInCamp _1)
	{
		mSelectConfig = _1;
		ConfigID = _1.ID;
	}

	public void SetCharacterID(int _1)
	{
		mChrID = _1;
	}

	public static int CaculateRefreshCfgPriority(ConfigDataActivityCharacterInCamp _1)
	{
		int priority = _1.Priority;
		priority += ActivityCampMapTask.FuncDialogPriority(_1);
		List<int> customCharIds = ActivityCampMapTask.GetCustomCharIds();
		if (customCharIds != null && customCharIds.Count > 0 && customCharIds.Contains(_1.CharacterID))
		{
			priority += 10;
		}
		return priority;
	}

	private void OnEnable()
	{
		if (mCharacterShow != null)
		{
			mCharacterShow.PlayAnimation(StayAnimation, _1: false);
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
					mCharacterShow.PlayAnimation(StayAnimation, _1: false);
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
			mCharacterShow.PlayAnimation(StayAnimation, _1: false);
		}
	}

	public ActivityCampCharacter GetClickChr(Transform _1)
	{
		if (mCharacterShow.GetShowCharObj == null)
		{
			return null;
		}
		if (transform == mCharacterShow.GetShowCharObj.transform || _1.IsChildOf(mCharacterShow.GetShowCharObj.transform))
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
