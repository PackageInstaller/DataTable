using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BOGAKFGBFMC
{
	[CompilerGenerated]
	private sealed class KDDNEOOGCOL
	{
		public BOGAKFGBFMC _003C_003E4__this;

		public RectTransform ps5GotoHintContainerRedPoint;

		internal void IONALCKIEOG(int ret)
		{
			if (ret.PDGJBGCPCDD())
			{
				_003C_003E4__this.HDNOCBKKKCH.KJKHOEOBEPE(Singleton<JMFPODHBGBC>.Instance.AFHDNEHHEBE());
			}
		}

		internal void NNPGPJGHMOD(HIDInputBindPage o)
		{
			ps5GotoHintContainerRedPoint?.EJIOKCJNFOL(_003C_003E4__this.HDNOCBKKKCH.gameObject.activeInHierarchy);
		}

		internal void AHJGIHDPLNG(bool b)
		{
			_003C_003E4__this.KLLOINMOCDA.KJKHOEOBEPE(JLDANEKNAAH: false);
		}

		internal void PAFDINKFOHP(string path, int count)
		{
			if (!FFCPJMPJBKK.AFAJDBHNIDM() || Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML == 0)
			{
				_003C_003E4__this.HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			else
			{
				_003C_003E4__this.HDNOCBKKKCH.KJKHOEOBEPE(count > 0);
			}
		}

		public KDDNEOOGCOL()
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

	private GJMOCMIDCCI NEEBPPIPBBP;

	private bool EMNLFBAOIDH;

	private bool HFNAAMAMOFG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text AEAEMNGPIFA;

	private Text DCLHIBHKHKB;

	private RectTransform DLKGNKNFGEA;

	private RectTransform HDNOCBKKKCH;

	private GFButton JNDMIFPICMN;

	private UICountdown KLMKHNANLMA;

	private Image GBPKIOJKBPO;

	private RectTransform OKLDBLBAHGG;

	private RectTransform FOAMHCANCNA;

	private RectTransform MKEPCHMGEEG;

	private RectTransform KLLOINMOCDA;

	private UICountdown FFPMMDJAGPA;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void KDHIPIHEBID(bool DMABCFMOFHP)
	{
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	public BOGAKFGBFMC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(JNDMIFPICMN).onClick = (GameObject BPHHALPPCME) =>
		{
			switch (NEEBPPIPBBP.IHCHOJFOAAJ)
			{
			case 1u:
				JCFBEKBMEJI.BIMAHCBFMIL.HEMODPDDCML(0);
				break;
			case 2u:
				if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.ControlFight, CKNCOAIPHIN: true))
				{
					if (!HFNAAMAMOFG)
					{
						PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(103080));
					}
					else if (!CPCHHGOFGPK.NADKMOPHAHO())
					{
						CPCHHGOFGPK.HLOBHDPCLOL();
						Singleton<JMFPODHBGBC>.Instance.LLFHMCFICEA(AKJFLNJEBCF: true);
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlFightChapterPanel);
					}
				}
				break;
			case 3u:
				if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Rogue, CKNCOAIPHIN: true))
				{
					IOMBCJGCKNG.KPOBLNHONPM();
				}
				break;
			case 4u:
				if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Darkzone, CKNCOAIPHIN: true))
				{
					NJCJHFOMOIL.KMNEEFELOLC();
				}
				break;
			case 5u:
				NJKEDFPFDIH.CBGJEAMDAKB();
				break;
			}
		};
		KLMKHNANLMA.LANABCFKEAD(KDHIPIHEBID);
	}

	[CompilerGenerated]
	private void OGAPKIAGEHM(GameObject BPHHALPPCME)
	{
		switch (NEEBPPIPBBP.IHCHOJFOAAJ)
		{
		case 1u:
			JCFBEKBMEJI.BIMAHCBFMIL.HEMODPDDCML(0);
			break;
		case 2u:
			if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.ControlFight, CKNCOAIPHIN: true))
			{
				if (!HFNAAMAMOFG)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(103080));
				}
				else if (!CPCHHGOFGPK.NADKMOPHAHO())
				{
					CPCHHGOFGPK.HLOBHDPCLOL();
					Singleton<JMFPODHBGBC>.Instance.LLFHMCFICEA(AKJFLNJEBCF: true);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlFightChapterPanel);
				}
			}
			break;
		case 3u:
			if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Rogue, CKNCOAIPHIN: true))
			{
				IOMBCJGCKNG.KPOBLNHONPM();
			}
			break;
		case 4u:
			if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Darkzone, CKNCOAIPHIN: true))
			{
				NJCJHFOMOIL.KMNEEFELOLC();
			}
			break;
		case 5u:
			NJKEDFPFDIH.CBGJEAMDAKB();
			break;
		}
	}

	public void PKBKGFGNFBL(GJMOCMIDCCI DMLAAAJAFLL, RectTransform JMCHGHMMDAE)
	{
		KDDNEOOGCOL CS_0024_003C_003E8__locals8 = new KDDNEOOGCOL();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.ps5GotoHintContainerRedPoint = JMCHGHMMDAE;
		NEEBPPIPBBP = DMLAAAJAFLL;
		DCLHIBHKHKB.text = NEEBPPIPBBP.LOFOELMBDBM.EFBNCCHMFCE;
		GBPKIOJKBPO.sprite = APCFNMEIDEM.DJPIJMGCPPB("RecentActivitie/" + NEEBPPIPBBP.GMMOMGEMNBG);
		EMNLFBAOIDH = NEEBPPIPBBP.AKJFLNJEBCF != 0 && !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(NEEBPPIPBBP.AKJFLNJEBCF);
		HFNAAMAMOFG = false;
		HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
		OKLDBLBAHGG.KJKHOEOBEPE(JLDANEKNAAH: false);
		KLLOINMOCDA.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (!EMNLFBAOIDH)
		{
			if (NEEBPPIPBBP.IHCHOJFOAAJ == 2)
			{
				Singleton<JMFPODHBGBC>.Instance.CFFOIAHKENB((int ret) =>
				{
					if (ret.PDGJBGCPCDD())
					{
						CS_0024_003C_003E8__locals8._003C_003E4__this.HDNOCBKKKCH.KJKHOEOBEPE(Singleton<JMFPODHBGBC>.Instance.AFHDNEHHEBE());
					}
				});
			}
			else if (NEEBPPIPBBP.IHCHOJFOAAJ == 3)
			{
				HDNOCBKKKCH.KJKHOEOBEPE(IOMBCJGCKNG.PGLNFHHPLKN());
			}
			else if (NEEBPPIPBBP.IHCHOJFOAAJ == 4)
			{
				OKLDBLBAHGG.KJKHOEOBEPE(JLDANEKNAAH: true);
				KLMKHNANLMA.GMBABDPHHIL(NJCJHFOMOIL.JDGCAAHJEJC());
				HDNOCBKKKCH.KJKHOEOBEPE(NJCJHFOMOIL.MPKCMJILAJE());
				if (!Singleton<LCHCJLPEHJI>.Instance.DCLLBKHHCDG())
				{
					KLLOINMOCDA.KJKHOEOBEPE(JLDANEKNAAH: true);
					FFPMMDJAGPA.GMBABDPHHIL(Singleton<LCHCJLPEHJI>.Instance.LIIFAMDCGII());
					FFPMMDJAGPA.LANABCFKEAD((bool b) =>
					{
						CS_0024_003C_003E8__locals8._003C_003E4__this.KLLOINMOCDA.KJKHOEOBEPE(JLDANEKNAAH: false);
					});
				}
			}
			else if (NEEBPPIPBBP.IHCHOJFOAAJ == 5)
			{
				UIRedPointWatcher.FNHOIPPPNIL(HDNOCBKKKCH, "ESMainPanelRedRoot", (string path, int count) =>
				{
					if (!FFCPJMPJBKK.AFAJDBHNIDM() || Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML == 0)
					{
						CS_0024_003C_003E8__locals8._003C_003E4__this.HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
					}
					else
					{
						CS_0024_003C_003E8__locals8._003C_003E4__this.HDNOCBKKKCH.KJKHOEOBEPE(count > 0);
					}
				});
				Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("ESMainPanelRedRoot");
			}
		}
		DLKGNKNFGEA.KJKHOEOBEPE(JLDANEKNAAH: true);
		MKEPCHMGEEG.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (NEEBPPIPBBP.DEFHJKLNAAJ != 0)
		{
			if (EMNLFBAOIDH)
			{
				MKEPCHMGEEG.KJKHOEOBEPE(JLDANEKNAAH: false);
				FOAMHCANCNA.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			else
			{
				FOAMHCANCNA.KJKHOEOBEPE(JLDANEKNAAH: false);
				FIIHKPPPKLA fIIHKPPPKLA = Singleton<LCHCJLPEHJI>.Instance.IKCMPCMLOIO(NEEBPPIPBBP.DEFHJKLNAAJ);
				if (fIIHKPPPKLA != null)
				{
					if (NEEBPPIPBBP.IHCHOJFOAAJ == 3)
					{
						AEAEMNGPIFA.text = HOMJKCMHFCE.OEFJKLGKDEC(381166);
					}
					else
					{
						KLMKHNANLMA.GMBABDPHHIL(fIIHKPPPKLA.DPNEGCDHJHI);
					}
					KLMKHNANLMA.KJKHOEOBEPE(JLDANEKNAAH: true);
					OKLDBLBAHGG.KJKHOEOBEPE(JLDANEKNAAH: true);
					DLKGNKNFGEA.KJKHOEOBEPE(JLDANEKNAAH: false);
					HFNAAMAMOFG = true;
				}
			}
		}
		else
		{
			DLKGNKNFGEA.KJKHOEOBEPE(EMNLFBAOIDH);
			MKEPCHMGEEG.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (NEEBPPIPBBP.IHCHOJFOAAJ == 5 && (!FFCPJMPJBKK.AFAJDBHNIDM() || Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML == 0))
		{
			DLKGNKNFGEA.KJKHOEOBEPE(JLDANEKNAAH: true);
			FOAMHCANCNA.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		HIDInputBindPage component = IIOABMACGMK.transform.GetComponent<HIDInputBindPage>();
		if (component != null)
		{
			component.OnSelectAction = (HIDInputBindPage o) =>
			{
				CS_0024_003C_003E8__locals8.ps5GotoHintContainerRedPoint?.EJIOKCJNFOL(CS_0024_003C_003E8__locals8._003C_003E4__this.HDNOCBKKKCH.gameObject.activeInHierarchy);
			};
		}
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		JNDMIFPICMN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_RecentActivitieCombatEnterItem");
		KLMKHNANLMA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mCountdown");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		OKLDBLBAHGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Time");
		FOAMHCANCNA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLock");
		MKEPCHMGEEG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgUnOpne");
		KLLOINMOCDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLimitTime");
		FFPMMDJAGPA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mUICountdown_CloseTime");
	}
}
