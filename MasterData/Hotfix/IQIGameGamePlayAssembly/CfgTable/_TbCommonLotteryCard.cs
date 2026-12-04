using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonLotteryCard
{
	internal IReadOnlyList<string> _field0 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<string>> _field1 { get; private set; }

	internal _TbCommonLotteryCard(ByteBuf _buf)
	{
		int num = _buf.ReadSize();
		string[] array = (string[])(_field0 = new string[num]);
		for (int i = 0; i < num; i++)
		{
			string text = _buf.ReadString();
			array[i] = text;
		}
		int num2 = _buf.ReadSize();
		string[][] array2 = (string[][])(_field1 = new string[num2][]);
		for (int j = 0; j < num2; j++)
		{
			int num3 = _buf.ReadSize();
			string[] array3 = new string[num3];
			string[] array4 = array3;
			for (int k = 0; k < num3; k++)
			{
				string text2 = _buf.ReadString();
				array3[k] = text2;
			}
			array2[j] = array4;
		}
	}
}
