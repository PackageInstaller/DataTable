using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class SMSPOD : IPOD
{
	public static readonly Func<SMSPOD> FACTORY = () => new SMSPOD();

	public static Func<SMSPOD> DynamicFactory = FACTORY;

	public int cid;

	public bool read;

	public int showTime;

	private List<int> m_selectedIndex;

	public List<int> selectedIndex
	{
		get
		{
			if (m_selectedIndex == null)
			{
				m_selectedIndex = new List<int>();
			}
			return m_selectedIndex;
		}
		private set
		{
			m_selectedIndex = value;
		}
	}

	public List<int> unsafe_selectedIndex
	{
		get
		{
			return m_selectedIndex;
		}
		set
		{
			m_selectedIndex = value;
		}
	}

	public SMSPOD()
	{
	}

	public SMSPOD(int cid, bool read, int showTime, List<int> selectedIndex)
	{
		this.cid = cid;
		this.read = read;
		this.showTime = showTime;
		m_selectedIndex = selectedIndex;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(cid);
		_out.Write_boolean(read);
		_out.Write_int(showTime);
		_out.Write_list_int(m_selectedIndex);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		cid = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		read = _in.Read_boolean();
		if (_in.HasRemaining())
		{
			showTime = _in.Read_int();
			if (_in.HasRemaining())
			{
				m_selectedIndex = _in.Read_list_int();
			}
		}
	}

	public SMSPOD Clone()
	{
		SMSPOD sMSPOD = DynamicFactory();
		sMSPOD.cid = cid;
		sMSPOD.read = read;
		sMSPOD.showTime = showTime;
		if (m_selectedIndex != null)
		{
			sMSPOD.m_selectedIndex = new List<int>(m_selectedIndex);
		}
		return sMSPOD;
	}

	public void Clear()
	{
		cid = 0;
		read = false;
		showTime = 0;
		m_selectedIndex = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SMSPOD [");
		stringBuilder.Append("cid=");
		stringBuilder.Append(cid);
		stringBuilder.Append(", read=");
		stringBuilder.Append(read);
		stringBuilder.Append(", showTime=");
		stringBuilder.Append(showTime);
		stringBuilder.Append(", selectedIndex=");
		stringBuilder.Append(ListExtensions.ToString(m_selectedIndex));
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
