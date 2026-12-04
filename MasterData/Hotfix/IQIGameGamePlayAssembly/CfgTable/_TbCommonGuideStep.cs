using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonGuideStep
{
	internal IReadOnlyList<string> _field0 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<string>> _field1 { get; private set; }

	internal IReadOnlyList<string> _field2 { get; private set; }

	internal IReadOnlyList<string> _field3 { get; private set; }

	internal IReadOnlyList<string> _field4 { get; private set; }

	internal IReadOnlyList<string> _field5 { get; private set; }

	internal IReadOnlyList<string> _field6 { get; private set; }

	internal _TbCommonGuideStep(ByteBuf _buf)
	{
		int num = _buf.ReadSize();
		string[] array = (string[])(_field0 = new string[num]);
		for (int i = 0; i < num; i++)
		{
			string text = _buf.ReadString();
			array[i] = text;
		}
		int num2 = _buf.ReadSize();
		string[][] array2 = (string[][])(_field1 = new string[num2][]);
		for (int j = 0; j < num2; j++)
		{
			int num3 = _buf.ReadSize();
			string[] array3 = new string[num3];
			string[] array4 = array3;
			for (int k = 0; k < num3; k++)
			{
				string text2 = _buf.ReadString();
				array3[k] = text2;
			}
			array2[j] = array4;
		}
		int num4 = _buf.ReadSize();
		string[] array5 = (string[])(_field2 = new string[num4]);
		for (int l = 0; l < num4; l++)
		{
			string text3 = _buf.ReadString();
			array5[l] = text3;
		}
		int num5 = _buf.ReadSize();
		string[] array6 = (string[])(_field3 = new string[num5]);
		for (int m = 0; m < num5; m++)
		{
			string text4 = _buf.ReadString();
			array6[m] = text4;
		}
		int num6 = _buf.ReadSize();
		string[] array7 = (string[])(_field4 = new string[num6]);
		for (int n = 0; n < num6; n++)
		{
			string text5 = _buf.ReadString();
			array7[n] = text5;
		}
		int num7 = _buf.ReadSize();
		string[] array8 = (string[])(_field5 = new string[num7]);
		for (int num8 = 0; num8 < num7; num8++)
		{
			string text6 = _buf.ReadString();
			array8[num8] = text6;
		}
		int num9 = _buf.ReadSize();
		string[] array9 = (string[])(_field6 = new string[num9]);
		for (int num10 = 0; num10 < num9; num10++)
		{
			string text7 = _buf.ReadString();
			array9[num10] = text7;
		}
	}
}
