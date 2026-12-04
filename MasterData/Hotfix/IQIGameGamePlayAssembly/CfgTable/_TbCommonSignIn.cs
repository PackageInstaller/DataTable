using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

internal class _TbCommonSignIn
{
	internal IReadOnlyList<string> _field0 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field1 { get; private set; }

	internal IReadOnlyList<string> _field2 { get; private set; }

	internal IReadOnlyList<string> _field3 { get; private set; }

	internal IReadOnlyList<string> _field4 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<string>> _field5 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<string>> _field6 { get; private set; }

	internal _TbCommonSignIn(ByteBuf _buf)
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
		string[][] array8 = (string[][])(_field5 = new string[num8][]);
		for (int num9 = 0; num9 < num8; num9++)
		{
			int num10 = _buf.ReadSize();
			string[] array9 = new string[num10];
			string[] array10 = array9;
			for (int num11 = 0; num11 < num10; num11++)
			{
				string text5 = _buf.ReadString();
				array9[num11] = text5;
			}
			array8[num9] = array10;
		}
		int num12 = _buf.ReadSize();
		string[][] array11 = (string[][])(_field6 = new string[num12][]);
		for (int num13 = 0; num13 < num12; num13++)
		{
			int num14 = _buf.ReadSize();
			string[] array12 = new string[num14];
			string[] array13 = array12;
			for (int num15 = 0; num15 < num14; num15++)
			{
				string i18NText = TableCenter.GetI18NText(_buf.ReadInt());
				array12[num15] = i18NText;
			}
			array11[num13] = array13;
		}
	}
}
