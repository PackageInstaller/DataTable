using System;
using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Client;

public class CullingGroupWrapper : IDisposable
{
	public const bool OpenCullingDebug = false;

	private bool _isDisposed;

	private CullingGroup _cullingGroup;

	private readonly Dictionary<int, ICullingGroup> _id2Element;

	private readonly Dictionary<int, int> _elementId2Index;

	private readonly Dictionary<int, int> _index2ElementId;

	private UnityEngine.BoundingSphere[] _boundingSpheres;

	private int _count;

	private readonly List<int> _unInitList;

	private readonly HashSet<int> _unInitLookup;

	public CullingGroupWrapper(CullingGroupType type, float[] distanceLODs, int capacity = 256)
	{
		_id2Element = new Dictionary<int, ICullingGroup>(capacity);
		_elementId2Index = new Dictionary<int, int>(capacity);
		_index2ElementId = new Dictionary<int, int>(capacity);
		_boundingSpheres = new UnityEngine.BoundingSphere[capacity];
		_count = 0;
		_unInitList = new List<int>();
		_unInitLookup = new HashSet<int>();
		_cullingGroup = new CullingGroup();
		CullingGroup cullingGroup = _cullingGroup;
		cullingGroup.onStateChanged = (CullingGroup.StateChanged)Delegate.Combine(cullingGroup.onStateChanged, new CullingGroup.StateChanged(OnStateChanged));
		if (distanceLODs != null && distanceLODs.Length != 0)
		{
			_cullingGroup.SetBoundingDistances(distanceLODs);
		}
		_cullingGroup.SetBoundingSpheres(_boundingSpheres);
		_cullingGroup.SetBoundingSphereCount(0);
		_cullingGroup.enabled = false;
	}

	public void Dispose()
	{
		if (!_isDisposed)
		{
			if (_cullingGroup != null)
			{
				CullingGroup cullingGroup = _cullingGroup;
				cullingGroup.onStateChanged = (CullingGroup.StateChanged)Delegate.Remove(cullingGroup.onStateChanged, new CullingGroup.StateChanged(OnStateChanged));
				_cullingGroup.Dispose();
				_cullingGroup = null;
			}
			_id2Element.Clear();
			_elementId2Index.Clear();
			_index2ElementId.Clear();
			_unInitList.Clear();
			_unInitLookup.Clear();
			_boundingSpheres = null;
			_isDisposed = true;
		}
	}

	public void SetUp(Camera targetCamera, Transform transform)
	{
		_cullingGroup.targetCamera = targetCamera;
		_cullingGroup.SetDistanceReferencePoint(transform);
		_cullingGroup.enabled = true;
	}

	public void SetUp(Camera targetCamera, Vector3 point)
	{
		_cullingGroup.targetCamera = targetCamera;
		_cullingGroup.SetDistanceReferencePoint(point);
		_cullingGroup.enabled = true;
	}

	public void TearDown()
	{
		if (!_isDisposed && _cullingGroup != null)
		{
			_cullingGroup.enabled = false;
			_cullingGroup.targetCamera = null;
			_elementId2Index.Clear();
			_index2ElementId.Clear();
			_id2Element.Clear();
			_unInitList.Clear();
			_unInitLookup.Clear();
			_count = 0;
			_cullingGroup.SetBoundingSphereCount(0);
		}
	}

	public void AddElement(ICullingGroup element)
	{
		if (_cullingGroup == null)
		{
			return;
		}
		int iD = element.ID;
		if (iD != 0 && _id2Element.TryAdd(iD, element))
		{
			if (element.IsInitBoundingSphere)
			{
				AddInitElement(element);
			}
			else if (!_unInitLookup.Contains(iD))
			{
				_unInitList.Add(iD);
				_unInitLookup.Add(iD);
			}
		}
	}

	private void AddInitElement(ICullingGroup element)
	{
		if (element.BoundingSphereRadius > 0f)
		{
			if (_count >= _boundingSpheres.Length)
			{
				UnityEngine.BoundingSphere[] boundingSpheres = _boundingSpheres;
				UnityEngine.BoundingSphere[] array = new UnityEngine.BoundingSphere[boundingSpheres.Length * 2];
				Array.Copy(boundingSpheres, array, boundingSpheres.Length);
				_boundingSpheres = array;
				_cullingGroup.SetBoundingSpheres(_boundingSpheres);
				Debug.LogWarning("[CullingGroup] CullingGroup的数组已经扩容，频繁扩容会导致性能下降！");
			}
			Vector3 boundingSpherePosition = element.BoundingSpherePosition;
			float boundingSphereRadius = element.BoundingSphereRadius;
			UnityEngine.BoundingSphere boundingSphere = new UnityEngine.BoundingSphere(boundingSpherePosition, boundingSphereRadius);
			int num = _count++;
			_boundingSpheres[num] = boundingSphere;
			int iD = element.ID;
			AddToLookup(num, iD);
			_cullingGroup.SetBoundingSphereCount(_count);
			element.IsRegisteredToCullingGroup = true;
		}
	}

	public void RemoveElement(int elementId)
	{
		if (_cullingGroup == null || !_id2Element.ContainsKey(elementId))
		{
			return;
		}
		_id2Element.get_Item(elementId).IsRegisteredToCullingGroup = false;
		_id2Element.Remove(elementId);
		int value;
		if (_unInitLookup.Contains(elementId))
		{
			_unInitLookup.Remove(elementId);
			_unInitList.Remove(elementId);
		}
		else if (_elementId2Index.TryGetValue(elementId, out value))
		{
			int num = _count - 1;
			if (num == value)
			{
				RemoveFromLookup(value, elementId);
			}
			else
			{
				UnityEngine.BoundingSphere boundingSphere = _boundingSpheres[num];
				int elementId2 = _index2ElementId.get_Item(num);
				_boundingSpheres[value] = boundingSphere;
				UpdateToLookup(value, elementId2);
				RemoveFromLookup(num, elementId);
			}
			_count = Mathf.Max(0, _count - 1);
			_cullingGroup.SetBoundingSphereCount(_count);
		}
	}

	public ICullingGroup GetElement(int index)
	{
		if (_index2ElementId.TryGetValue(index, out var value) && _id2Element.TryGetValue(value, out var value2))
		{
			return value2;
		}
		return null;
	}

	private void UpdateToLookup(int index, int elementId)
	{
		_elementId2Index.set_Item(elementId, index);
		_index2ElementId.set_Item(index, elementId);
	}

	private void AddToLookup(int index, int elementId)
	{
		_elementId2Index.Add(elementId, index);
		_index2ElementId.Add(index, elementId);
	}

	private void UpdateVisible(int index, bool isVisible)
	{
		if (_index2ElementId.TryGetValue(index, out var value) && _id2Element.TryGetValue(value, out var value2) && value2 != null)
		{
			value2.CullingGroupVisible = isVisible;
		}
	}

	private void RemoveFromLookup(int index, int elementId)
	{
		_index2ElementId.Remove(index);
		_elementId2Index.Remove(elementId);
	}

	public int QueryIndices(bool visible, int distanceIndex, int[] result)
	{
		CullingGroup cullingGroup = _cullingGroup;
		if (cullingGroup != null && cullingGroup.enabled)
		{
			return _cullingGroup.QueryIndices(visible, distanceIndex, result, 0);
		}
		return 0;
	}

	public void UpdateElements()
	{
		if (_isDisposed || _cullingGroup == null || !_cullingGroup.enabled)
		{
			return;
		}
		CullingGroup cullingGroup = _cullingGroup;
		if (cullingGroup == null || !cullingGroup.enabled)
		{
			return;
		}
		for (int num = _unInitList.Count - 1; num >= 0; num--)
		{
			int num2 = _unInitList.get_Item(num);
			if (_id2Element.TryGetValue(num2, out var value) && value.IsInitBoundingSphere)
			{
				_unInitList.RemoveAt(num);
				_unInitLookup.Remove(num2);
				AddInitElement(value);
			}
		}
		for (int i = 0; i < _count; i++)
		{
			if (_index2ElementId.TryGetValue(i, out var value2) && _id2Element.TryGetValue(value2, out var value3) && value3 != null)
			{
				_boundingSpheres[i].position = value3.BoundingSpherePosition;
				_boundingSpheres[i].radius = value3.BoundingSphereRadius;
			}
		}
	}

	private void OnStateChanged(CullingGroupEvent evt)
	{
		if (_index2ElementId.TryGetValue(evt.index, out var value) && _id2Element.TryGetValue(value, out var value2) && value2 != null)
		{
			value2.CullingGroupVisible = evt.isVisible;
			value2.CullingGroupLOD = evt.currentDistance;
		}
	}
}
