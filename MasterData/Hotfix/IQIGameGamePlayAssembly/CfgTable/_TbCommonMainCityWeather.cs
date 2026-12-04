using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonMainCityWeather
{
	internal IReadOnlyList<string> _field0 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field1 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<IReadOnlyList<int>>> _field2 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field3 { get; private set; }

	internal _TbCommonMainCityWeather(ByteBuf _buf)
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
		int[][][] array5 = (int[][][])(_field2 = new int[num5][][]);
		for (int l = 0; l < num5; l++)
		{
			int num6 = _buf.ReadSize();
			int[][] array6 = new int[num6][];
			int[][] array7 = array6;
			for (int m = 0; m < num6; m++)
			{
				int num7 = _buf.ReadSize();
				int[] array8 = new int[num7];
				int[] array9 = array8;
				for (int n = 0; n < num7; n++)
				{
					int num8 = _buf.ReadInt();
					array8[n] = num8;
				}
				array6[m] = array9;
			}
			array5[l] = array7;
		}
		int num9 = _buf.ReadSize();
		int[][] array10 = (int[][])(_field3 = new int[num9][]);
		for (int num10 = 0; num10 < num9; num10++)
		{
			int num11 = _buf.ReadSize();
			int[] array11 = new int[num11];
			int[] array12 = array11;
			for (int num12 = 0; num12 < num11; num12++)
			{
				int num13 = _buf.ReadInt();
				array11[num12] = num13;
			}
			array10[num10] = array12;
		}
	}
}
