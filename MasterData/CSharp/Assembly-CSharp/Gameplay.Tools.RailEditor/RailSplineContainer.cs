using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

namespace Gameplay.Tools.RailEditor;

[AddComponentMenu("Splines/RailSplineContainer")]
[ExecuteAlways]
public sealed class RailSplineContainer : MonoBehaviour, ISplineContainer, ISerializationCallbackReceiver
{
	private const string k_IconPath = "Assets/RefLibs/Splines/Editor/Resources/Icons/SplineComponent.png";

	[SerializeField]
	[Obsolete]
	[HideInInspector]
	private Spline m_Spline;

	[SerializeField]
	private Spline[] m_Splines = new Spline[1]
	{
		new Spline()
	};

	[SerializeField]
	private KnotLinkCollection m_Knots = new KnotLinkCollection();

	private List<(int previousIndex, int newIndex)> m_ReorderedSplinesIndices = new List<(int, int)>();

	private List<int> m_RemovedSplinesIndices = new List<int>();

	private List<int> m_AddedSplinesIndices = new List<int>();

	private ReadOnlyCollection<Spline> m_ReadOnlySplines;

	private Dictionary<ISpline, NativeSpline> m_NativeSplinesCache = new Dictionary<ISpline, NativeSpline>();

	private float4x4 m_NativeSplinesCacheTransform = float4x4.identity;

	[NonSerialized]
	private int m_SyncFromSplineDepth;

	[NonSerialized]
	private int m_SyncFromControlPointDepth;

	public IReadOnlyList<Spline> Splines
	{
		get
		{
			return m_ReadOnlySplines ?? (m_ReadOnlySplines = new ReadOnlyCollection<Spline>(m_Splines));
		}
		set
		{
			if (value == null)
			{
				m_Splines = Array.Empty<Spline>();
				return;
			}
			ClearCaches();
			DisposeNativeSplinesCache();
			for (int i = 0; i < m_Splines.Length; i++)
			{
				int num = IndexOf(value, m_Splines[i]);
				if (num == -1)
				{
					m_RemovedSplinesIndices.Add(i);
				}
				else if (num != i)
				{
					m_ReorderedSplinesIndices.Add((i, num));
				}
			}
			int j;
			for (j = 0; j < value.Count; j++)
			{
				if (Array.FindIndex(m_Splines, (Spline spline) => spline == value.get_Item(j)) == -1)
				{
					m_AddedSplinesIndices.Add(j);
				}
			}
			m_Splines = new Spline[value.Count];
			for (int num2 = 0; num2 < m_Splines.Length; num2++)
			{
				m_Splines[num2] = value.get_Item(num2);
				if (IsNonUniformlyScaled)
				{
					GetOrBakeNativeSpline(m_Splines[num2]);
				}
			}
			m_ReadOnlySplines = new ReadOnlyCollection<Spline>(m_Splines);
			foreach (int removedSplinesIndex in m_RemovedSplinesIndices)
			{
				SplineRemoved?.Invoke(this, removedSplinesIndex);
			}
			foreach (int addedSplinesIndex in m_AddedSplinesIndices)
			{
				SplineAdded?.Invoke(this, addedSplinesIndex);
			}
			foreach (var reorderedSplinesIndex in m_ReorderedSplinesIndices)
			{
				SplineReordered?.Invoke(this, reorderedSplinesIndex.previousIndex, reorderedSplinesIndex.newIndex);
			}
		}
	}

	public KnotLinkCollection KnotLinkCollection => m_Knots;

	public Spline this[int index] => m_Splines[index];

	internal bool IsSyncingFromSpline => m_SyncFromSplineDepth > 0;

	internal bool IsSyncingFromControlPoint => m_SyncFromControlPointDepth > 0;

	private bool IsNonUniformlyScaled
	{
		get
		{
			float3 float5 = transform.lossyScale;
			return !math.all(float5 == float5.x);
		}
	}

	public Spline Spline
	{
		get
		{
			if (m_Splines.Length == 0)
			{
				return null;
			}
			return m_Splines[0];
		}
		set
		{
			if (m_Splines.Length != 0)
			{
				m_Splines[0] = value;
			}
		}
	}

	public static event Action<RailSplineContainer, int> SplineAdded;

	public static event Action<RailSplineContainer, int> SplineRemoved;

	public static event Action<RailSplineContainer, int, int> SplineReordered;

	private static int IndexOf(IReadOnlyList<Spline> self, Spline elementToFind)
	{
		for (int i = 0; i < self.Count; i++)
		{
			if (self.get_Item(i) == elementToFind)
			{
				return i;
			}
		}
		return -1;
	}

	private void OnEnable()
	{
		Spline.Changed += OnSplineChanged;
	}

	private void OnDisable()
	{
		Spline.Changed -= OnSplineChanged;
	}

	private void OnDestroy()
	{
		DisposeNativeSplinesCache();
	}

	public void Warmup()
	{
		for (int i = 0; i < Splines.Count; i++)
		{
			Spline spline = Splines.get_Item(i);
			spline.Warmup();
			GetOrBakeNativeSpline(spline);
		}
	}

	internal void ClearCaches()
	{
		m_ReorderedSplinesIndices.Clear();
		m_RemovedSplinesIndices.Clear();
		m_AddedSplinesIndices.Clear();
		m_ReadOnlySplines = null;
	}

	private void DisposeNativeSplinesCache()
	{
		foreach (KeyValuePair<ISpline, NativeSpline> item in m_NativeSplinesCache)
		{
			item.Value.Dispose();
		}
		m_NativeSplinesCache.Clear();
	}

	internal void BeginSyncFromSpline()
	{
		m_SyncFromSplineDepth++;
	}

	internal void EndSyncFromSpline()
	{
		m_SyncFromSplineDepth = Math.Max(0, m_SyncFromSplineDepth - 1);
	}

	internal void BeginSyncFromControlPoint()
	{
		m_SyncFromControlPointDepth++;
	}

	internal void EndSyncFromControlPoint()
	{
		m_SyncFromControlPointDepth = Math.Max(0, m_SyncFromControlPointDepth - 1);
	}

	private void SyncControlPointFromMainSplineKnot(int knotIndex)
	{
		Spline spline = Spline;
		if (spline == null || knotIndex < 0 || knotIndex >= spline.Count)
		{
			return;
		}
		Transform transform = base.transform.Find(knotIndex.ToString());
		if (transform == null || transform.GetComponent<RailEditorControlPoints>() == null)
		{
			return;
		}
		BeginSyncFromSpline();
		try
		{
			BezierKnot bezierKnot = spline.get_Item(knotIndex);
			transform.localPosition = bezierKnot.Position;
			transform.localRotation = bezierKnot.Rotation;
			transform.hasChanged = false;
		}
		finally
		{
			EndSyncFromSpline();
		}
	}

	private void OnSplineChanged(Spline spline, int index, SplineModification modificationType)
	{
		int num = Array.IndexOf(m_Splines, spline);
		if (num >= 0)
		{
			switch (modificationType)
			{
			case SplineModification.KnotModified:
				this.SetLinkedKnotPosition(new SplineKnotIndex(num, index));
				break;
			case SplineModification.KnotInserted:
			case SplineModification.KnotReordered:
				m_Knots.KnotInserted(num, index);
				break;
			case SplineModification.KnotRemoved:
				m_Knots.KnotRemoved(num, index);
				break;
			}
			m_NativeSplinesCache.Remove(spline);
			if (num == 0 && modificationType == SplineModification.KnotModified && !IsSyncingFromControlPoint)
			{
				SyncControlPointFromMainSplineKnot(index);
			}
		}
	}

	private void OnKnotModified(Spline spline, int index)
	{
		int num = Array.IndexOf(m_Splines, spline);
		if (num >= 0)
		{
			this.SetLinkedKnotPosition(new SplineKnotIndex(num, index));
		}
	}

	public bool Evaluate(float t, out float3 position, out float3 tangent, out float3 upVector)
	{
		return Evaluate(0, t, out position, out tangent, out upVector);
	}

	public bool Evaluate(int splineIndex, float t, out float3 position, out float3 tangent, out float3 upVector)
	{
		return Evaluate(m_Splines[splineIndex], t, out position, out tangent, out upVector);
	}

	public bool Evaluate<T>(T spline, float t, out float3 position, out float3 tangent, out float3 upVector) where T : ISpline
	{
		if (spline == null)
		{
			position = float3.zero;
			tangent = new float3(0f, 0f, 1f);
			upVector = new float3(0f, 1f, 0f);
			return false;
		}
		if (IsNonUniformlyScaled)
		{
			return GetOrBakeNativeSpline(spline).Evaluate(t, out position, out tangent, out upVector);
		}
		bool flag = spline.Evaluate(t, out position, out tangent, out upVector);
		if (flag)
		{
			position = transform.TransformPoint(position);
			tangent = transform.TransformVector(tangent);
			upVector = transform.TransformDirection(upVector);
		}
		return flag;
	}

	public float3 EvaluatePosition(float t)
	{
		return EvaluatePosition(0, t);
	}

	public float3 EvaluatePosition(int splineIndex, float t)
	{
		return EvaluatePosition(m_Splines[splineIndex], t);
	}

	public float3 EvaluatePosition<T>(T spline, float t) where T : ISpline
	{
		if (spline == null)
		{
			return float.PositiveInfinity;
		}
		if (IsNonUniformlyScaled)
		{
			return GetOrBakeNativeSpline(spline).EvaluatePosition(t);
		}
		return transform.TransformPoint(spline.EvaluatePosition(t));
	}

	public float3 EvaluateTangent(float t)
	{
		return EvaluateTangent(0, t);
	}

	public float3 EvaluateTangent(int splineIndex, float t)
	{
		return EvaluateTangent(m_Splines[splineIndex], t);
	}

	public float3 EvaluateTangent<T>(T spline, float t) where T : ISpline
	{
		if (spline == null)
		{
			return float.PositiveInfinity;
		}
		if (IsNonUniformlyScaled)
		{
			return GetOrBakeNativeSpline(spline).EvaluateTangent(t);
		}
		return transform.TransformVector(spline.EvaluateTangent(t));
	}

	public float3 EvaluateUpVector(float t)
	{
		return EvaluateUpVector(0, t);
	}

	public float3 EvaluateUpVector(int splineIndex, float t)
	{
		return EvaluateUpVector(m_Splines[splineIndex], t);
	}

	public float3 EvaluateUpVector<T>(T spline, float t) where T : ISpline
	{
		if (spline == null)
		{
			return float3.zero;
		}
		if (IsNonUniformlyScaled)
		{
			return GetOrBakeNativeSpline(spline).EvaluateUpVector(t);
		}
		return transform.TransformDirection(spline.EvaluateUpVector(t));
	}

	public float3 EvaluateAcceleration(float t)
	{
		return EvaluateAcceleration(0, t);
	}

	public float3 EvaluateAcceleration(int splineIndex, float t)
	{
		return EvaluateAcceleration(m_Splines[splineIndex], t);
	}

	public float3 EvaluateAcceleration<T>(T spline, float t) where T : ISpline
	{
		if (spline == null)
		{
			return float3.zero;
		}
		if (IsNonUniformlyScaled)
		{
			return GetOrBakeNativeSpline(spline).EvaluateAcceleration(t);
		}
		return transform.TransformVector(spline.EvaluateAcceleration(t));
	}

	public float CalculateLength()
	{
		return CalculateLength(0);
	}

	public float CalculateLength(int splineIndex)
	{
		return m_Splines[splineIndex].CalculateLength(transform.localToWorldMatrix);
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
		if (m_Spline != null && m_Spline.Count > 0)
		{
			if (m_Splines == null || m_Splines.Length == 0 || (m_Splines.Length == 1 && m_Splines[0].Count == 0))
			{
				m_Splines = new Spline[1] { m_Spline };
				m_ReadOnlySplines = new ReadOnlyCollection<Spline>(m_Splines);
			}
			m_Spline = new Spline();
		}
	}

	private NativeSpline GetOrBakeNativeSpline<T>(T spline) where T : ISpline
	{
		if (!m_NativeSplinesCache.TryGetValue(spline, out var value))
		{
			m_NativeSplinesCacheTransform = transform.localToWorldMatrix;
			value = new NativeSpline(spline, m_NativeSplinesCacheTransform, cacheUpVectors: true, Allocator.Persistent);
			m_NativeSplinesCache.Add(spline, value);
		}
		else if (!MathUtility.All(m_NativeSplinesCacheTransform, transform.localToWorldMatrix))
		{
			m_NativeSplinesCacheTransform = transform.localToWorldMatrix;
			value.Dispose();
			value = new NativeSpline(spline, m_NativeSplinesCacheTransform, cacheUpVectors: true, Allocator.Persistent);
			m_NativeSplinesCache.set_Item((ISpline)spline, value);
		}
		return value;
	}
}
