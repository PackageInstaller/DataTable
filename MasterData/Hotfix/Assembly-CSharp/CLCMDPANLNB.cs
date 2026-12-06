using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;

public class CLCMDPANLNB : KHCMNEHDGJD
{
	private int DHHLPEDLIHE = 20;

	protected override uint PIKKLLGDAFK
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		NKAFFMHLHAB nKAFFMHLHAB = PMGAGIDNAGL();
		MHCKECCEIAH.DCCGIKDBLPO(nKAFFMHLHAB.FKGAHLLLEMA()).onClick = BBHGCOOAMNI;
		MHCKECCEIAH.DCCGIKDBLPO(nKAFFMHLHAB.EMPLBADLALA()).onClick = PANHLIEDGOG;
		HDCMMFHNICG hDCMMFHNICG = JKIJKMAJNAP();
		hDCMMFHNICG.KNFEPFFHNOO(JDNFHBNNDNG);
		hDCMMFHNICG.HBGGBLLJILB(KDOPFCJLLKE.BFMHOFDBAFJ(AIDCPJEOOBB.AutoDismantleModStageMod));
	}

	private bool GDJPJPKHPOA()
	{
		Dictionary<int, int> jPFCMHEDDEJ = NIPHBMMBNAJ();
		int num = DHHLPEDLIHE;
		List<double> list = Singleton<FMGKANMIAHD>.Instance.NCGIPKFDEIC(PIKKLLGDAFK);
		if (list.Count > 0)
		{
			double num2 = list.get_Item(0);
			num += (int)Math.Ceiling(num2 * (double)num);
		}
		if (Singleton<KPCJJPMADCP>.Instance.LKHHJPNPPCF(jPFCMHEDDEJ, num))
		{
			return true;
		}
		return false;
	}

	private void FOGBMLBKBPJ()
	{
		NKAFFMHLHAB nKAFFMHLHAB = PMGAGIDNAGL();
		if (!Singleton<KPCJJPMADCP>.Instance.PPDCBHLDMGC(nKAFFMHLHAB.PLIAKPIMEOB) || (nKAFFMHLHAB.CEJAEOFNJHI.HFECNFHCGGM != 0 && !Singleton<KPCJJPMADCP>.Instance.MIBOCMEPHAL(1, (int)nKAFFMHLHAB.CEJAEOFNJHI.HFECNFHCGGM)))
		{
			return;
		}
		if (!Singleton<KPCJJPMADCP>.Instance.BDBJILMGCHD(nKAFFMHLHAB.PLIAKPIMEOB.KLAEPHABIBA))
		{
			Singleton<KPCJJPMADCP>.Instance.AHNOCEECOBO();
		}
		else
		{
			if (GDJPJPKHPOA())
			{
				return;
			}
			int num = BNGMAKOMKFF.LLICKODCKHF;
			int count = Singleton<IDIKFEAIMIJ>.Instance.MJFCICCOCEB().Count;
			uint val = (uint)Math.Floor(((float)num * 1f - (float)count) / (float)DHHLPEDLIHE);
			uint val2 = LKPKEOCIFAI.HJEOEEHIBHG.BEJGOEOCMBD;
			val = Math.Min(val, val2);
			if (nKAFFMHLHAB.EKPJIMJCPIE.EPPPNGBJNCB == 1)
			{
				OBNDPEFMLBD oBNDPEFMLBD = PHCIBPKGEAC.KNKAEPAFCLG().FJMJPJOFKKC();
				List<NKAFFMHLHAB.JHDACHCDNFJ> list = new List<NKAFFMHLHAB.JHDACHCDNFJ>();
				foreach (KeyValuePair<uint, uint> item in nKAFFMHLHAB.PLIAKPIMEOB.POADAGNMMJL)
				{
					list.Add(new NKAFFMHLHAB.JHDACHCDNFJ
					{
						HFECNFHCGGM = item.Key,
						PLOJGEPEHHL = item.Value
					});
				}
				DOLPMHKEJOG lCHDHKPOFMB = new DOLPMHKEJOG
				{
					AFFLNOMFHNL = oBNDPEFMLBD.IHCHOJFOAAJ,
					BFJLACHNEHM = 101u,
					BLEDKJHAPGF = nKAFFMHLHAB.PLIAKPIMEOB.KLAEPHABIBA,
					EAJGLEGANGJ = val,
					KOAAPPJINJD = list,
					NBHOHNEKLBL = nKAFFMHLHAB.EKPJIMJCPIE.ADJBNPIFEKD,
					JBEFJPCGBIH = new JBNFFGCBAOE
					{
						NLDIEBOKMDP = NIPHBMMBNAJ(),
						INPCNDCGKEN = DHHLPEDLIHE,
						JOFKANPGNHN = IPJEBGDPLAL.WeaponModStage
					}
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISimCombatWeaponModWishRaidDialog, lCHDHKPOFMB);
			}
			else
			{
				nKAFFMHLHAB.BBHGCOOAMNI();
			}
		}
	}

	private void BBHGCOOAMNI(GameObject PJIBLJBPEAO)
	{
		if (PMGAGIDNAGL().LOOPKCCBAGD() && Singleton<FMGKANMIAHD>.Instance.PPHLOBDACBC())
		{
			MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(260178), HOMJKCMHFCE.OEFJKLGKDEC(260179), (object BPHHALPPCME) =>
			{
				FOGBMLBKBPJ();
			});
		}
		else
		{
			FOGBMLBKBPJ();
		}
	}

	private void JDNFHBNNDNG(GameObject PJIBLJBPEAO)
	{
		KDOPFCJLLKE.AFALAMAANEE(AIDCPJEOOBB.AutoDismantleModStageMod);
		JKIJKMAJNAP().HBGGBLLJILB(GIPKNPHAONB: false);
		MEPFOFNKFPN.NHMMDPMDIAK lCHDHKPOFMB = new MEPFOFNKFPN.NHMMDPMDIAK
		{
			OBOGOAAHKME = AIDCPJEOOBB.AutoDismantleModStageMod
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISimCombatComPartDialog, lCHDHKPOFMB);
	}

	public CLCMDPANLNB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
	}

	[CompilerGenerated]
	private void HILDFNKMNOL(object BPHHALPPCME)
	{
		HJADLDPFNHP();
	}

	private Dictionary<int, int> NIPHBMMBNAJ()
	{
		NKAFFMHLHAB nKAFFMHLHAB = PMGAGIDNAGL();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (nKAFFMHLHAB.HEOPFJGPCCJ())
		{
			foreach (KeyValuePair<uint, uint> item in nKAFFMHLHAB.PLIAKPIMEOB.DFIPPKOLGFJ)
			{
				int key = (int)item.Key;
				int value = (int)item.Value;
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, 0);
				}
				dictionary.get_Item(key) += value;
			}
		}
		MapField<uint, uint> mapField = nKAFFMHLHAB.PLIAKPIMEOB.POADAGNMMJL;
		if (mapField.Count > 0)
		{
			foreach (KeyValuePair<uint, uint> item2 in mapField)
			{
				int key2 = (int)item2.Key;
				int value2 = (int)item2.Value;
				if (!dictionary.ContainsKey(key2))
				{
					dictionary.Add(key2, 0);
				}
				dictionary.get_Item(key2) += value2;
			}
		}
		return dictionary;
	}

	private void PANHLIEDGOG(GameObject PJIBLJBPEAO)
	{
		if (PMGAGIDNAGL().LOOPKCCBAGD() && Singleton<FMGKANMIAHD>.Instance.PPHLOBDACBC())
		{
			MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(260178), HOMJKCMHFCE.OEFJKLGKDEC(260179), (object BPHHALPPCME) =>
			{
				HJADLDPFNHP();
			});
		}
		else
		{
			HJADLDPFNHP();
		}
	}

	private void HJADLDPFNHP()
	{
		if (!GDJPJPKHPOA())
		{
			NKAFFMHLHAB nKAFFMHLHAB = PMGAGIDNAGL();
			if (nKAFFMHLHAB.EKPJIMJCPIE.EPPPNGBJNCB == 1)
			{
				ANCMFFHOLOH lCHDHKPOFMB = new ANCMFFHOLOH
				{
					BJHIGAPDGBP = PHCIBPKGEAC.KNKAEPAFCLG().FJMJPJOFKKC().IHCHOJFOAAJ,
					BHHGAOODPKH = nKAFFMHLHAB.PANHLIEDGOG
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISimCombatWeaponModWishDialog, lCHDHKPOFMB);
			}
			else
			{
				nKAFFMHLHAB.PANHLIEDGOG();
			}
		}
	}

	[CompilerGenerated]
	private void KABFGCCOMAH(object BPHHALPPCME)
	{
		FOGBMLBKBPJ();
	}
}
