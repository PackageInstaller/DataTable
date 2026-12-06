using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GOJFJGCLGHP
{
	[CompilerGenerated]
	private sealed class IAALODPAANA
	{
		public uint actId;

		public int idx;

		public Action claimCallBack;

		public FPMEMJGMAJF _003C_003E9__1;

		public ButtonEventTriggerListener.KLCLKGNOJHB _003C_003E9__0;

		public FPMEMJGMAJF _003C_003E9__3;

		public ButtonEventTriggerListener.KLCLKGNOJHB _003C_003E9__2;

		public IAALODPAANA()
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

		internal void NNPGPJGHMOD(int ret)
		{
			checked
			{
				if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
				{
					_ = (nuint)(ulong)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0004: Unknown opcode: 0xC7*/;
				}
				/*Error near IL_0016: Invalid branch target*/;
			}
		}

		internal void IONALCKIEOG(GameObject o)
		{
			Singleton<EAKKKCLKLJF>.Instance.JFADLPAKJEF(actId, (uint)idx, AKJFLNJEBCF: false, DHKPPLNLKMK: false, checked((int ret) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
				{
					_ = (nuint)(ulong)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0004: Unknown opcode: 0xC7*/;
				}
				/*Error near IL_0016: Invalid branch target*/;
			}));
		}

		internal void AHJGIHDPLNG(int ret)
		{
			checked
			{
				if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
				{
					_ = (nuint)(ulong)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0004: Unknown opcode: 0xC7*/;
				}
				/*Error near IL_0016: Invalid branch target*/;
			}
		}

		internal void PAFDINKFOHP(GameObject o)
		{
			Singleton<EAKKKCLKLJF>.Instance.JFADLPAKJEF(actId, (uint)idx, AKJFLNJEBCF: true, DHKPPLNLKMK: false, checked((int ret) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
				{
					_ = (nuint)(ulong)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0004: Unknown opcode: 0xC7*/;
				}
				/*Error near IL_0016: Invalid branch target*/;
			}));
		}
	}

	private int JFDBEBMJNEE;

	private List<MJHJCPICCOD> EBFCNMOACCL = new List<MJHJCPICCOD>();

	private List<MJHJCPICCOD> FPEBBODIKKM = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private ScrollListChild GCPOGFDJGOK;

	private ScrollListChild JINIKNFIPEA;

	private Animator IIELBLPBLKC;

	private RectTransform HLMNLFEDFHD;

	private RectTransform ABDALNLHEPI;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GCPOGFDJGOK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_GrpItem");
		JINIKNFIPEA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_GrpItem1");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		HLMNLFEDFHD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("Trans_NormalRoot");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
	}

	public void MHEEICBDOEE()
	{
		AENPHMBGHLB();
	}

	private void AENPHMBGHLB()
	{
		foreach (MJHJCPICCOD item in EBFCNMOACCL)
		{
			item?.MHEEICBDOEE();
		}
		EBFCNMOACCL.Clear();
		foreach (MJHJCPICCOD item2 in FPEBBODIKKM)
		{
			item2?.MHEEICBDOEE();
		}
		FPEBBODIKKM.Clear();
	}

	public void PKBKGFGNFBL(uint JDOAEINPJFL, int OGDJMLEPNMA, Action OIKLJIBOLDE)
	{
		IAALODPAANA CS_0024_003C_003E8__locals25 = new IAALODPAANA();
		CS_0024_003C_003E8__locals25.actId = JDOAEINPJFL;
		CS_0024_003C_003E8__locals25.idx = OGDJMLEPNMA;
		CS_0024_003C_003E8__locals25.claimCallBack = OIKLJIBOLDE;
		IPEDLMPGEDD iPEDLMPGEDD = EAKKKCLKLJF.KJKAGNIHMAC(CS_0024_003C_003E8__locals25.actId, (uint)(CS_0024_003C_003E8__locals25.idx + 1));
		if (iPEDLMPGEDD == null)
		{
			return;
		}
		HNHFGHCHKNF hNHFGHCHKNF = Singleton<EAKKKCLKLJF>.Instance.GHMPEKMPECH(CS_0024_003C_003E8__locals25.actId);
		if (hNHFGHCHKNF == null)
		{
			return;
		}
		IIELBLPBLKC.SetBool("CurrentLevel", CS_0024_003C_003E8__locals25.idx + 1 == hNHFGHCHKNF.CDLGLPAMBLK.Count);
		if (CS_0024_003C_003E8__locals25.idx + 1 < 10)
		{
			ALECGJNLLNK.text = "0";
		}
		else
		{
			ALECGJNLLNK.text = string.Empty;
		}
		ALECGJNLLNK.text += CS_0024_003C_003E8__locals25.idx + 1;
		AENPHMBGHLB();
		for (int i = 0; i < iPEDLMPGEDD.GBGOOONMEOA.OMLJOLDNBOE.Count; i++)
		{
			uint num = iPEDLMPGEDD.GBGOOONMEOA.OMLJOLDNBOE[i];
			uint iNBEPFFJIJG = iPEDLMPGEDD.GBGOOONMEOA.DNKINNAGKKE[i];
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(num);
			if (oIJFLKHENML == null)
			{
				continue;
			}
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(GCPOGFDJGOK.GHHMGPGKEBD());
			mJHJCPICCOD.AGBIEHDPONB(oIJFLKHENML, (int)iNBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			bool nJIEDNKDMOC = Singleton<EAKKKCLKLJF>.Instance.EPNELCEDCNO(CS_0024_003C_003E8__locals25.actId, CS_0024_003C_003E8__locals25.idx);
			mJHJCPICCOD.FJMNGEOGJKF(nJIEDNKDMOC);
			bool flag = Singleton<EAKKKCLKLJF>.Instance.NADPCMKHJPB(CS_0024_003C_003E8__locals25.actId, CS_0024_003C_003E8__locals25.idx);
			mJHJCPICCOD.LIECKMJFODD(flag);
			if (flag)
			{
				MHCKECCEIAH.DCCGIKDBLPO(mJHJCPICCOD.IBLKJPFNKJE).onClick = (GameObject o) =>
				{
					Singleton<EAKKKCLKLJF>.Instance.JFADLPAKJEF(CS_0024_003C_003E8__locals25.actId, (uint)CS_0024_003C_003E8__locals25.idx, AKJFLNJEBCF: false, DHKPPLNLKMK: false, checked((int ret) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
						{
							_ = (nuint)(ulong)/*Error near IL_0003: Stack underflow*/;
							/*Error near IL_0004: Unknown opcode: 0xC7*/;
						}
						/*Error near IL_0016: Invalid branch target*/;
					}));
				};
			}
			bool oLNJLCGMCGL = Singleton<EAKKKCLKLJF>.Instance.FENIJOEDBMN(CS_0024_003C_003E8__locals25.actId, CS_0024_003C_003E8__locals25.idx);
			mJHJCPICCOD.FLMAELDAEOK(oLNJLCGMCGL);
			EBFCNMOACCL.Add(mJHJCPICCOD);
		}
		for (int num2 = 0; num2 < iPEDLMPGEDD.AAMNMMJNANN.OMLJOLDNBOE.Count; num2++)
		{
			uint num3 = iPEDLMPGEDD.AAMNMMJNANN.OMLJOLDNBOE[num2];
			uint iNBEPFFJIJG2 = iPEDLMPGEDD.AAMNMMJNANN.DNKINNAGKKE[num2];
			OIJFLKHENML oIJFLKHENML2 = HOMJKCMHFCE.OMFPOKKFHHO(num3);
			if (oIJFLKHENML2 == null)
			{
				continue;
			}
			MJHJCPICCOD mJHJCPICCOD2 = new MJHJCPICCOD(JINIKNFIPEA.GHHMGPGKEBD());
			mJHJCPICCOD2.AGBIEHDPONB(oIJFLKHENML2, (int)iNBEPFFJIJG2, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			bool nJIEDNKDMOC2 = Singleton<EAKKKCLKLJF>.Instance.GNJCCBAJKAM(CS_0024_003C_003E8__locals25.actId, CS_0024_003C_003E8__locals25.idx);
			mJHJCPICCOD2.FJMNGEOGJKF(nJIEDNKDMOC2);
			bool flag2 = Singleton<EAKKKCLKLJF>.Instance.GMMADIMAFIJ(CS_0024_003C_003E8__locals25.actId, CS_0024_003C_003E8__locals25.idx);
			mJHJCPICCOD2.LIECKMJFODD(flag2);
			if (flag2)
			{
				MHCKECCEIAH.DCCGIKDBLPO(mJHJCPICCOD2.IBLKJPFNKJE).onClick = (GameObject o) =>
				{
					Singleton<EAKKKCLKLJF>.Instance.JFADLPAKJEF(CS_0024_003C_003E8__locals25.actId, (uint)CS_0024_003C_003E8__locals25.idx, AKJFLNJEBCF: true, DHKPPLNLKMK: false, checked((int ret) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
						{
							_ = (nuint)(ulong)/*Error near IL_0003: Stack underflow*/;
							/*Error near IL_0004: Unknown opcode: 0xC7*/;
						}
						/*Error near IL_0016: Invalid branch target*/;
					}));
				};
			}
			bool oLNJLCGMCGL2 = Singleton<EAKKKCLKLJF>.Instance.HKCFAAPJNOP(CS_0024_003C_003E8__locals25.actId, CS_0024_003C_003E8__locals25.idx);
			mJHJCPICCOD2.FLMAELDAEOK(oLNJLCGMCGL2);
			mJHJCPICCOD2.EMEKLHGJJBL(iPEDLMPGEDD.IADNFNMCMFF);
			FPEBBODIKKM.Add(mJHJCPICCOD2);
		}
	}

	public GOJFJGCLGHP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
