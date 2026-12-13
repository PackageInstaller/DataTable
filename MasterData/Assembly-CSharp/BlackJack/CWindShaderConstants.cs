using UnityEngine;

namespace BlackJack;

public class CWindShaderConstants
{
	public abstract class CBase
	{
		public float m_intensity;

		protected CShaderParameter[] m_shaderParameters;

		internal CBase(int _1)
		{
			m_shaderParameters = new CShaderParameter[_1];
			for (int i = 0; i < _1; i++)
			{
				m_shaderParameters[i] = new CShaderParameter();
			}
		}

		internal CBase(CWindShaderConstants _1, int _1, int _1, int _1)
		{
			m_shaderParameters = new CShaderParameter[_1];
			for (int i = 0; i < _1; i++)
			{
				m_shaderParameters[i] = new CShaderParameter(_1.m_shaderParameter, _1 + _1 * _1 + i);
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

		internal virtual void CopyFrom(CBase _1)
		{
			m_intensity = _1.m_intensity;
		}
	}

	public class CBaseWind : CBase
	{
		public float m_speed = 0.0001f;

		public float m_keep = 0.0001f;

		internal CBaseWind(int _1)
			: base(_1)
		{
		}

		internal CBaseWind(CWindShaderConstants _1, int _1, int _1, int _1)
			: base(_1, _1, _1, _1)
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

		internal override void CopyFrom(CBase _1)
		{
			m_speed = ((CBaseWind)_1).m_speed;
			m_keep = ((CBaseWind)_1).m_keep;
			base.CopyFrom(_1);
		}
	}

	public class CPersistenceWind : CBaseWind
	{
		public float m_interval = 1f;

		internal CPersistenceWind(int _1)
			: base(_1)
		{
		}

		internal CPersistenceWind(CWindShaderConstants _1, int _1, int _1, int _1)
			: base(_1, _1, _1, _1)
		{
		}

		internal override void RestoreDefault()
		{
			m_interval = 1f;
			base.RestoreDefault();
		}

		internal override void CopyFrom(CBase _1)
		{
			m_interval = ((CPersistenceWind)_1).m_interval;
			base.CopyFrom(_1);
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

		internal CDirectionalWind(CWindShaderConstants _1, int _1)
			: base(_1, _1.WindDirectionalConstantOffset, 2, _1)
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

		internal override void CopyFrom(CBase _1)
		{
			m_direction = ((CDirectionalWind)_1).m_direction;
			m_startDistance = ((CDirectionalWind)_1).m_startDistance;
			base.CopyFrom(_1);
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

		internal CPointWind(CWindShaderConstants _1, int _1)
			: base(_1, _1.WindPointConstantOffset, 2, _1)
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

		internal override void CopyFrom(CBase _1)
		{
			m_position = ((CPointWind)_1).m_position;
			m_distance = ((CPointWind)_1).m_distance;
			base.CopyFrom(_1);
		}
	}

	public class CGustWind : CBaseWind
	{
		public float m_startTime;

		public float m_distance;

		public CGustWind(int _1)
			: base(_1)
		{
		}

		internal CGustWind(CWindShaderConstants _1, int _1, int _1, int _1)
			: base(_1, _1, _1, _1)
		{
		}

		internal override void RestoreDefault()
		{
			m_startTime = 0f;
			m_distance = 0f;
			base.RestoreDefault();
		}

		internal override void CopyFrom(CBase _1)
		{
			m_startTime = ((CGustWind)_1).m_startTime;
			m_distance = ((CGustWind)_1).m_distance;
			base.CopyFrom(_1);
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

		internal CGustDirectionalWind(CWindShaderConstants _1, int _1)
			: base(_1, _1.GustWindDirectionalConstartOffset, 2, _1)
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

		internal override void CopyFrom(CBase _1)
		{
			m_direction = ((CGustDirectionalWind)_1).m_direction;
			m_startDistance = ((CGustDirectionalWind)_1).m_startDistance;
			base.CopyFrom(_1);
		}
	}

	public class CGustPointWind : CGustWind
	{
		public Vector3 m_position = Vector3.zero;

		public CGustPointWind()
			: base(2)
		{
		}

		internal CGustPointWind(CWindShaderConstants _1, int _1)
			: base(_1, _1.GustWindPointConstantOffset, 2, _1)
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

		internal override void CopyFrom(CBase _1)
		{
			m_position = ((CGustPointWind)_1).m_position;
			base.CopyFrom(_1);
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

		internal CPointPressure(CWindShaderConstants _1, int _1)
			: base(_1, _1.PressurePointConstantOffset, 2, _1)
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

		internal override void CopyFrom(CBase _1)
		{
			m_position = ((CPointPressure)_1).m_position;
			m_radius = ((CPointPressure)_1).m_radius;
			base.CopyFrom(_1);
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

	public CWindShaderConstants(int _1 = 4, int _1 = 4, int _1 = 4, int _1 = 4, int _1 = 4)
	{
		m_numDirectionalWind = _1;
		m_numPointWind = _1;
		m_numGustDirectionalWind = _1;
		m_numGustPointWind = _1;
		m_numPressurePoint = _1;
		m_shaderParameter = new CArrayShaderParameter("_GlobalWindConstants", m_numDirectionalWind * 2 + m_numPointWind * 2 + m_numGustDirectionalWind * 2 + m_numGustPointWind * 2 + _1 * 2 + 1);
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

	public CDirectionalWind GetDirectionalWind(int _1 = 0)
	{
		if (_1 >= m_numDirectionalWind)
		{
			return null;
		}
		return m_winds[_1] as CDirectionalWind;
	}

	public CPointWind GetPointWind(int _1 = 0)
	{
		int numDirectionalWind = m_numDirectionalWind;
		if (_1 >= m_numPointWind)
		{
			return null;
		}
		return m_winds[numDirectionalWind + _1] as CPointWind;
	}

	public CGustDirectionalWind GetGustDirectionalWind(int _1 = 0)
	{
		int num = m_numDirectionalWind + m_numPointWind;
		if (_1 >= m_numGustDirectionalWind)
		{
			return null;
		}
		return m_winds[num + _1] as CGustDirectionalWind;
	}

	public CGustPointWind GetGustPointWind(int _1 = 0)
	{
		int num = m_numDirectionalWind + m_numPointWind + m_numGustDirectionalWind;
		if (_1 >= m_numGustPointWind)
		{
			return null;
		}
		return m_winds[num + _1] as CGustPointWind;
	}

	public CPointPressure GetPressurePoint(int _1 = 0)
	{
		int num = m_numDirectionalWind + m_numPointWind + m_numGustDirectionalWind + m_numGustPointWind;
		if (_1 >= m_numPressurePoint)
		{
			return null;
		}
		return m_winds[num + _1] as CPointPressure;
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
