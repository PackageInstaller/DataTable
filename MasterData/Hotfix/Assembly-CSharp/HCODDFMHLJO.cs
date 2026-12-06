using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class HCODDFMHLJO : INMFMEFPLDH
{
	[CompilerGenerated]
	private sealed class AEIHPMLPBFO
	{
		public PDKKCMKOBFH s;

		public AEIHPMLPBFO()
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

		internal void MIKOFCKEDCM()
		{
			s.FEIICBGIENJ(new HGIBLGFJCFG());
		}
	}

	[CompilerGenerated]
	private sealed class OBEHDDBBDNJ
	{
		public RuntimeCharacterTimelineTestCameraManager cam;

		public OPECCPMHBLH viewer;

		public RuntimeCharacterTimelineTestManager stage;

		internal float BMLAGNLCFNC()
		{
			return (float)viewer.PHIOLEJNDGP;
		}

		public OBEHDDBBDNJ()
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

		internal void HEDHDOFKGKG(float v)
		{
			viewer.PFPGPLBIKCB(v);
		}

		internal void CPOCEKFELGL(bool on)
		{
			if (stage != null)
			{
				stage.FEOOCJGCIKJ(on);
			}
		}

		internal float GMPNPNMDNGD()
		{
			return cam.IJNKMELAMPO;
		}

		internal void OGHAMJHCOON(bool on)
		{
			if (stage != null)
			{
				stage.HGDABOJMMMG(on);
			}
		}

		internal void HKHKCBFHOGB(float v)
		{
			cam.IJNKMELAMPO = v;
		}
	}

	[CompilerGenerated]
	private sealed class LCPJBKABAED
	{
		public int captured;

		public HCODDFMHLJO _003C_003E4__this;

		public LCPJBKABAED()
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

		internal void IOCIBOEIGMD()
		{
			_003C_003E4__this.NKILOPHLCAE(captured);
		}
	}

	private const float KHFPKEKPLLG = 140f;

	private const float PPHNNPADOFE = 220f;

	private const float EIDJCOAOHCP = 270f;

	private const float DMEMBAOHPFC = 64f;

	private const float ILMFDEIKMEP = 10f;

	private const float NGCCKDNBDCE = 250f;

	private const float HOOEKMMKNBP = 1f;

	private const float PPBKGLIAIKN = 700f;

	private const float AONMINEHBIA = 136f;

	private const float OCCCMOPGOPN = 548f;

	private const float DIOEPKOGBDB = 72f;

	private static readonly COJCNPDKJBH[] JBPDIDKHCFN = new COJCNPDKJBH[3]
	{
		new MIDFDDBHIMG(),
		new DMLJAPPFHKL(),
		new OKDOPPGPADJ()
	};

	private readonly bool PHHBDOFNBOC;

	private int AMNNIOPLEHG;

	private float PPMKJKFCELJ = 220f;

	private float ILIHBMBKMAK = 270f;

	private LEJFFFDIHEO EKIFNCJAABB;

	private readonly List<LEJFFFDIHEO> FLALBDBPAFE = new List<LEJFFFDIHEO>();

	private int CDHHDLOGFFH => Mathf.Clamp(AMNNIOPLEHG, 0, JBPDIDKHCFN.Length - 1);

	private COJCNPDKJBH BJEFHEKAGAD => JBPDIDKHCFN[CDHHDLOGFFH];

	private float DFNBDOGNCPM => ILIHBMBKMAK - 16f;

	private void FDHLGFCLBLJ(PDKKCMKOBFH ILNNHDBMNMF)
	{
		using (ILNNHDBMNMF.APKANOENDKA((AJMHJCDCOGL st) =>
		{
			st.PKOLECOIGEK = GFHFGNBNGKC.HFMCDDPKIHL;
		}))
		{
			using (ILNNHDBMNMF.HEJPILMKMAL(0f, 0f, GMMOMGEMNBG: true))
			{
				ILNNHDBMNMF.ODABMLGKIBL("当前角色", 12, GFHFGNBNGKC.IIKACOPPOAI);
				OPECCPMHBLH oPECCPMHBLH = OPECCPMHBLH.PALIFCKHMGC();
				if (oPECCPMHBLH.OMPKIALFHKL == 0)
				{
					ILNNHDBMNMF.ODABMLGKIBL("未选择", 12, GFHFGNBNGKC.IIKACOPPOAI);
					return;
				}
				ILNNHDBMNMF.GPCAEFFCAME(oPECCPMHBLH.JPCAGGHMNCH(oPECCPMHBLH.OMPKIALFHKL), 72f);
				ILNNHDBMNMF.ODABMLGKIBL(oPECCPMHBLH.HILFIDHIIPI(oPECCPMHBLH.OMPKIALFHKL));
				ILNNHDBMNMF.ODABMLGKIBL($"#{oPECCPMHBLH.OMPKIALFHKL}", 12, GFHFGNBNGKC.IIKACOPPOAI);
				List<uint> list = oPECCPMHBLH.OHGHIELHHMM();
				if (list.Count > 0)
				{
					uint eICKOKPLAJM = ((oPECCPMHBLH.HOHEFNPLCLH != 0) ? oPECCPMHBLH.HOHEFNPLCLH : list.get_Item(0));
					ILNNHDBMNMF.ODABMLGKIBL(oPECCPMHBLH.EGPGBJAHEAH(eICKOKPLAJM), 12, GFHFGNBNGKC.IIKACOPPOAI);
				}
				ILNNHDBMNMF.ODABMLGKIBL(oPECCPMHBLH.HKIAHPPIIPP ? ("已加载 " + OPECCPMHBLH.BNNBEABCPGC(oPECCPMHBLH.DEJHKFNMLIE)) : "未加载", 12, GFHFGNBNGKC.IIKACOPPOAI);
			}
		}
	}

	private void FOLDOLHMOAO(PDKKCMKOBFH ILNNHDBMNMF)
	{
		using (ILNNHDBMNMF.APKANOENDKA((AJMHJCDCOGL st) =>
		{
			st.PKOLECOIGEK = GFHFGNBNGKC.HFMCDDPKIHL;
		}))
		{
			ILNNHDBMNMF.EFDKONBCKGP(PHHBDOFNBOC ? "▶ 展开" : "◀ 收起", JFAFEGMDFJO).KOIAPPBENEP();
		}
	}

	public HCODDFMHLJO(bool IKICGKNBOPL)
		: this(IKICGKNBOPL, 0)
	{
	}

	public HCODDFMHLJO()
		: this(IKICGKNBOPL: false, 0)
	{
	}

	public void LCDPGLOIAGK(PDKKCMKOBFH ILNNHDBMNMF)
	{
		bool flag = OPECCPMHBLH.PALIFCKHMGC().GCBMJAOPNKP;
		PPMKJKFCELJ = 220f;
		ILIHBMBKMAK = (flag ? 250f : 270f);
		float fGCMPAFPBJP = (PHHBDOFNBOC ? 140f : (PPMKJKFCELJ + ILIHBMBKMAK + 64f + 1f + 18f + 16f + 10f));
		using (ILNNHDBMNMF.APKANOENDKA((AJMHJCDCOGL st) =>
		{
			st.PKOLECOIGEK = GFHFGNBNGKC.IFGFPEEOAAO;
		}))
		{
			using (ILNNHDBMNMF.HEJPILMKMAL(fGCMPAFPBJP, 0f, GMMOMGEMNBG: true))
			{
				if (PHHBDOFNBOC)
				{
					FOLDOLHMOAO(ILNNHDBMNMF);
					ILNNHDBMNMF.DBNEFOPCMLM(6f);
					OLPINLJELAB(ILNNHDBMNMF);
					return;
				}
				using (ILNNHDBMNMF.KNMOONJHJPI())
				{
					MFMLFLBGEIK(ILNNHDBMNMF);
					ILNNHDBMNMF.LIELPGJGMMN();
					BBPJCJPKFOC(ILNNHDBMNMF);
					NPMIOJMADMN(ILNNHDBMNMF);
				}
			}
		}
	}

	private void KEIHDJNBJDH()
	{
		RuntimeCharacterTimelineTestUIManager runtimeCharacterTimelineTestUIManager = RuntimeCharacterTimelineTestUIManager.IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestUIManager == null || EKIFNCJAABB == null)
		{
			return;
		}
		for (int num = EKIFNCJAABB.KLHFEKGGHDN.childCount - 1; num >= 0; num--)
		{
			GameObject gameObject = EKIFNCJAABB.KLHFEKGGHDN.GetChild(num).gameObject;
			gameObject.transform.SetParent(null, worldPositionStays: false);
			Object.Destroy(gameObject);
		}
		PDKKCMKOBFH pDKKCMKOBFH = new PDKKCMKOBFH(runtimeCharacterTimelineTestUIManager, EKIFNCJAABB.KLHFEKGGHDN, PKILOEAGIBG: false, DFNBDOGNCPM);
		using (pDKKCMKOBFH.APKANOENDKA((AJMHJCDCOGL st) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000d: Stack underflow*/ < /*Error near IL_000d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0012: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0016: Stack underflow*/ > /*Error near IL_0012: ldloc 199 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error: End of method reached without returning.*/;
		}))
		{
			using (pDKKCMKOBFH.HEJPILMKMAL())
			{
				BJEFHEKAGAD.LCDPGLOIAGK(pDKKCMKOBFH);
			}
		}
		pDKKCMKOBFH.HCDNCNAOHCF();
		if (pDKKCMKOBFH.MEEDMDMIPFM != null)
		{
			EKIFNCJAABB.EIDIBPDDAPG = pDKKCMKOBFH.MEEDMDMIPFM.EIDIBPDDAPG;
			EKIFNCJAABB.JBBOHAIBAIC();
		}
	}

	private void OLPINLJELAB(PDKKCMKOBFH ILNNHDBMNMF)
	{
		AEIHPMLPBFO CS_0024_003C_003E8__locals5 = new AEIHPMLPBFO();
		CS_0024_003C_003E8__locals5.s = ILNNHDBMNMF;
		CS_0024_003C_003E8__locals5.s.EFDKONBCKGP("重置镜头", KNBGMMPIOMB);
		CS_0024_003C_003E8__locals5.s.EFDKONBCKGP("打开角色查看器", () =>
		{
			CS_0024_003C_003E8__locals5.s.FEIICBGIENJ(new HGIBLGFJCFG());
		});
		CS_0024_003C_003E8__locals5.s.EFDKONBCKGP("返回", DJLHJIONFMM);
	}

	private static void KNBGMMPIOMB()
	{
		if (RuntimeCharacterTimelineTestCameraManager.IMEHFOJFKKB != null)
		{
			RuntimeCharacterTimelineTestCameraManager.IMEHFOJFKKB.NHFEPBMJPIF();
		}
	}

	private void NKILOPHLCAE(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE != AMNNIOPLEHG && JFDBEBMJNEE >= 0 && JFDBEBMJNEE < JBPDIDKHCFN.Length)
		{
			AMNNIOPLEHG = JFDBEBMJNEE;
			for (int i = 0; i < FLALBDBPAFE.Count; i++)
			{
				FLALBDBPAFE.get_Item(i).MFHFBJCJIML(i == AMNNIOPLEHG);
			}
			KEIHDJNBJDH();
		}
	}

	public HCODDFMHLJO(bool IKICGKNBOPL, int IONAIAOHHCM)
	{
		PHHBDOFNBOC = IKICGKNBOPL;
		AMNNIOPLEHG = IONAIAOHHCM;
	}

	private void NPMIOJMADMN(PDKKCMKOBFH ILNNHDBMNMF)
	{
		using (ILNNHDBMNMF.APKANOENDKA((AJMHJCDCOGL st) =>
		{
			st.PKOLECOIGEK = GFHFGNBNGKC.IFGFPEEOAAO;
			st.CDMJDHGJKLE = GFHFGNBNGKC.CDMJDHGJKLE;
		}))
		{
			using (ILNNHDBMNMF.HEJPILMKMAL(ILIHBMBKMAK, 700f, GMMOMGEMNBG: true))
			{
				ILNNHDBMNMF.CPBCCELOMJJ.gameObject.AddComponent<RectMask2D>();
				EKIFNCJAABB = ILNNHDBMNMF.BEIFIPMNHPA(BJEFHEKAGAD, DFNBDOGNCPM);
			}
		}
	}

	private void JFAFEGMDFJO()
	{
		RuntimeCharacterTimelineTestUIManager runtimeCharacterTimelineTestUIManager = RuntimeCharacterTimelineTestUIManager.IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestUIManager != null)
		{
			runtimeCharacterTimelineTestUIManager.MHHOGMPLMFE(new HCODDFMHLJO(!PHHBDOFNBOC, AMNNIOPLEHG));
		}
	}

	private static void DJLHJIONFMM()
	{
		OPECCPMHBLH.NOINKNDKHDI();
		RuntimeCharacterTimelineTestActorManager runtimeCharacterTimelineTestActorManager = RuntimeCharacterTimelineTestActorManager.IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestActorManager != null)
		{
			runtimeCharacterTimelineTestActorManager.NIJCKENBIHJ();
			Object.Destroy(runtimeCharacterTimelineTestActorManager.gameObject);
		}
		RuntimeCharacterTimelineTestUIManager runtimeCharacterTimelineTestUIManager = RuntimeCharacterTimelineTestUIManager.IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestUIManager != null)
		{
			Object.Destroy(runtimeCharacterTimelineTestUIManager.gameObject);
		}
		RuntimeCharacterTimelineTestInputManager runtimeCharacterTimelineTestInputManager = RuntimeCharacterTimelineTestInputManager.IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestInputManager != null)
		{
			Object.Destroy(runtimeCharacterTimelineTestInputManager.gameObject);
		}
		ABLHLILHKPO.GCOIBHGFMOC();
		TimelineCatalog.NIJCKENBIHJ();
		RuntimeCharacterTimelineTestCameraManager runtimeCharacterTimelineTestCameraManager = RuntimeCharacterTimelineTestCameraManager.IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestCameraManager != null)
		{
			Object.Destroy(runtimeCharacterTimelineTestCameraManager.gameObject);
		}
		RuntimeCharacterTimelineTestManager runtimeCharacterTimelineTestManager = RuntimeCharacterTimelineTestManager.IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestManager != null)
		{
			Object.Destroy(runtimeCharacterTimelineTestManager.gameObject);
		}
		RuntimeCharacterTimelineTestOriginManager runtimeCharacterTimelineTestOriginManager = RuntimeCharacterTimelineTestOriginManager.IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestOriginManager != null)
		{
			Object.Destroy(runtimeCharacterTimelineTestOriginManager.gameObject);
		}
		RuntimeCharacterTimelineTestBackgroundManager runtimeCharacterTimelineTestBackgroundManager = RuntimeCharacterTimelineTestBackgroundManager.IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestBackgroundManager != null)
		{
			Object.Destroy(runtimeCharacterTimelineTestBackgroundManager.gameObject);
		}
		Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP();
	}

	private void FBHFHAABMAB(PDKKCMKOBFH ILNNHDBMNMF)
	{
		using (ILNNHDBMNMF.APKANOENDKA((AJMHJCDCOGL st) =>
		{
			st.PKOLECOIGEK = GFHFGNBNGKC.HFMCDDPKIHL;
		}))
		{
			using (ILNNHDBMNMF.HEJPILMKMAL(0f, 0f, GMMOMGEMNBG: true))
			{
				OBEHDDBBDNJ CS_0024_003C_003E8__locals25 = new OBEHDDBBDNJ();
				ILNNHDBMNMF.ODABMLGKIBL("管理区", 12, GFHFGNBNGKC.IIKACOPPOAI);
				CS_0024_003C_003E8__locals25.viewer = OPECCPMHBLH.PALIFCKHMGC();
				ILNNHDBMNMF.IBPDCPJCJML("武器展示", CS_0024_003C_003E8__locals25.viewer.HEFPNHOCGAE, CS_0024_003C_003E8__locals25.viewer.FCOGFBDDCND);
				CS_0024_003C_003E8__locals25.cam = RuntimeCharacterTimelineTestCameraManager.IMEHFOJFKKB;
				if (CS_0024_003C_003E8__locals25.cam == null)
				{
					ILNNHDBMNMF.ODABMLGKIBL("相机管理器没起来", 12, GFHFGNBNGKC.IIKACOPPOAI);
					return;
				}
				ILNNHDBMNMF.IHMCNCEOPEE("镜头移动速度", 0f, 10f, CS_0024_003C_003E8__locals25.cam.IJNKMELAMPO, (float v) =>
				{
					CS_0024_003C_003E8__locals25.cam.IJNKMELAMPO = v;
				}, () => CS_0024_003C_003E8__locals25.cam.IJNKMELAMPO);
				ILNNHDBMNMF.IBPDCPJCJML("接管Timeline相机", CS_0024_003C_003E8__locals25.viewer.DLKPIMNGCPO, CS_0024_003C_003E8__locals25.viewer.HPDFOIGFEEO);
				ILNNHDBMNMF.IBPDCPJCJML("移动端操作", CS_0024_003C_003E8__locals25.viewer.GCBMJAOPNKP, CS_0024_003C_003E8__locals25.viewer.PHLDHOCJFFL);
				CS_0024_003C_003E8__locals25.stage = RuntimeCharacterTimelineTestManager.IMEHFOJFKKB;
				double num = CS_0024_003C_003E8__locals25.viewer.PGFMICFPANN;
				if (num > 0.0)
				{
					ILNNHDBMNMF.IHMCNCEOPEE("播放进度", 0f, (float)num, (float)CS_0024_003C_003E8__locals25.viewer.PHIOLEJNDGP, (float v) =>
					{
						CS_0024_003C_003E8__locals25.viewer.PFPGPLBIKCB(v);
					}, () => (float)CS_0024_003C_003E8__locals25.viewer.PHIOLEJNDGP);
				}
				else
				{
					ILNNHDBMNMF.ODABMLGKIBL("播放进度 未加载", 12, GFHFGNBNGKC.IIKACOPPOAI);
				}
				ILNNHDBMNMF.IBPDCPJCJML("自动播放Timeline", CS_0024_003C_003E8__locals25.stage != null && CS_0024_003C_003E8__locals25.stage.MICLDABGNEL, (bool on) =>
				{
					if (CS_0024_003C_003E8__locals25.stage != null)
					{
						CS_0024_003C_003E8__locals25.stage.FEOOCJGCIKJ(on);
					}
				});
				ILNNHDBMNMF.IBPDCPJCJML("循环播放", CS_0024_003C_003E8__locals25.stage != null && CS_0024_003C_003E8__locals25.stage.DOOJEEHMCAA, (bool on) =>
				{
					if (CS_0024_003C_003E8__locals25.stage != null)
					{
						CS_0024_003C_003E8__locals25.stage.HGDABOJMMMG(on);
					}
				});
			}
		}
	}

	private void BBPJCJPKFOC(PDKKCMKOBFH ILNNHDBMNMF)
	{
		using (ILNNHDBMNMF.APKANOENDKA((AJMHJCDCOGL st) =>
		{
			st.PKOLECOIGEK = GFHFGNBNGKC.IFGFPEEOAAO;
			st.CDMJDHGJKLE = GFHFGNBNGKC.CDMJDHGJKLE;
		}))
		{
			using (ILNNHDBMNMF.HEJPILMKMAL(64f, 700f, GMMOMGEMNBG: true))
			{
				FLALBDBPAFE.Clear();
				for (int num = 0; num < JBPDIDKHCFN.Length; num++)
				{
					LCPJBKABAED CS_0024_003C_003E8__locals5 = new LCPJBKABAED();
					CS_0024_003C_003E8__locals5._003C_003E4__this = this;
					CS_0024_003C_003E8__locals5.captured = num;
					LEJFFFDIHEO lEJFFFDIHEO = ILNNHDBMNMF.EFDKONBCKGP(JBPDIDKHCFN[num].OOMPMKEGHFJ, () =>
					{
						CS_0024_003C_003E8__locals5._003C_003E4__this.NKILOPHLCAE(CS_0024_003C_003E8__locals5.captured);
					});
					lEJFFFDIHEO.MFHFBJCJIML(CS_0024_003C_003E8__locals5.captured == CDHHDLOGFFH);
					FLALBDBPAFE.Add(lEJFFFDIHEO);
				}
			}
		}
	}

	private void MFMLFLBGEIK(PDKKCMKOBFH ILNNHDBMNMF)
	{
		using (ILNNHDBMNMF.HEJPILMKMAL(PPMKJKFCELJ, 700f))
		{
			FOLDOLHMOAO(ILNNHDBMNMF);
			ILNNHDBMNMF.DBNEFOPCMLM(6f);
			OLPINLJELAB(ILNNHDBMNMF);
			ILNNHDBMNMF.DBNEFOPCMLM(6f);
			using (ILNNHDBMNMF.CPKMPFHDBDO(548f, PMPFKPHJBBP: false))
			{
				FDHLGFCLBLJ(ILNNHDBMNMF);
				ILNNHDBMNMF.DBNEFOPCMLM(6f);
				FBHFHAABMAB(ILNNHDBMNMF);
			}
		}
	}
}
