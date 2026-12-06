using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IGGAAMLIHPE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class OFJDFENDDOM
	{
		public KKDKOCEFJLE uiComLeftTab1ItemV2;

		public IGGAAMLIHPE _003C_003E4__this;

		public OFJDFENDDOM()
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

		internal void OOAMCCJKFDD(int index)
		{
			_003C_003E4__this.HNCAGCBCKOL(index, uiComLeftTab1ItemV2);
		}
	}

	[CompilerGenerated]
	private sealed class FPBLHIJPJMF
	{
		public IGGAAMLIHPE _003C_003E4__this;

		public uint curPlanIndex;

		public FPMEMJGMAJF _003C_003E9__2;

		public FPBLHIJPJMF()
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

		internal void GOLFJOAKGKO(object o)
		{
			if (!_003C_003E4__this.OGDMMMDCOOO.MDAELCOOLID.ContainsKey(curPlanIndex))
			{
				BMMPCAKDIBM();
				return;
			}
			Singleton<PCJKIFLOMPO>.Instance.ENGOPOBHCFD(_003C_003E4__this.KILFAGFNENC.PLDKNIKPHPP.IHCHOJFOAAJ, curPlanIndex, (int no) =>
			{
				BMMPCAKDIBM();
			});
		}

		internal void BMMPCAKDIBM()
		{
			_003C_003E4__this.KILFAGFNENC.MDAELCOOLID.Remove(curPlanIndex);
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(251036, _003C_003E4__this.LCFLHNKMDAJ));
			_003C_003E4__this.DAKOFOGKHKO(_003C_003E4__this.LCFLHNKMDAJ);
		}

		internal void NGCBMFCBCHG(int no)
		{
			BMMPCAKDIBM();
		}
	}

	[CompilerGenerated]
	private sealed class FJMDGIKBNEN
	{
		public IGGAAMLIHPE _003C_003E4__this;

		public FDNIAPHOKEI weaponModLockConfig;

		internal void LCFDGMGOELG(object o)
		{
			_003C_003E4__this.BNJJAPJOBJK(weaponModLockConfig);
		}

		public FJMDGIKBNEN()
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

	private MNBCNOONEKO MCMNDDJLJKE;

	private HEDJCNKCCCK OGDMMMDCOOO;

	private HEDJCNKCCCK KILFAGFNENC;

	private KKDKOCEFJLE EFPJDPKHBKB;

	private GOOIPAJGBNC GFEENDDAHEM;

	private GOOIPAJGBNC NIIFCJDDGJE;

	private int LCFLHNKMDAJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button LEPJHMHJNON;

	private Button AACLJMEMKCH;

	private Button FEMLMBNDBHM;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform HFGHFMJGDEH;

	private RectTransform ONAHKCACMHK;

	private RectTransform BELDFIMLLEP;

	private RectTransform OBOEPKHJEBJ;

	private Button GHMPBFPIKFO;

	private Text MDPHBEDHNFI;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		LEPJHMHJNON = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDelete");
		AACLJMEMKCH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Programme");
		FEMLMBNDBHM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Save");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		ONAHKCACMHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Info");
		BELDFIMLLEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_List");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		GHMPBFPIKFO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_New");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
	}

	private void DKJFIFJKEHF(object BLBAOLKJKLI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void NKMKAMAAGBN()
	{
		Transform transform = FAALMOIFKAC.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		for (int j = 0; j < 5; j++)
		{
			OFJDFENDDOM CS_0024_003C_003E8__locals13 = new OFJDFENDDOM();
			CS_0024_003C_003E8__locals13._003C_003E4__this = this;
			int num = j + 1;
			Transform transform2 = null;
			transform2 = ((transform.childCount <= j) ? FAALMOIFKAC.GHHMGPGKEBD() : transform.GetChild(j));
			CS_0024_003C_003E8__locals13.uiComLeftTab1ItemV2 = new KKDKOCEFJLE(transform2);
			CS_0024_003C_003E8__locals13.uiComLeftTab1ItemV2.BAHDPAGAJBN(num, (int index) =>
			{
				CS_0024_003C_003E8__locals13._003C_003E4__this.HNCAGCBCKOL(index, CS_0024_003C_003E8__locals13.uiComLeftTab1ItemV2);
			});
			CS_0024_003C_003E8__locals13.uiComLeftTab1ItemV2.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
			bool flag = j == 0;
			CS_0024_003C_003E8__locals13.uiComLeftTab1ItemV2.NKKEJDKGIKJ(flag);
			if (num == 1)
			{
				CS_0024_003C_003E8__locals13.uiComLeftTab1ItemV2.MEGBENKDIPG(HOMJKCMHFCE.OEFJKLGKDEC(251021));
			}
			if (num == 2)
			{
				CS_0024_003C_003E8__locals13.uiComLeftTab1ItemV2.MEGBENKDIPG(HOMJKCMHFCE.OEFJKLGKDEC(251022));
			}
			if (num == 3)
			{
				CS_0024_003C_003E8__locals13.uiComLeftTab1ItemV2.MEGBENKDIPG(HOMJKCMHFCE.OEFJKLGKDEC(251055));
			}
			if (num == 4)
			{
				CS_0024_003C_003E8__locals13.uiComLeftTab1ItemV2.MEGBENKDIPG(HOMJKCMHFCE.OEFJKLGKDEC(251056));
			}
			if (num == 5)
			{
				CS_0024_003C_003E8__locals13.uiComLeftTab1ItemV2.MEGBENKDIPG(HOMJKCMHFCE.OEFJKLGKDEC(251057));
			}
			if (flag)
			{
				EFPJDPKHBKB = CS_0024_003C_003E8__locals13.uiComLeftTab1ItemV2;
			}
		}
		HNCAGCBCKOL(1, EFPJDPKHBKB);
	}

	private void DLOFEACKEEJ()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			IPALLIBENGJ();
		};
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			GIPNOCEGADK();
		};
		ButtonEventTriggerListener.GMBACJEEACH(LEPJHMHJNON.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			HDAFKGBGHOJ();
		};
		ButtonEventTriggerListener.GMBACJEEACH(AACLJMEMKCH.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			FMNIBJGDGNN();
		};
		ButtonEventTriggerListener.GMBACJEEACH(FEMLMBNDBHM.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			AMGBBMNICID();
		};
		ButtonEventTriggerListener.GMBACJEEACH(GHMPBFPIKFO.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			EBOJGKBGFON();
		};
	}

	private void CHLLNABAGKN()
	{
		OGDMMMDCOOO = Singleton<PCJKIFLOMPO>.Instance.OFPHIPLCGGE(MCMNDDJLJKE.IHCHOJFOAAJ);
		KILFAGFNENC = new HEDJCNKCCCK(OGDMMMDCOOO);
	}

	private void AFKLJPIPNCH()
	{
		for (int i = 0; i < 2; i++)
		{
			if (HFGHFMJGDEH.childCount <= i)
			{
				Object.Instantiate(ONAHKCACMHK, HFGHFMJGDEH, worldPositionStays: false);
			}
		}
	}

	[CompilerGenerated]
	private void HFAKLFKHMCJ(GameObject PJIBLJBPEAO)
	{
		GIPNOCEGADK();
	}

	private void DAKOFOGKHKO(int OFIODIIEEBC)
	{
		bool flag = KILFAGFNENC.MDAELCOOLID.ContainsKey((uint)OFIODIIEEBC);
		OBOEPKHJEBJ.KJKHOEOBEPE(!flag);
		BELDFIMLLEP.KJKHOEOBEPE(flag);
		GHMPBFPIKFO.transform.parent.EJIOKCJNFOL(!flag);
		FEMLMBNDBHM.transform.parent.EJIOKCJNFOL(flag);
		LEPJHMHJNON.transform.parent.EJIOKCJNFOL(flag);
		if (flag)
		{
			FDNIAPHOKEI gEGNGKAEBIN = KILFAGFNENC.MDAELCOOLID.get_Item((uint)OFIODIIEEBC);
			GFEENDDAHEM = new GOOIPAJGBNC(HFGHFMJGDEH.GetChild(0));
			NIIFCJDDGJE = new GOOIPAJGBNC(HFGHFMJGDEH.GetChild(1));
			GFEENDDAHEM.AGHHMENBCAK(IDJOLHPECMD: true);
			NIIFCJDDGJE.AGHHMENBCAK(IDJOLHPECMD: true);
			GFEENDDAHEM.CFICCADAICH(gEGNGKAEBIN, MCMNDDJLJKE);
			NIIFCJDDGJE.HBPPJDDEJNN(gEGNGKAEBIN, MCMNDDJLJKE);
		}
	}

	private void IONMBJICDIA()
	{
		if (KILFAGFNENC.MDAELCOOLID.Count <= 0 || MCMNDDJLJKE.IHCHOJFOAAJ == 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, FDNIAPHOKEI> item in KILFAGFNENC.MDAELCOOLID)
		{
			if (item.Value.OJBNMMMLPIB(MCMNDDJLJKE.IHCHOJFOAAJ))
			{
				BNJJAPJOBJK(item.Value);
			}
		}
	}

	[CompilerGenerated]
	private void MEHPCMNADLG(GameObject PJIBLJBPEAO)
	{
		IPALLIBENGJ();
	}

	private void HNCAGCBCKOL(int OFIODIIEEBC, KKDKOCEFJLE KOHILOJBDEJ)
	{
		LCFLHNKMDAJ = OFIODIIEEBC;
		EFPJDPKHBKB?.NKKEJDKGIKJ(AEGBDPPNNHC: false);
		EFPJDPKHBKB = KOHILOJBDEJ;
		EFPJDPKHBKB?.NKKEJDKGIKJ(AEGBDPPNNHC: true);
		DAKOFOGKHKO(OFIODIIEEBC);
	}

	[CompilerGenerated]
	private void HOJCGOPBOHC(GameObject PJIBLJBPEAO)
	{
		HDAFKGBGHOJ();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void EBOJGKBGFON()
	{
		uint lCFLHNKMDAJ = (uint)LCFLHNKMDAJ;
		if (KILFAGFNENC.MDAELCOOLID.ContainsKey(lCFLHNKMDAJ))
		{
			LoggerHelper.Error($"mylog:已有方案{lCFLHNKMDAJ}");
			return;
		}
		FDNIAPHOKEI fDNIAPHOKEI = new FDNIAPHOKEI();
		fDNIAPHOKEI.CCCAPBJCJFE.Clear();
		fDNIAPHOKEI.EGCOAJNHLFH = 1u;
		KILFAGFNENC.MDAELCOOLID.Add(lCFLHNKMDAJ, fDNIAPHOKEI);
		DAKOFOGKHKO(LCFLHNKMDAJ);
	}

	private void HDAFKGBGHOJ()
	{
		FPBLHIJPJMF CS_0024_003C_003E8__locals11 = new FPBLHIJPJMF();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.curPlanIndex = (uint)LCFLHNKMDAJ;
		if (KILFAGFNENC.MDAELCOOLID.get_Item(CS_0024_003C_003E8__locals11.curPlanIndex).CCCAPBJCJFE.Count == 0)
		{
			CS_0024_003C_003E8__locals11.BMMPCAKDIBM();
			return;
		}
		string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(251035, CS_0024_003C_003E8__locals11.curPlanIndex);
		MessageBox.DAMHDGAOLMP(HOMJKCMHFCE.OEFJKLGKDEC(251031), fCMKJABEDAA, null, (object o) =>
		{
			if (!CS_0024_003C_003E8__locals11._003C_003E4__this.OGDMMMDCOOO.MDAELCOOLID.ContainsKey(CS_0024_003C_003E8__locals11.curPlanIndex))
			{
				CS_0024_003C_003E8__locals11.BMMPCAKDIBM();
			}
			else
			{
				Singleton<PCJKIFLOMPO>.Instance.ENGOPOBHCFD(CS_0024_003C_003E8__locals11._003C_003E4__this.KILFAGFNENC.PLDKNIKPHPP.IHCHOJFOAAJ, CS_0024_003C_003E8__locals11.curPlanIndex, (int no) =>
				{
					CS_0024_003C_003E8__locals11.BMMPCAKDIBM();
				});
			}
		}, null, KOOODOBOGBA.OFPKOLFGBEM.Default);
	}

	[CompilerGenerated]
	private void HMLBBEGBCOC(GameObject PJIBLJBPEAO)
	{
		AMGBBMNICID();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MCMNDDJLJKE = null;
		OGDMMMDCOOO = null;
		KILFAGFNENC = null;
		EFPJDPKHBKB = null;
		GFEENDDAHEM = null;
		NIIFCJDDGJE = null;
	}

	private unsafe void GIPNOCEGADK()
	{
		//IL_0004: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0006: Stack underflow*/ < checked((long)(*unchecked((uint*)(nint)/*Error near IL_0003: Stack underflow*/))))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void KBBLDOHHNCP()
	{
		if (KILFAGFNENC.Equals(OGDMMMDCOOO))
		{
			OBBAHOMKLNP();
			return;
		}
		string text = null;
		Dictionary<uint, bool> dictionary = KILFAGFNENC.FGJOHJELMBL(OGDMMMDCOOO);
		int num = 0;
		int num2 = -1;
		foreach (KeyValuePair<uint, bool> item in dictionary)
		{
			if (!item.Value)
			{
				num++;
				num2 = (int)item.Key;
			}
		}
		if (num == 1)
		{
			text = HOMJKCMHFCE.OEFJKLGKDEC(251032);
			if (num2 == -1)
			{
				LoggerHelper.Error("mylog:方案判断错误");
				OBBAHOMKLNP();
				return;
			}
			int num3 = num2;
			text = string.Format(text, num3);
		}
		else
		{
			if (num != KILFAGFNENC.MDAELCOOLID.Count)
			{
				LoggerHelper.Error("mylog:方案判断错误");
				OBBAHOMKLNP();
				return;
			}
			text = HOMJKCMHFCE.OEFJKLGKDEC(251039);
		}
		MessageBox.DAMHDGAOLMP(HOMJKCMHFCE.OEFJKLGKDEC(251031), text, null, DKJFIFJKEHF, JMGKFPLOJCH, KOOODOBOGBA.OFPKOLFGBEM.Default);
	}

	private void BNJJAPJOBJK(FDNIAPHOKEI GEGNGKAEBIN)
	{
		DGJDJNKONNH dataById = LKPKEOCIFAI.LKGDPFFEMBA.GetDataById(MCMNDDJLJKE.IHCHOJFOAAJ);
		GEGNGKAEBIN.CCCAPBJCJFE.Clear();
		foreach (uint item in dataById.IBMBLHCKKJI)
		{
			GEGNGKAEBIN.CCCAPBJCJFE.Add(item);
		}
		GEGNGKAEBIN.EGCOAJNHLFH = dataById.KPAFIPCEMLO;
		DAKOFOGKHKO(LCFLHNKMDAJ);
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void OJPBKAOOFFP(GameObject PJIBLJBPEAO)
	{
		FMNIBJGDGNN();
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void JMGKFPLOJCH(object BLBAOLKJKLI)
	{
	}

	[CompilerGenerated]
	private void OJGJJGLENJB(GameObject PJIBLJBPEAO)
	{
		EBOJGKBGFON();
	}

	private void FMNIBJGDGNN()
	{
		FJMDGIKBNEN CS_0024_003C_003E8__locals9 = new FJMDGIKBNEN();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		uint lCFLHNKMDAJ = (uint)LCFLHNKMDAJ;
		KILFAGFNENC.MDAELCOOLID.TryGetValue(lCFLHNKMDAJ, out CS_0024_003C_003E8__locals9.weaponModLockConfig);
		if (CS_0024_003C_003E8__locals9.weaponModLockConfig == null)
		{
			CS_0024_003C_003E8__locals9.weaponModLockConfig = new FDNIAPHOKEI();
			KILFAGFNENC.MDAELCOOLID.Add(lCFLHNKMDAJ, CS_0024_003C_003E8__locals9.weaponModLockConfig);
		}
		if (CS_0024_003C_003E8__locals9.weaponModLockConfig.CCCAPBJCJFE.Count == 0)
		{
			BNJJAPJOBJK(CS_0024_003C_003E8__locals9.weaponModLockConfig);
			return;
		}
		string format = HOMJKCMHFCE.OEFJKLGKDEC(251033);
		format = string.Format(format, lCFLHNKMDAJ);
		MessageBox.DAMHDGAOLMP(HOMJKCMHFCE.OEFJKLGKDEC(251031), format, null, (object o) =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.BNJJAPJOBJK(CS_0024_003C_003E8__locals9.weaponModLockConfig);
		}, null, KOOODOBOGBA.OFPKOLFGBEM.Default);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DLOFEACKEEJ();
		AFKLJPIPNCH();
		NKMKAMAAGBN();
		IONMBJICDIA();
		if (MCMNDDJLJKE == null || MCMNDDJLJKE.IHCHOJFOAAJ == 0)
		{
			MDPHBEDHNFI.text = Singleton<PCJKIFLOMPO>.Instance.BAMPINFEDAC.LOFOELMBDBM.EFBNCCHMFCE;
		}
		else
		{
			MDPHBEDHNFI.text = MCMNDDJLJKE.LOFOELMBDBM.EFBNCCHMFCE;
		}
	}

	private unsafe void IPALLIBENGJ()
	{
		//IL_0004: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0006: Stack underflow*/ < checked((long)(*unchecked((uint*)(nint)/*Error near IL_0003: Stack underflow*/))))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void AMGBBMNICID()
	{
		uint cLBMCAIIECA = MCMNDDJLJKE.IHCHOJFOAAJ;
		uint lCFLHNKMDAJ = (uint)LCFLHNKMDAJ;
		RepeatedField<uint> repeatedField = new RepeatedField<uint>();
		uint num = 0u;
		if (KILFAGFNENC.MDAELCOOLID.TryGetValue(lCFLHNKMDAJ, out var value))
		{
			num = value.EGCOAJNHLFH;
			foreach (uint item in value.CCCAPBJCJFE)
			{
				repeatedField.Add(item);
			}
		}
		if (repeatedField.Length == 0)
		{
			PDOCNHDPILG.LMNJKPJOPIG(251030);
			return;
		}
		if (repeatedField.Length < num)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(251038));
			return;
		}
		Singleton<PCJKIFLOMPO>.Instance.CMKAOLCINPN(cLBMCAIIECA, lCFLHNKMDAJ, repeatedField, num, (int no) =>
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(251029));
		});
	}

	public IGGAAMLIHPE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		MCMNDDJLJKE = BLBAOLKJKLI.CEGOMBCLFEM as MNBCNOONEKO;
		CHLLNABAGKN();
		EIJFLKEIEOB = false;
	}
}
