using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BDNIKFGIKIE
{
	[CompilerGenerated]
	private sealed class BONNGPHCHDA
	{
		public JCNCKLAHKLE.OLHAIHPFBMN taskData;

		public BONNGPHCHDA()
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

		internal void AHJGIHDPLNG(GameObject go)
		{
			if (CPCHHGOFGPK.NADKMOPHAHO())
			{
				return;
			}
			CPCHHGOFGPK.HLOBHDPCLOL();
			Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.WorldBoss, taskData.BJHIGAPDGBP, (int code) =>
			{
				//IL_0002: Invalid comparison between Unknown and I
				//IL_000a: Invalid comparison between Unknown and F4
				if ((nint)/*Error near IL_0004: Stack underflow*/ > (nint)4)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((float)/*Error near IL_000c: Stack underflow*/ <= ((float[])/*Error near IL_000a: Stack underflow*/)[/*Error near IL_000a: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				_ = null;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			});
		}

		internal void PAFDINKFOHP(GameObject go)
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)taskData.JKBFIAPPDKF.HJKPCMBFLKK);
			}
		}
	}

	private uint LNELHJPOFHG;

	private List<MJHJCPICCOD> CANOAFMBLPC = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ACHMCPDFFNM;

	private Text ALECGJNLLNK;

	private Text EGGFMCMCMOK;

	private Button NMLEDDFACCG;

	private Button NIBLGLHHJDN;

	private ScrollListChild KOAOKFEEHHA;

	private RectTransform GMJGMENDLDL;

	private RectTransform KKMMGECEJFO;

	private RectTransform OLOGEPBAGOD;

	private RectTransform GGAIIAMAKKJ;

	private UIReplaceSkin DHJACOBPAMC;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ACHMCPDFFNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tittle");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		NIBLGLHHJDN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGoOn");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		KKMMGECEJFO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NotFinished");
		OLOGEPBAGOD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnReceive");
		GGAIIAMAKKJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnGoOn");
		DHJACOBPAMC = EBPOFLJGDIC.GMBACJEEACH<UIReplaceSkin>("mUIReplaceSkin_WorldBossSupportQuestItem");
	}

	public void MHEEICBDOEE()
	{
		foreach (MJHJCPICCOD item in CANOAFMBLPC)
		{
			item.MHEEICBDOEE();
		}
		CANOAFMBLPC.Clear();
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void PKBKGFGNFBL(JCNCKLAHKLE.OLHAIHPFBMN OMHKNCEOJCI)
	{
		BONNGPHCHDA CS_0024_003C_003E8__locals14 = new BONNGPHCHDA();
		CS_0024_003C_003E8__locals14.taskData = OMHKNCEOJCI;
		ACHMCPDFFNM.text = CS_0024_003C_003E8__locals14.taskData.JKBFIAPPDKF.LOFOELMBDBM.EFBNCCHMFCE;
		EGGFMCMCMOK.text = CS_0024_003C_003E8__locals14.taskData.JKBFIAPPDKF.BFMLOLHOLPC.EFBNCCHMFCE;
		uint num = Math.Min(CS_0024_003C_003E8__locals14.taskData.NAEJIDJEDKH, CS_0024_003C_003E8__locals14.taskData.DAGGMHBMIGC);
		ALECGJNLLNK.text = $"{num}/{CS_0024_003C_003E8__locals14.taskData.DAGGMHBMIGC}";
		for (int i = 0; i < CS_0024_003C_003E8__locals14.taskData.JKBFIAPPDKF.MJBEIBBKNIN.Count; i++)
		{
			MJHJCPICCOD mJHJCPICCOD;
			if (i >= CANOAFMBLPC.Count)
			{
				mJHJCPICCOD = new MJHJCPICCOD(KOAOKFEEHHA.GHHMGPGKEBD());
				CANOAFMBLPC.Add(mJHJCPICCOD);
			}
			else
			{
				mJHJCPICCOD = CANOAFMBLPC.get_Item(i);
			}
			mJHJCPICCOD.IGPGPFPFPKL().KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		List<KeyValuePair<uint, uint>> list = new List<KeyValuePair<uint, uint>>();
		foreach (KeyValuePair<uint, uint> item in CS_0024_003C_003E8__locals14.taskData.JKBFIAPPDKF.MJBEIBBKNIN)
		{
			list.Add(item);
		}
		list.Sort((KeyValuePair<uint, uint> a, KeyValuePair<uint, uint> b) => a.Key.CompareTo(b.Key));
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			uint key = list.get_Item(num2).Key;
			uint value = list.get_Item(num2).Value;
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(key);
			if (dataById != null)
			{
				MJHJCPICCOD mJHJCPICCOD2 = CANOAFMBLPC.get_Item(num2);
				mJHJCPICCOD2.AGBIEHDPONB(dataById, (int)value, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
				mJHJCPICCOD2.IGPGPFPFPKL().KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
		PNJFNFMIEAA pNJFNFMIEAA = CS_0024_003C_003E8__locals14.taskData.BFNMHCFDELN;
		GMJGMENDLDL.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.Received);
		OLOGEPBAGOD.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.CanReceive);
		if (pNJFNFMIEAA == PNJFNFMIEAA.CanReceive)
		{
			ButtonEventTriggerListener.GMBACJEEACH(NMLEDDFACCG).onClick = (GameObject go) =>
			{
				if (!CPCHHGOFGPK.NADKMOPHAHO())
				{
					CPCHHGOFGPK.HLOBHDPCLOL();
					Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.WorldBoss, CS_0024_003C_003E8__locals14.taskData.BJHIGAPDGBP, (int code) =>
					{
						//IL_0002: Invalid comparison between Unknown and I
						//IL_000a: Invalid comparison between Unknown and F4
						if ((nint)/*Error near IL_0004: Stack underflow*/ > (nint)4)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if ((float)/*Error near IL_000c: Stack underflow*/ <= ((float[])/*Error near IL_000a: Stack underflow*/)[/*Error near IL_000a: Stack underflow*/])
						{
							/*Error: Invalid branch target*/;
						}
						_ = null;
						_ = 8;
						/*Error: End of method reached without returning.*/;
					});
				}
			};
		}
		GGAIIAMAKKJ.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.NotComplete && CS_0024_003C_003E8__locals14.taskData.JKBFIAPPDKF.HJKPCMBFLKK != 0);
		if (CS_0024_003C_003E8__locals14.taskData.JKBFIAPPDKF.HJKPCMBFLKK != 0)
		{
			ButtonEventTriggerListener.GMBACJEEACH(NIBLGLHHJDN).onClick = (GameObject go) =>
			{
				if (!CPCHHGOFGPK.NADKMOPHAHO())
				{
					CPCHHGOFGPK.HLOBHDPCLOL();
					Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)CS_0024_003C_003E8__locals14.taskData.JKBFIAPPDKF.HJKPCMBFLKK);
				}
			};
		}
		KKMMGECEJFO.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.NotComplete && CS_0024_003C_003E8__locals14.taskData.JKBFIAPPDKF.HJKPCMBFLKK == 0);
	}

	public BDNIKFGIKIE(Transform IIHMKDNGOAA, uint BBADBPKMNDA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LNELHJPOFHG = BBADBPKMNDA;
		HFKAEGCLGKO.HODENJDBHLB(LNELHJPOFHG, DHJACOBPAMC);
	}
}
