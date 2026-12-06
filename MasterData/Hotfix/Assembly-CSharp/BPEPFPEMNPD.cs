using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CommonFrameWork;
using GF2.Message;
using GF2.SDK;
using Google.Protobuf.Collections;
using LitJson;
using LogEngine;
using UnityEngine;

public class BPEPFPEMNPD : Singleton<BPEPFPEMNPD>
{
	[CompilerGenerated]
	private sealed class CKHKONENBKK
	{
		public BPEPFPEMNPD _003C_003E4__this;

		public ADMOHHHBPKL tutorialType;

		public uint pageId;

		internal void EJEMDGOEGBG(int ret)
		{
			if (ret == -1000001)
			{
				_003C_003E4__this.FMFJJJCMFHN(tutorialType, pageId);
				_003C_003E4__this.OBHHHKDAEJF.Remove(pageId);
			}
		}

		public CKHKONENBKK()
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

	private MapField<uint, bool> NLEMMAPKKJH = new MapField<uint, bool>();

	private MapField<uint, bool> AEEBDADJAED = new MapField<uint, bool>();

	private MapField<uint, bool> CCOLLJIDBJB = new MapField<uint, bool>();

	private MapField<uint, bool> GFAPDEPJLFH = new MapField<uint, bool>();

	private MapField<uint, bool> FDCOKDNNJOP = new MapField<uint, bool>();

	private MapField<uint, bool> PIOODMLGABM = new MapField<uint, bool>();

	private readonly HashSet<uint> OBHHHKDAEJF = new HashSet<uint>();

	private readonly HashSet<uint> HFANDMLOHDF = new HashSet<uint>();

	public void BPHNMCHFPIF(IEnumerable<uint> LIIPPFLBKCJ, ADMOHHHBPKL INDEKEJGNPI, FPMEMJGMAJF JJKNCOLEFOO = null, bool IGFDKGHPMNP = false)
	{
		switch (INDEKEJGNPI)
		{
		case ADMOHHHBPKL.System:
			ADCPBIFFKDC(LIIPPFLBKCJ, JJKNCOLEFOO, IGFDKGHPMNP);
			break;
		case ADMOHHHBPKL.Battle:
			AMHPBDGELLH(LIIPPFLBKCJ, JJKNCOLEFOO);
			break;
		case ADMOHHHBPKL.DarkZone:
			CMBOEILMPJG(LIIPPFLBKCJ, JJKNCOLEFOO);
			break;
		default:
			throw new ArgumentOutOfRangeException("tutorialType", INDEKEJGNPI, null);
		}
	}

	private void ADCPBIFFKDC(IEnumerable<uint> LIIPPFLBKCJ, FPMEMJGMAJF JJKNCOLEFOO = null, bool IGFDKGHPMNP = false)
	{
		if (LIIPPFLBKCJ == null)
		{
			return;
		}
		HFANDMLOHDF.Clear();
		foreach (uint item in LIIPPFLBKCJ)
		{
			if (item == 0)
			{
				continue;
			}
			OBDMFLALOEH dataById = LKPKEOCIFAI.HNBLPIIEGGP.GetDataById(item);
			if (dataById == null || dataById.KHFANCPCPFE)
			{
				continue;
			}
			HFANDMLOHDF.Add(item);
			foreach (uint item2 in dataById.FALLDMFEAMH)
			{
				HFANDMLOHDF.Add(item2);
			}
		}
		if (HFANDMLOHDF.Count == 0)
		{
			return;
		}
		List<uint> list = new List<uint>();
		List<uint> list2 = new List<uint>();
		foreach (uint item3 in HFANDMLOHDF)
		{
			OBDMFLALOEH dataById2 = LKPKEOCIFAI.HNBLPIIEGGP.GetDataById(item3);
			if (dataById2 == null)
			{
				list.Add(item3);
			}
			else if (dataById2.ELNMBEAJDIH)
			{
				list2.Add(item3);
			}
		}
		foreach (uint item4 in list)
		{
			LoggerHelper.Error($"<color=red>[Tutorial] [策划bug] 配置了不存在的GroupId:{item4}, 从完成组中剔除!</color>");
			HFANDMLOHDF.Remove(item4);
		}
		foreach (uint item5 in list2)
		{
			LoggerHelper.Error($"<color=red>[Tutorial] 大休息室引导:{item5}, 从完成组中剔除!</color>");
			HFANDMLOHDF.Remove(item5);
		}
		JJKNCOLEFOO = (FPMEMJGMAJF)Delegate.Combine(JJKNCOLEFOO, (FPMEMJGMAJF)((int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO != -1000001)
			{
				LoggerHelper.Error("<color=red>[Tutorial - System] Net SendFinished ErrorCode.Failed</color>");
			}
			else
			{
				LoggerHelper.Info($"[Tutorial - System] Net SendFinished: {((object)HFANDMLOHDF).NGIDNAJGJGE()}  Frame: {Time.frameCount}");
			}
		}));
		if (HFANDMLOHDF.Count > 0)
		{
			JGMHFMDLDLN jGMHFMDLDLN = new JGMHFMDLDLN();
			jGMHFMDLDLN.FPDIIHPFOOC.AddRange(HFANDMLOHDF);
			jGMHFMDLDLN.IADFPNDOMEK = ADMOHHHBPKL.System;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jGMHFMDLDLN, JJKNCOLEFOO);
			foreach (uint item6 in HFANDMLOHDF)
			{
				NLEMMAPKKJH[item6] = true;
			}
		}
		LoggerHelper.Error("<color=red>[Tutorial] 完成多个组:" + ((object)HFANDMLOHDF).NGIDNAJGJGE() + "</color>");
	}

	public bool CHBHOPHEGHL(ADMOHHHBPKL INDEKEJGNPI, uint DONIJOKCEHD)
	{
		switch (INDEKEJGNPI)
		{
		case ADMOHHHBPKL.System:
		{
			OBDMFLALOEH dataById2 = LKPKEOCIFAI.HNBLPIIEGGP.GetDataById(DONIJOKCEHD);
			if (dataById2 != null && (dataById2.ELNMBEAJDIH || dataById2.KHFANCPCPFE))
			{
				return false;
			}
			bool value3;
			return NLEMMAPKKJH.TryGetValue(DONIJOKCEHD, out value3) & value3;
		}
		case ADMOHHHBPKL.Battle:
		{
			GBIGMCDLEOB dataById = LKPKEOCIFAI.CFLGKPAAOHC.GetDataById(DONIJOKCEHD, ignoreEmpty: true);
			if (dataById.KABNCFELFCB != 29 && dataById.KABNCFELFCB != 4 && dataById.KABNCFELFCB != 22 && dataById.MEMPOFNAOKJ != 1)
			{
				OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById.MEMPOFNAOKJ, NOFFPLPFIDD: false);
				if (oJKLJBHFLLF != null)
				{
					return oJKLJBHFLLF.IGAHIEELFOG > 0;
				}
				return false;
			}
			bool value2;
			return AEEBDADJAED.TryGetValue(DONIJOKCEHD, out value2) & value2;
		}
		case ADMOHHHBPKL.DarkZone:
		{
			bool value;
			return CCOLLJIDBJB.TryGetValue(DONIJOKCEHD, out value) & value;
		}
		default:
			throw new ArgumentOutOfRangeException("tutorialType", INDEKEJGNPI, null);
		}
	}

	public void FJMEKDNPGFL(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IJMDHADHKFK dKMPBDOFJNA = new IJMDHADHKFK();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void FMFJJJCMFHN(ADMOHHHBPKL INDEKEJGNPI, uint DDDBJCFCICI)
	{
		switch (INDEKEJGNPI)
		{
		case ADMOHHHBPKL.System:
			if (GFAPDEPJLFH.ContainsKey(DDDBJCFCICI))
			{
				GFAPDEPJLFH[DDDBJCFCICI] = true;
			}
			else
			{
				GFAPDEPJLFH.Add(DDDBJCFCICI, value: true);
			}
			break;
		case ADMOHHHBPKL.Battle:
			if (FDCOKDNNJOP.ContainsKey(DDDBJCFCICI))
			{
				FDCOKDNNJOP[DDDBJCFCICI] = true;
			}
			else
			{
				FDCOKDNNJOP.Add(DDDBJCFCICI, value: true);
			}
			break;
		case ADMOHHHBPKL.DarkZone:
			if (PIOODMLGABM.ContainsKey(DDDBJCFCICI))
			{
				PIOODMLGABM[DDDBJCFCICI] = true;
			}
			else
			{
				PIOODMLGABM.Add(DDDBJCFCICI, value: true);
			}
			break;
		default:
			throw new ArgumentOutOfRangeException("tutorialType", INDEKEJGNPI, null);
		}
	}

	public bool PDFNJAHLJND(ADMOHHHBPKL INDEKEJGNPI, uint DDDBJCFCICI)
	{
		return INDEKEJGNPI switch
		{
			ADMOHHHBPKL.System => GFAPDEPJLFH.ContainsKey(DDDBJCFCICI), 
			ADMOHHHBPKL.Battle => FDCOKDNNJOP.ContainsKey(DDDBJCFCICI), 
			ADMOHHHBPKL.DarkZone => PIOODMLGABM.ContainsKey(DDDBJCFCICI), 
			_ => throw new ArgumentOutOfRangeException("tutorialType", INDEKEJGNPI, null), 
		};
	}

	private void BKLILOLLDIA()
	{
		if (!PGCDLFJOLEL.DJBIKILEOPP("DarkTutorialCache3"))
		{
			return;
		}
		string json = PGCDLFJOLEL.IEHPKLPNECJ("DarkTutorialCache3");
		PGCDLFJOLEL.JPCNGMNFEIE("DarkTutorialCache3");
		List<long> list = JsonMapper.ToObject<List<long>>(json);
		List<uint> list2 = new List<uint>();
		foreach (long item in list)
		{
			if (!CCOLLJIDBJB.ContainsKey((uint)item))
			{
				list2.Add((uint)item);
				CCOLLJIDBJB.Add((uint)item, value: true);
			}
		}
		JGMHFMDLDLN jGMHFMDLDLN = new JGMHFMDLDLN();
		jGMHFMDLDLN.FPDIIHPFOOC.AddRange(list2);
		jGMHFMDLDLN.IADFPNDOMEK = ADMOHHHBPKL.DarkZone;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jGMHFMDLDLN);
	}

	[CompilerGenerated]
	private void JCLGLOMANFC(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO != -1000001)
		{
			LoggerHelper.Error("<color=red>[Tutorial - System] Net SendFinished ErrorCode.Failed</color>");
		}
		else
		{
			LoggerHelper.Info($"[Tutorial - System] Net SendFinished: {((object)HFANDMLOHDF).NGIDNAJGJGE()}  Frame: {Time.frameCount}");
		}
	}

	private void BAGEAOHDIME(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (Singleton<OLOPEGPBALI>.Instance.AAGNOLEPHPC(OLOPEGPBALI.JIIHPOBAENM.Main))
		{
			OLOPEGPBALI.JIIHPOBAENM jIIHPOBAENM = (OLOPEGPBALI.JIIHPOBAENM)DKMPBDOFJNA.PGLIFEADPLM;
			if (jIIHPOBAENM != OLOPEGPBALI.JIIHPOBAENM.Main)
			{
				_ = 2;
			}
			else
			{
				BKLILOLLDIA();
			}
		}
	}

	[CompilerGenerated]
	private void KJAMBFBMNPO(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO != -1000001)
		{
			JHELIIDAPID(HFANDMLOHDF);
		}
	}

	public void DHANMJGGAFN()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OGKCJKMAHPC>(AFKDMDMGOAJ.MsgScTutorialInfo, HCFLLJEFENB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OEIAEIIMBBO>(AFKDMDMGOAJ.MsgScTutorialSend, EMJHNKOIBHA);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CMOAFACPHIF>(AFKDMDMGOAJ.MsgScTutorialFinish, IHDOFJPKABO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1152u, BAGEAOHDIME);
		Singleton<MessageSystemEx>.Instance.RemoveListener(35012u, DBALFBBCPMC);
	}

	public async Task<BFCJMANMJJF> NAEBPEEFKDK(uint DDDBJCFCICI, ADMOHHHBPKL INDEKEJGNPI)
	{
		BLOHOPFOGIK dKMPBDOFJNA = new BLOHOPFOGIK
		{
			JIHMJKMMILL = DDDBJCFCICI,
			IADFPNDOMEK = INDEKEJGNPI
		};
		BFCJMANMJJF bFCJMANMJJF = await Singleton<OLOPEGPBALI>.Instance.OGFHOPDKPGI(dKMPBDOFJNA);
		if (bFCJMANMJJF.FKIIPJDABHC == OOBABDMOAKP.Success)
		{
			switch (INDEKEJGNPI)
			{
			case ADMOHHHBPKL.System:
				GFAPDEPJLFH.Add(DDDBJCFCICI, value: true);
				break;
			case ADMOHHHBPKL.Battle:
				FDCOKDNNJOP.Add(DDDBJCFCICI, value: true);
				break;
			case ADMOHHHBPKL.DarkZone:
				PIOODMLGABM.Add(DDDBJCFCICI, value: true);
				break;
			default:
				throw new ArgumentOutOfRangeException("tutorialType", INDEKEJGNPI, null);
			}
		}
		return bFCJMANMJJF;
	}

	public void HIEEPMPIBJD()
	{
		NLEMMAPKKJH.Clear();
		AEEBDADJAED.Clear();
		CCOLLJIDBJB.Clear();
		GFAPDEPJLFH.Clear();
		FDCOKDNNJOP.Clear();
		PIOODMLGABM.Clear();
		HFANDMLOHDF.Clear();
		OBHHHKDAEJF.Clear();
		LoggerHelper.Info($"[Tutorial - System] Net ReceiveFinished: {NLEMMAPKKJH}");
		LoggerHelper.Info($"[Tutorial - Battle] Net ReceiveFinished: {AEEBDADJAED}");
		LoggerHelper.Info($"[Tutorial - Dark] Net ReceiveFinished: {CCOLLJIDBJB}");
	}

	public bool HGGFBLOAKBE(PGCEMCDNEJI LIFFKIBCIPL)
	{
		foreach (uint item in OBHHHKDAEJF)
		{
			NGMJHIMHDBK dataById = LKPKEOCIFAI.HGLGBJNGGHP.GetDataById(item);
			if (dataById == null || dataById.ABJNGLFKMGK.Count == 0)
			{
				continue;
			}
			foreach (KeyValuePair<uint, uint> item2 in dataById.DLJJIPNKNOD)
			{
				uint key = item2.Key;
				uint value = item2.Value;
				if (LIFFKIBCIPL.HFECNFHCGGM == key && LIFFKIBCIPL.MBDABOECGJH == value)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CHBHOPHEGHL(ADMOHHHBPKL INDEKEJGNPI, RepeatedField<uint> LIIPPFLBKCJ)
	{
		bool flag = true;
		for (int i = 0; i < LIIPPFLBKCJ.Count; i++)
		{
			uint dONIJOKCEHD = LIIPPFLBKCJ[i];
			flag &= CHBHOPHEGHL(INDEKEJGNPI, dONIJOKCEHD);
		}
		return flag;
	}

	private void EMJHNKOIBHA(OEIAEIIMBBO DCAPJGFNDFA)
	{
		foreach (KeyValuePair<uint, uint> item in DCAPJGFNDFA.OLDCFFCHHMK)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item.Key);
			PDOCNHDPILG.DBMKKEFBMDF(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(901040), dataById.LOFOELMBDBM.EFBNCCHMFCE, item.Value));
		}
	}

	private void AMHPBDGELLH(IEnumerable<uint> LIIPPFLBKCJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		foreach (uint item in LIIPPFLBKCJ)
		{
			GBIGMCDLEOB dataById = LKPKEOCIFAI.CFLGKPAAOHC.GetDataById(item);
			if (dataById == null || (dataById.KABNCFELFCB != 29 && dataById.KABNCFELFCB != 4 && dataById.KABNCFELFCB != 22 && dataById.MEMPOFNAOKJ != 1))
			{
				return;
			}
		}
		HFANDMLOHDF.Clear();
		foreach (uint item2 in LIIPPFLBKCJ)
		{
			if (item2 == 0)
			{
				continue;
			}
			HFANDMLOHDF.Add(item2);
			GBIGMCDLEOB dataById2 = LKPKEOCIFAI.CFLGKPAAOHC.GetDataById(item2);
			if (dataById2 == null)
			{
				continue;
			}
			foreach (uint item3 in dataById2.FALLDMFEAMH)
			{
				HFANDMLOHDF.Add(item3);
			}
		}
		if (HFANDMLOHDF.Count == 0)
		{
			return;
		}
		JJKNCOLEFOO = (FPMEMJGMAJF)Delegate.Combine(JJKNCOLEFOO, (FPMEMJGMAJF)((int ret) =>
		{
			if (ret != -1000001)
			{
				LoggerHelper.Error("<color=red>[Tutorial - Battle] ErrorCode.Failed 缓存到本地</color>");
			}
		}));
		JGMHFMDLDLN jGMHFMDLDLN = new JGMHFMDLDLN();
		jGMHFMDLDLN.FPDIIHPFOOC.AddRange(HFANDMLOHDF);
		jGMHFMDLDLN.IADFPNDOMEK = ADMOHHHBPKL.Battle;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jGMHFMDLDLN, JJKNCOLEFOO);
		foreach (uint item4 in HFANDMLOHDF)
		{
			AEEBDADJAED[item4] = true;
		}
		LoggerHelper.Info("<color=cyan>[Tutorial - Battle] Net SendFinished: " + ((object)HFANDMLOHDF).NGIDNAJGJGE() + "</color>");
	}

	public void MNGDGJKNOMC(uint DONIJOKCEHD, ADMOHHHBPKL INDEKEJGNPI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BPHNMCHFPIF(new List<uint> { DONIJOKCEHD }, INDEKEJGNPI, JJKNCOLEFOO);
	}

	public void GIDJHHNGOFP(uint DDDBJCFCICI, ADMOHHHBPKL INDEKEJGNPI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		CKHKONENBKK CS_0024_003C_003E8__locals12 = new CKHKONENBKK();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.tutorialType = INDEKEJGNPI;
		CS_0024_003C_003E8__locals12.pageId = DDDBJCFCICI;
		if (CS_0024_003C_003E8__locals12.tutorialType == ADMOHHHBPKL.System)
		{
			OBHHHKDAEJF.Add(CS_0024_003C_003E8__locals12.pageId);
		}
		JJKNCOLEFOO = (FPMEMJGMAJF)Delegate.Combine(JJKNCOLEFOO, (FPMEMJGMAJF)((int ret) =>
		{
			if (ret == -1000001)
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.FMFJJJCMFHN(CS_0024_003C_003E8__locals12.tutorialType, CS_0024_003C_003E8__locals12.pageId);
				CS_0024_003C_003E8__locals12._003C_003E4__this.OBHHHKDAEJF.Remove(CS_0024_003C_003E8__locals12.pageId);
			}
		}));
		BLOHOPFOGIK dKMPBDOFJNA = new BLOHOPFOGIK
		{
			JIHMJKMMILL = CS_0024_003C_003E8__locals12.pageId,
			IADFPNDOMEK = CS_0024_003C_003E8__locals12.tutorialType
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OGKCJKMAHPC>(AFKDMDMGOAJ.MsgScTutorialInfo, HCFLLJEFENB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OEIAEIIMBBO>(AFKDMDMGOAJ.MsgScTutorialSend, EMJHNKOIBHA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CMOAFACPHIF>(AFKDMDMGOAJ.MsgScTutorialFinish, IHDOFJPKABO);
		Singleton<MessageSystemEx>.Instance.AddListener(1152u, BAGEAOHDIME);
		Singleton<MessageSystemEx>.Instance.AddListener(35012u, DBALFBBCPMC);
	}

	private void IHDOFJPKABO(CMOAFACPHIF DCAPJGFNDFA)
	{
		switch (DCAPJGFNDFA.IADFPNDOMEK)
		{
		case ADMOHHHBPKL.System:
			NLEMMAPKKJH[DCAPJGFNDFA.NIGNAOPNOIE] = true;
			break;
		case ADMOHHHBPKL.Battle:
			AEEBDADJAED[DCAPJGFNDFA.NIGNAOPNOIE] = true;
			break;
		case ADMOHHHBPKL.DarkZone:
			CCOLLJIDBJB[DCAPJGFNDFA.NIGNAOPNOIE] = true;
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	private void JHELIIDAPID(HashSet<uint> DCJOGPIPCBP)
	{
		if (PGCDLFJOLEL.DJBIKILEOPP("DarkTutorialCache3"))
		{
			foreach (uint item in JsonMapper.ToObject<List<uint>>(PGCDLFJOLEL.IEHPKLPNECJ("DarkTutorialCache3")))
			{
				DCJOGPIPCBP.Add(item);
			}
		}
		string iMBDBDFDNLH = JsonMapper.ToJson(DCJOGPIPCBP.ToList());
		PGCDLFJOLEL.IAJOODHADFC("DarkTutorialCache3", iMBDBDFDNLH);
	}

	private void DBALFBBCPMC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		BKLILOLLDIA();
	}

	public bool KNBALCNJLCL(ADMOHHHBPKL INDEKEJGNPI, IEnumerable<uint> KGAGLKLEBMA)
	{
		if (KGAGLKLEBMA == null)
		{
			return true;
		}
		bool flag = true;
		foreach (uint item in KGAGLKLEBMA)
		{
			flag &= PDFNJAHLJND(INDEKEJGNPI, item);
		}
		return flag;
	}

	private void CMBOEILMPJG(IEnumerable<uint> LIIPPFLBKCJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HFANDMLOHDF.Clear();
		foreach (uint item in LIIPPFLBKCJ)
		{
			if (item == 0)
			{
				continue;
			}
			HFANDMLOHDF.Add(item);
			JPMKEFJFDCO dataById = LKPKEOCIFAI.ECLMFOMNIKG.GetDataById(item);
			if (dataById == null)
			{
				continue;
			}
			foreach (uint item2 in dataById.FALLDMFEAMH)
			{
				if (item2 != 0)
				{
					HFANDMLOHDF.Add(item2);
				}
			}
		}
		if (HFANDMLOHDF.Count == 0)
		{
			return;
		}
		foreach (uint item3 in HFANDMLOHDF)
		{
			CCOLLJIDBJB[item3] = true;
		}
		if (Singleton<OLOPEGPBALI>.Instance.AAGNOLEPHPC(OLOPEGPBALI.JIIHPOBAENM.Main))
		{
			JJKNCOLEFOO = (FPMEMJGMAJF)Delegate.Combine(JJKNCOLEFOO, (FPMEMJGMAJF)((int FBALCCPOKGO) =>
			{
				if (FBALCCPOKGO != -1000001)
				{
					JHELIIDAPID(HFANDMLOHDF);
				}
			}));
			JGMHFMDLDLN jGMHFMDLDLN = new JGMHFMDLDLN();
			jGMHFMDLDLN.FPDIIHPFOOC.AddRange(HFANDMLOHDF);
			jGMHFMDLDLN.IADFPNDOMEK = ADMOHHHBPKL.DarkZone;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jGMHFMDLDLN, JJKNCOLEFOO);
		}
		else
		{
			JHELIIDAPID(HFANDMLOHDF);
			JJKNCOLEFOO?.Invoke(-1000001);
		}
	}

	private void HCFLLJEFENB(OGKCJKMAHPC DCAPJGFNDFA)
	{
		NLEMMAPKKJH = DCAPJGFNDFA.CFFHPHLMJFF.HGOLLIJAOMA;
		AEEBDADJAED = DCAPJGFNDFA.CFFHPHLMJFF.FDNAHPFMOJH;
		CCOLLJIDBJB = DCAPJGFNDFA.CFFHPHLMJFF.OMEEHFKADOE;
		GFAPDEPJLFH = DCAPJGFNDFA.CFFHPHLMJFF.OFOKAMDGJAC;
		FDCOKDNNJOP = DCAPJGFNDFA.CFFHPHLMJFF.NMNBEKBLDIP;
		PIOODMLGABM = DCAPJGFNDFA.CFFHPHLMJFF.OPDDKKJDFHE;
		LoggerHelper.Info("[Tutorial] Uid: " + Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK);
		LoggerHelper.Info($"[Tutorial] TutorialDebug: {DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.TutorialDebug)}");
		LoggerHelper.Info($"[Tutorial] {PlatformLoginManager.PlatConfig.CurServerInfo}");
	}
}
