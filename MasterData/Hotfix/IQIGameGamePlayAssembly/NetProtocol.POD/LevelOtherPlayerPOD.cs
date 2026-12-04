using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class LevelOtherPlayerPOD : IPOD
{
	public static readonly Func<LevelOtherPlayerPOD> FACTORY = () => new LevelOtherPlayerPOD();

	public static Func<LevelOtherPlayerPOD> DynamicFactory = FACTORY;

	public long id;

	public string name;

	public int level;

	public int exp;

	public int avatar;

	public int avatarFrame;

	private List<LevelHeroPOD> m_formationHeroes;

	public long leaderHeroId;

	public List<LevelHeroPOD> formationHeroes
	{
		get
		{
			if (m_formationHeroes == null)
			{
				m_formationHeroes = new List<LevelHeroPOD>();
			}
			return m_formationHeroes;
		}
		private set
		{
			m_formationHeroes = value;
		}
	}

	public List<LevelHeroPOD> unsafe_formationHeroes
	{
		get
		{
			return m_formationHeroes;
		}
		set
		{
			m_formationHeroes = value;
		}
	}

	public LevelOtherPlayerPOD()
	{
	}

	public LevelOtherPlayerPOD(long id, string name, int level, int exp, int avatar, int avatarFrame, List<LevelHeroPOD> formationHeroes, long leaderHeroId)
	{
		this.id = id;
		this.name = name;
		this.level = level;
		this.exp = exp;
		this.avatar = avatar;
		this.avatarFrame = avatarFrame;
		m_formationHeroes = formationHeroes;
		this.leaderHeroId = leaderHeroId;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(id);
		_out.Write_string(name);
		_out.Write_int(level);
		_out.Write_int(exp);
		_out.Write_int(avatar);
		_out.Write_int(avatarFrame);
		_out.Write_list_pod(m_formationHeroes);
		_out.Write_long(leaderHeroId);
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
		name = _in.Read_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		level = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		exp = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		avatar = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		avatarFrame = _in.Read_int();
		if (_in.HasRemaining())
		{
			m_formationHeroes = _in.Read_list_pod(LevelHeroPOD.DynamicFactory);
			if (_in.HasRemaining())
			{
				leaderHeroId = _in.Read_long();
			}
		}
	}

	public LevelOtherPlayerPOD Clone()
	{
		LevelOtherPlayerPOD levelOtherPlayerPOD = DynamicFactory();
		levelOtherPlayerPOD.id = id;
		levelOtherPlayerPOD.name = name;
		levelOtherPlayerPOD.level = level;
		levelOtherPlayerPOD.exp = exp;
		levelOtherPlayerPOD.avatar = avatar;
		levelOtherPlayerPOD.avatarFrame = avatarFrame;
		if (m_formationHeroes != null)
		{
			levelOtherPlayerPOD.m_formationHeroes = m_formationHeroes.ConvertAll((LevelHeroPOD o) => o?.Clone());
		}
		levelOtherPlayerPOD.leaderHeroId = leaderHeroId;
		return levelOtherPlayerPOD;
	}

	public void Clear()
	{
		id = 0L;
		name = null;
		level = 0;
		exp = 0;
		avatar = 0;
		avatarFrame = 0;
		m_formationHeroes = null;
		leaderHeroId = 0L;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LevelOtherPlayerPOD [");
		stringBuilder.Append("id=");
		stringBuilder.Append(id);
		stringBuilder.Append(", name=");
		stringBuilder.Append(name);
		stringBuilder.Append(", level=");
		stringBuilder.Append(level);
		stringBuilder.Append(", exp=");
		stringBuilder.Append(exp);
		stringBuilder.Append(", avatar=");
		stringBuilder.Append(avatar);
		stringBuilder.Append(", avatarFrame=");
		stringBuilder.Append(avatarFrame);
		stringBuilder.Append(", formationHeroes=");
		stringBuilder.Append(ListExtensions.ToString(m_formationHeroes));
		stringBuilder.Append(", leaderHeroId=");
		stringBuilder.Append(leaderHeroId);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
