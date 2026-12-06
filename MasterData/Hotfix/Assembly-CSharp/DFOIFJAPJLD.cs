using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using LogEngine;
using SuperScrollView;
using UnityEngine.UI;

public class DFOIFJAPJLD
{
	[CompilerGenerated]
	private sealed class MIHOJKHAMMI
	{
		public DFOIFJAPJLD _003C_003E4__this;

		public int targetIndex;

		internal void AFGALICOCKL(object _)
		{
			_003C_003E4__this.PABMNMFNPEF = null;
			if (!_003C_003E4__this.JDEEIAAEGJK)
			{
				_003C_003E4__this.GOOGACEHMBD.CHMBEHKCGJE(targetIndex, 0f);
			}
		}

		public MIHOJKHAMMI()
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
	private sealed class PBJOIBGMOBC
	{
		public EDIICGIBCKP settingItem;

		public DFOIFJAPJLD _003C_003E4__this;

		public PBJOIBGMOBC()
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

		internal void NDOALKEKLPJ()
		{
			_003C_003E4__this.KFKGCICCACG(settingItem);
		}
	}

	private const int LAOMEJGLMIF = 0;

	private const int LDCFHAKAFFF = 1;

	private readonly SuperChatScrollerController GOOGACEHMBD;

	private readonly EDIICGIBCKP.JNOIBDOLKEE NMMILDIJDLE;

	private readonly List<LoopListViewItem2ForChat> HPHKIAOOIMA = new List<LoopListViewItem2ForChat>();

	private readonly List<AMNFKBNDFOA> AFNGPMOHCIG = new List<AMNFKBNDFOA>();

	private readonly Dictionary<int, int> CCBMOJENIHI = new Dictionary<int, int>();

	private EDIICGIBCKP JAIJEBAIGAM;

	private ELFHGMIKNKC OAHLHOCDDHE;

	private ELFHGMIKNKC PABMNMFNPEF;

	private bool JDEEIAAEGJK;

	[CompilerGenerated]
	private Action<EDIICGIBCKP, AMNFKBNDFOA> FDFOMPHOEKD__BackingField;

	public IReadOnlyList<AMNFKBNDFOA> LBPOADKAFHA => AFNGPMOHCIG;

	public Action<EDIICGIBCKP, AMNFKBNDFOA> ILOHKODCKFD
	{
		[CompilerGenerated]
		get
		{
			return FDFOMPHOEKD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FDFOMPHOEKD__BackingField = value;
		}
	}

	public void LHJOGKCFBBF()
	{
		if (!JDEEIAAEGJK && !(GOOGACEHMBD == null))
		{
			GOOGACEHMBD.OOBMAFNFHCM();
		}
	}

	public bool HIOEGHOIIOD(int IHCHOJFOAAJ)
	{
		if (JDEEIAAEGJK || GOOGACEHMBD == null)
		{
			return false;
		}
		int num = PINNEOHLBMA(IHCHOJFOAAJ);
		if (num < 0)
		{
			return false;
		}
		GOOGACEHMBD.GDHKJHHKLAN(num);
		return true;
	}

	public void LIBJFNOMMCE(bool NMBFAHLNFFF)
	{
		ScrollRect scrollRect = GOOGACEHMBD?.PJDIBFNAAMB;
		if (scrollRect != null)
		{
			scrollRect.enabled = NMBFAHLNFFF;
		}
	}

	private void GKAGFLEEOKN()
	{
		if (!JDEEIAAEGJK && !(GOOGACEHMBD == null))
		{
			CNELBPHLGFB();
			OAHLHOCDDHE = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object NAPOICNDPCB) =>
			{
				GBEAJJBJIEI();
			});
		}
	}

	private int PINNEOHLBMA(int IHCHOJFOAAJ)
	{
		if (!CCBMOJENIHI.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return -1;
		}
		return value;
	}

	private void HKMEDPCHHNJ(EDIICGIBCKP HKEECEAMPNH, AMNFKBNDFOA MBGNAOPMGKG)
	{
		HKEECEAMPNH.OBKHDLGFFCF();
		if (JAIJEBAIGAM == HKEECEAMPNH)
		{
			JAIJEBAIGAM = null;
		}
		HKEECEAMPNH.PKBKGFGNFBL(MBGNAOPMGKG.JMMIOGKNOAD, NMMILDIJDLE);
		HKEECEAMPNH.KCKMOHCANIL(MBGNAOPMGKG.FPEFBOPOHJM);
		HKEECEAMPNH.GHFBIPNAGJM(MBGNAOPMGKG.IKIPLOOJEAF);
		ILOHKODCKFD?.Invoke(HKEECEAMPNH, MBGNAOPMGKG);
	}

	public DFOIFJAPJLD(SuperChatScrollerController GOOGACEHMBD, EDIICGIBCKP.JNOIBDOLKEE NMMILDIJDLE, JLKODOKJPJH PDFHJOCFOHM = null)
	{
		if (GOOGACEHMBD == null)
		{
			LOPOHDONHHB("UICommonSettingVirtualList: scroller 为空，请检查预制体上 SuperChatScrollerController 绑定");
			return;
		}
		this.NMMILDIJDLE = NMMILDIJDLE;
		this.GOOGACEHMBD = GOOGACEHMBD;
		if (PDFHJOCFOHM != null)
		{
			GOOGACEHMBD.PDFHJOCFOHM = PDFHJOCFOHM;
		}
		GOOGACEHMBD.LEMBBJJMKGB = PBBKCMIKMBC;
		GOOGACEHMBD.FNDPOPNPFMI = GKLOCCJHCMN;
		GOOGACEHMBD.PLPAJEHLGFB = LHHHPBKIBJF;
	}

	public int KFMHHBCFODP(Predicate<AMNFKBNDFOA> EPJFKFADHLN)
	{
		int num = AFNGPMOHCIG.RemoveAll(EPJFKFADHLN);
		if (num > 0)
		{
			ABCIDAIOKEN();
			GKAGFLEEOKN();
		}
		return num;
	}

	private static void LOPOHDONHHB(string IHIJNGMLPPK)
	{
		LoggerHelper.Error("[UICommonSettingVirtualList] " + IHIJNGMLPPK);
	}

	public void GCOIBHGFMOC()
	{
		JDEEIAAEGJK = true;
		CNELBPHLGFB();
		if (PABMNMFNPEF != null)
		{
			PABMNMFNPEF.OFCHJEBIIKP();
			PABMNMFNPEF = null;
		}
		if (GOOGACEHMBD != null)
		{
			GOOGACEHMBD.FNDPOPNPFMI = null;
			GOOGACEHMBD.PLPAJEHLGFB = null;
			GOOGACEHMBD.LEMBBJJMKGB = null;
		}
		for (int i = 0; i < HPHKIAOOIMA.Count; i++)
		{
			if (HPHKIAOOIMA.get_Item(i).DMLAAAJAFLL is EDIICGIBCKP eDIICGIBCKP)
			{
				eDIICGIBCKP.MBFIAFJCOAO();
			}
		}
		HPHKIAOOIMA.Clear();
		AFNGPMOHCIG.Clear();
		CCBMOJENIHI.Clear();
		JAIJEBAIGAM = null;
		ILOHKODCKFD = null;
	}

	public void GBEAJJBJIEI()
	{
		if (!JDEEIAAEGJK && !(GOOGACEHMBD == null))
		{
			CNELBPHLGFB();
			GOOGACEHMBD.FHFAPLPACHG(AFNGPMOHCIG.Count);
			GOOGACEHMBD.OOBMAFNFHCM();
		}
	}

	public void KFKGCICCACG(EDIICGIBCKP OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null && !JDEEIAAEGJK)
		{
			CLHAGDDCMCF();
			if (!OIAPNLFMIFI.CLKBCAIIGDC)
			{
				OIAPNLFMIFI.FABIHALAFFP();
				JAIJEBAIGAM = OIAPNLFMIFI;
			}
		}
	}

	public AMNFKBNDFOA DONPFNIKPPP(int IHCHOJFOAAJ)
	{
		if (!CCBMOJENIHI.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return null;
		}
		return AFNGPMOHCIG.get_Item(value);
	}

	public void CHMBEHKCGJE(int JFDBEBMJNEE)
	{
		MIHOJKHAMMI CS_0024_003C_003E8__locals6 = new MIHOJKHAMMI();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		if (JDEEIAAEGJK || GOOGACEHMBD == null || JFDBEBMJNEE < 0 || JFDBEBMJNEE >= AFNGPMOHCIG.Count)
		{
			return;
		}
		GOOGACEHMBD.CHMBEHKCGJE(JFDBEBMJNEE, 0f);
		if (PABMNMFNPEF != null)
		{
			PABMNMFNPEF.OFCHJEBIIKP();
		}
		CS_0024_003C_003E8__locals6.targetIndex = JFDBEBMJNEE;
		PABMNMFNPEF = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object _) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.PABMNMFNPEF = null;
			if (!CS_0024_003C_003E8__locals6._003C_003E4__this.JDEEIAAEGJK)
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.GOOGACEHMBD.CHMBEHKCGJE(CS_0024_003C_003E8__locals6.targetIndex, 0f);
			}
		});
	}

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= AFNGPMOHCIG.Count)
		{
			return;
		}
		AMNFKBNDFOA aMNFKBNDFOA = AFNGPMOHCIG.get_Item(JFDBEBMJNEE);
		int num = OIAPNLFMIFI.KCADELJACPM;
		if (num == 1)
		{
			if (OIAPNLFMIFI.DMLAAAJAFLL is CIJGNMAFJBD cIJGNMAFJBD)
			{
				cIJGNMAFJBD.OGGCIBGBFGL(aMNFKBNDFOA.GOLAOIABNFD);
			}
		}
		else if (OIAPNLFMIFI.DMLAAAJAFLL is EDIICGIBCKP hKEECEAMPNH)
		{
			HKMEDPCHHNJ(hKEECEAMPNH, aMNFKBNDFOA);
		}
	}

	private void GKLOCCJHCMN(LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		PBJOIBGMOBC CS_0024_003C_003E8__locals6 = new PBJOIBGMOBC();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		int num = OIAPNLFMIFI.KCADELJACPM;
		if (num == 1)
		{
			OIAPNLFMIFI.DMLAAAJAFLL = new CIJGNMAFJBD(OIAPNLFMIFI.HEBBAPGFALO);
		}
		else
		{
			CS_0024_003C_003E8__locals6.settingItem = new EDIICGIBCKP();
			CS_0024_003C_003E8__locals6.settingItem.GBHJFAEGNBF(OIAPNLFMIFI.HEBBAPGFALO, () =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.KFKGCICCACG(CS_0024_003C_003E8__locals6.settingItem);
			});
			OIAPNLFMIFI.DMLAAAJAFLL = CS_0024_003C_003E8__locals6.settingItem;
		}
		HPHKIAOOIMA.Add(OIAPNLFMIFI);
	}

	private int PBBKCMIKMBC(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= AFNGPMOHCIG.Count)
		{
			return 0;
		}
		if (AFNGPMOHCIG.get_Item(JFDBEBMJNEE).HPJHGCMDJAB != CDLBIKAAHKP.Title)
		{
			return 0;
		}
		return 1;
	}

	private void CNELBPHLGFB()
	{
		if (OAHLHOCDDHE != null)
		{
			OAHLHOCDDHE.OFCHJEBIIKP();
			OAHLHOCDDHE = null;
		}
	}

	public bool IJDMJKECGOC(uint DONIJOKCEHD)
	{
		if (DONIJOKCEHD == 0)
		{
			return false;
		}
		for (int i = 0; i < AFNGPMOHCIG.Count; i++)
		{
			if (AFNGPMOHCIG.get_Item(i).HPJHGCMDJAB == CDLBIKAAHKP.Title && AFNGPMOHCIG.get_Item(i).PMFIIBECCNN == DONIJOKCEHD)
			{
				CHMBEHKCGJE(i);
				return true;
			}
		}
		return false;
	}

	public void CLHAGDDCMCF()
	{
		for (int i = 0; i < HPHKIAOOIMA.Count; i++)
		{
			if (HPHKIAOOIMA.get_Item(i).DMLAAAJAFLL is EDIICGIBCKP { CLKBCAIIGDC: not false } eDIICGIBCKP)
			{
				eDIICGIBCKP.KIHKIFDOBCA(IDJOLHPECMD: false);
			}
		}
		JAIJEBAIGAM = null;
	}

	[CompilerGenerated]
	private void FNMJOIMGGCL(object NAPOICNDPCB)
	{
		GBEAJJBJIEI();
	}

	public void OBFAONABLCH(List<AMNFKBNDFOA> NGCHMKAAJNM)
	{
		AFNGPMOHCIG.Clear();
		if (NGCHMKAAJNM != null)
		{
			AFNGPMOHCIG.AddRange(NGCHMKAAJNM);
		}
		ABCIDAIOKEN();
	}

	private void ABCIDAIOKEN()
	{
		CCBMOJENIHI.Clear();
		for (int i = 0; i < AFNGPMOHCIG.Count; i++)
		{
			if (AFNGPMOHCIG.get_Item(i).HPJHGCMDJAB == CDLBIKAAHKP.Setting && !CCBMOJENIHI.ContainsKey(AFNGPMOHCIG.get_Item(i).BJHIGAPDGBP))
			{
				CCBMOJENIHI.Add(AFNGPMOHCIG.get_Item(i).BJHIGAPDGBP, i);
			}
		}
	}
}
