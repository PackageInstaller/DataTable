using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class OccupyProgressProxy_HealthCount : IOccupyProgressProxy
{
	private OverheatBarPanelController mPanelController;

	private World mWorld;

	private uint mEntityId;

	private int mAutoChangeValue;

	private ulong mLanguageId;

	private ulong mLastLanguageId;

	private float mCurValue;

	private int mMinValue;

	private int mMaxValue;

	private int? mTargetCurValue;

	public bool OnOpen(OverheatBarPanelController _panelController, InteractOccupyUIParamData _openData)
	{
		mPanelController = _panelController;
		mWorld = MonoSingleton<UIViewManager>.Instance.GetWorld();
		mTargetCurValue = null;
		mEntityId = _openData.InteractId;
		InteractLifeCountSingleComponent singletonComponent = mWorld.GetSingletonComponent<InteractLifeCountSingleComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return false;
		}
		mCurValue = singletonComponent.GetLifeCountCurValue(mEntityId);
		mPanelController.MonoData.imgOccupyBarBack.color = mPanelController.TeamColorList.get_Item(1);
		mPanelController.MonoData.imgOccupyBarForward.color = mPanelController.MonsColor;
		return true;
	}

	public void OnClose()
	{
		mLanguageId = 0uL;
		mLastLanguageId = 0uL;
		mCurValue = 0f;
		mTargetCurValue = null;
		mPanelController = null;
	}

	public bool OnUpdate()
	{
		if (!TickOpenData())
		{
			return false;
		}
		float num = mAutoChangeValue;
		if (mTargetCurValue.HasValue)
		{
			if ((float?)mTargetCurValue > mCurValue)
			{
				if (num > 0f)
				{
					float num2 = math.clamp(((float)mTargetCurValue.Value - mCurValue) / num + 1f, 1f, 2.5f);
					mCurValue += num * mWorld.ConstantCommandFrameInterval * num2;
					if (mCurValue > (float?)mTargetCurValue)
					{
						mCurValue = mTargetCurValue.Value;
						mTargetCurValue = null;
					}
				}
				else
				{
					float num3 = math.clamp(1f - ((float)mTargetCurValue.Value - mCurValue) / (0f - num), 0.1f, 0.6f);
					mCurValue += num * mWorld.ConstantCommandFrameInterval * num3;
					if (mCurValue < (float)mMinValue)
					{
						mCurValue = mMinValue;
					}
				}
			}
			else if ((float?)mTargetCurValue < mCurValue)
			{
				if (num < 0f)
				{
					float num4 = math.clamp((mCurValue - (float)mTargetCurValue.Value) / (0f - num) + 1f, 1f, 2.5f);
					mCurValue += num * mWorld.ConstantCommandFrameInterval * num4;
					if (mCurValue < (float?)mTargetCurValue)
					{
						mCurValue = mTargetCurValue.Value;
						mTargetCurValue = null;
					}
				}
				else
				{
					float num5 = math.clamp(1f - (mCurValue - (float)mTargetCurValue.Value) / num, 0.1f, 0.6f);
					mCurValue += num * mWorld.ConstantCommandFrameInterval * num5;
					if (mCurValue > (float)mMaxValue)
					{
						mCurValue = mMaxValue;
					}
				}
			}
		}
		else if (mAutoChangeValue != 0)
		{
			mCurValue += (float)mAutoChangeValue * Time.deltaTime;
			if (mCurValue > (float)mMaxValue)
			{
				mCurValue = mMaxValue;
			}
			else if (mCurValue < (float)mMinValue)
			{
				mCurValue = mMinValue;
			}
		}
		CalcLanguageId();
		CalcFillValue();
		return true;
	}

	private bool TickOpenData()
	{
		if (mWorld == null)
		{
			return false;
		}
		Entity entity = PawnUtil.LocalRoleEntity(mWorld);
		if (entity == null)
		{
			return false;
		}
		Entity entity2 = mWorld.GetEntity(mEntityId);
		if (entity2 == null)
		{
			return false;
		}
		BoundaryListenerComponent component = entity2.GetComponent<BoundaryListenerComponent, Game>();
		if (component == null)
		{
			return false;
		}
		if (!component.CheckInBoundary(entity))
		{
			return false;
		}
		InteractLifeCountSingleComponent singletonComponent = mWorld.GetSingletonComponent<InteractLifeCountSingleComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return false;
		}
		if (!singletonComponent.TryGetLifeCountData(mEntityId, out var _lifeCountData))
		{
			return false;
		}
		mMinValue = _lifeCountData.MinCount;
		mMaxValue = _lifeCountData.MaxCount;
		mTargetCurValue = _lifeCountData.CurCount;
		mAutoChangeValue = _lifeCountData.ChangePerSec;
		return true;
	}

	private void CalcLanguageId()
	{
		Entity entity = mWorld.GetEntity(mEntityId);
		if (entity == null)
		{
			return;
		}
		bool flag = Mathf.Approximately(mCurValue, mMaxValue) || Mathf.Approximately(mCurValue, mMinValue);
		switch (entity.GetComponent<BoundaryListenerComponent>().CurInBoudaryTeamType)
		{
		case EInBoundaryListenerTeam.BothPlayerAndMonster:
			mLanguageId = 18008uL;
			break;
		case EInBoundaryListenerTeam.OnlyMonsterTeam:
			mLanguageId = (ulong)(flag ? 0 : 18007);
			break;
		case EInBoundaryListenerTeam.OnlyPlayerTeam:
			mLanguageId = (ulong)(flag ? 0 : 18006);
			break;
		case EInBoundaryListenerTeam.NoPlayerOrMonster:
			mLanguageId = 0uL;
			break;
		}
		if (mLanguageId == 0L)
		{
			UIUtils.SetActive(mPanelController.MonoData.txtOccupyProgress.gameObject, flag: false);
			return;
		}
		UIUtils.SetActive(mPanelController.MonoData.txtOccupyProgress.gameObject, flag: true);
		if (mLanguageId != mLastLanguageId)
		{
			mLastLanguageId = mLanguageId;
			mPanelController.MonoData.txtOccupyProgress.SetText(mLanguageId);
		}
	}

	private void CalcFillValue()
	{
		mPanelController.MonoData.imgOccupyBarForward.fillAmount = 1f - (mCurValue - (float)mMinValue) / (float)(mMaxValue - mMinValue);
	}
}
