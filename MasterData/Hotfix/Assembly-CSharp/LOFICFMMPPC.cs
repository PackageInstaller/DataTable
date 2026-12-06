using System.Runtime.CompilerServices;
using CommonFrameWork;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LOFICFMMPPC
{
	private uint FGPLKPDODEB;

	private int CGIFCCOPKJM;

	private bool DNJKHODJANO;

	private Transform JKGCGJEILDL;

	private LuaBindingNew GBHFPGOGBNO;

	private GFButton OOCJHDHMJIJ;

	private Image OKCLNDOCLFE;

	private Text DOOGBHIGMEB;

	private Text DMEECHBCLID;

	private Transform GCJOJEAFELM;

	public void CBHNBBGNINH(int MBJFDNPFFDM)
	{
		if (!DMEECHBCLID)
		{
			DMEECHBCLID = GBHFPGOGBNO.GMBACJEEACH<Text>("mText_Progress");
		}
		DMEECHBCLID.IADCEMBKBHK($"<color=#ebb72c>{math.min(MBJFDNPFFDM, CGIFCCOPKJM)}</color>/{CGIFCCOPKJM}");
	}

	public void MHCBHMHCEJC(string LOFOELMBDBM)
	{
		if (!DOOGBHIGMEB)
		{
			DOOGBHIGMEB = GBHFPGOGBNO.GMBACJEEACH<Text>("mText_Name");
		}
		DOOGBHIGMEB.IADCEMBKBHK(LOFOELMBDBM);
	}

	public uint CIILIDMFNII()
	{
		return FGPLKPDODEB;
	}

	public void MKHOMKGKKHK(bool IDJOLHPECMD)
	{
		if (!GCJOJEAFELM)
		{
			GCJOJEAFELM = GBHFPGOGBNO.GMBACJEEACH<RectTransform>("mTrans_New");
		}
		GCJOJEAFELM.KJKHOEOBEPE(!DNJKHODJANO & IDJOLHPECMD);
	}

	public LOFICFMMPPC(Transform IIHMKDNGOAA, bool ECPOKAPOICN)
	{
		JKGCGJEILDL = IIHMKDNGOAA;
		DNJKHODJANO = ECPOKAPOICN;
		GBHFPGOGBNO = JKGCGJEILDL.GetComponent<LuaBindingNew>();
		OOCJHDHMJIJ = GBHFPGOGBNO.GMBACJEEACH<GFButton>("mBtn_Root");
		ButtonEventTriggerListener.GMBACJEEACH(OOCJHDHMJIJ).onClick = (GameObject BPHHALPPCME) =>
		{
			if (FGPLKPDODEB != 0)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarIntelligencePanel, new OMAFAAFFECO.DECMGHKCKML
				{
					NIGNAOPNOIE = FGPLKPDODEB,
					HHDHJNNDNHM = DNJKHODJANO
				});
			}
		};
	}

	public void HACMGHNIMIE(string HJANMMINPGN)
	{
		if (!OKCLNDOCLFE)
		{
			OKCLNDOCLFE = GBHFPGOGBNO.GMBACJEEACH<Image>("mImg_Pic");
		}
		OKCLNDOCLFE.NOKAKOLECDM(APCFNMEIDEM.GNJPECGNGKP(HJANMMINPGN));
	}

	public void IMNHKABDJKH(uint DONIJOKCEHD)
	{
		FGPLKPDODEB = DONIJOKCEHD;
		KHKDNOGNMIH();
	}

	[CompilerGenerated]
	private void CHEHOIPIOAB(GameObject BPHHALPPCME)
	{
		if (FGPLKPDODEB != 0)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarIntelligencePanel, new OMAFAAFFECO.DECMGHKCKML
			{
				NIGNAOPNOIE = FGPLKPDODEB,
				HHDHJNNDNHM = DNJKHODJANO
			});
		}
	}

	public virtual void MHEEICBDOEE()
	{
		if ((bool)JKGCGJEILDL)
		{
			Object.Destroy(JKGCGJEILDL.gameObject);
		}
	}

	private void KHKDNOGNMIH()
	{
		CGIFCCOPKJM = Singleton<DJPFBGFCPHG>.Instance.CFFLEJOFACF(FGPLKPDODEB);
	}
}
