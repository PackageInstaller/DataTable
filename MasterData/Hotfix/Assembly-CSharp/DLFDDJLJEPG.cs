using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DLFDDJLJEPG
{
	private JJAAHPHAONG BDHCLBHBKDH;

	private List<LuaBindingNew> JCOCCOEFKNB = new List<LuaBindingNew>();

	private bool HDLCPDJDIEG = true;

	private NIPGCOPNLNI FCCAIMEGIKH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private RectTransform BNMPJJOHGOG;

	private GFButton ABOCKCDHDOM;

	private LuaBindingNew OGCBABPMMJL;

	private Image FGHEOGHHEBO;

	private Button CDMHCAJBMCM;

	[CompilerGenerated]
	private void BHDBNGBKDLM(GameObject PJIBLJBPEAO)
	{
		HDLCPDJDIEG = !HDLCPDJDIEG;
		IAKGIOLEIME();
	}

	public void PKBKGFGNFBL(JJAAHPHAONG EPCMFJADIGC)
	{
		BDHCLBHBKDH = EPCMFJADIGC;
		MDPHBEDHNFI.text = MHJIIPMGNOD.DFJOIDMBNGL(EPCMFJADIGC);
		if (!HDLCPDJDIEG)
		{
			return;
		}
		List<uint> list = Singleton<MHJIIPMGNOD>.Instance.CDHPDPCALMA(EPCMFJADIGC);
		if (JCOCCOEFKNB.Count < list.Count)
		{
			for (int i = JCOCCOEFKNB.Count; i < list.Count; i++)
			{
				JCOCCOEFKNB.Add(Object.Instantiate(OGCBABPMMJL, BNMPJJOHGOG));
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			GFCBPIEBHMJ dataById = LKPKEOCIFAI.CIOGNEAICBB.GetDataById(list.get_Item(j));
			HEOKCNMKBJH dataById2 = LKPKEOCIFAI.JOADBBHMNJO.GetDataById(dataById.OEFMDGGFIAA);
			LuaBindingNew luaBindingNew = JCOCCOEFKNB.get_Item(j);
			luaBindingNew.KJKHOEOBEPE(JLDANEKNAAH: true);
			luaBindingNew.GMBACJEEACH<Text>("mText_Name").text = JPKBLHJDOAI.MEKONCAOKFG(dataById2.NALBOGJHKLA);
			luaBindingNew.GMBACJEEACH<Text>("mText_Num").text = Singleton<MHJIIPMGNOD>.Instance.JIFIKPFAHFG((KPNIDJECOML)dataById2.IHCHOJFOAAJ, FCCAIMEGIKH.EKHGADNNHCK);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		BNMPJJOHGOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AttributeList");
		ABOCKCDHDOM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Arrow");
		OGCBABPMMJL = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_Item");
		FGHEOGHHEBO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgArrow");
		CDMHCAJBMCM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Info");
	}

	public DLFDDJLJEPG(Transform IIHMKDNGOAA, NIPGCOPNLNI EPALOLCBOGK)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FCCAIMEGIKH = EPALOLCBOGK;
		OGCBABPMMJL.KJKHOEOBEPE(JLDANEKNAAH: false);
		MHCKECCEIAH.DCCGIKDBLPO(ABOCKCDHDOM).onClick = (GameObject PJIBLJBPEAO) =>
		{
			HDLCPDJDIEG = !HDLCPDJDIEG;
			IAKGIOLEIME();
		};
		MHCKECCEIAH.DCCGIKDBLPO(CDMHCAJBMCM).onClick = (GameObject PJIBLJBPEAO) =>
		{
			CMJGOCOACGH lCHDHKPOFMB = new CMJGOCOACGH
			{
				CHNCGNJPPOH = BDHCLBHBKDH,
				GLMHFKJLMDP = FCCAIMEGIKH.EKHGADNNHCK
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideChrAttributeDetailsDialog, lCHDHKPOFMB);
		};
	}

	private void IAKGIOLEIME()
	{
		FGHEOGHHEBO.transform.localRotation = Quaternion.Euler(0f, 0f, (!HDLCPDJDIEG) ? 180 : 0);
		BNMPJJOHGOG.KJKHOEOBEPE(HDLCPDJDIEG);
		if (HDLCPDJDIEG)
		{
			PKBKGFGNFBL(BDHCLBHBKDH);
			return;
		}
		foreach (LuaBindingNew item in JCOCCOEFKNB)
		{
			item.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void OLCMCEFKCLL(GameObject PJIBLJBPEAO)
	{
		CMJGOCOACGH lCHDHKPOFMB = new CMJGOCOACGH
		{
			CHNCGNJPPOH = BDHCLBHBKDH,
			GLMHFKJLMDP = FCCAIMEGIKH.EKHGADNNHCK
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideChrAttributeDetailsDialog, lCHDHKPOFMB);
	}

	public void MHEEICBDOEE()
	{
	}
}
