using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class DDBJJKCAKNC<T> : global::JKIGNGNOBFA<T> where T : IOBHBNNDEEP
{
	private Action<T> JFNACJHNNGB;

	private Action<T> JHMKMIOIBJO;

	private Action<T> LKLAGFKGPKG;

	private Action<T> NLMHLGFILCD;

	public sealed override void IABMEGMKBPA(GameObject CEJGAEIIGFI)
	{
		JHMKMIOIBJO?.Invoke(MNEODOOAINF);
	}

	public global::DDBJJKCAKNC<T> JHMPJCBCGLM(Action<T> JFNACJHNNGB)
	{
		this.JFNACJHNNGB = JFNACJHNNGB;
		return this;
	}

	public global::DDBJJKCAKNC<T> EHIECEGALBK(Action<T> LKLAGFKGPKG)
	{
		this.LKLAGFKGPKG = LKLAGFKGPKG;
		return this;
	}

	public global::DDBJJKCAKNC<T> MJEGOJKGKHH(Action<T> JHMKMIOIBJO)
	{
		this.JHMKMIOIBJO = JHMKMIOIBJO;
		return this;
	}

	public sealed override void KBCBLMDHENN(GameObject CEJGAEIIGFI)
	{
		NLMHLGFILCD?.Invoke(MNEODOOAINF);
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<T> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
	}

	public global::DDBJJKCAKNC<T> EPPKFDFJKPO(Action<T> NLMHLGFILCD)
	{
		this.NLMHLGFILCD = NLMHLGFILCD;
		return this;
	}

	public sealed override void LFOBCGNGCPB(GameObject PJIBLJBPEAO)
	{
		JFNACJHNNGB?.Invoke(MNEODOOAINF);
	}

	public sealed override void OnDrag(object NAPOICNDPCB, GameObject CEJGAEIIGFI, PointerEventData IKDKPBFGCLO)
	{
		LKLAGFKGPKG?.Invoke(MNEODOOAINF);
	}
}
