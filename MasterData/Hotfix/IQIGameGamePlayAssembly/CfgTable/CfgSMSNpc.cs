using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgSMSNpc
{
	private string _HeadImage_fullPath;

	public int Id { get; private set; }

	public int Type { get; private set; }

	public int SoulId { get; private set; }

	public int NpcCondition { get; private set; }

	public string HeadImage { get; private set; }

	public string HeadImage_fullPath => _HeadImage_fullPath ?? (_HeadImage_fullPath = "Res/05_Images/Sprite/Icon_LittleStoryHeroHead/" + HeadImage);

	private CfgSMSNpc(ByteBuf _buf, _TbCommonSMSNpc _commonData)
	{
		Id = _buf.ReadInt();
		Type = _buf.ReadInt();
		SoulId = _buf.ReadInt();
		NpcCondition = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		HeadImage = _commonData._field0.get_Item(index);
	}

	internal static CfgSMSNpc DeserializeCfgSMSNpc(ByteBuf _buf, _TbCommonSMSNpc _commonData)
	{
		return new CfgSMSNpc(_buf, _commonData);
	}
}
