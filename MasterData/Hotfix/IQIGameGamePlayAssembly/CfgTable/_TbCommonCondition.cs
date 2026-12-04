using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonCondition
{
	internal IReadOnlyList<string> _field0 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field1 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field2 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<LogicalOPType>> _field3 { get; private set; }

	internal _TbCommonCondition(ByteBuf _buf)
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
		LogicalOPType[][] array8 = (LogicalOPType[][])(_field3 = new LogicalOPType[num8][]);
		for (int n = 0; n < num8; n++)
		{
			int num9 = _buf.ReadSize();
			LogicalOPType[] array9 = new LogicalOPType[num9];
			LogicalOPType[] array10 = array9;
			for (int num10 = 0; num10 < num9; num10++)
			{
				LogicalOPType logicalOPType = (LogicalOPType)_buf.ReadInt();
				array9[num10] = logicalOPType;
			}
			array8[n] = array10;
		}
	}
}
