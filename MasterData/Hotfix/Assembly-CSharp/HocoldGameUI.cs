using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using TarodevController;
using UnityEngine;
using UnityEngine.UI;

public class HocoldGameUI : MonoBehaviour
{
	public Image mImgHot;

	public Image mImgFreeze;

	private HocoldPlayerController FOKCCMBPPMC;

	private bool GEFAPAACCBH;

	private bool ANNBHBHHJCP;

	private void OBOMHECNNND()
	{
		if (FOKCCMBPPMC.enchant_Value < 0f && mImgHot.color.a != 0f && !ANNBHBHHJCP)
		{
			mImgHot.DOFade(0f, 0.5f);
			ANNBHBHHJCP = true;
		}
		if (FOKCCMBPPMC.enchant_Value < (float)(-FOKCCMBPPMC.enchant_screen_effect_value))
		{
			MMJCJHGDHGJ.DGGKOILCEBJ(mImgFreeze, ((float)(-FOKCCMBPPMC.enchant_screen_effect_value) - FOKCCMBPPMC.enchant_Value) * 0.033f);
			GEFAPAACCBH = false;
		}
	}

	public HocoldGameUI()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void KBCMHCNIDKD()
	{
		if (FOKCCMBPPMC.enchant_Value > 0f && mImgFreeze.color.a != 0f && !GEFAPAACCBH)
		{
			mImgFreeze.DOFade(0f, 0.5f);
			GEFAPAACCBH = true;
		}
		if (FOKCCMBPPMC.enchant_Value > (float)FOKCCMBPPMC.enchant_screen_effect_value)
		{
			MMJCJHGDHGJ.DGGKOILCEBJ(mImgHot, (FOKCCMBPPMC.enchant_Value - (float)FOKCCMBPPMC.enchant_screen_effect_value) * 0.025f);
			ANNBHBHHJCP = false;
		}
	}

	private void Start()
	{
		FOKCCMBPPMC = MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player;
		mImgHot.raycastTarget = false;
		mImgFreeze.raycastTarget = false;
		Singleton<MessageSystemEx>.Instance.AddListener(GMFEMMMMMKG.hocoldQuickFade, FMBECOGEAMO);
	}

	protected void Update()
	{
		if (FOKCCMBPPMC != null)
		{
			OBOMHECNNND();
			KBCMHCNIDKD();
		}
	}

	private void OnDestroy()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(GMFEMMMMMKG.hocoldQuickFade, FMBECOGEAMO);
	}

	public void FMBECOGEAMO(DNJBEJGCEKM GGJHPICOAOI)
	{
		if (mImgFreeze.color.a != 0f)
		{
			mImgFreeze.DOFade(0f, 0.5f);
		}
		if (mImgHot.color.a != 0f)
		{
			mImgHot.DOFade(0f, 0.5f);
		}
		ANNBHBHHJCP = false;
		GEFAPAACCBH = false;
	}
}
