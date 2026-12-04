using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgSkillTag
{
	public int Id { get; private set; }

	public string Desc { get; private set; }

	private CfgSkillTag(ByteBuf _buf, _TbCommonSkillTag _commonData)
	{
		Id = _buf.ReadInt();
		Desc = TableCenter.GetI18NText(_buf.ReadInt());
	}

	internal static CfgSkillTag DeserializeCfgSkillTag(ByteBuf _buf, _TbCommonSkillTag _commonData)
	{
		return new CfgSkillTag(_buf, _commonData);
	}
}
