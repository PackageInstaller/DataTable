using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonEntityInteractType
{
	internal IReadOnlyList<string> _field0 { get; private set; }

	internal IReadOnlyList<string> _field1 { get; private set; }

	internal IReadOnlyList<IntFloatKvList> _field2 { get; private set; }

	internal _TbCommonEntityInteractType(ByteBuf _buf)
	{
		int num = _buf.ReadSize();
		string[] array = (string[])(_field0 = new string[num]);
		for (int i = 0; i < num; i++)
		{
			string text = _buf.ReadString();
			array[i] = text;
		}
		int num2 = _buf.ReadSize();
		string[] array2 = (string[])(_field1 = new string[num2]);
		for (int j = 0; j < num2; j++)
		{
			string text2 = _buf.ReadString();
			array2[j] = text2;
		}
		int num3 = _buf.ReadSize();
		IntFloatKvList[] array3 = (IntFloatKvList[])(_field2 = new IntFloatKvList[num3]);
		for (int k = 0; k < num3; k++)
		{
			IntFloatKvList intFloatKvList = new IntFloatKvList(_buf);
			array3[k] = intFloatKvList;
		}
	}
}
