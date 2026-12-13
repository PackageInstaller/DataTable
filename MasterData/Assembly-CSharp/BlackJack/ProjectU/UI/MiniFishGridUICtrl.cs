using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using MarchingBytes;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class MiniFishGridUICtrl : UIControllerBase
{
	private Dictionary<int, int> m_fishPointWeightDic = new Dictionary<int, int>();

	public GameObject m_gridItemObj;

	public GameObject m_fishPointObj;

	public bool m_active;

	public int m_width;

	public int m_height;

	public System.Random m_random;

	public ConfigDataFishMapInfo m_fishMapConf;

	private float m_curRefreshTime;

	private float m_refreshTime = 2f;

	public GameObjectPool<MiniFishGridItemUICtrl> m_gridItemCtrls = new GameObjectPool<MiniFishGridItemUICtrl>();

	public List<MiniFishPointItemCtrl> m_activeFishPointCtrls = new List<MiniFishPointItemCtrl>();

	private List<MiniFishPointItemCtrl> m_tmpFishPointCtrls = new List<MiniFishPointItemCtrl>();

	private EasyObjectPool m_fishPool;

	private Dictionary<int, int> m_weightDic = new Dictionary<int, int>();

	public void Init(int _1, int _1, GameObject _1, GameObject _1)
	{
		m_width = _1;
		m_height = _1;
		m_gridItemObj = _1;
		m_fishPointObj = _1;
		m_gridItemCtrls.Setup(m_gridItemObj, gameObject);
		int num = Size();
		m_gridItemCtrls.Deactive();
		for (int i = 0; i < num; i++)
		{
			bool _2 = false;
			m_gridItemCtrls.Allocate(out _2).m_index = i;
		}
		if (m_fishPool == null)
		{
			m_fishPool = gameObject.GetComponent<EasyObjectPool>();
			if (m_fishPool == null)
			{
				m_fishPool = gameObject.AddComponent<EasyObjectPool>();
				m_fishPool.poolInfo = new PoolInfo[1]
				{
					new PoolInfo
					{
						fixedSize = false,
						poolSize = 2,
						poolName = "FishPool",
						prefab = m_fishPointObj
					}
				};
				m_fishPool.CreatePools();
				m_fishPool.EventOnPoolObjectCreated += OnItemCreate;
			}
		}
	}

	public void ShowView(ConfigDataFishMapInfo _1)
	{
		m_fishMapConf = _1;
		m_active = true;
		gameObject.SetActiveSafely(_1: true);
		m_weightDic.Clear();
		foreach (FishPointRandomInfo fishPointWeight in m_fishMapConf.FishPointWeightList)
		{
			m_weightDic.Add(fishPointWeight.Id, fishPointWeight.Weight);
		}
		if (Singleton<FishGameContext>.Instance.GetFishStatus == FishStatus.FishPower)
		{
			foreach (FishPointRandomInfo fishPointSpecialWeight in m_fishMapConf.FishPointSpecialWeightList)
			{
				if (m_weightDic.ContainsKey(fishPointSpecialWeight.Id))
				{
					m_weightDic.get_Item(fishPointSpecialWeight.Id) += fishPointSpecialWeight.Weight;
				}
				else
				{
					m_weightDic.Add(fishPointSpecialWeight.Id, fishPointSpecialWeight.Weight);
				}
			}
		}
		m_refreshTime = ((_1.RefreshTime > 0) ? ((float)_1.RefreshTime / 1000f) : 2f);
		for (int i = 0; i < m_fishMapConf.MaxFishPoint / 2; i++)
		{
			ShowFishPoint();
		}
	}

	public void Hide()
	{
		m_active = false;
		gameObject.SetActiveSafely(_1: false);
	}

	public void Tick(float _1)
	{
		if (!m_active)
		{
			return;
		}
		m_tmpFishPointCtrls.Clear();
		m_tmpFishPointCtrls.AddRange(m_activeFishPointCtrls);
		foreach (MiniFishPointItemCtrl tmpFishPointCtrl in m_tmpFishPointCtrls)
		{
			tmpFishPointCtrl.Tick(_1);
		}
		m_curRefreshTime += _1;
		if (m_curRefreshTime >= m_refreshTime)
		{
			m_curRefreshTime = 0f;
			ShowFishPoint();
		}
	}

	public int Size()
	{
		return m_width * m_height;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private bool ShowFishPoint()
	{
		if (m_activeFishPointCtrls.Count >= m_fishMapConf.MaxFishPoint)
		{
			return false;
		}
		m_random = new System.Random(Time.frameCount);
		MiniFishGridItemUICtrl randomPos = GetRandomPos();
		ConfigDataFishPointInfo randomFishPoint = GetRandomFishPoint();
		GameObject objectFromPool = m_fishPool.GetObjectFromPool("FishPool");
		MiniFishPointItemCtrl miniFishPointItemCtrl = objectFromPool.GetComponent<MiniFishPointItemCtrl>();
		if (miniFishPointItemCtrl == null)
		{
			miniFishPointItemCtrl = GameObjectUtility.AddControllerToGameObject<MiniFishPointItemCtrl>(objectFromPool);
			miniFishPointItemCtrl.OnEnd += OnFishPointEnd;
		}
		m_activeFishPointCtrls.Add(miniFishPointItemCtrl);
		int num = 0;
		if (randomPos != null)
		{
			num = randomPos.m_index;
			objectFromPool.transform.SetParent(randomPos.transform);
			objectFromPool.transform.localPosition = Vector3.zero;
			objectFromPool.transform.localScale = Vector3.one;
		}
		else
		{
			Debug.LogError("in ShowFishPoint, get parentCtrl error !!!");
		}
		miniFishPointItemCtrl.ShowView(randomFishPoint, num);
		return true;
	}

	private ConfigDataFishPointInfo GetRandomFishPoint()
	{
		int randomBumberByAccumulateWeight = m_random.GetRandomBumberByAccumulateWeight(m_weightDic);
		return ConfigDataLoader.Instance.GetConfigDataFishPointInfo(randomBumberByAccumulateWeight);
	}

	private MiniFishGridItemUICtrl GetRandomPos()
	{
		int num = 0;
		int num2 = ((m_activeFishPointCtrls.Count <= 0) ? 1 : m_activeFishPointCtrls.Count);
		List<int> randomNums = m_random.GetRandomNums(0, Size(), num2);
		List<int> list = new List<int>();
		foreach (MiniFishPointItemCtrl activeFishPointCtrl in m_activeFishPointCtrls)
		{
			list.Add(activeFishPointCtrl.Pos());
		}
		foreach (int item in randomNums)
		{
			if (!list.Contains(item))
			{
				num = item;
			}
		}
		if (m_gridItemCtrls.GetList().Count <= num)
		{
			return null;
		}
		return m_gridItemCtrls.GetList().get_Item(num);
	}

	private void OnItemCreate(string _1, GameObject _1)
	{
		GameObjectUtility.AddControllerToGameObject<MiniFishPointItemCtrl>(_1).OnEnd += OnFishPointEnd;
	}

	private void OnFishPointEnd(MiniFishPointItemCtrl _1, bool _1)
	{
		ConfigDataFishPointInfo fishPointInfo = _1.m_fishPointConf;
		if (fishPointInfo == null)
		{
			Debug.LogError("fishPointInfo is null");
			fishPointInfo = ConfigDataLoader.Instance.GetConfigDataFishPointInfo(101);
		}
		m_fishPointWeightDic.Clear();
		foreach (GetFishInfo item in fishPointInfo.Fish)
		{
			if (m_fishPointWeightDic.ContainsKey(item.Id))
			{
				m_fishPointWeightDic.get_Item(item.Id) += item.Weight;
			}
			else
			{
				m_fishPointWeightDic.Add(item.Id, item.Weight);
			}
		}
		int randomBumberByAccumulateWeight = new System.Random(Time.frameCount).GetRandomBumberByAccumulateWeight(m_fishPointWeightDic);
		ConfigDataFishInfo conf = ConfigDataLoader.Instance.GetConfigDataFishInfo(randomBumberByAccumulateWeight);
		if (_1)
		{
			Singleton<EventManager>.Instance._0024WNb(EventID.Fish_FishPoint_Start_Click, conf, fishPointInfo, _1.transform);
			if (Singleton<FishGameContext>.Instance.GetFishStatus == FishStatus.Normal)
			{
				_1.SetDropAni(null, conf);
				m_curRefreshTime -= 2f;
				AudioPlayUtility.PlaySoundIndependently("UI_XinNian_DianJiYuWo");
				LockUITask.ShowLockUI(LockUIType.GameLock);
				Singleton<TimerManager>.Instance.Start(2.3f, () =>
				{
					LockUITask.HideLockUI();
					if (Singleton<FishGameContext>.Instance.GetCurrentState() == E_FishGameState.Running)
					{
						Singleton<EventManager>.Instance._0024WNb(EventID.Fish_FishPoint_Click, conf, fishPointInfo, _1.transform);
						HideCtrl(_1);
					}
				});
				return;
			}
			LockUITask.ShowLockUI(LockUIType.GameLock);
			m_curRefreshTime -= 1.2f;
			AudioPlayUtility.PlaySoundIndependently("UI_XinNian_MoYuDianJi");
			_1.SetGetFishState();
			Singleton<TimerManager>.Instance.Start(1.3f, () =>
			{
				if (Singleton<FishGameContext>.Instance.GetCurrentState() == E_FishGameState.Running)
				{
					HideCtrl(_1);
				}
			});
			Singleton<TimerManager>.Instance.Start(0.5f, () =>
			{
				LockUITask.HideLockUI();
				if (Singleton<FishGameContext>.Instance.GetCurrentState() == E_FishGameState.Running)
				{
					Singleton<EventManager>.Instance._0024WNb(EventID.Fish_FishPoint_Click, conf, fishPointInfo, _1.transform);
				}
			});
		}
		else
		{
			HideCtrl(_1);
		}
	}

	private void HideCtrl(MiniFishPointItemCtrl _1)
	{
		_1.Hide();
		m_fishPool.ReturnObjectToPool(_1.gameObject);
		m_activeFishPointCtrls.Remove(_1);
		m_curRefreshTime = 0f;
	}
}
