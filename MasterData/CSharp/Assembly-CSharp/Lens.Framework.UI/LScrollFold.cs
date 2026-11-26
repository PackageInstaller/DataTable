using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lens.Framework.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public class LScrollFold : UIBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler
{
	private struct ScrollToInfo
	{
		public bool isHandling;

		public int child;

		public bool needAnim;
	}

	public GameObject prefab;

	[SerializeField]
	public string CsModuleName;

	[SerializeField]
	private int m_totalCount;

	public Action<GameObject, int, bool> onAddHandler;

	public Action<GameObject, int, bool> onDeleteHandler;

	public Action onBeginDrag;

	[SerializeField]
	private RectTransform m_contentRect;

	[SerializeField]
	private RectTransform m_poolRoot;

	[SerializeField]
	public RectTransform tail;

	public RectTransform viewport;

	public string AudioFold;

	public string AudioUnFold;

	private float m_timeAudio;

	private int m_cellNum;

	private float m_cellWidth;

	private float m_totalWidth;

	public Dictionary<int, UIModule> tableComponent;

	private readonly Dictionary<int, LScrollFoldCell> m_activeCells = new Dictionary<int, LScrollFoldCell>();

	private readonly Dictionary<LScrollFoldCell, int> m_cellToIndex = new Dictionary<LScrollFoldCell, int>();

	private readonly Queue<LScrollFoldCell> m_pool = new Queue<LScrollFoldCell>();

	private readonly List<int> m_recycleIndices = new List<int>(16);

	private bool m_isOnDrag;

	private bool m_isOnAnim;

	private int m_previewBaseIndex;

	private bool m_isPreviewing;

	[Range(0f, 1f)]
	public float foldAnimProgress = 1f;

	[SerializeField]
	[Range(0.01f, 1f)]
	private float m_rendererFadeOutProgress = 0.4f;

	private bool m_onFoldAnim;

	private float m_distance;

	private float m_dragRawDistance;

	private float m_startDistance;

	private int m_maxIndex;

	private const int MinVisiblePageCount = 4;

	[SerializeField]
	private float m_maxLeftOverdragDistance = 180f;

	private int m_animTarget;

	private float m_animTime;

	public float animTotalTime = 0.3f;

	[SerializeField]
	private AnimationCurve m_pageAnimCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	private float m_animStartDistance;

	private int m_AudioTarget;

	private Vector2 m_curPos;

	private Vector2 m_lastPosition;

	private Vector2 m_pivot0 = new Vector2(0f, 0.5f);

	private Vector2 m_pivot05 = new Vector2(0.5f, 0.5f);

	private Vector2 m_pivot1 = new Vector2(1f, 0.5f);

	private ScrollToInfo m_scrollToInfo;

	public int startIndex { get; private set; }

	public bool isAnimating => m_isOnAnim;

	public int totalCount
	{
		get
		{
			return m_totalCount;
		}
		set
		{
			m_totalCount = value;
		}
	}

	protected override void Awake()
	{
		if (m_contentRect == null)
		{
			m_contentRect = GetComponent<RectTransform>();
		}
		Init();
	}

	private void Init()
	{
		m_cellNum = Mathf.Max(0, m_totalCount);
		if (prefab == null || m_cellNum == 0)
		{
			m_cellWidth = 0f;
			m_totalWidth = 0f;
			return;
		}
		RectTransform component = prefab.GetComponent<RectTransform>();
		m_cellWidth = component.rect.width;
		m_totalWidth = m_cellWidth * (float)m_cellNum;
		m_pivot0.y = component.pivot.y;
		m_pivot05.y = component.pivot.y;
		m_pivot1.y = component.pivot.y;
		int num = Mathf.Max(0, m_cellNum - 4);
		m_maxIndex = num / 2 * 2;
		if ((bool)viewport)
		{
			float num2 = (viewport.rect.width - (tail ? tail.rect.width : 0f)) / m_cellWidth;
			int value = (m_cellNum + 1 - (int)num2) / 2 * 2;
			m_maxIndex = Mathf.Clamp(value, 0, m_maxIndex);
		}
	}

	private void Update()
	{
		if (foldAnimProgress < 1f)
		{
			m_onFoldAnim = true;
			FoldAnimTransform();
		}
		else if (m_onFoldAnim)
		{
			m_onFoldAnim = false;
			FoldAnimTransform();
			Init();
			DealTransform(m_distance);
		}
		else if (m_isOnDrag)
		{
			DealTransform(m_distance);
		}
		else
		{
			if (!m_isOnAnim)
			{
				return;
			}
			if (m_scrollToInfo.isHandling)
			{
				ScrollToHandle();
				if (!m_isOnAnim)
				{
					return;
				}
			}
			m_animTarget = Mathf.Clamp(m_animTarget, 0, m_maxIndex);
			float num = (float)m_animTarget * m_cellWidth;
			if (animTotalTime <= 0f)
			{
				m_isOnAnim = false;
				DealTransform(num);
				return;
			}
			m_animTime += Time.deltaTime;
			float num2 = Mathf.Clamp01(m_animTime / animTotalTime);
			float t = EvaluatePageAnimationProgress(num2);
			if (num2 >= 1f)
			{
				m_isOnAnim = false;
				DealTransform(num);
			}
			else
			{
				DealTransform(Mathf.Lerp(m_animStartDistance, num, t));
			}
		}
	}

	public void ScrollTo(RectTransform child, bool needAnim = false)
	{
		LScrollFoldCell component = child.GetComponent<LScrollFoldCell>();
		if ((bool)component && m_cellToIndex.TryGetValue(component, out var value))
		{
			ScrollToIndex(value, needAnim);
		}
	}

	public void ScrollToIndex(int index, bool needAnim = false)
	{
		if (index >= 0 && index < m_cellNum)
		{
			m_scrollToInfo.child = index;
			m_scrollToInfo.needAnim = needAnim;
			m_scrollToInfo.isHandling = true;
			if (!m_isOnDrag)
			{
				ScrollToHandle();
			}
		}
	}

	public bool FoldLeftOnce(bool needAnim = true)
	{
		if (m_cellNum <= 0 || m_cellWidth <= 0f)
		{
			return false;
		}
		int num = Mathf.RoundToInt(m_distance / (2f * m_cellWidth)) * 2;
		int num2 = Mathf.Clamp(num + 2, 0, m_maxIndex);
		if (num2 == num)
		{
			return false;
		}
		StartPageAnimation(num2, needAnim);
		return true;
	}

	public void SetFoldPreview(float progress, int direction)
	{
		if (!(m_cellWidth <= 0f) && m_cellNum > 0 && !m_isOnAnim)
		{
			m_isOnDrag = false;
			if (!m_isPreviewing)
			{
				m_previewBaseIndex = Mathf.RoundToInt(m_distance / (2f * m_cellWidth)) * 2;
				m_isPreviewing = true;
			}
			float targetDistance = (float)m_previewBaseIndex * m_cellWidth + (float)direction * progress * 2f * m_cellWidth;
			m_distance = Mathf.Clamp(ApplyMaxFoldDragLimit(targetDistance), 0f, (float)m_cellNum * m_cellWidth);
			DealTransform(m_distance);
		}
	}

	public void CommitFold(int direction)
	{
		if (!(m_cellWidth <= 0f) && m_cellNum > 0)
		{
			m_isOnDrag = false;
			m_isPreviewing = false;
			StartPageAnimation(m_previewBaseIndex = Mathf.Clamp(m_previewBaseIndex + direction * 2, 0, m_maxIndex), needAnim: true);
		}
	}

	public void CancelFoldPreview()
	{
		if (!(m_cellWidth <= 0f) && m_cellNum > 0)
		{
			m_isOnDrag = false;
			m_isPreviewing = false;
			int targetIndex = Mathf.Clamp(m_previewBaseIndex, 0, m_maxIndex);
			StartPageAnimation(targetIndex, needAnim: true);
		}
	}

	private void ScrollToHandle()
	{
		ref ScrollToInfo scrollToInfo = ref m_scrollToInfo;
		if (m_cellNum <= 0 || m_cellWidth <= 0f)
		{
			scrollToInfo.isHandling = false;
			return;
		}
		StartPageAnimation(scrollToInfo.child / 2 * 2, scrollToInfo.needAnim);
		scrollToInfo.isHandling = false;
	}

	private void StartPageAnimation(int targetIndex, bool needAnim)
	{
		FinishOpeningFoldAnimation();
		m_animTarget = Mathf.Clamp(targetIndex, 0, m_maxIndex);
		float num = (float)m_animTarget * m_cellWidth;
		if (!needAnim || animTotalTime <= 0f || Mathf.Approximately(m_distance, num))
		{
			m_animStartDistance = num;
			m_animTime = 0f;
			m_isOnAnim = false;
			DealTransform(num);
		}
		else
		{
			m_animStartDistance = m_distance;
			m_animTime = 0f;
			m_isOnAnim = true;
		}
	}

	private float EvaluatePageAnimationProgress(float timeProgress)
	{
		if (m_pageAnimCurve == null || m_pageAnimCurve.length == 0)
		{
			return timeProgress;
		}
		return Mathf.Clamp01(m_pageAnimCurve.Evaluate(timeProgress));
	}

	private void updateDistanceAudioTarget()
	{
		if (!(m_cellWidth <= 0f))
		{
			int audioTarget = m_AudioTarget;
			m_AudioTarget = Mathf.RoundToInt(m_distance / (2f * m_cellWidth)) * 2;
			if (m_AudioTarget != audioTarget)
			{
				OnPlayAudio((m_AudioTarget > m_animTarget) ? AudioFold : AudioUnFold);
			}
		}
	}

	private void DealTransform(float distance, bool isReload = false)
	{
		if (m_cellNum <= 0 || m_cellWidth <= 0f)
		{
			m_distance = 0f;
			updateDistanceAudioTarget();
			if ((bool)tail)
			{
				Vector3 localPosition = tail.localPosition;
				localPosition.x = 0f;
				localPosition.z = 0f;
				tail.localPosition = localPosition;
			}
			EnsureAuxiliaryOrder();
			RecycleAllActive(isReload);
			return;
		}
		startIndex = (int)(distance / (float)(int)(m_cellWidth * 2f)) * 2;
		if (startIndex == m_cellNum)
		{
			startIndex = m_cellNum - 2;
		}
		float num = distance - (float)startIndex * m_cellWidth;
		if (startIndex < 0)
		{
			startIndex = 0;
		}
		bool hasViewport = TryGetViewportBounds(out var bounds);
		if (m_cellNum - startIndex <= 2)
		{
			float num2 = Mathf.Acos(Mathf.Clamp(1f - num / ((float)(m_cellNum - startIndex) * m_cellWidth), -1f, 1f));
			float num3 = num2 * 57.29578f;
			float num4 = m_cellWidth * Mathf.Cos(num2);
			float foldProgress = Mathf.Clamp01(num / ((float)(m_cellNum - startIndex) * m_cellWidth));
			float foldRendererAlpha = GetFoldRendererAlpha(foldProgress);
			for (int i = 0; i < m_cellNum; i++)
			{
				if (i < startIndex)
				{
					RecycleCell(i, isReload);
					continue;
				}
				Vector2 pivot;
				Vector3 position;
				Vector3 euler;
				if (i == startIndex)
				{
					pivot = m_pivot0;
					position = new Vector3(0f, 0f, 0f);
					euler = new Vector3(0f, 0f - num3, 0f);
				}
				else
				{
					pivot = m_pivot1;
					position = new Vector3(num4 * 2f, 0f, 0f);
					euler = new Vector3(0f, num3, 0f);
				}
				if (IsCompletelyOutsideViewport(pivot, position, euler.y, hasViewport, bounds))
				{
					RecycleCell(i, isReload);
					continue;
				}
				LScrollFoldCell orCreateCell = GetOrCreateCell(i, isReload, out var existed);
				if (!(orCreateCell == null))
				{
					ApplyCellTransform(orCreateCell, pivot, position, euler, foldRendererAlpha);
					if (!existed | isReload)
					{
						onAddHandler?.Invoke(orCreateCell.gameObject, i, isReload);
					}
				}
			}
			if ((bool)tail)
			{
				Vector3 localPosition2 = tail.localPosition;
				localPosition2.x = Mathf.Max(0f, m_totalWidth - distance);
				localPosition2.z = ((m_cellNum - startIndex == 1) ? (m_cellWidth * Mathf.Sin(num2)) : 0f);
				tail.localPosition = localPosition2;
			}
		}
		else
		{
			float num5 = m_cellWidth / 2f;
			float num6 = (3f * m_cellWidth - num) / 2f;
			float num7 = Mathf.Acos(Mathf.Clamp((num6 * num6 + 3f * num5 * num5) / (4f * num5 * num6), -1f, 1f));
			float num8 = num7 * 57.29578f;
			float num9 = Mathf.Asin(Mathf.Clamp(2f * Mathf.Sin(num7), -1f, 1f)) * 57.29578f;
			float foldProgress2 = Mathf.Clamp01(num / (2f * m_cellWidth));
			float foldRendererAlpha2 = GetFoldRendererAlpha(foldProgress2);
			for (int j = 0; j < m_cellNum; j++)
			{
				if (j < startIndex)
				{
					RecycleCell(j, isReload);
					continue;
				}
				Vector2 pivot2;
				Vector3 position2;
				Vector3 euler2;
				switch (j - startIndex)
				{
				case 0:
					pivot2 = m_pivot0;
					position2 = Vector3.zero;
					euler2 = new Vector3(0f, 0f - num8, 0f);
					break;
				case 1:
					pivot2 = m_pivot05;
					position2 = new Vector3(num6, 0f, 0f);
					euler2 = ((!(num6 * num6 < 3f * num5 * num5)) ? new Vector3(0f, num9, 0f) : new Vector3(0f, 180f - num9, 0f));
					break;
				case 2:
					pivot2 = m_pivot1;
					position2 = new Vector3(2f * num6, 0f, 0f);
					euler2 = new Vector3(0f, 0f - num8, 0f);
					break;
				default:
					pivot2 = m_pivot0;
					position2 = new Vector3((float)(j - startIndex - 3) * m_cellWidth + 2f * num6, 0f, 0f);
					euler2 = Vector3.zero;
					break;
				}
				if (IsCompletelyOutsideViewport(pivot2, position2, euler2.y, hasViewport, bounds))
				{
					RecycleCell(j, isReload);
					continue;
				}
				LScrollFoldCell orCreateCell2 = GetOrCreateCell(j, isReload, out var existed2);
				if (!(orCreateCell2 == null))
				{
					float rendererAlpha = ((j - startIndex < 2) ? foldRendererAlpha2 : 1f);
					ApplyCellTransform(orCreateCell2, pivot2, position2, euler2, rendererAlpha);
					if (!existed2 | isReload)
					{
						onAddHandler?.Invoke(orCreateCell2.gameObject, j, isReload);
					}
				}
			}
			if ((bool)tail)
			{
				Vector3 localPosition3 = tail.localPosition;
				localPosition3.x = Mathf.Max(0f, m_totalWidth - distance);
				localPosition3.z = 0f;
				tail.localPosition = localPosition3;
			}
		}
		m_distance = distance;
		updateDistanceAudioTarget();
		EnsureAuxiliaryOrder();
	}

	private void FoldAnimTransform()
	{
		if (m_cellNum <= 0 || m_cellWidth <= 0f)
		{
			RecycleAllActive(isReload: false);
			return;
		}
		_ = m_cellWidth / 2f;
		float num = (1f - foldAnimProgress) * 90f;
		float f = num * (MathF.PI / 180f);
		float num2 = Mathf.Cos(f);
		bool hasViewport = TryGetViewportBounds(out var bounds);
		for (int i = 0; i < m_cellNum; i++)
		{
			Vector2 pivot;
			Vector3 position;
			Vector3 euler;
			if (i % 2 == 0)
			{
				pivot = m_pivot0;
				position = new Vector3((m_cellWidth * (float)i - m_distance) * num2, 0f);
				euler = new Vector3(0f, 0f - num, 0f);
			}
			else
			{
				pivot = m_pivot1;
				position = new Vector3((m_cellWidth * (float)(i + 1) - m_distance) * num2, 0f, 0f);
				euler = new Vector3(0f, num, 0f);
			}
			if (IsCompletelyOutsideViewport(pivot, position, euler.y, hasViewport, bounds))
			{
				RecycleCell(i, isReload: false);
				continue;
			}
			LScrollFoldCell orCreateCell = GetOrCreateCell(i, isReload: false, out var existed);
			if (!(orCreateCell == null))
			{
				ApplyCellTransform(orCreateCell, pivot, position, euler);
				if (!existed)
				{
					onAddHandler?.Invoke(orCreateCell.gameObject, i, arg3: false);
				}
			}
		}
		if ((bool)tail)
		{
			Vector3 localPosition = tail.localPosition;
			localPosition.x = (m_totalWidth - m_distance) * num2;
			localPosition.z = ((m_cellNum % 2 == 1) ? (m_cellWidth * Mathf.Sin(f)) : 0f);
			tail.localPosition = localPosition;
			EnsureAuxiliaryOrder();
		}
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		if (!m_onFoldAnim)
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(transform as RectTransform, eventData.position, eventData.pressEventCamera, out m_lastPosition);
			m_startDistance = m_distance;
			m_dragRawDistance = m_distance;
			m_isOnAnim = false;
			m_isOnDrag = true;
			onBeginDrag?.Invoke();
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if (m_isOnDrag)
		{
			if (m_cellWidth <= 0f)
			{
				m_isOnDrag = false;
				return;
			}
			int num = m_distance.CompareTo(m_startDistance);
			m_isOnDrag = false;
			int targetIndex = Mathf.RoundToInt(m_distance / (2f * m_cellWidth) + 0.3f * (float)num) * 2;
			StartPageAnimation(targetIndex, needAnim: true);
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (m_isOnDrag)
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(transform as RectTransform, eventData.position, eventData.pressEventCamera, out m_curPos);
			float num = m_curPos.x - m_lastPosition.x;
			m_lastPosition = m_curPos;
			m_dragRawDistance = Mathf.Max(0f, m_dragRawDistance - num);
			m_distance = Mathf.Clamp(ApplyMaxFoldDragLimit(m_dragRawDistance), 0f, (float)m_cellNum * m_cellWidth);
			updateDistanceAudioTarget();
		}
	}

	private float ApplyMaxFoldDragLimit(float targetDistance)
	{
		if (m_cellWidth <= 0f)
		{
			return 0f;
		}
		if (targetDistance <= 0f)
		{
			return 0f;
		}
		float num = (float)m_maxIndex * m_cellWidth;
		if (targetDistance <= num)
		{
			return targetDistance;
		}
		if (m_maxLeftOverdragDistance <= 0f)
		{
			return num;
		}
		float t = Mathf.Clamp(targetDistance - num, 0f, m_maxLeftOverdragDistance) / m_maxLeftOverdragDistance;
		float num2 = m_maxLeftOverdragDistance * Mathf.SmoothStep(0f, 1f, t);
		return num + num2;
	}

	private void OnPlayAudio(string audioName)
	{
		if (!string.IsNullOrEmpty(audioName))
		{
			AudioManager.Play(audioName);
		}
	}

	public void SetTableComponent(bool bAdd, int index, UIModule uiModule = null)
	{
		if (tableComponent == null)
		{
			tableComponent = new Dictionary<int, UIModule>();
		}
		if (bAdd)
		{
			if (tableComponent.ContainsKey(index))
			{
				tableComponent.set_Item(index, uiModule);
			}
			else
			{
				tableComponent.Add(index, uiModule);
			}
		}
		else
		{
			tableComponent.Remove(index);
		}
	}

	public bool CheckIsLuaTable()
	{
		return tableComponent == null;
	}

	public UIModule GetCSharpItemById(int id)
	{
		if (tableComponent != null && tableComponent.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public void ReloadData(bool isReload = false)
	{
		Init();
		RecycleCellsOutOfRange(isReload);
		DealTransform(m_distance, isReload);
	}

	public void FinishOpeningFoldAnimation()
	{
		if (!(foldAnimProgress >= 1f) || m_onFoldAnim)
		{
			foldAnimProgress = 1f;
			m_onFoldAnim = false;
		}
	}

	private LScrollFoldCell GetOrCreateCell(int index, bool isReload, out bool existed)
	{
		if (m_activeCells.TryGetValue(index, out var value))
		{
			existed = true;
			return value;
		}
		existed = false;
		if (prefab == null)
		{
			return null;
		}
		value = ((m_pool.Count <= 0) ? UnityEngine.Object.Instantiate(prefab, m_contentRect, worldPositionStays: false).GetComponent<LScrollFoldCell>() : m_pool.Dequeue());
		if (value.transform.parent != m_contentRect)
		{
			value.transform.SetParent(m_contentRect, worldPositionStays: false);
		}
		if (!value.gameObject.activeSelf)
		{
			value.gameObject.SetActive(value: true);
		}
		m_activeCells.set_Item(index, value);
		m_cellToIndex.set_Item(value, index);
		return value;
	}

	private void RecycleCell(int index, bool isReload)
	{
		if (m_activeCells.TryGetValue(index, out var value))
		{
			m_activeCells.Remove(index);
			m_cellToIndex.Remove(value);
			onDeleteHandler?.Invoke(value.gameObject, index, isReload);
			value.ResetFoldState();
			if (m_poolRoot == null)
			{
				GameObject gameObject = new GameObject("LScrollFoldPool", typeof(RectTransform));
				m_poolRoot = gameObject.GetComponent<RectTransform>();
				m_poolRoot.SetParent(m_contentRect, worldPositionStays: false);
			}
			EnsureAuxiliaryOrder();
			value.transform.SetParent(m_poolRoot, worldPositionStays: false);
			if (value.gameObject.activeSelf)
			{
				value.gameObject.SetActive(value: false);
			}
			m_pool.Enqueue(value);
		}
	}

	private void RecycleAllActive(bool isReload)
	{
		if (m_activeCells.Count == 0)
		{
			return;
		}
		m_recycleIndices.Clear();
		foreach (KeyValuePair<int, LScrollFoldCell> activeCell in m_activeCells)
		{
			m_recycleIndices.Add(activeCell.Key);
		}
		for (int i = 0; i < m_recycleIndices.Count; i++)
		{
			RecycleCell(m_recycleIndices.get_Item(i), isReload);
		}
		m_recycleIndices.Clear();
	}

	private void RecycleCellsOutOfRange(bool isReload)
	{
		if (m_activeCells.Count == 0)
		{
			return;
		}
		m_recycleIndices.Clear();
		foreach (KeyValuePair<int, LScrollFoldCell> activeCell in m_activeCells)
		{
			if (activeCell.Key >= m_cellNum)
			{
				m_recycleIndices.Add(activeCell.Key);
			}
		}
		for (int i = 0; i < m_recycleIndices.Count; i++)
		{
			RecycleCell(m_recycleIndices.get_Item(i), isReload);
		}
		m_recycleIndices.Clear();
	}

	private float GetFoldRendererAlpha(float foldProgress)
	{
		return 1f - Mathf.InverseLerp(0f, m_rendererFadeOutProgress, foldProgress);
	}

	private void ApplyCellTransform(LScrollFoldCell cell, Vector2 pivot, Vector3 position, Vector3 euler, float rendererAlpha = 1f)
	{
		RectTransform component = cell.GetComponent<RectTransform>();
		component.pivot = pivot;
		component.localPosition = position;
		component.localEulerAngles = euler;
		EnsureCellOrder(cell);
		cell.Show();
		cell.SetFoldState(LScrollFoldCell.IsFolding(euler.y, rendererAlpha), rendererAlpha);
		cell.UpdateOverlay();
	}

	private void EnsureCellOrder(LScrollFoldCell cell)
	{
		if (m_cellToIndex.TryGetValue(cell, out var value))
		{
			cell.GetComponent<RectTransform>().SetSiblingIndex(Mathf.Clamp(value, 0, m_contentRect.childCount));
			EnsureAuxiliaryOrder();
		}
	}

	private void EnsureAuxiliaryOrder()
	{
		if (m_poolRoot != null && m_poolRoot.parent == m_contentRect)
		{
			m_poolRoot.SetAsLastSibling();
		}
		if (tail != null && tail.parent == m_contentRect)
		{
			int value = m_contentRect.childCount - 1;
			if (m_poolRoot != null && m_poolRoot.parent == m_contentRect)
			{
				value = m_poolRoot.GetSiblingIndex() - 1;
			}
			tail.SetSiblingIndex(Mathf.Clamp(value, 0, m_contentRect.childCount - 1));
		}
	}

	private bool TryGetViewportBounds(out Bounds bounds)
	{
		if (!viewport || m_contentRect == null)
		{
			bounds = default;
			return false;
		}
		Vector3[] array = new Vector3[4];
		viewport.GetWorldCorners(array);
		float num = float.PositiveInfinity;
		float num2 = float.NegativeInfinity;
		for (int i = 0; i < array.Length; i++)
		{
			Vector3 vector = m_contentRect.InverseTransformPoint(array[i]);
			if (vector.x < num)
			{
				num = vector.x;
			}
			if (vector.x > num2)
			{
				num2 = vector.x;
			}
		}
		bounds = default;
		bounds.SetMinMax(new Vector3(num, 0f, 0f), new Vector3(num2, 0f, 0f));
		return true;
	}

	private bool IsCompletelyOutsideViewport(Vector2 pivot, Vector3 position, float yRotation, bool hasViewport, Bounds viewportBounds)
	{
		if (!hasViewport)
		{
			return false;
		}
		float num = (0f - pivot.x) * m_cellWidth;
		float num2 = (1f - pivot.x) * m_cellWidth;
		float num3 = Mathf.Cos(yRotation * (MathF.PI / 180f));
		float a = num * num3;
		float b = num2 * num3;
		float num4 = position.x + Mathf.Min(a, b);
		float num5 = position.x + Mathf.Max(a, b);
		float num6 = m_cellWidth * 0.2f;
		if (num5 < viewportBounds.min.x - num6 || num4 > viewportBounds.max.x + num6)
		{
			return true;
		}
		return false;
	}
}
