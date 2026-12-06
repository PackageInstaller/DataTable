using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Battle.BattleDebug;

public sealed class ICollectionDebugView : DebugView
{
	private readonly Dictionary<int, DebugView> AJBCPEFGLDK = new Dictionary<int, DebugView>();

	public override void FFEPMHOEBGL()
	{
		if (KKGEHCPMFDC == null)
		{
			return;
		}
		ICollection collection = (ICollection)KKGEHCPMFDC;
		int num = 0;
		foreach (object item in collection)
		{
			if (AJBCPEFGLDK.ContainsKey(num) && !object.Equals(AJBCPEFGLDK.get_Item(num).KKGEHCPMFDC, item))
			{
				UnityEngine.Object.Destroy(AJBCPEFGLDK.get_Item(num).gameObject);
				AJBCPEFGLDK.Remove(num);
			}
			if (!AJBCPEFGLDK.ContainsKey(num))
			{
				AJBCPEFGLDK.Add(num, DBHKJCPNMLM(num, item));
			}
			num++;
		}
	}

	private DebugView DBHKJCPNMLM(int JFDBEBMJNEE, object BPNAMLNEDMJ)
	{
		Type pAPJDGEPNMB = ((BPNAMLNEDMJ == null) ? typeof(object) : BPNAMLNEDMJ.GetType());
		string nDAHIIHABME = string.Format("[{0},{1}]", JFDBEBMJNEE, (BPNAMLNEDMJ == null) ? "NULL" : BPNAMLNEDMJ.ToString());
		return DebugView.DBHKJCPNMLM(transform, nDAHIIHABME, BPNAMLNEDMJ, pAPJDGEPNMB);
	}
}
