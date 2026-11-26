using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public abstract class ItemMoveNavigator : IClass
{
	protected WorldNavigateGpsInfo m_GpsInfo;

	protected WorldNavigateGpsInfo m_StartInfo;

	public WorldNavigateGpsInfo GpsInfo => m_GpsInfo;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Init(WorldNavigateGpsInfo gpsInfo, NavigateInitData data = null)
	{
		m_GpsInfo = gpsInfo;
		m_StartInfo = gpsInfo;
		OnInit(data);
	}

	public void Update(WorldNavigateGpsInfo gpsInfo, float dTime)
	{
		m_GpsInfo = gpsInfo;
		OnUpdate(dTime);
	}

	protected virtual void OnInit(NavigateInitData data)
	{
	}

	protected virtual void OnUpdate(float dTime)
	{
	}

	public abstract bool IsCompleted();

	public virtual Vector3 GetStartPosition()
	{
		return m_StartInfo.CurrentPos;
	}

	public abstract Vector3 GetDestination();

	public abstract Vector3 GetExpectWay();

	public abstract Vector3 GetSamplePosition(float alpha);

	public abstract Vector3 GetSamplePosSlope(float alpha);

	public virtual Vector3 GetOrbitNearestPoint(Vector3 p1)
	{
		return m_GpsInfo.CurrentPos;
	}

	public virtual ItemMoveConst.EMoveStateMark GetStateMark()
	{
		return ItemMoveConst.EMoveStateMark.None;
	}

	public void OnReset()
	{
		Reset();
	}

	protected abstract void Reset();
}
