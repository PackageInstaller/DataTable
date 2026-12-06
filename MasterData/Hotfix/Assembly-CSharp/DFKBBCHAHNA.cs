using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DFKBBCHAHNA : MNHDMEHGBAF
{
	[CompilerGenerated]
	private sealed class AHMEMODDHGN
	{
		public DFKBBCHAHNA _003C_003E4__this;

		public Action callback;

		public AHMEMODDHGN()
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

		internal void OJLFJGGNEEN(int no)
		{
			if (no == -1000001)
			{
				_003C_003E4__this.MPCNKJNKGOL();
				_003C_003E4__this.PKBKGFGNFBL();
				_003C_003E4__this.BBAHFHJFANH();
				_003C_003E4__this.ONKBLALEFJE.CNIMLKOEGDB();
				callback?.Invoke();
			}
			_003C_003E4__this.ONKBLALEFJE.DLODMMBEMDK(NGADOECMJMP: true);
		}
	}

	private PPOFDLCHHBM ONKBLALEFJE;

	private List<LNHPGEMCFPI> PMPCKHCMAHH = new List<LNHPGEMCFPI>();

	private LNHPGEMCFPI EBAHGHMPKKL;

	private readonly List<uint> JILJGEAKOOP = new List<uint> { 2u, 25u, 8301u, 1610000u };

	private PLDGFKKLLHF KHCDLFHADIF;

	private uint BMIKNALLKNK;

	private OIJFLKHENML MOPBLKPCMDO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DIPELDNAGKI;

	private GFButton FFMKONOGMHJ;

	private Button GFKJCDIECBK;

	private Button JKDDJAKPEFO;

	private Button HAHLOJBGDJL;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild KOAOKFEEHHA;

	private SuperGridScrollerController CMKMNMPAKDE;

	private Text ADLJMAAGDLF;

	public void EINEAMBNHAB(uint KOKKEMABOMA)
	{
		if (EBAHGHMPKKL.NKBNMBNBABJ.CICBJAGANKJ == KOKKEMABOMA)
		{
			PKBKGFGNFBL();
		}
	}

	private void JDJJBJFECLB()
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(MOPBLKPCMDO.IHCHOJFOAAJ);
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(400128, oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE));
	}

	private void CEHMOCGCLJD(Action JJKNCOLEFOO = null)
	{
		AHMEMODDHGN CS_0024_003C_003E8__locals8 = new AHMEMODDHGN();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.callback = JJKNCOLEFOO;
		ONKBLALEFJE.DLODMMBEMDK(NGADOECMJMP: false);
		Singleton<MAIACLPCDLN>.Instance.EBADHDAPONG(MOPBLKPCMDO.IHCHOJFOAAJ, (int no) =>
		{
			if (no == -1000001)
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.MPCNKJNKGOL();
				CS_0024_003C_003E8__locals8._003C_003E4__this.PKBKGFGNFBL();
				CS_0024_003C_003E8__locals8._003C_003E4__this.BBAHFHJFANH();
				CS_0024_003C_003E8__locals8._003C_003E4__this.ONKBLALEFJE.CNIMLKOEGDB();
				CS_0024_003C_003E8__locals8.callback?.Invoke();
			}
			CS_0024_003C_003E8__locals8._003C_003E4__this.ONKBLALEFJE.DLODMMBEMDK(NGADOECMJMP: true);
		});
	}

	[CompilerGenerated]
	private void FEEIHMKFOMD()
	{
		JDJJBJFECLB();
		ONKBLALEFJE.DLODMMBEMDK(NGADOECMJMP: true);
	}

	[CompilerGenerated]
	private void GCHBDHPDKGH(int ONIFPOFFDEJ)
	{
		if (ONIFPOFFDEJ == -1000001)
		{
			MPCNKJNKGOL();
			PKBKGFGNFBL();
			BBAHFHJFANH();
		}
		ONKBLALEFJE.DLODMMBEMDK(NGADOECMJMP: true);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void JINBLAAGIDL(Action JJKNCOLEFOO)
	{
		long num = Singleton<MAIACLPCDLN>.Instance.CBOIJKANBII();
		if (num == 0L)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(400131, MOPBLKPCMDO.LOFOELMBDBM.EFBNCCHMFCE));
			return;
		}
		JJMJDLIJMJC dataById = LKPKEOCIFAI.MIAEMMHHKIA.GetDataById(BMIKNALLKNK);
		uint num2 = Singleton<MAIACLPCDLN>.Instance.HNFCGNMKFNL(dataById, Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE);
		num = Math.Min(num, num2);
		if (Singleton<KPCJJPMADCP>.Instance.GDJPJPKHPOA(MOPBLKPCMDO.IHCHOJFOAAJ, (uint)num))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(400132));
			return;
		}
		ONKBLALEFJE.DLODMMBEMDK(NGADOECMJMP: false);
		Singleton<MAIACLPCDLN>.Instance.AMLIBJBLKPP(BMIKNALLKNK, (uint)num, (int ONIFPOFFDEJ) =>
		{
			if (ONIFPOFFDEJ == -1000001)
			{
				CEHMOCGCLJD(() =>
				{
					PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
					{
						JDJJBJFECLB();
						ONKBLALEFJE.DLODMMBEMDK(NGADOECMJMP: true);
					});
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
				});
			}
		});
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ.gameObject).onClick = (GameObject go) =>
		{
			_ = 6;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(GFKJCDIECBK.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			ONKBLALEFJE.DLODMMBEMDK(NGADOECMJMP: false);
			Singleton<MAIACLPCDLN>.Instance.EBADHDAPONG(MOPBLKPCMDO.IHCHOJFOAAJ, (int ONIFPOFFDEJ) =>
			{
				if (ONIFPOFFDEJ == -1000001)
				{
					MPCNKJNKGOL();
					PKBKGFGNFBL();
					BBAHFHJFANH();
				}
				ONKBLALEFJE.DLODMMBEMDK(NGADOECMJMP: true);
			});
		};
		ButtonEventTriggerListener.GMBACJEEACH(JKDDJAKPEFO.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			JINBLAAGIDL(() =>
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(400130));
			});
		};
		ButtonEventTriggerListener.GMBACJEEACH(HAHLOJBGDJL.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (Singleton<MAIACLPCDLN>.Instance.CBOIJKANBII() > 0)
			{
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(BMIKNALLKNK);
				OIJFLKHENML oIJFLKHENML2 = HOMJKCMHFCE.OMFPOKKFHHO(MOPBLKPCMDO.IHCHOJFOAAJ);
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(400133), HOMJKCMHFCE.OEFJKLGKDEC(400134, oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE, oIJFLKHENML2.LOFOELMBDBM.EFBNCCHMFCE), null, (object BPHHALPPCME) =>
				{
					JINBLAAGIDL(() =>
					{
						JDJJBJFECLB();
					});
				});
			}
			else
			{
				CEHMOCGCLJD(JDJJBJFECLB);
			}
		};
	}

	private void MPCNKJNKGOL()
	{
		BMIKNALLKNK = Singleton<MAIACLPCDLN>.Instance.MMMLBKGCNDO.Key;
	}

	public void PKBKGFGNFBL()
	{
		if (EBAHGHMPKKL != null)
		{
			MOPBLKPCMDO = EBAHGHMPKKL.HLBEMDFFEFE;
			KHCDLFHADIF.AGBIEHDPONB(MOPBLKPCMDO);
			DIPELDNAGKI.text = Singleton<MAIACLPCDLN>.Instance.EDNKFJONEOC(EBAHGHMPKKL.NKBNMBNBABJ, Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE).ToString();
			uint num = Singleton<MAIACLPCDLN>.Instance.HNFCGNMKFNL(EBAHGHMPKKL.NKBNMBNBABJ, Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE);
			if (BMIKNALLKNK != 0 && BMIKNALLKNK == EBAHGHMPKKL.NKBNMBNBABJ.CICBJAGANKJ)
			{
				long num2 = Singleton<MAIACLPCDLN>.Instance.CBOIJKANBII();
				num2 = (long)Mathf.Min(num2, num);
				ADLJMAAGDLF.text = HOMJKCMHFCE.OEFJKLGKDEC(400126, num2, num);
				KHCDLFHADIF.EFNODPDPDBH(1f * (float)num2 / (float)num);
				KHCDLFHADIF.FDFBBFEJIFM(HAGLNLAFGNA: true);
			}
			else
			{
				ADLJMAAGDLF.text = HOMJKCMHFCE.OEFJKLGKDEC(400126, 0, num);
				KHCDLFHADIF.EFNODPDPDBH(0f);
				KHCDLFHADIF.FDFBBFEJIFM(HAGLNLAFGNA: false);
			}
			IMGHLAAAHKD();
		}
	}

	public void HEIOIBOCHLK()
	{
		MPCNKJNKGOL();
		BCMGLEJMOKJ();
		BBAHFHJFANH();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DIPELDNAGKI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Number");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		GFKJCDIECBK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnStart");
		JKDDJAKPEFO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnTake");
		HAHLOJBGDJL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnSwitch");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		ADLJMAAGDLF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CurNumber");
	}

	private void BCMGLEJMOKJ()
	{
		if (KHCDLFHADIF == null)
		{
			Transform iIHMKDNGOAA = ((KOAOKFEEHHA.transform.childCount <= 0) ? KOAOKFEEHHA.GHHMGPGKEBD() : KOAOKFEEHHA.transform.GetChild(0));
			KHCDLFHADIF = new PLDGFKKLLHF(iIHMKDNGOAA);
		}
	}

	public DFKBBCHAHNA(Transform IIHMKDNGOAA, PPOFDLCHHBM KJOGFPDLOKG)
	{
		ONKBLALEFJE = KJOGFPDLOKG;
		CABFAEFNFJI(IIHMKDNGOAA);
		PCPANOLKFGF();
		EKIFFOHJCLB();
	}

	public void FALCDMCOLAO()
	{
		EBAHGHMPKKL?.OCJHPGDFPFE(AEGBDPPNNHC: false);
		EBAHGHMPKKL = null;
	}

	[CompilerGenerated]
	private void PMDMFODCDNE(GameObject PJIBLJBPEAO)
	{
		JINBLAAGIDL(() =>
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(400130));
		});
	}

	public string NJNINFDJEBH()
	{
		if (BMIKNALLKNK == 0)
		{
			return HOMJKCMHFCE.OEFJKLGKDEC(400123);
		}
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(BMIKNALLKNK);
		return HOMJKCMHFCE.OEFJKLGKDEC(400128, oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE);
	}

	public void MOEEEKONKLD()
	{
		if (EBAHGHMPKKL.NKBNMBNBABJ.CICBJAGANKJ == BMIKNALLKNK)
		{
			PKBKGFGNFBL();
		}
	}

	private void BBAHFHJFANH()
	{
		for (int i = 0; i < PMPCKHCMAHH.Count; i++)
		{
			LNHPGEMCFPI lNHPGEMCFPI = PMPCKHCMAHH.get_Item(i);
			uint num = JILJGEAKOOP.get_Item(i);
			JJMJDLIJMJC dataById = LKPKEOCIFAI.MIAEMMHHKIA.GetDataById(num);
			lNHPGEMCFPI.PKBKGFGNFBL(dataById, CFHIPHDPNFF, PCLAANFNHBN: false);
			lNHPGEMCFPI.OIFAHOPGGLG(BMIKNALLKNK == dataById.CICBJAGANKJ);
			if (BMIKNALLKNK != 0 && BMIKNALLKNK == dataById.CICBJAGANKJ)
			{
				CFHIPHDPNFF(lNHPGEMCFPI);
			}
			if (BMIKNALLKNK == 0 && i == 0)
			{
				CFHIPHDPNFF(lNHPGEMCFPI);
			}
		}
	}

	[CompilerGenerated]
	private void ANEMLDAPIID(GameObject PJIBLJBPEAO)
	{
		ONKBLALEFJE.DLODMMBEMDK(NGADOECMJMP: false);
		Singleton<MAIACLPCDLN>.Instance.EBADHDAPONG(MOPBLKPCMDO.IHCHOJFOAAJ, (int ONIFPOFFDEJ) =>
		{
			if (ONIFPOFFDEJ == -1000001)
			{
				MPCNKJNKGOL();
				PKBKGFGNFBL();
				BBAHFHJFANH();
			}
			ONKBLALEFJE.DLODMMBEMDK(NGADOECMJMP: true);
		});
	}

	private void CFHIPHDPNFF(LNHPGEMCFPI OIAPNLFMIFI)
	{
		if (Singleton<MAIACLPCDLN>.Instance.EDNKFJONEOC(OIAPNLFMIFI.NKBNMBNBABJ, Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE) == 0)
		{
			uint key = (from kv in OIAPNLFMIFI.NKBNMBNBABJ.GFAMPENMKMP.ToDictionary((KeyValuePair<uint, uint> k) => k.Key, (KeyValuePair<uint, uint> v) => v.Value)
				where kv.Value != 0
				orderby kv.Key
				select kv).FirstOrDefault().Key;
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(400190, key));
		}
		else
		{
			EBAHGHMPKKL?.OCJHPGDFPFE(AEGBDPPNNHC: false);
			EBAHGHMPKKL = OIAPNLFMIFI;
			EBAHGHMPKKL?.OCJHPGDFPFE(AEGBDPPNNHC: true);
			PKBKGFGNFBL();
		}
	}

	[CompilerGenerated]
	private void CJNOBIKLJHI()
	{
		JDJJBJFECLB();
	}

	[CompilerGenerated]
	private void AFFMLJDMJDD(object BPHHALPPCME)
	{
		JINBLAAGIDL(() =>
		{
			JDJJBJFECLB();
		});
	}

	private void IMGHLAAAHKD()
	{
		GFKJCDIECBK.transform.parent.KJKHOEOBEPE(BMIKNALLKNK == 0);
		JKDDJAKPEFO.transform.parent.KJKHOEOBEPE(BMIKNALLKNK != 0 && BMIKNALLKNK == EBAHGHMPKKL.NKBNMBNBABJ.HFECNFHCGGM);
		HAHLOJBGDJL.transform.parent.KJKHOEOBEPE(BMIKNALLKNK != 0 && BMIKNALLKNK != EBAHGHMPKKL.NKBNMBNBABJ.HFECNFHCGGM);
	}

	[CompilerGenerated]
	private void BHIDIMINMJE(int ONIFPOFFDEJ)
	{
		if (ONIFPOFFDEJ != -1000001)
		{
			return;
		}
		CEHMOCGCLJD(() =>
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
			{
				JDJJBJFECLB();
				ONKBLALEFJE.DLODMMBEMDK(NGADOECMJMP: true);
			});
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		});
	}

	public void MHEEICBDOEE()
	{
	}

	[CompilerGenerated]
	private void NKAAMHHLPCD(GameObject PJIBLJBPEAO)
	{
		if (Singleton<MAIACLPCDLN>.Instance.CBOIJKANBII() > 0)
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(BMIKNALLKNK);
			OIJFLKHENML oIJFLKHENML2 = HOMJKCMHFCE.OMFPOKKFHHO(MOPBLKPCMDO.IHCHOJFOAAJ);
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(400133), HOMJKCMHFCE.OEFJKLGKDEC(400134, oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE, oIJFLKHENML2.LOFOELMBDBM.EFBNCCHMFCE), null, (object BPHHALPPCME) =>
			{
				JINBLAAGIDL(() =>
				{
					JDJJBJFECLB();
				});
			});
		}
		else
		{
			CEHMOCGCLJD(JDJJBJFECLB);
		}
	}

	public void LKOLLIOIEBI()
	{
		PKBKGFGNFBL();
	}

	[CompilerGenerated]
	private void EBHNKCCHMPD()
	{
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
		{
			JDJJBJFECLB();
			ONKBLALEFJE.DLODMMBEMDK(NGADOECMJMP: true);
		});
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
	}

	private void EKIFFOHJCLB()
	{
		PMPCKHCMAHH = new List<LNHPGEMCFPI>();
		long count = LKPKEOCIFAI.MIAEMMHHKIA.Count;
		Transform transform = FAALMOIFKAC.transform;
		HNPDKPBBNJF.ABABFFDGNDJ(transform, ECACABAAFDJ: false);
		for (int i = 0; i < count; i++)
		{
			Transform transform2 = null;
			transform2 = ((transform.childCount <= i) ? FAALMOIFKAC.GHHMGPGKEBD() : transform.GetChild(i));
			transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
			LNHPGEMCFPI item = new LNHPGEMCFPI(transform2);
			PMPCKHCMAHH.Add(item);
		}
	}
}
