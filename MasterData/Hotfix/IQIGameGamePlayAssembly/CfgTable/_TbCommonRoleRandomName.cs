using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonRoleRandomName
{
	internal IReadOnlyList<string> _field0 { get; private set; }

	internal IReadOnlyList<string> _field1 { get; private set; }

	internal IReadOnlyList<string> _field2 { get; private set; }

	internal _TbCommonRoleRandomName(ByteBuf _buf)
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
		string[] array3 = (string[])(_field2 = new string[num3]);
		for (int k = 0; k < num3; k++)
		{
			string text3 = _buf.ReadString();
			array3[k] = text3;
		}
	}
}
