using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgSkillDesc
{
	public int Id { get; private set; }

	public int SkillId { get; private set; }

	public int Index { get; private set; }

	public int ValueType { get; private set; }

	public string Desc { get; private set; }

	private CfgSkillDesc(ByteBuf _buf, _TbCommonSkillDesc _commonData)
	{
		Id = _buf.ReadInt();
		SkillId = _buf.ReadInt();
		Index = _buf.ReadInt();
		ValueType = _buf.ReadInt();
		Desc = TableCenter.GetI18NText(_buf.ReadInt());
	}

	internal static CfgSkillDesc DeserializeCfgSkillDesc(ByteBuf _buf, _TbCommonSkillDesc _commonData)
	{
		return new CfgSkillDesc(_buf, _commonData);
	}
}
