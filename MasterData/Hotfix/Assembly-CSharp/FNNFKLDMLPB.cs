using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.FixedMath;
using GF2.Message;
using UnityEngine;

public class FNNFKLDMLPB : PFBMJGNNMAN
{
	public HashSet<LKLOCECGHBK> ICGGIGGCJPN = new HashSet<LKLOCECGHBK>();

	private HashSet<LKLOCECGHBK> OBANBPPEADJ = new HashSet<LKLOCECGHBK>();

	private HashSet<LKLOCECGHBK> ADAJLPPCMNI = new HashSet<LKLOCECGHBK>();

	private LOFFNBDMICK LAMKPHALNFA = new LOFFNBDMICK();

	private POAJLPBEHEC DNGLMFHKIAO;

	private PHDNKNBCDJM BFJDOBMNNHD;

	private LKLOCECGHBK JEHHPFCHCBB;

	private LKLOCECGHBK DOKGHAPKHMI;

	public override void GHPCAEGMIMN()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1000090u, NHEPOHPGMIE);
		Singleton<MessageSystemEx>.Instance.AddListener(1000092u, KNCEPGPLLFE);
	}

	private void KNCEPGPLLFE(LKLOCECGHBK BFIGOBNMNJN)
	{
		if (BFIGOBNMNJN != JEHHPFCHCBB)
		{
			if (JEHHPFCHCBB != null)
			{
				JEHHPFCHCBB.MLOGMAKDOEA(BBIDFCCAKMM: false, NMBFAHLNFFF: false);
			}
			BFIGOBNMNJN?.MLOGMAKDOEA(BBIDFCCAKMM: false, NMBFAHLNFFF: true);
			JEHHPFCHCBB = BFIGOBNMNJN;
			PJFOJFEOGOC(MCFMNDAIIJN: false, JEHHPFCHCBB);
			Singleton<MessageSystemEx>.Instance.SendMessage(1000088u, null);
		}
	}

	public bool CBBHAPFBMMP()
	{
		if (JEHHPFCHCBB != null)
		{
			return JEHHPFCHCBB.AOJBNODNNOG == BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.COAJIAIFHLN.FINOKJAEFKI;
		}
		return false;
	}

	public override void FLEEKHBILKG()
	{
	}

	public bool MGHEJEIOLDA(int FABHKIENPEK, int LMBGELDDLDF, int KNGLCNEAINC, int DHFGEJPHIFJ)
	{
		HFJBPBBKACI(FABHKIENPEK, LMBGELDDLDF);
		return MGHEJEIOLDA(KNGLCNEAINC, DHFGEJPHIFJ);
	}

	public void OAEHGLJBDPB(int FEALOGEDMCD, int PFFMBGAMNLL, bool FGGMCAFECBI = true)
	{
		int val = (int)(LKPKEOCIFAI.FNDKCHDODEH.LEGJJLGBOHC + 1);
		float num = (float)LKPKEOCIFAI.FNDKCHDODEH.KMHOFHENLKH * 0.01f;
		num *= num;
		val = Math.Min(val, 10);
		int num2 = FEALOGEDMCD - val;
		int num3 = PFFMBGAMNLL - val;
		int num4 = FEALOGEDMCD + val;
		int num5 = PFFMBGAMNLL + val;
		if (FGGMCAFECBI)
		{
			HFJBPBBKACI(FEALOGEDMCD, PFFMBGAMNLL);
		}
		int num6 = BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.COAJIAIFHLN.FINOKJAEFKI;
		HashSet<LKLOCECGHBK> aDAJLPPCMNI = ADAJLPPCMNI;
		HashSet<LKLOCECGHBK> oBANBPPEADJ = OBANBPPEADJ;
		OBANBPPEADJ = aDAJLPPCMNI;
		ADAJLPPCMNI = oBANBPPEADJ;
		for (int i = num2; i <= num4; i++)
		{
			for (int j = num3; j <= num5; j++)
			{
				if (FEALOGEDMCD != i || PFFMBGAMNLL != j)
				{
					LAMKPHALNFA?.Clear();
					if (!MGHEJEIOLDA(i, j))
					{
						continue;
					}
				}
				if (!DKJAJHIHMBN.NPNANFOCKBI(i, j, out var DLJDFEKGJJH) || DLJDFEKGJJH.FPNKNEHAJGN == null)
				{
					continue;
				}
				LKLOCECGHBK[] fPNKNEHAJGN = DLJDFEKGJJH.FPNKNEHAJGN;
				foreach (LKLOCECGHBK lKLOCECGHBK in fPNKNEHAJGN)
				{
					if (lKLOCECGHBK != null && num6 == lKLOCECGHBK.AOJBNODNNOG && !(lKLOCECGHBK.BLIKOOOLBLH() > num))
					{
						ADAJLPPCMNI.Remove(lKLOCECGHBK);
						OBANBPPEADJ.Add(lKLOCECGHBK);
						if (!ICGGIGGCJPN.Contains(lKLOCECGHBK))
						{
							lKLOCECGHBK.COCCLEAJMNK();
							ICGGIGGCJPN.Add(lKLOCECGHBK);
						}
					}
				}
			}
		}
		foreach (LKLOCECGHBK item in ADAJLPPCMNI)
		{
			if (ICGGIGGCJPN.Remove(item))
			{
				item.MMOFNLJHFOH();
			}
		}
		ADAJLPPCMNI.Clear();
	}

	public LKLOCECGHBK ECFLHPGAJCJ()
	{
		return JEHHPFCHCBB;
	}

	public bool MGHEJEIOLDA(int IJCDGPBAIMP, int GOEBPNGLAGC)
	{
		LAMKPHALNFA?.Clear();
		uint num = OEOECJDKKGM.OOMJHFMKNCA((ushort)IJCDGPBAIMP, (ushort)GOEBPNGLAGC);
		if (!DNGLMFHKIAO.AJNLBAPOCCC(num, ref LAMKPHALNFA))
		{
			return false;
		}
		if (DKJAJHIHMBN.PPPFEEDEDIK(num) != DNGLMFHKIAO.JBMIENNAJBM.PPPFEEDEDIK())
		{
			return false;
		}
		return true;
	}

	public override void NICOKPIEMHN()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000090u, NHEPOHPGMIE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000092u, KNCEPGPLLFE);
	}

	public void PJFOJFEOGOC(bool MCFMNDAIIJN, int DKINCMGAGNM, int NEPEDFJNDPD)
	{
		foreach (LKLOCECGHBK item in ICGGIGGCJPN)
		{
			if (item.GPLGLBOIBIG == DKINCMGAGNM && item.DLLLFLIJCKG == NEPEDFJNDPD)
			{
				item?.JHPBPHNNDNB(!MCFMNDAIIJN);
			}
			else
			{
				item.JHPBPHNNDNB(MCFMNDAIIJN);
			}
		}
	}

	public void PJFOJFEOGOC(bool MCFMNDAIIJN, LKLOCECGHBK EGPDDFJPOLG = null)
	{
		int dKINCMGAGNM = 0;
		int nEPEDFJNDPD = 0;
		if (EGPDDFJPOLG != null)
		{
			dKINCMGAGNM = EGPDDFJPOLG.GPLGLBOIBIG;
			nEPEDFJNDPD = EGPDDFJPOLG.DLLLFLIJCKG;
		}
		PJFOJFEOGOC(MCFMNDAIIJN, dKINCMGAGNM, nEPEDFJNDPD);
	}

	private void KNCEPGPLLFE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LKLOCECGHBK bFIGOBNMNJN = (LKLOCECGHBK)DKMPBDOFJNA.PGLIFEADPLM;
		KNCEPGPLLFE(bFIGOBNMNJN);
	}

	public void PEHDIGANDBI(out List<NCNLJOAEJGK> AHPBDLGGLLM)
	{
		AHPBDLGGLLM = LAMKPHALNFA.CJGGMGEDAPJ;
	}

	public void HFJBPBBKACI(int FABHKIENPEK, int LMBGELDDLDF)
	{
		JPFPHPAMBKA jPFPHPAMBKA = DMAIBPDOCDD.JOFCDBFLMNO.NLFNBAOCONH;
		if (DNGLMFHKIAO == null)
		{
			DNGLMFHKIAO = new POAJLPBEHEC(jPFPHPAMBKA, null, new GDOBBJFBBFN(), DMAIBPDOCDD.JOFCDBFLMNO.BONJLMMGMMJ);
			BFJDOBMNNHD.PEOKNHPKIKC = fix64.MEKONCAOKFG(LKPKEOCIFAI.FNDKCHDODEH.LEGJJLGBOHC + 1);
			BFJDOBMNNHD.HPMLIOLJFFH = StageSide.Player1;
			BFJDOBMNNHD.AENAHKGIEBP = 1u;
			BFJDOBMNNHD.GGCNAAFDMME = 1L;
			BFJDOBMNNHD.JJFJOECBHPM = KKKHLGEPPEJ.Stand;
			BFJDOBMNNHD.MJKKDIJGFNA = PNPHCOMDJDL.eMove | PNPHCOMDJDL.eRunOver;
		}
		BFJDOBMNNHD.OGCNGGFPIIO = jPFPHPAMBKA.EFNOKNLJFLE(OEOECJDKKGM.OOMJHFMKNCA((ushort)FABHKIENPEK, (ushort)LMBGELDDLDF));
		DNGLMFHKIAO.KAADKPBLKAM(BFJDOBMNNHD);
	}

	public void NHEPOHPGMIE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Dictionary<int, int> dictionary = (Dictionary<int, int>)DKMPBDOFJNA.PGLIFEADPLM;
		if (dictionary == null || (!dictionary.ContainsKey(2) && !dictionary.ContainsKey(3)))
		{
			return;
		}
		if (BADMHDJFNBB.NJDAHKKCOKB.BLMJNLLLNMN.FBPPMOPOAEK(2) && !BADMHDJFNBB.NJDAHKKCOKB.BLMJNLLLNMN.FBPPMOPOAEK(3))
		{
			if (!BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.MIJNGOJPJON.OHFLNFKACHP())
			{
				PJFOJFEOGOC(MCFMNDAIIJN: false, JEHHPFCHCBB);
			}
			else
			{
				PJFOJFEOGOC(MCFMNDAIIJN: false);
			}
		}
		else if (BADMHDJFNBB.NJDAHKKCOKB.BLMJNLLLNMN.FBPPMOPOAEK(3))
		{
			PJFOJFEOGOC(MCFMNDAIIJN: true, JEHHPFCHCBB);
		}
		else
		{
			BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.MIJNGOJPJON?.OAECJNBJADG();
			PJFOJFEOGOC(MCFMNDAIIJN: false);
		}
	}

	public bool KEJJKAMDLHG(Vector3 ACEDCBDGEDK, Vector3 MAFGBGEHLBJ, ref LKLOCECGHBK NFAFCIDKFLG)
	{
		float num = float.MaxValue;
		float num2 = -1f;
		float num3 = 3f;
		float num4 = 1.5f;
		LKLOCECGHBK lKLOCECGHBK = null;
		foreach (LKLOCECGHBK item in ICGGIGGCJPN)
		{
			Vector3 vector = OEOECJDKKGM.JBMGCHNFEPO(new Vector3(item.GFDIOAFKKNF.FABHKIENPEK, 0f, item.GFDIOAFKKNF.FLEKCGFLJIA));
			Vector3 vector2 = item.LPNFECJHPAN - vector;
			if (lKLOCECGHBK == null)
			{
				lKLOCECGHBK = item;
			}
			float sqrMagnitude = (item.LPNFECJHPAN - ACEDCBDGEDK).sqrMagnitude;
			bool flag = sqrMagnitude <= num4;
			if (Vector3.Dot(item.LPNFECJHPAN - ACEDCBDGEDK, MAFGBGEHLBJ) < 0f && !flag)
			{
				continue;
			}
			lKLOCECGHBK = item;
			float num5 = Vector3.Dot(vector2.normalized, MAFGBGEHLBJ.normalized);
			if (!(num5 < 0f) || flag)
			{
				lKLOCECGHBK = item;
				if (NFAFCIDKFLG == null || (sqrMagnitude <= num && sqrMagnitude <= num3) || (num5 > num2 && sqrMagnitude > num3))
				{
					num2 = num5;
					num = sqrMagnitude;
					NFAFCIDKFLG = item;
				}
			}
		}
		if (NFAFCIDKFLG == null)
		{
			NFAFCIDKFLG = lKLOCECGHBK;
		}
		return NFAFCIDKFLG != null;
	}
}
