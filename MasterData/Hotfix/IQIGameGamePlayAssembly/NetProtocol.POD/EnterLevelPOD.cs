using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class EnterLevelPOD : IPOD
{
	public static readonly Func<EnterLevelPOD> FACTORY = () => new EnterLevelPOD();

	public static Func<EnterLevelPOD> DynamicFactory = FACTORY;

	public long id;

	public int cid;

	public LevelPlayerPOD player;

	private List<LevelOtherPlayerPOD> m_otherPlayers;

	public LevelRegionPOD region;

	private Dictionary<int, int> m_levelParams;

	public int timeHour;

	public List<LevelOtherPlayerPOD> otherPlayers
	{
		get
		{
			if (m_otherPlayers == null)
			{
				m_otherPlayers = new List<LevelOtherPlayerPOD>();
			}
			return m_otherPlayers;
		}
		private set
		{
			m_otherPlayers = value;
		}
	}

	public List<LevelOtherPlayerPOD> unsafe_otherPlayers
	{
		get
		{
			return m_otherPlayers;
		}
		set
		{
			m_otherPlayers = value;
		}
	}

	public Dictionary<int, int> levelParams
	{
		get
		{
			if (m_levelParams == null)
			{
				m_levelParams = new Dictionary<int, int>();
			}
			return m_levelParams;
		}
		private set
		{
			m_levelParams = value;
		}
	}

	public Dictionary<int, int> unsafe_levelParams
	{
		get
		{
			return m_levelParams;
		}
		set
		{
			m_levelParams = value;
		}
	}

	public EnterLevelPOD()
	{
	}

	public EnterLevelPOD(long id, int cid, LevelPlayerPOD player, List<LevelOtherPlayerPOD> otherPlayers, LevelRegionPOD region, Dictionary<int, int> levelParams, int timeHour)
	{
		this.id = id;
		this.cid = cid;
		this.player = player;
		m_otherPlayers = otherPlayers;
		this.region = region;
		m_levelParams = levelParams;
		this.timeHour = timeHour;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(id);
		_out.Write_int(cid);
		_out.Write_pod(player);
		_out.Write_list_pod(m_otherPlayers);
		_out.Write_pod(region);
		_out.Write_map_int_int(m_levelParams);
		_out.Write_int(timeHour);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		id = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		cid = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		player = _in.Read_pod(LevelPlayerPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		m_otherPlayers = _in.Read_list_pod(LevelOtherPlayerPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		region = _in.Read_pod(LevelRegionPOD.DynamicFactory);
		if (_in.HasRemaining())
		{
			m_levelParams = _in.Read_map_int_int();
			if (_in.HasRemaining())
			{
				timeHour = _in.Read_int();
			}
		}
	}

	public EnterLevelPOD Clone()
	{
		EnterLevelPOD enterLevelPOD = DynamicFactory();
		enterLevelPOD.id = id;
		enterLevelPOD.cid = cid;
		if (player != null)
		{
			enterLevelPOD.player = player.Clone();
		}
		if (m_otherPlayers != null)
		{
			enterLevelPOD.m_otherPlayers = m_otherPlayers.ConvertAll((LevelOtherPlayerPOD o) => o?.Clone());
		}
		if (region != null)
		{
			enterLevelPOD.region = region.Clone();
		}
		if (m_levelParams != null)
		{
			enterLevelPOD.m_levelParams = new Dictionary<int, int>(m_levelParams);
		}
		enterLevelPOD.timeHour = timeHour;
		return enterLevelPOD;
	}

	public void Clear()
	{
		id = 0L;
		cid = 0;
		player = null;
		m_otherPlayers = null;
		region = null;
		m_levelParams = null;
		timeHour = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("EnterLevelPOD [");
		stringBuilder.Append("id=");
		stringBuilder.Append(id);
		stringBuilder.Append(", cid=");
		stringBuilder.Append(cid);
		stringBuilder.Append(", player=");
		stringBuilder.Append(player);
		stringBuilder.Append(", otherPlayers=");
		stringBuilder.Append(ListExtensions.ToString(m_otherPlayers));
		stringBuilder.Append(", region=");
		stringBuilder.Append(region);
		stringBuilder.Append(", levelParams=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_levelParams));
		stringBuilder.Append(", timeHour=");
		stringBuilder.Append(timeHour);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
