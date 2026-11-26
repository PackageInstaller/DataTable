using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Framework.Core;
using UnityEngine;

namespace Azur.Gameplay.PhysicsSimulation;

public abstract class RangeItemBase : IRangeItem, IClass
{
	private Action<IRangeItem, bool> m_OnActiveChanged;

	private int m_Sid;

	private bool m_IsActive;

	protected bool m_IsStatic;

	private EDetectorType m_AvailableDetectors;

	protected HashSet<int> m_InRangeDetectorSids;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual string typeName => GetType().ToString();

	public virtual bool isValid
	{
		get
		{
			if (transform.isValid)
			{
				return m_Sid > 0;
			}
			return false;
		}
	}

	public ITransformWrap transform => container;

	public RangeItemContainerBase container { get; private set; }

	public abstract float gridSize { get; }

	public bool isActive => m_IsActive;

	public bool isStatic => m_IsStatic;

	public abstract ERangeType rangeType { get; }

	public virtual EDetectorType availableDetectors => m_AvailableDetectors;

	public IEnumerable<int> inRangeDetectorSids => m_InRangeDetectorSids;

	public int GetSid()
	{
		return m_Sid;
	}

	public abstract bool CheckInRange(Vector3 point, float checkRadius);

	public override string ToString()
	{
		string text = $"{typeName}: sid:{m_Sid}-rangeType:{rangeType}-detectorTypes:{m_AvailableDetectors}-InRangeDetectors:";
		if (m_InRangeDetectorSids != null && m_InRangeDetectorSids.Count > 0)
		{
			foreach (int inRangeDetectorSid in m_InRangeDetectorSids)
			{
				text += $"{inRangeDetectorSid},";
			}
		}
		else
		{
			text += "NONE";
		}
		return text;
	}

	public bool IsInRange(RangeDetectorBase detector)
	{
		return m_InRangeDetectorSids.Contains(detector.sid);
	}

	public bool MarkInRange(RangeDetectorBase detector, bool invokeCb = true)
	{
		if (m_InRangeDetectorSids.Add(detector.sid))
		{
			if (invokeCb)
			{
				try
				{
					container.onDetectorEnter?.Invoke(detector);
				}
				catch (Exception ex)
				{
					MJLog.LogException(ex, ELogModule.PhysicsSimulation);
				}
			}
			return true;
		}
		return false;
	}

	public bool MarkOutOfRange(RangeDetectorBase detector, bool invokeCb = true)
	{
		if (m_InRangeDetectorSids.Remove(detector.sid))
		{
			if (invokeCb)
			{
				try
				{
					container.onDetectorExit?.Invoke(detector);
				}
				catch (Exception ex)
				{
					MJLog.LogException(ex, ELogModule.PhysicsSimulation);
				}
			}
			return true;
		}
		return false;
	}

	public void MarkStayInRange(RangeDetectorBase detector)
	{
		try
		{
			container.onDetectorStay?.Invoke(detector);
		}
		catch (Exception ex)
		{
			MJLog.LogException(ex, ELogModule.PhysicsSimulation);
		}
	}

	public virtual void OnReset()
	{
		container = null;
		m_Sid = 0;
		m_IsActive = false;
		m_AvailableDetectors = EDetectorType.None;
		m_OnActiveChanged = null;
		if (m_InRangeDetectorSids != null)
		{
			m_InRangeDetectorSids.Clear();
			AzurCollectionPool<HashSet<int>, int>.Release(m_InRangeDetectorSids);
			m_InRangeDetectorSids = null;
		}
	}

	public bool Init(RangeItemContainerBase container, RangeItemInitDataBase data, Action<IRangeItem, bool> activeChangedCb = null)
	{
		if (container == null || data.availableDetectors == EDetectorType.None)
		{
			return false;
		}
		this.container = container;
		m_Sid = Singleton<PhysicsSimulationManager>.Instance.GetRangeItemSid();
		m_AvailableDetectors = data.availableDetectors;
		m_InRangeDetectorSids = AzurCollectionPool<HashSet<int>, int>.Get();
		m_InRangeDetectorSids.Clear();
		m_IsStatic = data.isStatic;
		m_IsActive = true;
		m_OnActiveChanged = activeChangedCb;
		return OnInit(data);
	}

	public void SetActive(bool value)
	{
		if (value != m_IsActive)
		{
			m_IsActive = value;
			m_OnActiveChanged?.Invoke(this, m_IsActive);
		}
	}

	protected abstract bool OnInit(RangeItemInitDataBase data);
}
