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

	public static void Log(string _1, bool _1 = false)
	{
		if (_1)
		{
			Debug.Log($"[RewardToastLayout] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[RewardToastLayout] {_1}");
		}
	}

	public static void LogWarning(string _1)
	{
		Debug.LogWarning($"[RewardToastLayout] {_1}");
	}

	public static void LogError(string _1)
	{
		Debug.LogError($"[RewardToastLayout] {_1}");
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
		m_prefabOfRewardView.SetActiveSafely(_1: false);
		m_poolOfFatigueView = new GameObjectPool<FatigueToastView>();
		m_poolOfFatigueView.Setup(m_prefabOfFatigueView, m_layout.gameObject);
		m_prefabOfFatigueView.SetActiveSafely(_1: false);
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

	public void SetWorldPosition(Vector3 _1)
	{
		_1.z = 0f;
		transform.position = _1;
		transform.SetLocalPositionZ(0f);
	}

	public void SetAnchoredPosition(Vector2 _1)
	{
		(transform as RectTransform).anchoredPosition = _1;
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

	public void ShowToastViews(List<IToastData> _1)
	{
		try
		{
			if (!gameObject.activeInHierarchy)
			{
				LogWarning(Id + ": Not activeInHierarchy");
				return;
			}
			if (_1.IsNullOrEmpty())
			{
				LogWarning(Id + ": No data to enqueue");
				return;
			}
			_1.ForEach((IToastData item) =>
			{
				m_dataQueue.Enqueue(item);
			});
			Log(string.Format("{0}: dataQueue + {1} = {2}, cort {3}", Id, _1.Count, m_dataQueue.Count, (m_doShowToastViews == null) ? "create" : "exist"));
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
			IToastData toastData = m_dataQueue.Dequeue();
			IToastView toastView = CreateToastView(toastData);
			if (toastView == null)
			{
				LogError(Id + ": Create toastView failed!");
				continue;
			}
			toastView.GameObjectName = $"{toastView.GetType().Name}_{index++}";
			toastView.SetActive(_1: true);
			toastView.Inflate(toastData);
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

	private IToastView CreateToastView(IToastData _1)
	{
		if (_1 is RewardToastData && m_poolOfRewardView != null)
		{
			return m_poolOfRewardView.Allocate();
		}
		if (_1 is FatigueToastData && m_poolOfFatigueView != null)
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
			num += Enumerable.Count(m_poolOfRewardView.GetList(), (RewardToastView rewardToastView) => rewardToastView.IsActiveSelf);
		}
		if (m_poolOfFatigueView != null)
		{
			num += Enumerable.Count(m_poolOfFatigueView.GetList(), (FatigueToastView fatigueToastView) => fatigueToastView.IsActiveSelf);
		}
		if (num == 0)
		{
			gameObject.SetActiveSafely(_1: false);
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

	public void SetId(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			Id = GenAutoId();
		}
		else
		{
			Id = _1;
		}
	}
}
