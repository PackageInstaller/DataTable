#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.AI;

namespace CSnap.Client;

public class DirectionGuideMultiPanelController : APanelController
{
	private const string Item_Normal = "item_normal";

	private const string Item_Turret = "item_turret";

	private const string Item_Occupy = "item_occupy";

	private const string Item_OccupyMode = "item_occupyMode";

	private MonoDirectionGuideMultiPanelController monoData;

	private RectTransform mRectTrans;

	private Dictionary<uint, DirectionGuideItem> mGuideItemDic = new Dictionary<uint, DirectionGuideItem>();

	private Dictionary<uint, DirectionGuideDataBase> mCachedDataDic = new Dictionary<uint, DirectionGuideDataBase>();

	private List<uint> mTmpList = new List<uint>();

	private List<DirectionGuideDataBase> mTmpSortDataList = new List<DirectionGuideDataBase>();

	private Dictionary<int, int> mLimitCountDic = new Dictionary<int, int>();

	private float mReSortTime = 0.8f;

	private float mCurSortCD;

	private Dictionary<uint, int> mOldDistanceRecord = new Dictionary<uint, int>();

	private Vector2 mScreenSize;

	private Vector2 mScreenCenter;

	private bool needChangeGuideLineChange;

	private int UpdateInterval = 8;

	private uint lastUpdateFrame;

	private HudState _hudState = HudState.GameResultHideUI | HudState.PlotHideUI | HudState.TimelineHideUI;

	private uint guideLineUid;

	private uint failCount;

	private Vector3[] shortPath;

	protected override void OnOpen()
	{
		mRectTrans = monoData.transform.GetComponent<RectTransform>();
		mCurSortCD = mReSortTime;
		lastUpdateFrame = (uint)Time.frameCount;
		UpdateInterval = (GameModeUtils.IsPVPMode(MonoSingleton<UIViewManager>.Instance.GetWorld()) ? 1 : 8);
		AddUpdate();
		SetScreen();
		Signals.Get<DirectionGuideLineChangeSignal>().AddListener(GetGuideLinePath);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		RemoveUpdate();
		Signals.Get<DirectionGuideLineChangeSignal>().RemoveListener(GetGuideLinePath);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		mTmpList.Clear();
		mTmpSortDataList.Clear();
		mCachedDataDic.Clear();
		mLimitCountDic.Clear();
		mOldDistanceRecord.Clear();
		foreach (KeyValuePair<uint, DirectionGuideItem> item in mGuideItemDic)
		{
			RecycleItem(item.Value);
		}
		mGuideItemDic.Clear();
		mRectTrans = null;
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	private void SetScreen()
	{
		mScreenSize = new Vector2(Screen.width, Screen.height);
		mScreenCenter = mScreenSize * 0.5f;
	}

	private DirectionGuideItem AddItem(int display)
	{
		DirectionGuideItem directionGuideItem = null;
		GameObject gameObject = display switch
		{
			1 => monoData.listItem.AddMultiItem("item_turret"), 
			3 => monoData.listItem.AddMultiItem("item_occupy"), 
			4 => monoData.listItem.AddMultiItem("item_occupyMode"), 
			_ => monoData.listItem.AddMultiItem("item_normal"), 
		};
		if (gameObject != null)
		{
			directionGuideItem = gameObject.GetComponent<DirectionGuideItem>();
		}
		if (directionGuideItem != null)
		{
			directionGuideItem.SetVisible(isShow: true);
		}
		return directionGuideItem;
	}

	private void RecycleItem(DirectionGuideItem item)
	{
		item.SetVisible(isShow: false);
		monoData.listItem.IdleItem(item.gameObject);
	}

	protected override void OnUpdate()
	{
		uint frameCount = (uint)Time.frameCount;
		if (frameCount - lastUpdateFrame < UpdateInterval)
		{
			return;
		}
		lastUpdateFrame = frameCount;
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (LevelUtils.ChecKWorldValid(world))
		{
			GameFaceDataComponent singletonComponent = world.GetSingletonComponent<GameFaceDataComponent>(createNew: false);
			if (singletonComponent != null)
			{
				OnDirectionGuideDataChangeNew(singletonComponent.DirectionGuideSet);
			}
		}
	}

	private void OnDirectionGuideDataChangeNew(HashSet<uint> _indexSet)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			return;
		}
		DirectionGuideService service = world.GetService<DirectionGuideService>("DirectionGuideService");
		if (service != null)
		{
			Camera main = Camera.main;
			SetScreen();
			UpdateInterval = Mathf.CeilToInt((float)_indexSet.Count * 0.5f);
			if (UpdateInterval > 8)
			{
				UpdateInterval = 8;
			}
			bool useOld = true;
			mCurSortCD -= world.ConstantCommandFrameInterval;
			if (mCurSortCD < 0f)
			{
				mCurSortCD = mReSortTime;
				useOld = false;
			}
			CalcSortList(service, _indexSet, useOld);
			bool flag = TickSortList(main, useOld);
			bool showAddLog = RecycleItems(service);
			DoRealShow(showAddLog);
			if (flag != needChangeGuideLineChange)
			{
				needChangeGuideLineChange = flag;
				LevelUtilityCommon.GuideLineActionSet(PawnUtil.LocalPlayerEntity(world), needChange: true);
			}
		}
	}

	private void CalcSortList(DirectionGuideService _directionGuideService, HashSet<uint> _indexSet, bool _useOld)
	{
		mTmpSortDataList.Clear();
		if (_useOld)
		{
			foreach (DirectionGuideDataBase value in mCachedDataDic.Values)
			{
				if (_indexSet.Contains(value.Index))
				{
					mTmpSortDataList.Add(value);
				}
			}
			return;
		}
		mLimitCountDic.Clear();
		foreach (uint item in _indexSet)
		{
			DirectionGuideDataBase directionGuideData = _directionGuideService.GetDirectionGuideData(item);
			if (directionGuideData != null)
			{
				InsertSortGuideData(directionGuideData);
			}
		}
	}

	private bool TickSortList(Camera _mainCam, bool _useOld)
	{
		mCachedDataDic.Clear();
		bool flag = false;
		for (int i = 0; i < mTmpSortDataList.Count; i++)
		{
			DirectionGuideDataBase directionGuideDataBase = mTmpSortDataList.get_Item(i);
			int value = 0;
			if (!_useOld && (!mLimitCountDic.TryGetValue(directionGuideDataBase.NavigationXls.ID, out value) || value == 0))
			{
				continue;
			}
			CalcViewPos(_mainCam, directionGuideDataBase);
			if (directionGuideDataBase.NavigationType == EDirectionGuideTargetType.MonsterDirection)
			{
				if (directionGuideDataBase.ViewPos.z > 0f)
				{
					continue;
				}
			}
			else if (directionGuideDataBase.Finished && directionGuideDataBase.CheckInView())
			{
				continue;
			}
			if (!flag && directionGuideDataBase.LevelType == EDirectionGuideLevelType.LevelMission)
			{
				flag = true;
			}
			if (!mCachedDataDic.ContainsKey(directionGuideDataBase.Index))
			{
				mCachedDataDic.Add(directionGuideDataBase.Index, directionGuideDataBase);
				if (!_useOld)
				{
					mLimitCountDic.set_Item(directionGuideDataBase.NavigationXls.ID, value - 1);
				}
			}
		}
		return flag;
	}

	private bool RecycleItems(DirectionGuideService _directionGuideService)
	{
		mTmpList.Clear();
		foreach (KeyValuePair<uint, DirectionGuideItem> item2 in mGuideItemDic)
		{
			if (!mCachedDataDic.ContainsKey(item2.Key))
			{
				mTmpList.Add(item2.Key);
			}
		}
		bool result = false;
		foreach (uint mTmp in mTmpList)
		{
			DirectionGuideItem item = mGuideItemDic.get_Item(mTmp);
			DirectionGuideDataBase directionGuideData = _directionGuideService.GetDirectionGuideData(mTmp);
			mGuideItemDic.Remove(mTmp);
			RecycleItem(item);
			result = true;
		}
		return result;
	}

	private void DoRealShow(bool _showAddLog)
	{
		foreach (DirectionGuideDataBase value2 in mCachedDataDic.Values)
		{
			if (value2 != null && value2.NavigationXls != null)
			{
				if (!mGuideItemDic.TryGetValue(value2.Index, out var value))
				{
					value = AddItem(value2.NavigationXls.DisplayType);
					mGuideItemDic.Add(value2.Index, value);
					value.InitData(mRectTrans, value2);
					value.PlayStartAnim();
				}
				else
				{
					value.RefreshData(value2);
				}
			}
		}
	}

	private void InsertSortGuideData(DirectionGuideDataBase _guideData)
	{
		if (!mLimitCountDic.ContainsKey(_guideData.NavigationXls.ID))
		{
			mLimitCountDic.Add(_guideData.NavigationXls.ID, _guideData.MaxShowNum);
		}
		for (int i = 0; i < mTmpSortDataList.Count; i++)
		{
			if (GetDistance(_guideData) < GetDistance(mTmpSortDataList.get_Item(i)))
			{
				mTmpSortDataList.Insert(i, _guideData);
				return;
			}
		}
		mTmpSortDataList.Add(_guideData);
	}

	private int GetDistance(DirectionGuideDataBase _guideData)
	{
		return _guideData.Distance;
	}

	private void GetGuideLinePath(bool needShow)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			return;
		}
		bool flag = false;
		if (needShow)
		{
			Entity entity = PawnUtil.LocalRoleEntity(world);
			if (entity == null)
			{
				Log.Error("角色坐标实体不存在");
				return;
			}
			TransformPositionComponent component = entity.GetComponent<TransformPositionComponent>();
			if (component == null)
			{
				Log.Error("角色坐标【TransformPositionComponent】组件获取失败");
				return;
			}
			Vector3 sourcePosition = component.LogicPosition.ToVector3();
			shortPath = null;
			float num = float.PositiveInfinity;
			foreach (DirectionGuideDataBase value in mCachedDataDic.Values)
			{
				if (value.LevelType != EDirectionGuideLevelType.LevelMission)
				{
					continue;
				}
				flag = true;
				NavMeshPath navMeshPath = new NavMeshPath();
				Vector3 realTargetPos = value.RealTargetPos;
				int areaMask = NavMeshUtilityCommon.GetAreaMask(world, (int)failCount);
				NavMesh.CalculatePath(sourcePosition, realTargetPos, areaMask, navMeshPath);
				switch (navMeshPath.status)
				{
				case NavMeshPathStatus.PathComplete:
				{
					float num2 = 0f;
					for (int i = 1; i < navMeshPath.corners.Length; i++)
					{
						num2 += Vector3.Distance(navMeshPath.corners[i - 1], navMeshPath.corners[i]);
					}
					if (num > num2)
					{
						num = num2;
						shortPath = navMeshPath.corners;
					}
					failCount = 0u;
					break;
				}
				case NavMeshPathStatus.PathPartial:
				case NavMeshPathStatus.PathInvalid:
					failCount++;
					if (failCount > 10)
					{
						LevelUtilityCommon.GuideLineActionSet(PawnUtil.LocalPlayerEntity(world), needChange: false);
						failCount = 0u;
					}
					return;
				}
			}
			if (shortPath != null)
			{
				failCount = 0u;
				for (int j = 0; j < shortPath.Length; j++)
				{
					shortPath[j].y += 0.5f;
				}
				LevelUtilityCommon.GuideLineActionSet(PawnUtil.LocalPlayerEntity(world), needChange: false);
				if (guideLineUid == 0)
				{
					guideLineUid = GuideLine.Spawn(shortPath, 0u, "FX_Scene_LeadingLine_01", hidePoint: true).uId;
				}
				else
				{
					GuideLine.ChangeLine(shortPath, guideLineUid, hidePoint: true);
				}
				return;
			}
		}
		if (guideLineUid != 0 || !flag)
		{
			GuideLine.LineFade(guideLineUid, show: false);
		}
		LevelUtilityCommon.GuideLineActionSet(PawnUtil.LocalPlayerEntity(world), needChange: false);
	}

	private void CalcViewPos(Camera _mainCam, DirectionGuideDataBase _guideData)
	{
		Vector3 realTargetPos = _guideData.RealTargetPos;
		Vector2 vector = _mainCam.WorldToScreenPoint(realTargetPos);
		Vector3 rhs = realTargetPos - _mainCam.transform.position;
		int num = 1;
		if (Vector3.Dot(_mainCam.transform.forward, rhs) <= 0f)
		{
			vector.x = mScreenSize.x - vector.x;
			vector.y = mScreenSize.y - vector.y;
			num = -1;
		}
		if (vector.x < 0f || vector.x > mScreenSize.x || vector.y < 0f || vector.y > mScreenSize.y)
		{
			num = -1;
		}
		vector -= mScreenCenter;
		_guideData.ViewPos = new Vector3(vector.x, vector.y, num);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoDirectionGuideMultiPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
