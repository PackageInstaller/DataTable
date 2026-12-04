using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonTailingBubble
{
	internal IReadOnlyList<IReadOnlyList<float>> _field0 { get; private set; }

	internal _TbCommonTailingBubble(ByteBuf _buf)
	{
		int num = _buf.ReadSize();
		float[][] array = (float[][])(_field0 = new float[num][]);
		for (int i = 0; i < num; i++)
		{
			int num2 = _buf.ReadSize();
			float[] array2 = new float[num2];
			float[] array3 = array2;
			for (int j = 0; j < num2; j++)
			{
				float num3 = _buf.ReadFloat();
				array2[j] = num3;
			}
			array[i] = array3;
		}
	}
}
