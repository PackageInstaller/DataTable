using DG.Tweening;
using UnityEngine;

public class DIIPBMDIJFI
{
	public static void DHHIPADNIIE(Sequence ECBCNGFNLMP, float GIANBBJADPH)
	{
		ECBCNGFNLMP.AppendInterval(GIANBBJADPH);
	}

	public static void ECLKLKPBKJO(Tween GIANBBJADPH, bool OLGBDELEEPG = true, float AMLBDBIBIKM = -1f)
	{
		GIANBBJADPH.Restart(OLGBDELEEPG, AMLBDBIBIKM);
	}

	public static void FKEKGGGDHEO(Sequence ECBCNGFNLMP, TweenCallback LBMGENDDBAI)
	{
		ECBCNGFNLMP.AppendCallback(LBMGENDDBAI);
	}

	public DIIPBMDIJFI()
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

	public static Tweener IAKHIFGELJH(CanvasGroup IEELGIJIDAL, float GMOBBPEAJFL, float MKLGCENPBKL)
	{
		return IEELGIJIDAL.DOFade(GMOBBPEAJFL, MKLGCENPBKL);
	}

	public static Sequence KIPLBJAPPDH(Sequence ILNNHDBMNMF, Tween GIANBBJADPH)
	{
		return ILNNHDBMNMF.Append(GIANBBJADPH);
	}

	public static Tweener JKDOGCKKMPP(Transform PPJGFEAOAKE, float GMOBBPEAJFL, float MKLGCENPBKL)
	{
		return PPJGFEAOAKE.DOLocalMoveY(GMOBBPEAJFL, MKLGCENPBKL);
	}

	public static void PHPDHKKDMKG<T>(T GIANBBJADPH, bool NHDCPOIGPKE) where T : Tween
	{
		GIANBBJADPH.SetAutoKill(NHDCPOIGPKE);
	}

	public static Sequence EJINJNLEOFD()
	{
		return DOTween.Sequence();
	}

	public static Tweener GLEPPLGBNFI(Material IEELGIJIDAL, float GMOBBPEAJFL, string EFKLPICPEEE, float MKLGCENPBKL)
	{
		return IEELGIJIDAL.DOFloat(GMOBBPEAJFL, EFKLPICPEEE, MKLGCENPBKL);
	}
}
