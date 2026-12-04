using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgStory;

public class CfgStoryShow
{
	public int Id { get; private set; }

	public string Contents { get; private set; }

	public IReadOnlyList<int> JumpID { get; private set; }

	public string Speaker { get; private set; }

	public IReadOnlyList<string> NextDialogName { get; private set; }

	public IReadOnlyList<int> ChooseCondition { get; private set; }

	public IReadOnlyList<IReadOnlyList<int>> Service { get; private set; }

	public StoryBackGroundType BackgroundType { get; private set; }

	public string Background { get; private set; }

	private CfgStoryShow(ByteBuf _buf, _TbCommonStoryShow _commonData)
	{
		Id = _buf.ReadInt();
		Contents = _buf.ReadString();
		int num = _buf.ReadSize();
		int[] array = (int[])(JumpID = new int[num]);
		for (int i = 0; i < num; i++)
		{
			int num2 = _buf.ReadInt();
			array[i] = num2;
		}
		Speaker = _buf.ReadString();
		int num3 = _buf.ReadSize();
		string[] array2 = (string[])(NextDialogName = new string[num3]);
		for (int j = 0; j < num3; j++)
		{
			string text = _buf.ReadString();
			array2[j] = text;
		}
		int num4 = _buf.ReadSize();
		int[] array3 = (int[])(ChooseCondition = new int[num4]);
		for (int k = 0; k < num4; k++)
		{
			int num5 = _buf.ReadInt();
			array3[k] = num5;
		}
		int num6 = _buf.ReadSize();
		int[][] array4 = (int[][])(Service = new int[num6][]);
		for (int l = 0; l < num6; l++)
		{
			int num7 = _buf.ReadSize();
			int[] array5 = new int[num7];
			int[] array6 = array5;
			for (int m = 0; m < num7; m++)
			{
				int num8 = _buf.ReadInt();
				array5[m] = num8;
			}
			array4[l] = array6;
		}
		BackgroundType = (StoryBackGroundType)_buf.ReadInt();
		Background = _buf.ReadString();
	}

	internal static CfgStoryShow DeserializeCfgStoryShow(ByteBuf _buf, _TbCommonStoryShow _commonData)
	{
		return new CfgStoryShow(_buf, _commonData);
	}
}
