using System.Collections.Generic;
using GameLogic.Helper;
using UnityEngine;
using XNode;

public class DDGN_wait : DDGN
{
	[Input(ShowBackingValue.Unconnected, ConnectionType.Multiple, TypeConstraint.None, false)]
	public int In;

	[Output(ShowBackingValue.Never, ConnectionType.Multiple, TypeConstraint.None, false)]
	public int Out;

	[HideInInspector]
	public bool AndOr = true;

	[HideInInspector]
	public float DelayTime;

	[SerializeField]
	[HideInInspector]
	public List<DDGN_waitElement> ListElement = new List<DDGN_waitElement>();

	private float _allFulFillTime;

	protected override void Init()
	{
		base.Init();
		MyType = EnumDDGN.Wait;
	}

	public override object GetValue(NodePort port)
	{
		return null;
	}

	public override void Enable(DungeonDesignGraph mo_ddg, bool in_enable)
	{
		_ddg = mo_ddg;
		if (in_enable)
		{
			_allFulFillTime = 0f;
		}
		for (int i = 0; i < ListElement.Count; i++)
		{
			ListElement.get_Item(i).Enable(in_enable);
		}
	}

	public override void ExecuteMe()
	{
	}

	public override bool UpdateMe()
	{
		bool flag = true;
		if (AndOr)
		{
			for (int i = 0; i < ListElement.Count; i++)
			{
				if (!ListElement.get_Item(i).FulFill)
				{
					flag = false;
					break;
				}
			}
		}
		else
		{
			flag = false;
			for (int j = 0; j < ListElement.Count; j++)
			{
				if (ListElement.get_Item(j).FulFill)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			if (_allFulFillTime == 0f)
			{
				_allFulFillTime = GLMisc.GetFrameTime();
			}
			return GLMisc.GetFrameTime() - _allFulFillTime < DelayTime;
		}
		return true;
	}

	public DDGN_waitElement AddElement(int in_type)
	{
		DDGN_waitElement dDGN_waitElement = new DDGN_waitElement();
		dDGN_waitElement.MyType = (EnumDDGN_waitElement)in_type;
		ListElement.Add(dDGN_waitElement);
		return dDGN_waitElement;
	}

	public void RemoveElement(int in_index)
	{
		ListElement.RemoveAt(in_index);
	}
}
