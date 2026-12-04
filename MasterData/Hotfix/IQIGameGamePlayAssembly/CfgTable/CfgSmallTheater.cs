using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgSmallTheater
{
	public int Id { get; private set; }

	private string Remark { get; set; }

	public int StartDialog { get; private set; }

	public bool IsRepeat { get; private set; }

	public SmallTheatreTriggerType TriggerType { get; private set; }

	public int TriggerParam { get; private set; }

	public int Condition { get; private set; }

	public int Probability { get; private set; }

	public bool Disabled { get; private set; }

	private CfgSmallTheater(ByteBuf _buf, _TbCommonSmallTheater _commonData)
	{
		Id = _buf.ReadInt();
		Remark = _buf.ReadString();
		StartDialog = _buf.ReadInt();
		IsRepeat = _buf.ReadBool();
		TriggerType = (SmallTheatreTriggerType)_buf.ReadInt();
		TriggerParam = _buf.ReadInt();
		Condition = _buf.ReadInt();
		Probability = _buf.ReadInt();
		Disabled = _buf.ReadBool();
	}

	internal static CfgSmallTheater DeserializeCfgSmallTheater(ByteBuf _buf, _TbCommonSmallTheater _commonData)
	{
		return new CfgSmallTheater(_buf, _commonData);
	}
}
