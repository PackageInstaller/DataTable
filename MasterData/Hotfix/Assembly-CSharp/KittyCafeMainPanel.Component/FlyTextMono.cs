using Activities.ActivityKittyCafe;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

namespace KittyCafeMainPanel.Component;

public class FlyTextMono : MonoBehaviour
{
	public enum BNJOFJIHMDN
	{
		FadeIn = 1,
		Hold,
		FadeOut,
		End,
		InPool
	}

	public Vector3 screenOffset;

	private Text BBLLPDPGICL;

	private LuaBindingNew NFOHEPHCHGM;

	private Animator JODIKCJCEIP;

	private HCEFOGCKHAN FNEFNOJOCJK;

	private BNJOFJIHMDN OHLNCBMBFHH = BNJOFJIHMDN.End;

	private float PHFKJNPCCLM;

	private RectTransform JHEBGGACNIK;

	private RectTransform FGEEBCJFJGA;

	private ActivityKittyCafeModel GGADCJEKGEP;

	private Vector3 JBMLGDMNKAH;

	public void OKLKJLAPMGP()
	{
		if (OHLNCBMBFHH == BNJOFJIHMDN.InPool)
		{
			return;
		}
		FADKNEGGNHE();
		switch (OHLNCBMBFHH)
		{
		case BNJOFJIHMDN.FadeIn:
			if (Time.time - PHFKJNPCCLM > 1.1f)
			{
				OHLNCBMBFHH = BNJOFJIHMDN.Hold;
				PHFKJNPCCLM = Time.time;
			}
			break;
		case BNJOFJIHMDN.Hold:
			if (Time.time - PHFKJNPCCLM > 0.5f)
			{
				OHLNCBMBFHH = BNJOFJIHMDN.FadeOut;
				JFDGPGHLCKL();
				PHFKJNPCCLM = Time.time;
			}
			break;
		case BNJOFJIHMDN.FadeOut:
			if (Time.time - PHFKJNPCCLM > 1.1f)
			{
				OHLNCBMBFHH = BNJOFJIHMDN.End;
			}
			break;
		case BNJOFJIHMDN.End:
			MGBABOEPEIH();
			break;
		}
	}

	public void JFDGPGHLCKL()
	{
		JODIKCJCEIP.Play("FadeOut", 0, 0f);
	}

	public void MEGBENKDIPG(string MKFDCACOKJK)
	{
		BBLLPDPGICL.text = MKFDCACOKJK;
	}

	public void EKPALGJNNIE(ActivityKittyCafeModel FPGEFLMBLHH)
	{
		OHLNCBMBFHH = BNJOFJIHMDN.FadeIn;
		GGADCJEKGEP = FPGEFLMBLHH;
		JBMLGDMNKAH = GGADCJEKGEP.JOAJJJMMHIC();
		PHFKJNPCCLM = Time.time;
		JODIKCJCEIP.Play("FadeIn", 0, 0f);
	}

	private void FADKNEGGNHE()
	{
		if (OHLNCBMBFHH != BNJOFJIHMDN.InPool && !(GGADCJEKGEP == null))
		{
			HNPDKPBBNJF.FEKOJFEJNMA(Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, JBMLGDMNKAH, transform.parent.transform as RectTransform, FGEEBCJFJGA, Camera.main);
		}
	}

	public void FKBEHNIDJED()
	{
		//IL_0003: Invalid comparison between Unknown and F8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0005: Stack underflow*/ <= ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public void LPGHBBNLIFA(HCEFOGCKHAN BCLHOEEIHEF, RectTransform IEIDAHJPPJI)
	{
		FNEFNOJOCJK = BCLHOEEIHEF;
		JHEBGGACNIK = IEIDAHJPPJI;
		NFOHEPHCHGM = GetComponent<LuaBindingNew>();
		BBLLPDPGICL = NFOHEPHCHGM.GMBACJEEACH<Text>("mText_Num");
		JODIKCJCEIP = GetComponent<Animator>();
		FGEEBCJFJGA = GetComponent<RectTransform>();
	}

	private void MGBABOEPEIH()
	{
		OHLNCBMBFHH = BNJOFJIHMDN.InPool;
		GGADCJEKGEP = null;
		FNEFNOJOCJK.MGBABOEPEIH(this);
	}
}
