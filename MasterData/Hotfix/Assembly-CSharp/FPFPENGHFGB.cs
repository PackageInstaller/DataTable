using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FPFPENGHFGB
{
	private bool HDLCPDJDIEG;

	private uint NHOBEEFEAHG;

	private NDNLLENIPOA FCCAIMEGIKH;

	private List<LuaBindingNew> LIPBJCMAGPI = new List<LuaBindingNew>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text EPCMBLPKIEN;

	private Text ALECGJNLLNK;

	private Image GCLAMIDCKEG;

	private GFButton DCKKOFFKOJA;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform NGHJDJCNPPC;

	private RectTransform OEJJFBBMOGN;

	private Text PIBJCJNBECP;

	private Text KIOEOPHNODE;

	public FPFPENGHFGB(Transform IIHMKDNGOAA, NDNLLENIPOA FILLKDKDDBE)
	{
		FCCAIMEGIKH = FILLKDKDDBE;
		CABFAEFNFJI(IIHMKDNGOAA);
		FAALMOIFKAC.childItem.KJKHOEOBEPE(JLDANEKNAAH: false);
		MHCKECCEIAH.DCCGIKDBLPO(DCKKOFFKOJA).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (!HDLCPDJDIEG)
			{
				FCCAIMEGIKH.FKCGCKJGBMC(this);
			}
			HDLCPDJDIEG = !HDLCPDJDIEG;
			DGABLIKEJAH();
		};
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(uint HLIKBOIBKHC)
	{
		HDLCPDJDIEG = false;
		NHOBEEFEAHG = HLIKBOIBKHC;
		DGABLIKEJAH();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EPCMBLPKIEN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Attribute");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DCKKOFFKOJA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_AttributeNum");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		NGHJDJCNPPC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BaseFrom");
		OEJJFBBMOGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgSel");
		PIBJCJNBECP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AttributeName");
		KIOEOPHNODE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BaseDes");
	}

	public void GFLBMHNJPDB(bool FMDHHEJLPML)
	{
		HDLCPDJDIEG = FMDHHEJLPML;
		DGABLIKEJAH();
	}

	public void JHFHFFNMOAE()
	{
		if (HDLCPDJDIEG)
		{
			HDLCPDJDIEG = false;
			DGABLIKEJAH();
		}
	}

	private void DGABLIKEJAH()
	{
		MHJIIPMGNOD.DJLFDDEIIHA(LKPKEOCIFAI.CIOGNEAICBB.GetDataById(NHOBEEFEAHG), FCCAIMEGIKH.GLMHFKJLMDP, out var LOFOELMBDBM, out var IGKBHMDFKCK);
		EPCMBLPKIEN.text = LOFOELMBDBM;
		ALECGJNLLNK.text = IGKBHMDFKCK;
		foreach (LuaBindingNew item in LIPBJCMAGPI)
		{
			item.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		NGHJDJCNPPC.KJKHOEOBEPE(HDLCPDJDIEG);
		OEJJFBBMOGN.KJKHOEOBEPE(HDLCPDJDIEG);
		if (!HDLCPDJDIEG)
		{
			return;
		}
		List<uint> list = new List<uint>();
		list.Add(NHOBEEFEAHG);
		List<uint> collection = Singleton<MHJIIPMGNOD>.Instance.JLFEIPAJGDB(NHOBEEFEAHG);
		list.AddRange(collection);
		for (int i = 0; i < list.Count; i++)
		{
			GFCBPIEBHMJ dataById = LKPKEOCIFAI.CIOGNEAICBB.GetDataById(list.get_Item(i));
			if (LIPBJCMAGPI.Count <= i)
			{
				LIPBJCMAGPI.Add(FAALMOIFKAC.GHHMGPGKEBD().GetComponent<LuaBindingNew>());
			}
			LuaBindingNew luaBindingNew = LIPBJCMAGPI.get_Item(i);
			luaBindingNew.KJKHOEOBEPE(JLDANEKNAAH: true);
			luaBindingNew.GMBACJEEACH<RectTransform>("mTrans_Title").KJKHOEOBEPE(FCCAIMEGIKH.JEPCLIDMLEA);
			MHJIIPMGNOD.DJLFDDEIIHA(dataById, FCCAIMEGIKH.GLMHFKJLMDP, out var LOFOELMBDBM2, out var IGKBHMDFKCK2);
			luaBindingNew.GMBACJEEACH<Text>("mText_Name").text = LOFOELMBDBM2 + " : " + IGKBHMDFKCK2;
			if (dataById.OEFMDGGFIAA != 0)
			{
				HEOKCNMKBJH dataById2 = LKPKEOCIFAI.JOADBBHMNJO.GetDataById(dataById.OEFMDGGFIAA);
				luaBindingNew.GMBACJEEACH<Text>("mText_Des").text = JPKBLHJDOAI.MEKONCAOKFG(dataById2.CKDEHPPKOEB);
				continue;
			}
			if (dataById.IHCHOJFOAAJ == 202)
			{
				luaBindingNew.GMBACJEEACH<Text>("mText_Des").text = HOMJKCMHFCE.OEFJKLGKDEC(2015011);
			}
			if (dataById.IHCHOJFOAAJ == 203)
			{
				luaBindingNew.GMBACJEEACH<Text>("mText_Des").text = HOMJKCMHFCE.OEFJKLGKDEC(2015012);
			}
		}
	}

	[CompilerGenerated]
	private void BHDBNGBKDLM(GameObject PJIBLJBPEAO)
	{
		if (!HDLCPDJDIEG)
		{
			FCCAIMEGIKH.FKCGCKJGBMC(this);
		}
		HDLCPDJDIEG = !HDLCPDJDIEG;
		DGABLIKEJAH();
	}
}
