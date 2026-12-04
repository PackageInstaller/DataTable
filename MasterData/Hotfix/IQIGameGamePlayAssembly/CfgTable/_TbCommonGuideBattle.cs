using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonGuideBattle
{
	internal IReadOnlyList<IReadOnlyList<int>> _field0 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<float>> _field1 { get; private set; }

	internal _TbCommonGuideBattle(ByteBuf _buf)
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
		float[][] array4 = (float[][])(_field1 = new float[num4][]);
		for (int k = 0; k < num4; k++)
		{
			int num5 = _buf.ReadSize();
			float[] array5 = new float[num5];
			float[] array6 = array5;
			for (int l = 0; l < num5; l++)
			{
				float num6 = _buf.ReadFloat();
				array5[l] = num6;
			}
			array4[k] = array6;
		}
	}
}
