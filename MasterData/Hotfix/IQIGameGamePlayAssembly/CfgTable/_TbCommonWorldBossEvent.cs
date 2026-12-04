using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonWorldBossEvent
{
	internal IReadOnlyList<string> _field0 { get; private set; }

	internal IReadOnlyList<string> _field1 { get; private set; }

	internal IReadOnlyList<string> _field2 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field3 { get; private set; }

	internal _TbCommonWorldBossEvent(ByteBuf _buf)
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
		string[] array3 = (string[])(_field2 = new string[num3]);
		for (int k = 0; k < num3; k++)
		{
			string text3 = _buf.ReadString();
			array3[k] = text3;
		}
		int num4 = _buf.ReadSize();
		int[][] array4 = (int[][])(_field3 = new int[num4][]);
		for (int l = 0; l < num4; l++)
		{
			int num5 = _buf.ReadSize();
			int[] array5 = new int[num5];
			int[] array6 = array5;
			for (int m = 0; m < num5; m++)
			{
				int num6 = _buf.ReadInt();
				array5[m] = num6;
			}
			array4[l] = array6;
		}
	}
}
