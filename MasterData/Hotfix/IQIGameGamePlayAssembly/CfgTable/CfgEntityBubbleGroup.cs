using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgEntityBubbleGroup
{
	public int Id { get; private set; }

	private string Remark { get; set; }

	public bool IsItFaceTo { get; private set; }

	public bool IsItImmovable { get; private set; }

	public bool IsItNPCImmovable { get; private set; }

	public IReadOnlyList<int> BubbleList { get; private set; }

	public IReadOnlyList<int> EndService { get; private set; }

	public int FaceBackDuration { get; private set; }

	public bool IsSaveDelayService { get; private set; }

	private CfgEntityBubbleGroup(ByteBuf _buf, _TbCommonEntityBubbleGroup _commonData)
	{
		Id = _buf.ReadInt();
		Remark = _buf.ReadString();
		IsItFaceTo = _buf.ReadBool();
		IsItImmovable = _buf.ReadBool();
		IsItNPCImmovable = _buf.ReadBool();
		int index = _buf.ReadInt() - 1;
		BubbleList = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		EndService = _commonData._field1.get_Item(index2);
		FaceBackDuration = _buf.ReadInt();
		IsSaveDelayService = _buf.ReadBool();
	}

	internal static CfgEntityBubbleGroup DeserializeCfgEntityBubbleGroup(ByteBuf _buf, _TbCommonEntityBubbleGroup _commonData)
	{
		return new CfgEntityBubbleGroup(_buf, _commonData);
	}
}
