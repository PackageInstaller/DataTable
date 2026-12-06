using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class NNKPNGPMLDC : IMHOCDOPHBO
{
	[CompilerGenerated]
	private sealed class IFLOIOMECNJ
	{
		public SceneGaussianBlur sceneGaussianBlur;

		public IFLOIOMECNJ()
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

		internal float HNEPDABDDBI()
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEF*/;
		}

		internal void FEGMDDCAPDC(float x)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xE4*/;
		}

		internal void FBIDPKKOJEJ(float x)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xE4*/;
		}

		internal void MODKBDPGFNH(object o)
		{
			sceneGaussianBlur.isEnabled.value = false;
		}

		internal float FPKBIPFEEJE()
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEF*/;
		}
	}

	private TweenerCore<float, float, FloatOptions> OCODHNLDCFA;

	public virtual void NIFKNICFMKK()
	{
	}

	public void EABKBIGJMEO(SceneGaussianBlur JDCGLENBKDM)
	{
		if (OCODHNLDCFA != null)
		{
			OCODHNLDCFA.Kill();
		}
		if (!(JDCGLENBKDM == null))
		{
			JDCGLENBKDM.strength.value = 0f;
			JDCGLENBKDM.isEnabled.value = false;
		}
	}

	public NNKPNGPMLDC()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < -108)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void ACDFLGJCIBK()
	{
	}

	public virtual void DKJLAHHEPNA(float IMBDBDFDNLH)
	{
	}

	public virtual void IEHELNOGDLE(uint OFCGONAHHGK = 0u)
	{
	}

	protected virtual void JBPBAPGOBFD(bool NECKPKCEBJM)
	{
	}

	public void NADNHMPLMBJ(SceneGaussianBlur JDCGLENBKDM, GameObject IAMFIMKNFHI, float IMBDBDFDNLH)
	{
		IFLOIOMECNJ CS_0024_003C_003E8__locals7 = new IFLOIOMECNJ();
		CS_0024_003C_003E8__locals7.sceneGaussianBlur = JDCGLENBKDM;
		if (!(CS_0024_003C_003E8__locals7.sceneGaussianBlur != null))
		{
			return;
		}
		if (IMBDBDFDNLH == 0f)
		{
			IAMFIMKNFHI?.SetActive(value: true);
			if (CS_0024_003C_003E8__locals7.sceneGaussianBlur.strength.value == 0f)
			{
				CS_0024_003C_003E8__locals7.sceneGaussianBlur.isEnabled.value = false;
				return;
			}
			CS_0024_003C_003E8__locals7.sceneGaussianBlur.isEnabled.value = true;
			if (OCODHNLDCFA != null)
			{
				OCODHNLDCFA.Kill();
			}
			OCODHNLDCFA = DOTween.To(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xEF*/;
			}, (float x) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE4*/;
			}, 0f, 0.7f);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.7f, (object o) =>
			{
				CS_0024_003C_003E8__locals7.sceneGaussianBlur.isEnabled.value = false;
			});
		}
		else
		{
			if (IMBDBDFDNLH != 1f)
			{
				return;
			}
			IAMFIMKNFHI?.SetActive(value: false);
			IAMFIMKNFHI?.SetActive(value: true);
			CS_0024_003C_003E8__locals7.sceneGaussianBlur.isEnabled.value = true;
			if (OCODHNLDCFA != null)
			{
				OCODHNLDCFA.Kill();
			}
			OCODHNLDCFA = DOTween.To(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xEF*/;
			}, (float x) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE4*/;
			}, 1f, 0.5f);
		}
	}

	public virtual void IDDOJLJBHFE()
	{
	}

	public void PCDFCNLIDBJ(bool NECKPKCEBJM)
	{
		FCHGPGONDMM(NECKPKCEBJM);
		JBPBAPGOBFD(NECKPKCEBJM);
	}
}
