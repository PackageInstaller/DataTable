using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonGuide
{
	internal IReadOnlyList<string> _field0 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field1 { get; private set; }

	internal IReadOnlyList<string> _field2 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field3 { get; private set; }

	internal IReadOnlyList<string> _field4 { get; private set; }

	internal _TbCommonGuide(ByteBuf _buf)
	{
		int num = _buf.ReadSize();
		string[] array = (string[])(_field0 = new string[num]);
		for (int i = 0; i < num; i++)
		{
			string text = _buf.ReadString();
			array[i] = text;
		}
		int num2 = _buf.ReadSize();
		int[][] array2 = (int[][])(_field1 = new int[num2][]);
		for (int j = 0; j < num2; j++)
		{
			int num3 = _buf.ReadSize();
			int[] array3 = new int[num3];
			int[] array4 = array3;
			for (int k = 0; k < num3; k++)
			{
				int num4 = _buf.ReadInt();
				array3[k] = num4;
			}
			array2[j] = array4;
		}
		int num5 = _buf.ReadSize();
		string[] array5 = (string[])(_field2 = new string[num5]);
		for (int l = 0; l < num5; l++)
		{
			string text2 = _buf.ReadString();
			array5[l] = text2;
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
		string[] array9 = (string[])(_field4 = new string[num9]);
		for (int num10 = 0; num10 < num9; num10++)
		{
			string text3 = _buf.ReadString();
			array9[num10] = text3;
		}
	}
}
