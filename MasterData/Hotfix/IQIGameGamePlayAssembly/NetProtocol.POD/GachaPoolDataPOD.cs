using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class GachaPoolDataPOD : IPOD
{
	public static readonly Func<GachaPoolDataPOD> FACTORY = () => new GachaPoolDataPOD();

	public static Func<GachaPoolDataPOD> DynamicFactory = FACTORY;

	private List<int> m_getAwards;

	private List<int> m_getRefreshAwards;

	public bool isRefresh;

	public List<int> getAwards
	{
		get
		{
			if (m_getAwards == null)
			{
				m_getAwards = new List<int>();
			}
			return m_getAwards;
		}
		private set
		{
			m_getAwards = value;
		}
	}

	public List<int> unsafe_getAwards
	{
		get
		{
			return m_getAwards;
		}
		set
		{
			m_getAwards = value;
		}
	}

	public List<int> getRefreshAwards
	{
		get
		{
			if (m_getRefreshAwards == null)
			{
				m_getRefreshAwards = new List<int>();
			}
			return m_getRefreshAwards;
		}
		private set
		{
			m_getRefreshAwards = value;
		}
	}

	public List<int> unsafe_getRefreshAwards
	{
		get
		{
			return m_getRefreshAwards;
		}
		set
		{
			m_getRefreshAwards = value;
		}
	}

	public GachaPoolDataPOD()
	{
	}

	public GachaPoolDataPOD(List<int> getAwards, List<int> getRefreshAwards, bool isRefresh)
	{
		m_getAwards = getAwards;
		m_getRefreshAwards = getRefreshAwards;
		this.isRefresh = isRefresh;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_list_int(m_getAwards);
		_out.Write_list_int(m_getRefreshAwards);
		_out.Write_boolean(isRefresh);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		m_getAwards = _in.Read_list_int();
		if (_in.HasRemaining())
		{
			m_getRefreshAwards = _in.Read_list_int();
			if (_in.HasRemaining())
			{
				isRefresh = _in.Read_boolean();
			}
		}
	}

	public GachaPoolDataPOD Clone()
	{
		GachaPoolDataPOD gachaPoolDataPOD = DynamicFactory();
		if (m_getAwards != null)
		{
			gachaPoolDataPOD.m_getAwards = new List<int>(m_getAwards);
		}
		if (m_getRefreshAwards != null)
		{
			gachaPoolDataPOD.m_getRefreshAwards = new List<int>(m_getRefreshAwards);
		}
		gachaPoolDataPOD.isRefresh = isRefresh;
		return gachaPoolDataPOD;
	}

	public void Clear()
	{
		m_getAwards = null;
		m_getRefreshAwards = null;
		isRefresh = false;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("GachaPoolDataPOD [");
		stringBuilder.Append("getAwards=");
		stringBuilder.Append(ListExtensions.ToString(m_getAwards));
		stringBuilder.Append(", getRefreshAwards=");
		stringBuilder.Append(ListExtensions.ToString(m_getRefreshAwards));
		stringBuilder.Append(", isRefresh=");
		stringBuilder.Append(isRefresh);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
