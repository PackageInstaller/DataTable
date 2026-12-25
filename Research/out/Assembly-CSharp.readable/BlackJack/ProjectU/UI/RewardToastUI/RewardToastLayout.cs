using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.RewardToastUI;

public class RewardToastLayout : UIControllerBase
{
	private static int AutoId;

	public string Id;

	public Queue<IToastData> m_dataQueue = new Queue<IToastData>();

	public GameObjectPool<RewardToastView> m_poolOfRewardView;

	public GameObjectPool<FatigueToastView> m_poolOfFatigueView;

	public IEnumerator m_doShowToastViews;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public VerticalLayoutGroup m_layout;

	[AutoBind("./RewardTipsItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefabOfRewardView;

	[AutoBind("./FatigueTipsItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefabOfFatigueView;

	[Header("每项出现的间隔时间(秒)")]
	public float Delay = 0.7f;

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[RewardToastLayout] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[RewardToastLayout] {p1}");
		}
	}

	public static void LogWarning(string p1)
	{
		Debug.LogWarning($"[RewardToastLayout] {p1}");
	}

	public static void LogError(string p1)
	{
		Debug.LogError($"[RewardToastLayout] {p1}");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitViews();
	}

	private void InitViews()
	{
		m_doShowToastViews = null;
		m_dataQueue.Clear();
		(m_layout.transform as RectTransform).anchorMin = new Vector2(0.5f, 0.5f);
		(m_layout.transform as RectTransform).anchorMax = new Vector2(0.5f, 0.5f);
		(m_layout.transform as RectTransform).pivot = new Vector2(0.5f, 0f);
		m_layout.childAlignment = TextAnchor.LowerCenter;
		m_layout.gameObject.GetOrAddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
		m_poolOfRewardView = new GameObjectPool<RewardToastView>();
		m_poolOfRewardView.Setup(m_prefabOfRewardView, m_layout.gameObject);
		m_prefabOfRewardView.SetActiveSafely(p2: false);
		m_poolOfFatigueView = new GameObjectPool<FatigueToastView>();
		m_poolOfFatigueView.Setup(m_prefabOfFatigueView, m_layout.gameObject);
		m_prefabOfFatigueView.SetActiveSafely(p2: false);
	}

	private void OnDisable()
	{
		m_doShowToastViews = null;
		StopAllCoroutines();
		m_dataQueue.Clear();
	}

	private void OnEnable()
	{
	}

	public void SetWorldPosition(Vector3 p1)
	{
		p1.z = 0f;
		transform.position = p1;
		transform.SetLocalPositionZ(0f);
	}

	public void SetAnchoredPosition(Vector2 p1)
	{
		(transform as RectTransform).anchoredPosition = p1;
	}

	public void HideAllToastViews()
	{
		if (m_poolOfRewardView != null)
		{
			m_poolOfRewardView.Deactive();
		}
		if (m_poolOfFatigueView != null)
		{
			m_poolOfFatigueView.Deactive();
		}
	}

	public void ShowToastViews(List<IToastData> p1)
	{
		try
		{
			if (!gameObject.activeInHierarchy)
			{
				LogWarning(Id + ": Not activeInHierarchy");
				return;
			}
			if (p1.IsNullOrEmpty())
			{
				LogWarning(Id + ": No data to enqueue");
				return;
			}
			p1.ForEach((IToastData item) =>
			{
				m_dataQueue.Enqueue(item);
			});
			Log(string.Format("{0}: dataQueue + {1} = {2}, cort {3}", Id, p1.Count, m_dataQueue.Count, (m_doShowToastViews == null) ? "create" : "exist"));
			if (m_doShowToastViews == null)
			{
				HideAllToastViews();
				m_doShowToastViews = DoShowToastViews();
				StartCoroutine(m_doShowToastViews);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
		}
	}

	private IEnumerator DoShowToastViews()
	{
		int index = 0;
		while (m_dataQueue.Count > 0)
		{
			IToastData p = m_dataQueue.Dequeue();
			IToastView toastView = CreateToastView(p);
			if (toastView == null)
			{
				LogError(Id + ": Create toastView failed!");
				continue;
			}
			toastView.GameObjectName = $"{toastView.GetType().Name}_{index++}";
			toastView.SetActive(p1: true);
			toastView.Inflate(p);
			if (m_dataQueue.Count > 0)
			{
				toastView.Play(null);
				yield return new WaitForSeconds(Delay);
				continue;
			}
			bool isFinalOnePlayEnd = false;
			toastView.Play(() =>
			{
				isFinalOnePlayEnd = true;
			});
			float beginWait = Time.realtimeSinceStartup;
			yield return new WaitUntil(() => isFinalOnePlayEnd || m_dataQueue.Count > 0);
			if (m_dataQueue.Count > 0)
			{
				float num = Delay - (Time.realtimeSinceStartup - beginWait);
				if (num > 0.01f)
				{
					yield return new WaitForSeconds(num);
				}
			}
			if (CheckLayoutReturnToPool())
			{
				break;
			}
		}
		m_doShowToastViews = null;
	}

	private IToastView CreateToastView(IToastData p1)
	{
		if (p1 is RewardToastData && m_poolOfRewardView != null)
		{
			return m_poolOfRewardView.Allocate();
		}
		if (p1 is FatigueToastData && m_poolOfFatigueView != null)
		{
			return m_poolOfFatigueView.Allocate();
		}
		return null;
	}

	public bool CheckLayoutReturnToPool()
	{
		if (m_dataQueue.Count > 0)
		{
			return false;
		}
		int num = 0;
		if (m_poolOfRewardView != null)
		{
			num += Enumerable.Count(m_poolOfRewardView.GetList(), (RewardToastView p1) => p1.IsActiveSelf);
		}
		if (m_poolOfFatigueView != null)
		{
			num += Enumerable.Count(m_poolOfFatigueView.GetList(), (FatigueToastView p1) => p1.IsActiveSelf);
		}
		if (num == 0)
		{
			gameObject.SetActiveSafely(p2: false);
			return true;
		}
		return false;
	}

	private static string GenAutoId()
	{
		int autoId = AutoId;
		AutoId++;
		return $"_AUTO_{autoId}";
	}

	public void SetId(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			Id = GenAutoId();
		}
		else
		{
			Id = p1;
		}
	}
}
