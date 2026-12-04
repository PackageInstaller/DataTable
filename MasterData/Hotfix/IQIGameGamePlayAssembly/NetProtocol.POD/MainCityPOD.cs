using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class MainCityPOD : IPOD
{
	public static readonly Func<MainCityPOD> FACTORY = () => new MainCityPOD();

	public static Func<MainCityPOD> DynamicFactory = FACTORY;

	private List<MainCityRegionPOD> m_regions;

	public int curRegionCid;

	public Vector3POD curPos;

	public List<MainCityRegionPOD> regions
	{
		get
		{
			if (m_regions == null)
			{
				m_regions = new List<MainCityRegionPOD>();
			}
			return m_regions;
		}
		private set
		{
			m_regions = value;
		}
	}

	public List<MainCityRegionPOD> unsafe_regions
	{
		get
		{
			return m_regions;
		}
		set
		{
			m_regions = value;
		}
	}

	public MainCityPOD()
	{
	}

	public MainCityPOD(List<MainCityRegionPOD> regions, int curRegionCid, Vector3POD curPos)
	{
		m_regions = regions;
		this.curRegionCid = curRegionCid;
		this.curPos = curPos;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_list_pod(m_regions);
		_out.Write_int(curRegionCid);
		_out.Write_pod(curPos);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		m_regions = _in.Read_list_pod(MainCityRegionPOD.DynamicFactory);
		if (_in.HasRemaining())
		{
			curRegionCid = _in.Read_int();
			if (_in.HasRemaining())
			{
				curPos = _in.Read_pod(Vector3POD.DynamicFactory);
			}
		}
	}

	public MainCityPOD Clone()
	{
		MainCityPOD mainCityPOD = DynamicFactory();
		if (m_regions != null)
		{
			mainCityPOD.m_regions = m_regions.ConvertAll((MainCityRegionPOD o) => o?.Clone());
		}
		mainCityPOD.curRegionCid = curRegionCid;
		if (curPos != null)
		{
			mainCityPOD.curPos = curPos.Clone();
		}
		return mainCityPOD;
	}

	public void Clear()
	{
		m_regions = null;
		curRegionCid = 0;
		curPos = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MainCityPOD [");
		stringBuilder.Append("regions=");
		stringBuilder.Append(ListExtensions.ToString(m_regions));
		stringBuilder.Append(", curRegionCid=");
		stringBuilder.Append(curRegionCid);
		stringBuilder.Append(", curPos=");
		stringBuilder.Append(curPos);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
