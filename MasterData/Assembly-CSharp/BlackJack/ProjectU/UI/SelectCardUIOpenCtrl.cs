using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using DG.Tweening;
using MarchingBytes;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SelectCardUIOpenCtrl : UIControllerBase, IPointerClickHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
{
	public struct LinePoint
	{
		public Vector2 Pos;

		public float Len;
	}

	private PointerEventData tempEventdt = new PointerEventData(null);

	private float mfLastClickTime;

	public Action mOnDragEnd;

	public Action<bool> mOnSkip;

	public List<GameObject> mDrawObjects = new List<GameObject>();

	public List<GameObject> mDrawStars = new List<GameObject>();

	public List<GameObject> mDrawLines = new List<GameObject>();

	public int mDrawStarCount;

	public EasyObjectPool m_drawPool;

	public Vector2 mLastDrawVel;

	public Vector2 mLastDrawPos;

	public GameObject mCurLine;

	public static string starpoolname = "Star";

	public static string linepoolname = "Line";

	public static int starcount = 14;

	[AutoBind("./PointGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./PointGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_StarGroup;

	[AutoBind("./DrawImage", AutoBindAttribute.InitState.NotInit, false)]
	public RawImage m_drawImg;

	[AutoBind("./SkipButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skipBtn;

	[AutoBind("./Center", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_centergo;

	public bool m_bDrawBegin;

	public bool m_bDrawOver;

	public UIProcess CreateShowUIProcess()
	{
		ResetState();
		m_bDrawOver = false;
		m_bDrawBegin = false;
		m_StarGroup.SetActiveSafely(p2: true);
		m_skipBtn.SetActiveSafely(p2: false);
		m_drawImg.SetActiveSafely(p2: false);
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> p1) =>
		{
			gameObject.SetActive(value: true);
			p1(obj: true);
		});
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_drawPool == null)
		{
			m_drawPool = gameObject.GetComponent<EasyObjectPool>();
			if (m_drawPool == null)
			{
				GameObject prefab = ResourceManager.Instance.LoadAssetSync<GameObject>(SelectCardUITask.starPrefabResName);
				GameObject prefab2 = ResourceManager.Instance.LoadAssetSync<GameObject>(SelectCardUITask.linePrefabResName);
				m_drawPool = gameObject.AddComponent<EasyObjectPool>();
				m_drawPool.poolInfo = new PoolInfo[2]
				{
					new PoolInfo
					{
						fixedSize = false,
						poolSize = 12,
						poolName = starpoolname,
						prefab = prefab
					},
					new PoolInfo
					{
						fixedSize = false,
						poolSize = 12,
						poolName = linepoolname,
						prefab = prefab2
					}
				};
			}
		}
		m_drawPool.CreatePools();
		m_skipBtn.onClick.AddListener(OnClickSkip);
	}

	public override void Clear()
	{
		base.Clear();
		ResetState();
	}

	private void ResetState()
	{
		foreach (GameObject mDrawObject in mDrawObjects)
		{
			m_drawPool.ReturnObjectToPool(mDrawObject);
		}
		mDrawObjects.Clear();
		mDrawStars.Clear();
		mDrawLines.Clear();
	}

	private void UpdateTouch()
	{
		for (int i = 0; i < Input.touchCount && i <= 0; i++)
		{
			Touch touch = Input.GetTouch(i);
			if (touch.phase == TouchPhase.Began)
			{
				tempEventdt.position = touch.position;
				tempEventdt.delta = touch.deltaPosition;
				OnBeginDrag(tempEventdt);
			}
			else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
			{
				tempEventdt.position = touch.position;
				tempEventdt.delta = touch.deltaPosition;
				OnEndDrag(tempEventdt);
			}
			else if (touch.phase == TouchPhase.Moved)
			{
				tempEventdt.position = touch.position;
				tempEventdt.delta = touch.deltaPosition;
				OnDrag(tempEventdt);
			}
		}
	}

	private void OnClickSkip()
	{
		if (m_bDrawOver && mOnSkip != null)
		{
			mOnSkip(obj: true);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mDrawObjects.Clear();
	}

	public void OnBeginDrag(PointerEventData p1)
	{
		if (Input.touchCount <= 1 && !m_bDrawOver)
		{
			BeginDrawStar(p1);
		}
	}

	public void OnEndDrag(PointerEventData p1)
	{
		if (!m_bDrawOver && m_bDrawBegin)
		{
			EndDrawStar(p1);
			m_skipBtn.SetActiveSafely(p2: true);
			if (mOnDragEnd != null)
			{
				mOnDragEnd();
			}
		}
	}

	public void SetDragCallback(Action p1)
	{
		mOnDragEnd = p1;
	}

	public void SetOnSkipCallback(Action<bool> p1)
	{
		mOnSkip = p1;
	}

	public void OnDrag(PointerEventData p1)
	{
		if (!m_bDrawOver && m_bDrawBegin)
		{
			UpdateDrawStar(p1);
		}
	}

	private void Update()
	{
		UpdateTouch();
	}

	private void BeginDrawStar(PointerEventData p1)
	{
		ResetState();
		mDrawObjects.Clear();
		mDrawStars.Clear();
		mDrawLines.Clear();
		mLastDrawPos = p1.position;
		mLastDrawVel = p1.delta;
		if (mLastDrawVel.sqrMagnitude < 0.01f)
		{
			mLastDrawVel = new Vector2(1f, 0f);
		}
		mDrawStarCount = 0;
		mCurLine = null;
		m_bDrawBegin = true;
		m_StarGroup.SetActiveSafely(p2: false);
		Singleton<SDKProxy>.Instance.Event(125);
	}

	private void UpdateDrawStar(PointerEventData p1)
	{
		if (mDrawStarCount >= starcount)
		{
			return;
		}
		bool flag = mDrawStarCount == 0;
		if (!flag && (p1.position - mLastDrawPos).sqrMagnitude > 15000f && Math.Abs(Vector2.Angle(p1.delta, mLastDrawVel)) > 30f)
		{
			flag = true;
		}
		if (flag)
		{
			DrawStar(p1.position);
			mDrawStarCount++;
			if (mDrawStarCount > 1)
			{
				if (mCurLine == null)
				{
					DrawLine(mLastDrawPos, p1.position);
				}
				else
				{
					SetLine(mCurLine, mLastDrawPos, p1.position);
				}
				mCurLine = null;
				mLastDrawVel = p1.position - mLastDrawPos;
			}
			mLastDrawPos = p1.position;
		}
		else if (mDrawStarCount > 0)
		{
			if (mCurLine == null)
			{
				mCurLine = DrawLine(mLastDrawPos, p1.position);
			}
			else
			{
				SetLine(mCurLine, mLastDrawPos, p1.position);
			}
		}
	}

	private void EndDrawStar(PointerEventData p1)
	{
		BeginStarMove();
		m_bDrawOver = true;
	}

	private void BeginStarMove()
	{
		for (int i = 0; i < mDrawLines.Count; i++)
		{
			mDrawLines.get_Item(i).SetActiveSafely(p2: false);
		}
		Vector2 vector = m_centergo.localPosition;
		for (int j = 0; j < mDrawStars.Count; j++)
		{
			Transform transtomove = mDrawStars.get_Item(j).transform;
			DOTween.To(() => transtomove.localPosition, (Vector3 p1) =>
			{
				transtomove.localPosition = p1;
			}, vector, 1.4f).OnComplete(() =>
			{
			});
		}
	}

	private void DrawStar(Vector2 p1)
	{
		GameObject objectFromPool = m_drawPool.GetObjectFromPool(starpoolname);
		if (objectFromPool != null)
		{
			mDrawObjects.Add(objectFromPool);
			mDrawStars.Add(objectFromPool);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(transform as RectTransform, p1, SceneManager.Instance.m_uiSceneGroup1Camera, out var localPoint);
			objectFromPool.transform.SetParent(transform);
			objectFromPool.transform.localPosition = localPoint;
			float num = (float)(Time.frameCount % 10 - 5) / 12f;
			objectFromPool.transform.localScale = Vector3.one * (1f + num);
		}
	}

	private GameObject DrawLine(Vector2 p1, Vector2 p2)
	{
		GameObject objectFromPool = m_drawPool.GetObjectFromPool(linepoolname);
		if (objectFromPool != null)
		{
			mDrawObjects.Add(objectFromPool);
			mDrawLines.Add(objectFromPool);
			objectFromPool.transform.SetParent(transform);
			SetLine(objectFromPool, p1, p2);
		}
		return objectFromPool;
	}

	public void SetLine(GameObject p1, Vector2 p2, Vector2 p3)
	{
		Vector3 position = SceneManager.Instance.m_uiSceneGroup1Camera.ScreenToWorldPoint(new Vector3(p2.x, p2.y, 5f));
		Vector3 position2 = SceneManager.Instance.m_uiSceneGroup1Camera.ScreenToWorldPoint(new Vector3(p3.x, p3.y, 5f));
		LineRenderer componentInChildren = p1.GetComponentInChildren<LineRenderer>();
		if (componentInChildren != null && componentInChildren.positionCount >= 2)
		{
			componentInChildren.useWorldSpace = true;
			componentInChildren.SetPosition(0, position);
			componentInChildren.SetPosition(1, position2);
		}
	}

	public void OnPointerClick(PointerEventData p1)
	{
		if (m_bDrawOver)
		{
			if (mfLastClickTime > 0f && Time.realtimeSinceStartup - mfLastClickTime < 0.2f && mOnSkip != null)
			{
				mOnSkip(obj: false);
			}
			mfLastClickTime = Time.realtimeSinceStartup;
		}
	}
}
