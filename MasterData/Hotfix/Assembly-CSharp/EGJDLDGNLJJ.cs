using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EGJDLDGNLJJ
{
	[CompilerGenerated]
	private sealed class LMIABMIOOLB
	{
		public int rewardId;

		public LMIABMIOOLB()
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
	private sealed class KCAIMIAHGPH
	{
		public ODCPCCFKEHB itemView;

		public LMIABMIOOLB CS_0024_003C_003E8__locals1;

		public KCAIMIAHGPH()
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

		internal void AHJGIHDPLNG()
		{
			if (LKPKEOCIFAI.AAADHKPKHFM.GetDataById(CS_0024_003C_003E8__locals1.rewardId, ignoreEmpty: true) != null)
			{
				ANKHKMGHHOB.HPLJKFPDDLE(new ANKHKMGHHOB.HAMFMEHIKFN
				{
					NGIAFEBEBLH = itemView.IIOABMACGMK.transform,
					ICEEOKIEEPA = new NJEDNGHNLKB
					{
						LPPNHNIELOA = (uint)CS_0024_003C_003E8__locals1.rewardId
					}
				});
			}
			else
			{
				NLMJDPDDGON.JLKLAKGIIAK(HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals1.rewardId), -1, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
			}
		}
	}

	[CompilerGenerated]
	private int KIDODLABFEO__BackingField;

	[CompilerGenerated]
	private uint FMKBKPGDKFO__BackingField;

	private Action<EGJDLDGNLJJ> BPBHCHLGILL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAPBBEOBNKF;

	private Button NMLEDDFACCG;

	private RectTransform BPANIINPJPH;

	private RectTransform GMJGMENDLDL;

	private ScrollListChild PIMCJPOIGLK;

	public int JGHOMMNALCB
	{
		[CompilerGenerated]
		get
		{
			return KIDODLABFEO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KIDODLABFEO__BackingField = value;
		}
	}

	public uint KJCIKGFCDEP
	{
		[CompilerGenerated]
		get
		{
			return FMKBKPGDKFO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FMKBKPGDKFO__BackingField = value;
		}
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, uint NAJIIMOICOE, Action<EGJDLDGNLJJ> BPBHCHLGILL, Transform EHHIFOHBPKM)
	{
		JGHOMMNALCB = JFDBEBMJNEE;
		KJCIKGFCDEP = NAJIIMOICOE;
		this.BPBHCHLGILL = BPBHCHLGILL;
		OMPPPPLGCLH dataById = LKPKEOCIFAI.HBDLHHPLNKP.GetDataById(NAJIIMOICOE);
		GAPBBEOBNKF.text = $"{NAJIIMOICOE:D2}";
		MHJIIPMGNOD.KJHOHHFCOOF kJHOHHFCOOF = Singleton<MHJIIPMGNOD>.Instance.APLLMGLFJHI((int)NAJIIMOICOE);
		GMJGMENDLDL.KJKHOEOBEPE(JLDANEKNAAH: false);
		BPANIINPJPH.KJKHOEOBEPE(JLDANEKNAAH: false);
		NMLEDDFACCG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		switch (kJHOHHFCOOF)
		{
		case MHJIIPMGNOD.KJHOHHFCOOF.Claimed:
			GMJGMENDLDL.KJKHOEOBEPE(JLDANEKNAAH: true);
			break;
		case MHJIIPMGNOD.KJHOHHFCOOF.NeedClaim:
			NMLEDDFACCG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			break;
		case MHJIIPMGNOD.KJHOHHFCOOF.NotClaim:
			BPANIINPJPH.KJKHOEOBEPE(JLDANEKNAAH: true);
			break;
		}
		PIMCJPOIGLK.PNIJEOPHBEE();
		using List<int>.Enumerator enumerator = new List<int>(dataById.MJBEIBBKNIN.Keys).OrderBy((int o) => o).ToList().GetEnumerator();
		while (enumerator.MoveNext())
		{
			LMIABMIOOLB lMIABMIOOLB = new LMIABMIOOLB();
			lMIABMIOOLB.rewardId = enumerator.Current;
			KCAIMIAHGPH CS_0024_003C_003E8__locals10 = new KCAIMIAHGPH();
			CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1 = lMIABMIOOLB;
			CS_0024_003C_003E8__locals10.itemView = new ODCPCCFKEHB(PIMCJPOIGLK.JBJILGPFMHJ(), OCEMLHBPJOP: true);
			CS_0024_003C_003E8__locals10.itemView.PKBKGFGNFBL((uint)CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1.rewardId, dataById.MJBEIBBKNIN[CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1.rewardId]);
			CS_0024_003C_003E8__locals10.itemView.PPCLPDHBEPJ(() =>
			{
				if (LKPKEOCIFAI.AAADHKPKHFM.GetDataById(CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1.rewardId, ignoreEmpty: true) != null)
				{
					ANKHKMGHHOB.HPLJKFPDDLE(new ANKHKMGHHOB.HAMFMEHIKFN
					{
						NGIAFEBEBLH = CS_0024_003C_003E8__locals10.itemView.IIOABMACGMK.transform,
						ICEEOKIEEPA = new NJEDNGHNLKB
						{
							LPPNHNIELOA = (uint)CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1.rewardId
						}
					});
				}
				else
				{
					NLMJDPDDGON.JLKLAKGIIAK(HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1.rewardId), -1, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
				}
			});
		}
	}

	public EGJDLDGNLJJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = OJCCDAKGFGH;
	}

	private void OJCCDAKGFGH(GameObject PJIBLJBPEAO)
	{
		BPBHCHLGILL?.Invoke(this);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		BPANIINPJPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unfinish");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		PIMCJPOIGLK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpListNew");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}
}
