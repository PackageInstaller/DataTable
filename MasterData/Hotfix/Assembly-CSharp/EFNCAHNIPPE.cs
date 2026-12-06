using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

internal sealed class EFNCAHNIPPE<TKey>
{
	[CompilerGenerated]
	private sealed class JJPODFAEEIJ
	{
		public Action onSingleClick;

		public Action onSingleClickConfirmed;

		internal void FJBBFLHKIOE()
		{
			onSingleClick?.Invoke();
			onSingleClickConfirmed?.Invoke();
		}

		public JJPODFAEEIJ()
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
	}

	[CompilerGenerated]
	private sealed class LKGOACGDHPK
	{
		public int pendingVersion;

		public global::EFNCAHNIPPE<TKey> _003C_003E4__this;

		public TKey key;

		public Action onSingleClickConfirmed;

		public LKGOACGDHPK()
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

		internal void ACLKEIOKEGM(object _)
		{
			if (pendingVersion == _003C_003E4__this.NKINALOACLM && _003C_003E4__this.GHOMKAJPOAJ && _003C_003E4__this.IFKPJJNPDCJ.Equals(_003C_003E4__this.OHNOLLMAJNK, key) && !(Time.unscaledTime - _003C_003E4__this.BGOKBCLOMOM <= _003C_003E4__this.DBENNCODNHD()))
			{
				_003C_003E4__this.IEIOEABNKFJ?.CMDIPCEEPHO();
				_003C_003E4__this.IEIOEABNKFJ = null;
				_003C_003E4__this.GHOMKAJPOAJ = false;
				_003C_003E4__this.OHNOLLMAJNK = default;
				_003C_003E4__this.FBHIFJADMAI();
				onSingleClickConfirmed?.Invoke();
			}
		}
	}

	private readonly Func<float> DBENNCODNHD;

	private readonly IEqualityComparer<TKey> IFKPJJNPDCJ;

	private AJKNCHEJGEA IEIOEABNKFJ;

	private TKey IEJLCGOPGKG;

	private TKey OHNOLLMAJNK;

	private float BGOKBCLOMOM;

	private int NKINALOACLM;

	private bool HHBCHDBDMMD;

	private bool GHOMKAJPOAJ;

	private bool BGKMNMCEGLF(TKey JJHIEGJDPCP, Action BGCDDLKLJFM)
	{
		if (!HHBCHDBDMMD || !IFKPJJNPDCJ.Equals(IEJLCGOPGKG, JJHIEGJDPCP) || Time.unscaledTime - BGOKBCLOMOM > DBENNCODNHD())
		{
			return false;
		}
		FBHIFJADMAI();
		PCDNAJECDNE();
		BGCDDLKLJFM?.Invoke();
		return true;
	}

	public bool MLLFKOCCNKM(TKey JJHIEGJDPCP, Action BGCDDLKLJFM)
	{
		return BGKMNMCEGLF(JJHIEGJDPCP, BGCDDLKLJFM);
	}

	public void CPPGAKEPPLI(TKey JJHIEGJDPCP, Action BGLNPBLBGBG, Action PMKHILKDJKG, Action BGCDDLKLJFM)
	{
		JJPODFAEEIJ CS_0024_003C_003E8__locals4 = new JJPODFAEEIJ();
		CS_0024_003C_003E8__locals4.onSingleClick = BGLNPBLBGBG;
		CS_0024_003C_003E8__locals4.onSingleClickConfirmed = PMKHILKDJKG;
		if (!BGKMNMCEGLF(JJHIEGJDPCP, BGCDDLKLJFM))
		{
			HHBCHDBDMMD = true;
			BGOKBCLOMOM = Time.unscaledTime;
			IEJLCGOPGKG = JJHIEGJDPCP;
			DMFOJBHNGJO(JJHIEGJDPCP, () =>
			{
				CS_0024_003C_003E8__locals4.onSingleClick?.Invoke();
				CS_0024_003C_003E8__locals4.onSingleClickConfirmed?.Invoke();
			});
		}
	}

	public void GEGFIMKCJML()
	{
		PCDNAJECDNE();
		FBHIFJADMAI();
	}

	public bool BDCNGBPDAOM(out TKey JJHIEGJDPCP)
	{
		JJHIEGJDPCP = OHNOLLMAJNK;
		return GHOMKAJPOAJ;
	}

	public void PCDNAJECDNE()
	{
		NKINALOACLM++;
		GHOMKAJPOAJ = false;
		OHNOLLMAJNK = default;
		IEIOEABNKFJ?.CMDIPCEEPHO();
		IEIOEABNKFJ = null;
	}

	public EFNCAHNIPPE(Func<float> EPNKHPPBMCM, IEqualityComparer<TKey> PBOIAGONFKH = null)
	{
		DBENNCODNHD = EPNKHPPBMCM ?? throw new ArgumentNullException("getDoubleClickInterval");
		IFKPJJNPDCJ = PBOIAGONFKH ?? EqualityComparer<TKey>.Default;
	}

	private void DMFOJBHNGJO(TKey JJHIEGJDPCP, Action PMKHILKDJKG)
	{
		LKGOACGDHPK CS_0024_003C_003E8__locals19 = new LKGOACGDHPK();
		CS_0024_003C_003E8__locals19._003C_003E4__this = this;
		CS_0024_003C_003E8__locals19.key = JJHIEGJDPCP;
		CS_0024_003C_003E8__locals19.onSingleClickConfirmed = PMKHILKDJKG;
		PCDNAJECDNE();
		GHOMKAJPOAJ = true;
		OHNOLLMAJNK = CS_0024_003C_003E8__locals19.key;
		CS_0024_003C_003E8__locals19.pendingVersion = ++NKINALOACLM;
		IEIOEABNKFJ = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(0f, (object _) =>
		{
			if (CS_0024_003C_003E8__locals19.pendingVersion == CS_0024_003C_003E8__locals19._003C_003E4__this.NKINALOACLM && CS_0024_003C_003E8__locals19._003C_003E4__this.GHOMKAJPOAJ && CS_0024_003C_003E8__locals19._003C_003E4__this.IFKPJJNPDCJ.Equals(CS_0024_003C_003E8__locals19._003C_003E4__this.OHNOLLMAJNK, CS_0024_003C_003E8__locals19.key) && !(Time.unscaledTime - CS_0024_003C_003E8__locals19._003C_003E4__this.BGOKBCLOMOM <= CS_0024_003C_003E8__locals19._003C_003E4__this.DBENNCODNHD()))
			{
				CS_0024_003C_003E8__locals19._003C_003E4__this.IEIOEABNKFJ?.CMDIPCEEPHO();
				CS_0024_003C_003E8__locals19._003C_003E4__this.IEIOEABNKFJ = null;
				CS_0024_003C_003E8__locals19._003C_003E4__this.GHOMKAJPOAJ = false;
				CS_0024_003C_003E8__locals19._003C_003E4__this.OHNOLLMAJNK = default;
				CS_0024_003C_003E8__locals19._003C_003E4__this.FBHIFJADMAI();
				CS_0024_003C_003E8__locals19.onSingleClickConfirmed?.Invoke();
			}
		}, null, 0);
	}

	private void FBHIFJADMAI()
	{
		HHBCHDBDMMD = false;
		BGOKBCLOMOM = 0f;
		IEJLCGOPGKG = default;
	}
}
