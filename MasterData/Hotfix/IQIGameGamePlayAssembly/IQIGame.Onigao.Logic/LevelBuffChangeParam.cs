using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public struct LevelBuffChangeParam(LevelBuffHostType hostType, BaseLevelFunctionHost host, LevelBuffOperationType opType, LevelNormalBuff changedBuff, int removeBuffCid)
{
	public LevelBuffHostType hostType = hostType;

	public BaseLevelFunctionHost host = host;

	public LevelBuffOperationType opType = opType;

	public LevelNormalBuff changedBuff = changedBuff;

	public int removeBuffCid = removeBuffCid;

	public LevelBuffChangePOD GeneratePODWithoutHostId()
	{
		return new LevelBuffChangePOD
		{
			hostType = (int)hostType,
			opType = (int)opType,
			addOrChangePOD = (changedBuff?.GeneratePOD() as LevelBuffPOD),
			removeCid = removeBuffCid
		};
	}
}
