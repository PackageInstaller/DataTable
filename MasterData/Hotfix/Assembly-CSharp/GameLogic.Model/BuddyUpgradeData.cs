using System.Collections.Generic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace GameLogic.Model;

public class BuddyUpgradeData
{
	public int BuddyId;

	public string CharName;

	public int LvBefore;

	public int LvEdgeBefore;

	public int AwakenBefore;

	public List<VecInt2> AttrListBefore = new List<VecInt2>();

	public int LvAfter;

	public int LvEdgeAfter;

	public int AwakenAfter;

	public List<VecInt2> AttrListAfter = new List<VecInt2>();

	public void AddAttrListBefore(CharacterAttribute ca)
	{
		AttrListBefore.Clear();
		int value = ca.GetValue(CharacterAttribKey.HP);
		int value2 = ca.GetValue(CharacterAttribKey.Attack);
		int value3 = ca.GetValue(CharacterAttribKey.Defence);
		int value4 = ca.GetValue(CharacterAttribKey.Critical);
		AttrListBefore.Add(new VecInt2(0, value));
		AttrListBefore.Add(new VecInt2(1, value2));
		AttrListBefore.Add(new VecInt2(2, value3));
		AttrListBefore.Add(new VecInt2(4, value4));
	}

	public int GetAttrListBeforeValue(CharacterAttribKey key)
	{
		for (int i = 0; i < AttrListBefore.Count; i++)
		{
			if (AttrListBefore.get_Item(i).x == (int)key)
			{
				return AttrListBefore.get_Item(i).y;
			}
		}
		return 0;
	}

	public void AddAttrListAfter(CharacterAttribute ca)
	{
		AttrListAfter.Clear();
		int value = ca.GetValue(CharacterAttribKey.HP);
		int value2 = ca.GetValue(CharacterAttribKey.Attack);
		int value3 = ca.GetValue(CharacterAttribKey.Defence);
		int value4 = ca.GetValue(CharacterAttribKey.Critical);
		AttrListAfter.Add(new VecInt2(0, value));
		AttrListAfter.Add(new VecInt2(1, value2));
		AttrListAfter.Add(new VecInt2(2, value3));
		AttrListAfter.Add(new VecInt2(4, value4));
	}

	public int GetAttrListAfterValue(CharacterAttribKey key)
	{
		for (int i = 0; i < AttrListAfter.Count; i++)
		{
			if (AttrListAfter.get_Item(i).x == (int)key)
			{
				return AttrListAfter.get_Item(i).y;
			}
		}
		return 0;
	}
}
