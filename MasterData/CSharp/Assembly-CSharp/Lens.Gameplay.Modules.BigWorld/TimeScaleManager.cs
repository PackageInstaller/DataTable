using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldElapse;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class TimeScaleManager : Singleton<TimeScaleManager>
{
	private List<Queue<int>> sortBucket = new List<Queue<int>>
	{
		new Queue<int>(),
		new Queue<int>(),
		new Queue<int>()
	};

	private readonly Dictionary<TimeScalePriority, int> timeScalePriorityDict = new Dictionary<TimeScalePriority, int>
	{
		{
			TimeScalePriority.Break,
			0
		},
		{
			TimeScalePriority.UltimateSkill,
			0
		},
		{
			TimeScalePriority.JointStrikeSkill,
			0
		},
		{
			TimeScalePriority.Dodge,
			1
		},
		{
			TimeScalePriority.PetCatch,
			1
		},
		{
			TimeScalePriority.PlayerSwitch,
			2
		},
		{
			TimeScalePriority.StoryPause,
			0
		},
		{
			TimeScalePriority.KiboArena,
			0
		}
	};

	public static readonly float DefaultScale = 1f;

	public const int InvalidIndex = -1;

	private List<TimeScaleChangeData> worldTimeScaleChange;

	private List<TimeScaleChangeData> entityTimeScaleChange;

	private HashSet<int> entityIgnoreScale;

	private int worldTimeScaleIndex = 1;

	private int entityTimeScaleIndex = 1;

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
		Singleton<TimeScaleManager>.p_instance.worldTimeScaleChange = new List<TimeScaleChangeData>();
		Singleton<TimeScaleManager>.p_instance.entityTimeScaleChange = new List<TimeScaleChangeData>();
		Singleton<TimeScaleManager>.p_instance.entityIgnoreScale = new HashSet<int>();
	}

	public override void ExitGame()
	{
		base.ExitGame();
		worldTimeScaleChange.Clear();
		entityTimeScaleChange.Clear();
		entityIgnoreScale.Clear();
	}

	public override void Update()
	{
		base.Update();
		WorldInternalTimeScaleUpdate();
		EntityTimeScaleUpdate();
	}

	public override void Reset()
	{
		base.Reset();
	}

	public static int SetGlobalTimeScaleCurve(MyCurve curve, float duration, TimeScalePriority priority, ECampTypeFilter campTypeFilter = ECampTypeFilter.ALL, EEntityTypeFilter entityTypeFilter = EEntityTypeFilter.Alive, float startTime = 0f, bool syncCameraTimeScale = false, Action callback = null)
	{
		if (duration <= float.Epsilon)
		{
			MJLog.LogError("[timeScale] 时间缓动时间不能为0");
			return -1;
		}
		TimeScaleChangeData item = new TimeScaleChangeData
		{
			syncCameraTimeScale = syncCameraTimeScale,
			curves = curve,
			duration = duration,
			remainTime = duration - startTime,
			priority = priority,
			callback = callback,
			campTypeFilter = campTypeFilter,
			entityTypeFilter = entityTypeFilter,
			index = Singleton<TimeScaleManager>.p_instance.worldTimeScaleIndex
		};
		Singleton<TimeScaleManager>.p_instance.worldTimeScaleChange.Add(item);
		return Singleton<TimeScaleManager>.p_instance.worldTimeScaleIndex++;
	}

	public static int SetGlobalTimeScaleForever(float timeScale, TimeScalePriority priority, ECampTypeFilter campTypeFilter = ECampTypeFilter.ALL, EEntityTypeFilter entityTypeFilter = EEntityTypeFilter.Alive, bool syncCameraTimeScale = false, Action callback = null)
	{
		TimeScaleChangeData item = new TimeScaleChangeData
		{
			syncCameraTimeScale = syncCameraTimeScale,
			remainTime = 1f,
			isForever = true,
			timeScale = timeScale,
			priority = priority,
			callback = callback,
			campTypeFilter = campTypeFilter,
			entityTypeFilter = entityTypeFilter,
			index = Singleton<TimeScaleManager>.p_instance.worldTimeScaleIndex
		};
		Singleton<TimeScaleManager>.p_instance.worldTimeScaleChange.Add(item);
		return Singleton<TimeScaleManager>.p_instance.worldTimeScaleIndex++;
	}

	public static void UpdateGlobalTimeScaleForever(int worldTimeScaleIndex, float timeScale)
	{
		for (int num = Singleton<TimeScaleManager>.p_instance.worldTimeScaleChange.Count - 1; num >= 0; num--)
		{
			TimeScaleChangeData timeScaleChangeData = Singleton<TimeScaleManager>.p_instance.worldTimeScaleChange.get_Item(num);
			if (timeScaleChangeData.index == worldTimeScaleIndex)
			{
				timeScaleChangeData.timeScale = timeScale;
				break;
			}
		}
	}

	public static int GetGlobalTimeScaleCurveCount()
	{
		if (Singleton<TimeScaleManager>.p_instance.worldTimeScaleChange != null)
		{
			return Singleton<TimeScaleManager>.p_instance.worldTimeScaleChange.Count;
		}
		return 0;
	}

	public static void RemoveGlobalTimeScale(int index)
	{
		for (int i = 0; i < Singleton<TimeScaleManager>.p_instance.worldTimeScaleChange.Count; i++)
		{
			TimeScaleChangeData value = Singleton<TimeScaleManager>.p_instance.worldTimeScaleChange.get_Item(i);
			if (value.index == index)
			{
				value.remainTime = 0f;
				Singleton<TimeScaleManager>.p_instance.worldTimeScaleChange.set_Item(i, value);
			}
		}
	}

	public static void SetEntityTimeScale(float scale, int entityId)
	{
		EntityManager.GetEntity(entityId)?.entity.data.SetSelfTimeScale(scale);
	}

	public static void RemoveEntityTimeScale(int index)
	{
		for (int i = 0; i < Singleton<TimeScaleManager>.p_instance.entityTimeScaleChange.Count; i++)
		{
			TimeScaleChangeData value = Singleton<TimeScaleManager>.p_instance.entityTimeScaleChange.get_Item(i);
			if (value.index == index)
			{
				value.remainTime = 0f;
				Singleton<TimeScaleManager>.p_instance.entityTimeScaleChange.set_Item(i, value);
			}
		}
	}

	public static void ResetGlobalTimeScale()
	{
		foreach (TimeScaleChangeData item in Singleton<TimeScaleManager>.p_instance.worldTimeScaleChange)
		{
			item.callback?.Invoke();
		}
		Singleton<TimeScaleManager>.p_instance.worldTimeScaleChange.Clear();
		AzurWorld.WorldElapseMgr.LocalTimeScale(DefaultScale, ETimePauseTypeFlag.EE3CMode);
		AzurWorld.WorldElapseMgr.CameraTimeScale(TimeManager.localTimeScale, ETimePauseTypeFlag.EE3CMode);
	}

	public static void SetEntityIgnoreGlobalTimeScale(bool isIgnore, int entityId)
	{
		if (isIgnore)
		{
			if (!Singleton<TimeScaleManager>.p_instance.entityIgnoreScale.Contains(entityId))
			{
				Singleton<TimeScaleManager>.p_instance.entityIgnoreScale.Add(entityId);
			}
		}
		else if (Singleton<TimeScaleManager>.p_instance.entityIgnoreScale.Contains(entityId))
		{
			Singleton<TimeScaleManager>.p_instance.entityIgnoreScale.Remove(entityId);
		}
	}

	public static bool IsEntityIgnoreGlobalTimeScale(int entityId)
	{
		return Singleton<TimeScaleManager>.p_instance.entityIgnoreScale.Contains(entityId);
	}

	public static void WorldTimeScaleUpdate()
	{
		Singleton<TimeScaleManager>.p_instance.WorldInternalTimeScaleUpdate();
	}

	private void WorldInternalTimeScaleUpdate()
	{
		if (TimeManager.ignoreCameraScale)
		{
			return;
		}
		float globalDeltaTime = TimeManager.globalDeltaTime;
		if (worldTimeScaleChange.Count <= 0)
		{
			return;
		}
		for (int num = worldTimeScaleChange.Count - 1; num >= 0; num--)
		{
			TimeScaleChangeData value = worldTimeScaleChange.get_Item(num);
			if (value.isForever)
			{
				if (value.remainTime <= 0f)
				{
					value.callback?.Invoke();
					worldTimeScaleChange.RemoveAt(num);
				}
			}
			else
			{
				value.remainTime -= globalDeltaTime;
				if (value.remainTime <= 0f)
				{
					value.callback?.Invoke();
					worldTimeScaleChange.RemoveAt(num);
				}
				else
				{
					worldTimeScaleChange.set_Item(num, value);
				}
			}
		}
		int num2 = PrioritySort();
		if (num2 != -1)
		{
			TimeScaleChangeData timeScaleChangeData = worldTimeScaleChange.get_Item(num2);
			if (timeScaleChangeData.isForever)
			{
				AzurWorld.WorldElapseMgr.LocalTimeScale(timeScaleChangeData.timeScale, ETimePauseTypeFlag.EE3CMode);
			}
			else
			{
				MyFloat myFloat = timeScaleChangeData.curves.Evaluate(1f - timeScaleChangeData.remainTime / timeScaleChangeData.duration);
				AzurWorld.WorldElapseMgr.LocalTimeScale(myFloat, ETimePauseTypeFlag.EE3CMode);
			}
			if (timeScaleChangeData.syncCameraTimeScale)
			{
				AzurWorld.WorldElapseMgr.CameraTimeScale(TimeManager.localTimeScale, ETimePauseTypeFlag.EE3CMode);
			}
		}
		else
		{
			AzurWorld.WorldElapseMgr.LocalTimeScale(DefaultScale, ETimePauseTypeFlag.EE3CMode);
			AzurWorld.WorldElapseMgr.CameraTimeScale(TimeManager.localTimeScale, ETimePauseTypeFlag.EE3CMode);
		}
	}

	private int PrioritySort()
	{
		for (int i = 0; i < 3; i++)
		{
			sortBucket.get_Item(i).Clear();
		}
		for (int num = worldTimeScaleChange.Count - 1; num >= 0; num--)
		{
			TimeScaleChangeData timeScaleChangeData = worldTimeScaleChange.get_Item(num);
			sortBucket.get_Item(timeScalePriorityDict.get_Item(timeScaleChangeData.priority)).Enqueue(num);
		}
		int result = default;
		for (int j = 0; j < 3; j++)
		{
			if (sortBucket.get_Item(j).TryPeek(ref result))
			{
				return result;
			}
		}
		return -1;
	}

	public static float GetTimeScale(ECampType campType, EEntityType entityType)
	{
		if (Singleton<TimeScaleManager>.p_instance.worldTimeScaleChange.Count > 0)
		{
			int num = Singleton<TimeScaleManager>.p_instance.PrioritySort(campType, entityType);
			if (num != -1)
			{
				TimeScaleChangeData timeScaleChangeData = Singleton<TimeScaleManager>.p_instance.worldTimeScaleChange.get_Item(num);
				if (timeScaleChangeData.isForever)
				{
					return timeScaleChangeData.timeScale;
				}
				return timeScaleChangeData.curves.Evaluate(1f - timeScaleChangeData.remainTime / timeScaleChangeData.duration);
			}
		}
		return DefaultScale;
	}

	private int PrioritySort(ECampType campType, EEntityType entityType)
	{
		for (int i = 0; i < 3; i++)
		{
			sortBucket.get_Item(i).Clear();
		}
		for (int num = worldTimeScaleChange.Count - 1; num >= 0; num--)
		{
			TimeScaleChangeData timeScaleChangeData = worldTimeScaleChange.get_Item(num);
			if ((campType == ECampType.None || ((uint)timeScaleChangeData.campTypeFilter & (uint)(1 << (int)campType)) != 0) && (entityType == EEntityType.None || ((ulong)timeScaleChangeData.entityTypeFilter & (ulong)(1L << (int)entityType)) != 0L))
			{
				sortBucket.get_Item(timeScalePriorityDict.get_Item(timeScaleChangeData.priority)).Enqueue(num);
			}
		}
		int result = default;
		for (int j = 0; j < 3; j++)
		{
			if (sortBucket.get_Item(j).TryPeek(ref result))
			{
				return result;
			}
		}
		return -1;
	}

	private void EntityTimeScaleUpdate()
	{
		float globalDeltaTime = TimeManager.globalDeltaTime;
		if (entityTimeScaleChange.Count <= 0)
		{
			return;
		}
		for (int num = entityTimeScaleChange.Count - 1; num >= 0; num--)
		{
			TimeScaleChangeData timeScaleChangeData = entityTimeScaleChange.get_Item(num);
			EntityHandle entity = EntityManager.GetEntity(timeScaleChangeData.entityId);
			if (entity == null)
			{
				timeScaleChangeData.callback?.Invoke();
				entityTimeScaleChange.RemoveAt(num);
			}
			else
			{
				timeScaleChangeData.remainTime -= globalDeltaTime;
				float selfTimeScale;
				if (timeScaleChangeData.remainTime <= 0f)
				{
					selfTimeScale = DefaultScale;
					timeScaleChangeData.callback?.Invoke();
					entityTimeScaleChange.RemoveAt(num);
				}
				else
				{
					selfTimeScale = timeScaleChangeData.curves.Evaluate(1f - timeScaleChangeData.remainTime / timeScaleChangeData.duration);
				}
				entity.entity.data.SetSelfTimeScale(selfTimeScale);
			}
		}
	}
}
