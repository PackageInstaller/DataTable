using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class MainCityNpcPOD : IPOD
{
	public static readonly Func<MainCityNpcPOD> FACTORY = () => new MainCityNpcPOD();

	public static Func<MainCityNpcPOD> DynamicFactory = FACTORY;

	public int id;

	public int cid;

	public bool active;

	public Vector3POD pos;

	private Dictionary<int, int> m_serviceCount;

	public Vector3POD dirEuler;

	public bool activeCheckPoint;

	public Dictionary<int, int> serviceCount
	{
		get
		{
			if (m_serviceCount == null)
			{
				m_serviceCount = new Dictionary<int, int>();
			}
			return m_serviceCount;
		}
		private set
		{
			m_serviceCount = value;
		}
	}

	public Dictionary<int, int> unsafe_serviceCount
	{
		get
		{
			return m_serviceCount;
		}
		set
		{
			m_serviceCount = value;
		}
	}

	public MainCityNpcPOD()
	{
	}

	public MainCityNpcPOD(int id, int cid, bool active, Vector3POD pos, Dictionary<int, int> serviceCount, Vector3POD dirEuler, bool activeCheckPoint)
	{
		this.id = id;
		this.cid = cid;
		this.active = active;
		this.pos = pos;
		m_serviceCount = serviceCount;
		this.dirEuler = dirEuler;
		this.activeCheckPoint = activeCheckPoint;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(id);
		_out.Write_int(cid);
		_out.Write_boolean(active);
		_out.Write_pod(pos);
		_out.Write_map_int_int(m_serviceCount);
		_out.Write_pod(dirEuler);
		_out.Write_boolean(activeCheckPoint);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		id = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		cid = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		active = _in.Read_boolean();
		if (!_in.HasRemaining())
		{
			return;
		}
		pos = _in.Read_pod(Vector3POD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		m_serviceCount = _in.Read_map_int_int();
		if (_in.HasRemaining())
		{
			dirEuler = _in.Read_pod(Vector3POD.DynamicFactory);
			if (_in.HasRemaining())
			{
				activeCheckPoint = _in.Read_boolean();
			}
		}
	}

	public MainCityNpcPOD Clone()
	{
		MainCityNpcPOD mainCityNpcPOD = DynamicFactory();
		mainCityNpcPOD.id = id;
		mainCityNpcPOD.cid = cid;
		mainCityNpcPOD.active = active;
		if (pos != null)
		{
			mainCityNpcPOD.pos = pos.Clone();
		}
		if (m_serviceCount != null)
		{
			mainCityNpcPOD.m_serviceCount = new Dictionary<int, int>(m_serviceCount);
		}
		if (dirEuler != null)
		{
			mainCityNpcPOD.dirEuler = dirEuler.Clone();
		}
		mainCityNpcPOD.activeCheckPoint = activeCheckPoint;
		return mainCityNpcPOD;
	}

	public void Clear()
	{
		id = 0;
		cid = 0;
		active = false;
		pos = null;
		m_serviceCount = null;
		dirEuler = null;
		activeCheckPoint = false;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MainCityNpcPOD [");
		stringBuilder.Append("id=");
		stringBuilder.Append(id);
		stringBuilder.Append(", cid=");
		stringBuilder.Append(cid);
		stringBuilder.Append(", active=");
		stringBuilder.Append(active);
		stringBuilder.Append(", pos=");
		stringBuilder.Append(pos);
		stringBuilder.Append(", serviceCount=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_serviceCount));
		stringBuilder.Append(", dirEuler=");
		stringBuilder.Append(dirEuler);
		stringBuilder.Append(", activeCheckPoint=");
		stringBuilder.Append(activeCheckPoint);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
