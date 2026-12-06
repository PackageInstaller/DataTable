using UnityEngine;
using XLua.LuaUiBind;

public static class OOJHJOOEOGN
{
	public static bool DNGPJHHNOCE(HIHIFAFGBPG OEDJAIAEONJ, out int MFKPKHGPOCK)
	{
		MFKPKHGPOCK = -1;
		if (!OEDJAIAEONJ.AFFJPPPMDLD || HLJCNGGINLH(OEDJAIAEONJ))
		{
			return false;
		}
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(OEDJAIAEONJ.KOKKEMABOMA);
		KNAOGKHFFAI dataById = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(OEDJAIAEONJ.KOKKEMABOMA, ignoreEmpty: true);
		if (oIJFLKHENML == null || dataById == null || HNDMAGKNFAL(OEDJAIAEONJ) || NEOOFCJACGA(OEDJAIAEONJ))
		{
			return false;
		}
		MFKPKHGPOCK = (int)(dataById.PAPJDGEPNMB - 1);
		return MFKPKHGPOCK >= 0;
	}

	public static bool HDJCHJMLFLD(HIHIFAFGBPG OEDJAIAEONJ)
	{
		if (OEDJAIAEONJ.AFFJPPPMDLD)
		{
			return HDJCHJMLFLD(OEDJAIAEONJ.KOKKEMABOMA);
		}
		return false;
	}

	private static void LHGOPEIKGKB(RectTransform AJCPPGBMDJO)
	{
		if (!(AJCPPGBMDJO == null))
		{
			AJCPPGBMDJO.anchorMin = Vector2.zero;
			AJCPPGBMDJO.anchorMax = Vector2.one;
			AJCPPGBMDJO.offsetMin = Vector2.zero;
			AJCPPGBMDJO.offsetMax = Vector2.zero;
			AJCPPGBMDJO.pivot = new Vector2(0.5f, 0.5f);
		}
	}

	public static bool HLJCNGGINLH(HIHIFAFGBPG OEDJAIAEONJ)
	{
		if (OEDJAIAEONJ.AFFJPPPMDLD)
		{
			return HLJCNGGINLH(OEDJAIAEONJ.KOKKEMABOMA);
		}
		return false;
	}

	public static bool HDJCHJMLFLD(uint KOKKEMABOMA)
	{
		if (KOKKEMABOMA == 0)
		{
			return false;
		}
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA);
		if (oIJFLKHENML != null)
		{
			return oIJFLKHENML.PAPJDGEPNMB == 341;
		}
		return false;
	}

	public static bool JKICELBNAPJ(HIHIFAFGBPG OEDJAIAEONJ)
	{
		return KOKBDCEHJKG.JKICELBNAPJ(OEDJAIAEONJ);
	}

	public static bool HNDMAGKNFAL(HIHIFAFGBPG OEDJAIAEONJ)
	{
		return HPDLAPLJAAE.HNDMAGKNFAL(OEDJAIAEONJ);
	}

	public static bool HLJCNGGINLH(uint KOKKEMABOMA)
	{
		if (KOKKEMABOMA == 0)
		{
			return false;
		}
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA);
		if (oIJFLKHENML != null)
		{
			if (oIJFLKHENML.PAPJDGEPNMB != 337 && oIJFLKHENML.PAPJDGEPNMB != 20)
			{
				return oIJFLKHENML.PAPJDGEPNMB == 323;
			}
			return true;
		}
		return false;
	}

	public static bool HNDMAGKNFAL(uint KOKKEMABOMA)
	{
		return HPDLAPLJAAE.HNDMAGKNFAL(KOKKEMABOMA);
	}

	public static bool JKICELBNAPJ(uint KOKKEMABOMA)
	{
		return KOKBDCEHJKG.JKICELBNAPJ(KOKKEMABOMA);
	}

	public static bool NEOOFCJACGA(HIHIFAFGBPG OEDJAIAEONJ)
	{
		return AKDFOIBPNNM.NEOOFCJACGA(OEDJAIAEONJ);
	}

	public static bool NEOOFCJACGA(uint KOKKEMABOMA)
	{
		return AKDFOIBPNNM.NEOOFCJACGA(KOKKEMABOMA);
	}

	public static void DEJGIFDFBOM(Transform ELMCKILOBPF, bool IDJOLHPECMD, bool JIKPIJPINNL, bool OKOFJJMGFKA = false, bool PBKIFHNHAEO = false)
	{
		Transform transform = (ELMCKILOBPF.name.Equals("Trans_SelTip") ? ELMCKILOBPF : ELMCKILOBPF.Find("Trans_SelTip"));
		if (transform == null)
		{
			return;
		}
		transform.SetAsLastSibling();
		LuaBindingNew componentInChildren = transform.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		if (componentInChildren == null)
		{
			return;
		}
		transform.KJKHOEOBEPE(IDJOLHPECMD);
		RectTransform rectTransform = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_ESSelTipBlack");
		TextImgColorList textImgColorList = componentInChildren.GMBACJEEACH<TextImgColorList>("mTextImgColorList_ESSelTipMask");
		RectTransform rectTransform2 = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_ESSelTargetMask");
		LHGOPEIKGKB(rectTransform);
		LHGOPEIKGKB(textImgColorList.AJCPPGBMDJO());
		LHGOPEIKGKB(rectTransform2);
		rectTransform2.KJKHOEOBEPE((IDJOLHPECMD & PBKIFHNHAEO) && !OKOFJJMGFKA);
		if (OKOFJJMGFKA)
		{
			rectTransform.KJKHOEOBEPE(JLDANEKNAAH: true);
			textImgColorList.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		rectTransform.KJKHOEOBEPE(JLDANEKNAAH: false);
		textImgColorList.KJKHOEOBEPE(IDJOLHPECMD && !PBKIFHNHAEO);
		if (textImgColorList != null)
		{
			textImgColorList.JPMGGLICMPB((!JIKPIJPINNL) ? 1 : 0);
		}
	}
}
