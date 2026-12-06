using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ODMHMOHOIGE
{
	[CompilerGenerated]
	private sealed class GKMJCDJADKK
	{
		public ODMHMOHOIGE _003C_003E4__this;

		public bool hide;

		internal void AFOGGOBLEAO()
		{
			if (hide)
			{
				AGAKLCLLJEN.FPNPPHIPMGF(_003C_003E4__this.MMCICOFCDMP, ECACABAAFDJ: true);
				AGAKLCLLJEN.FPNPPHIPMGF(_003C_003E4__this.CABDCOGIIEI, ECACABAAFDJ: false);
			}
		}

		public GKMJCDJADKK()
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

		internal void EGOKNALMLDC(float x)
		{
			_003C_003E4__this.OFHBANCKCFI.fillAmount = x;
		}

		internal float FFOHLDNHOJC()
		{
			return _003C_003E4__this.OFHBANCKCFI.fillAmount;
		}
	}

	[CompilerGenerated]
	private sealed class CMMCFBJJGBE
	{
		public ODMHMOHOIGE _003C_003E4__this;

		public float fillProgressTime;

		public float lvUpFront;

		public float delayShowTime;

		public float lvUpTime;

		public Action<object> _003C_003E9__3;

		public Action<object> _003C_003E9__1;

		public Action<object> _003C_003E9__5;

		public Action<object> _003C_003E9__6;

		internal void ONHGCNACDIA(object obj1)
		{
			_003C_003E4__this.IIELBLPBLKC.SetTrigger("LvUp");
			_003C_003E4__this.EJKENGLNHEE(1f, fillProgressTime);
			_003C_003E4__this.DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(lvUpFront, (object obj2) =>
			{
				_003C_003E4__this.DAJCDMAMFBD = null;
				string iHIJNGMLPPK = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2003019), _003C_003E4__this.BEGHAGIAIFO.level);
				AGAKLCLLJEN.MEGBENKDIPG(_003C_003E4__this.GAPBBEOBNKF, iHIJNGMLPPK);
				AGAKLCLLJEN.MEGBENKDIPG(_003C_003E4__this.MMCICOFCDMP, $"<color=\"#F26C1C\">{_003C_003E4__this.BEGHAGIAIFO.lvExp}</color>/{_003C_003E4__this.BEGHAGIAIFO.lvUpExp}");
				if (_003C_003E4__this.BEGHAGIAIFO.limitMaxLv || _003C_003E4__this.BEGHAGIAIFO.maxLv)
				{
					_003C_003E4__this.HGJGEMBKLLL(_003C_003E4__this.BEGHAGIAIFO.limitMaxLv, _003C_003E4__this.BEGHAGIAIFO.maxLv, delayShowTime);
				}
				else
				{
					JFCFPJEMMFI CS_0024_003C_003E8__locals9 = new JFCFPJEMMFI();
					CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1 = this;
					float eBJKNHPFAMB = 0f;
					CS_0024_003C_003E8__locals9.endValue = (float)_003C_003E4__this.BEGHAGIAIFO.lvExp / (float)_003C_003E4__this.BEGHAGIAIFO.lvUpExp;
					AGAKLCLLJEN.ACOPPHBBEJO(_003C_003E4__this.DENLAJOMOHH, CS_0024_003C_003E8__locals9.endValue);
					AGAKLCLLJEN.ACOPPHBBEJO(_003C_003E4__this.OFHBANCKCFI, eBJKNHPFAMB);
					_003C_003E4__this.DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(lvUpTime - lvUpFront, (object obj3) =>
					{
						CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1._003C_003E4__this.DAJCDMAMFBD = null;
						CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1._003C_003E4__this.EJKENGLNHEE(CS_0024_003C_003E8__locals9.endValue, CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1.fillProgressTime, NBFLLOOIEMA: true);
						CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1._003C_003E4__this.DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1.delayShowTime, (object obj4) =>
						{
							if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							/*Error near IL_0002: Unknown opcode: 0xAF*/;
						});
					});
				}
			});
		}

		internal void JNNPGBALHBI(object obj2)
		{
			_003C_003E4__this.DAJCDMAMFBD = null;
			string iHIJNGMLPPK = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2003019), _003C_003E4__this.BEGHAGIAIFO.level);
			AGAKLCLLJEN.MEGBENKDIPG(_003C_003E4__this.GAPBBEOBNKF, iHIJNGMLPPK);
			AGAKLCLLJEN.MEGBENKDIPG(_003C_003E4__this.MMCICOFCDMP, $"<color=\"#F26C1C\">{_003C_003E4__this.BEGHAGIAIFO.lvExp}</color>/{_003C_003E4__this.BEGHAGIAIFO.lvUpExp}");
			if (_003C_003E4__this.BEGHAGIAIFO.limitMaxLv || _003C_003E4__this.BEGHAGIAIFO.maxLv)
			{
				_003C_003E4__this.HGJGEMBKLLL(_003C_003E4__this.BEGHAGIAIFO.limitMaxLv, _003C_003E4__this.BEGHAGIAIFO.maxLv, delayShowTime);
				return;
			}
			JFCFPJEMMFI CS_0024_003C_003E8__locals9 = new JFCFPJEMMFI();
			CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1 = this;
			float eBJKNHPFAMB = 0f;
			CS_0024_003C_003E8__locals9.endValue = (float)_003C_003E4__this.BEGHAGIAIFO.lvExp / (float)_003C_003E4__this.BEGHAGIAIFO.lvUpExp;
			AGAKLCLLJEN.ACOPPHBBEJO(_003C_003E4__this.DENLAJOMOHH, CS_0024_003C_003E8__locals9.endValue);
			AGAKLCLLJEN.ACOPPHBBEJO(_003C_003E4__this.OFHBANCKCFI, eBJKNHPFAMB);
			_003C_003E4__this.DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(lvUpTime - lvUpFront, (object obj3) =>
			{
				CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1._003C_003E4__this.DAJCDMAMFBD = null;
				CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1._003C_003E4__this.EJKENGLNHEE(CS_0024_003C_003E8__locals9.endValue, CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1.fillProgressTime, NBFLLOOIEMA: true);
				CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1._003C_003E4__this.DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1.delayShowTime, (object obj4) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xAF*/;
				});
			});
		}

		internal void JPOOJJHMBFI(object obj3)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAF*/;
		}

		public CMMCFBJJGBE()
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

		internal void DAIGCHPPCHA(object obj4)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAF*/;
		}

		internal void GICFBKOGFKO(object obj2)
		{
			_003C_003E4__this.DAJCDMAMFBD = null;
			_003C_003E4__this.HGJGEMBKLLL(_003C_003E4__this.BEGHAGIAIFO.limitMaxLv, _003C_003E4__this.BEGHAGIAIFO.maxLv, delayShowTime);
		}
	}

	[CompilerGenerated]
	private sealed class JFCFPJEMMFI
	{
		public float endValue;

		public CMMCFBJJGBE CS_0024_003C_003E8__locals1;

		internal void KHNMKOACEFP(object obj3)
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.DAJCDMAMFBD = null;
			CS_0024_003C_003E8__locals1._003C_003E4__this.EJKENGLNHEE(endValue, CS_0024_003C_003E8__locals1.fillProgressTime, NBFLLOOIEMA: true);
			CS_0024_003C_003E8__locals1._003C_003E4__this.DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(CS_0024_003C_003E8__locals1.delayShowTime, (object obj4) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAF*/;
			});
		}

		public JFCFPJEMMFI()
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
	private sealed class CIPDINLIPKA
	{
		public float endValue;

		public CMMCFBJJGBE CS_0024_003C_003E8__locals2;

		internal void MMLIKNGMLLO(object obj1)
		{
			CS_0024_003C_003E8__locals2._003C_003E4__this.DAJCDMAMFBD = null;
			if (CS_0024_003C_003E8__locals2._003C_003E4__this.BEGHAGIAIFO.limitMaxLv)
			{
				CS_0024_003C_003E8__locals2._003C_003E4__this.EJKENGLNHEE(1f, CS_0024_003C_003E8__locals2.fillProgressTime);
				CS_0024_003C_003E8__locals2._003C_003E4__this.DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(CS_0024_003C_003E8__locals2.fillProgressTime, (object obj2) =>
				{
					CS_0024_003C_003E8__locals2._003C_003E4__this.DAJCDMAMFBD = null;
					CS_0024_003C_003E8__locals2._003C_003E4__this.HGJGEMBKLLL(CS_0024_003C_003E8__locals2._003C_003E4__this.BEGHAGIAIFO.limitMaxLv, CS_0024_003C_003E8__locals2._003C_003E4__this.BEGHAGIAIFO.maxLv, CS_0024_003C_003E8__locals2.delayShowTime);
				});
				return;
			}
			CS_0024_003C_003E8__locals2._003C_003E4__this.EJKENGLNHEE(endValue, CS_0024_003C_003E8__locals2.fillProgressTime, NBFLLOOIEMA: true);
			CS_0024_003C_003E8__locals2._003C_003E4__this.DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(CS_0024_003C_003E8__locals2.delayShowTime, (object obj2) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAF*/;
			});
		}

		public CIPDINLIPKA()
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

	private int KBALFMNLHHF;

	private (int level, bool limitMaxLv, bool maxLv, int lvExp, int lvUpExp) MNFMCDBCAHC;

	private (int level, bool limitMaxLv, bool maxLv, int lvExp, int lvUpExp) BEGHAGIAIFO;

	private Tweener AHOEHDNANKJ;

	private AJKNCHEJGEA DAJCDMAMFBD;

	private AJKNCHEJGEA LPCIDKNDBNF;

	private const string EKPALGJNNIE = "FadeIn";

	private const string JFDGPGHLCKL = "FadeOut";

	private const string LNNBOHFMPEA = "LvUp";

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAPBBEOBNKF;

	private Text MMCICOFCDMP;

	private Text CABDCOGIIEI;

	private RectTransform IHECFMBFGGN;

	private Image DENLAJOMOHH;

	private Image OFHBANCKCFI;

	private Text DCKLJCIBCOO;

	private CanvasGroup PAFEGIPLCBN;

	private RectTransform OOAPFHPHPAE;

	private Animator IIELBLPBLKC;

	private void HHNGHJDJMIG()
	{
		string iHIJNGMLPPK = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2003019), MNFMCDBCAHC.level);
		AGAKLCLLJEN.MEGBENKDIPG(GAPBBEOBNKF, iHIJNGMLPPK);
		AGAKLCLLJEN.MEGBENKDIPG(MMCICOFCDMP, $"<color=\"#F26C1C\">{MNFMCDBCAHC.lvExp}</color>/{MNFMCDBCAHC.lvUpExp}");
		AGAKLCLLJEN.MEGBENKDIPG(CABDCOGIIEI, $"+{KBALFMNLHHF}");
		AGAKLCLLJEN.MEGBENKDIPG(DCKLJCIBCOO, HOMJKCMHFCE.OEFJKLGKDEC(2002065, BEGHAGIAIFO.level));
	}

	private void EJKENGLNHEE(float JDDJFLGAFHK, float MKLGCENPBKL, bool NBFLLOOIEMA = false)
	{
		GKMJCDJADKK CS_0024_003C_003E8__locals7 = new GKMJCDJADKK();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.hide = NBFLLOOIEMA;
		AHOEHDNANKJ = DOTween.To(() => CS_0024_003C_003E8__locals7._003C_003E4__this.OFHBANCKCFI.fillAmount, (float x) =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.OFHBANCKCFI.fillAmount = x;
		}, JDDJFLGAFHK, MKLGCENPBKL).OnComplete(() =>
		{
			if (CS_0024_003C_003E8__locals7.hide)
			{
				AGAKLCLLJEN.FPNPPHIPMGF(CS_0024_003C_003E8__locals7._003C_003E4__this.MMCICOFCDMP, ECACABAAFDJ: true);
				AGAKLCLLJEN.FPNPPHIPMGF(CS_0024_003C_003E8__locals7._003C_003E4__this.CABDCOGIIEI, ECACABAAFDJ: false);
			}
		}).SetEase(Ease.OutQuad);
	}

	[CompilerGenerated]
	private void PBOMBNAAFBO(object GACKLBCIBDH)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		LPCIDKNDBNF = null;
	}

	private void AMBDFHAIBCE()
	{
		CMMCFBJJGBE CS_0024_003C_003E8__locals51 = new CMMCFBJJGBE();
		CS_0024_003C_003E8__locals51._003C_003E4__this = this;
		CS_0024_003C_003E8__locals51.fillProgressTime = 0.3f;
		float num = 1f;
		CS_0024_003C_003E8__locals51.delayShowTime = 1f;
		CS_0024_003C_003E8__locals51.lvUpFront = 2f;
		CS_0024_003C_003E8__locals51.lvUpTime = 2.34f;
		if (MNFMCDBCAHC.maxLv || MNFMCDBCAHC.limitMaxLv)
		{
			HGJGEMBKLLL(MNFMCDBCAHC.limitMaxLv, MNFMCDBCAHC.maxLv, CS_0024_003C_003E8__locals51.delayShowTime + num);
			return;
		}
		AGAKLCLLJEN.FPNPPHIPMGF(IHECFMBFGGN, ECACABAAFDJ: false);
		AGAKLCLLJEN.FPNPPHIPMGF(OOAPFHPHPAE, ECACABAAFDJ: false);
		AGAKLCLLJEN.FPNPPHIPMGF(MMCICOFCDMP, ECACABAAFDJ: false);
		AGAKLCLLJEN.FPNPPHIPMGF(CABDCOGIIEI, ECACABAAFDJ: true);
		if (BEGHAGIAIFO.level > MNFMCDBCAHC.level)
		{
			AGAKLCLLJEN.ACOPPHBBEJO(DENLAJOMOHH, 1f);
			AGAKLCLLJEN.ACOPPHBBEJO(OFHBANCKCFI, (float)MNFMCDBCAHC.lvExp / (float)MNFMCDBCAHC.lvUpExp);
			DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num, (object obj1) =>
			{
				CS_0024_003C_003E8__locals51._003C_003E4__this.IIELBLPBLKC.SetTrigger("LvUp");
				CS_0024_003C_003E8__locals51._003C_003E4__this.EJKENGLNHEE(1f, CS_0024_003C_003E8__locals51.fillProgressTime);
				CS_0024_003C_003E8__locals51._003C_003E4__this.DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(CS_0024_003C_003E8__locals51.lvUpFront, (object obj2) =>
				{
					CS_0024_003C_003E8__locals51._003C_003E4__this.DAJCDMAMFBD = null;
					string iHIJNGMLPPK = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2003019), CS_0024_003C_003E8__locals51._003C_003E4__this.BEGHAGIAIFO.level);
					AGAKLCLLJEN.MEGBENKDIPG(CS_0024_003C_003E8__locals51._003C_003E4__this.GAPBBEOBNKF, iHIJNGMLPPK);
					AGAKLCLLJEN.MEGBENKDIPG(CS_0024_003C_003E8__locals51._003C_003E4__this.MMCICOFCDMP, $"<color=\"#F26C1C\">{CS_0024_003C_003E8__locals51._003C_003E4__this.BEGHAGIAIFO.lvExp}</color>/{CS_0024_003C_003E8__locals51._003C_003E4__this.BEGHAGIAIFO.lvUpExp}");
					if (CS_0024_003C_003E8__locals51._003C_003E4__this.BEGHAGIAIFO.limitMaxLv || CS_0024_003C_003E8__locals51._003C_003E4__this.BEGHAGIAIFO.maxLv)
					{
						CS_0024_003C_003E8__locals51._003C_003E4__this.HGJGEMBKLLL(CS_0024_003C_003E8__locals51._003C_003E4__this.BEGHAGIAIFO.limitMaxLv, CS_0024_003C_003E8__locals51._003C_003E4__this.BEGHAGIAIFO.maxLv, CS_0024_003C_003E8__locals51.delayShowTime);
					}
					else
					{
						JFCFPJEMMFI CS_0024_003C_003E8__locals62 = new JFCFPJEMMFI();
						CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals51;
						float eBJKNHPFAMB2 = 0f;
						CS_0024_003C_003E8__locals62.endValue = (float)CS_0024_003C_003E8__locals51._003C_003E4__this.BEGHAGIAIFO.lvExp / (float)CS_0024_003C_003E8__locals51._003C_003E4__this.BEGHAGIAIFO.lvUpExp;
						AGAKLCLLJEN.ACOPPHBBEJO(CS_0024_003C_003E8__locals51._003C_003E4__this.DENLAJOMOHH, CS_0024_003C_003E8__locals62.endValue);
						AGAKLCLLJEN.ACOPPHBBEJO(CS_0024_003C_003E8__locals51._003C_003E4__this.OFHBANCKCFI, eBJKNHPFAMB2);
						CS_0024_003C_003E8__locals51._003C_003E4__this.DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(CS_0024_003C_003E8__locals51.lvUpTime - CS_0024_003C_003E8__locals51.lvUpFront, (object obj3) =>
						{
							CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals1._003C_003E4__this.DAJCDMAMFBD = null;
							CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals1._003C_003E4__this.EJKENGLNHEE(CS_0024_003C_003E8__locals62.endValue, CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals1.fillProgressTime, NBFLLOOIEMA: true);
							CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals1._003C_003E4__this.DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals1.delayShowTime, (object obj4) =>
							{
								if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
								{
									/*Error: Invalid branch target*/;
								}
								/*Error near IL_0002: Unknown opcode: 0xAF*/;
							});
						});
					}
				});
			});
			return;
		}
		CIPDINLIPKA CS_0024_003C_003E8__locals56 = new CIPDINLIPKA();
		CS_0024_003C_003E8__locals56.CS_0024_003C_003E8__locals2 = CS_0024_003C_003E8__locals51;
		float eBJKNHPFAMB = (float)MNFMCDBCAHC.lvExp / (float)MNFMCDBCAHC.lvUpExp;
		CS_0024_003C_003E8__locals56.endValue = (float)BEGHAGIAIFO.lvExp / (float)BEGHAGIAIFO.lvUpExp;
		AGAKLCLLJEN.ACOPPHBBEJO(DENLAJOMOHH, CS_0024_003C_003E8__locals56.endValue);
		AGAKLCLLJEN.ACOPPHBBEJO(OFHBANCKCFI, eBJKNHPFAMB);
		DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num, (object obj1) =>
		{
			CS_0024_003C_003E8__locals56.CS_0024_003C_003E8__locals2._003C_003E4__this.DAJCDMAMFBD = null;
			if (CS_0024_003C_003E8__locals56.CS_0024_003C_003E8__locals2._003C_003E4__this.BEGHAGIAIFO.limitMaxLv)
			{
				CS_0024_003C_003E8__locals56.CS_0024_003C_003E8__locals2._003C_003E4__this.EJKENGLNHEE(1f, CS_0024_003C_003E8__locals56.CS_0024_003C_003E8__locals2.fillProgressTime);
				CS_0024_003C_003E8__locals56.CS_0024_003C_003E8__locals2._003C_003E4__this.DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(CS_0024_003C_003E8__locals56.CS_0024_003C_003E8__locals2.fillProgressTime, (object obj2) =>
				{
					CS_0024_003C_003E8__locals56.CS_0024_003C_003E8__locals2._003C_003E4__this.DAJCDMAMFBD = null;
					CS_0024_003C_003E8__locals56.CS_0024_003C_003E8__locals2._003C_003E4__this.HGJGEMBKLLL(CS_0024_003C_003E8__locals56.CS_0024_003C_003E8__locals2._003C_003E4__this.BEGHAGIAIFO.limitMaxLv, CS_0024_003C_003E8__locals56.CS_0024_003C_003E8__locals2._003C_003E4__this.BEGHAGIAIFO.maxLv, CS_0024_003C_003E8__locals56.CS_0024_003C_003E8__locals2.delayShowTime);
				});
			}
			else
			{
				CS_0024_003C_003E8__locals56.CS_0024_003C_003E8__locals2._003C_003E4__this.EJKENGLNHEE(CS_0024_003C_003E8__locals56.endValue, CS_0024_003C_003E8__locals56.CS_0024_003C_003E8__locals2.fillProgressTime, NBFLLOOIEMA: true);
				CS_0024_003C_003E8__locals56.CS_0024_003C_003E8__locals2._003C_003E4__this.DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(CS_0024_003C_003E8__locals56.CS_0024_003C_003E8__locals2.delayShowTime, (object obj2) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xAF*/;
				});
			}
		});
	}

	public ODMHMOHOIGE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void FJCKNDEFDKB()
	{
		if (LPCIDKNDBNF != null)
		{
			LPCIDKNDBNF.CMDIPCEEPHO();
			IIELBLPBLKC.ResetTrigger("FadeOut");
			IIELBLPBLKC.SetTrigger("FadeIn");
			LPCIDKNDBNF = null;
		}
		IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
	}

	public void PKBKGFGNFBL(uint GOLBJICPKEE, uint AONJIOIEOGI)
	{
		AHOEHDNANKJ?.Kill();
		DAJCDMAMFBD?.CMDIPCEEPHO();
		KBALFMNLHHF = (int)AONJIOIEOGI;
		MNFMCDBCAHC = DNGPEKOHODC.BPFMKFIILKJ((int)GOLBJICPKEE - KBALFMNLHHF);
		BEGHAGIAIFO = DNGPEKOHODC.BPFMKFIILKJ((int)GOLBJICPKEE);
		FJCKNDEFDKB();
		HHNGHJDJMIG();
		AMBDFHAIBCE();
	}

	public void BNMIMODLHDJ(bool LDFDKFBCNIF)
	{
		if (!LDFDKFBCNIF)
		{
			IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			return;
		}
		IIELBLPBLKC.ResetTrigger("FadeIn");
		IIELBLPBLKC.SetTrigger("FadeOut");
		float pBJNMIALFIJ = 0.17f;
		LPCIDKNDBNF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(pBJNMIALFIJ, (object GACKLBCIBDH) =>
		{
			IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			LPCIDKNDBNF = null;
		});
	}

	private void HGJGEMBKLLL(bool BLHNPLACNOI, bool FBJDFEJJGIB, float MKLGCENPBKL)
	{
		AGAKLCLLJEN.FPNPPHIPMGF(IHECFMBFGGN, FBJDFEJJGIB);
		AGAKLCLLJEN.FPNPPHIPMGF(OOAPFHPHPAE, BLHNPLACNOI);
		AGAKLCLLJEN.FPNPPHIPMGF(MMCICOFCDMP, ECACABAAFDJ: false);
		AGAKLCLLJEN.FPNPPHIPMGF(CABDCOGIIEI, BLHNPLACNOI);
		AGAKLCLLJEN.MEGBENKDIPG(CABDCOGIIEI, $"+{KBALFMNLHHF}");
		AGAKLCLLJEN.ACOPPHBBEJO(DENLAJOMOHH, 1f);
		AGAKLCLLJEN.ACOPPHBBEJO(OFHBANCKCFI, 1f);
		DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(MKLGCENPBKL, (object GACKLBCIBDH) =>
		{
			BNMIMODLHDJ(LDFDKFBCNIF: true);
		});
	}

	public void EFEGOAMGOPP(bool NMBFAHLNFFF)
	{
		AGAKLCLLJEN.EFEGOAMGOPP(PAFEGIPLCBN, NMBFAHLNFFF);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		MMCICOFCDMP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumNormal");
		CABDCOGIIEI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumIncrease");
		IHECFMBFGGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TransLvMax");
		DENLAJOMOHH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Increase");
		OFHBANCKCFI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Normal");
		DCKLJCIBCOO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NextLv");
		PAFEGIPLCBN = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_Root");
		OOAPFHPHPAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Limit");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
	}

	public void MHEEICBDOEE()
	{
		AHOEHDNANKJ?.Kill();
		DAJCDMAMFBD?.CMDIPCEEPHO();
		LPCIDKNDBNF?.CMDIPCEEPHO();
	}

	[CompilerGenerated]
	private void CLBIMGMANBL(object GACKLBCIBDH)
	{
		BNMIMODLHDJ(LDFDKFBCNIF: true);
	}
}
