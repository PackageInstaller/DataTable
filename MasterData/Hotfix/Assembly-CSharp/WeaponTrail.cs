using System.Collections.Generic;
using Ara;
using UnityEngine;

public class WeaponTrail : MonoBehaviour
{
	public class TrailParam
	{
		public string trailActionName;

		public float actionInterval;

		public float actionDelay;

		public float lifeTime;

		public float actionTimer;

		public float delayTimer;

		public AnimationCurve trailCurve;

		public Material[] trailMats;

		public List<TrailMatProperty> propertyList = new List<TrailMatProperty>();
	}

	[Header("初始普通拖尾数量")]
	public int normalTrailPoolCount = 2;

	[Header("普通状态拖尾配置")]
	public TrailAsset normalTrail;

	[Header("普通状态拖尾资源")]
	public AraTrail _araNormalTrail;

	[Header("初始狂暴拖尾数量")]
	public int rageTrailPoolCount = 2;

	[Header("狂暴状态拖尾配置")]
	public TrailAsset rageTrail;

	[Header("狂暴状态拖尾资源")]
	public AraTrail _araRageTrail;

	private TrailAsset activeTrail;

	private TrailType currentTrailType;

	[HideInInspector]
	public int trailID;

	[Header("动画拖尾数据")]
	public List<TrailCurveData> trailDataList = new List<TrailCurveData>();

	public float timeInterval = 0.0001f;

	private Dictionary<int, List<AraTrail>> _trailPool = new Dictionary<int, List<AraTrail>>();

	private List<AraTrail> _trailNormalPool = new List<AraTrail>();

	private Dictionary<int, List<AraTrail>> _toBeRecycleTrail = new Dictionary<int, List<AraTrail>>();

	private Dictionary<int, Dictionary<AraTrail, TrailParam>> _updateTrailParam = new Dictionary<int, Dictionary<AraTrail, TrailParam>>();

	private void Awake()
	{
		activeTrail = normalTrail;
		initTrailPool();
		initTrailData();
	}

	private void initTrailPool()
	{
		if (_araNormalTrail != null)
		{
			List<AraTrail> list = new List<AraTrail>();
			list.Add(_araNormalTrail);
			_trailPool.Add(0, list);
			for (int i = 1; i < normalTrailPoolCount; i++)
			{
				createTrail(TrailType.Normal);
			}
		}
		if (_araRageTrail != null)
		{
			List<AraTrail> list2 = new List<AraTrail>();
			list2.Add(_araRageTrail);
			_trailPool.Add(1, list2);
			for (int j = 1; j < rageTrailPoolCount; j++)
			{
				createTrail(TrailType.Rage);
			}
		}
	}

	private void createTrail(TrailType trailType)
	{
		AraTrail araTrail = null;
		switch (trailType)
		{
		case TrailType.Normal:
			araTrail = _araNormalTrail;
			break;
		case TrailType.Rage:
			araTrail = _araRageTrail;
			break;
		}
		if (!(araTrail != null))
		{
			return;
		}
		AraTrail araTrail2 = Object.Instantiate(araTrail);
		if ((bool)araTrail2)
		{
			Transform transform = araTrail2.transform;
			Transform transform2 = araTrail.transform;
			transform.SetParent(base.transform);
			transform.localPosition = transform2.localPosition;
			transform.localRotation = transform2.localRotation;
			transform.localScale = transform2.localScale;
			if (_trailPool.ContainsKey((int)trailType))
			{
				_trailPool.get_Item((int)trailType).Add(araTrail2);
				return;
			}
			List<AraTrail> list = new List<AraTrail>();
			list.Add(araTrail2);
			_trailPool.Add((int)trailType, list);
		}
	}

	private void recycleTrail(int trailType, AraTrail trail)
	{
		trail.time = 0f;
		trail.Clear();
		if (!_toBeRecycleTrail.ContainsKey(trailType))
		{
			_toBeRecycleTrail.Add(trailType, new List<AraTrail>());
		}
		_toBeRecycleTrail.get_Item(trailType).Add(trail);
		if (!_trailPool.ContainsKey(trailType))
		{
			_trailPool.Add(trailType, new List<AraTrail>());
		}
		_trailPool.get_Item(trailType).Add(trail);
	}

	public void RecycleAllTrail()
	{
		foreach (KeyValuePair<int, Dictionary<AraTrail, TrailParam>> item in _updateTrailParam)
		{
			foreach (KeyValuePair<AraTrail, TrailParam> item2 in item.Value)
			{
				AraTrail key = item2.Key;
				if (key != null)
				{
					recycleTrail(item.Key, key);
				}
			}
		}
		_toBeRecycleTrail.Clear();
		_updateTrailParam.Clear();
	}

	private void checkRemove()
	{
		if (_toBeRecycleTrail.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, List<AraTrail>> item in _toBeRecycleTrail)
		{
			if (!_updateTrailParam.ContainsKey(item.Key))
			{
				continue;
			}
			Dictionary<AraTrail, TrailParam> dictionary = _updateTrailParam.get_Item(item.Key);
			if (dictionary == null)
			{
				continue;
			}
			for (int i = 0; i < item.Value.Count; i++)
			{
				if (dictionary.ContainsKey(item.Value.get_Item(i)))
				{
					dictionary.Remove(item.Value.get_Item(i));
				}
			}
		}
		_toBeRecycleTrail.Clear();
	}

	public void ChangeTrailAsset(TrailType trailType)
	{
		switch (trailType)
		{
		case TrailType.Normal:
			activeTrail = normalTrail;
			break;
		case TrailType.Rage:
			activeTrail = rageTrail;
			break;
		}
		currentTrailType = trailType;
		initTrailData();
	}

	private void initTrailData()
	{
		if (activeTrail != null)
		{
			trailDataList = activeTrail.trailDataList;
		}
	}

	private AraTrail getTrail()
	{
		if (_trailPool.Count < 1)
		{
			createTrail(currentTrailType);
		}
		List<AraTrail> list = _trailPool.get_Item((int)currentTrailType);
		if (list.Count < 1)
		{
			return null;
		}
		AraTrail araTrail = list.get_Item(list.Count - 1);
		list.RemoveAt(list.Count - 1);
		araTrail.Clear();
		araTrail.time = 0f;
		araTrail.stopEmit = false;
		return araTrail;
	}

	public void PlayTrail(string actionName)
	{
		if (activeTrail == null)
		{
			return;
		}
		TrailCurveData trailCurveData = null;
		for (int i = 0; i < trailDataList.Count; i++)
		{
			if (trailDataList.get_Item(i).actionName == actionName)
			{
				trailCurveData = trailDataList.get_Item(i);
				break;
			}
		}
		if (trailCurveData == null)
		{
			return;
		}
		AraTrail trail = getTrail();
		if (!(trail == null))
		{
			if (!_updateTrailParam.ContainsKey((int)currentTrailType))
			{
				_updateTrailParam.Add((int)currentTrailType, new Dictionary<AraTrail, TrailParam>());
			}
			Dictionary<AraTrail, TrailParam> dictionary = _updateTrailParam.get_Item((int)currentTrailType);
			if (!dictionary.ContainsKey(trail))
			{
				TrailParam value = new TrailParam
				{
					actionInterval = trailCurveData.trailLength,
					lifeTime = trailCurveData.lifeTime,
					actionDelay = 0f,
					actionTimer = 0f,
					delayTimer = 0f,
					trailCurve = trailCurveData.trailCurve,
					trailMats = trail.materials,
					propertyList = trailCurveData.matPropertyList
				};
				dictionary.Add(trail, value);
			}
		}
	}

	private void updateMaterialProperty(float percent, Material[] trailMats, List<TrailMatProperty> propertyList)
	{
		if (trailMats == null || trailMats.Length == 0 || propertyList == null || propertyList.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < trailMats.Length; i++)
		{
			for (int j = 0; j < propertyList.Count; j++)
			{
				Material material = trailMats[i];
				if (material != null && propertyList.get_Item(j).matNameList.Contains(material.name))
				{
					string propertyName = propertyList.get_Item(j).propertyName;
					if (material.HasProperty(propertyName))
					{
						float value = propertyList.get_Item(j).propertyCurve.Evaluate(percent);
						material.SetFloat(propertyName, value);
					}
				}
			}
		}
	}

	private void updateOneTrailParam(float deltaTime, int trailType, AraTrail trail, TrailParam param)
	{
		if (trail == null)
		{
			return;
		}
		if (param.delayTimer < param.actionDelay)
		{
			param.delayTimer += deltaTime;
			trail.time = 0f;
			return;
		}
		param.actionTimer += deltaTime;
		if (param.actionTimer < param.lifeTime)
		{
			if (param.actionTimer < param.actionInterval)
			{
				float time = param.actionTimer / param.actionInterval;
				float time2 = param.trailCurve.Evaluate(time);
				trail.time = time2;
			}
			float percent = param.actionTimer / param.lifeTime;
			updateMaterialProperty(percent, param.trailMats, param.propertyList);
			if (param.actionTimer >= param.actionInterval)
			{
				trail.EndTrail();
			}
			trail.UpdateTrail(deltaTime);
		}
		else
		{
			recycleTrail(trailType, trail);
		}
	}

	public void UpdateTrail(float deltaTime)
	{
		if (deltaTime < timeInterval || _updateTrailParam.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, Dictionary<AraTrail, TrailParam>> item in _updateTrailParam)
		{
			Dictionary<AraTrail, TrailParam> value = item.Value;
			if (value.Count <= 0)
			{
				continue;
			}
			foreach (KeyValuePair<AraTrail, TrailParam> item2 in value)
			{
				updateOneTrailParam(deltaTime, item.Key, item2.Key, item2.Value);
			}
		}
		checkRemove();
	}
}
