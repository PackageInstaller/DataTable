using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonBattleCondition
{
	internal IReadOnlyList<IReadOnlyList<int>> _field0 { get; private set; }

	internal _TbCommonBattleCondition(ByteBuf _buf)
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
	}
}
