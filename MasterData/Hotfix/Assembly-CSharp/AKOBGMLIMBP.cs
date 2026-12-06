using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF.DarKov;

public sealed class AKOBGMLIMBP
{
	public class PNKKDCJACJO
	{
		public float OLIAOIICBLK = 1f;

		public float CDHIALDMMLC = 1f;
	}

	private readonly IEANCIBLDBM DNCPDCJEAIG;

	public global::CPFGEBAMIBM<KPNIDJECOML, float> JBMKEDFNHAL = new global::CPFGEBAMIBM<KPNIDJECOML, float>();

	public global::GENBBHIBOKB<KPNIDJECOML> BECGPGAINKJ = new global::GENBBHIBOKB<KPNIDJECOML>();

	[CompilerGenerated]
	private float ELHCJANMCNI__BackingField = 4f;

	[CompilerGenerated]
	private float PHOEDDIJIPG__BackingField = 1f;

	private Dictionary<KPNIDJECOML, PNKKDCJACJO> PFGMIDEFFHM = new Dictionary<KPNIDJECOML, PNKKDCJACJO>
	{
		{
			KPNIDJECOML.AimWalkSpeed,
			new PNKKDCJACJO
			{
				OLIAOIICBLK = 1f,
				CDHIALDMMLC = 1f
			}
		},
		{
			KPNIDJECOML.HipFireMoveSpeed,
			new PNKKDCJACJO
			{
				OLIAOIICBLK = 1f,
				CDHIALDMMLC = 1f
			}
		},
		{
			KPNIDJECOML.RunSpeed,
			new PNKKDCJACJO
			{
				OLIAOIICBLK = 1f,
				CDHIALDMMLC = 1f
			}
		},
		{
			KPNIDJECOML.RollSpeed,
			new PNKKDCJACJO
			{
				OLIAOIICBLK = 1f,
				CDHIALDMMLC = 1f
			}
		},
		{
			KPNIDJECOML.WalkSpeed,
			new PNKKDCJACJO
			{
				OLIAOIICBLK = 1f,
				CDHIALDMMLC = 1f
			}
		}
	};

	private static readonly Dictionary<KPNIDJECOML, float> LGMOCLAOMHL = new Dictionary<KPNIDJECOML, float>
	{
		{
			KPNIDJECOML.RunSpeed,
			4.5f
		},
		{
			KPNIDJECOML.WalkSpeed,
			2.5f
		},
		{
			KPNIDJECOML.HipFireMoveSpeed,
			2.5f
		},
		{
			KPNIDJECOML.AimWalkSpeed,
			1f
		}
	};

	private static readonly Dictionary<KPNIDJECOML, float> NBNIHPMPINP = new Dictionary<KPNIDJECOML, float>
	{
		{
			KPNIDJECOML.RunSpeed,
			5.5f
		},
		{
			KPNIDJECOML.WalkSpeed,
			3.5f
		},
		{
			KPNIDJECOML.HipFireMoveSpeed,
			2.6f
		},
		{
			KPNIDJECOML.AimWalkSpeed,
			1f
		}
	};

	private Dictionary<KPNIDJECOML, float> AKMJFIJNKJC = NBNIHPMPINP;

	private KPNIDJECOML HKBDDBHECIP;

	public float IJNKMELAMPO
	{
		[CompilerGenerated]
		get
		{
			return ELHCJANMCNI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ELHCJANMCNI__BackingField = value;
		}
	}

	public float OACGCJKMEEC
	{
		[CompilerGenerated]
		get
		{
			return PHOEDDIJIPG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PHOEDDIJIPG__BackingField = value;
		}
	}

	public float IGKCCNFAFAI(KPNIDJECOML PAPJDGEPNMB, bool OKFKHHKNNLK = true)
	{
		DMKADGNKAHF dMKADGNKAHF = DNCPDCJEAIG.GMBACJEEACH<DMKADGNKAHF>();
		if (dMKADGNKAHF == null)
		{
			return 1f;
		}
		int num = dMKADGNKAHF.JOKJKBCBJAG((int)PAPJDGEPNMB);
		if ((num <= 0) & OKFKHHKNNLK)
		{
			num = 400;
		}
		float num2 = (float)num * 0.01f;
		if (PAPJDGEPNMB == KPNIDJECOML.AimWalkSpeed || PAPJDGEPNMB == KPNIDJECOML.HipFireMoveSpeed || PAPJDGEPNMB == KPNIDJECOML.WalkSpeed || PAPJDGEPNMB == KPNIDJECOML.RunSpeed)
		{
			int num3 = dMKADGNKAHF.JOKJKBCBJAG(5030);
			num2 *= 1f + (float)num3 / 1000f;
		}
		return num2;
	}

	public void CIAGCLGJMGL(KPNIDJECOML PAPJDGEPNMB, float JCDMJAEPNAI)
	{
		float oLIAOIICBLK = CGEMHMDNGBH.LACLIAFNBKE(JCDMJAEPNAI, 0f, 3f);
		PFGMIDEFFHM.get_Item(PAPJDGEPNMB).OLIAOIICBLK = oLIAOIICBLK;
		EAJJFPIGFEP();
	}

	public void ECKOHKBDCEF(bool CPNGMBHGBEI)
	{
		AKMJFIJNKJC = (CPNGMBHGBEI ? NBNIHPMPINP : LGMOCLAOMHL);
	}

	public float OPPPPAMPPKM()
	{
		return IJNKMELAMPO * OACGCJKMEEC;
	}

	private float HBIPMHDNDGO(KPNIDJECOML PAPJDGEPNMB)
	{
		float num = ICFAABJGNBD(PAPJDGEPNMB);
		if (num <= 0f)
		{
			if (!PFGMIDEFFHM.TryGetValue(PAPJDGEPNMB, out var value))
			{
				return 1f;
			}
			return value.CDHIALDMMLC;
		}
		DMKADGNKAHF dMKADGNKAHF = DNCPDCJEAIG.GMBACJEEACH<DMKADGNKAHF>();
		if (dMKADGNKAHF == null)
		{
			if (!PFGMIDEFFHM.TryGetValue(PAPJDGEPNMB, out var value2))
			{
				return 1f;
			}
			return value2.CDHIALDMMLC;
		}
		return IGKCCNFAFAI(PAPJDGEPNMB) / num;
	}

	public void CNPEMHHPGEP(KPNIDJECOML PAPJDGEPNMB, float NLEPJEHDPIN)
	{
		PFGMIDEFFHM.get_Item(PAPJDGEPNMB).CDHIALDMMLC = CGEMHMDNGBH.LACLIAFNBKE(NLEPJEHDPIN, 0f, 3f);
		CEBNFNIGIFL(PAPJDGEPNMB);
	}

	public AKOBGMLIMBP(IEANCIBLDBM AGFOOEIJDHF)
	{
		DNCPDCJEAIG = AGFOOEIJDHF;
		BECGPGAINKJ.GGDKMMHHCFG(KPNIDJECOML.WalkSpeed, 40);
		BECGPGAINKJ.GGDKMMHHCFG(KPNIDJECOML.HipFireMoveSpeed, 50);
		BECGPGAINKJ.GGDKMMHHCFG(KPNIDJECOML.AimWalkSpeed, 60);
		BECGPGAINKJ.GGDKMMHHCFG(KPNIDJECOML.RunSpeed, 80);
		BECGPGAINKJ.GGDKMMHHCFG(KPNIDJECOML.RollSpeed, 100);
	}

	public void DDFFPKBKAHM(KPNIDJECOML PAPJDGEPNMB)
	{
		BECGPGAINKJ.DDFFPKBKAHM(PAPJDGEPNMB);
		EAJJFPIGFEP();
	}

	public float OFBFKJNBMNL(bool OKFKHHKNNLK = true)
	{
		KPNIDJECOML pAPJDGEPNMB = ((HKBDDBHECIP == KPNIDJECOML.None) ? EFLDMKLOFGB() : HKBDDBHECIP);
		return FKGIGCJNAPH(pAPJDGEPNMB, OKFKHHKNNLK);
	}

	public void ONENHJODJED(int KJIHJJBIAOP)
	{
		if (LDFGKHPGFGK(KJIHJJBIAOP))
		{
			EAJJFPIGFEP();
		}
	}

	public float NCLAJCGCFHB(KPNIDJECOML PAPJDGEPNMB)
	{
		float num = DarKovPlayerGM.IAMABCBLOIB();
		if (!PFGMIDEFFHM.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return num;
		}
		float num2 = ((ICFAABJGNBD(PAPJDGEPNMB) > 0f) ? CGEMHMDNGBH.LACLIAFNBKE(HBIPMHDNDGO(PAPJDGEPNMB), 0f, 3f) : value.CDHIALDMMLC);
		return value.OLIAOIICBLK * num2 * num;
	}

	public float KIAHHEOGDNH(KPNIDJECOML PAPJDGEPNMB)
	{
		return PFGMIDEFFHM.get_Item(PAPJDGEPNMB).OLIAOIICBLK;
	}

	public void GGDDHHCENAK(KPNIDJECOML PAPJDGEPNMB)
	{
		CNPEMHHPGEP(PAPJDGEPNMB, HBIPMHDNDGO(PAPJDGEPNMB));
	}

	public float FKGIGCJNAPH(KPNIDJECOML PAPJDGEPNMB, bool OKFKHHKNNLK = true)
	{
		if (DNCPDCJEAIG.GMBACJEEACH<DMKADGNKAHF>() == null)
		{
			return 1f;
		}
		float num = IGKCCNFAFAI(PAPJDGEPNMB, OKFKHHKNNLK);
		if (PFGMIDEFFHM.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return value.OLIAOIICBLK * num;
		}
		return num;
	}

	private void EAJJFPIGFEP()
	{
		KPNIDJECOML pAPJDGEPNMB = EFLDMKLOFGB();
		CNPEMHHPGEP(pAPJDGEPNMB, HBIPMHDNDGO(pAPJDGEPNMB));
	}

	public void HHMAJHLPDKB(KPNIDJECOML PAPJDGEPNMB)
	{
		BECGPGAINKJ.HHMAJHLPDKB(PAPJDGEPNMB);
		EAJJFPIGFEP();
	}

	private void CEBNFNIGIFL(KPNIDJECOML PAPJDGEPNMB)
	{
		float num = DarKovPlayerGM.IAMABCBLOIB();
		float num2 = (PFGMIDEFFHM.TryGetValue(PAPJDGEPNMB, out var value) ? (value.OLIAOIICBLK * value.CDHIALDMMLC * num) : num);
		if (PAPJDGEPNMB != HKBDDBHECIP || !CGEMHMDNGBH.GCCFHCIBJNK(num2, OACGCJKMEEC))
		{
			HKBDDBHECIP = PAPJDGEPNMB;
			OACGCJKMEEC = num2;
			JBMKEDFNHAL.KPOBJBNKLJP(HKBDDBHECIP, OACGCJKMEEC);
		}
	}

	public KPNIDJECOML EFLDMKLOFGB()
	{
		if (BECGPGAINKJ.ECOAEPEPGDN(out var LIGNEHLDCCF))
		{
			return LIGNEHLDCCF;
		}
		return KPNIDJECOML.WalkSpeed;
	}

	private bool LDFGKHPGFGK(int KJIHJJBIAOP)
	{
		if (KJIHJJBIAOP == 5030)
		{
			return true;
		}
		foreach (KeyValuePair<KPNIDJECOML, PNKKDCJACJO> item in PFGMIDEFFHM)
		{
			if (item.Key == (KPNIDJECOML)KJIHJJBIAOP)
			{
				return true;
			}
			if (FLMECONOJPA.OBPNGLOKAIB(item.Key, out var JMJPOGNDMID) && JMJPOGNDMID == (KPNIDJECOML)KJIHJJBIAOP)
			{
				return true;
			}
		}
		return false;
	}

	public float ICFAABJGNBD(KPNIDJECOML PAPJDGEPNMB)
	{
		if (!AKMJFIJNKJC.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return 0f;
		}
		return value;
	}
}
