using System;
using System.Text;
using IQIGame.Onigao.Framework;
using NetProtocol.Enum;

namespace NetProtocol.POD;

public class LevelEntityPOD : IPOD
{
	public static readonly Func<LevelEntityPOD> FACTORY = () => new LevelEntityPOD();

	public static Func<LevelEntityPOD> DynamicFactory = FACTORY;

	public int id;

	public LevelEntityType type;

	public bool isActive;

	public int x;

	public int y;

	public int z;

	public int dirEuler;

	public bool IsRemoved;

	public LevelNormalEntityPOD normal;

	public LevelHeroEntityPOD hero;

	public LevelEntityPOD()
	{
	}

	public LevelEntityPOD(int id, LevelEntityType type, bool isActive, int x, int y, int z, int dirEuler, bool IsRemoved, LevelNormalEntityPOD normal, LevelHeroEntityPOD hero)
	{
		this.id = id;
		this.type = type;
		this.isActive = isActive;
		this.x = x;
		this.y = y;
		this.z = z;
		this.dirEuler = dirEuler;
		this.IsRemoved = IsRemoved;
		this.normal = normal;
		this.hero = hero;
	}

	public void Serial(SOutputStream _out)
	{
		if (id != 0)
		{
			_out.WriteByte(1);
			_out.Write_int(id);
		}
		if (type != 0)
		{
			_out.WriteByte(2);
			_out.Write_byte((sbyte)type);
		}
		if (isActive)
		{
			_out.WriteByte(3);
			_out.Write_boolean(isActive);
		}
		if (x != 0)
		{
			_out.WriteByte(4);
			_out.Write_int(x);
		}
		if (y != 0)
		{
			_out.WriteByte(5);
			_out.Write_int(y);
		}
		if (z != 0)
		{
			_out.WriteByte(6);
			_out.Write_int(z);
		}
		if (dirEuler != 0)
		{
			_out.WriteByte(7);
			_out.Write_int(dirEuler);
		}
		if (IsRemoved)
		{
			_out.WriteByte(8);
			_out.Write_boolean(IsRemoved);
		}
		if (normal != null)
		{
			_out.WriteByte(9);
			_out.Write_pod(normal);
		}
		if (hero != null)
		{
			_out.WriteByte(10);
			_out.Write_pod(hero);
		}
	}

	public void UnSerial(SInputStream _in)
	{
		while (_in.HasRemaining())
		{
			switch ((int)_in.ReadByte())
			{
			case 1:
				id = _in.Read_int();
				break;
			case 2:
				type = (LevelEntityType)_in.Read_byte();
				break;
			case 3:
				isActive = _in.Read_boolean();
				break;
			case 4:
				x = _in.Read_int();
				break;
			case 5:
				y = _in.Read_int();
				break;
			case 6:
				z = _in.Read_int();
				break;
			case 7:
				dirEuler = _in.Read_int();
				break;
			case 8:
				IsRemoved = _in.Read_boolean();
				break;
			case 9:
				normal = _in.Read_pod(LevelNormalEntityPOD.DynamicFactory);
				break;
			case 10:
				hero = _in.Read_pod(LevelHeroEntityPOD.DynamicFactory);
				break;
			default:
				_in.SkipBinary();
				break;
			}
		}
	}

	public LevelEntityPOD Clone()
	{
		LevelEntityPOD levelEntityPOD = DynamicFactory();
		levelEntityPOD.id = id;
		levelEntityPOD.type = type;
		levelEntityPOD.isActive = isActive;
		levelEntityPOD.x = x;
		levelEntityPOD.y = y;
		levelEntityPOD.z = z;
		levelEntityPOD.dirEuler = dirEuler;
		levelEntityPOD.IsRemoved = IsRemoved;
		if (normal != null)
		{
			levelEntityPOD.normal = normal.Clone();
		}
		if (hero != null)
		{
			levelEntityPOD.hero = hero.Clone();
		}
		return levelEntityPOD;
	}

	public void Clear()
	{
		id = 0;
		type = (LevelEntityType)0;
		isActive = false;
		x = 0;
		y = 0;
		z = 0;
		dirEuler = 0;
		IsRemoved = false;
		normal = null;
		hero = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LevelEntityPOD [");
		stringBuilder.Append("id=");
		stringBuilder.Append(id);
		stringBuilder.Append(", type=");
		stringBuilder.Append(type);
		stringBuilder.Append(", isActive=");
		stringBuilder.Append(isActive);
		stringBuilder.Append(", x=");
		stringBuilder.Append(x);
		stringBuilder.Append(", y=");
		stringBuilder.Append(y);
		stringBuilder.Append(", z=");
		stringBuilder.Append(z);
		stringBuilder.Append(", dirEuler=");
		stringBuilder.Append(dirEuler);
		stringBuilder.Append(", IsRemoved=");
		stringBuilder.Append(IsRemoved);
		stringBuilder.Append(", normal=");
		stringBuilder.Append(normal);
		stringBuilder.Append(", hero=");
		stringBuilder.Append(hero);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
