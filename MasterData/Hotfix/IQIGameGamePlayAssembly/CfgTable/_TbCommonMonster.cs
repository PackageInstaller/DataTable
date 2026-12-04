using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonMonster
{
	internal IReadOnlyList<string> _field0 { get; private set; }

	internal IReadOnlyList<string> _field1 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<float>> _field2 { get; private set; }

	internal IReadOnlyList<string> _field3 { get; private set; }

	internal IReadOnlyList<string> _field4 { get; private set; }

	internal IReadOnlyList<string> _field5 { get; private set; }

	internal IReadOnlyList<string> _field6 { get; private set; }

	internal IReadOnlyList<string> _field7 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field8 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field9 { get; private set; }

	internal IReadOnlyList<string> _field10 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field11 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field12 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field13 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field14 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<IReadOnlyList<int>>> _field15 { get; private set; }

	internal IReadOnlyList<string> _field16 { get; private set; }

	internal IReadOnlyList<string> _field17 { get; private set; }

	internal IReadOnlyList<string> _field18 { get; private set; }

	internal _TbCommonMonster(ByteBuf _buf)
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
		float[][] array3 = (float[][])(_field2 = new float[num3][]);
		for (int k = 0; k < num3; k++)
		{
			int num4 = _buf.ReadSize();
			float[] array4 = new float[num4];
			float[] array5 = array4;
			for (int l = 0; l < num4; l++)
			{
				float num5 = _buf.ReadFloat();
				array4[l] = num5;
			}
			array3[k] = array5;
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
		int[][] array11 = (int[][])(_field8 = new int[num14][]);
		for (int num15 = 0; num15 < num14; num15++)
		{
			int num16 = _buf.ReadSize();
			int[] array12 = new int[num16];
			int[] array13 = array12;
			for (int num17 = 0; num17 < num16; num17++)
			{
				int num18 = _buf.ReadInt();
				array12[num17] = num18;
			}
			array11[num15] = array13;
		}
		int num19 = _buf.ReadSize();
		int[][] array14 = (int[][])(_field9 = new int[num19][]);
		for (int num20 = 0; num20 < num19; num20++)
		{
			int num21 = _buf.ReadSize();
			int[] array15 = new int[num21];
			int[] array16 = array15;
			for (int num22 = 0; num22 < num21; num22++)
			{
				int num23 = _buf.ReadInt();
				array15[num22] = num23;
			}
			array14[num20] = array16;
		}
		int num24 = _buf.ReadSize();
		string[] array17 = (string[])(_field10 = new string[num24]);
		for (int num25 = 0; num25 < num24; num25++)
		{
			string text8 = _buf.ReadString();
			array17[num25] = text8;
		}
		int num26 = _buf.ReadSize();
		int[][] array18 = (int[][])(_field11 = new int[num26][]);
		for (int num27 = 0; num27 < num26; num27++)
		{
			int num28 = _buf.ReadSize();
			int[] array19 = new int[num28];
			int[] array20 = array19;
			for (int num29 = 0; num29 < num28; num29++)
			{
				int num30 = _buf.ReadInt();
				array19[num29] = num30;
			}
			array18[num27] = array20;
		}
		int num31 = _buf.ReadSize();
		int[][] array21 = (int[][])(_field12 = new int[num31][]);
		for (int num32 = 0; num32 < num31; num32++)
		{
			int num33 = _buf.ReadSize();
			int[] array22 = new int[num33];
			int[] array23 = array22;
			for (int num34 = 0; num34 < num33; num34++)
			{
				int num35 = _buf.ReadInt();
				array22[num34] = num35;
			}
			array21[num32] = array23;
		}
		int num36 = _buf.ReadSize();
		int[][] array24 = (int[][])(_field13 = new int[num36][]);
		for (int num37 = 0; num37 < num36; num37++)
		{
			int num38 = _buf.ReadSize();
			int[] array25 = new int[num38];
			int[] array26 = array25;
			for (int num39 = 0; num39 < num38; num39++)
			{
				int num40 = _buf.ReadInt();
				array25[num39] = num40;
			}
			array24[num37] = array26;
		}
		int num41 = _buf.ReadSize();
		int[][] array27 = (int[][])(_field14 = new int[num41][]);
		for (int num42 = 0; num42 < num41; num42++)
		{
			int num43 = _buf.ReadSize();
			int[] array28 = new int[num43];
			int[] array29 = array28;
			for (int num44 = 0; num44 < num43; num44++)
			{
				int num45 = _buf.ReadInt();
				array28[num44] = num45;
			}
			array27[num42] = array29;
		}
		int num46 = _buf.ReadSize();
		int[][][] array30 = (int[][][])(_field15 = new int[num46][][]);
		for (int num47 = 0; num47 < num46; num47++)
		{
			int num48 = _buf.ReadSize();
			int[][] array31 = new int[num48][];
			int[][] array32 = array31;
			for (int num49 = 0; num49 < num48; num49++)
			{
				int num50 = _buf.ReadSize();
				int[] array33 = new int[num50];
				int[] array34 = array33;
				for (int num51 = 0; num51 < num50; num51++)
				{
					int num52 = _buf.ReadInt();
					array33[num51] = num52;
				}
				array31[num49] = array34;
			}
			array30[num47] = array32;
		}
		int num53 = _buf.ReadSize();
		string[] array35 = (string[])(_field16 = new string[num53]);
		for (int num54 = 0; num54 < num53; num54++)
		{
			string text9 = _buf.ReadString();
			array35[num54] = text9;
		}
		int num55 = _buf.ReadSize();
		string[] array36 = (string[])(_field17 = new string[num55]);
		for (int num56 = 0; num56 < num55; num56++)
		{
			string text10 = _buf.ReadString();
			array36[num56] = text10;
		}
		int num57 = _buf.ReadSize();
		string[] array37 = (string[])(_field18 = new string[num57]);
		for (int num58 = 0; num58 < num57; num58++)
		{
			string text11 = _buf.ReadString();
			array37[num58] = text11;
		}
	}
}
