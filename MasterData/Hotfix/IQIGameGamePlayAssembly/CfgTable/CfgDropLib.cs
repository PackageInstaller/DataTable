using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgDropLib
{
	public int Id { get; private set; }

	private string Remark { get; set; }

	public IReadOnlyList<int> GiftItemIds { get; private set; }

	public IReadOnlyList<int> GiftItemCount { get; private set; }

	public bool Repeat { get; private set; }

	public int LoopCount { get; private set; }

	public IReadOnlyList<int> RandomIds { get; private set; }

	public IReadOnlyList<int> RandomType { get; private set; }

	public IReadOnlyList<int> RandomCount { get; private set; }

	public IReadOnlyList<int> Weights { get; private set; }

	public IReadOnlyList<float> Rates { get; private set; }

	public int GameArea { get; private set; }

	private CfgDropLib(ByteBuf _buf, _TbCommonDropLib _commonData)
	{
		Id = _buf.ReadInt();
		Remark = _buf.ReadString();
		int index = _buf.ReadInt() - 1;
		GiftItemIds = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		GiftItemCount = _commonData._field1.get_Item(index2);
		Repeat = _buf.ReadBool();
		LoopCount = _buf.ReadInt();
		int index3 = _buf.ReadInt() - 1;
		RandomIds = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		RandomType = _commonData._field3.get_Item(index4);
		int index5 = _buf.ReadInt() - 1;
		RandomCount = _commonData._field4.get_Item(index5);
		int index6 = _buf.ReadInt() - 1;
		Weights = _commonData._field5.get_Item(index6);
		int index7 = _buf.ReadInt() - 1;
		Rates = _commonData._field6.get_Item(index7);
		GameArea = _buf.ReadInt();
	}

	internal static CfgDropLib DeserializeCfgDropLib(ByteBuf _buf, _TbCommonDropLib _commonData)
	{
		return new CfgDropLib(_buf, _commonData);
	}
}
