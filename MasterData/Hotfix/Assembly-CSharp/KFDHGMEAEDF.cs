using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class KFDHGMEAEDF
{
	private readonly struct HPKFDMGCPFJ(long FGPMAENBCIF, long DLDIHLOHMLM) : IEquatable<HPKFDMGCPFJ>
	{
		private readonly long OACJBAKPHIO = FGPMAENBCIF;

		private readonly long NBEHDGLNACF = DLDIHLOHMLM;

		public bool Equals(HPKFDMGCPFJ FAGMGGJEEDO)
		{
			if (OACJBAKPHIO == FAGMGGJEEDO.OACJBAKPHIO)
			{
				return NBEHDGLNACF == FAGMGGJEEDO.NBEHDGLNACF;
			}
			return false;
		}

		public override bool Equals(object BPNAMLNEDMJ)
		{
			if (BPNAMLNEDMJ is HPKFDMGCPFJ fAGMGGJEEDO)
			{
				return Equals(fAGMGGJEEDO);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (OACJBAKPHIO.GetHashCode() * 397) ^ NBEHDGLNACF.GetHashCode();
		}
	}

	[CompilerGenerated]
	private sealed class DDOFKGLDEOL
	{
		public KFDHGMEAEDF _003C_003E4__this;

		public DGOMPFDLPNC suppressMessage;

		public Vector3 pos;

		internal void BBPDLGDJNON(object o)
		{
			_003C_003E4__this.LIKDJPIGFAF(suppressMessage.PFOFDJHFBLE, "WillIncrease", pos);
		}

		internal void KIMDKEJNCIO(object o)
		{
			_003C_003E4__this.LIKDJPIGFAF(suppressMessage.PFOFDJHFBLE, "Suppress", pos);
		}

		public DDOFKGLDEOL()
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
	}

	private const float FPIIHIIEOJG = 0.5f;

	private Transform MEEDMDMIPFM;

	private List<BloodFloatingText> JEKBCECGHJP;

	private List<BloodFloatingText> ALHIHPABMCC;

	private BloodFloatingText CODJDBNCJMG;

	private GameObject KALAKPDLMCM;

	private bool DIGEPKBJBOI;

	private Camera CHDILGJOOFN;

	public Dictionary<long, BloodFloatingText> KBMNIPKPGID = new Dictionary<long, BloodFloatingText>();

	private readonly Dictionary<HPKFDMGCPFJ, BloodFloatingText> LIFFGGINAAP = new Dictionary<HPKFDMGCPFJ, BloodFloatingText>();

	private void CPBEHOOBMBP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (DebugCenter.Instance.BanBattlePopMessage || !DIGEPKBJBOI)
		{
			return;
		}
		long num = ((!(IHIJNGMLPPK.PGLIFEADPLM is int num2)) ? ((long)IHIJNGMLPPK.PGLIFEADPLM) : num2);
		PLKMDBGDNHC pLKMDBGDNHC = IHIJNGMLPPK.NGKDJOAJPGD as PLKMDBGDNHC;
		if (pLKMDBGDNHC is DKGHIIBCMMF || pLKMDBGDNHC is MCBHFHKACDD || pLKMDBGDNHC is OMJMMCOALNI)
		{
			pLKMDBGDNHC.EPFKOGBAAGC(this);
			return;
		}
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(num);
		if (gEDOJPFMCMG != null && (gEDOJPFMCMG.KHJNDMJFLDB || gEDOJPFMCMG.IIKLIGKJFEH || gEDOJPFMCMG is HDNNIADDKFP || gEDOJPFMCMG is AKFJNFHECHA))
		{
			return;
		}
		PLKMDBGDNHC pLKMDBGDNHC2 = pLKMDBGDNHC;
		if (pLKMDBGDNHC2 == null)
		{
			return;
		}
		if (!(pLKMDBGDNHC2 is OJPEHCOGHBB oJPEHCOGHBB))
		{
			if (!(pLKMDBGDNHC2 is NELHEHHKMCH nELHEHHKMCH))
			{
				if (!(pLKMDBGDNHC2 is NAOADOAELOM nAOADOAELOM))
				{
					if (!(pLKMDBGDNHC2 is ILFNDHOCCMF iLFNDHOCCMF))
					{
						if (!(pLKMDBGDNHC2 is JCFKAJHILMN jCFKAJHILMN))
						{
							if (!(pLKMDBGDNHC2 is DGOMPFDLPNC dGOMPFDLPNC))
							{
								if (!(pLKMDBGDNHC2 is OJBCJDBKIIP oJBCJDBKIIP))
								{
									if (!(pLKMDBGDNHC2 is GEFHAHGCLFL))
									{
										if (!(pLKMDBGDNHC2 is MOIKGAAGOKP))
										{
											if (pLKMDBGDNHC2 is FIOKIIDPEKG fIOKIIDPEKG)
											{
												FIOKIIDPEKG oEAFPNMBBBA = fIOKIIDPEKG;
												POAPDJDAMOC(oEAFPNMBBBA);
											}
										}
										else
										{
											HKGCMACDLPK(num);
										}
									}
									else
									{
										IABBFMKCBDO(num);
									}
								}
								else
								{
									OJBCJDBKIIP nGJEKNBBIMB = oJBCJDBKIIP;
									HKKPPNLBHHH(num, nGJEKNBBIMB);
								}
							}
							else
							{
								DGOMPFDLPNC iANKKBDGDJF = dGOMPFDLPNC;
								APJPJECMDPP(num, iANKKBDGDJF);
							}
						}
						else
						{
							JCFKAJHILMN dIGIEGLCNKP = jCFKAJHILMN;
							DILBJIIEFOF(dIGIEGLCNKP);
						}
					}
					else
					{
						ILFNDHOCCMF nMBIFGCJPBL = iLFNDHOCCMF;
						AKLFCKIJBCF(nMBIFGCJPBL);
					}
				}
				else
				{
					NAOADOAELOM nMBIFGCJPBL2 = nAOADOAELOM;
					BIAHPCGHNMC(nMBIFGCJPBL2);
				}
			}
			else
			{
				NELHEHHKMCH nNAJNNKEOAN = nELHEHHKMCH;
				GEPCKPGEAAD(nNAJNNKEOAN);
			}
		}
		else
		{
			OJPEHCOGHBB nNAJNNKEOAN2 = oJPEHCOGHBB;
			BANBEIGNBDH(nNAJNNKEOAN2);
		}
	}

	public void FMKOAEBEKFL(int EADKNNLDLJJ, Vector3 OPADFCOKLIM, bool DFOHHLDOJHC)
	{
		Vector3 oPADFCOKLIM = OPADFCOKLIM + EPDMBBHCJCJ();
		BloodFloatingText bloodFloatingText = IOCBGKNFFLH();
		bloodFloatingText.CLMOHFEONNL(EADKNNLDLJJ, oPADFCOKLIM, DFOHHLDOJHC);
		ALHIHPABMCC.Add(bloodFloatingText);
	}

	private BloodFloatingText AKLFCKIJBCF(ILFNDHOCCMF NMBIFGCJPBL)
	{
		HPKFDMGCPFJ key = new HPKFDMGCPFJ(NMBIFGCJPBL.NNABKFKCLGO, NMBIFGCJPBL.GFOOCHEGJGC);
		BloodFloatingText fJEONKAHGJC = null;
		if (LIFFGGINAAP.TryGetValue(key, out var value))
		{
			fJEONKAHGJC = value;
		}
		fJEONKAHGJC = ((!NMBIFGCJPBL.KLGEILAOABE) ? LIKDJPIGFAF(NMBIFGCJPBL.DHAMIEEEICI, "#00ff00", NMBIFGCJPBL.OPADFCOKLIM, fJEONKAHGJC, 0, NMBIFGCJPBL.OJCMHBFMPAM) : LIKDJPIGFAF(NMBIFGCJPBL.DHAMIEEEICI, "limecrit", NMBIFGCJPBL.OPADFCOKLIM, fJEONKAHGJC, 0, NMBIFGCJPBL.OJCMHBFMPAM));
		LIFFGGINAAP.set_Item(key, fJEONKAHGJC);
		return fJEONKAHGJC;
	}

	public void MHEEICBDOEE()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(101035u, CPBEHOOBMBP);
		ALHIHPABMCC.Clear();
		JEKBCECGHJP.Clear();
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(KALAKPDLMCM);
	}

	private void APJPJECMDPP(long GPNEDNDNELJ, DGOMPFDLPNC IANKKBDGDJF)
	{
		DDOFKGLDEOL CS_0024_003C_003E8__locals16 = new DDOFKGLDEOL();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		CS_0024_003C_003E8__locals16.suppressMessage = IANKKBDGDJF;
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(GPNEDNDNELJ);
		if (gEDOJPFMCMG == null || !(gEDOJPFMCMG.AEMIODFJKKJ is BOJFGPGNBNC bOJFGPGNBNC) || CS_0024_003C_003E8__locals16.suppressMessage == null)
		{
			return;
		}
		int num = gEDOJPFMCMG.BDILEKECPDO;
		CS_0024_003C_003E8__locals16.pos = bOJFGPGNBNC.MPJKALMKEDE(PIMILFHPNJI.ChestNode)?.OPADFCOKLIM ?? Vector3.zero;
		if (CS_0024_003C_003E8__locals16.suppressMessage.PFOFDJHFBLE != 0 && !CS_0024_003C_003E8__locals16.suppressMessage.LBFHNIPAJJH && CS_0024_003C_003E8__locals16.suppressMessage.EMJOODNJKCA > 0 && (num != 0 || !CS_0024_003C_003E8__locals16.suppressMessage.DBNBOMGBNGH))
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.48f, (object o) =>
			{
				CS_0024_003C_003E8__locals16._003C_003E4__this.LIKDJPIGFAF(CS_0024_003C_003E8__locals16.suppressMessage.PFOFDJHFBLE, "Suppress", CS_0024_003C_003E8__locals16.pos);
			});
		}
		if (CS_0024_003C_003E8__locals16.suppressMessage.PFOFDJHFBLE != 0 && CS_0024_003C_003E8__locals16.suppressMessage.LBFHNIPAJJH)
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.48f, (object o) =>
			{
				CS_0024_003C_003E8__locals16._003C_003E4__this.LIKDJPIGFAF(CS_0024_003C_003E8__locals16.suppressMessage.PFOFDJHFBLE, "WillIncrease", CS_0024_003C_003E8__locals16.pos);
			});
		}
	}

	public void JBHMOBEGAOL(bool NMBFAHLNFFF)
	{
		DIGEPKBJBOI = NMBFAHLNFFF;
	}

	private void POAPDJDAMOC(FIOKIIDPEKG OEAFPNMBBBA)
	{
		LIKDJPIGFAF(0, "oxygen", OEAFPNMBBBA.OPADFCOKLIM);
	}

	private void BIAHPCGHNMC(NAOADOAELOM NMBIFGCJPBL)
	{
		string nPCPOMGICGB = "#00ff00";
		BloodFloatingText bloodFloatingText = null;
		if (KBMNIPKPGID.TryGetValue(NMBIFGCJPBL.NNABKFKCLGO, out var value))
		{
			bloodFloatingText = value;
		}
		if (ALHIHPABMCC.Contains(bloodFloatingText))
		{
			bloodFloatingText = null;
		}
		if (NMBIFGCJPBL.DHAMIEEEICI >= 0)
		{
			if (NMBIFGCJPBL.KLGEILAOABE)
			{
				LIKDJPIGFAF(NMBIFGCJPBL.DHAMIEEEICI, "limecrit", NMBIFGCJPBL.OPADFCOKLIM, bloodFloatingText, 0, NMBIFGCJPBL.OJCMHBFMPAM);
			}
			else
			{
				LIKDJPIGFAF(NMBIFGCJPBL.DHAMIEEEICI, nPCPOMGICGB, NMBIFGCJPBL.OPADFCOKLIM, bloodFloatingText, 0, NMBIFGCJPBL.OJCMHBFMPAM);
			}
		}
		KBMNIPKPGID.set_Item(NMBIFGCJPBL.NNABKFKCLGO, bloodFloatingText);
	}

	private BloodFloatingText LIKDJPIGFAF(int IMBDBDFDNLH, Vector3 OPADFCOKLIM, Vector3 HDNOCNGFILP, string NPCPOMGICGB, int PAPJDGEPNMB, float NLEPJEHDPIN)
	{
		BloodFloatingText bloodFloatingText = IOCBGKNFFLH();
		bloodFloatingText.EHHDIGMOFAA(IMBDBDFDNLH, OPADFCOKLIM, HDNOCNGFILP, NPCPOMGICGB, PAPJDGEPNMB, NLEPJEHDPIN);
		if (!ALHIHPABMCC.Contains(bloodFloatingText))
		{
			ALHIHPABMCC.Add(bloodFloatingText);
		}
		return bloodFloatingText;
	}

	private BloodFloatingText LIKDJPIGFAF(int IMBDBDFDNLH, string NPCPOMGICGB, Vector3 OPADFCOKLIM, BloodFloatingText FJEONKAHGJC = null, int JKJFFNKCNIF = 0, float NLEPJEHDPIN = 1f)
	{
		bool flag = DOIAAKIFOEE.HGIFCJABNKJ == JEDDCELOEPH.JEEDBIGHHOM.Performance;
		Vector3 vector = UnityEngine.Random.onUnitSphere * 0.5f;
		if (flag)
		{
			vector = new Vector3(vector.x, Mathf.Abs(vector.y), vector.z);
		}
		Vector3 hDNOCNGFILP = OPADFCOKLIM + vector;
		if (FJEONKAHGJC == null)
		{
			return LIKDJPIGFAF(IMBDBDFDNLH, OPADFCOKLIM, hDNOCNGFILP, NPCPOMGICGB, JKJFFNKCNIF, NLEPJEHDPIN);
		}
		return HOJPLHOGDAO(FJEONKAHGJC, IMBDBDFDNLH, OPADFCOKLIM, hDNOCNGFILP, NPCPOMGICGB, JKJFFNKCNIF, NLEPJEHDPIN);
	}

	public void LKOLLIOIEBI(float PBJNMIALFIJ)
	{
		Camera main = Camera.main;
		if (CHDILGJOOFN == null)
		{
			Canvas[] componentsInParent = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI).NJGOAIEBIIC().GetComponentsInParent<Canvas>();
			foreach (Canvas canvas in componentsInParent)
			{
				if (canvas.worldCamera != null)
				{
					CHDILGJOOFN = canvas.worldCamera;
					break;
				}
			}
		}
		for (int num = ALHIHPABMCC.Count - 1; num >= 0; num--)
		{
			bool flag = Singleton<OGNDAJIEOHA>.Instance?.MKFKIGOPDGB?.PIIILPPHICJ != null;
			bool gNJLEGOCDFK = true;
			if (flag)
			{
				gNJLEGOCDFK = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.PIIILPPHICJ.MOAJPNJBOCC == BBBBFBEABIE.TPS;
			}
			if (ALHIHPABMCC.get_Item(num).PKCIKMMAODB(PBJNMIALFIJ, CHDILGJOOFN, main, gNJLEGOCDFK))
			{
				ALHIHPABMCC.get_Item(num).ILLIIPANEOH();
				if (!JEKBCECGHJP.Contains(ALHIHPABMCC.get_Item(num)))
				{
					JEKBCECGHJP.Add(ALHIHPABMCC.get_Item(num));
				}
				MIKJJOCEHHG(KBMNIPKPGID, ALHIHPABMCC.get_Item(num));
				MIKJJOCEHHG(LIFFGGINAAP, ALHIHPABMCC.get_Item(num));
				ALHIHPABMCC.RemoveAt(num);
			}
		}
	}

	private void MIKJJOCEHHG<TKey>(Dictionary<TKey, BloodFloatingText> LFDMOFIHHII, BloodFloatingText IMBDBDFDNLH)
	{
		List<TKey> list = global::CBJBMMNFNCJ<List<TKey>>.BPNNBLKPKGL();
		list.Clear();
		foreach (KeyValuePair<TKey, BloodFloatingText> item in LFDMOFIHHII)
		{
			if (item.Value == IMBDBDFDNLH)
			{
				list.Add(item.Key);
			}
		}
		foreach (TKey item2 in list)
		{
			if (LFDMOFIHHII.ContainsKey(item2))
			{
				LFDMOFIHHII.Remove(item2);
			}
		}
		global::CBJBMMNFNCJ<List<TKey>>.ReleaseGlobal(list);
	}

	private void IABBFMKCBDO(long GPNEDNDNELJ)
	{
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(GPNEDNDNELJ);
		if (gEDOJPFMCMG != null && gEDOJPFMCMG.AEMIODFJKKJ != null && !gEDOJPFMCMG.LADOMFNPHAO && !(gEDOJPFMCMG is FEAOJHGABFL { CIPDHFAMGLP: not false }) && (gEDOJPFMCMG is FEAOJHGABFL || gEDOJPFMCMG.FNLEFMLEHNK > 0) && gEDOJPFMCMG.AEMIODFJKKJ is BOJFGPGNBNC bOJFGPGNBNC)
		{
			Vector3 oPADFCOKLIM = bOJFGPGNBNC.MPJKALMKEDE(PIMILFHPNJI.ChestNode)?.OPADFCOKLIM ?? Vector3.zero;
			LIKDJPIGFAF(0, "BuffImmunity", oPADFCOKLIM);
		}
	}

	private Vector3 EPDMBBHCJCJ()
	{
		bool flag = DOIAAKIFOEE.HGIFCJABNKJ == JEDDCELOEPH.JEEDBIGHHOM.Performance;
		Vector3 result = UnityEngine.Random.onUnitSphere * 0.5f;
		if (flag)
		{
			result = new Vector3(result.x, Mathf.Abs(result.y), result.z);
		}
		return result;
	}

	public void CKKBACGLIGC(string EFAOABPGIJN, Color DEMILDDLMBN, Vector3 OPADFCOKLIM, int JANPGDKKKIN)
	{
		Vector3 oPADFCOKLIM = OPADFCOKLIM + EPDMBBHCJCJ();
		BloodFloatingText bloodFloatingText = IOCBGKNFFLH();
		bloodFloatingText.MPKMCJDBBJL(EFAOABPGIJN, DEMILDDLMBN, oPADFCOKLIM, JANPGDKKKIN);
		ALHIHPABMCC.Add(bloodFloatingText);
	}

	private BloodFloatingText HOJPLHOGDAO(BloodFloatingText HCOJCNNLIMA, int IMBDBDFDNLH, Vector3 OPADFCOKLIM, Vector3 HDNOCNGFILP, string NPCPOMGICGB, int PAPJDGEPNMB, float NLEPJEHDPIN)
	{
		HCOJCNNLIMA.EHHDIGMOFAA(IMBDBDFDNLH, OPADFCOKLIM, HDNOCNGFILP, NPCPOMGICGB, PAPJDGEPNMB, NLEPJEHDPIN);
		if (!ALHIHPABMCC.Contains(HCOJCNNLIMA))
		{
			ALHIHPABMCC.Add(HCOJCNNLIMA);
		}
		JEKBCECGHJP.Remove(HCOJCNNLIMA);
		return HCOJCNNLIMA;
	}

	private BloodFloatingText GEPCKPGEAAD(NELHEHHKMCH NNAJNNKEOAN)
	{
		HPKFDMGCPFJ key = new HPKFDMGCPFJ(NNAJNNKEOAN.NNABKFKCLGO, NNAJNNKEOAN.GFOOCHEGJGC);
		BloodFloatingText fJEONKAHGJC = null;
		if (LIFFGGINAAP.TryGetValue(key, out var value))
		{
			fJEONKAHGJC = value;
		}
		if (NNAJNNKEOAN.OJEFHBPJDPL)
		{
			fJEONKAHGJC = LIKDJPIGFAF(0, "miss", NNAJNNKEOAN.OPADFCOKLIM, fJEONKAHGJC, NNAJNNKEOAN.JKJFFNKCNIF);
		}
		else if (NNAJNNKEOAN.DNDKIBIEPHA)
		{
			fJEONKAHGJC = LIKDJPIGFAF(0, "immunity", NNAJNNKEOAN.OPADFCOKLIM, fJEONKAHGJC, NNAJNNKEOAN.JKJFFNKCNIF);
		}
		else if (NNAJNNKEOAN.GLKAACOODNA)
		{
			fJEONKAHGJC = LIKDJPIGFAF(NNAJNNKEOAN.KEDCGPLFMIG, "scratch", NNAJNNKEOAN.OPADFCOKLIM, fJEONKAHGJC, NNAJNNKEOAN.JKJFFNKCNIF, NNAJNNKEOAN.OJCMHBFMPAM);
		}
		else
		{
			fJEONKAHGJC = ((!NNAJNNKEOAN.DFOHHLDOJHC) ? LIKDJPIGFAF(NNAJNNKEOAN.KEDCGPLFMIG, "hit", NNAJNNKEOAN.OPADFCOKLIM, fJEONKAHGJC, NNAJNNKEOAN.JKJFFNKCNIF, NNAJNNKEOAN.OJCMHBFMPAM) : LIKDJPIGFAF(NNAJNNKEOAN.KEDCGPLFMIG, "crit", NNAJNNKEOAN.OPADFCOKLIM, fJEONKAHGJC, NNAJNNKEOAN.JKJFFNKCNIF, NNAJNNKEOAN.OJCMHBFMPAM));
		}
		LIFFGGINAAP.set_Item(key, fJEONKAHGJC);
		return fJEONKAHGJC;
	}

	public void JJMFKLDIFBH(int EADKNNLDLJJ, Vector3 OPADFCOKLIM, bool LBFHNIPAJJH)
	{
		Vector3 oPADFCOKLIM = OPADFCOKLIM + EPDMBBHCJCJ();
		BloodFloatingText bloodFloatingText = IOCBGKNFFLH();
		bloodFloatingText.ADPCJJBBAJJ(EADKNNLDLJJ, oPADFCOKLIM, LBFHNIPAJJH);
		ALHIHPABMCC.Add(bloodFloatingText);
	}

	private void HKGCMACDLPK(long GPNEDNDNELJ)
	{
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(GPNEDNDNELJ);
		if (gEDOJPFMCMG != null && gEDOJPFMCMG.AEMIODFJKKJ != null && gEDOJPFMCMG.AEMIODFJKKJ is BOJFGPGNBNC bOJFGPGNBNC)
		{
			Vector3 oPADFCOKLIM = bOJFGPGNBNC.MPJKALMKEDE(PIMILFHPNJI.ChestNode)?.OPADFCOKLIM ?? Vector3.zero;
			LIKDJPIGFAF(0, "BuffDispel", oPADFCOKLIM);
		}
	}

	public KFDHGMEAEDF(Transform KMJIHGABOMM)
	{
		MEEDMDMIPFM = KMJIHGABOMM;
		KALAKPDLMCM = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("UICommonFramework/PopupTextParentV3.prefab");
		KALAKPDLMCM.gameObject.SetActive(value: false);
		CODJDBNCJMG = KALAKPDLMCM.GetComponent<BloodFloatingText>();
		JEKBCECGHJP = new List<BloodFloatingText>(10);
		ALHIHPABMCC = new List<BloodFloatingText>(10);
		DIGEPKBJBOI = true;
		Singleton<MessageSystemEx>.Instance.AddListener(101035u, CPBEHOOBMBP);
		MODEFEMEHIF.LPGHBBNLIFA();
	}

	private void HKKPPNLBHHH(long GPNEDNDNELJ, OJBCJDBKIIP NGJEKNBBIMB)
	{
		HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(GPNEDNDNELJ);
		if (hCMEGELGGDA != null)
		{
			Vector3 oPADFCOKLIM = hCMEGELGGDA.JEMOHMDKCNI.MPJKALMKEDE(PIMILFHPNJI.ChestNode)?.OPADFCOKLIM ?? Vector3.zero;
			LIKDJPIGFAF(0, "ElementSuppress", oPADFCOKLIM);
		}
	}

	public KFDHGMEAEDF(Transform KMJIHGABOMM, Transform NMMILDIJDLE)
	{
		MEEDMDMIPFM = KMJIHGABOMM;
		KALAKPDLMCM = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("UICommonFramework/PopupTextParentV3.prefab");
		KALAKPDLMCM.transform.SetParent(NMMILDIJDLE);
		KALAKPDLMCM.gameObject.SetActive(value: false);
		CODJDBNCJMG = KALAKPDLMCM.GetComponent<BloodFloatingText>();
		JEKBCECGHJP = new List<BloodFloatingText>(10);
		ALHIHPABMCC = new List<BloodFloatingText>(10);
		DIGEPKBJBOI = true;
		Singleton<MessageSystemEx>.Instance.AddListener(101035u, CPBEHOOBMBP);
		MODEFEMEHIF.LPGHBBNLIFA();
	}

	private BloodFloatingText IOCBGKNFFLH()
	{
		BloodFloatingText bloodFloatingText;
		if (JEKBCECGHJP.Count == 0)
		{
			bloodFloatingText = UnityEngine.Object.Instantiate(CODJDBNCJMG, MEEDMDMIPFM, worldPositionStays: false);
			bloodFloatingText.transform.localScale = Vector3.zero;
		}
		else
		{
			bloodFloatingText = JEKBCECGHJP.get_Item(JEKBCECGHJP.Count - 1);
			JEKBCECGHJP.RemoveAt(JEKBCECGHJP.Count - 1);
		}
		bloodFloatingText.gameObject.SetActive(value: false);
		return bloodFloatingText;
	}

	private void DILBJIIEFOF(JCFKAJHILMN DIGIEGLCNKP)
	{
		LIKDJPIGFAF(0, "break", DIGIEGLCNKP.OPADFCOKLIM);
	}

	private void BANBEIGNBDH(OJPEHCOGHBB NNAJNNKEOAN)
	{
		if (!NNAJNNKEOAN.NBHDINMMFCG)
		{
			return;
		}
		BloodFloatingText bloodFloatingText = null;
		if (KBMNIPKPGID.TryGetValue(NNAJNNKEOAN.NNABKFKCLGO, out var value))
		{
			bloodFloatingText = value;
		}
		if (ALHIHPABMCC.Contains(bloodFloatingText))
		{
			bloodFloatingText = null;
		}
		else if (NNAJNNKEOAN.OJEFHBPJDPL)
		{
			LIKDJPIGFAF(0, "miss", NNAJNNKEOAN.OPADFCOKLIM, bloodFloatingText);
		}
		else if (NNAJNNKEOAN.DNDKIBIEPHA)
		{
			LIKDJPIGFAF(0, "immunity", NNAJNNKEOAN.OPADFCOKLIM, bloodFloatingText);
		}
		else if (NNAJNNKEOAN.KEDCGPLFMIG >= 0)
		{
			if (NNAJNNKEOAN.CFGLDPOIBNG)
			{
				LIKDJPIGFAF(NNAJNNKEOAN.KEDCGPLFMIG, "crit", NNAJNNKEOAN.OPADFCOKLIM, bloodFloatingText, NNAJNNKEOAN.JKJFFNKCNIF, NNAJNNKEOAN.OJCMHBFMPAM);
			}
			else
			{
				LIKDJPIGFAF(NNAJNNKEOAN.KEDCGPLFMIG, "hit", NNAJNNKEOAN.OPADFCOKLIM, bloodFloatingText, NNAJNNKEOAN.JKJFFNKCNIF, NNAJNNKEOAN.OJCMHBFMPAM);
			}
		}
		KBMNIPKPGID.Remove(NNAJNNKEOAN.NNABKFKCLGO);
	}
}
