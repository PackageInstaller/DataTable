using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DAKLOAKEMHN
{
	[CompilerGenerated]
	private sealed class ONABEEJAMCN
	{
		public uint levelId;

		public DAKLOAKEMHN _003C_003E4__this;

		internal int BOBBJGAHGLG(uint taskId)
		{
			return Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(_003C_003E4__this.EGMLJPAGJED, taskId) switch
			{
				PNJFNFMIEAA.CanReceive => 0, 
				PNJFNFMIEAA.NotComplete => 1, 
				_ => 2, 
			};
		}

		internal bool HJCEJKLDMDA(uint taskId)
		{
			return LKPKEOCIFAI.OFJBAELPLDF.GetDataById(taskId).JBNHCMFEPCG == levelId;
		}

		public ONABEEJAMCN()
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
	private sealed class CJHFLHBNFDI
	{
		public DAKLOAKEMHN _003C_003E4__this;

		public int index;

		public uint levelId;

		public CJHFLHBNFDI()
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

		internal void JMKPPIHPEAF()
		{
			_003C_003E4__this.KMDACELDEBE = index;
			_003C_003E4__this.JCMJAGCJNMC.OOBMAFNFHCM();
			_003C_003E4__this.HLJGLJDHNLF(levelId);
		}
	}

	private LOJAADGAMAF DOOKDDOEPED;

	private List<uint> ODOFBGJCOIF = new List<uint>();

	private uint BOMMPOGHGMC;

	private JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP EGMLJPAGJED = JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Motorcycle;

	private List<uint> GHOILEMOMNP = new List<uint>();

	private uint[] OIEBEMMJGNG;

	private int KMDACELDEBE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NMLEDDFACCG;

	private RectTransform GFNOPGIGFND;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EMDFAECEFCL;

	private SuperGridScrollerController JCMJAGCJNMC;

	private SuperGridScrollerController CMKMNMPAKDE;

	public DAKLOAKEMHN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(NMLEDDFACCG).onClick = BECKCELCNCG;
		SuperGridScrollerController jCMJAGCJNMC = JCMJAGCJNMC;
		jCMJAGCJNMC.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(jCMJAGCJNMC.FNDPOPNPFMI, new Action<LoopGridViewItem>(CALCNGGCEOI));
		SuperGridScrollerController jCMJAGCJNMC2 = JCMJAGCJNMC;
		jCMJAGCJNMC2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(jCMJAGCJNMC2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(PMJMJNMEGPI));
		SuperGridScrollerController cMKMNMPAKDE = CMKMNMPAKDE;
		cMKMNMPAKDE.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(cMKMNMPAKDE.FNDPOPNPFMI, new Action<LoopGridViewItem>(KFPHNKPNIPP));
		SuperGridScrollerController cMKMNMPAKDE2 = CMKMNMPAKDE;
		cMKMNMPAKDE2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(cMKMNMPAKDE2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(IBKHNIKNMJB));
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void BECKCELCNCG(GameObject PJIBLJBPEAO)
	{
		if (OIEBEMMJGNG.Length == 0)
		{
			return;
		}
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(EGMLJPAGJED, OIEBEMMJGNG, (int JENJHNLHGFO) =>
		{
			if (JENJHNLHGFO == -1000001)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
				{
					JCMJAGCJNMC.OOBMAFNFHCM();
					CMKMNMPAKDE.OOBMAFNFHCM();
					GIADJNADKKK();
				});
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		});
	}

	[CompilerGenerated]
	private void CGPLFBAPFJP()
	{
		JCMJAGCJNMC.OOBMAFNFHCM();
		CMKMNMPAKDE.OOBMAFNFHCM();
		GIADJNADKKK();
	}

	[CompilerGenerated]
	private bool IGNOIKAJCOK(uint HNPMAKOFEGO)
	{
		//IL_0002: Expected I8, but got I4
		((long[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = 5L;
		if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (byte)/*Error near IL_0008: Stack underflow*/;
			_ = 2;
			/*Error near IL_0009: Invalid branch target*/;
		}
	}

	public void MHEEICBDOEE()
	{
	}

	private void KFPHNKPNIPP(LoopGridViewItem OIAPNLFMIFI)
	{
		OIAPNLFMIFI.DMLAAAJAFLL = new HGPGCLFOFPJ(OIAPNLFMIFI.HEBBAPGFALO);
	}

	public void PKBKGFGNFBL(LOJAADGAMAF DOOKDDOEPED, IFHGDIKDEGJ LFEJAICLDNI)
	{
		this.DOOKDDOEPED = DOOKDDOEPED;
		GELNIOMHJAF dataById = LKPKEOCIFAI.DECDAEHLEBB.GetDataById(LFEJAICLDNI.KGGMGNODPBD);
		ODOFBGJCOIF = dataById.BJHIGAPDGBP.ToList();
		BOMMPOGHGMC = LFEJAICLDNI.OLJNLKIMMFB;
		GIADJNADKKK();
		if (ODOFBGJCOIF.Count > 0)
		{
			KMDACELDEBE = 0;
			JEMBNDDLNME dataById2 = LKPKEOCIFAI.NLNNLDNOOAC.GetDataById(BOMMPOGHGMC);
			if (dataById2 != null)
			{
				uint num = dataById2.BJHIGAPDGBP.FirstOrDefault(checked((uint HNPMAKOFEGO) =>
				{
					//IL_0002: Expected I8, but got I4
					((long[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = 5L;
					if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = (byte)/*Error near IL_0008: Stack underflow*/;
					_ = 2;
					/*Error near IL_0009: Invalid branch target*/;
				}));
				if (num != 0)
				{
					EEOGNMEANHK dataById3 = LKPKEOCIFAI.OFJBAELPLDF.GetDataById(num);
					int num2 = ODOFBGJCOIF.IndexOf(dataById3.JBNHCMFEPCG);
					if (num2 >= 0)
					{
						KMDACELDEBE = num2;
					}
				}
			}
		}
		JCMJAGCJNMC.NDHGHLJMJKB = ODOFBGJCOIF.Count;
		JCMJAGCJNMC.CHMBEHKCGJE(KMDACELDEBE);
		JCMJAGCJNMC.OOBMAFNFHCM();
		HLJGLJDHNLF(ODOFBGJCOIF.get_Item(KMDACELDEBE));
	}

	[CompilerGenerated]
	private void IBHFLNMHCHG()
	{
		JCMJAGCJNMC.OOBMAFNFHCM();
		GIADJNADKKK();
	}

	private void HLJGLJDHNLF(uint NAJIIMOICOE)
	{
		ONABEEJAMCN CS_0024_003C_003E8__locals4 = new ONABEEJAMCN();
		CS_0024_003C_003E8__locals4.levelId = NAJIIMOICOE;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		JEMBNDDLNME dataById = LKPKEOCIFAI.NLNNLDNOOAC.GetDataById(BOMMPOGHGMC);
		if (dataById != null)
		{
			GHOILEMOMNP = (from taskId in dataById.BJHIGAPDGBP
				where LKPKEOCIFAI.OFJBAELPLDF.GetDataById(taskId).JBNHCMFEPCG == CS_0024_003C_003E8__locals4.levelId
				orderby Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(CS_0024_003C_003E8__locals4._003C_003E4__this.EGMLJPAGJED, taskId) switch
				{
					PNJFNFMIEAA.CanReceive => 0, 
					PNJFNFMIEAA.NotComplete => 1, 
					_ => 2, 
				}, taskId
				select taskId).ToList();
			CMKMNMPAKDE.NDHGHLJMJKB = GHOILEMOMNP.Count;
			CMKMNMPAKDE.OOBMAFNFHCM();
		}
	}

	private unsafe void CALCNGGCEOI(LoopGridViewItem OIAPNLFMIFI)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		if ((/*Error near IL_0004: Stack underflow*/ ^ /*Error near IL_0004: Stack underflow*/) == 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (uint)/*Error near IL_000a: Stack underflow*/;
		/*Error near IL_000a: Invalid branch target*/;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		GFNOPGIGFND = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpDeco");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		JCMJAGCJNMC = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpTabList");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
	}

	private void PMJMJNMEGPI(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		CJHFLHBNFDI CS_0024_003C_003E8__locals13 = new CJHFLHBNFDI();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.index = JFDBEBMJNEE;
		if (CS_0024_003C_003E8__locals13.index >= 0 && CS_0024_003C_003E8__locals13.index < ODOFBGJCOIF.Count && OIAPNLFMIFI.DMLAAAJAFLL is KBJKINDANBJ kBJKINDANBJ)
		{
			CS_0024_003C_003E8__locals13.levelId = ODOFBGJCOIF.get_Item(CS_0024_003C_003E8__locals13.index);
			kBJKINDANBJ.PKBKGFGNFBL(CS_0024_003C_003E8__locals13.levelId, BOMMPOGHGMC, CS_0024_003C_003E8__locals13.index == KMDACELDEBE, () =>
			{
				CS_0024_003C_003E8__locals13._003C_003E4__this.KMDACELDEBE = CS_0024_003C_003E8__locals13.index;
				CS_0024_003C_003E8__locals13._003C_003E4__this.JCMJAGCJNMC.OOBMAFNFHCM();
				CS_0024_003C_003E8__locals13._003C_003E4__this.HLJGLJDHNLF(CS_0024_003C_003E8__locals13.levelId);
			});
		}
	}

	private void GIADJNADKKK()
	{
		JEMBNDDLNME dataById = LKPKEOCIFAI.NLNNLDNOOAC.GetDataById(BOMMPOGHGMC);
		if (dataById == null)
		{
			NMLEDDFACCG.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		OIEBEMMJGNG = dataById.BJHIGAPDGBP.Where(checked((uint HNPMAKOFEGO) =>
		{
			//IL_0002: Expected I8, but got I4
			((long[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = 5L;
			if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (byte)/*Error near IL_0008: Stack underflow*/;
			_ = 2;
			/*Error near IL_0009: Invalid branch target*/;
		})).ToArray();
		NMLEDDFACCG.KJKHOEOBEPE(OIEBEMMJGNG.Length != 0);
		DOOKDDOEPED.OCNFPDPBFMF();
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < GHOILEMOMNP.Count && OIAPNLFMIFI.DMLAAAJAFLL is HGPGCLFOFPJ hGPGCLFOFPJ)
		{
			uint dLAPGBMEGJK = GHOILEMOMNP.get_Item(JFDBEBMJNEE);
			hGPGCLFOFPJ.PKBKGFGNFBL(dLAPGBMEGJK, () =>
			{
				JCMJAGCJNMC.OOBMAFNFHCM();
				GIADJNADKKK();
			});
		}
	}

	[CompilerGenerated]
	private bool DOLFDADBOEH(uint HNPMAKOFEGO)
	{
		//IL_0002: Expected I8, but got I4
		((long[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = 5L;
		if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (byte)/*Error near IL_0008: Stack underflow*/;
			_ = 2;
			/*Error near IL_0009: Invalid branch target*/;
		}
	}

	[CompilerGenerated]
	private void PMJEDBLPIBI(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
			{
				JCMJAGCJNMC.OOBMAFNFHCM();
				CMKMNMPAKDE.OOBMAFNFHCM();
				GIADJNADKKK();
			});
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}
}
