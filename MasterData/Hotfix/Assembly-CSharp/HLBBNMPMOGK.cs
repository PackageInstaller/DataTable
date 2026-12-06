using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HLBBNMPMOGK
{
	private List<OKKDHCPBMCO> AGCGNBPHAHJ = new List<OKKDHCPBMCO>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image PIHHNALLFAB;

	private Image DEAACEKKILK;

	private LuaBindingNew NPLMICLNFOD;

	private LuaBindingNew BNFDPHDJBPI;

	private RectTransform HBOLFAFPPIG;

	private GFButton CDMHCAJBMCM;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PIHHNALLFAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeaponIcon");
		DEAACEKKILK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityColor");
		NPLMICLNFOD = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_SpecialPluguin");
		BNFDPHDJBPI = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_PluguinItem");
		HBOLFAFPPIG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PluguinParent");
		CDMHCAJBMCM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Info");
	}

	public void POHPJCMBLBN()
	{
		if (Singleton<MHJIIPMGNOD>.Instance.GOKEFAKLJPN(out var _) != null)
		{
			for (int i = 0; i < 4; i++)
			{
				AGCGNBPHAHJ.get_Item(i).POHPJCMBLBN();
			}
		}
	}

	public void MHEEICBDOEE()
	{
	}

	public void LKOLLIOIEBI()
	{
		if (Singleton<MHJIIPMGNOD>.Instance.GOKEFAKLJPN(out var _) != null)
		{
			for (int i = 0; i < 4; i++)
			{
				AGCGNBPHAHJ.get_Item(i).LKOLLIOIEBI();
			}
		}
	}

	public void IPPHGLHMOEI()
	{
		NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.GOKEFAKLJPN(out var _);
		if (nJEDNGHNLKB != null)
		{
			PIHHNALLFAB.sprite = APCFNMEIDEM.LHBOAKNAHIG(MHJIIPMGNOD.POGBFONKPDI(nJEDNGHNLKB.LPPNHNIELOA));
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(nJEDNGHNLKB.LPPNHNIELOA, ignoreEmpty: true);
			if (dataById != null)
			{
				DEAACEKKILK.color = APCFNMEIDEM.DIEPFFBDJAJ(dataById.LLHOLOLDGHL);
			}
			for (int i = 0; i < 4; i++)
			{
				uint pNNMKIICJPD = MHJIIPMGNOD.BOCFAOLPCHD(nJEDNGHNLKB, i);
				AGCGNBPHAHJ.get_Item(i).PKBKGFGNFBL(pNNMKIICJPD, i);
			}
		}
	}

	public HLBBNMPMOGK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		AGCGNBPHAHJ.Add(new OKKDHCPBMCO(NPLMICLNFOD.transform));
		BNFDPHDJBPI.KJKHOEOBEPE(JLDANEKNAAH: false);
		for (int i = 0; i < 3; i++)
		{
			Transform transform = Object.Instantiate(BNFDPHDJBPI, HBOLFAFPPIG).transform;
			transform.KJKHOEOBEPE(JLDANEKNAAH: true);
			AGCGNBPHAHJ.Add(new OKKDHCPBMCO(transform));
		}
		MHCKECCEIAH.DCCGIKDBLPO(CDMHCAJBMCM).onClick = (GameObject PJIBLJBPEAO) =>
		{
			NJEDNGHNLKB iCEEOKIEEPA = Singleton<MHJIIPMGNOD>.Instance.GOKEFAKLJPN(out var _);
			ANKHKMGHHOB.HPLJKFPDDLE(new ANKHKMGHHOB.HAMFMEHIKFN
			{
				NGIAFEBEBLH = IIOABMACGMK.transform,
				ICEEOKIEEPA = iCEEOKIEEPA,
				FNABKCDNAAD = 0,
				BLPHELPGJIA = HJIDLMLOJGF.Weapon
			});
		};
	}

	[CompilerGenerated]
	private void BDBJPOHAMNL(GameObject PJIBLJBPEAO)
	{
		NJEDNGHNLKB iCEEOKIEEPA = Singleton<MHJIIPMGNOD>.Instance.GOKEFAKLJPN(out var _);
		ANKHKMGHHOB.HPLJKFPDDLE(new ANKHKMGHHOB.HAMFMEHIKFN
		{
			NGIAFEBEBLH = IIOABMACGMK.transform,
			ICEEOKIEEPA = iCEEOKIEEPA,
			FNABKCDNAAD = 0,
			BLPHELPGJIA = HJIDLMLOJGF.Weapon
		});
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
