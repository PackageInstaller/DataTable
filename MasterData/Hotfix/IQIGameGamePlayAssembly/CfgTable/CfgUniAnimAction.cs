using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgUniAnimAction
{
	public int Id { get; private set; }

	public int Soul { get; private set; }

	public int Skin { get; private set; }

	public string Timeline { get; private set; }

	public IReadOnlyList<string> Action { get; private set; }

	public IReadOnlyList<string> Expression { get; private set; }

	public IReadOnlyList<int> CVId { get; private set; }

	public IReadOnlyList<int> WaitType { get; private set; }

	public IReadOnlyList<IReadOnlyList<string>> Effect { get; private set; }

	public IReadOnlyList<IReadOnlyList<string>> Dummy { get; private set; }

	public int Form { get; private set; }

	public IReadOnlyList<int> Tag { get; private set; }

	public int BgAction { get; private set; }

	public int Weight { get; private set; }

	private CfgUniAnimAction(ByteBuf _buf, _TbCommonUniAnimAction _commonData)
	{
		Id = _buf.ReadInt();
		Soul = _buf.ReadInt();
		Skin = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Timeline = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		Action = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		Expression = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		CVId = _commonData._field3.get_Item(index4);
		int index5 = _buf.ReadInt() - 1;
		WaitType = _commonData._field4.get_Item(index5);
		int index6 = _buf.ReadInt() - 1;
		Effect = _commonData._field5.get_Item(index6);
		int index7 = _buf.ReadInt() - 1;
		Dummy = _commonData._field6.get_Item(index7);
		Form = _buf.ReadInt();
		int index8 = _buf.ReadInt() - 1;
		Tag = _commonData._field7.get_Item(index8);
		BgAction = _buf.ReadInt();
		Weight = _buf.ReadInt();
	}

	internal static CfgUniAnimAction DeserializeCfgUniAnimAction(ByteBuf _buf, _TbCommonUniAnimAction _commonData)
	{
		return new CfgUniAnimAction(_buf, _commonData);
	}
}
