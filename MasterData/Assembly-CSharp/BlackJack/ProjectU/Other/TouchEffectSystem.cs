using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.UI;
using UnityEngine;

namespace BlackJack.ProjectU.Other;

public class TouchEffectSystem : Singleton<TouchEffectSystem>
{
	private enum EInventoryObj
	{
		ClickPool,
		TouchPool,
		Camera
	}

	private class TouchInfo
	{
		public int fingerId;

		public Vector2 position;

		public TouchPhase phase;

		public GameObject touchObj;
	}

	private Camera m_camera;

	private GameObjectPool m_clickPool;

	private GameObjectPool m_touchPool;

	private bool m_isActive;

	private List<TouchInfo> m_touchInfoList = new List<TouchInfo>(10);

	private List<GameObject> m_clickObjList = new List<GameObject>(10);

	private List<float> m_clickTimeList = new List<float>(10);

	private List<TouchInfo> m_tempTouchInfoList = new List<TouchInfo>();

	protected override void Init()
	{
		Input.multiTouchEnabled = true;
		Input.simulateMouseWithTouches = false;
		base.Init();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/Resources_ABS/TouchEffectPool.prefab"));
		Object.DontDestroyOnLoad(gameObject);
		GameObjectInventory component = gameObject.GetComponent<GameObjectInventory>();
		m_clickPool = component.GetComponent<GameObjectPool>(0);
		m_touchPool = component.GetComponent<GameObjectPool>(1);
		m_camera = component.GetComponent<Camera>(2);
		Singleton<TickManager>.Instance.RegisterGlobalTick(Tick);
		m_clickPool.Init();
		m_touchPool.Init();
	}

	protected override void UnInit()
	{
		base.UnInit();
		Singleton<TickManager>.Instance.UnregisterGlobalTick(Tick);
	}

	public void SetActive(bool _1)
	{
		m_clickPool.SetActiveSafely(_1);
		m_touchPool.SetActiveSafely(_1);
	}

	private TouchInfo GetTouchInfo(int _1)
	{
		for (int i = 0; i < m_touchInfoList.Count; i++)
		{
			if (m_touchInfoList.get_Item(i).fingerId == _1)
			{
				return m_touchInfoList.get_Item(i);
			}
		}
		TouchInfo touchInfo = new TouchInfo();
		touchInfo.fingerId = _1;
		m_touchInfoList.Add(touchInfo);
		return touchInfo;
	}

	public void Tick(float _1)
	{
		if (m_camera == null)
		{
			return;
		}
		for (int i = 0; i < 3; i++)
		{
			if (Input.GetMouseButtonDown(i))
			{
				TouchInfo touchInfo = GetTouchInfo(i);
				touchInfo.phase = TouchPhase.Began;
				touchInfo.position = Input.mousePosition;
				m_tempTouchInfoList.Add(touchInfo);
			}
			else if (Input.GetMouseButton(i))
			{
				TouchInfo touchInfo2 = GetTouchInfo(i);
				touchInfo2.phase = TouchPhase.Moved;
				touchInfo2.position = Input.mousePosition;
				m_tempTouchInfoList.Add(touchInfo2);
			}
			else
			{
				TouchInfo touchInfo3 = GetTouchInfo(i);
				touchInfo3.phase = TouchPhase.Ended;
				touchInfo3.position = Input.mousePosition;
				m_tempTouchInfoList.Add(touchInfo3);
			}
		}
		for (int j = 0; j < m_touchInfoList.Count; j++)
		{
			if (!m_tempTouchInfoList.Contains(m_touchInfoList.get_Item(j)))
			{
				m_touchInfoList.get_Item(j).phase = TouchPhase.Ended;
			}
		}
		m_tempTouchInfoList.Clear();
		for (int num = m_touchInfoList.Count - 1; num >= 0; num--)
		{
			TouchInfo touchInfo4 = m_touchInfoList.get_Item(num);
			switch (touchInfo4.phase)
			{
			case TouchPhase.Began:
			case TouchPhase.Moved:
			case TouchPhase.Stationary:
			{
				Vector3 vector = m_camera.ScreenToWorldPoint(touchInfo4.position);
				vector.z += 10f;
				if (touchInfo4.touchObj == null)
				{
					CreateClickEffect(vector);
					touchInfo4.touchObj = m_touchPool.Fetch().obj;
				}
				touchInfo4.touchObj.transform.position = vector;
				break;
			}
			case TouchPhase.Ended:
			case TouchPhase.Canceled:
				if (touchInfo4.touchObj != null)
				{
					m_touchPool.Release(touchInfo4.touchObj);
					touchInfo4.touchObj = null;
				}
				break;
			}
		}
		for (int num2 = m_clickTimeList.Count - 1; num2 >= 0; num2--)
		{
			m_clickTimeList.get_Item(num2) -= _1;
			if (m_clickTimeList.get_Item(num2) < 0f)
			{
				m_clickPool.Release(m_clickObjList.get_Item(num2));
				m_clickObjList.RemoveAt(num2);
				m_clickTimeList.RemoveAt(num2);
			}
		}
	}

	private void CreateClickEffect(Vector3 _1)
	{
		GameObject obj = m_clickPool.Fetch().obj;
		obj.transform.position = _1;
		m_clickObjList.Add(obj);
		m_clickTimeList.Add(1f);
		Singleton<EventManager>.Instance._0024vNb(EventID.GlobalFingerClick);
	}

	public void LogOutStartingTouches()
	{
		for (int i = 0; i < Input.touchCount; i++)
		{
			TipWindowUITask.ShowTipWindow("Touch: " + Input.touches[i].fingerId + ", " + Input.touches[i].phase);
		}
		for (int j = 0; j < m_touchInfoList.Count; j++)
		{
			TipWindowUITask.ShowTipWindow("Info: " + m_touchInfoList.get_Item(j).fingerId + ", " + m_touchInfoList.get_Item(j).phase);
		}
	}
}
