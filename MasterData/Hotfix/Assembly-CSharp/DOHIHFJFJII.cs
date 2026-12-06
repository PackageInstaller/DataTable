using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DOHIHFJFJII
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text EPCMBLPKIEN;

	private Text ALECGJNLLNK;

	private RectTransform BLBMEPGKAHH;

	private SmoothMask JIOGBBNINNP;

	private RectTransform PFDGNLCEPMH;

	private Text JLANDIPLNBF;

	private Image OENJCOCDECI;

	public void MHEEICBDOEE()
	{
	}

	public void KJLHFCDEGEL(KGJMLFKNLBC IEELGIJIDAL, uint KJCIKGFCDEP)
	{
		JLANDIPLNBF.text = IEELGIJIDAL.OFNJMPMDKOG.EFBNCCHMFCE;
		OENJCOCDECI.sprite = APCFNMEIDEM.MACCCIEPAOO(IEELGIJIDAL.NOPHJEJDMOC);
		var (num, num2) = Singleton<LMAIIFAKIDH>.Instance.NMNDJGNEFKB(IEELGIJIDAL);
		if (num >= num2)
		{
			PFDGNLCEPMH.KJKHOEOBEPE(JLDANEKNAAH: true);
			BLBMEPGKAHH.KJKHOEOBEPE(JLDANEKNAAH: true);
			ALECGJNLLNK.text = $"<color=#d67849>{num2}</color>/{num2}";
			JIOGBBNINNP.FillAmount = 1f;
			EPCMBLPKIEN.text = num2.ToString();
			if (IEELGIJIDAL.KBHJLPGODFN == 935)
			{
				MCBADPAOMJF dataById = LKPKEOCIFAI.JGKBGEIEEOH.GetDataById(KJCIKGFCDEP);
				int count = LKPKEOCIFAI.OGOKGGEBEPM.GetDataById(dataById.LNOPKIOKCKE).BJHIGAPDGBP.Count;
				float f = (float)num2 / (float)count * 100f;
				EPCMBLPKIEN.text = $"{Mathf.RoundToInt(f)}%";
			}
		}
		else
		{
			PFDGNLCEPMH.KJKHOEOBEPE(JLDANEKNAAH: false);
			BLBMEPGKAHH.KJKHOEOBEPE(JLDANEKNAAH: true);
			ALECGJNLLNK.text = $"<color=#d67849>{num}</color>/{num2}";
			JIOGBBNINNP.FillAmount = (float)num / (float)num2;
			EPCMBLPKIEN.text = num2.ToString();
			if (IEELGIJIDAL.KBHJLPGODFN == 935)
			{
				MCBADPAOMJF dataById2 = LKPKEOCIFAI.JGKBGEIEEOH.GetDataById(KJCIKGFCDEP);
				int count2 = LKPKEOCIFAI.OGOKGGEBEPM.GetDataById(dataById2.LNOPKIOKCKE).BJHIGAPDGBP.Count;
				float f2 = (float)num2 / (float)count2 * 100f;
				EPCMBLPKIEN.text = $"{Mathf.RoundToInt(f2)}%";
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EPCMBLPKIEN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Attribute");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		BLBMEPGKAHH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBarInfo");
		JIOGBBNINNP = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpBar");
		PFDGNLCEPMH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mImg_Complete");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		OENJCOCDECI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_GrpIcon");
	}

	public void JDODBAOFDOD(bool EFDIEAOEGJM)
	{
		BLBMEPGKAHH.KJKHOEOBEPE(EFDIEAOEGJM);
		PFDGNLCEPMH.KJKHOEOBEPE(EFDIEAOEGJM);
	}

	public DOHIHFJFJII(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(KGJMLFKNLBC IEELGIJIDAL)
	{
		EPCMBLPKIEN.text = IEELGIJIDAL.BGDCICJCDAN.EFBNCCHMFCE;
		var (num, num2) = Singleton<LMAIIFAKIDH>.Instance.NMNDJGNEFKB(IEELGIJIDAL);
		if (num >= num2)
		{
			PFDGNLCEPMH.KJKHOEOBEPE(JLDANEKNAAH: true);
			BLBMEPGKAHH.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		PFDGNLCEPMH.KJKHOEOBEPE(JLDANEKNAAH: false);
		BLBMEPGKAHH.KJKHOEOBEPE(JLDANEKNAAH: true);
		ALECGJNLLNK.text = $"{num}/{num2}";
		JIOGBBNINNP.FillAmount = (float)num / (float)num2;
	}
}
