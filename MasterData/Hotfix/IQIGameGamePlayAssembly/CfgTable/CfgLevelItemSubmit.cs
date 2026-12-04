using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgLevelItemSubmit
{
	public int Id { get; private set; }

	private string Remark { get; set; }

	public string CustomizedDes { get; private set; }

	public ItemSubmitType Type { get; private set; }

	public IReadOnlyDictionary<int, int> AllowItem { get; private set; }

	public IReadOnlyList<int> JudgeID { get; private set; }

	public IReadOnlyList<int> FailServices { get; private set; }

	public bool IsSuccessCostItem { get; private set; }

	public bool IsFailCostItem { get; private set; }

	private CfgLevelItemSubmit(ByteBuf _buf, _TbCommonLevelItemSubmit _commonData)
	{
		Id = _buf.ReadInt();
		Remark = _buf.ReadString();
		int index = _buf.ReadInt() - 1;
		CustomizedDes = _commonData._field0.get_Item(index);
		Type = (ItemSubmitType)_buf.ReadInt();
		int index2 = _buf.ReadInt() - 1;
		AllowItem = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		JudgeID = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		FailServices = _commonData._field3.get_Item(index4);
		IsSuccessCostItem = _buf.ReadBool();
		IsFailCostItem = _buf.ReadBool();
	}

	internal static CfgLevelItemSubmit DeserializeCfgLevelItemSubmit(ByteBuf _buf, _TbCommonLevelItemSubmit _commonData)
	{
		return new CfgLevelItemSubmit(_buf, _commonData);
	}
}
