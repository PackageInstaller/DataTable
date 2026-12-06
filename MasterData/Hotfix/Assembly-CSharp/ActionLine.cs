using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ActionLine
{
	[SerializeField]
	public List<ActionKey> ListKey = new List<ActionKey>();

	[SerializeField]
	private int _lengthInFrame = ActionData.FRAME_PER_SEC;

	public bool IsFrameUnit = true;

	public int LengthInFrame
	{
		get
		{
			return _lengthInFrame;
		}
		set
		{
			_lengthInFrame = value;
			_lengthInFrame = Math.Max(_lengthInFrame, 1);
		}
	}

	public int LengthInMilliSec => ActionData.Frame2MS(_lengthInFrame);

	public void SortKeyList()
	{
		for (int i = 0; i < ListKey.Count; i++)
		{
			int index = i;
			for (int j = i + 1; j < ListKey.Count; j++)
			{
				if (ListKey.get_Item(j).BeginInMilliSec < ListKey.get_Item(index).BeginInMilliSec)
				{
					index = j;
				}
			}
			ActionKey item = ListKey.get_Item(index);
			ListKey.RemoveAt(index);
			ListKey.Insert(i, item);
		}
	}

	public void CopyFrom(ActionLine in_src)
	{
		if (in_src != null)
		{
			ListKey.Clear();
			for (int i = 0; i < in_src.ListKey.Count; i++)
			{
				ActionKey in_src2 = in_src.ListKey.get_Item(i);
				ActionKey actionKey = new ActionKey();
				actionKey.CopyFrom(in_src2);
				ListKey.Add(actionKey);
			}
			IsFrameUnit = in_src.IsFrameUnit;
			LengthInFrame = in_src.LengthInFrame;
		}
	}
}
