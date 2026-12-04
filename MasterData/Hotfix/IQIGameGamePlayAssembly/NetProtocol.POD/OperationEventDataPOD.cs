using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class OperationEventDataPOD : IPOD
{
	public static readonly Func<OperationEventDataPOD> FACTORY = () => new OperationEventDataPOD();

	public static Func<OperationEventDataPOD> DynamicFactory = FACTORY;

	public int eventCfgId;

	public int dataCfgId;

	public VoteDataPOD voteDataPOD;

	public GachaPoolDataPOD gachaPoolData;

	public WorldBossDataPOD worldBossData;

	public OperationEventDataPOD()
	{
	}

	public OperationEventDataPOD(int eventCfgId, int dataCfgId, VoteDataPOD voteDataPOD, GachaPoolDataPOD gachaPoolData, WorldBossDataPOD worldBossData)
	{
		this.eventCfgId = eventCfgId;
		this.dataCfgId = dataCfgId;
		this.voteDataPOD = voteDataPOD;
		this.gachaPoolData = gachaPoolData;
		this.worldBossData = worldBossData;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(eventCfgId);
		_out.Write_int(dataCfgId);
		_out.Write_pod(voteDataPOD);
		_out.Write_pod(gachaPoolData);
		_out.Write_pod(worldBossData);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		eventCfgId = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		dataCfgId = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		voteDataPOD = _in.Read_pod(VoteDataPOD.DynamicFactory);
		if (_in.HasRemaining())
		{
			gachaPoolData = _in.Read_pod(GachaPoolDataPOD.DynamicFactory);
			if (_in.HasRemaining())
			{
				worldBossData = _in.Read_pod(WorldBossDataPOD.DynamicFactory);
			}
		}
	}

	public OperationEventDataPOD Clone()
	{
		OperationEventDataPOD operationEventDataPOD = DynamicFactory();
		operationEventDataPOD.eventCfgId = eventCfgId;
		operationEventDataPOD.dataCfgId = dataCfgId;
		if (voteDataPOD != null)
		{
			operationEventDataPOD.voteDataPOD = voteDataPOD.Clone();
		}
		if (gachaPoolData != null)
		{
			operationEventDataPOD.gachaPoolData = gachaPoolData.Clone();
		}
		if (worldBossData != null)
		{
			operationEventDataPOD.worldBossData = worldBossData.Clone();
		}
		return operationEventDataPOD;
	}

	public void Clear()
	{
		eventCfgId = 0;
		dataCfgId = 0;
		voteDataPOD = null;
		gachaPoolData = null;
		worldBossData = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("OperationEventDataPOD [");
		stringBuilder.Append("eventCfgId=");
		stringBuilder.Append(eventCfgId);
		stringBuilder.Append(", dataCfgId=");
		stringBuilder.Append(dataCfgId);
		stringBuilder.Append(", voteDataPOD=");
		stringBuilder.Append(voteDataPOD);
		stringBuilder.Append(", gachaPoolData=");
		stringBuilder.Append(gachaPoolData);
		stringBuilder.Append(", worldBossData=");
		stringBuilder.Append(worldBossData);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
