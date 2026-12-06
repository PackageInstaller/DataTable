using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class GLFHNJMOHEG
{
	private AddSlotItem AONJIOIEOGI;

	private IKJFANAPMMB AKOPIEPIMGE;

	private PABHHEEENIF OEPBHEAHFAF;

	private static readonly (string label, EGLFEHPMGPN kind)[] DNAPNPPMLHI = new (string, EGLFEHPMGPN)[5]
	{
		("非机关小怪随机", EGLFEHPMGPN.NonGimmickMob),
		("全小怪随机", EGLFEHPMGPN.AllMob),
		("全精英随机", EGLFEHPMGPN.AllElite),
		("非首领随机", EGLFEHPMGPN.NonBoss),
		("全BOSS随机", EGLFEHPMGPN.AllBoss)
	};

	private static readonly List<string> FMFIDHHIPAD = new List<string> { "随机人型" };

	private static readonly List<string> GBBFDALFHAO = OECEJHDFHOH();

	public event Action<IMKDEHOBAJP> FAIMFLDDOKJ;

	public event Action<string> LBPGFJLBGBN;

	public event Action FIFBFPLLPAE;

	public event Action KCGMMONDBLL;

	public void HONDOEGBPHO(AddSlotItem IKFCINNHCCG, Transform IIFIBOFAFIE)
	{
		AONJIOIEOGI = UnityEngine.Object.Instantiate(IKFCINNHCCG, IIFIBOFAFIE);
		AONJIOIEOGI.ADGMCEJMAJB += ALAPPMHPMLI;
		AONJIOIEOGI.NBBKDIKCBIP += EELEPKANKPH;
		AONJIOIEOGI.NIGLGDGPMLG += ABIKLHBLECD;
		AONJIOIEOGI.HMIJALIIJJB += () =>
		{
			FIFBFPLLPAE?.Invoke();
		};
		AONJIOIEOGI.CLLKBKMDIIK += () =>
		{
			KCGMMONDBLL?.Invoke();
		};
		ALAPPMHPMLI();
		AONJIOIEOGI.NBOILJEKBNC();
	}

	public void MOLKNMPJEEP<T>(PABHHEEENIF KAAFGNGLFGL, T BPJBHHNONGH) where T : IKJFANAPMMB
	{
		AKOPIEPIMGE = BPJBHHNONGH;
		OEPBHEAHFAF = KAAFGNGLFGL;
		DEFAKNCGPGO(KAAFGNGLFGL);
		CNJLIHDNMLG(KAAFGNGLFGL, (int)BPJBHHNONGH.HOLICCINOFK);
	}

	[CompilerGenerated]
	private void GPLMGPBFDFL()
	{
		FIFBFPLLPAE?.Invoke();
	}

	private void EELEPKANKPH()
	{
		if (!uint.TryParse(AONJIOIEOGI.LMHEICNGPOJ, out var result) || result == 0)
		{
			LBPGFJLBGBN?.Invoke("ID必须为大于0的数字");
			return;
		}
		FAIMFLDDOKJ?.Invoke(new IMKDEHOBAJP
		{
			OMLNPAOMJBO = true,
			KAAFGNGLFGL = ((AONJIOIEOGI.GNMALGIKFIL != 0) ? PABHHEEENIF.Enemy : PABHHEEENIF.Gun),
			HOLICCINOFK = result
		});
		AONJIOIEOGI.LMHEICNGPOJ = "";
	}

	public void DEFAKNCGPGO(PABHHEEENIF KAAFGNGLFGL)
	{
		AONJIOIEOGI.JMDIALODANB((KAAFGNGLFGL != PABHHEEENIF.Gun) ? 1 : 0);
		ALAPPMHPMLI();
	}

	private void ABIKLHBLECD()
	{
		EGLFEHPMGPN dHCCAJIOBCG = ((AONJIOIEOGI.GNMALGIKFIL == 0) ? EGLFEHPMGPN.RandomGunit : DNAPNPPMLHI[AONJIOIEOGI.PFMGJOGLJEA].kind);
		FAIMFLDDOKJ?.Invoke(new IMKDEHOBAJP
		{
			OMLNPAOMJBO = false,
			KAAFGNGLFGL = ((AONJIOIEOGI.GNMALGIKFIL != 0) ? PABHHEEENIF.Enemy : PABHHEEENIF.Gun),
			DHCCAJIOBCG = dHCCAJIOBCG
		});
	}

	private void ALAPPMHPMLI()
	{
		AONJIOIEOGI.IBOKPHKMAML((AONJIOIEOGI.GNMALGIKFIL == 0) ? FMFIDHHIPAD : GBBFDALFHAO);
	}

	public void NBOILJEKBNC()
	{
		AONJIOIEOGI.NBOILJEKBNC();
		CNJLIHDNMLG(OEPBHEAHFAF, (int)((AKOPIEPIMGE != null) ? AKOPIEPIMGE.HOLICCINOFK : 0));
	}

	public void KNMDGOFFPIB(Sprite HJANMMINPGN, bool OLLHNBLLFDL, bool KHEPIPOPNGJ = false)
	{
		AONJIOIEOGI.KNMDGOFFPIB(HJANMMINPGN, OLLHNBLLFDL, KHEPIPOPNGJ);
		if (AKOPIEPIMGE != null)
		{
			CNJLIHDNMLG(AKOPIEPIMGE.KAAFGNGLFGL, (int)AKOPIEPIMGE.HOLICCINOFK);
		}
	}

	public GLFHNJMOHEG()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void IAJGDINLHBM()
	{
		KCGMMONDBLL?.Invoke();
	}

	public void CNJLIHDNMLG(PABHHEEENIF KAAFGNGLFGL, int IHCHOJFOAAJ)
	{
		AONJIOIEOGI.LKOCMKEFMHC($"{KAAFGNGLFGL}#{IHCHOJFOAAJ}");
	}

	private static List<string> OECEJHDFHOH()
	{
		List<string> list = new List<string>(DNAPNPPMLHI.Length);
		(string, EGLFEHPMGPN)[] dNAPNPPMLHI = DNAPNPPMLHI;
		for (int i = 0; i < dNAPNPPMLHI.Length; i++)
		{
			(string, EGLFEHPMGPN) tuple = dNAPNPPMLHI[i];
			list.Add(tuple.Item1);
		}
		return list;
	}
}
