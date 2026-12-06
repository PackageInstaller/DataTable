using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using UnityEngine;
using XNode;

public class DDGN_do : DDGN
{
	[Input(ShowBackingValue.Unconnected, ConnectionType.Multiple, TypeConstraint.None, false)]
	public int In;

	[Output(ShowBackingValue.Never, ConnectionType.Multiple, TypeConstraint.None, false)]
	public int Out;

	[SerializeField]
	[HideInInspector]
	public List<DDGN_doElement> ListElement = new List<DDGN_doElement>();

	public string ddgnExrtaInfoStr = string.Empty;

	public int ddgnRandomNpcCharacterId = -1;

	protected override void Init()
	{
		base.Init();
		MyType = EnumDDGN.Do;
	}

	public override object GetValue(NodePort port)
	{
		return null;
	}

	public override void Enable(DungeonDesignGraph mo_ddg, bool in_enable)
	{
		_ddg = mo_ddg;
		if (!in_enable)
		{
			return;
		}
		for (int i = 0; i < ListElement.Count; i++)
		{
			DDGN_doElement dDGN_doElement = ListElement.get_Item(i);
			if (dDGN_doElement.MyType == EnumDDGN_doElement.ReplaceRandomMonster && Singleton<DCombatManager>.Get().Random(0, 10000) < dDGN_doElement.Param.GetInt(1))
			{
				ddgnRandomNpcCharacterId = dDGN_doElement.Param.GetInt(0);
			}
		}
		for (int j = 0; j < ListElement.Count; j++)
		{
			ListElement.get_Item(j).Init(_ddg, this);
		}
	}

	public override void ExecuteMe()
	{
		UseCount++;
		for (int i = 0; i < ListElement.Count; i++)
		{
			DDGN_doElement element = ListElement.get_Item(i);
			GameTimer.Create(element.DelayTime, null, () =>
			{
				element.ExecuteMe();
			});
		}
		ddgnExrtaInfoStr = string.Empty;
	}

	public override bool UpdateMe()
	{
		return false;
	}

	public DDGN_doElement AddElement(int in_type)
	{
		DDGN_doElement dDGN_doElement = new DDGN_doElement();
		dDGN_doElement.MyType = (EnumDDGN_doElement)in_type;
		if (in_type == 0 || in_type == 17)
		{
			dDGN_doElement.ResizeObjectList(1);
		}
		ListElement.Add(dDGN_doElement);
		return dDGN_doElement;
	}

	public void RemoveElement(int in_index)
	{
		ListElement.RemoveAt(in_index);
	}

	public void ElementUp(DDGN_doElement in_element)
	{
		int num = ListElement.IndexOf(in_element);
		if (in_element != null && num > 0)
		{
			ListElement.RemoveAt(num);
			ListElement.Insert(num - 1, in_element);
		}
	}

	public void ElementDown(DDGN_doElement in_element)
	{
		int num = ListElement.IndexOf(in_element);
		if (in_element != null && num >= 0 && num < ListElement.Count - 1)
		{
			ListElement.RemoveAt(num);
			ListElement.Insert(num + 1, in_element);
		}
	}
}
