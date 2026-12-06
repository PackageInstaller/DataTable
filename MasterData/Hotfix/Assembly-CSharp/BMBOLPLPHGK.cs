using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

public class BMBOLPLPHGK : Singleton<BMBOLPLPHGK>
{
	[CompilerGenerated]
	private sealed class EBPAMEEBHIE
	{
		public BMBOLPLPHGK _003C_003E4__this;

		public uint pageId;

		public EBPAMEEBHIE()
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

		internal void EJEMDGOEGBG(int ret)
		{
			if (ret == -1000001)
			{
				_003C_003E4__this.FMFJJJCMFHN(ADMOHHHBPKL.System, pageId);
				_003C_003E4__this.OBHHHKDAEJF.Remove(pageId);
			}
		}
	}

	private MapField<uint, bool> NLEMMAPKKJH = new MapField<uint, bool>();

	private MapField<uint, bool> GFAPDEPJLFH = new MapField<uint, bool>();

	private readonly HashSet<uint> OBHHHKDAEJF = new HashSet<uint>();

	private readonly HashSet<uint> HFANDMLOHDF = new HashSet<uint>();

	private string NGJLPKNFLAN = "";

	public bool OPGAOMBCNOD;

	public bool PLBDHCLGGJN;

	public void DHANMJGGAFN()
	{
		LoggerHelper.Info("[LobbyTutorial] NetCmdLobbyTutorialData UnInit");
		JGFFNNFIMMO(ABLKHGKDAHO: false);
		FMPKMHAOHOM(DJBGJFBKOAB: false);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MANADHMCEMH>(AFKDMDMGOAJ.MsgScLobbyTutorialInfo, HCFLLJEFENB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DFBGHEMCPNG>(AFKDMDMGOAJ.MsgScLobbyTutorialSend, EMJHNKOIBHA);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BOHHEBJPHGO>(AFKDMDMGOAJ.MsgScLobbyTutorialFinish, IHDOFJPKABO);
	}

	public void IKFLOHIAJMH(string JPGEEBEBPAC)
	{
		NGJLPKNFLAN = JPGEEBEBPAC;
		ECNFMICNNBG.CGOLMBEAJIA(new global::NFAFDIIFOCP<HGLGKEONNKK>(new HGLGKEONNKK
		{
			BJCJGFONDCH = JPGEEBEBPAC
		}, COGIFCPCMAD));
	}

	private void ADCPBIFFKDC(IEnumerable<uint> LIIPPFLBKCJ, FPMEMJGMAJF JJKNCOLEFOO = null, bool IGFDKGHPMNP = false)
	{
		if (LIIPPFLBKCJ == null)
		{
			JJKNCOLEFOO?.Invoke(-1000002);
			return;
		}
		HFANDMLOHDF.Clear();
		foreach (uint item in LIIPPFLBKCJ)
		{
			if (item == 0)
			{
				continue;
			}
			HFANDMLOHDF.Add(item);
			IAAPFJDJJHG dataById = LKPKEOCIFAI.OGIHCOGFMIK.GetDataById(item);
			if (dataById == null)
			{
				continue;
			}
			foreach (uint item2 in dataById.KBOHHHCGPCA)
			{
				HFANDMLOHDF.Add(item2);
			}
		}
		if (HFANDMLOHDF.Count == 0)
		{
			JJKNCOLEFOO?.Invoke(-1000002);
			return;
		}
		List<uint> list = new List<uint>();
		foreach (uint item3 in HFANDMLOHDF)
		{
			if (LKPKEOCIFAI.OGIHCOGFMIK.GetDataById(item3) == null)
			{
				list.Add(item3);
			}
		}
		foreach (uint item4 in list)
		{
			LoggerHelper.Error($"<color=red>[LobbyTutorial] [策划bug] 配置了不存在的GroupId:{item4}, 从完成组中剔除!</color>");
			HFANDMLOHDF.Remove(item4);
		}
		JJKNCOLEFOO = (FPMEMJGMAJF)Delegate.Combine(JJKNCOLEFOO, (FPMEMJGMAJF)((int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO != -1000001)
			{
				LoggerHelper.Error("<color=red>[LobbyTutorial - System] Net SendFinished ErrorCode.Failed</color>");
			}
			else
			{
				LoggerHelper.Info($"[LobbyTutorial - System] Net SendFinished: {((object)HFANDMLOHDF).NGIDNAJGJGE()}  Frame: {Time.frameCount}");
			}
		}));
		CFHHHCBLHFH cFHHHCBLHFH = new CFHHHCBLHFH();
		cFHHHCBLHFH.JBPDIDKHCFN.AddRange(HFANDMLOHDF);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(cFHHHCBLHFH, JJKNCOLEFOO);
		foreach (uint item5 in HFANDMLOHDF)
		{
			NLEMMAPKKJH[item5] = true;
		}
		LoggerHelper.Info("<color=red>[LobbyTutorial] 完成多个组:" + ((object)HFANDMLOHDF).NGIDNAJGJGE() + "</color>");
	}

	public bool GHNBGJIIIKH(uint FCPGFIFHLFO)
	{
		LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(FCPGFIFHLFO, ignoreEmpty: true);
		if (dataById != null)
		{
			NBCKIMFGDHN dataById2 = LKPKEOCIFAI.FLPCOBADCDF.GetDataById(dataById.PMCABJDFNDH, ignoreEmpty: true);
			if (dataById2 != null)
			{
				foreach (uint item in dataById2.IEFEGJGGKMH)
				{
					KIFAHDCJPML dataById3 = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(item);
					if (dataById3 != null && NLHOIDPAKOP(dataById3.FIPEMHKGJEO))
					{
						return DPFKGPILOPC(dataById3.FIPEMHKGJEO);
					}
				}
			}
		}
		return true;
	}

	public bool CHBHOPHEGHL(uint DONIJOKCEHD)
	{
		bool value;
		return NLEMMAPKKJH.TryGetValue(DONIJOKCEHD, out value) & value;
	}

	public bool JDOOAPBLOHP()
	{
		return PLBDHCLGGJN;
	}

	private void HCFLLJEFENB(MANADHMCEMH DCAPJGFNDFA)
	{
		LoggerHelper.Info("onResponseTutorialInfo");
		NLEMMAPKKJH = DCAPJGFNDFA.FDAEEHIKMNK;
		GFAPDEPJLFH = DCAPJGFNDFA.OFOKAMDGJAC;
		LoggerHelper.Info($"[LobbyTutorial] systemFinished Net ReceiveFinished: {NLEMMAPKKJH}");
		LoggerHelper.Info($"[LobbyTutorial] systemSends Net ReceiveFinished: {GFAPDEPJLFH}");
		JGFFNNFIMMO(ABLKHGKDAHO: true);
	}

	public void LPGHBBNLIFA()
	{
		LoggerHelper.Info("[LobbyTutorial] NetCmdLobbyTutorialData Init");
		JGFFNNFIMMO(ABLKHGKDAHO: false);
		FMPKMHAOHOM(DJBGJFBKOAB: false);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MANADHMCEMH>(AFKDMDMGOAJ.MsgScLobbyTutorialInfo, HCFLLJEFENB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DFBGHEMCPNG>(AFKDMDMGOAJ.MsgScLobbyTutorialSend, EMJHNKOIBHA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BOHHEBJPHGO>(AFKDMDMGOAJ.MsgScLobbyTutorialFinish, IHDOFJPKABO);
	}

	[CompilerGenerated]
	private void LCKCCBLOLBA(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO != -1000001)
		{
			LoggerHelper.Error("<color=red>[LobbyTutorial - System] Net SendFinished ErrorCode.Failed</color>");
		}
		else
		{
			LoggerHelper.Info($"[LobbyTutorial - System] Net SendFinished: {((object)HFANDMLOHDF).NGIDNAJGJGE()}  Frame: {Time.frameCount}");
		}
	}

	private void IHDOFJPKABO(BOHHEBJPHGO DCAPJGFNDFA)
	{
		LoggerHelper.Info("<color=red>[LobbyTutorial]收到 服务器数据 完成多个组: " + ((object)DCAPJGFNDFA.JBPDIDKHCFN).NGIDNAJGJGE() + "</color>");
		for (int i = 0; i < DCAPJGFNDFA.JBPDIDKHCFN.Count; i++)
		{
			NLEMMAPKKJH[DCAPJGFNDFA.JBPDIDKHCFN[i]] = true;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(300006u, null);
	}

	public void FMPKMHAOHOM(bool DJBGJFBKOAB)
	{
		LoggerHelper.Info($"[LobbyTutorial] NetCmdLobbyTutorialData SetHasRetryRequestTutorialInfo {DJBGJFBKOAB}");
		PLBDHCLGGJN = DJBGJFBKOAB;
	}

	public void HIEEPMPIBJD()
	{
		LoggerHelper.Info("[LobbyTutorial] NetCmdLobbyTutorialData ClearData");
		NLEMMAPKKJH.Clear();
		GFAPDEPJLFH.Clear();
		HFANDMLOHDF.Clear();
		OBHHHKDAEJF.Clear();
		JGFFNNFIMMO(ABLKHGKDAHO: false);
		FMPKMHAOHOM(DJBGJFBKOAB: false);
	}

	public bool CHBHOPHEGHL(RepeatedField<uint> LIIPPFLBKCJ)
	{
		bool flag = true;
		for (int i = 0; i < LIIPPFLBKCJ.Count; i++)
		{
			uint dONIJOKCEHD = LIIPPFLBKCJ[i];
			flag &= CHBHOPHEGHL(dONIJOKCEHD);
		}
		return flag;
	}

	public bool JKEBMKNCAKN()
	{
		return Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyMayling);
	}

	public void FJMEKDNPGFL(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LoggerHelper.Info("[LobbyTutorial] NetCmdLobbyTutorialData RequestTutorialInfo");
		if (ELCLECKEIGP.PCLGMFHGCAL() && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Lobby))
		{
			LoggerHelper.Info($"[LobbyTutorial] NetCmdLobbyTutorialData RequestTutorialInfo 2,  Count={NLEMMAPKKJH.Count}");
			HNHNCEIGHGM dKMPBDOFJNA = new HNHNCEIGHGM();
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
		}
	}

	public void KDLKCGHCOMM(uint GLMHFKJLMDP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HHHPHCBGMNI hHHPHCBGMNI = new HHHPHCBGMNI();
		HHHPHCBGMNI.LPBPJFACCNF.FLGNAPMMNLG fLGNAPMMNLG = new HHHPHCBGMNI.LPBPJFACCNF.FLGNAPMMNLG();
		fLGNAPMMNLG.OMPKIALFHKL = GLMHFKJLMDP;
		(uint, uint) tuple = Singleton<FHBNACNALEO>.Instance.PHJMIMBMIEN(GLMHFKJLMDP);
		uint item = tuple.Item1;
		uint item2 = tuple.Item2;
		fLGNAPMMNLG.DJJLILLNKDF = item;
		fLGNAPMMNLG.NBJEJPIKNFM = item2;
		fLGNAPMMNLG.FCAIELCBINH = 0u;
		hHHPHCBGMNI.PFHOELLBLBF.Add(fLGNAPMMNLG);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hHHPHCBGMNI, JJKNCOLEFOO);
	}

	private void COGIFCPCMAD(int IKNIIJBFJOC)
	{
		OGBKIJHEBNO(IKNIIJBFJOC);
	}

	public void BPHNMCHFPIF(IEnumerable<uint> LIIPPFLBKCJ, FPMEMJGMAJF JJKNCOLEFOO = null, bool IGFDKGHPMNP = false)
	{
		ADCPBIFFKDC(LIIPPFLBKCJ, JJKNCOLEFOO, IGFDKGHPMNP);
	}

	public bool HGGFBLOAKBE(PGCEMCDNEJI LIFFKIBCIPL)
	{
		foreach (uint item in OBHHHKDAEJF)
		{
			HNPDBOFHFHA dataById = LKPKEOCIFAI.DKELLAFCEJP.GetDataById(item);
			if (dataById == null || dataById.AGIAEBKPEIM.Count == 0)
			{
				continue;
			}
			foreach (KeyValuePair<uint, uint> item2 in dataById.AGIAEBKPEIM)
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

	public bool ODDLCKBLNOL()
	{
		return Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyDailyDrink);
	}

	private void OGBKIJHEBNO(int IKNIIJBFJOC)
	{
		if (IKNIIJBFJOC != -1000001)
		{
			LoggerHelper.Info("<color=red>GM命令失败!!!</color>");
		}
		else
		{
			LoggerHelper.Info("<color=red>执行" + NGJLPKNFLAN + "命令！</color>");
		}
	}

	public bool PDFNJAHLJND(uint DDDBJCFCICI)
	{
		return GFAPDEPJLFH.ContainsKey(DDDBJCFCICI);
	}

	public void MNGDGJKNOMC(uint DONIJOKCEHD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (NLEMMAPKKJH.ContainsKey(DONIJOKCEHD))
		{
			LoggerHelper.Info($"[Lobby Tutorial] SendTutorialFinish!  {DONIJOKCEHD} 已经完成，不需要再发送完成");
			JJKNCOLEFOO?.Invoke(-1000002);
		}
		else
		{
			BPHNMCHFPIF(new List<uint> { DONIJOKCEHD }, JJKNCOLEFOO);
		}
	}

	private void EMJHNKOIBHA(DFBGHEMCPNG DCAPJGFNDFA)
	{
		foreach (KeyValuePair<uint, uint> item in DCAPJGFNDFA.LOICCCNFFCA)
		{
			LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item.Key);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(41309u, false);
	}

	public void GIDJHHNGOFP(uint DDDBJCFCICI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EBPAMEEBHIE CS_0024_003C_003E8__locals8 = new EBPAMEEBHIE();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.pageId = DDDBJCFCICI;
		OBHHHKDAEJF.Add(CS_0024_003C_003E8__locals8.pageId);
		JJKNCOLEFOO = (FPMEMJGMAJF)Delegate.Combine(JJKNCOLEFOO, (FPMEMJGMAJF)((int ret) =>
		{
			if (ret == -1000001)
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.FMFJJJCMFHN(ADMOHHHBPKL.System, CS_0024_003C_003E8__locals8.pageId);
				CS_0024_003C_003E8__locals8._003C_003E4__this.OBHHHKDAEJF.Remove(CS_0024_003C_003E8__locals8.pageId);
			}
		}));
		MJANMMKMCCP dKMPBDOFJNA = new MJANMMKMCCP
		{
			JIHMJKMMILL = CS_0024_003C_003E8__locals8.pageId
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void EONPBBAJGFH()
	{
		IKFLOHIAJMH("GMLobbyFinishAllTutorial");
	}

	public bool ONDEGGJDBLH()
	{
		bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyDailyDrink);
		bool flag2 = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyDailiyMeal);
		return flag | flag2;
	}

	public void JGFFNNFIMMO(bool ABLKHGKDAHO)
	{
		LoggerHelper.Info($"[LobbyTutorial] NetCmdLobbyTutorialData SetHasReceiveSrvData {ABLKHGKDAHO}");
		OPGAOMBCNOD = ABLKHGKDAHO;
	}

	public void FMFJJJCMFHN(ADMOHHHBPKL INDEKEJGNPI, uint DDDBJCFCICI)
	{
		if (GFAPDEPJLFH.ContainsKey(DDDBJCFCICI))
		{
			GFAPDEPJLFH[DDDBJCFCICI] = true;
		}
		else
		{
			GFAPDEPJLFH.Add(DDDBJCFCICI, value: true);
		}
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
			flag &= PDFNJAHLJND(item);
		}
		return flag;
	}

	public bool DPFKGPILOPC(RepeatedField<uint> MAFPLENALPH)
	{
		if (MAFPLENALPH.IndexOf(605u) > -1)
		{
			return Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyDailyDrink);
		}
		if (MAFPLENALPH.IndexOf(604u) > -1)
		{
			return Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyDailiyMeal);
		}
		if (MAFPLENALPH.IndexOf(607u) > -1)
		{
			return Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyGacha);
		}
		if (MAFPLENALPH.IndexOf(601u) > -1)
		{
			return Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyDualInteraction);
		}
		return true;
	}

	public void CNOPNJFBEBN()
	{
		IKFLOHIAJMH("GMLobbyCleanAllTutorial");
	}

	private void AHHLOJLFPGH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA != null && DKMPBDOFJNA.NGKDJOAJPGD != null && DKMPBDOFJNA.NGKDJOAJPGD is uint && (uint)DKMPBDOFJNA.NGKDJOAJPGD != 0)
		{
			_ = 44001;
		}
	}

	public bool HJJOBLKCDJA()
	{
		return OPGAOMBCNOD;
	}

	public bool NLHOIDPAKOP(RepeatedField<uint> MAFPLENALPH)
	{
		if (MAFPLENALPH.IndexOf(605u) > -1 || MAFPLENALPH.IndexOf(607u) > -1 || MAFPLENALPH.IndexOf(604u) > -1 || MAFPLENALPH.IndexOf(601u) > -1)
		{
			return true;
		}
		return false;
	}
}
