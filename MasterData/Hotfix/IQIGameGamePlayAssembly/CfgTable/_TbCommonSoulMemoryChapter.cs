using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonSoulMemoryChapter
{
	internal IReadOnlyList<IReadOnlyList<int>> _field0 { get; private set; }

	internal IReadOnlyList<string> _field1 { get; private set; }

	internal IReadOnlyList<string> _field2 { get; private set; }

	internal IReadOnlyList<string> _field3 { get; private set; }

	internal IReadOnlyList<string> _field4 { get; private set; }

	internal IReadOnlyList<string> _field5 { get; private set; }

	internal IReadOnlyList<string> _field6 { get; private set; }

	internal IReadOnlyList<string> _field7 { get; private set; }

	internal IReadOnlyList<string> _field8 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<string>> _field9 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<IReadOnlyList<int>>> _field10 { get; private set; }

	internal IReadOnlyList<string> _field11 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field12 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field13 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field14 { get; private set; }

	internal _TbCommonSoulMemoryChapter(ByteBuf _buf)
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
		int num10 = _buf.ReadSize();
		string[] array9 = (string[])(_field6 = new string[num10]);
		for (int num11 = 0; num11 < num10; num11++)
		{
			string text6 = _buf.ReadString();
			array9[num11] = text6;
		}
		int num12 = _buf.ReadSize();
		string[] array10 = (string[])(_field7 = new string[num12]);
		for (int num13 = 0; num13 < num12; num13++)
		{
			string text7 = _buf.ReadString();
			array10[num13] = text7;
		}
		int num14 = _buf.ReadSize();
		string[] array11 = (string[])(_field8 = new string[num14]);
		for (int num15 = 0; num15 < num14; num15++)
		{
			string text8 = _buf.ReadString();
			array11[num15] = text8;
		}
		int num16 = _buf.ReadSize();
		string[][] array12 = (string[][])(_field9 = new string[num16][]);
		for (int num17 = 0; num17 < num16; num17++)
		{
			int num18 = _buf.ReadSize();
			string[] array13 = new string[num18];
			string[] array14 = array13;
			for (int num19 = 0; num19 < num18; num19++)
			{
				string text9 = _buf.ReadString();
				array13[num19] = text9;
			}
			array12[num17] = array14;
		}
		int num20 = _buf.ReadSize();
		int[][][] array15 = (int[][][])(_field10 = new int[num20][][]);
		for (int num21 = 0; num21 < num20; num21++)
		{
			int num22 = _buf.ReadSize();
			int[][] array16 = new int[num22][];
			int[][] array17 = array16;
			for (int num23 = 0; num23 < num22; num23++)
			{
				int num24 = _buf.ReadSize();
				int[] array18 = new int[num24];
				int[] array19 = array18;
				for (int num25 = 0; num25 < num24; num25++)
				{
					int num26 = _buf.ReadInt();
					array18[num25] = num26;
				}
				array16[num23] = array19;
			}
			array15[num21] = array17;
		}
		int num27 = _buf.ReadSize();
		string[] array20 = (string[])(_field11 = new string[num27]);
		for (int num28 = 0; num28 < num27; num28++)
		{
			string text10 = _buf.ReadString();
			array20[num28] = text10;
		}
		int num29 = _buf.ReadSize();
		int[][] array21 = (int[][])(_field12 = new int[num29][]);
		for (int num30 = 0; num30 < num29; num30++)
		{
			int num31 = _buf.ReadSize();
			int[] array22 = new int[num31];
			int[] array23 = array22;
			for (int num32 = 0; num32 < num31; num32++)
			{
				int num33 = _buf.ReadInt();
				array22[num32] = num33;
			}
			array21[num30] = array23;
		}
		int num34 = _buf.ReadSize();
		int[][] array24 = (int[][])(_field13 = new int[num34][]);
		for (int num35 = 0; num35 < num34; num35++)
		{
			int num36 = _buf.ReadSize();
			int[] array25 = new int[num36];
			int[] array26 = array25;
			for (int num37 = 0; num37 < num36; num37++)
			{
				int num38 = _buf.ReadInt();
				array25[num37] = num38;
			}
			array24[num35] = array26;
		}
		int num39 = _buf.ReadSize();
		int[][] array27 = (int[][])(_field14 = new int[num39][]);
		for (int num40 = 0; num40 < num39; num40++)
		{
			int num41 = _buf.ReadSize();
			int[] array28 = new int[num41];
			int[] array29 = array28;
			for (int num42 = 0; num42 < num41; num42++)
			{
				int num43 = _buf.ReadInt();
				array28[num42] = num43;
			}
			array27[num40] = array29;
		}
	}
}
