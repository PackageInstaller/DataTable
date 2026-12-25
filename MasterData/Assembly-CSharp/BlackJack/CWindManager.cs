using System.Collections.Generic;
using UnityEngine;

namespace BlackJack;

public class CWindManager
{
	public class CWind
	{
		public enum EType
		{
			Unknown,
			Directional,
			Point,
			GustDirectional,
			GustPoint,
			PressurePoint
		}

		public CWindShaderConstants.CBase m_shaderConstant;

		public EType m_type;

		public float m_startTime;

		public float m_keepTime;

		public void Initialize(EType p1, float p2, float p3)
		{
			m_type = p1;
			m_startTime = p2;
			m_keepTime = p3;
			switch (m_type)
			{
			case EType.Directional:
				m_shaderConstant = ObjectPool<CWindShaderConstants.CDirectionalWind>.Get();
				break;
			case EType.Point:
				m_shaderConstant = ObjectPool<CWindShaderConstants.CPointWind>.Get();
				break;
			case EType.GustDirectional:
				m_shaderConstant = ObjectPool<CWindShaderConstants.CGustDirectionalWind>.Get();
				((CWindShaderConstants.CGustDirectionalWind)m_shaderConstant).m_startTime = m_startTime;
				break;
			case EType.GustPoint:
				m_shaderConstant = ObjectPool<CWindShaderConstants.CGustPointWind>.Get();
				((CWindShaderConstants.CGustPointWind)m_shaderConstant).m_startTime = m_startTime;
				break;
			case EType.PressurePoint:
				m_shaderConstant = ObjectPool<CWindShaderConstants.CPointPressure>.Get();
				break;
			}
		}

		public void Uninitialize()
		{
			if (m_shaderConstant != null)
			{
				m_shaderConstant.RestoreDefault();
				switch (m_type)
				{
				case EType.Directional:
					ObjectPool<CWindShaderConstants.CDirectionalWind>.Release((CWindShaderConstants.CDirectionalWind)m_shaderConstant);
					break;
				case EType.Point:
					ObjectPool<CWindShaderConstants.CPointWind>.Release((CWindShaderConstants.CPointWind)m_shaderConstant);
					break;
				case EType.GustDirectional:
					ObjectPool<CWindShaderConstants.CGustDirectionalWind>.Release((CWindShaderConstants.CGustDirectionalWind)m_shaderConstant);
					break;
				case EType.GustPoint:
					ObjectPool<CWindShaderConstants.CGustPointWind>.Release((CWindShaderConstants.CGustPointWind)m_shaderConstant);
					break;
				case EType.PressurePoint:
					ObjectPool<CWindShaderConstants.CPointPressure>.Release((CWindShaderConstants.CPointPressure)m_shaderConstant);
					break;
				}
				m_shaderConstant = null;
			}
			m_keepTime = 0f;
			m_type = EType.Unknown;
		}

		public void Update()
		{
			if (m_keepTime > 0f && Time.time - m_startTime >= m_keepTime)
			{
				Uninitialize();
			}
		}

		public Vector3 GetWind(Vector3 p1)
		{
			Vector3 result = Vector3.zero;
			switch (m_type)
			{
			case EType.Directional:
			{
				CWindShaderConstants.CDirectionalWind cDirectionalWind = (CWindShaderConstants.CDirectionalWind)m_shaderConstant;
				float num5 = Vector3.Dot(cDirectionalWind.m_direction.normalized, p1);
				if (((cDirectionalWind.m_startDistance < 10000f && num5 >= 0f) || cDirectionalWind.m_startDistance > 10000f) && (Time.time - num5 / cDirectionalWind.m_speed) % cDirectionalWind.m_interval <= cDirectionalWind.m_keep)
				{
					result = cDirectionalWind.m_direction * cDirectionalWind.m_intensity;
				}
				break;
			}
			case EType.Point:
			{
				CWindShaderConstants.CPointWind cPointWind = (CWindShaderConstants.CPointWind)m_shaderConstant;
				float num6 = Vector3.Distance(cPointWind.m_position, p1);
				if ((Time.time - num6 / cPointWind.m_speed) % cPointWind.m_interval <= cPointWind.m_keep)
				{
					result = (cPointWind.m_position - p1).normalized * cPointWind.m_intensity;
				}
				break;
			}
			case EType.GustDirectional:
			{
				CWindShaderConstants.CGustDirectionalWind cGustDirectionalWind = (CWindShaderConstants.CGustDirectionalWind)m_shaderConstant;
				float num3 = Vector3.Dot(cGustDirectionalWind.m_direction.normalized, p1);
				if (num3 > 0f)
				{
					float num4 = Time.time - num3 / cGustDirectionalWind.m_speed;
					if (num4 > 0f && num4 <= cGustDirectionalWind.m_keep)
					{
						result = cGustDirectionalWind.m_direction * cGustDirectionalWind.m_intensity;
					}
				}
				break;
			}
			case EType.GustPoint:
			{
				CWindShaderConstants.CGustPointWind cGustPointWind = (CWindShaderConstants.CGustPointWind)m_shaderConstant;
				float num = Vector3.Distance(cGustPointWind.m_position, p1);
				if (num > 0f)
				{
					float num2 = Time.time - num / cGustPointWind.m_speed;
					if (num2 > 0f && num2 <= cGustPointWind.m_keep)
					{
						result = (cGustPointWind.m_position - p1).normalized * cGustPointWind.m_intensity;
					}
				}
				break;
			}
			}
			return result;
		}
	}

	private CWindShaderConstants m_windShaderConstants;

	private List<CWind> m_winds = new List<CWind>(64);

	private List<int> m_removeCache = new List<int>(64);

	public CAreaWindReceiverManager m_areaWindReceiverManager = new CAreaWindReceiverManager(CAreaWindReceiverManager.EAlgorithm.Simple);

	public CWindManager(CWindShaderConstants p1)
	{
		m_windShaderConstants = p1;
	}

	public CWindManager(int p1 = 4, int p2 = 4, int p3 = 4, int p4 = 4, int p5 = 4)
	{
		m_windShaderConstants = new CWindShaderConstants(p1, p2, p3, p4, p5);
	}

	public void Update()
	{
		m_removeCache.Clear();
		int num = 0;
		foreach (CWind wind in m_winds)
		{
			wind.Update();
			if (wind.m_shaderConstant == null)
			{
				m_removeCache.Add(num);
			}
			num++;
		}
		m_removeCache.Reverse();
		foreach (int item in m_removeCache)
		{
			m_winds.RemoveAt(item);
		}
		m_windShaderConstants.RestoreDefault();
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		foreach (CWind wind2 in m_winds)
		{
			CWindShaderConstants.CBase cBase = null;
			switch (wind2.m_type)
			{
			case CWind.EType.Directional:
				cBase = m_windShaderConstants.GetDirectionalWind(num2);
				num2++;
				break;
			case CWind.EType.Point:
				cBase = m_windShaderConstants.GetPointWind(num3);
				num3++;
				break;
			case CWind.EType.GustDirectional:
				cBase = m_windShaderConstants.GetGustDirectionalWind(num4);
				num4++;
				break;
			case CWind.EType.GustPoint:
				cBase = m_windShaderConstants.GetGustPointWind(num5);
				num5++;
				break;
			case CWind.EType.PressurePoint:
				cBase = m_windShaderConstants.GetPressurePoint(num6);
				num6++;
				break;
			}
			cBase?.CopyFrom(wind2.m_shaderConstant);
		}
		m_windShaderConstants.Update();
	}

	public CWind CreateWind(CWind.EType p1, float p2 = 0f)
	{
		CWind cWind = ObjectPool<CWind>.Get();
		cWind.Initialize(p1, Time.time, p2);
		m_winds.Add(cWind);
		return cWind;
	}

	public void DestroyWind(CWind p1)
	{
		p1.Uninitialize();
		m_winds.Remove(p1);
		ObjectPool<CWind>.Release(p1);
	}

	public Vector3 GetWind(Vector3 p1)
	{
		Vector3 zero = Vector3.zero;
		foreach (CWind wind in m_winds)
		{
			zero += wind.GetWind(p1);
		}
		return zero;
	}
}
