using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class GameEnterLevelPOD : IPOD
{
	public static readonly Func<GameEnterLevelPOD> FACTORY = () => new GameEnterLevelPOD();

	public static Func<GameEnterLevelPOD> DynamicFactory = FACTORY;

	public int levelCid;

	public long levelId;

	public int regionCid;

	public int portalId;

	public Vector3POD pos;

	public GameEnterLevelPOD()
	{
	}

	public GameEnterLevelPOD(int levelCid, long levelId, int regionCid, int portalId, Vector3POD pos)
	{
		this.levelCid = levelCid;
		this.levelId = levelId;
		this.regionCid = regionCid;
		this.portalId = portalId;
		this.pos = pos;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(levelCid);
		_out.Write_long(levelId);
		_out.Write_int(regionCid);
		_out.Write_int(portalId);
		_out.Write_pod(pos);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		levelCid = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		levelId = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		regionCid = _in.Read_int();
		if (_in.HasRemaining())
		{
			portalId = _in.Read_int();
			if (_in.HasRemaining())
			{
				pos = _in.Read_pod(Vector3POD.DynamicFactory);
			}
		}
	}

	public GameEnterLevelPOD Clone()
	{
		GameEnterLevelPOD gameEnterLevelPOD = DynamicFactory();
		gameEnterLevelPOD.levelCid = levelCid;
		gameEnterLevelPOD.levelId = levelId;
		gameEnterLevelPOD.regionCid = regionCid;
		gameEnterLevelPOD.portalId = portalId;
		if (pos != null)
		{
			gameEnterLevelPOD.pos = pos.Clone();
		}
		return gameEnterLevelPOD;
	}

	public void Clear()
	{
		levelCid = 0;
		levelId = 0L;
		regionCid = 0;
		portalId = 0;
		pos = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("GameEnterLevelPOD [");
		stringBuilder.Append("levelCid=");
		stringBuilder.Append(levelCid);
		stringBuilder.Append(", levelId=");
		stringBuilder.Append(levelId);
		stringBuilder.Append(", regionCid=");
		stringBuilder.Append(regionCid);
		stringBuilder.Append(", portalId=");
		stringBuilder.Append(portalId);
		stringBuilder.Append(", pos=");
		stringBuilder.Append(pos);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
