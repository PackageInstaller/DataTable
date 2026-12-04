#define LOG_PUBLISH
using CSnap.Core;
using CustomGamePlay;
using TMPro;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class MissionSpecialDetailInfoItem : MonoBehaviour
{
	[Header("特殊描述Root")]
	public GameObject RootObj;

	[Header("特殊描述文本")]
	public TextMeshProUGUI Text;

	[HideInInspector]
	[DontSerialize]
	public bool IsNavigationDetail = true;

	private long mParentMissionId;

	private uint mConditionIndex;

	private int mEventNameCnt;

	private EMissionSpecialDetailType mDetailType;

	private EDirectionGuideTargetType mNavigationType;

	private string mOriginalDescStr = string.Empty;

	private uint mDirectionGuideIndex;

	private bool mHasDescText;

	public bool HasDescText => mHasDescText;

	public bool CheckDetailType(EMissionSpecialDetailType _detailType)
	{
		return _detailType == mDetailType;
	}

	public bool InitData(World _world, long _parentMissionId, LevelMissionConditionBase _conditionBase, EMissionSpecialDetailType _detailType, EDirectionGuideTargetType _navigationType, int _eventNameCnt)
	{
		mParentMissionId = _parentMissionId;
		mConditionIndex = _conditionBase.Index;
		mEventNameCnt = _eventNameCnt;
		mDetailType = _detailType;
		mNavigationType = _navigationType;
		mHasDescText = false;
		if (!CreateDirectionGuide(_world, _conditionBase))
		{
			return false;
		}
		RefreshNavigationDesc(_world, _conditionBase);
		RefreshTimeCountDesc(_world, _conditionBase);
		return true;
	}

	public void ResetData(World _world)
	{
		RemoveDirectionGuide(_world);
		mEventNameCnt = 0;
		mConditionIndex = 0u;
		mParentMissionId = 0L;
		mDetailType = EMissionSpecialDetailType.None;
		mNavigationType = EDirectionGuideTargetType.None;
	}

	private bool CreateDirectionGuide(World _world, LevelMissionConditionBase _conditionBase)
	{
		if (!CheckDetailType(EMissionSpecialDetailType.NavigationDetail))
		{
			return true;
		}
		DirectionGuideService service = _world.GetService<DirectionGuideService>("DirectionGuideService");
		if (service == null)
		{
			return false;
		}
		LevelMissionNavigation navigationXls = _conditionBase.NavigationXls;
		if (navigationXls == null)
		{
			return false;
		}
		string value = string.Empty;
		if (navigationXls.Spedesc.HasValue && !(navigationXls.Spedesc <= 0))
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)navigationXls.Spedesc.Value, out value);
		}
		if (mEventNameCnt >= _conditionBase.ConditionXls.EvnetNameParam.Count)
		{
			Log.Error($"[LevelMission][DirectionGuide]CreateDirectionGuide Error. mEventNameCnt >= _conditionBase.ConditionXls.EvnetNameParam.Count.  MissionId : {mParentMissionId} ConditionId : {_conditionBase.Id} Navigationid : {navigationXls.ID} mEventNameCnt : {mEventNameCnt} _conditionBase.ConditionXls.EvnetNameParam.Count : {_conditionBase.ConditionXls.EvnetNameParam.Count}");
			return false;
		}
		string targetEventName = ((-1 == mEventNameCnt) ? string.Empty : _conditionBase.ConditionXls.EvnetNameParam.get_Item(mEventNameCnt));
		DirectionGuideSpawnData _spawnData = new DirectionGuideSpawnData
		{
			NavigationId = _conditionBase.NavigationXls.ID,
			LevelType = EDirectionGuideLevelType.LevelMission,
			SourceId = service.GenerateSourceId(),
			SubSourceId = mParentMissionId,
			TargetEntityId = 0u,
			TargetEventName = targetEventName,
			TargetEntityTag = LevelMissionUtils.GetDirectionGuideTargetTagType(_conditionBase),
			TargetShift = Vector3.zero
		};
		DirectionGuideDataBase directionGuideDataBase = service.AddDirectionGuide(_world, ref _spawnData);
		if (directionGuideDataBase == null)
		{
			return false;
		}
		mDirectionGuideIndex = directionGuideDataBase.Index;
		mOriginalDescStr = value;
		return true;
	}

	private void RemoveDirectionGuide(World _world)
	{
		if (CheckDetailType(EMissionSpecialDetailType.NavigationDetail))
		{
			DirectionGuideService directionGuideService = _world?.GetService<DirectionGuideService>("DirectionGuideService");
			if (directionGuideService != null)
			{
				directionGuideService.RemoveDirectionGuideByIndex(_world, mDirectionGuideIndex);
				mDirectionGuideIndex = 0u;
			}
		}
	}

	private void RefreshNavigationDesc(World _world, LevelMissionConditionBase _conditionBase)
	{
		if (!CheckDetailType(EMissionSpecialDetailType.NavigationDetail))
		{
			return;
		}
		DirectionGuideService service = _world.GetService<DirectionGuideService>("DirectionGuideService");
		if (service != null && _conditionBase != null && _conditionBase.NavigationXls != null)
		{
			string distanceDescStr = service.GetDistanceDescStr(_conditionBase.NavigationXls.ID, mDirectionGuideIndex, mOriginalDescStr);
			Text.SetText(distanceDescStr);
			if (!string.IsNullOrEmpty(distanceDescStr))
			{
				mHasDescText = true;
			}
		}
	}

	private void RefreshTimeCountDesc(World _world, LevelMissionConditionBase _conditionBase)
	{
		if (CheckDetailType(EMissionSpecialDetailType.TimeCountDetail))
		{
			float createTime = _conditionBase.CreateTime;
			float totalTime = _conditionBase.TotalTime;
			float num = createTime + totalTime - _world.CommandFrameTime;
			if (num < 0f)
			{
				num = 0f;
			}
			Text.SetText(Util.TimeFormatParse((int)num, ":", Util.TimeFormatEnum.HMS, string.Empty));
			mHasDescText = true;
		}
	}

	public void RefreshData(World _world, LevelMissionConditionBase _conditionBase)
	{
		RefreshNavigationDesc(_world, _conditionBase);
		RefreshTimeCountDesc(_world, _conditionBase);
	}

	public bool CheckShow(World _world)
	{
		if (CheckDetailType(EMissionSpecialDetailType.TimeCountDetail))
		{
			return true;
		}
		if (CheckDetailType(EMissionSpecialDetailType.NavigationDetail))
		{
			if (!mHasDescText)
			{
				return false;
			}
			DirectionGuideService service = _world.GetService<DirectionGuideService>("DirectionGuideService");
			if (service == null)
			{
				return false;
			}
			DirectionGuideDataBase directionGuideData = service.GetDirectionGuideData(mDirectionGuideIndex);
			if (directionGuideData == null)
			{
				return false;
			}
			if (directionGuideData.Finished)
			{
				return false;
			}
			if (directionGuideData.HangingUp)
			{
				return false;
			}
			return directionGuideData.Distance > 0;
		}
		return false;
	}
}
