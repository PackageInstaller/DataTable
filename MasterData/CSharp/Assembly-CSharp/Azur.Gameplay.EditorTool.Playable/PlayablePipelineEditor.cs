using System.Text;
using Lens.Framework.Extension;
using Lens.Gameplay.World.Tools;
using UnityEngine;

namespace Azur.Gameplay.EditorTool.Playable;

public class PlayablePipelineEditor : MonoBehaviour
{
	[SerializeField]
	private int playableId;

	[SerializeField]
	private RectTransform backGroundRectTransform;

	[SerializeField]
	private RectTransform backGroundRectTransform2;

	[SerializeField]
	private RectTransform prefabList;

	[SerializeField]
	private string testStatusByteString;

	private PipePuzzleType puzzleType;

	public void Save()
	{
		PlayablePipeBlockEditor[] componentsInChildren = backGroundRectTransform.GetComponentsInChildren<PlayablePipeBlockEditor>();
		int num = puzzleType switch
		{
			PipePuzzleType.Three => 3, 
			PipePuzzleType.Four => 4, 
			PipePuzzleType.Five => 5, 
			_ => 0, 
		};
		if (num == 0)
		{
			Debug.LogError("关卡大小设置不正确！");
		}
		int[] array = new int[num];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = 0;
		}
		int num2 = 0;
		for (int j = 0; j < componentsInChildren.Length; j++)
		{
			PlayablePipeBlockEditor playablePipeBlockEditor = componentsInChildren[j];
			array[j / num] |= playablePipeBlockEditor.GetData() << j % num * 6;
			num2 |= (playablePipeBlockEditor.m_CanRotate ? 1 : 0) << j;
		}
		_ = string.Join("|", array) + "|" + num2;
		if (componentsInChildren.Length < num * num)
		{
			Debug.LogError($"PipeConnection blueprintIntParam 输出失败：当前块数量 {componentsInChildren.Length} < size*size {num * num}");
			return;
		}
		StringBuilder stringBuilder = new StringBuilder(256);
		stringBuilder.Append("size#").Append(num);
		int num3 = -1;
		int num4 = -1;
		int num5 = -1;
		int num6 = -1;
		for (int k = 0; k < num; k++)
		{
			for (int l = 0; l < num; l++)
			{
				int num7 = k * num + l;
				switch ((EditorPipeBlockType)((componentsInChildren[num7].GetData() >> 2) & 0xF))
				{
				case EditorPipeBlockType.Start:
					num3 = k;
					num4 = l;
					break;
				case EditorPipeBlockType.End:
					num5 = k;
					num6 = l;
					break;
				}
			}
		}
		if (num3 == -1 || num5 == -1)
		{
			Debug.LogError($"PipeConnection blueprintIntParam 输出失败：未检测到 Start 或 End（Start=({num3},{num4}) End=({num5},{num6})）");
			return;
		}
		for (int m = 0; m < num; m++)
		{
			stringBuilder.Append('|');
			for (int n = 0; n < num; n++)
			{
				int num8 = m * num + n;
				PlayablePipeBlockEditor obj = componentsInChildren[num8];
				int data = obj.GetData();
				int value = (obj.m_CanRotate ? 1 : 0);
				stringBuilder.Append("cell_").Append(m).Append('_')
					.Append(n)
					.Append('#')
					.Append(data)
					.Append("#rot_")
					.Append(m)
					.Append('_')
					.Append(n)
					.Append('#')
					.Append(value);
				if (n != num - 1)
				{
					stringBuilder.Append('#');
				}
			}
		}
	}

	public void Load()
	{
		string[] array = testStatusByteString.Split("|");
		int num = array.Length - 1;
		int num2 = int.Parse(array[^1]);
		switch (num)
		{
		case 3:
			TT();
			break;
		case 4:
			FF();
			break;
		case 5:
			FiFi();
			break;
		default:
			Debug.LogError("关卡大小设置不正确！");
			return;
		}
		backGroundRectTransform2.ClearChildren();
		for (int i = 0; i < array.Length - 1; i++)
		{
			int num3 = int.Parse(array[i]);
			for (int j = 0; j < num; j++)
			{
				new EditorPipeBlock(num3 >> j % num * 6, ((num2 >> i) & 1) == 0).Instantiate(backGroundRectTransform2, prefabList);
			}
		}
	}

	public void TT()
	{
		backGroundRectTransform.SetUISize(600f, 600f);
		backGroundRectTransform2.SetUISize(600f, 600f);
		puzzleType = PipePuzzleType.Three;
	}

	public void FF()
	{
		backGroundRectTransform.SetUISize(900f, 900f);
		backGroundRectTransform2.SetUISize(900f, 900f);
		puzzleType = PipePuzzleType.Four;
	}

	public void FiFi()
	{
		backGroundRectTransform.SetUISize(1100f, 1100f);
		backGroundRectTransform2.SetUISize(1100f, 1100f);
		puzzleType = PipePuzzleType.Five;
	}
}
