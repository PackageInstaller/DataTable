using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgAudio
{
	public int Id { get; private set; }

	private string Remark { get; set; }

	public int Type { get; private set; }

	public string Sheet { get; private set; }

	public string Cue { get; private set; }

	public string Selector { get; private set; }

	public string Label { get; private set; }

	public int Block { get; private set; }

	public int GameArea { get; private set; }

	private CfgAudio(ByteBuf _buf, _TbCommonAudio _commonData)
	{
		Id = _buf.ReadInt();
		Remark = _buf.ReadString();
		Type = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Sheet = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		Cue = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		Selector = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		Label = _commonData._field3.get_Item(index4);
		Block = _buf.ReadInt();
		GameArea = _buf.ReadInt();
	}

	internal static CfgAudio DeserializeCfgAudio(ByteBuf _buf, _TbCommonAudio _commonData)
	{
		return new CfgAudio(_buf, _commonData);
	}
}
