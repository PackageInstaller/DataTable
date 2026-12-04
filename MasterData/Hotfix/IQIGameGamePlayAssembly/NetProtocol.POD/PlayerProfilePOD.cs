using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class PlayerProfilePOD : IPOD
{
	public static readonly Func<PlayerProfilePOD> FACTORY = () => new PlayerProfilePOD();

	public static Func<PlayerProfilePOD> DynamicFactory = FACTORY;

	public PlayerSimplePOD simplePOD;

	public int currProfileCardTheme;

	public int birthday;

	public long createTime;

	public int heroCount;

	public int worldBossHighRankType;

	public int worldBossHighRank;

	private Dictionary<int, FormationHeroInfoPOD> m_showHeroes;

	public Dictionary<int, FormationHeroInfoPOD> showHeroes
	{
		get
		{
			if (m_showHeroes == null)
			{
				m_showHeroes = new Dictionary<int, FormationHeroInfoPOD>();
			}
			return m_showHeroes;
		}
		private set
		{
			m_showHeroes = value;
		}
	}

	public Dictionary<int, FormationHeroInfoPOD> unsafe_showHeroes
	{
		get
		{
			return m_showHeroes;
		}
		set
		{
			m_showHeroes = value;
		}
	}

	public PlayerProfilePOD()
	{
	}

	public PlayerProfilePOD(PlayerSimplePOD simplePOD, int currProfileCardTheme, int birthday, long createTime, int heroCount, int worldBossHighRankType, int worldBossHighRank, Dictionary<int, FormationHeroInfoPOD> showHeroes)
	{
		this.simplePOD = simplePOD;
		this.currProfileCardTheme = currProfileCardTheme;
		this.birthday = birthday;
		this.createTime = createTime;
		this.heroCount = heroCount;
		this.worldBossHighRankType = worldBossHighRankType;
		this.worldBossHighRank = worldBossHighRank;
		m_showHeroes = showHeroes;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_pod(simplePOD);
		_out.Write_int(currProfileCardTheme);
		_out.Write_int(birthday);
		_out.Write_long(createTime);
		_out.Write_int(heroCount);
		_out.Write_int(worldBossHighRankType);
		_out.Write_int(worldBossHighRank);
		_out.Write_map_int_pod(m_showHeroes);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		simplePOD = _in.Read_pod(PlayerSimplePOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		currProfileCardTheme = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		birthday = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		createTime = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		heroCount = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		worldBossHighRankType = _in.Read_int();
		if (_in.HasRemaining())
		{
			worldBossHighRank = _in.Read_int();
			if (_in.HasRemaining())
			{
				m_showHeroes = _in.Read_map_int_pod(FormationHeroInfoPOD.DynamicFactory);
			}
		}
	}

	public PlayerProfilePOD Clone()
	{
		PlayerProfilePOD o = DynamicFactory();
		if (simplePOD != null)
		{
			o.simplePOD = simplePOD.Clone();
		}
		o.currProfileCardTheme = currProfileCardTheme;
		o.birthday = birthday;
		o.createTime = createTime;
		o.heroCount = heroCount;
		o.worldBossHighRankType = worldBossHighRankType;
		o.worldBossHighRank = worldBossHighRank;
		if (m_showHeroes != null)
		{
			o.m_showHeroes = new Dictionary<int, FormationHeroInfoPOD>();
			m_showHeroes.ToList().ForEach((KeyValuePair<int, FormationHeroInfoPOD> kv) =>
			{
				o.m_showHeroes.Add(kv.Key, kv.Value?.Clone());
			});
		}
		return o;
	}

	public void Clear()
	{
		simplePOD = null;
		currProfileCardTheme = 0;
		birthday = 0;
		createTime = 0L;
		heroCount = 0;
		worldBossHighRankType = 0;
		worldBossHighRank = 0;
		m_showHeroes = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerProfilePOD [");
		stringBuilder.Append("simplePOD=");
		stringBuilder.Append(simplePOD);
		stringBuilder.Append(", currProfileCardTheme=");
		stringBuilder.Append(currProfileCardTheme);
		stringBuilder.Append(", birthday=");
		stringBuilder.Append(birthday);
		stringBuilder.Append(", createTime=");
		stringBuilder.Append(createTime);
		stringBuilder.Append(", heroCount=");
		stringBuilder.Append(heroCount);
		stringBuilder.Append(", worldBossHighRankType=");
		stringBuilder.Append(worldBossHighRankType);
		stringBuilder.Append(", worldBossHighRank=");
		stringBuilder.Append(worldBossHighRank);
		stringBuilder.Append(", showHeroes=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_showHeroes));
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
