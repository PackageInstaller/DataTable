using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonLottery
{
	internal IReadOnlyList<IReadOnlyList<int>> _field0 { get; private set; }

	internal IReadOnlyList<string> _field1 { get; private set; }

	internal IReadOnlyList<string> _field2 { get; private set; }

	internal IReadOnlyList<string> _field3 { get; private set; }

	internal IReadOnlyList<string> _field4 { get; private set; }

	internal IReadOnlyList<string> _field5 { get; private set; }

	internal _TbCommonLottery(ByteBuf _buf)
	{
		int num = _buf.ReadSize();
		int[][] array = (int[][])(_field0 = new int[num][]);
		for (int i = 0; i < num; i++)
		{
			int num2 = _buf.ReadSize();
			int[] array2 = new int[num2];
			int[] array3 = array2;
			for (int j = 0; j < num2; j++)
			{
				int num3 = _buf.ReadInt();
				array2[j] = num3;
			}
			array[i] = array3;
		}
		int num4 = _buf.ReadSize();
		string[] array4 = (string[])(_field1 = new string[num4]);
		for (int k = 0; k < num4; k++)
		{
			string text = _buf.ReadString();
			array4[k] = text;
		}
		int num5 = _buf.ReadSize();
		string[] array5 = (string[])(_field2 = new string[num5]);
		for (int l = 0; l < num5; l++)
		{
			string text2 = _buf.ReadString();
			array5[l] = text2;
		}
		int num6 = _buf.ReadSize();
		string[] array6 = (string[])(_field3 = new string[num6]);
		for (int m = 0; m < num6; m++)
		{
			string text3 = _buf.ReadString();
			array6[m] = text3;
		}
		int num7 = _buf.ReadSize();
		string[] array7 = (string[])(_field4 = new string[num7]);
		for (int n = 0; n < num7; n++)
		{
			string text4 = _buf.ReadString();
			array7[n] = text4;
		}
		int num8 = _buf.ReadSize();
		string[] array8 = (string[])(_field5 = new string[num8]);
		for (int num9 = 0; num9 < num8; num9++)
		{
			string text5 = _buf.ReadString();
			array8[num9] = text5;
		}
	}
}
