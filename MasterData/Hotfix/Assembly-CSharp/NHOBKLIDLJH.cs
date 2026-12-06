using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NHOBKLIDLJH
{
	[CompilerGenerated]
	private sealed class ODJJEJINIIB
	{
		public bool needCheck;

		public NHOBKLIDLJH _003C_003E4__this;

		public uint tableID;

		public bool canJumpOut;

		public ODJJEJINIIB()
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

		internal void IONALCKIEOG()
		{
			if (needCheck)
			{
				_003C_003E4__this.PKBKGFGNFBL(tableID, _003C_003E4__this.BCDADCIPGEL, canJumpOut, MJILMANNECM: false);
			}
		}
	}

	private OIJFLKHENML BCDADCIPGEL;

	private EBGLLDNOAOO BMLPJICEELG;

	private bool NDLNHPMPDFA;

	private uint AGIDDFMBNJG;

	private int HHKKAAHIDGP;

	private string HAFJAMEHHNM = string.Empty;

	private Action JJKNCOLEFOO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text CJNCJHJOPBM;

	private GFButton BHMBNPHKLKN;

	private RectTransform AEJKHIPKDNJ;

	private RectTransform OIALDDAMEEM;

	private RectTransform COJDKIHCFBG;

	private RectTransform NGAHDLCHJLE;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public NHOBKLIDLJH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = FDLJOFLLPCM;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CJNCJHJOPBM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AccessName");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		AEJKHIPKDNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Action");
		OIALDDAMEEM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Open");
		COJDKIHCFBG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Close");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
	}

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(uint BEPPOPHGNEA, OIJFLKHENML FCNECAOLANN, bool BNNCHFJEELA = true, bool MJILMANNECM = true)
	{
		ODJJEJINIIB CS_0024_003C_003E8__locals11 = new ODJJEJINIIB();
		CS_0024_003C_003E8__locals11.needCheck = MJILMANNECM;
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.tableID = BEPPOPHGNEA;
		CS_0024_003C_003E8__locals11.canJumpOut = BNNCHFJEELA;
		IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
		EBGLLDNOAOO eBGLLDNOAOO = (BMLPJICEELG = LKPKEOCIFAI.HGAJPGMJEGH.GetDataById(CS_0024_003C_003E8__locals11.tableID));
		BCDADCIPGEL = FCNECAOLANN;
		NDLNHPMPDFA = CS_0024_003C_003E8__locals11.canJumpOut;
		CJNCJHJOPBM.text = eBGLLDNOAOO.FGEANDDHBBM.EFBNCCHMFCE;
		uint num = eBGLLDNOAOO.PAPJDGEPNMB;
		string[] array = eBGLLDNOAOO.EAHFEBDIEJH.Split(':');
		if (array.Length != 0)
		{
			uint.TryParse(array[0], out AGIDDFMBNJG);
		}
		if (AGIDDFMBNJG != 0)
		{
			HHKKAAHIDGP = MHCKECCEIAH.DMPNODNJOJC(AGIDDFMBNJG, () =>
			{
				if (CS_0024_003C_003E8__locals11.needCheck)
				{
					CS_0024_003C_003E8__locals11._003C_003E4__this.PKBKGFGNFBL(CS_0024_003C_003E8__locals11.tableID, CS_0024_003C_003E8__locals11._003C_003E4__this.BCDADCIPGEL, CS_0024_003C_003E8__locals11.canJumpOut, MJILMANNECM: false);
				}
			});
		}
		JIPGEIIMFKB dataById = LKPKEOCIFAI.DNAILGKOLMK.GetDataById(AGIDDFMBNJG);
		if (dataById != null)
		{
			string text = dataById.FJOHFBDLKDH;
			List<int> list = new List<int>();
			if (!string.IsNullOrEmpty(text))
			{
				string[] array2 = text.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
				for (int num2 = 0; num2 < array2.Length; num2++)
				{
					list.Add(int.Parse(array2[num2]));
				}
			}
		}
		BHMBNPHKLKN.interactable = AGIDDFMBNJG != 0;
		if (num == 99)
		{
			OIALDDAMEEM.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			COJDKIHCFBG.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		}
		else if (eBGLLDNOAOO == null || !eBGLLDNOAOO.MJAMDLBELGC)
		{
			OIALDDAMEEM.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		}
		else if (AGIDDFMBNJG != 0)
		{
			OIALDDAMEEM.gameObject.KLCJCELOAKB(HHKKAAHIDGP == 0 && HAFJAMEHHNM.Length == 0);
			COJDKIHCFBG.gameObject.KLCJCELOAKB(HHKKAAHIDGP < 0);
		}
		else
		{
			OIALDDAMEEM.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			COJDKIHCFBG.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		}
	}

	private void FDLJOFLLPCM(GameObject BPHHALPPCME)
	{
		if (!NDLNHPMPDFA)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(903334));
		}
		else if (HHKKAAHIDGP != 0)
		{
			JIPGEIIMFKB dataById = LKPKEOCIFAI.DNAILGKOLMK.GetDataById(AGIDDFMBNJG);
			string fCMKJABEDAA = string.Empty;
			if (dataById != null)
			{
				if (HHKKAAHIDGP == -1)
				{
					fCMKJABEDAA = string.Format(HOMJKCMHFCE.OEFJKLGKDEC((int)dataById.KNMNMJJOFFF), HOMJKCMHFCE.OEFJKLGKDEC(103054));
				}
				else if (HHKKAAHIDGP > 0)
				{
					fCMKJABEDAA = MHCKECCEIAH.HIGIFJNJEGD(LKPKEOCIFAI.KLJENOKHPAH.GetDataById(HHKKAAHIDGP));
				}
				else if (HHKKAAHIDGP == -2)
				{
					fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(103070);
				}
				else if (HHKKAAHIDGP == -3)
				{
					fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(150001);
				}
				PDOCNHDPILG.DLPJCGHFIBL(fCMKJABEDAA);
			}
		}
		else if (HAFJAMEHHNM.Length > 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HAFJAMEHHNM);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)AGIDDFMBNJG);
		}
	}
}
