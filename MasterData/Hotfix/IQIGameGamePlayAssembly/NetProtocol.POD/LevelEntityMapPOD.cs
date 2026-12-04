using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class LevelEntityMapPOD : IPOD
{
	public static readonly Func<LevelEntityMapPOD> FACTORY = () => new LevelEntityMapPOD();

	public static Func<LevelEntityMapPOD> DynamicFactory = FACTORY;

	public int id;

	public int mcid;

	public int mapUIEntityCid;

	public int x;

	public int y;

	public int z;

	public int dir;

	public bool isObstacleActive;

	public bool isCheckPoint;

	public bool isCheckPointActive;

	private List<int> m_quests;

	public List<int> quests
	{
		get
		{
			if (m_quests == null)
			{
				m_quests = new List<int>();
			}
			return m_quests;
		}
		private set
		{
			m_quests = value;
		}
	}

	public List<int> unsafe_quests
	{
		get
		{
			return m_quests;
		}
		set
		{
			m_quests = value;
		}
	}

	public LevelEntityMapPOD()
	{
	}

	public LevelEntityMapPOD(int id, int mcid, int mapUIEntityCid, int x, int y, int z, int dir, bool isObstacleActive, bool isCheckPoint, bool isCheckPointActive, List<int> quests)
	{
		this.id = id;
		this.mcid = mcid;
		this.mapUIEntityCid = mapUIEntityCid;
		this.x = x;
		this.y = y;
		this.z = z;
		this.dir = dir;
		this.isObstacleActive = isObstacleActive;
		this.isCheckPoint = isCheckPoint;
		this.isCheckPointActive = isCheckPointActive;
		m_quests = quests;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(id);
		_out.Write_int(mcid);
		_out.Write_int(mapUIEntityCid);
		_out.Write_int(x);
		_out.Write_int(y);
		_out.Write_int(z);
		_out.Write_int(dir);
		_out.Write_boolean(isObstacleActive);
		_out.Write_boolean(isCheckPoint);
		_out.Write_boolean(isCheckPointActive);
		_out.Write_list_int(m_quests);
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
		mcid = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		mapUIEntityCid = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		x = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		y = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		z = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		dir = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		isObstacleActive = _in.Read_boolean();
		if (!_in.HasRemaining())
		{
			return;
		}
		isCheckPoint = _in.Read_boolean();
		if (_in.HasRemaining())
		{
			isCheckPointActive = _in.Read_boolean();
			if (_in.HasRemaining())
			{
				m_quests = _in.Read_list_int();
			}
		}
	}

	public LevelEntityMapPOD Clone()
	{
		LevelEntityMapPOD levelEntityMapPOD = DynamicFactory();
		levelEntityMapPOD.id = id;
		levelEntityMapPOD.mcid = mcid;
		levelEntityMapPOD.mapUIEntityCid = mapUIEntityCid;
		levelEntityMapPOD.x = x;
		levelEntityMapPOD.y = y;
		levelEntityMapPOD.z = z;
		levelEntityMapPOD.dir = dir;
		levelEntityMapPOD.isObstacleActive = isObstacleActive;
		levelEntityMapPOD.isCheckPoint = isCheckPoint;
		levelEntityMapPOD.isCheckPointActive = isCheckPointActive;
		if (m_quests != null)
		{
			levelEntityMapPOD.m_quests = new List<int>(m_quests);
		}
		return levelEntityMapPOD;
	}

	public void Clear()
	{
		id = 0;
		mcid = 0;
		mapUIEntityCid = 0;
		x = 0;
		y = 0;
		z = 0;
		dir = 0;
		isObstacleActive = false;
		isCheckPoint = false;
		isCheckPointActive = false;
		m_quests = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LevelEntityMapPOD [");
		stringBuilder.Append("id=");
		stringBuilder.Append(id);
		stringBuilder.Append(", mcid=");
		stringBuilder.Append(mcid);
		stringBuilder.Append(", mapUIEntityCid=");
		stringBuilder.Append(mapUIEntityCid);
		stringBuilder.Append(", x=");
		stringBuilder.Append(x);
		stringBuilder.Append(", y=");
		stringBuilder.Append(y);
		stringBuilder.Append(", z=");
		stringBuilder.Append(z);
		stringBuilder.Append(", dir=");
		stringBuilder.Append(dir);
		stringBuilder.Append(", isObstacleActive=");
		stringBuilder.Append(isObstacleActive);
		stringBuilder.Append(", isCheckPoint=");
		stringBuilder.Append(isCheckPoint);
		stringBuilder.Append(", isCheckPointActive=");
		stringBuilder.Append(isCheckPointActive);
		stringBuilder.Append(", quests=");
		stringBuilder.Append(ListExtensions.ToString(m_quests));
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
