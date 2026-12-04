using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgSoulFavor
{
	public int Id { get; private set; }

	public int FavorValue { get; private set; }

	public int LoveUIStyle { get; private set; }

	public string LoveStage { get; private set; }

	public string FullRankTip { get; private set; }

	private CfgSoulFavor(ByteBuf _buf, _TbCommonSoulFavor _commonData)
	{
		Id = _buf.ReadInt();
		FavorValue = _buf.ReadInt();
		LoveUIStyle = _buf.ReadInt();
		LoveStage = TableCenter.GetI18NText(_buf.ReadInt());
		FullRankTip = TableCenter.GetI18NText(_buf.ReadInt());
	}

	internal static CfgSoulFavor DeserializeCfgSoulFavor(ByteBuf _buf, _TbCommonSoulFavor _commonData)
	{
		return new CfgSoulFavor(_buf, _commonData);
	}
}
