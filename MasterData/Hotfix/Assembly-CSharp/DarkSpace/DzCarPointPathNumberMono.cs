using System.Collections.Generic;
using UnityEngine;

namespace DarkSpace;

public class DzCarPointPathNumberMono : AbsDarkSyncMono
{
	[SerializeField]
	private List<GameObject> lineNumberList;

	[SerializeField]
	private List<GameObject> disableLineNumberList;

	private const float JMKGPNKDPLC = 2f;

	private const float PBAONIKKLCH = 0.01f;

	public unsafe DzCarPointPathNumberMono()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(ushort*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xEC*/;
	}

	public void KEOGBGJAECA(AEJCGNPMFAO ANBICDCOCFN, List<uint> EFENBOJFDOD)
	{
		for (int i = 0; i < lineNumberList.Count; i++)
		{
			if (EFENBOJFDOD.Count > i)
			{
				Vector3 vector = DMAIBPDOCDD.JOFCDBFLMNO.CMDBLAMBGPC.MKDMIICFNMN(ANBICDCOCFN, EFENBOJFDOD.get_Item(i));
				if (ANBICDCOCFN.OCJPLHHBJCB.TryGetValue(EFENBOJFDOD.get_Item(i), out var value))
				{
					bool flag = value.LNHHOGOKAGA != ODDNKIGFOIL.Disable || value.ALJOHLEBOEC != ODDNKIGFOIL.Disable;
					lineNumberList.get_Item(i).SetActive(flag);
					disableLineNumberList.get_Item(i).SetActive(!flag);
				}
				Vector3 localPosition = vector * 2f + Vector3.up * 0.01f;
				lineNumberList.get_Item(i).transform.localPosition = localPosition;
				disableLineNumberList.get_Item(i).transform.localPosition = localPosition;
			}
			else
			{
				lineNumberList.get_Item(i).gameObject.SetActive(value: false);
				disableLineNumberList.get_Item(i).gameObject.SetActive(value: false);
			}
		}
	}
}
