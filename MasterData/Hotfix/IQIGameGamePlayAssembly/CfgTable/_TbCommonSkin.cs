using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonSkin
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

	internal IReadOnlyList<string> _field9 { get; private set; }

	internal IReadOnlyList<string> _field10 { get; private set; }

	internal IReadOnlyList<string> _field11 { get; private set; }

	internal IReadOnlyList<string> _field12 { get; private set; }

	internal IReadOnlyList<string> _field13 { get; private set; }

	internal IReadOnlyList<string> _field14 { get; private set; }

	internal IReadOnlyList<string> _field15 { get; private set; }

	internal IReadOnlyList<string> _field16 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<string>> _field17 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<string>> _field18 { get; private set; }

	internal IReadOnlyList<string> _field19 { get; private set; }

	internal IReadOnlyList<string> _field20 { get; private set; }

	internal IReadOnlyList<string> _field21 { get; private set; }

	internal IReadOnlyList<string> _field22 { get; private set; }

	internal IReadOnlyList<string> _field23 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field24 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field25 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field26 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field27 { get; private set; }

	internal _TbCommonSkin(ByteBuf _buf)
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
		string[] array12 = (string[])(_field9 = new string[num16]);
		for (int num17 = 0; num17 < num16; num17++)
		{
			string text9 = _buf.ReadString();
			array12[num17] = text9;
		}
		int num18 = _buf.ReadSize();
		string[] array13 = (string[])(_field10 = new string[num18]);
		for (int num19 = 0; num19 < num18; num19++)
		{
			string text10 = _buf.ReadString();
			array13[num19] = text10;
		}
		int num20 = _buf.ReadSize();
		string[] array14 = (string[])(_field11 = new string[num20]);
		for (int num21 = 0; num21 < num20; num21++)
		{
			string text11 = _buf.ReadString();
			array14[num21] = text11;
		}
		int num22 = _buf.ReadSize();
		string[] array15 = (string[])(_field12 = new string[num22]);
		for (int num23 = 0; num23 < num22; num23++)
		{
			string text12 = _buf.ReadString();
			array15[num23] = text12;
		}
		int num24 = _buf.ReadSize();
		string[] array16 = (string[])(_field13 = new string[num24]);
		for (int num25 = 0; num25 < num24; num25++)
		{
			string text13 = _buf.ReadString();
			array16[num25] = text13;
		}
		int num26 = _buf.ReadSize();
		string[] array17 = (string[])(_field14 = new string[num26]);
		for (int num27 = 0; num27 < num26; num27++)
		{
			string text14 = _buf.ReadString();
			array17[num27] = text14;
		}
		int num28 = _buf.ReadSize();
		string[] array18 = (string[])(_field15 = new string[num28]);
		for (int num29 = 0; num29 < num28; num29++)
		{
			string text15 = _buf.ReadString();
			array18[num29] = text15;
		}
		int num30 = _buf.ReadSize();
		string[] array19 = (string[])(_field16 = new string[num30]);
		for (int num31 = 0; num31 < num30; num31++)
		{
			string text16 = _buf.ReadString();
			array19[num31] = text16;
		}
		int num32 = _buf.ReadSize();
		string[][] array20 = (string[][])(_field17 = new string[num32][]);
		for (int num33 = 0; num33 < num32; num33++)
		{
			int num34 = _buf.ReadSize();
			string[] array21 = new string[num34];
			string[] array22 = array21;
			for (int num35 = 0; num35 < num34; num35++)
			{
				string text17 = _buf.ReadString();
				array21[num35] = text17;
			}
			array20[num33] = array22;
		}
		int num36 = _buf.ReadSize();
		string[][] array23 = (string[][])(_field18 = new string[num36][]);
		for (int num37 = 0; num37 < num36; num37++)
		{
			int num38 = _buf.ReadSize();
			string[] array24 = new string[num38];
			string[] array25 = array24;
			for (int num39 = 0; num39 < num38; num39++)
			{
				string text18 = _buf.ReadString();
				array24[num39] = text18;
			}
			array23[num37] = array25;
		}
		int num40 = _buf.ReadSize();
		string[] array26 = (string[])(_field19 = new string[num40]);
		for (int num41 = 0; num41 < num40; num41++)
		{
			string text19 = _buf.ReadString();
			array26[num41] = text19;
		}
		int num42 = _buf.ReadSize();
		string[] array27 = (string[])(_field20 = new string[num42]);
		for (int num43 = 0; num43 < num42; num43++)
		{
			string text20 = _buf.ReadString();
			array27[num43] = text20;
		}
		int num44 = _buf.ReadSize();
		string[] array28 = (string[])(_field21 = new string[num44]);
		for (int num45 = 0; num45 < num44; num45++)
		{
			string text21 = _buf.ReadString();
			array28[num45] = text21;
		}
		int num46 = _buf.ReadSize();
		string[] array29 = (string[])(_field22 = new string[num46]);
		for (int num47 = 0; num47 < num46; num47++)
		{
			string text22 = _buf.ReadString();
			array29[num47] = text22;
		}
		int num48 = _buf.ReadSize();
		string[] array30 = (string[])(_field23 = new string[num48]);
		for (int num49 = 0; num49 < num48; num49++)
		{
			string text23 = _buf.ReadString();
			array30[num49] = text23;
		}
		int num50 = _buf.ReadSize();
		int[][] array31 = (int[][])(_field24 = new int[num50][]);
		for (int num51 = 0; num51 < num50; num51++)
		{
			int num52 = _buf.ReadSize();
			int[] array32 = new int[num52];
			int[] array33 = array32;
			for (int num53 = 0; num53 < num52; num53++)
			{
				int num54 = _buf.ReadInt();
				array32[num53] = num54;
			}
			array31[num51] = array33;
		}
		int num55 = _buf.ReadSize();
		int[][] array34 = (int[][])(_field25 = new int[num55][]);
		for (int num56 = 0; num56 < num55; num56++)
		{
			int num57 = _buf.ReadSize();
			int[] array35 = new int[num57];
			int[] array36 = array35;
			for (int num58 = 0; num58 < num57; num58++)
			{
				int num59 = _buf.ReadInt();
				array35[num58] = num59;
			}
			array34[num56] = array36;
		}
		int num60 = _buf.ReadSize();
		int[][] array37 = (int[][])(_field26 = new int[num60][]);
		for (int num61 = 0; num61 < num60; num61++)
		{
			int num62 = _buf.ReadSize();
			int[] array38 = new int[num62];
			int[] array39 = array38;
			for (int num63 = 0; num63 < num62; num63++)
			{
				int num64 = _buf.ReadInt();
				array38[num63] = num64;
			}
			array37[num61] = array39;
		}
		int num65 = _buf.ReadSize();
		int[][] array40 = (int[][])(_field27 = new int[num65][]);
		for (int num66 = 0; num66 < num65; num66++)
		{
			int num67 = _buf.ReadSize();
			int[] array41 = new int[num67];
			int[] array42 = array41;
			for (int num68 = 0; num68 < num67; num68++)
			{
				int num69 = _buf.ReadInt();
				array41[num68] = num69;
			}
			array40[num66] = array42;
		}
	}
}
