using UnityEngine;

namespace BlackJack;

public class CWindShaderConstants
{
	public abstract class CBase
	{
		public float m_intensity;

		protected CShaderParameter[] m_shaderParameters;

		internal CBase(int p1)
		{
			m_shaderParameters = new CShaderParameter[p1];
			for (int i = 0; i < p1; i++)
			{
				m_shaderParameters[i] = new CShaderParameter();
			}
		}

		internal CBase(CWindShaderConstants p1, int p2, int p3, int p4)
		{
			m_shaderParameters = new CShaderParameter[p3];
			for (int i = 0; i < p3; i++)
			{
				m_shaderParameters[i] = new CShaderParameter(p1.m_shaderParameter, p2 + p4 * p3 + i);
			}
		}

		public virtual bool IsEnabled()
		{
			return m_intensity > 0f;
		}

		internal virtual void UpdateShaderParameter()
		{
			CShaderParameter[] shaderParameters = m_shaderParameters;
			for (int i = 0; i < shaderParameters.Length; i++)
			{
				shaderParameters[i].UpdateShaderParameter();
			}
		}

		internal virtual void RestoreDefault()
		{
			m_intensity = 0f;
		}

		internal virtual void CopyFrom(CBase p1)
		{
			m_intensity = p1.m_intensity;
		}
	}

	public class CBaseWind : CBase
	{
		public float m_speed = 0.0001f;

		public float m_keep = 0.0001f;

		internal CBaseWind(int p1)
			: base(p1)
		{
		}

		internal CBaseWind(CWindShaderConstants p1, int p2, int p3, int p4)
			: base(p1, p2, p3, p4)
		{
		}

		public override bool IsEnabled()
		{
			if (m_speed > 0f)
			{
				return base.IsEnabled();
			}
			return false;
		}

		internal override void RestoreDefault()
		{
			m_speed = 0.0001f;
			m_keep = 0.0001f;
			base.RestoreDefault();
		}

		internal override void CopyFrom(CBase p1)
		{
			m_speed = ((CBaseWind)p1).m_speed;
			m_keep = ((CBaseWind)p1).m_keep;
			base.CopyFrom(p1);
		}
	}

	public class CPersistenceWind : CBaseWind
	{
		public float m_interval = 1f;

		internal CPersistenceWind(int p1)
			: base(p1)
		{
		}

		internal CPersistenceWind(CWindShaderConstants p1, int p2, int p3, int p4)
			: base(p1, p2, p3, p4)
		{
		}

		internal override void RestoreDefault()
		{
			m_interval = 1f;
			base.RestoreDefault();
		}

		internal override void CopyFrom(CBase p1)
		{
			m_interval = ((CPersistenceWind)p1).m_interval;
			base.CopyFrom(p1);
		}
	}

	public class CDirectionalWind : CPersistenceWind
	{
		public Vector3 m_direction = Vector3.down;

		public float m_startDistance;

		public CDirectionalWind()
			: base(2)
		{
		}

		internal CDirectionalWind(CWindShaderConstants p1, int p2)
			: base(p1, p1.WindDirectionalConstantOffset, 2, p2)
		{
		}

		internal override void UpdateShaderParameter()
		{
			m_direction.Normalize();
			CShaderParameter obj = m_shaderParameters[0];
			obj.m_value.x = m_direction.x;
			obj.m_value.y = m_direction.y;
			obj.m_value.z = m_direction.z;
			obj.m_value.w = m_intensity;
			CShaderParameter obj2 = m_shaderParameters[1];
			obj2.m_value.x = m_speed;
			obj2.m_value.y = m_interval;
			obj2.m_value.z = m_keep;
			obj2.m_value.w = m_startDistance;
			base.UpdateShaderParameter();
		}

		internal override void RestoreDefault()
		{
			m_direction = Vector3.down;
			m_startDistance = 0f;
			base.RestoreDefault();
		}

		internal override void CopyFrom(CBase p1)
		{
			m_direction = ((CDirectionalWind)p1).m_direction;
			m_startDistance = ((CDirectionalWind)p1).m_startDistance;
			base.CopyFrom(p1);
		}
	}

	public class CPointWind : CPersistenceWind
	{
		public Vector3 m_position = Vector3.zero;

		public float m_distance;

		public CPointWind()
			: base(2)
		{
		}

		internal CPointWind(CWindShaderConstants p1, int p2)
			: base(p1, p1.WindPointConstantOffset, 2, p2)
		{
		}

		internal override void UpdateShaderParameter()
		{
			CShaderParameter obj = m_shaderParameters[0];
			obj.m_value.x = m_position.x;
			obj.m_value.y = m_position.y;
			obj.m_value.z = m_position.z;
			obj.m_value.w = m_intensity;
			CShaderParameter obj2 = m_shaderParameters[1];
			obj2.m_value.x = m_speed;
			obj2.m_value.y = m_interval;
			obj2.m_value.z = m_keep;
			obj2.m_value.w = m_distance;
			base.UpdateShaderParameter();
		}

		internal override void RestoreDefault()
		{
			m_position = Vector3.zero;
			m_distance = 0f;
			base.RestoreDefault();
		}

		internal override void CopyFrom(CBase p1)
		{
			m_position = ((CPointWind)p1).m_position;
			m_distance = ((CPointWind)p1).m_distance;
			base.CopyFrom(p1);
		}
	}

	public class CGustWind : CBaseWind
	{
		public float m_startTime;

		public float m_distance;

		public CGustWind(int p1)
			: base(p1)
		{
		}

		internal CGustWind(CWindShaderConstants p1, int p2, int p3, int p4)
			: base(p1, p2, p3, p4)
		{
		}

		internal override void RestoreDefault()
		{
			m_startTime = 0f;
			m_distance = 0f;
			base.RestoreDefault();
		}

		internal override void CopyFrom(CBase p1)
		{
			m_startTime = ((CGustWind)p1).m_startTime;
			m_distance = ((CGustWind)p1).m_distance;
			base.CopyFrom(p1);
		}
	}

	public class CGustDirectionalWind : CGustWind
	{
		public Vector3 m_direction = Vector3.down;

		public float m_startDistance;

		public CGustDirectionalWind()
			: base(2)
		{
		}

		internal CGustDirectionalWind(CWindShaderConstants p1, int p2)
			: base(p1, p1.GustWindDirectionalConstartOffset, 2, p2)
		{
		}

		public override bool IsEnabled()
		{
			if (base.IsEnabled())
			{
				return m_direction != Vector3.zero;
			}
			return false;
		}

		internal override void UpdateShaderParameter()
		{
			m_direction.Normalize();
			CShaderParameter obj = m_shaderParameters[0];
			obj.m_value.x = m_direction.x;
			obj.m_value.y = m_direction.y;
			obj.m_value.z = m_direction.z;
			obj.m_value.w = m_intensity;
			CShaderParameter obj2 = m_shaderParameters[1];
			obj2.m_value.x = Time.time - m_startTime;
			obj2.m_value.y = m_speed;
			obj2.m_value.z = m_startDistance;
			obj2.m_value.w = m_distance;
			base.UpdateShaderParameter();
		}

		internal override void RestoreDefault()
		{
			m_direction = Vector3.down;
			m_startDistance = 0f;
			base.RestoreDefault();
		}

		internal override void CopyFrom(CBase p1)
		{
			m_direction = ((CGustDirectionalWind)p1).m_direction;
			m_startDistance = ((CGustDirectionalWind)p1).m_startDistance;
			base.CopyFrom(p1);
		}
	}

	public class CGustPointWind : CGustWind
	{
		public Vector3 m_position = Vector3.zero;

		public CGustPointWind()
			: base(2)
		{
		}

		internal CGustPointWind(CWindShaderConstants p1, int p2)
			: base(p1, p1.GustWindPointConstantOffset, 2, p2)
		{
		}

		internal override void UpdateShaderParameter()
		{
			CShaderParameter obj = m_shaderParameters[0];
			obj.m_value.x = m_position.x;
			obj.m_value.y = m_position.y;
			obj.m_value.z = m_position.z;
			obj.m_value.w = m_intensity;
			CShaderParameter obj2 = m_shaderParameters[1];
			obj2.m_value.x = Time.time - m_startTime;
			obj2.m_value.y = m_speed;
			obj2.m_value.z = m_distance;
			base.UpdateShaderParameter();
		}

		internal override void RestoreDefault()
		{
			m_position = Vector3.zero;
			base.RestoreDefault();
		}

		internal override void CopyFrom(CBase p1)
		{
			m_position = ((CGustPointWind)p1).m_position;
			base.CopyFrom(p1);
		}
	}

	public class CPointPressure : CBase
	{
		public Vector3 m_position = Vector3.zero;

		public float m_radius;

		public CPointPressure()
			: base(2)
		{
		}

		internal CPointPressure(CWindShaderConstants p1, int p2)
			: base(p1, p1.PressurePointConstantOffset, 2, p2)
		{
		}

		public override bool IsEnabled()
		{
			if (m_radius > 0f)
			{
				return base.IsEnabled();
			}
			return false;
		}

		internal override void UpdateShaderParameter()
		{
			CShaderParameter obj = m_shaderParameters[0];
			obj.m_value.x = m_position.x;
			obj.m_value.y = m_position.y;
			obj.m_value.z = m_position.z;
			obj.m_value.w = m_intensity;
			m_shaderParameters[1].m_value.x = m_radius;
			base.UpdateShaderParameter();
		}

		internal override void RestoreDefault()
		{
			m_position = Vector3.zero;
			m_radius = 0.0001f;
			base.RestoreDefault();
		}

		internal override void CopyFrom(CBase p1)
		{
			m_position = ((CPointPressure)p1).m_position;
			m_radius = ((CPointPressure)p1).m_radius;
			base.CopyFrom(p1);
		}
	}

	private CArrayShaderParameter m_shaderParameter;

	private int m_numDirectionalWind;

	private int m_numPointWind;

	private int m_numGustDirectionalWind;

	private int m_numGustPointWind;

	private int m_numPressurePoint;

	internal const int WindDirectionalConstantCount = 2;

	internal const int WindPointConstantCount = 2;

	internal const int GustWindDirectionalConstantCount = 2;

	internal const int GustWindPointConstantCount = 2;

	internal const int PressurePointConstantCount = 2;

	internal const int UniformWindConstantCount = 1;

	public readonly CBase[] m_winds;

	internal int WindDirectionalConstantOffset => 0;

	internal int WindPointConstantOffset => WindDirectionalConstantOffset + m_numDirectionalWind * 2;

	internal int GustWindDirectionalConstartOffset => WindPointConstantOffset + m_numPointWind * 2;

	internal int GustWindPointConstantOffset => GustWindDirectionalConstartOffset + m_numGustDirectionalWind * 2;

	internal int PressurePointConstantOffset => GustWindPointConstantOffset + m_numGustPointWind * 2;

	internal int UniformWindConstantOffset => PressurePointConstantOffset + m_numPressurePoint * 2;

	public CWindShaderConstants(int p1 = 4, int p2 = 4, int p3 = 4, int p4 = 4, int p5 = 4)
	{
		m_numDirectionalWind = p1;
		m_numPointWind = p2;
		m_numGustDirectionalWind = p3;
		m_numGustPointWind = p4;
		m_numPressurePoint = p5;
		m_shaderParameter = new CArrayShaderParameter("_GlobalWindConstants", m_numDirectionalWind * 2 + m_numPointWind * 2 + m_numGustDirectionalWind * 2 + m_numGustPointWind * 2 + p5 * 2 + 1);
		m_winds = new CBase[m_numDirectionalWind + m_numPointWind + m_numGustDirectionalWind + m_numPressurePoint + m_numGustPointWind];
		int num = 0;
		for (int i = 0; i < m_numDirectionalWind; i++)
		{
			m_winds[num + i] = new CDirectionalWind(this, i);
		}
		num += m_numDirectionalWind;
		for (int j = 0; j < m_numPointWind; j++)
		{
			m_winds[num + j] = new CPointWind(this, j);
		}
		num += m_numPointWind;
		for (int k = 0; k < m_numGustDirectionalWind; k++)
		{
			m_winds[num + k] = new CGustDirectionalWind(this, k);
		}
		num += m_numGustDirectionalWind;
		for (int l = 0; l < m_numGustPointWind; l++)
		{
			m_winds[num + l] = new CGustPointWind(this, l);
		}
		num += m_numGustPointWind;
		for (int m = 0; m < m_numPressurePoint; m++)
		{
			m_winds[num + m] = new CPointPressure(this, m);
		}
	}

	public void Update()
	{
		CBase[] winds = m_winds;
		for (int i = 0; i < winds.Length; i++)
		{
			winds[i].UpdateShaderParameter();
		}
		m_shaderParameter.m_value[UniformWindConstantOffset].x = Time.time;
		m_shaderParameter.UpdateShaderParameter();
	}

	public CDirectionalWind GetDirectionalWind(int p1 = 0)
	{
		if (p1 >= m_numDirectionalWind)
		{
			return null;
		}
		return m_winds[p1] as CDirectionalWind;
	}

	public CPointWind GetPointWind(int p1 = 0)
	{
		int numDirectionalWind = m_numDirectionalWind;
		if (p1 >= m_numPointWind)
		{
			return null;
		}
		return m_winds[numDirectionalWind + p1] as CPointWind;
	}

	public CGustDirectionalWind GetGustDirectionalWind(int p1 = 0)
	{
		int num = m_numDirectionalWind + m_numPointWind;
		if (p1 >= m_numGustDirectionalWind)
		{
			return null;
		}
		return m_winds[num + p1] as CGustDirectionalWind;
	}

	public CGustPointWind GetGustPointWind(int p1 = 0)
	{
		int num = m_numDirectionalWind + m_numPointWind + m_numGustDirectionalWind;
		if (p1 >= m_numGustPointWind)
		{
			return null;
		}
		return m_winds[num + p1] as CGustPointWind;
	}

	public CPointPressure GetPressurePoint(int p1 = 0)
	{
		int num = m_numDirectionalWind + m_numPointWind + m_numGustDirectionalWind + m_numGustPointWind;
		if (p1 >= m_numPressurePoint)
		{
			return null;
		}
		return m_winds[num + p1] as CPointPressure;
	}

	public void RestoreDefault()
	{
		CBase[] winds = m_winds;
		for (int i = 0; i < winds.Length; i++)
		{
			winds[i].RestoreDefault();
		}
	}
}
