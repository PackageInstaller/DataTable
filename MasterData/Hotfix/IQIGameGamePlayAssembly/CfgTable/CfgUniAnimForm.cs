using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgUniAnimForm
{
	public int Id { get; private set; }

	public int Resource { get; private set; }

	public string Prefab { get; private set; }

	public string Idle { get; private set; }

	public int IsDefault { get; private set; }

	public IReadOnlyList<int> TimerCv { get; private set; }

	public int InAction { get; private set; }

	public IReadOnlyList<string> Question { get; private set; }

	public IReadOnlyList<int> QuestionAction { get; private set; }

	public IReadOnlyList<int> QuestionForm { get; private set; }

	private CfgUniAnimForm(ByteBuf _buf, _TbCommonUniAnimForm _commonData)
	{
		Id = _buf.ReadInt();
		Resource = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Prefab = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		Idle = _commonData._field1.get_Item(index2);
		IsDefault = _buf.ReadInt();
		int index3 = _buf.ReadInt() - 1;
		TimerCv = _commonData._field2.get_Item(index3);
		InAction = _buf.ReadInt();
		int index4 = _buf.ReadInt() - 1;
		Question = _commonData._field3.get_Item(index4);
		int index5 = _buf.ReadInt() - 1;
		QuestionAction = _commonData._field4.get_Item(index5);
		int index6 = _buf.ReadInt() - 1;
		QuestionForm = _commonData._field5.get_Item(index6);
	}

	internal static CfgUniAnimForm DeserializeCfgUniAnimForm(ByteBuf _buf, _TbCommonUniAnimForm _commonData)
	{
		return new CfgUniAnimForm(_buf, _commonData);
	}
}
