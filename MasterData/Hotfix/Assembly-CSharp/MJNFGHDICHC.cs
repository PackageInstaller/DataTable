using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AVG3DSystem;
using DG.Tweening;
using LogEngine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class MJNFGHDICHC
{
	public class PKHKJEKKGME
	{
		public FKKIDGIBNOO.PPECPEMGGDA AJJDJEOFIEL;

		public FKKIDGIBNOO.CAOFOBAGHMB PMKMHMOLIID;

		public FKKIDGIBNOO.BBKLMKPBBCA CFENMKLABLE;

		public float IKALFBEIPAJ;

		public PKHKJEKKGME(FKKIDGIBNOO.PPECPEMGGDA AJJDJEOFIEL, FKKIDGIBNOO.CAOFOBAGHMB PMKMHMOLIID, FKKIDGIBNOO.BBKLMKPBBCA CFENMKLABLE, float IKALFBEIPAJ)
		{
			this.AJJDJEOFIEL = AJJDJEOFIEL;
			this.PMKMHMOLIID = PMKMHMOLIID;
			this.CFENMKLABLE = CFENMKLABLE;
			this.IKALFBEIPAJ = IKALFBEIPAJ;
		}
	}

	[CompilerGenerated]
	private sealed class ICPOFOGIJJC
	{
		public MJNFGHDICHC _003C_003E4__this;

		public ColorAdjustments colorAdjustments;

		internal void BPFJLIIDLKI(float x)
		{
			_003C_003E4__this.NEJDFCNMGLE = x;
			Color x2 = Color.white * Mathf.Pow(2f, _003C_003E4__this.NEJDFCNMGLE);
			colorAdjustments.colorFilter.Override(x2);
		}

		internal void KKBLCBIMLHO()
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x24*/;
		}

		internal Color BBCFFOLIAGE()
		{
			return colorAdjustments.colorFilter.value;
		}

		internal void ILIDNOMAGFI(Color x)
		{
			colorAdjustments.colorFilter.Override(x);
		}

		internal float IJDFFJHLDPA()
		{
			return _003C_003E4__this.NEJDFCNMGLE;
		}

		public ICPOFOGIJJC()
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

		internal void HHCEGFHPOAB()
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x24*/;
		}
	}

	[CompilerGenerated]
	private sealed class JLNMNNOHMBF
	{
		public MJNFGHDICHC _003C_003E4__this;

		public ColorAdjustments colorAdjustments;

		public JLNMNNOHMBF()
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

		internal void EDKGENJHOMP()
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
		}

		internal float CIFPKOLFEIH()
		{
			return _003C_003E4__this.NEJDFCNMGLE;
		}

		internal void JMCIMFBDGKG(float x)
		{
			Color x2 = new Color(x, x, x, 1f);
			colorAdjustments.colorFilter.Override(x2);
		}

		internal void GKLFJKHOPKD(float x)
		{
			_003C_003E4__this.NEJDFCNMGLE = x;
			Color x2 = Color.white * Mathf.Pow(2f, _003C_003E4__this.NEJDFCNMGLE);
			colorAdjustments.colorFilter.Override(x2);
		}

		internal void HOIHOKKPDCB()
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
		}
	}

	private AVG3DEngine KABEFJGNOMD;

	private Dictionary<FKKIDGIBNOO.PPECPEMGGDA, Color> DDOKBLKJECE = new Dictionary<FKKIDGIBNOO.PPECPEMGGDA, Color>
	{
		{
			FKKIDGIBNOO.PPECPEMGGDA.Black,
			Color.black
		},
		{
			FKKIDGIBNOO.PPECPEMGGDA.White,
			Color.white
		}
	};

	private PKHKJEKKGME BLBAOLKJKLI;

	private FKKIDGIBNOO.PPECPEMGGDA AJJDJEOFIEL;

	private FKKIDGIBNOO.CAOFOBAGHMB PMKMHMOLIID;

	private FKKIDGIBNOO.BBKLMKPBBCA CFENMKLABLE;

	private float IKALFBEIPAJ;

	private GameObject HABHLEHIKIP;

	private Volume MJOAENIOJFG;

	private ColorAdjustments FIKPLDOHGLF;

	private bool OGLKPEKPCIA;

	private float NEJDFCNMGLE;

	private Tween PEJABEHDECC;

	public AVG3DEngine AFCNKFAELJK => KABEFJGNOMD;

	public bool CHBHOPHEGHL => OGLKPEKPCIA;

	internal void NIJCKENBIHJ()
	{
		if (FIKPLDOHGLF != null)
		{
			FIKPLDOHGLF.colorFilter.Override(Color.white);
		}
		if (PEJABEHDECC != null)
		{
			PEJABEHDECC.Kill();
			PEJABEHDECC = null;
		}
	}

	private void CFDEBLMGGJF(ColorAdjustments FIKPLDOHGLF)
	{
		ICPOFOGIJJC CS_0024_003C_003E8__locals8 = new ICPOFOGIJJC();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.colorAdjustments = FIKPLDOHGLF;
		if (DDOKBLKJECE.ContainsKey(AJJDJEOFIEL))
		{
			Color endValue = DDOKBLKJECE.get_Item(AJJDJEOFIEL);
			OGLKPEKPCIA = false;
			if (AJJDJEOFIEL == FKKIDGIBNOO.PPECPEMGGDA.White)
			{
				PEJABEHDECC = DOTween.To(() => CS_0024_003C_003E8__locals8._003C_003E4__this.NEJDFCNMGLE, (float x) =>
				{
					CS_0024_003C_003E8__locals8._003C_003E4__this.NEJDFCNMGLE = x;
					Color x2 = Color.white * Mathf.Pow(2f, CS_0024_003C_003E8__locals8._003C_003E4__this.NEJDFCNMGLE);
					CS_0024_003C_003E8__locals8.colorAdjustments.colorFilter.Override(x2);
				}, 7f, IKALFBEIPAJ).SetEase(Ease.InOutSine).OnComplete(() =>
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0x24*/;
				});
				return;
			}
			PEJABEHDECC = DOTween.To(() => CS_0024_003C_003E8__locals8.colorAdjustments.colorFilter.value, (Color x) =>
			{
				CS_0024_003C_003E8__locals8.colorAdjustments.colorFilter.Override(x);
			}, endValue, IKALFBEIPAJ).SetEase(Ease.InOutSine).OnComplete(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0x24*/;
			});
		}
		else
		{
			OGLKPEKPCIA = true;
			LoggerHelper.Error($"AVG3D AVG3DCommandBlackWhiteScreen AdjustColorFadeIn screenType2Color not Contains {AJJDJEOFIEL}");
		}
	}

	private void KBLDIICMLOE(ColorAdjustments FIKPLDOHGLF)
	{
		if (PMKMHMOLIID == FKKIDGIBNOO.CAOFOBAGHMB.FadeIn)
		{
			NEJDFCNMGLE = 0f;
			CFDEBLMGGJF(FIKPLDOHGLF);
		}
		else if (PMKMHMOLIID == FKKIDGIBNOO.CAOFOBAGHMB.FadeOut)
		{
			NEJDFCNMGLE = 7f;
			IBLINNGKLJM(FIKPLDOHGLF);
		}
	}

	public void ALPIAKLPHMI(PKHKJEKKGME PDHMIFOADMN)
	{
		if (PDHMIFOADMN == null)
		{
			return;
		}
		BLBAOLKJKLI = PDHMIFOADMN;
		AJJDJEOFIEL = BLBAOLKJKLI.AJJDJEOFIEL;
		PMKMHMOLIID = BLBAOLKJKLI.PMKMHMOLIID;
		CFENMKLABLE = BLBAOLKJKLI.CFENMKLABLE;
		IKALFBEIPAJ = BLBAOLKJKLI.IKALFBEIPAJ;
		OGLKPEKPCIA = false;
		if (HABHLEHIKIP == null)
		{
			HABHLEHIKIP = GameObject.Find("_LightSetting/_PostEffect");
		}
		if (MJOAENIOJFG == null)
		{
			MJOAENIOJFG = HABHLEHIKIP.GetComponent<Volume>();
		}
		VolumeProfile profile = MJOAENIOJFG.profile;
		if (profile != null)
		{
			if (profile.TryGet<ColorAdjustments>(out FIKPLDOHGLF))
			{
				FIKPLDOHGLF.active = true;
				KBLDIICMLOE(FIKPLDOHGLF);
			}
			else
			{
				LoggerHelper.Error("AVG3D AVG3DCommandBlackWhiteScreen colorAdjustments == null");
			}
		}
		else
		{
			LoggerHelper.Error("AVG3D AVG3DCommandBlackWhiteScreen profile == null");
		}
	}

	private void IBLINNGKLJM(ColorAdjustments FIKPLDOHGLF)
	{
		JLNMNNOHMBF CS_0024_003C_003E8__locals7 = new JLNMNNOHMBF();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.colorAdjustments = FIKPLDOHGLF;
		if (DDOKBLKJECE.ContainsKey(AJJDJEOFIEL))
		{
			DDOKBLKJECE.get_Item(AJJDJEOFIEL);
			OGLKPEKPCIA = false;
			if (AJJDJEOFIEL == FKKIDGIBNOO.PPECPEMGGDA.White)
			{
				PEJABEHDECC = DOTween.To(() => CS_0024_003C_003E8__locals7._003C_003E4__this.NEJDFCNMGLE, (float x) =>
				{
					CS_0024_003C_003E8__locals7._003C_003E4__this.NEJDFCNMGLE = x;
					Color x2 = Color.white * Mathf.Pow(2f, CS_0024_003C_003E8__locals7._003C_003E4__this.NEJDFCNMGLE);
					CS_0024_003C_003E8__locals7.colorAdjustments.colorFilter.Override(x2);
				}, 0f, IKALFBEIPAJ).SetEase(Ease.InOutSine).OnComplete(() =>
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
				});
			}
			else
			{
				if (AJJDJEOFIEL != FKKIDGIBNOO.PPECPEMGGDA.Black)
				{
					return;
				}
				PEJABEHDECC = DOTween.To(() =>
				{
					/*Error: stloc 48 (out-of-bounds)*/;
					if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error: End of method reached without returning.*/;
				}, (float x) =>
				{
					Color x2 = new Color(x, x, x, 1f);
					CS_0024_003C_003E8__locals7.colorAdjustments.colorFilter.Override(x2);
				}, 1f, IKALFBEIPAJ).SetEase(Ease.InOutSine).OnComplete(() =>
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
				});
			}
		}
		else
		{
			OGLKPEKPCIA = true;
			LoggerHelper.Error($"AVG3D AVG3DCommandBlackWhiteScreen AdjustColorFadeOut screenType2Color not Contains {AJJDJEOFIEL}");
		}
	}

	public MJNFGHDICHC(AVG3DEngine KABEFJGNOMD)
	{
		this.KABEFJGNOMD = KABEFJGNOMD;
	}
}
