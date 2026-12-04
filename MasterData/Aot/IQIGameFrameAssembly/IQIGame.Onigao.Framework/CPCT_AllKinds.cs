using System;
using System.Collections.Generic;

namespace IQIGame.Onigao.Framework;

public class CPCT_AllKinds : IReusableClass
{
	public int IntField;

	public string StringField;

	public CPCT_Enum EnumField;

	public Action<int> Callback;

	public int[] IntArray;

	public List<int> IntList = new List<int>();

	public CPCT_NestedReusable NestedRef = new CPCT_NestedReusable();

	public uint MaxStore => 8u;

	public void OnReset()
	{
		IntField = 0;
		StringField = null;
		EnumField = CPCT_Enum.A;
		Callback = null;
		IntArray = null;
		IntList.Clear();
		NestedRef.OnReset();
	}
}
