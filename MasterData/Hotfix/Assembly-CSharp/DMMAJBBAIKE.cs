using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF.DarKov.LevelFlow;

public class DMMAJBBAIKE : NNOCOMOKKFG, EBJHONHIIDB, BLHGIGHMEFO, EPPILKFCACI
{
	private enum BIEPACMINAM
	{
		None,
		Started
	}

	[CompilerGenerated]
	private sealed class MOJHKMMBAIF
	{
		public Action<bool> onResult;

		public MOJHKMMBAIF()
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

		internal void EGLBICJBOBL(int code)
		{
			if (code != -1000001)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[NewbieFlow] check prologue progress failed code={code}");
				onResult?.Invoke(obj: false);
				return;
			}
			DarKovLevelFlowData cMNDEBBHFHG = DarKovLevelFlowConfig.OKJEDEBECBL(1u);
			DMKPIGEOJHI dMKPIGEOJHI = new DMKPIGEOJHI();
			dMKPIGEOJHI.HHKGJNIJMMI();
			onResult?.Invoke(dMKPIGEOJHI.IPGBNGJNMAB(cMNDEBBHFHG));
		}
	}

	[CompilerGenerated]
	private sealed class AGCGLACDOHK
	{
		public Action<bool> onResult;

		public DMMAJBBAIKE _003C_003E4__this;

		internal void JPCCOBBDLBJ(int code)
		{
			if (code != -1000001)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[NewbieFlow] refresh darkov info failed code={code}");
				CLMGIINOJGK(onResult, OBJLGACHDGJ: false);
				return;
			}
			DarKovLevelFlowData darKovLevelFlowData = _003C_003E4__this.GFOFCBFNBGB(onResult);
			if (darKovLevelFlowData != null && !_003C_003E4__this.FFICDPNAIBL(onResult))
			{
				_003C_003E4__this.KPAAFLMHIAM(darKovLevelFlowData, onResult);
			}
		}

		public AGCGLACDOHK()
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

	[CompilerGenerated]
	private sealed class MOBMIEMEFDN
	{
		public Action<bool> onResult;

		public DMMAJBBAIKE _003C_003E4__this;

		public DarKovLevelFlowData flow;

		internal void DKEPEPMLFIA(bool killed)
		{
			if (!killed)
			{
				CLMGIINOJGK(onResult, OBJLGACHDGJ: false);
				return;
			}
			_003C_003E4__this.CHPGGFNBFAF(flow);
			CLMGIINOJGK(onResult, OBJLGACHDGJ: true);
		}

		public MOBMIEMEFDN()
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

	[CompilerGenerated]
	private sealed class IANDDABIFCD
	{
		public DMMAJBBAIKE _003C_003E4__this;

		public string context;

		public IANDDABIFCD()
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

		internal void KAIKHJLBNDB(int code)
		{
			Action<bool> action = _003C_003E4__this.AEHPJCKCGJI();
			if (action == null)
			{
				return;
			}
			_003C_003E4__this.FCEFDAGJEPE = 0f;
			_003C_003E4__this.CFCEIJKEONE = 2f;
			if (code != -1000001)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[NewbieFlow] kill residual stage failed code={code} context={context}");
				CLMGIINOJGK(action, OBJLGACHDGJ: false);
				return;
			}
			Singleton<MHJIIPMGNOD>.Instance.OPPOJGKANGI();
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.LevelFlow))
			{
				ICGIBJMKKJL.JDBICMFCDPD("[NewbieFlow] residual room killed context=" + context);
			}
			CLMGIINOJGK(action, OBJLGACHDGJ: true);
		}
	}

	[CompilerGenerated]
	private sealed class HLKPKPIMKLL
	{
		public DMMAJBBAIKE _003C_003E4__this;

		public int fallbackStopIndex;

		internal void MHJGMOACABF(int code)
		{
			_003C_003E4__this.ECIIHAAGOOP = false;
			if (code != -1000001)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[NewbieFlow] enter transaction query failed code={code}, retry later");
				_003C_003E4__this.EGLLHHIEOEM(fallbackStopIndex);
			}
			else
			{
				_003C_003E4__this.EKEPLFHMIEF(fallbackStopIndex);
			}
		}

		public HLKPKPIMKLL()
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

	[CompilerGenerated]
	private sealed class FCMEMDGGONO
	{
		public DarKovLevelStopData stop;

		public DMMAJBBAIKE _003C_003E4__this;

		public int fallbackStopIndex;

		public FCMEMDGGONO()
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

		internal void MEMOJKLJDFJ(bool killed)
		{
			if (!killed)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[NewbieFlow] residual kill before enter failed, retry later mapId={stop.mapId}");
			}
			_003C_003E4__this.EGLLHHIEOEM(fallbackStopIndex);
		}
	}

	private const int FMHAOBKDNEG = -1;

	private readonly DMKPIGEOJHI EFININNHPHK = new DMKPIGEOJHI();

	private readonly JAMOCAFPCMF DMLEPCHDIJB;

	private DarKovLevelFlowData MKCHKHBICAJ;

	private const float ODDMHLKFEPM = 0.5f;

	private int HNNKFDABIBI = -1;

	private float MKOFEAEKKFC;

	private int ONPDOHGOOIB = -1;

	private bool BDHJLCDLFOD;

	private int OOJDFBHIGDF = -1;

	private bool OJECFOHMMHI;

	private const float FFEIMKGGOOJ = 12f;

	private const float OIPBEIMILHP = 2f;

	private float FCEFDAGJEPE;

	private float CFCEIJKEONE;

	private Action<bool> KBCMJFFBLLI;

	private bool ECIIHAAGOOP;

	private bool JIOPMPOJPMN = true;

	private const bool DFGGIAGMABL = true;

	public const uint FAAEPIJJPEI = 1u;

	private bool CDIDPIJHDHN;

	private readonly HashSet<uint> PAKLKKKNJEO = new HashSet<uint>();

	public JAMOCAFPCMF FMJCAMCFCAI => DMLEPCHDIJB;

	public DMKPIGEOJHI NAEJIDJEDKH => EFININNHPHK;

	public int LNIMGFLAAOM => OOJDFBHIGDF;

	public bool GBCHMJMBCEP
	{
		get
		{
			if (CDIDPIJHDHN)
			{
				return true;
			}
			DMKPIGEOJHI dMKPIGEOJHI = new DMKPIGEOJHI();
			dMKPIGEOJHI.HHKGJNIJMMI();
			return dMKPIGEOJHI.IPGBNGJNMAB(DarKovLevelFlowConfig.OKJEDEBECBL(1u));
		}
	}

	public bool EIPLPJEMAID
	{
		get
		{
			GBOPGKBJMFI gBOPGKBJMFI = DMAIBPDOCDD.MHLBKMBMMJI;
			if (!BDHJLCDLFOD && !ECIIHAAGOOP && KBCMJFFBLLI == null)
			{
				if (gBOPGKBJMFI != null)
				{
					return !gBOPGKBJMFI.LOGHHNCCMLE;
				}
				return false;
			}
			return true;
		}
	}

	public bool EOMMDFDFODI
	{
		get
		{
			return JIOPMPOJPMN;
		}
		set
		{
			JIOPMPOJPMN = value;
		}
	}

	public event Action<int> EDCPCIDKIPD;

	private bool OMDCJPKIEOK(DarKovLevelStopData OAFLBHNHBCL)
	{
		GBOPGKBJMFI gBOPGKBJMFI = DMAIBPDOCDD.MHLBKMBMMJI;
		if (gBOPGKBJMFI == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[NewbieFlow] enter failed, match manager missing");
			return false;
		}
		KCFANEKNEHK kCFANEKNEHK = Singleton<LOFJLNJOJHC>.Instance.AKHAIKLNADO;
		if (kCFANEKNEHK == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[NewbieFlow] enter failed, team info missing mapId={OAFLBHNHBCL.mapId}");
			return false;
		}
		MLNLDKKCBGJ bLBAOLKJKLI = MLNLDKKCBGJ.KJBNPGBHPKG(OAFLBHNHBCL.mapId, kCFANEKNEHK.NNLNCDFHMCM, (uint)OAFLBHNHBCL.difficulty);
		gBOPGKBJMFI.KECHHHBLPAB(bLBAOLKJKLI);
		BDHJLCDLFOD = true;
		return true;
	}

	private void POJHMJMLMDM()
	{
		DarKovLevelStopData darKovLevelStopData = DMLEPCHDIJB.DLDPGBEIKFD;
		uint num = AJPFOBAFNJB();
		if (darKovLevelStopData != null && num != 0 && num != darKovLevelStopData.mapId)
		{
			int num2 = PGCHHBLAAAA(num);
			if (num2 != -1)
			{
				DMLEPCHDIJB.JNEPHOCKMOL(num2);
			}
		}
	}

	private static uint AJPFOBAFNJB()
	{
		GBOPGKBJMFI gBOPGKBJMFI = DMAIBPDOCDD.MHLBKMBMMJI;
		if (gBOPGKBJMFI == null || gBOPGKBJMFI.CEHFLNFNONE == null)
		{
			return 0u;
		}
		return gBOPGKBJMFI.CEHFLNFNONE.HJIANIHGBOK;
	}

	public void CKCGGIJPCEO(DarKovLevelStopData OAFLBHNHBCL, int KHBKALDNBCJ)
	{
		if (OAFLBHNHBCL != null)
		{
			if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is JDLIKLIDHNC && AJPFOBAFNJB() == OAFLBHNHBCL.mapId)
			{
				HNNKFDABIBI = -1;
			}
			else
			{
				PDFHAKODOLE(KHBKALDNBCJ);
			}
		}
	}

	private int PGCHHBLAAAA(uint DHIALHLNLFH)
	{
		if (MKCHKHBICAJ == null)
		{
			return -1;
		}
		for (int i = 0; i < MKCHKHBICAJ.stops.Count; i++)
		{
			if (MKCHKHBICAJ.stops.get_Item(i).mapId == DHIALHLNLFH)
			{
				return i;
			}
		}
		return -1;
	}

	private void LJCCJJGPEAE(float PHLIBECGKMO)
	{
		if (FCEFDAGJEPE > 0f)
		{
			FCEFDAGJEPE -= PHLIBECGKMO;
			if (FCEFDAGJEPE <= 0f)
			{
				FCEFDAGJEPE = 0f;
				CFCEIJKEONE = 2f;
				Action<bool> action = AEHPJCKCGJI();
				if (action != null)
				{
					ICGIBJMKKJL.HCACLDKOOCC("[NewbieFlow] kill residual stage timeout, back to hall flow");
					CLMGIINOJGK(action, OBJLGACHDGJ: false);
				}
			}
		}
		else if (!(CFCEIJKEONE <= 0f))
		{
			CFCEIJKEONE -= PHLIBECGKMO;
			if (CFCEIJKEONE <= 0f)
			{
				CFCEIJKEONE = 0f;
				DMLEPCHDIJB.IBLBOIFPAPN(BMOHPPJLGFH: false);
			}
		}
	}

	public void BKKIOOPFPOI(int KHBKALDNBCJ)
	{
		BGHIEOPIJHE();
		OOJDFBHIGDF = KHBKALDNBCJ;
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DBIADKJGBHE>(AFKDMDMGOAJ.MsgScDarkovFinished, PCAFDGOBADG);
		OJECFOHMMHI = true;
	}

	private void EKEPLFHMIEF(int EANGHBGHGOH)
	{
		FCMEMDGGONO CS_0024_003C_003E8__locals12 = new FCMEMDGGONO();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.fallbackStopIndex = EANGHBGHGOH;
		if (MKCHKHBICAJ == null || !DMLEPCHDIJB.PKDGPAJBEAC)
		{
			return;
		}
		int num = EFININNHPHK.NKOCNEDMPNE(MKCHKHBICAJ);
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.LevelFlow))
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[NewbieFlow] enter transaction completed={num}/{MKCHKHBICAJ.stops.Count}" + $" localIndex={DMLEPCHDIJB.NPLAJJKJPOK}");
		}
		if (num >= MKCHKHBICAJ.stops.Count)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[NewbieFlow] server says flow finished, stop flow instead of entering");
			DMLEPCHDIJB.LBABNBMEFHP();
			return;
		}
		CS_0024_003C_003E8__locals12.stop = MKCHKHBICAJ.stops.get_Item(num);
		if (CS_0024_003C_003E8__locals12.stop == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[NewbieFlow] enter transaction aborted, stop {num} is null");
			return;
		}
		if (num != DMLEPCHDIJB.NPLAJJKJPOK)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[NewbieFlow] server progress overrides local index" + $" {DMLEPCHDIJB.NPLAJJKJPOK} -> {num} mapId={CS_0024_003C_003E8__locals12.stop.mapId}");
			DMLEPCHDIJB.GNNHMPKAMLA(num);
		}
		if (KBCMJFFBLLI != null)
		{
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.LevelFlow))
			{
				ICGIBJMKKJL.JDBICMFCDPD($"[NewbieFlow] enter skipped, residual kill in flight mapId={CS_0024_003C_003E8__locals12.stop.mapId}");
			}
		}
		else if (EIMDEHAFMGD("enter mapId=" + CS_0024_003C_003E8__locals12.stop.mapId, (bool killed) =>
		{
			if (!killed)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[NewbieFlow] residual kill before enter failed, retry later mapId={CS_0024_003C_003E8__locals12.stop.mapId}");
			}
			CS_0024_003C_003E8__locals12._003C_003E4__this.EGLLHHIEOEM(CS_0024_003C_003E8__locals12.fallbackStopIndex);
		}) != BIEPACMINAM.Started && !OMDCJPKIEOK(CS_0024_003C_003E8__locals12.stop))
		{
			EGLLHHIEOEM(CS_0024_003C_003E8__locals12.fallbackStopIndex);
		}
	}

	private void OMKLMBMAJIP(Action<bool> KMOBGOBFCLH)
	{
		AGCGLACDOHK CS_0024_003C_003E8__locals9 = new AGCGLACDOHK();
		CS_0024_003C_003E8__locals9.onResult = KMOBGOBFCLH;
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		Singleton<MHJIIPMGNOD>.Instance.PHLDJPJEFPJ((int code) =>
		{
			if (code != -1000001)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[NewbieFlow] refresh darkov info failed code={code}");
				CLMGIINOJGK(CS_0024_003C_003E8__locals9.onResult, OBJLGACHDGJ: false);
			}
			else
			{
				DarKovLevelFlowData darKovLevelFlowData = CS_0024_003C_003E8__locals9._003C_003E4__this.GFOFCBFNBGB(CS_0024_003C_003E8__locals9.onResult);
				if (darKovLevelFlowData != null && !CS_0024_003C_003E8__locals9._003C_003E4__this.FFICDPNAIBL(CS_0024_003C_003E8__locals9.onResult))
				{
					CS_0024_003C_003E8__locals9._003C_003E4__this.KPAAFLMHIAM(darKovLevelFlowData, CS_0024_003C_003E8__locals9.onResult);
				}
			}
		});
	}

	public void POIFKPDFBHM(Action<bool> KMOBGOBFCLH)
	{
		EFININNHPHK.NGMBOOFIABE(PAKLKKKNJEO);
		DarKovLevelFlowData cMNDEBBHFHG = DarKovLevelFlowConfig.OKJEDEBECBL(1u);
		KMOBGOBFCLH?.Invoke(EFININNHPHK.IPGBNGJNMAB(cMNDEBBHFHG));
	}

	private void IPGCIGLHOFP()
	{
		ICGIBJMKKJL.JDBICMFCDPD("[NewbieFlow] flow ended with no next stop, back to hall");
		Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
	}

	public void AJMBGEALIAB()
	{
		DMLEPCHDIJB.LBABNBMEFHP();
		OGGAAHFBMAB();
		MKCHKHBICAJ = null;
		HNNKFDABIBI = -1;
		BDHJLCDLFOD = false;
		DANNJKEKLGK();
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		LJCCJJGPEAE(PHLIBECGKMO);
		if (ONPDOHGOOIB != -1)
		{
			int oNPDOHGOOIB = ONPDOHGOOIB;
			ONPDOHGOOIB = -1;
			if (EDCPCIDKIPD != null)
			{
				EDCPCIDKIPD(oNPDOHGOOIB);
			}
			return;
		}
		if (BDHJLCDLFOD)
		{
			GBOPGKBJMFI gBOPGKBJMFI = DMAIBPDOCDD.MHLBKMBMMJI;
			if (gBOPGKBJMFI != null && gBOPGKBJMFI.LOGHHNCCMLE)
			{
				BDHJLCDLFOD = false;
				EBHDPHGHLIO();
				return;
			}
		}
		if (HNNKFDABIBI == -1)
		{
			return;
		}
		if (!DMLEPCHDIJB.PKDGPAJBEAC)
		{
			HNNKFDABIBI = -1;
			return;
		}
		MKOFEAEKKFC -= PHLIBECGKMO;
		if (!(MKOFEAEKKFC > 0f))
		{
			MKOFEAEKKFC = 0.5f;
			if (DMLEPCHDIJB.DLDPGBEIKFD == null)
			{
				HNNKFDABIBI = -1;
			}
			else
			{
				PDFHAKODOLE(HNNKFDABIBI);
			}
		}
	}

	private BIEPACMINAM EIMDEHAFMGD(string LBAGFFMFJLC, Action<bool> KCEECOKJIDH)
	{
		IANDDABIFCD CS_0024_003C_003E8__locals9 = new IANDDABIFCD();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.context = LBAGFFMFJLC;
		KIMLPPOMOIG kIMLPPOMOIG = Singleton<MHJIIPMGNOD>.Instance.IELDJAOKDBD;
		if (kIMLPPOMOIG == null || kIMLPPOMOIG.IDCDOBMGOKG == 0L || kIMLPPOMOIG.BFNMHCFDELN == EDJOPMBLFLJ.Normal)
		{
			return BIEPACMINAM.None;
		}
		GBOPGKBJMFI gBOPGKBJMFI = DMAIBPDOCDD.MHLBKMBMMJI;
		if (gBOPGKBJMFI == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[NewbieFlow] kill residual stage failed, match manager missing context=" + CS_0024_003C_003E8__locals9.context);
			CLMGIINOJGK(KCEECOKJIDH, OBJLGACHDGJ: false);
			return BIEPACMINAM.Started;
		}
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.LevelFlow))
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[NewbieFlow] kill residual room roomId={kIMLPPOMOIG.IDCDOBMGOKG} mapId={kIMLPPOMOIG.OBABGIKACIM}" + $" state={kIMLPPOMOIG.BFNMHCFDELN} context={CS_0024_003C_003E8__locals9.context}");
		}
		FHHMLLJACLL(KCEECOKJIDH);
		gBOPGKBJMFI.JJAAEHGJFOB(EDABJLJPCOI.ExitTypeForce, (int code) =>
		{
			Action<bool> action = CS_0024_003C_003E8__locals9._003C_003E4__this.AEHPJCKCGJI();
			if (action != null)
			{
				CS_0024_003C_003E8__locals9._003C_003E4__this.FCEFDAGJEPE = 0f;
				CS_0024_003C_003E8__locals9._003C_003E4__this.CFCEIJKEONE = 2f;
				if (code != -1000001)
				{
					ICGIBJMKKJL.HCACLDKOOCC($"[NewbieFlow] kill residual stage failed code={code} context={CS_0024_003C_003E8__locals9.context}");
					CLMGIINOJGK(action, OBJLGACHDGJ: false);
				}
				else
				{
					Singleton<MHJIIPMGNOD>.Instance.OPPOJGKANGI();
					if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.LevelFlow))
					{
						ICGIBJMKKJL.JDBICMFCDPD("[NewbieFlow] residual room killed context=" + CS_0024_003C_003E8__locals9.context);
					}
					CLMGIINOJGK(action, OBJLGACHDGJ: true);
				}
			}
		});
		return BIEPACMINAM.Started;
	}

	private Action<bool> AEHPJCKCGJI()
	{
		Action<bool> kBCMJFFBLLI = KBCMJFFBLLI;
		KBCMJFFBLLI = null;
		return kBCMJFFBLLI;
	}

	public void OEBIMKMFFOB(IEnumerable<uint> PEICGLEPOCP)
	{
		PAKLKKKNJEO.Clear();
		if (PEICGLEPOCP == null)
		{
			return;
		}
		foreach (uint item in PEICGLEPOCP)
		{
			PAKLKKKNJEO.Add(item);
		}
	}

	private void CHPGGFNBFAF(DarKovLevelFlowData CMNDEBBHFHG)
	{
		if (CMNDEBBHFHG != null && !EFININNHPHK.IPGBNGJNMAB(CMNDEBBHFHG))
		{
			BHLHPPDACKB(CMNDEBBHFHG);
			if (DMLEPCHDIJB.PKDGPAJBEAC)
			{
				DMLEPCHDIJB.LBABNBMEFHP();
			}
			MKCHKHBICAJ = CMNDEBBHFHG;
			HNNKFDABIBI = -1;
			BDHJLCDLFOD = false;
			DMLEPCHDIJB.MHGHPJNGJJK(CMNDEBBHFHG, this, this);
		}
	}

	private void OGGAAHFBMAB()
	{
		FCEFDAGJEPE = 0f;
		CFCEIJKEONE = 0f;
		Action<bool> action = AEHPJCKCGJI();
		DMLEPCHDIJB.IBLBOIFPAPN(BMOHPPJLGFH: false);
		if (action != null)
		{
			CLMGIINOJGK(action, OBJLGACHDGJ: false);
		}
	}

	public void ACPDLFPFNMC(Action<bool> KMOBGOBFCLH)
	{
		if (!JIOPMPOJPMN)
		{
			CLMGIINOJGK(KMOBGOBFCLH, OBJLGACHDGJ: false);
		}
		else if (!FFICDPNAIBL(KMOBGOBFCLH))
		{
			EFININNHPHK.HHKGJNIJMMI();
			OMKLMBMAJIP(KMOBGOBFCLH);
		}
	}

	public void HFDIIEGCJFF()
	{
		BGHIEOPIJHE();
		ONPDOHGOOIB = -1;
		DMLEPCHDIJB.FNFBBMJFNOP();
	}

	private void EBHDPHGHLIO()
	{
		ICGIBJMKKJL.HCACLDKOOCC($"[NewbieFlow] enter stop failed, back to hall stopIndex={DMLEPCHDIJB.NPLAJJKJPOK}");
		Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
	}

	public void DANNJKEKLGK()
	{
		BGHIEOPIJHE();
		OOJDFBHIGDF = -1;
		ONPDOHGOOIB = -1;
	}

	private void KPAAFLMHIAM(DarKovLevelFlowData CMNDEBBHFHG, Action<bool> KMOBGOBFCLH)
	{
		MOBMIEMEFDN CS_0024_003C_003E8__locals9 = new MOBMIEMEFDN();
		CS_0024_003C_003E8__locals9.onResult = KMOBGOBFCLH;
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.flow = CMNDEBBHFHG;
		if (EIMDEHAFMGD("hall", (bool killed) =>
		{
			if (!killed)
			{
				CLMGIINOJGK(CS_0024_003C_003E8__locals9.onResult, OBJLGACHDGJ: false);
			}
			else
			{
				CS_0024_003C_003E8__locals9._003C_003E4__this.CHPGGFNBFAF(CS_0024_003C_003E8__locals9.flow);
				CLMGIINOJGK(CS_0024_003C_003E8__locals9.onResult, OBJLGACHDGJ: true);
			}
		}) == BIEPACMINAM.None)
		{
			CHPGGFNBFAF(CS_0024_003C_003E8__locals9.flow);
			CLMGIINOJGK(CS_0024_003C_003E8__locals9.onResult, OBJLGACHDGJ: true);
		}
	}

	public override void FAGHHFMMNLH()
	{
	}

	private void PDFHAKODOLE(int EANGHBGHGOH)
	{
		HLKPKPIMKLL CS_0024_003C_003E8__locals7 = new HLKPKPIMKLL();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.fallbackStopIndex = EANGHBGHGOH;
		if (ECIIHAAGOOP)
		{
			return;
		}
		ECIIHAAGOOP = true;
		HNNKFDABIBI = -1;
		Singleton<MHJIIPMGNOD>.Instance.PHLDJPJEFPJ((int code) =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.ECIIHAAGOOP = false;
			if (code != -1000001)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[NewbieFlow] enter transaction query failed code={code}, retry later");
				CS_0024_003C_003E8__locals7._003C_003E4__this.EGLLHHIEOEM(CS_0024_003C_003E8__locals7.fallbackStopIndex);
			}
			else
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.EKEPLFHMIEF(CS_0024_003C_003E8__locals7.fallbackStopIndex);
			}
		});
	}

	private void EGLLHHIEOEM(int KHBKALDNBCJ)
	{
		HNNKFDABIBI = KHBKALDNBCJ;
		MKOFEAEKKFC = 0.5f;
	}

	private void BGHIEOPIJHE()
	{
		if (OJECFOHMMHI)
		{
			OJECFOHMMHI = false;
			Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DBIADKJGBHE>(AFKDMDMGOAJ.MsgScDarkovFinished, PCAFDGOBADG);
		}
	}

	public DMMAJBBAIKE()
	{
		DMLEPCHDIJB = new JAMOCAFPCMF(EFININNHPHK);
		DMLEPCHDIJB.EGONCPCKBKH += IPGCIGLHOFP;
	}

	public void BIAFEHHDHEF()
	{
	}

	public void MKHBAIMIDBG(Action<bool> KMOBGOBFCLH)
	{
		MOJHKMMBAIF CS_0024_003C_003E8__locals3 = new MOJHKMMBAIF();
		CS_0024_003C_003E8__locals3.onResult = KMOBGOBFCLH;
		Singleton<MHJIIPMGNOD>.Instance.PHLDJPJEFPJ((int code) =>
		{
			if (code != -1000001)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[NewbieFlow] check prologue progress failed code={code}");
				CS_0024_003C_003E8__locals3.onResult?.Invoke(obj: false);
			}
			else
			{
				DarKovLevelFlowData cMNDEBBHFHG = DarKovLevelFlowConfig.OKJEDEBECBL(1u);
				DMKPIGEOJHI dMKPIGEOJHI = new DMKPIGEOJHI();
				dMKPIGEOJHI.HHKGJNIJMMI();
				CS_0024_003C_003E8__locals3.onResult?.Invoke(dMKPIGEOJHI.IPGBNGJNMAB(cMNDEBBHFHG));
			}
		});
	}

	private DarKovLevelFlowData GFOFCBFNBGB(Action<bool> KMOBGOBFCLH)
	{
		DarKovLevelFlowData darKovLevelFlowData = DarKovLevelFlowConfig.OKJEDEBECBL(1u);
		if (darKovLevelFlowData == null || darKovLevelFlowData.stops.Count == 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[NewbieFlow] takeover skipped, flow {1u} missing or empty");
			CLMGIINOJGK(KMOBGOBFCLH, OBJLGACHDGJ: false);
			return null;
		}
		int num = EFININNHPHK.NKOCNEDMPNE(darKovLevelFlowData);
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.LevelFlow))
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[NewbieFlow] progress testMode={EFININNHPHK.LMHOKOBOIBH}" + $" completed={num}/{darKovLevelFlowData.stops.Count} nextMapId={((num < darKovLevelFlowData.stops.Count) ? darKovLevelFlowData.stops.get_Item(num).mapId : 0u)}");
		}
		if (num >= darKovLevelFlowData.stops.Count)
		{
			CLMGIINOJGK(KMOBGOBFCLH, OBJLGACHDGJ: false);
			return null;
		}
		return darKovLevelFlowData;
	}

	public void DMACILDKJIL()
	{
		BDHJLCDLFOD = false;
		if (DMLEPCHDIJB.PKDGPAJBEAC)
		{
			POJHMJMLMDM();
			DarKovLevelStopData darKovLevelStopData = DMLEPCHDIJB.DLDPGBEIKFD;
			if (darKovLevelStopData != null && AJPFOBAFNJB() == darKovLevelStopData.mapId)
			{
				DMLEPCHDIJB.OEJBBFGOMIJ(this, this);
			}
		}
	}

	private void FHHMLLJACLL(Action<bool> KMOBGOBFCLH)
	{
		KBCMJFFBLLI = KMOBGOBFCLH;
		FCEFDAGJEPE = 12f;
		CFCEIJKEONE = 0f;
		DMLEPCHDIJB.IBLBOIFPAPN(BMOHPPJLGFH: true);
	}

	public void OLGMIJGLPKJ(bool DMABCFMOFHP)
	{
		DMAIBPDOCDD.MHLBKMBMMJI?.OPFIBFMBKAB?.LOICCCNFFCA(DMABCFMOFHP, "levelflow");
	}

	private static void CLMGIINOJGK(Action<bool> KMOBGOBFCLH, bool OBJLGACHDGJ)
	{
		if (KMOBGOBFCLH == null)
		{
			return;
		}
		try
		{
			KMOBGOBFCLH(OBJLGACHDGJ);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[NewbieFlow] hall takeover callback failed: {arg}");
		}
	}

	public override void HALGMFLBNEP()
	{
		AJMBGEALIAB();
		JIOPMPOJPMN = true;
		CDIDPIJHDHN = false;
	}

	private void PCAFDGOBADG(DBIADKJGBHE BHEKFOOEJFF)
	{
		if (BHEKFOOEJFF != null && BHEKFOOEJFF.OFCHBADIANN == NGGGPEKFGBN.DarkovFinishWin && DMLEPCHDIJB.AJBMGBLPEIP)
		{
			if (DMLEPCHDIJB.OEBOHEICPPB && !EFININNHPHK.LMHOKOBOIBH)
			{
				CDIDPIJHDHN = true;
				IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.LevelFlow);
			}
			ONPDOHGOOIB = OOJDFBHIGDF;
		}
	}

	public void HKNMEKOCOOE(Action<bool> KMOBGOBFCLH)
	{
		if (!FFICDPNAIBL(KMOBGOBFCLH))
		{
			EFININNHPHK.NGMBOOFIABE(PAKLKKKNJEO);
			OMKLMBMAJIP(KMOBGOBFCLH);
		}
	}

	protected override void OONPKLNIDAK()
	{
		AJMBGEALIAB();
	}

	private bool FFICDPNAIBL(Action<bool> KMOBGOBFCLH)
	{
		GBOPGKBJMFI gBOPGKBJMFI = DMAIBPDOCDD.MHLBKMBMMJI;
		bool flag = gBOPGKBJMFI != null && !gBOPGKBJMFI.LOGHHNCCMLE;
		if (!EIPLPJEMAID)
		{
			return false;
		}
		ICGIBJMKKJL.JDBICMFCDPD("[NewbieFlow] takeover skipped, enter in progress" + $" enterPending={BDHJLCDLFOD} querying={ECIIHAAGOOP} launcherBusy={flag}");
		CLMGIINOJGK(KMOBGOBFCLH, OBJLGACHDGJ: false);
		return true;
	}

	private static void BHLHPPDACKB(DarKovLevelFlowData CMNDEBBHFHG)
	{
		for (int i = 0; i < CMNDEBBHFHG.stops.Count; i++)
		{
			DarKovLevelStopData darKovLevelStopData = CMNDEBBHFHG.stops.get_Item(i);
			if (darKovLevelStopData != null && !LBKIEKEGODH.KPBAMJJPMJB(darKovLevelStopData.mapId))
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[NewbieFlow] stop {i} mapId={darKovLevelStopData.mapId} is not prologue stage");
			}
		}
	}
}
