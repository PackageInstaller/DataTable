using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class MainCityRegionPOD : IPOD
{
	public static readonly Func<MainCityRegionPOD> FACTORY = () => new MainCityRegionPOD();

	public static Func<MainCityRegionPOD> DynamicFactory = FACTORY;

	public int cid;

	public int weatherCid;

	private List<MainCityNpcPOD> m_npcs;

	public List<MainCityNpcPOD> npcs
	{
		get
		{
			if (m_npcs == null)
			{
				m_npcs = new List<MainCityNpcPOD>();
			}
			return m_npcs;
		}
		private set
		{
			m_npcs = value;
		}
	}

	public List<MainCityNpcPOD> unsafe_npcs
	{
		get
		{
			return m_npcs;
		}
		set
		{
			m_npcs = value;
		}
	}

	public MainCityRegionPOD()
	{
	}

	public MainCityRegionPOD(int cid, int weatherCid, List<MainCityNpcPOD> npcs)
	{
		this.cid = cid;
		this.weatherCid = weatherCid;
		m_npcs = npcs;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(cid);
		_out.Write_int(weatherCid);
		_out.Write_list_pod(m_npcs);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		cid = _in.Read_int();
		if (_in.HasRemaining())
		{
			weatherCid = _in.Read_int();
			if (_in.HasRemaining())
			{
				m_npcs = _in.Read_list_pod(MainCityNpcPOD.DynamicFactory);
			}
		}
	}

	public MainCityRegionPOD Clone()
	{
		MainCityRegionPOD mainCityRegionPOD = DynamicFactory();
		mainCityRegionPOD.cid = cid;
		mainCityRegionPOD.weatherCid = weatherCid;
		if (m_npcs != null)
		{
			mainCityRegionPOD.m_npcs = m_npcs.ConvertAll((MainCityNpcPOD o) => o?.Clone());
		}
		return mainCityRegionPOD;
	}

	public void Clear()
	{
		cid = 0;
		weatherCid = 0;
		m_npcs = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MainCityRegionPOD [");
		stringBuilder.Append("cid=");
		stringBuilder.Append(cid);
		stringBuilder.Append(", weatherCid=");
		stringBuilder.Append(weatherCid);
		stringBuilder.Append(", npcs=");
		stringBuilder.Append(ListExtensions.ToString(m_npcs));
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
