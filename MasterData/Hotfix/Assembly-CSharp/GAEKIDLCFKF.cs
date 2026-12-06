using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using XLua.LuaUiBind;

public class GAEKIDLCFKF
{
	private List<IKNEDNIGBEK> DIPGNKBCAPN;

	private int LLPJAMPFIEP;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild AHGKPBMGGFG;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void FMBLLDLJCEK()
	{
		for (int i = 0; i < DIPGNKBCAPN.Count; i++)
		{
			DIPGNKBCAPN.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		LLPJAMPFIEP = 0;
	}

	public void KIPMHONDGFA(uint MAPBNAFHLBB)
	{
		FMBLLDLJCEK();
		NJJIFINPNME nJJIFINPNME = Singleton<EJNANJKMKOA>.Instance.FKPBLJHONKL(MAPBNAFHLBB);
		if (nJJIFINPNME == null)
		{
			LoggerHelper.Error($"[GuildWar]地图节点({MAPBNAFHLBB})数据为空");
			return;
		}
		if (nJJIFINPNME.MDCLOOEMMDH != null)
		{
			GIAFCCFIMCN().HMMLGNGIBMB(nJJIFINPNME.MDCLOOEMMDH);
		}
		GIAFCCFIMCN().KIPMHONDGFA(nJJIFINPNME);
	}

	public void MHEEICBDOEE()
	{
		for (int i = 0; i < DIPGNKBCAPN.Count; i++)
		{
			DIPGNKBCAPN.get_Item(i).MHEEICBDOEE();
		}
		AHGKPBMGGFG.PNIJEOPHBEE();
	}

	private IKNEDNIGBEK GIAFCCFIMCN()
	{
		IKNEDNIGBEK iKNEDNIGBEK = null;
		if (LLPJAMPFIEP < DIPGNKBCAPN.Count)
		{
			iKNEDNIGBEK = DIPGNKBCAPN.get_Item(LLPJAMPFIEP);
		}
		else
		{
			iKNEDNIGBEK = new IKNEDNIGBEK(AHGKPBMGGFG.JBJILGPFMHJ());
			DIPGNKBCAPN.Add(iKNEDNIGBEK);
		}
		iKNEDNIGBEK.GDMIBMCJGKG();
		iKNEDNIGBEK.AGHHMENBCAK(IDJOLHPECMD: true);
		LLPJAMPFIEP++;
		return iKNEDNIGBEK;
	}

	public GAEKIDLCFKF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		DIPGNKBCAPN = new List<IKNEDNIGBEK>();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AHGKPBMGGFG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_PointInfo");
	}
}
