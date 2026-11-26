using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Framework.Core;
using UnityEngine;

namespace Azur.Gameplay.PhysicsSimulation;

public abstract class RangeDetectorBase : ITransformWrap, IClass
{
	private float m_CheckRadius;

	private float m_InitialRadius;

	private int m_CheckFrameInterval;

	private EDetectorType m_DetectorType;

	protected HashSet<int> m_InRangeItemSids;

	protected Action<IRangeItem> m_OnEnterRange;

	protected Action<IRangeItem> m_OnExitRange;

	protected Action<IRangeItem> m_OnStayInRange;

	protected Action<RangeDetectorBase, bool> m_OnDetectorActiveChanged;

	private bool m_IsActive;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int sid { get; private set; }

	public abstract bool isValid { get; }

	public abstract Transform transform { get; }

	public virtual float checkRadius => m_CheckRadius;

	public virtual float initialRadius => m_InitialRadius;

	internal virtual int checkFrameInterval => m_CheckFrameInterval;

	public virtual string typeName => GetType().ToString();

	public virtual EDetectorType detectorType => m_DetectorType;

	public IEnumerable<int> inRangeItemSids => m_InRangeItemSids;

	internal Action<IRangeItem> onStayInRange => m_OnStayInRange;

	public bool isActive
	{
		get
		{
			return m_IsActive;
		}
		protected set
		{
			if (m_IsActive != value)
			{
				m_IsActive = value;
				m_OnDetectorActiveChanged?.Invoke(this, value);
			}
		}
	}

	public override string ToString()
	{
		string text = $"{typeName}: sid:{sid}-active:{m_IsActive}-detectorType:{detectorType}-EnteredRanges:";
		if (m_InRangeItemSids != null && m_InRangeItemSids.Count > 0)
		{
			foreach (int inRangeItemSid in m_InRangeItemSids)
			{
				text += $"{inRangeItemSid},";
			}
		}
		else
		{
			text += "NONE";
		}
		return text;
	}

	public virtual void OnReset()
	{
		sid = 0;
		m_IsActive = false;
		m_InRangeItemSids.Clear();
		AzurCollectionPool<HashSet<int>, int>.Release(m_InRangeItemSids);
		m_DetectorType = EDetectorType.None;
		m_CheckRadius = 0f;
		m_InitialRadius = 0f;
		m_InRangeItemSids = null;
		m_OnEnterRange = null;
		m_OnExitRange = null;
		m_OnStayInRange = null;
		m_OnDetectorActiveChanged = null;
		m_CheckFrameInterval = 0;
	}

	public bool Init(RangeDetectorInitDataBase data, Action<RangeDetectorBase, bool> activeStateChangedCb)
	{
		if (data == null || data.detectorType == EDetectorType.None)
		{
			return false;
		}
		sid = Singleton<PhysicsSimulationManager>.Instance.GetDetectorSid();
		m_InRangeItemSids = AzurCollectionPool<HashSet<int>, int>.Get();
		m_CheckFrameInterval = Mathf.Clamp(data.checkFrameInterval, 0, 10);
		if (m_CheckFrameInterval == 0)
		{
			m_CheckFrameInterval = 5;
		}
		m_IsActive = data.active;
		m_InitialRadius = (m_CheckRadius = data.checkRadius);
		m_DetectorType = data.detectorType;
		m_OnEnterRange = data.onEnterRange;
		m_OnExitRange = data.onExitRange;
		m_OnStayInRange = data.onStayInRange;
		m_OnDetectorActiveChanged = activeStateChangedCb;
		return OnInit(data);
	}

	protected abstract bool OnInit(RangeDetectorInitDataBase data);

	public virtual bool IsInRange(int rangeItemSid)
	{
		return m_InRangeItemSids.Contains(rangeItemSid);
	}

	public virtual bool IsInRange(IRangeItem item)
	{
		return IsInRange(item.GetSid());
	}

	public virtual void SetActive(bool active)
	{
		isActive = active;
	}

	public virtual void SetCheckRadius(float radius)
	{
		if (!(radius < 0f) && !Mathf.Approximately(radius, m_CheckRadius))
		{
			m_CheckRadius = radius;
		}
	}

	internal virtual bool HasSetCheckRadius()
	{
		return !Mathf.Approximately(m_CheckRadius, m_InitialRadius);
	}

	public virtual void ResetCheckRadius()
	{
		m_CheckRadius = m_InitialRadius;
	}

	internal virtual bool MarkInRange(IRangeItem item, bool invokeCb = true)
	{
		if (m_InRangeItemSids.Add(item.GetSid()))
		{
			if (invokeCb)
			{
				try
				{
					m_OnEnterRange?.Invoke(item);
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

	internal virtual bool MarkOutOfRange(IRangeItem item, bool invokeCb = true)
	{
		if (m_InRangeItemSids.Remove(item.GetSid()))
		{
			if (invokeCb)
			{
				try
				{
					m_OnExitRange?.Invoke(item);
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
}
