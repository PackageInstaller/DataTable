using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonLevelPlayTailAfter
{
	internal IReadOnlyList<string> _field0 { get; private set; }

	internal IReadOnlyList<string> _field1 { get; private set; }

	internal IReadOnlyList<string> _field2 { get; private set; }

	internal IReadOnlyList<string> _field3 { get; private set; }

	internal IReadOnlyList<string> _field4 { get; private set; }

	internal IReadOnlyList<string> _field5 { get; private set; }

	internal IReadOnlyList<string> _field6 { get; private set; }

	internal IReadOnlyList<string> _field7 { get; private set; }

	internal _TbCommonLevelPlayTailAfter(ByteBuf _buf)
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
		int num4 = _buf.ReadSize();
		string[] array4 = (string[])(_field3 = new string[num4]);
		for (int l = 0; l < num4; l++)
		{
			string text4 = _buf.ReadString();
			array4[l] = text4;
		}
		int num5 = _buf.ReadSize();
		string[] array5 = (string[])(_field4 = new string[num5]);
		for (int m = 0; m < num5; m++)
		{
			string text5 = _buf.ReadString();
			array5[m] = text5;
		}
		int num6 = _buf.ReadSize();
		string[] array6 = (string[])(_field5 = new string[num6]);
		for (int n = 0; n < num6; n++)
		{
			string text6 = _buf.ReadString();
			array6[n] = text6;
		}
		int num7 = _buf.ReadSize();
		string[] array7 = (string[])(_field6 = new string[num7]);
		for (int num8 = 0; num8 < num7; num8++)
		{
			string text7 = _buf.ReadString();
			array7[num8] = text7;
		}
		int num9 = _buf.ReadSize();
		string[] array8 = (string[])(_field7 = new string[num9]);
		for (int num10 = 0; num10 < num9; num10++)
		{
			string text8 = _buf.ReadString();
			array8[num10] = text8;
		}
	}
}
