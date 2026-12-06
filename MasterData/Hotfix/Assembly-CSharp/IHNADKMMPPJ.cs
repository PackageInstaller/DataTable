using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class IHNADKMMPPJ
{
	public const string GDIPGPKJAMK = "CamerEffectManager";

	private List<IALDMMBIMPE> OMMCHACEAKJ = new List<IALDMMBIMPE>();

	private GameObject EANLGNOHIBE;

	private Camera NKAPEHMHMDB;

	private Transform BNKKGKABIJO;

	private Dictionary<uint, LIFJEFBPDHB> GNDAKPCOMLJ = new Dictionary<uint, LIFJEFBPDHB>();

	private NEPPGPOMMPF KGFMDGCOLKB;

	public void BEBHDFJHILB()
	{
		for (int i = 0; i < OMMCHACEAKJ.Count; i++)
		{
			OMMCHACEAKJ.get_Item(i).ILLIIPANEOH();
		}
	}

	public void FNOGPLNEJPO()
	{
		for (int i = 0; i < OMMCHACEAKJ.Count; i++)
		{
			OMMCHACEAKJ.get_Item(i).FNOGPLNEJPO();
		}
	}

	public void Update()
	{
		for (int i = 0; i < OMMCHACEAKJ.Count; i++)
		{
			OMMCHACEAKJ.get_Item(i).Update();
		}
	}

	private void CPGFDJNFELF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NEPPGPOMMPF nEPPGPOMMPF = null;
		foreach (IALDMMBIMPE item in OMMCHACEAKJ)
		{
			if (item is NEPPGPOMMPF nEPPGPOMMPF2)
			{
				nEPPGPOMMPF = nEPPGPOMMPF2;
				break;
			}
		}
		if (nEPPGPOMMPF != null)
		{
			nEPPGPOMMPF.FKBEHNIDJED();
			OMMCHACEAKJ.Remove(nEPPGPOMMPF);
		}
	}

	private void PLEIMMMNHJL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA != null && DKMPBDOFJNA.NGKDJOAJPGD != null && DKMPBDOFJNA.NGKDJOAJPGD is global::IEOFLKGMMCH<int> { EIJHCFIFEOE: var jJDBINEHHEK })
		{
			KGFMDGCOLKB.LGPDNKBIGDL(jJDBINEHHEK);
		}
	}

	public void KBJEEOMGKAI()
	{
		for (int i = 0; i < OMMCHACEAKJ.Count; i++)
		{
			OMMCHACEAKJ.get_Item(i).KBJEEOMGKAI();
		}
	}

	public void NPDMGKJOMDO()
	{
		NKAPEHMHMDB = NKKIJGDCLGA.NKAPEHMHMDB;
		BNKKGKABIJO = NKAPEHMHMDB.transform.Find("MainCameraEffectRoot");
		ICGIBJMKKJL.IIKAEJAGLLB(BNKKGKABIJO != null, "请确认MainCamera下是否存在MainCameraEffectRoot节点！");
		EANLGNOHIBE = INEMMMDIKIL.JOJECJKDEOF(NKAPEHMHMDB.transform.parent.gameObject, "CamerEffectManager");
		OMMCHACEAKJ.Add(new PJEPAAIAIOC(EANLGNOHIBE));
		OMMCHACEAKJ.Add(new PJGNEKBDHJO(EANLGNOHIBE));
		OMMCHACEAKJ.Add(new EKLCIJIBLLP(EANLGNOHIBE));
		KGFMDGCOLKB = new NEPPGPOMMPF(BNKKGKABIJO.gameObject);
		OMMCHACEAKJ.Add(KGFMDGCOLKB);
		for (int i = 0; i < OMMCHACEAKJ.Count; i++)
		{
			OMMCHACEAKJ.get_Item(i).NPDMGKJOMDO();
		}
		Singleton<MessageSystemEx>.Instance.AddListener(1000046u, IPEFJJPNBNC);
		Singleton<MessageSystemEx>.Instance.AddListener(1000048u, ONBLLOCBDPL);
		Singleton<MessageSystemEx>.Instance.AddListener(110050u, CPGFDJNFELF);
		Singleton<MessageSystemEx>.Instance.AddListener(301057u, KHLJJEIMEFB);
		Singleton<MessageSystemEx>.Instance.AddListener(301058u, DPMAMMIAMKN);
		Singleton<MessageSystemEx>.Instance.AddListener(1000076u, PLEIMMMNHJL);
	}

	private void KHLJJEIMEFB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		for (int i = 0; i < OMMCHACEAKJ.Count; i++)
		{
			OMMCHACEAKJ.get_Item(i).NOLMECCPLIG();
		}
	}

	private void ONBLLOCBDPL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint key = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		if (GNDAKPCOMLJ.TryGetValue(key, out var value))
		{
			value.DKGOMEIOOGF();
		}
	}

	private void DPMAMMIAMKN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		for (int i = 0; i < OMMCHACEAKJ.Count; i++)
		{
			OMMCHACEAKJ.get_Item(i).PBBBAHIOAJB();
		}
	}

	public void FKBEHNIDJED()
	{
		for (int i = 0; i < OMMCHACEAKJ.Count; i++)
		{
			OMMCHACEAKJ.get_Item(i).FKBEHNIDJED();
		}
		OMMCHACEAKJ.Clear();
		GNDAKPCOMLJ.Clear();
		NKAPEHMHMDB = null;
		KGFMDGCOLKB = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000046u, IPEFJJPNBNC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000048u, ONBLLOCBDPL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110050u, CPGFDJNFELF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301057u, KHLJJEIMEFB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301058u, DPMAMMIAMKN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000076u, PLEIMMMNHJL);
	}

	private void IPEFJJPNBNC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA != null && DKMPBDOFJNA.NGKDJOAJPGD != null && DKMPBDOFJNA.NGKDJOAJPGD is global::HBACLKNINLB<uint, List<IKPMJFDLGPG>> hBACLKNINLB)
		{
			if (!GNDAKPCOMLJ.TryGetValue(hBACLKNINLB.EIJHCFIFEOE, out var value))
			{
				value = new LIFJEFBPDHB(hBACLKNINLB.EIJHCFIFEOE, BNKKGKABIJO.gameObject, EANLGNOHIBE);
				GNDAKPCOMLJ.Add(hBACLKNINLB.EIJHCFIFEOE, value);
				OMMCHACEAKJ.Add(value);
				value.NPDMGKJOMDO();
			}
			value.JJJECMIPOME(hBACLKNINLB.MOMDNMIEKKE, LAPECPONGPF: true);
		}
	}
}
