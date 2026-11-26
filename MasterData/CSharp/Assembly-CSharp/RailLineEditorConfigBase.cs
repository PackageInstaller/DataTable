using System;
using System.Collections.Generic;
using Gameplay.Tools.RailEditor;
using Sirenix.OdinInspector;
using UnityEngine;

[Serializable]
public abstract class RailLineEditorConfigBase : RailConfigBase
{
	[HideInInspector]
	public RailPlayableDisplayType DisplayTrack;

	[HideInInspector]
	public bool UseEvenGenerate;

	[HideInInspector]
	public bool AddOnlyOnce;

	[HideInInspector]
	public bool IgnoreDeleteCase;

	[HideInInspector]
	public bool HideInDisplayConfig;

	[NonSerialized]
	private Action m_OnContentChanged;

	public virtual string ConfigLabel
	{
		get
		{
			LabelTextAttribute labelTextAttribute = (LabelTextAttribute)Attribute.GetCustomAttribute(GetType(), typeof(LabelTextAttribute));
			if (labelTextAttribute == null)
			{
				return GetType().Name;
			}
			return labelTextAttribute.Text;
		}
	}

	public void SetContentChangedCallback(Action callback)
	{
		m_OnContentChanged = callback;
	}

	protected void NotifyContentChanged()
	{
		m_OnContentChanged?.Invoke();
	}

	public virtual List<int> GetSingleDisplayIndices()
	{
		return new List<int>();
	}

	public virtual List<Vector3Int> GetEvenDisplayRange()
	{
		return new List<Vector3Int>();
	}

	public virtual Vector3 GetDisplayOffset()
	{
		return Vector3.zero;
	}

	public virtual List<(int index, Vector3 offset, ControlPointOffsetMode offsetMode)> GetSingleDisplayData()
	{
		List<int> singleDisplayIndices = GetSingleDisplayIndices();
		Vector3 displayOffset = GetDisplayOffset();
		List<(int, Vector3, ControlPointOffsetMode)> list = new List<(int, Vector3, ControlPointOffsetMode)>(singleDisplayIndices.Count);
		foreach (int item in singleDisplayIndices)
		{
			list.Add((item, displayOffset, ControlPointOffsetMode.World));
		}
		return list;
	}

	public virtual List<(int startIndex, int endIndex, int count, Vector3 offset, ControlPointOffsetMode offsetMode)> GetEvenDisplayData()
	{
		List<Vector3Int> evenDisplayRange = GetEvenDisplayRange();
		Vector3 displayOffset = GetDisplayOffset();
		List<(int, int, int, Vector3, ControlPointOffsetMode)> list = new List<(int, int, int, Vector3, ControlPointOffsetMode)>(evenDisplayRange.Count);
		foreach (Vector3Int item in evenDisplayRange)
		{
			list.Add((item.x, item.y, item.z, displayOffset, ControlPointOffsetMode.World));
		}
		return list;
	}
}
