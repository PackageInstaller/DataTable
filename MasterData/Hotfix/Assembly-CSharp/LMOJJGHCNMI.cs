using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LMOJJGHCNMI
{
	public class FPFFMEHBCPD
	{
		[CompilerGenerated]
		private sealed class DNOIJNFDACP
		{
			public OIJFLKHENML itemData;

			public DNOIJNFDACP()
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

			internal void IONALCKIEOG(GameObject o)
			{
				NLMJDPDDGON.JLKLAKGIIAK(itemData, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
			}
		}

		private Transform IIOABMACGMK;

		private Image GCLAMIDCKEG;

		private Text ALECGJNLLNK;

		private GFButton BHMBNPHKLKN;

		public void PKBKGFGNFBL(uint PNNMKIICJPD)
		{
			DNOIJNFDACP CS_0024_003C_003E8__locals4 = new DNOIJNFDACP();
			CS_0024_003C_003E8__locals4.itemData = HOMJKCMHFCE.OMFPOKKFHHO(PNNMKIICJPD);
			if (CS_0024_003C_003E8__locals4.itemData != null)
			{
				int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(PNNMKIICJPD, 0L);
				GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(CS_0024_003C_003E8__locals4.itemData.GPCAEFFCAME));
				ALECGJNLLNK.text = num.ToString();
				IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
				MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = (GameObject o) =>
				{
					NLMJDPDDGON.JLKLAKGIIAK(CS_0024_003C_003E8__locals4.itemData, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
				};
			}
		}

		public FPFFMEHBCPD(Transform IIHMKDNGOAA)
		{
			if (!(IIHMKDNGOAA == null))
			{
				IIOABMACGMK = IIHMKDNGOAA;
				GCLAMIDCKEG = IIHMKDNGOAA.Find("Root/Img_Icon").GetComponent<Image>();
				ALECGJNLLNK = IIHMKDNGOAA.Find("Root/Text_Num").GetComponent<Text>();
				BHMBNPHKLKN = IIHMKDNGOAA.GetComponent<GFButton>();
			}
		}
	}

	private bool NFPEGJCGIIF;

	private uint HNDJFLMBJMI;

	private List<PNOFKHNABDL> PKFFIKACAAH = new List<PNOFKHNABDL>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild LEAEOJDPDPL;

	private Text MDPHBEDHNFI;

	private GFButton HOHDMAKLJMB;

	private ScrollListChild MFPBHINAIMG;

	private Text BALPIFAECBK;

	private Animator BCEOKEGFEPC;

	[CompilerGenerated]
	private void DCDIEHKEMLI(GameObject BPHHALPPCME)
	{
		NFPEGJCGIIF = !NFPEGJCGIIF;
		LEAEOJDPDPL.EJIOKCJNFOL(!NFPEGJCGIIF);
		BCEOKEGFEPC.SetBool("Selected", !NFPEGJCGIIF);
		if (NFPEGJCGIIF)
		{
			return;
		}
		foreach (PNOFKHNABDL item in PKFFIKACAAH)
		{
			item?.OOBMAFNFHCM();
		}
	}

	public void PKBKGFGNFBL(uint HNDJFLMBJMI, List<BADCBGPKNCM> KLCBNCGKNPH, PNOFKHNABDL.IAAHOEHMDOO PDKHPNJPKJH, bool BIEDCEFJHGO)
	{
		this.HNDJFLMBJMI = HNDJFLMBJMI;
		NNAPDDLLBNP dataById = LKPKEOCIFAI.EFAPJAPGKKA.GetDataById(HNDJFLMBJMI);
		if (dataById == null)
		{
			return;
		}
		MDPHBEDHNFI.text = dataById.OOMPMKEGHFJ.EFBNCCHMFCE;
		BALPIFAECBK.KJKHOEOBEPE(JLDANEKNAAH: false);
		for (int i = PKFFIKACAAH.Count; i < KLCBNCGKNPH.Count; i++)
		{
			PKFFIKACAAH.Add(new PNOFKHNABDL(LEAEOJDPDPL.GHHMGPGKEBD()));
		}
		int j = 0;
		foreach (BADCBGPKNCM item in KLCBNCGKNPH)
		{
			if (item != null && item.LIBJHDKCLGM != null)
			{
				PNOFKHNABDL pNOFKHNABDL = PKFFIKACAAH.get_Item(j++);
				pNOFKHNABDL.AGHHMENBCAK(IDJOLHPECMD: true);
				pNOFKHNABDL.PKBKGFGNFBL(item, PDKHPNJPKJH, j == PKFFIKACAAH.Count);
			}
		}
		for (; j < PKFFIKACAAH.Count; j++)
		{
			PKFFIKACAAH.get_Item(j)?.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		if (BIEDCEFJHGO)
		{
			bool nFPEGJCGIIF = true;
			foreach (BADCBGPKNCM item2 in KLCBNCGKNPH)
			{
				if (item2 != null && !item2.CEBFNMDHFAA)
				{
					nFPEGJCGIIF = false;
					break;
				}
			}
			NFPEGJCGIIF = nFPEGJCGIIF;
		}
		LEAEOJDPDPL.EJIOKCJNFOL(!NFPEGJCGIIF);
		BCEOKEGFEPC.SetBool("Selected", !NFPEGJCGIIF);
		MHCKECCEIAH.DCCGIKDBLPO(HOHDMAKLJMB).onClick = (GameObject BPHHALPPCME) =>
		{
			NFPEGJCGIIF = !NFPEGJCGIIF;
			LEAEOJDPDPL.EJIOKCJNFOL(!NFPEGJCGIIF);
			BCEOKEGFEPC.SetBool("Selected", !NFPEGJCGIIF);
			if (!NFPEGJCGIIF)
			{
				foreach (PNOFKHNABDL item3 in PKFFIKACAAH)
				{
					item3?.OOBMAFNFHCM();
				}
			}
		};
		JENAACGNFAL();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LEAEOJDPDPL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpQuestList");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		HOHDMAKLJMB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Title");
		MFPBHINAIMG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Ticket");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		BCEOKEGFEPC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Title");
	}

	public void JENAACGNFAL()
	{
		NNAPDDLLBNP dataById = LKPKEOCIFAI.EFAPJAPGKKA.GetDataById(HNDJFLMBJMI);
		if (dataById == null)
		{
			return;
		}
		foreach (Transform item in MFPBHINAIMG.transform)
		{
			if (item.gameObject.activeSelf)
			{
				Object.Destroy(item.gameObject);
			}
		}
		if (HNDJFLMBJMI == 1 && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyDailyMisshion))
		{
			BALPIFAECBK.KJKHOEOBEPE(JLDANEKNAAH: true);
			uint aPPDANDKMMN = Singleton<BNBBMLJDNKF>.Instance.APPDANDKMMN;
			uint num = LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM;
			BALPIFAECBK.text = HOMJKCMHFCE.OEFJKLGKDEC(800001) + $" <color=#F26C1C>{aPPDANDKMMN}</color>/{num}";
		}
		if (HNDJFLMBJMI == 2 && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.ThemeActivity))
		{
			HashSet<uint> hashSet = new HashSet<uint>();
			List<KCGABDGICPG> list = Singleton<LCHCJLPEHJI>.Instance.PFBMKBOEJLI();
			if (list != null && list.Count > 0)
			{
				foreach (KCGABDGICPG item2 in list)
				{
					if (item2 == null)
					{
						continue;
					}
					MFNFLIEADHP dataById2 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(item2.FFLDLHLGKPA);
					if (dataById2 == null || dataById2.BFPEBBPGAEB == null || dataById2.JFGMAJNDNND == null)
					{
						continue;
					}
					if (dataById2.JFGMAJNDNND.ContainsKey(11003u))
					{
						uint num2 = dataById2.JFGMAJNDNND[11003u];
						if ((dataById2.BFPEBBPGAEB.ContainsKey(11003u) && !NJLJGIPKOMP.CONKJCPPMHM(dataById2.BFPEBBPGAEB[11003u])) || hashSet.Contains(num2))
						{
							continue;
						}
						new FPFFMEHBCPD(MFPBHINAIMG.GHHMGPGKEBD()).PKBKGFGNFBL(num2);
						hashSet.Add(num2);
					}
					if (dataById2.JFGMAJNDNND.ContainsKey(11005u))
					{
						uint num3 = dataById2.JFGMAJNDNND[11005u];
						if ((!dataById2.BFPEBBPGAEB.ContainsKey(11005u) || NJLJGIPKOMP.CONKJCPPMHM(dataById2.BFPEBBPGAEB[11005u])) && !hashSet.Contains(num3))
						{
							new FPFFMEHBCPD(MFPBHINAIMG.GHHMGPGKEBD()).PKBKGFGNFBL(num3);
							hashSet.Add(num3);
						}
					}
				}
			}
		}
		for (int i = 0; i < dataById.NJPEOJINHMN.OMLJOLDNBOE.Count; i++)
		{
			uint num4 = dataById.NJPEOJINHMN.OMLJOLDNBOE[i];
			uint bIHGBDDFFIH = dataById.NJPEOJINHMN.DNKINNAGKKE[i];
			if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(bIHGBDDFFIH))
			{
				continue;
			}
			if (num4 == LKPKEOCIFAI.LLICJMKAENC.PDKOKMDGIHH)
			{
				MBODMMLLPAP mBODMMLLPAP = Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME;
				uint num5 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				if (mBODMMLLPAP == null || num5 < mBODMMLLPAP.OLFFCCHBKAN || num5 >= mBODMMLLPAP.OLHCEDOOEKK)
				{
					continue;
				}
			}
			new FPFFMEHBCPD(MFPBHINAIMG.GHHMGPGKEBD()).PKBKGFGNFBL(num4);
		}
	}

	public LMOJJGHCNMI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
