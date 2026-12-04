using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class SoulPOD : IPOD
{
	public static readonly Func<SoulPOD> FACTORY = () => new SoulPOD();

	public static Func<SoulPOD> DynamicFactory = FACTORY;

	public int cid;

	public int skinCid;

	public int homeSkinCid;

	public int favor;

	public int favorLv;

	public int favorMaxLv;

	private Dictionary<int, bool> m_memory;

	private List<int> m_unlockPlotGroup;

	private List<int> m_completedPlotChapter;

	public bool smsCare;

	public Dictionary<int, bool> memory
	{
		get
		{
			if (m_memory == null)
			{
				m_memory = new Dictionary<int, bool>();
			}
			return m_memory;
		}
		private set
		{
			m_memory = value;
		}
	}

	public Dictionary<int, bool> unsafe_memory
	{
		get
		{
			return m_memory;
		}
		set
		{
			m_memory = value;
		}
	}

	public List<int> unlockPlotGroup
	{
		get
		{
			if (m_unlockPlotGroup == null)
			{
				m_unlockPlotGroup = new List<int>();
			}
			return m_unlockPlotGroup;
		}
		private set
		{
			m_unlockPlotGroup = value;
		}
	}

	public List<int> unsafe_unlockPlotGroup
	{
		get
		{
			return m_unlockPlotGroup;
		}
		set
		{
			m_unlockPlotGroup = value;
		}
	}

	public List<int> completedPlotChapter
	{
		get
		{
			if (m_completedPlotChapter == null)
			{
				m_completedPlotChapter = new List<int>();
			}
			return m_completedPlotChapter;
		}
		private set
		{
			m_completedPlotChapter = value;
		}
	}

	public List<int> unsafe_completedPlotChapter
	{
		get
		{
			return m_completedPlotChapter;
		}
		set
		{
			m_completedPlotChapter = value;
		}
	}

	public SoulPOD()
	{
	}

	public SoulPOD(int cid, int skinCid, int homeSkinCid, int favor, int favorLv, int favorMaxLv, Dictionary<int, bool> memory, List<int> unlockPlotGroup, List<int> completedPlotChapter, bool smsCare)
	{
		this.cid = cid;
		this.skinCid = skinCid;
		this.homeSkinCid = homeSkinCid;
		this.favor = favor;
		this.favorLv = favorLv;
		this.favorMaxLv = favorMaxLv;
		m_memory = memory;
		m_unlockPlotGroup = unlockPlotGroup;
		m_completedPlotChapter = completedPlotChapter;
		this.smsCare = smsCare;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(cid);
		_out.Write_int(skinCid);
		_out.Write_int(homeSkinCid);
		_out.Write_int(favor);
		_out.Write_int(favorLv);
		_out.Write_int(favorMaxLv);
		_out.Write_map_int_boolean(m_memory);
		_out.Write_list_int(m_unlockPlotGroup);
		_out.Write_list_int(m_completedPlotChapter);
		_out.Write_boolean(smsCare);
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
		skinCid = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		homeSkinCid = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		favor = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		favorLv = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		favorMaxLv = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_memory = _in.Read_map_int_boolean();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_unlockPlotGroup = _in.Read_list_int();
		if (_in.HasRemaining())
		{
			m_completedPlotChapter = _in.Read_list_int();
			if (_in.HasRemaining())
			{
				smsCare = _in.Read_boolean();
			}
		}
	}

	public SoulPOD Clone()
	{
		SoulPOD soulPOD = DynamicFactory();
		soulPOD.cid = cid;
		soulPOD.skinCid = skinCid;
		soulPOD.homeSkinCid = homeSkinCid;
		soulPOD.favor = favor;
		soulPOD.favorLv = favorLv;
		soulPOD.favorMaxLv = favorMaxLv;
		if (m_memory != null)
		{
			soulPOD.m_memory = new Dictionary<int, bool>(m_memory);
		}
		if (m_unlockPlotGroup != null)
		{
			soulPOD.m_unlockPlotGroup = new List<int>(m_unlockPlotGroup);
		}
		if (m_completedPlotChapter != null)
		{
			soulPOD.m_completedPlotChapter = new List<int>(m_completedPlotChapter);
		}
		soulPOD.smsCare = smsCare;
		return soulPOD;
	}

	public void Clear()
	{
		cid = 0;
		skinCid = 0;
		homeSkinCid = 0;
		favor = 0;
		favorLv = 0;
		favorMaxLv = 0;
		m_memory = null;
		m_unlockPlotGroup = null;
		m_completedPlotChapter = null;
		smsCare = false;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SoulPOD [");
		stringBuilder.Append("cid=");
		stringBuilder.Append(cid);
		stringBuilder.Append(", skinCid=");
		stringBuilder.Append(skinCid);
		stringBuilder.Append(", homeSkinCid=");
		stringBuilder.Append(homeSkinCid);
		stringBuilder.Append(", favor=");
		stringBuilder.Append(favor);
		stringBuilder.Append(", favorLv=");
		stringBuilder.Append(favorLv);
		stringBuilder.Append(", favorMaxLv=");
		stringBuilder.Append(favorMaxLv);
		stringBuilder.Append(", memory=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_memory));
		stringBuilder.Append(", unlockPlotGroup=");
		stringBuilder.Append(ListExtensions.ToString(m_unlockPlotGroup));
		stringBuilder.Append(", completedPlotChapter=");
		stringBuilder.Append(ListExtensions.ToString(m_completedPlotChapter));
		stringBuilder.Append(", smsCare=");
		stringBuilder.Append(smsCare);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
