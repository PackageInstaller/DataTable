using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class LevelPlayerPOD : IPOD
{
	public static readonly Func<LevelPlayerPOD> FACTORY = () => new LevelPlayerPOD();

	public static Func<LevelPlayerPOD> DynamicFactory = FACTORY;

	public long id;

	public string name;

	public int level;

	public int exp;

	public int avatar;

	public int avatarFrame;

	private List<LevelHeroPOD> m_formationHeroes;

	public long leaderHeroId;

	private List<LevelBuffPOD> m_buffs;

	public int followerId;

	public int customCameraCid;

	public bool isQuickBarDisabled;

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

	public List<LevelBuffPOD> buffs
	{
		get
		{
			if (m_buffs == null)
			{
				m_buffs = new List<LevelBuffPOD>();
			}
			return m_buffs;
		}
		private set
		{
			m_buffs = value;
		}
	}

	public List<LevelBuffPOD> unsafe_buffs
	{
		get
		{
			return m_buffs;
		}
		set
		{
			m_buffs = value;
		}
	}

	public LevelPlayerPOD()
	{
	}

	public LevelPlayerPOD(long id, string name, int level, int exp, int avatar, int avatarFrame, List<LevelHeroPOD> formationHeroes, long leaderHeroId, List<LevelBuffPOD> buffs, int followerId, int customCameraCid, bool isQuickBarDisabled)
	{
		this.id = id;
		this.name = name;
		this.level = level;
		this.exp = exp;
		this.avatar = avatar;
		this.avatarFrame = avatarFrame;
		m_formationHeroes = formationHeroes;
		this.leaderHeroId = leaderHeroId;
		m_buffs = buffs;
		this.followerId = followerId;
		this.customCameraCid = customCameraCid;
		this.isQuickBarDisabled = isQuickBarDisabled;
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
		_out.Write_list_pod(m_buffs);
		_out.Write_int(followerId);
		_out.Write_int(customCameraCid);
		_out.Write_boolean(isQuickBarDisabled);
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
		if (!_in.HasRemaining())
		{
			return;
		}
		m_formationHeroes = _in.Read_list_pod(LevelHeroPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		leaderHeroId = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_buffs = _in.Read_list_pod(LevelBuffPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		followerId = _in.Read_int();
		if (_in.HasRemaining())
		{
			customCameraCid = _in.Read_int();
			if (_in.HasRemaining())
			{
				isQuickBarDisabled = _in.Read_boolean();
			}
		}
	}

	public LevelPlayerPOD Clone()
	{
		LevelPlayerPOD levelPlayerPOD = DynamicFactory();
		levelPlayerPOD.id = id;
		levelPlayerPOD.name = name;
		levelPlayerPOD.level = level;
		levelPlayerPOD.exp = exp;
		levelPlayerPOD.avatar = avatar;
		levelPlayerPOD.avatarFrame = avatarFrame;
		if (m_formationHeroes != null)
		{
			levelPlayerPOD.m_formationHeroes = m_formationHeroes.ConvertAll((LevelHeroPOD o) => o?.Clone());
		}
		levelPlayerPOD.leaderHeroId = leaderHeroId;
		if (m_buffs != null)
		{
			levelPlayerPOD.m_buffs = m_buffs.ConvertAll((LevelBuffPOD o) => o?.Clone());
		}
		levelPlayerPOD.followerId = followerId;
		levelPlayerPOD.customCameraCid = customCameraCid;
		levelPlayerPOD.isQuickBarDisabled = isQuickBarDisabled;
		return levelPlayerPOD;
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
		m_buffs = null;
		followerId = 0;
		customCameraCid = 0;
		isQuickBarDisabled = false;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LevelPlayerPOD [");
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
		stringBuilder.Append(", buffs=");
		stringBuilder.Append(ListExtensions.ToString(m_buffs));
		stringBuilder.Append(", followerId=");
		stringBuilder.Append(followerId);
		stringBuilder.Append(", customCameraCid=");
		stringBuilder.Append(customCameraCid);
		stringBuilder.Append(", isQuickBarDisabled=");
		stringBuilder.Append(isQuickBarDisabled);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
