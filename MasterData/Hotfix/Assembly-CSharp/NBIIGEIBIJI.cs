using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using XLua.LuaUiBind;

public class NBIIGEIBIJI
{
	private readonly List<COHKDBEIIOP> EGJCCLHJHCE = new List<COHKDBEIIOP>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild KEGFGDEJHLI;

	public IReadOnlyList<COHKDBEIIOP> GMAFMPBCFDO => EGJCCLHJHCE;

	public NBIIGEIBIJI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		if (!(KEGFGDEJHLI == null))
		{
			Transform childItem = KEGFGDEJHLI.childItem;
			if (childItem != null)
			{
				childItem.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			KEGFGDEJHLI.PNIJEOPHBEE();
			EGJCCLHJHCE.Clear();
		}
	}

	public void MKDIAKHFBIM(IList<uint> EGEPAPIPAOE, IList<int> GPGIEEMPIEN, Action<MHJIIPMGNOD.JEAMNEOFEDK, COHKDBEIIOP> ALFDBHLGEPB)
	{
		EGJCCLHJHCE.Clear();
		if (KEGFGDEJHLI == null)
		{
			return;
		}
		Transform childItem = KEGFGDEJHLI.childItem;
		if (childItem != null)
		{
			childItem.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		KEGFGDEJHLI.PNIJEOPHBEE();
		if (EGEPAPIPAOE == null || GPGIEEMPIEN == null)
		{
			return;
		}
		int num = ((EGEPAPIPAOE.Count < GPGIEEMPIEN.Count) ? EGEPAPIPAOE.Count : GPGIEEMPIEN.Count);
		for (int i = 0; i < num; i++)
		{
			GDHAKPPDOJN cBJNHMPKKCN = Singleton<MHJIIPMGNOD>.Instance.EGMHLHNBHIH(EGEPAPIPAOE.get_Item(i));
			Transform transform = KEGFGDEJHLI.JBJILGPFMHJ();
			if (!(transform == null) && !(transform == childItem))
			{
				COHKDBEIIOP cOHKDBEIIOP = new COHKDBEIIOP(transform);
				cOHKDBEIIOP.PKBKGFGNFBL(cBJNHMPKKCN, GPGIEEMPIEN.get_Item(i), ALFDBHLGEPB);
				EGJCCLHJHCE.Add(cOHKDBEIIOP);
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KEGFGDEJHLI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpWeapon");
	}

	public void MKDIAKHFBIM(Action<MHJIIPMGNOD.JEAMNEOFEDK, COHKDBEIIOP> ALFDBHLGEPB)
	{
		EGJCCLHJHCE.Clear();
		if (KEGFGDEJHLI == null)
		{
			return;
		}
		Transform childItem = KEGFGDEJHLI.childItem;
		if (childItem != null)
		{
			childItem.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		KEGFGDEJHLI.PNIJEOPHBEE();
		int num = Singleton<LOFJLNJOJHC>.Instance.HKBCLHLLPBK();
		for (int i = 0; i < num; i++)
		{
			uint gLMHFKJLMDP = Singleton<LOFJLNJOJHC>.Instance.KFALPNKGFOK(i);
			if (Singleton<MHJIIPMGNOD>.Instance.EFJDBPHBNPF(gLMHFKJLMDP))
			{
				GDHAKPPDOJN cBJNHMPKKCN = Singleton<MHJIIPMGNOD>.Instance.EGMHLHNBHIH(gLMHFKJLMDP);
				Transform transform = KEGFGDEJHLI.JBJILGPFMHJ();
				if (!(transform == null) && !(transform == childItem))
				{
					COHKDBEIIOP cOHKDBEIIOP = new COHKDBEIIOP(transform);
					cOHKDBEIIOP.PKBKGFGNFBL(cBJNHMPKKCN, ALFDBHLGEPB);
					EGJCCLHJHCE.Add(cOHKDBEIIOP);
				}
			}
		}
	}
}
