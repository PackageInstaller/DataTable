using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LOPEGPKMKFA
{
	private static readonly int KEMBPPCEIDP = Animator.StringToHash("BarTIp");

	private bool HHIKKLGNMIG;

	private bool GJDICCNODBC;

	private bool HMJAPIGGAIP;

	private bool PGGJEFAINDD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text EEJLNMGHIBD;

	private Text FOJJNCCHCBN;

	private Text AEAEMNGPIFA;

	private RectTransform HAHPPBEFNPB;

	private RectTransform POHABGGPDHF;

	private RectTransform DFOHAOMJPJG;

	private Slider CIGGFMFNPDC;

	private Text AMFPGGLMNAH;

	private Animator EOBHELMIIEL;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EEJLNMGHIBD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Round");
		FOJJNCCHCBN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LeftNum");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		HAHPPBEFNPB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LeftRound");
		POHABGGPDHF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TimeCD");
		DFOHAOMJPJG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Progress");
		CIGGFMFNPDC = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_Progress");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
	}

	private void LHJOGKCFBBF()
	{
		HAHPPBEFNPB?.KJKHOEOBEPE(HHIKKLGNMIG || GJDICCNODBC);
		POHABGGPDHF?.KJKHOEOBEPE(HMJAPIGGAIP);
		DFOHAOMJPJG?.KJKHOEOBEPE(PGGJEFAINDD);
		AGHHMENBCAK(HHIKKLGNMIG || GJDICCNODBC || HMJAPIGGAIP || PGGJEFAINDD);
	}

	private void ALILBCKNEIJ()
	{
		HHIKKLGNMIG = false;
		GJDICCNODBC = false;
		HMJAPIGGAIP = false;
		PGGJEFAINDD = false;
		JBBCKMMAGCP(IDJOLHPECMD: false);
		LHJOGKCFBBF();
	}

	public void MGFJHNBEONN()
	{
		HMJAPIGGAIP = false;
		LHJOGKCFBBF();
	}

	public void JHFEEBBFFAK(float GOOLHNKABCB)
	{
		HMJAPIGGAIP = true;
		if (AEAEMNGPIFA != null)
		{
			int num = Mathf.CeilToInt(Mathf.Max(0f, GOOLHNKABCB));
			AEAEMNGPIFA.text = TimeSpan.FromSeconds(num).ToString("mm\\:ss");
		}
		LHJOGKCFBBF();
	}

	public void JONMCMPPKML(float NMGFDCHBKHL, string BFMLOLHOLPC, bool HOCFLLMOHIJ)
	{
		PGGJEFAINDD = true;
		if (CIGGFMFNPDC != null)
		{
			CIGGFMFNPDC.normalizedValue = Mathf.Clamp01(NMGFDCHBKHL / 100f);
		}
		if (AMFPGGLMNAH != null)
		{
			AMFPGGLMNAH.text = BFMLOLHOLPC;
		}
		LHJOGKCFBBF();
		JBBCKMMAGCP(HOCFLLMOHIJ);
	}

	public void MHEEICBDOEE()
	{
		ALILBCKNEIJ();
	}

	public void IGKMIJPMEIA(string EFAOABPGIJN)
	{
		HHIKKLGNMIG = !string.IsNullOrEmpty(EFAOABPGIJN);
		if (EEJLNMGHIBD != null)
		{
			EEJLNMGHIBD.text = EFAOABPGIJN ?? string.Empty;
			EEJLNMGHIBD.gameObject.SetActive(HHIKKLGNMIG);
		}
		LHJOGKCFBBF();
	}

	public void JEOHCNPFOCF(string EFAOABPGIJN)
	{
		GJDICCNODBC = !string.IsNullOrEmpty(EFAOABPGIJN);
		if (FOJJNCCHCBN != null)
		{
			FOJJNCCHCBN.text = EFAOABPGIJN ?? string.Empty;
			FOJJNCCHCBN.gameObject.SetActive(GJDICCNODBC);
		}
		LHJOGKCFBBF();
	}

	private void JBBCKMMAGCP(bool IDJOLHPECMD)
	{
		if (EOBHELMIIEL != null)
		{
			EOBHELMIIEL.SetBool(KEMBPPCEIDP, IDJOLHPECMD);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void KIJFAGKJHCG()
	{
		PGGJEFAINDD = false;
		JBBCKMMAGCP(IDJOLHPECMD: false);
		LHJOGKCFBBF();
	}

	public LOPEGPKMKFA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ALILBCKNEIJ();
	}
}
