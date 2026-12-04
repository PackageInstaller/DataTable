using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonItem
{
	internal IReadOnlyList<IReadOnlyList<int>> _field0 { get; private set; }

	internal IReadOnlyList<string> _field1 { get; private set; }

	internal IReadOnlyList<string> _field2 { get; private set; }

	internal IReadOnlyList<string> _field3 { get; private set; }

	internal IReadOnlyList<string> _field4 { get; private set; }

	internal IReadOnlyList<string> _field5 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field6 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field7 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<HeroClassType>> _field8 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<IReadOnlyList<int>>> _field9 { get; private set; }

	internal IReadOnlyList<string> _field10 { get; private set; }

	internal IReadOnlyList<string> _field11 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field12 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field13 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field14 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field15 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field16 { get; private set; }

	internal _TbCommonItem(ByteBuf _buf)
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
		int[][] array9 = (int[][])(_field6 = new int[num10][]);
		for (int num11 = 0; num11 < num10; num11++)
		{
			int num12 = _buf.ReadSize();
			int[] array10 = new int[num12];
			int[] array11 = array10;
			for (int num13 = 0; num13 < num12; num13++)
			{
				int num14 = _buf.ReadInt();
				array10[num13] = num14;
			}
			array9[num11] = array11;
		}
		int num15 = _buf.ReadSize();
		int[][] array12 = (int[][])(_field7 = new int[num15][]);
		for (int num16 = 0; num16 < num15; num16++)
		{
			int num17 = _buf.ReadSize();
			int[] array13 = new int[num17];
			int[] array14 = array13;
			for (int num18 = 0; num18 < num17; num18++)
			{
				int num19 = _buf.ReadInt();
				array13[num18] = num19;
			}
			array12[num16] = array14;
		}
		int num20 = _buf.ReadSize();
		HeroClassType[][] array15 = (HeroClassType[][])(_field8 = new HeroClassType[num20][]);
		for (int num21 = 0; num21 < num20; num21++)
		{
			int num22 = _buf.ReadSize();
			HeroClassType[] array16 = new HeroClassType[num22];
			HeroClassType[] array17 = array16;
			for (int num23 = 0; num23 < num22; num23++)
			{
				HeroClassType heroClassType = (HeroClassType)_buf.ReadInt();
				array16[num23] = heroClassType;
			}
			array15[num21] = array17;
		}
		int num24 = _buf.ReadSize();
		int[][][] array18 = (int[][][])(_field9 = new int[num24][][]);
		for (int num25 = 0; num25 < num24; num25++)
		{
			int num26 = _buf.ReadSize();
			int[][] array19 = new int[num26][];
			int[][] array20 = array19;
			for (int num27 = 0; num27 < num26; num27++)
			{
				int num28 = _buf.ReadSize();
				int[] array21 = new int[num28];
				int[] array22 = array21;
				for (int num29 = 0; num29 < num28; num29++)
				{
					int num30 = _buf.ReadInt();
					array21[num29] = num30;
				}
				array19[num27] = array22;
			}
			array18[num25] = array20;
		}
		int num31 = _buf.ReadSize();
		string[] array23 = (string[])(_field10 = new string[num31]);
		for (int num32 = 0; num32 < num31; num32++)
		{
			string text6 = _buf.ReadString();
			array23[num32] = text6;
		}
		int num33 = _buf.ReadSize();
		string[] array24 = (string[])(_field11 = new string[num33]);
		for (int num34 = 0; num34 < num33; num34++)
		{
			string text7 = _buf.ReadString();
			array24[num34] = text7;
		}
		int num35 = _buf.ReadSize();
		int[][] array25 = (int[][])(_field12 = new int[num35][]);
		for (int num36 = 0; num36 < num35; num36++)
		{
			int num37 = _buf.ReadSize();
			int[] array26 = new int[num37];
			int[] array27 = array26;
			for (int num38 = 0; num38 < num37; num38++)
			{
				int num39 = _buf.ReadInt();
				array26[num38] = num39;
			}
			array25[num36] = array27;
		}
		int num40 = _buf.ReadSize();
		int[][] array28 = (int[][])(_field13 = new int[num40][]);
		for (int num41 = 0; num41 < num40; num41++)
		{
			int num42 = _buf.ReadSize();
			int[] array29 = new int[num42];
			int[] array30 = array29;
			for (int num43 = 0; num43 < num42; num43++)
			{
				int num44 = _buf.ReadInt();
				array29[num43] = num44;
			}
			array28[num41] = array30;
		}
		int num45 = _buf.ReadSize();
		int[][] array31 = (int[][])(_field14 = new int[num45][]);
		for (int num46 = 0; num46 < num45; num46++)
		{
			int num47 = _buf.ReadSize();
			int[] array32 = new int[num47];
			int[] array33 = array32;
			for (int num48 = 0; num48 < num47; num48++)
			{
				int num49 = _buf.ReadInt();
				array32[num48] = num49;
			}
			array31[num46] = array33;
		}
		int num50 = _buf.ReadSize();
		int[][] array34 = (int[][])(_field15 = new int[num50][]);
		for (int num51 = 0; num51 < num50; num51++)
		{
			int num52 = _buf.ReadSize();
			int[] array35 = new int[num52];
			int[] array36 = array35;
			for (int num53 = 0; num53 < num52; num53++)
			{
				int num54 = _buf.ReadInt();
				array35[num53] = num54;
			}
			array34[num51] = array36;
		}
		int num55 = _buf.ReadSize();
		int[][] array37 = (int[][])(_field16 = new int[num55][]);
		for (int num56 = 0; num56 < num55; num56++)
		{
			int num57 = _buf.ReadSize();
			int[] array38 = new int[num57];
			int[] array39 = array38;
			for (int num58 = 0; num58 < num57; num58++)
			{
				int num59 = _buf.ReadInt();
				array38[num58] = num59;
			}
			array37[num56] = array39;
		}
	}
}
