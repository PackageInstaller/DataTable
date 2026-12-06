using System;
using System.Collections.Generic;
using UnityEngine;

public class JMOBNGKNFPJ : MCKDKOLAOEB.ANINKHPPHEN
{
	private List<DebugSwitchToggle> BMFOBOLHOIO;

	private Vector2 DLIPHIOOBHI = Vector2.zero;

	public override void CGECMKLPJAO()
	{
		EBCNKEFEGNE[] array = (EBCNKEFEGNE[])Enum.GetValues(typeof(EBCNKEFEGNE));
		List<DebugSwitchToggle> list = new List<DebugSwitchToggle>();
		for (int i = 0; i < array.Length; i++)
		{
			DebugSwitchToggle item = new DebugSwitchToggle(array[i]);
			list.Add(item);
		}
		BMFOBOLHOIO = list;
	}

	public override DCLOFOAMGCK NMPNBBMHDNH()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	private void FIBGMFMLCLE(DebugSwitchToggle BNPBMFCMPDL)
	{
		EBCNKEFEGNE order = (EBCNKEFEGNE)BNPBMFCMPDL.Order;
		bool flag = DebugCenter.Instance.FMHDOCKNKHF((EBCNKEFEGNE)BNPBMFCMPDL.Order);
		GUI.contentColor = (flag ? Color.cyan : Color.white);
		bool flag2 = GUILayout.Toggle(flag, BNPBMFCMPDL.NFOHNMBCPAM());
		if (flag2 != flag)
		{
			DebugCenter.Instance.GGKJCGLJEKO(order, flag2);
		}
	}

	public JMOBNGKNFPJ(MCKDKOLAOEB NAKDHOEPBKA)
		: base(NAKDHOEPBKA)
	{
	}

	public override void LJBAPOOLLCD()
	{
		DLIPHIOOBHI = GUILayout.BeginScrollView(DLIPHIOOBHI);
		if (BMFOBOLHOIO != null)
		{
			foreach (DebugSwitchToggle item in BMFOBOLHOIO)
			{
				FIBGMFMLCLE(item);
			}
		}
		GUILayout.EndScrollView();
	}
}
