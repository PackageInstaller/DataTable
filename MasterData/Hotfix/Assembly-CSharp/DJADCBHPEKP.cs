using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class DJADCBHPEKP : ICNHFIGEPKN
{
	private global::EAEKNAHJFJK<OLHHFICLEKO> ANNLJAHCOJD = new global::EAEKNAHJFJK<OLHHFICLEKO>();

	private bool NHEABDNHJKF;

	private bool EPMCLPAFKIE;

	private bool COOGMJHMHPG;

	private void DCBJJAEAKEF()
	{
	}

	private void CEDALOOLDEN()
	{
		LFGIEJDBGNH();
		ANNLJAHCOJD.PADJHECFOCO();
	}

	protected override bool KCOJFMBHIJF(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Network))
		{
			LoggerHelper.Info("[新暗区重连诊断] 开始连接:重拨暗区网关(OnBeforeReConnectServer)");
		}
		DMAIBPDOCDD.GLGAAMDOICB?.OIKPPPGIHPB();
		IFDFPIGHBAG.JGOBFFOHCHL?.HBHODJPFKLG();
		Singleton<MessageSystemEx>.Instance.SendMessage(4011u, null);
		return base.KCOJFMBHIJF(FFFGAJGEOLP, KLEKEKBHFIK, KADMGCKFHND);
	}

	private bool CHEIFNOKJEC()
	{
		CEBFIIEDKFD cEBFIIEDKFD = new CEBFIIEDKFD();
		cEBFIIEDKFD.IDCDOBMGOKG = DMAIBPDOCDD.MHLBKMBMMJI.CEHFLNFNONE.BDFOCHGIHLA.IDCDOBMGOKG;
		cEBFIIEDKFD.BKAGOCOOCAE = DMAIBPDOCDD.GLGAAMDOICB?.MFNEGFDAJDO() ?? 0;
		ICNKKIBOOAG.NMIEEMMOGEP nMIEEMMOGEP = IFDFPIGHBAG.JGOBFFOHCHL;
		if (nMIEEMMOGEP != null)
		{
			cEBFIIEDKFD.MDDKNJNEOHB = nMIEEMMOGEP.PNDOMLBMJHC.GHMHBDGPHFI(nMIEEMMOGEP.NBGBKMLCCMI());
		}
		BNDGGPJEFLA.PJJDODHEOAJ(cEBFIIEDKFD);
		DOEGJIBLCOE.PLGDOJJPNPJ("DarKov 向服务器发送心跳");
		return true;
	}

	private unsafe void NGNPAPEHGFN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (ushort)(*unchecked((float*)(nint)/*Error near IL_0003: Stack underflow*/));
			/*Error near IL_0004: Invalid metadata token*/;
		}
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1010004u, HHFNGELGKNK);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1010005u, NGNPAPEHGFN);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(160011u, GFPBBIHBLNF);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(160013u, PLEMOGGEELG);
		BNDGGPJEFLA.LAJFHCIHOJL<OLHHFICLEKO>(AFKDMDMGOAJ.MsgScDarkovHeartBeat, LNJMECCPAJE);
		FFFGAJGEOLP.GIHKAGKCKEL.PGHDJKOIEHN += DCBJJAEAKEF;
		ANNLJAHCOJD.CDMLGPHDLGG(CHEIFNOKJEC);
		ANNLJAHCOJD.HPNADAFMNJF(LENFIGPMJFG);
		ANNLJAHCOJD.LKICNMFCGLG = 5f;
		ANNLJAHCOJD.ALOOAHPEFHI = 10f;
		ANNLJAHCOJD.ADHHDBJPJII = 10f;
		CEDALOOLDEN();
	}

	private void IGDFIDFGNCJ(float PLIPDMNENFK)
	{
		float num = ANNLJAHCOJD.ALOOAHPEFHI * 0.5f;
		if (PLIPDMNENFK > num)
		{
			if (!COOGMJHMHPG)
			{
				COOGMJHMHPG = true;
				LoggerHelper.Error($"[DarKov对时] 心跳间隔配置 {PLIPDMNENFK}s 超过收包看门狗 {ANNLJAHCOJD.ALOOAHPEFHI}s 的一半, " + $"已钳到 {num}s; 请改小 heartbeat_interval_duration_ms 或同步放大 ReceiveInterval/LostInterval");
			}
			PLIPDMNENFK = num;
		}
		ANNLJAHCOJD.LKICNMFCGLG = PLIPDMNENFK;
	}

	protected override bool DKFKCMCHGEI(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		if (!base.DKFKCMCHGEI(FFFGAJGEOLP, KLEKEKBHFIK, KADMGCKFHND))
		{
			return false;
		}
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Network))
		{
			LoggerHelper.Info("[新暗区重连诊断] ③ 连接成功:暗区网关重拨+relogin 完成,恢复心跳,随后触发热重连管线");
		}
		ANNLJAHCOJD.PADJHECFOCO();
		return true;
	}

	private bool LENFIGPMJFG()
	{
		return DMAIBPDOCDD.GLGAAMDOICB?.GPFCAMBKMHI ?? true;
	}

	private void LFGIEJDBGNH()
	{
		NHEABDNHJKF = false;
		EPMCLPAFKIE = false;
		COOGMJHMHPG = false;
	}

	private void HHFNGELGKNK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OBOONDNMPED<ICNHFIGEPKN>(JDMEEOAMAEI);
	}

	private void PLEMOGGEELG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Network))
		{
			LoggerHelper.Info("[新暗区重连诊断] round ended, close DarKov channel without reconnect");
		}
		OBOONDNMPED<JBKJMDMOBLL>(JDMEEOAMAEI);
		Singleton<OLOPEGPBALI>.Instance.GHEBOBABACM();
	}

	private void LNJMECCPAJE(OLHHFICLEKO FPDPPOEAFON)
	{
		ANNLJAHCOJD.ANCPEMKMHNA(FPDPPOEAFON);
		DMAIBPDOCDD.GLGAAMDOICB?.MOMJJFBIEGI(FPDPPOEAFON);
	}

	public override void LKOLLIOIEBI(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
		bool flag = KKCKODPIGNM.ECHJPHBBCLB.Connected_Login != JDMEEOAMAEI.GIHKAGKCKEL.OIEEJNMMBEE;
		bool flag2 = (ANNLJAHCOJD.NBPCNALIAKC() || ANNLJAHCOJD.KHMLKCHJBDP()) | flag;
		if (!flag)
		{
			FFFGAJGEOLP.GIHKAGKCKEL.NBFHDABCPBK(flag2 ? HBBBADBKHDA.FHCAKBGNMBD.OnReconnectDisplayOpen : HBBBADBKHDA.FHCAKBGNMBD.OnDialogDisplayClose);
			if (!DMAIBPDOCDD.MHCICDPBNPD.DPNKNGCHECH())
			{
				return;
			}
			CKCCGCCGMEH cKCCGCCGMEH = DMAIBPDOCDD.GLGAAMDOICB;
			if (cKCCGCCGMEH != null && cKCCGCCGMEH.GPFCAMBKMHI)
			{
				IGDFIDFGNCJ(cKCCGCCGMEH.PPOBBOGGBPO);
			}
			ANNLJAHCOJD.GJJIKFDBEEA();
			string MOCNOCHBIGD;
			if (ANNLJAHCOJD.BJPOINCHHIL())
			{
				DOEGJIBLCOE.PLGDOJJPNPJ("DarKov 断网重连请求");
				if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Network))
				{
					LoggerHelper.Info("[新暗区重连诊断] ② 开始连接:心跳判定连接丢失,发起 TryReconnect 自动重连");
				}
				ANNLJAHCOJD.FANBMNGPLKC();
				DGCDGLINMAD();
			}
			else if (!ANNLJAHCOJD.GABIINNFGKN && cKCCGCCGMEH != null && cKCCGCCGMEH.JDBBDLAJJIF(out MOCNOCHBIGD))
			{
				cKCCGCCGMEH.AJPCNENGEMD();
				ANNLJAHCOJD.FANBMNGPLKC();
				DGCDGLINMAD();
			}
		}
		if (flag2 != NHEABDNHJKF)
		{
			DOEGJIBLCOE.PLGDOJJPNPJ($"DarKov 更新网络丢失状态 hasLost={ANNLJAHCOJD.NBPCNALIAKC()} disConnect={ANNLJAHCOJD.KHMLKCHJBDP()}");
			NHEABDNHJKF = flag2;
			if (flag2 && IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Network))
			{
				LoggerHelper.Info($"[新暗区重连诊断] ① 触发断网:检测到连接丢失(lost={ANNLJAHCOJD.NBPCNALIAKC()} disconnect={ANNLJAHCOJD.KHMLKCHJBDP()} monitorLost={flag})");
			}
			if (FFFGAJGEOLP.GIHKAGKCKEL is LEIPAOOEBIJ lEIPAOOEBIJ)
			{
				lEIPAOOEBIJ.IJKIKOBFMFP(flag2, this);
			}
		}
	}

	private unsafe void GFPBBIHBLNF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (ushort)(*unchecked((float*)(nint)/*Error near IL_0003: Stack underflow*/));
			/*Error near IL_0004: Invalid metadata token*/;
		}
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, global::LKIEDBJHDOG<KKCKODPIGNM> PPDCFMMNJGJ)
	{
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1010004u, HHFNGELGKNK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1010005u, NGNPAPEHGFN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(NMGEPGLEION.ForceStopDarKov, GFPBBIHBLNF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(NMGEPGLEION.DarKovRoundEnded, PLEMOGGEELG);
		BNDGGPJEFLA.GGBAEPMBPOH<OLHHFICLEKO>(AFKDMDMGOAJ.MsgScDarkovHeartBeat, LNJMECCPAJE);
		FFFGAJGEOLP.GIHKAGKCKEL.PGHDJKOIEHN -= DCBJJAEAKEF;
		FFFGAJGEOLP.GIHKAGKCKEL.NBFHDABCPBK(HBBBADBKHDA.FHCAKBGNMBD.OnDialogDisplayClose);
		DMAIBPDOCDD.LCCKJLDEKND?.KBDIDMBGECK(this);
		ANNLJAHCOJD.PCHDMFHOALF(CHEIFNOKJEC);
		ANNLJAHCOJD.FANBMNGPLKC();
	}
}
