using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonLevelItemSubmit
{
	internal IReadOnlyList<string> _field0 { get; private set; }

	internal IReadOnlyList<IReadOnlyDictionary<int, int>> _field1 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field2 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field3 { get; private set; }

	internal _TbCommonLevelItemSubmit(ByteBuf _buf)
	{
		int num = _buf.ReadSize();
		string[] array = (string[])(_field0 = new string[num]);
		for (int i = 0; i < num; i++)
		{
			string text = _buf.ReadString();
			array[i] = text;
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, int>[] array2 = (Dictionary<int, int>[])(_field1 = new Dictionary<int, int>[num2]);
		for (int j = 0; j < num2; j++)
		{
			int num3 = _buf.ReadSize();
			Dictionary<int, int> dictionary = new Dictionary<int, int>(num3 * 3 / 2);
			Dictionary<int, int> dictionary2 = dictionary;
			for (int k = 0; k < num3; k++)
			{
				int key = _buf.ReadInt();
				int value = _buf.ReadInt();
				dictionary.Add(key, value);
			}
			array2[j] = dictionary2;
		}
		int num4 = _buf.ReadSize();
		int[][] array3 = (int[][])(_field2 = new int[num4][]);
		for (int l = 0; l < num4; l++)
		{
			int num5 = _buf.ReadSize();
			int[] array4 = new int[num5];
			int[] array5 = array4;
			for (int m = 0; m < num5; m++)
			{
				int num6 = _buf.ReadInt();
				array4[m] = num6;
			}
			array3[l] = array5;
		}
		int num7 = _buf.ReadSize();
		int[][] array6 = (int[][])(_field3 = new int[num7][]);
		for (int n = 0; n < num7; n++)
		{
			int num8 = _buf.ReadSize();
			int[] array7 = new int[num8];
			int[] array8 = array7;
			for (int num9 = 0; num9 < num8; num9++)
			{
				int num10 = _buf.ReadInt();
				array7[num9] = num10;
			}
			array6[n] = array8;
		}
	}
}
