using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonQuest
{
	internal IReadOnlyList<string> _field0 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field1 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field2 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field3 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field4 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field5 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field6 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field7 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field8 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field9 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field10 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field11 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field12 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field13 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field14 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field15 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field16 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field17 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field18 { get; private set; }

	internal _TbCommonQuest(ByteBuf _buf)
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
		int[][] array5 = (int[][])(_field2 = new int[num5][]);
		for (int l = 0; l < num5; l++)
		{
			int num6 = _buf.ReadSize();
			int[] array6 = new int[num6];
			int[] array7 = array6;
			for (int m = 0; m < num6; m++)
			{
				int num7 = _buf.ReadInt();
				array6[m] = num7;
			}
			array5[l] = array7;
		}
		int num8 = _buf.ReadSize();
		int[][] array8 = (int[][])(_field3 = new int[num8][]);
		for (int n = 0; n < num8; n++)
		{
			int num9 = _buf.ReadSize();
			int[] array9 = new int[num9];
			int[] array10 = array9;
			for (int num10 = 0; num10 < num9; num10++)
			{
				int num11 = _buf.ReadInt();
				array9[num10] = num11;
			}
			array8[n] = array10;
		}
		int num12 = _buf.ReadSize();
		int[][] array11 = (int[][])(_field4 = new int[num12][]);
		for (int num13 = 0; num13 < num12; num13++)
		{
			int num14 = _buf.ReadSize();
			int[] array12 = new int[num14];
			int[] array13 = array12;
			for (int num15 = 0; num15 < num14; num15++)
			{
				int num16 = _buf.ReadInt();
				array12[num15] = num16;
			}
			array11[num13] = array13;
		}
		int num17 = _buf.ReadSize();
		int[][] array14 = (int[][])(_field5 = new int[num17][]);
		for (int num18 = 0; num18 < num17; num18++)
		{
			int num19 = _buf.ReadSize();
			int[] array15 = new int[num19];
			int[] array16 = array15;
			for (int num20 = 0; num20 < num19; num20++)
			{
				int num21 = _buf.ReadInt();
				array15[num20] = num21;
			}
			array14[num18] = array16;
		}
		int num22 = _buf.ReadSize();
		int[][] array17 = (int[][])(_field6 = new int[num22][]);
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
			array17[num23] = array19;
		}
		int num27 = _buf.ReadSize();
		int[][] array20 = (int[][])(_field7 = new int[num27][]);
		for (int num28 = 0; num28 < num27; num28++)
		{
			int num29 = _buf.ReadSize();
			int[] array21 = new int[num29];
			int[] array22 = array21;
			for (int num30 = 0; num30 < num29; num30++)
			{
				int num31 = _buf.ReadInt();
				array21[num30] = num31;
			}
			array20[num28] = array22;
		}
		int num32 = _buf.ReadSize();
		int[][] array23 = (int[][])(_field8 = new int[num32][]);
		for (int num33 = 0; num33 < num32; num33++)
		{
			int num34 = _buf.ReadSize();
			int[] array24 = new int[num34];
			int[] array25 = array24;
			for (int num35 = 0; num35 < num34; num35++)
			{
				int num36 = _buf.ReadInt();
				array24[num35] = num36;
			}
			array23[num33] = array25;
		}
		int num37 = _buf.ReadSize();
		int[][] array26 = (int[][])(_field9 = new int[num37][]);
		for (int num38 = 0; num38 < num37; num38++)
		{
			int num39 = _buf.ReadSize();
			int[] array27 = new int[num39];
			int[] array28 = array27;
			for (int num40 = 0; num40 < num39; num40++)
			{
				int num41 = _buf.ReadInt();
				array27[num40] = num41;
			}
			array26[num38] = array28;
		}
		int num42 = _buf.ReadSize();
		int[][] array29 = (int[][])(_field10 = new int[num42][]);
		for (int num43 = 0; num43 < num42; num43++)
		{
			int num44 = _buf.ReadSize();
			int[] array30 = new int[num44];
			int[] array31 = array30;
			for (int num45 = 0; num45 < num44; num45++)
			{
				int num46 = _buf.ReadInt();
				array30[num45] = num46;
			}
			array29[num43] = array31;
		}
		int num47 = _buf.ReadSize();
		int[][] array32 = (int[][])(_field11 = new int[num47][]);
		for (int num48 = 0; num48 < num47; num48++)
		{
			int num49 = _buf.ReadSize();
			int[] array33 = new int[num49];
			int[] array34 = array33;
			for (int num50 = 0; num50 < num49; num50++)
			{
				int num51 = _buf.ReadInt();
				array33[num50] = num51;
			}
			array32[num48] = array34;
		}
		int num52 = _buf.ReadSize();
		int[][] array35 = (int[][])(_field12 = new int[num52][]);
		for (int num53 = 0; num53 < num52; num53++)
		{
			int num54 = _buf.ReadSize();
			int[] array36 = new int[num54];
			int[] array37 = array36;
			for (int num55 = 0; num55 < num54; num55++)
			{
				int num56 = _buf.ReadInt();
				array36[num55] = num56;
			}
			array35[num53] = array37;
		}
		int num57 = _buf.ReadSize();
		int[][] array38 = (int[][])(_field13 = new int[num57][]);
		for (int num58 = 0; num58 < num57; num58++)
		{
			int num59 = _buf.ReadSize();
			int[] array39 = new int[num59];
			int[] array40 = array39;
			for (int num60 = 0; num60 < num59; num60++)
			{
				int num61 = _buf.ReadInt();
				array39[num60] = num61;
			}
			array38[num58] = array40;
		}
		int num62 = _buf.ReadSize();
		int[][] array41 = (int[][])(_field14 = new int[num62][]);
		for (int num63 = 0; num63 < num62; num63++)
		{
			int num64 = _buf.ReadSize();
			int[] array42 = new int[num64];
			int[] array43 = array42;
			for (int num65 = 0; num65 < num64; num65++)
			{
				int num66 = _buf.ReadInt();
				array42[num65] = num66;
			}
			array41[num63] = array43;
		}
		int num67 = _buf.ReadSize();
		int[][] array44 = (int[][])(_field15 = new int[num67][]);
		for (int num68 = 0; num68 < num67; num68++)
		{
			int num69 = _buf.ReadSize();
			int[] array45 = new int[num69];
			int[] array46 = array45;
			for (int num70 = 0; num70 < num69; num70++)
			{
				int num71 = _buf.ReadInt();
				array45[num70] = num71;
			}
			array44[num68] = array46;
		}
		int num72 = _buf.ReadSize();
		int[][] array47 = (int[][])(_field16 = new int[num72][]);
		for (int num73 = 0; num73 < num72; num73++)
		{
			int num74 = _buf.ReadSize();
			int[] array48 = new int[num74];
			int[] array49 = array48;
			for (int num75 = 0; num75 < num74; num75++)
			{
				int num76 = _buf.ReadInt();
				array48[num75] = num76;
			}
			array47[num73] = array49;
		}
		int num77 = _buf.ReadSize();
		int[][] array50 = (int[][])(_field17 = new int[num77][]);
		for (int num78 = 0; num78 < num77; num78++)
		{
			int num79 = _buf.ReadSize();
			int[] array51 = new int[num79];
			int[] array52 = array51;
			for (int num80 = 0; num80 < num79; num80++)
			{
				int num81 = _buf.ReadInt();
				array51[num80] = num81;
			}
			array50[num78] = array52;
		}
		int num82 = _buf.ReadSize();
		int[][] array53 = (int[][])(_field18 = new int[num82][]);
		for (int num83 = 0; num83 < num82; num83++)
		{
			int num84 = _buf.ReadSize();
			int[] array54 = new int[num84];
			int[] array55 = array54;
			for (int num85 = 0; num85 < num84; num85++)
			{
				int num86 = _buf.ReadInt();
				array54[num85] = num86;
			}
			array53[num83] = array55;
		}
	}
}
