using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonScene
{
	internal IReadOnlyList<string> _field0 { get; private set; }

	internal IReadOnlyList<string> _field1 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field2 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<float>> _field3 { get; private set; }

	internal IReadOnlyList<string> _field4 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<float>> _field5 { get; private set; }

	internal IReadOnlyList<string> _field6 { get; private set; }

	internal _TbCommonScene(ByteBuf _buf)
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
		int[][] array3 = (int[][])(_field2 = new int[num3][]);
		for (int k = 0; k < num3; k++)
		{
			int num4 = _buf.ReadSize();
			int[] array4 = new int[num4];
			int[] array5 = array4;
			for (int l = 0; l < num4; l++)
			{
				int num5 = _buf.ReadInt();
				array4[l] = num5;
			}
			array3[k] = array5;
		}
		int num6 = _buf.ReadSize();
		float[][] array6 = (float[][])(_field3 = new float[num6][]);
		for (int m = 0; m < num6; m++)
		{
			int num7 = _buf.ReadSize();
			float[] array7 = new float[num7];
			float[] array8 = array7;
			for (int n = 0; n < num7; n++)
			{
				float num8 = _buf.ReadFloat();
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
		int num11 = _buf.ReadSize();
		float[][] array10 = (float[][])(_field5 = new float[num11][]);
		for (int num12 = 0; num12 < num11; num12++)
		{
			int num13 = _buf.ReadSize();
			float[] array11 = new float[num13];
			float[] array12 = array11;
			for (int num14 = 0; num14 < num13; num14++)
			{
				float num15 = _buf.ReadFloat();
				array11[num14] = num15;
			}
			array10[num12] = array12;
		}
		int num16 = _buf.ReadSize();
		string[] array13 = (string[])(_field6 = new string[num16]);
		for (int num17 = 0; num17 < num16; num17++)
		{
			string text4 = _buf.ReadString();
			array13[num17] = text4;
		}
	}
}
