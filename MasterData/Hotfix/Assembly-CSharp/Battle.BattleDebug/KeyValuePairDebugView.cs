using System;
using System.Reflection;
using UnityEngine;

namespace Battle.BattleDebug;

public sealed class KeyValuePairDebugView : DebugView
{
	private const string MJIOODHJCNH = "Key";

	private const string GIJIMPFBCOH = "Value";

	private DebugView JPNLGIOGBLD;

	private DebugView LHIJGCDHJKN;

	public override void FFEPMHOEBGL()
	{
		if (KKGEHCPMFDC != null)
		{
			Type[] genericArguments = KKGEHCPMFDC.GetType().GetGenericArguments();
			Type pAPJDGEPNMB = genericArguments[0];
			Type pAPJDGEPNMB2 = genericArguments[1];
			PropertyInfo property = KKGEHCPMFDC.GetType().GetProperty("Key");
			PropertyInfo property2 = KKGEHCPMFDC.GetType().GetProperty("Value");
			object value = property.GetValue(KKGEHCPMFDC);
			object value2 = property2.GetValue(KKGEHCPMFDC);
			if (JPNLGIOGBLD != null && !object.Equals(JPNLGIOGBLD.KKGEHCPMFDC, value))
			{
				UnityEngine.Object.Destroy(JPNLGIOGBLD);
			}
			if (JPNLGIOGBLD == null)
			{
				JPNLGIOGBLD = DBHKJCPNMLM(value, pAPJDGEPNMB);
			}
			if (LHIJGCDHJKN != null && !object.Equals(LHIJGCDHJKN.KKGEHCPMFDC, value2))
			{
				UnityEngine.Object.Destroy(LHIJGCDHJKN);
			}
			if (LHIJGCDHJKN == null)
			{
				LHIJGCDHJKN = DBHKJCPNMLM(value2, pAPJDGEPNMB2);
			}
			gameObject.name = $"KeyValuePair[{JPNLGIOGBLD.name},{LHIJGCDHJKN.name}]";
		}
	}

	private DebugView DBHKJCPNMLM(object BPNAMLNEDMJ, Type PAPJDGEPNMB)
	{
		Type pAPJDGEPNMB = ((BPNAMLNEDMJ == null) ? PAPJDGEPNMB : BPNAMLNEDMJ.GetType());
		return DebugView.DBHKJCPNMLM(transform, (BPNAMLNEDMJ == null) ? "NULL" : BPNAMLNEDMJ.ToString(), BPNAMLNEDMJ, pAPJDGEPNMB);
	}
}
