using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonDropLibControl
{
	internal IReadOnlyList<string> _field0 { get; private set; }

	internal IReadOnlyList<string> _field1 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field2 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field3 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field4 { get; private set; }

	internal _TbCommonDropLibControl(ByteBuf _buf)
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
		int[][] array3 = (int[][])(_field2 = new int[num3][]);
		for (int k = 0; k < num3; k++)
		{
			int num4 = _buf.ReadSize();
			int[] array4 = new int[num4];
			int[] array5 = array4;
			for (int l = 0; l < num4; l++)
			{
				int num5 = _buf.ReadInt();
				array4[l] = num5;
			}
			array3[k] = array5;
		}
		int num6 = _buf.ReadSize();
		int[][] array6 = (int[][])(_field3 = new int[num6][]);
		for (int m = 0; m < num6; m++)
		{
			int num7 = _buf.ReadSize();
			int[] array7 = new int[num7];
			int[] array8 = array7;
			for (int n = 0; n < num7; n++)
			{
				int num8 = _buf.ReadInt();
				array7[n] = num8;
			}
			array6[m] = array8;
		}
		int num9 = _buf.ReadSize();
		int[][] array9 = (int[][])(_field4 = new int[num9][]);
		for (int num10 = 0; num10 < num9; num10++)
		{
			int num11 = _buf.ReadSize();
			int[] array10 = new int[num11];
			int[] array11 = array10;
			for (int num12 = 0; num12 < num11; num12++)
			{
				int num13 = _buf.ReadInt();
				array10[num12] = num13;
			}
			array9[num10] = array11;
		}
	}
}
