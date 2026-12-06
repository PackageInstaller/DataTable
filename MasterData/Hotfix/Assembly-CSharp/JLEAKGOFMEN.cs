using System.Runtime.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

public class JLEAKGOFMEN : OJGDKOKJOID
{
	private enum OGCMPBPGIFN
	{
		Left,
		Right
	}

	public struct EFDGBJBDEAE
	{
		public float FHGFCABIMMN;

		public float JENMMJFKBCO;
	}

	private readonly Vector3 KDCIIEOGPPL;

	private readonly EFDGBJBDEAE OGHKGADHKHJ;

	private readonly float DEFLMMOGHLJ;

	private const string FCNBGOGKJAP = "c_{0}_BarrackIdle_TurnLeft";

	private const string JPNNCODPPOE = "c_{0}_BarrackIdle_TurnRight";

	private TweenerCore<Vector3, Vector3, VectorOptions> NPCHHNHDMCO;

	[CompilerGenerated]
	private unsafe void JLJDHCJHGJP(Vector3 IMBDBDFDNLH)
	{
		//IL_0004: Invalid comparison between Unknown and I8
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0006: Stack underflow*/ < (long)checked((ulong)(*unchecked((nint*)(nint)/*Error near IL_0003: Stack underflow*/))))
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0007: Stack underflow*/- /*Error near IL_0007: Stack underflow*/;
		/*Error near IL_0007: Unknown opcode: 0xBF*/;
	}

	public override bool EJDNGDNKGOK()
	{
		return true;
	}

	[CompilerGenerated]
	private void CNMACDKMGGB()
	{
		HOBJOPKIAIN(JEOCDBIGPGD: true);
	}

	private OGCMPBPGIFN ILNACPKMNON()
	{
		Vector3 vector = Vector3.Cross(FGHIOHCPJCF.JILALONNJLE.KEDKDBNFCJF, KDCIIEOGPPL);
		if (vector.y > 0f)
		{
			Debug.Log("目标在角色的右侧");
			return OGCMPBPGIFN.Right;
		}
		if (vector.y < 0f)
		{
			Debug.Log("目标在角色的左侧");
			return OGCMPBPGIFN.Left;
		}
		Debug.Log("目标在角色的正前方或正后方");
		return OGCMPBPGIFN.Left;
	}

	[CompilerGenerated]
	private unsafe Vector3 LNPLPBEGJKD()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((uint)(*unchecked((sbyte*)(nint)/*Error near IL_0003: Stack underflow*/))))
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0007: Stack underflow*/+ /*Error near IL_0007: Stack underflow*/;
		/*Error near IL_0007: Unknown opcode: 0xBC*/;
	}

	[CompilerGenerated]
	private unsafe void HBGCGHEDIAH(Vector3 IMBDBDFDNLH)
	{
		//IL_0004: Invalid comparison between Unknown and I8
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0006: Stack underflow*/ < (long)checked((ulong)(*unchecked((nint*)(nint)/*Error near IL_0003: Stack underflow*/))))
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0007: Stack underflow*/- /*Error near IL_0007: Stack underflow*/;
		/*Error near IL_0007: Unknown opcode: 0xBF*/;
	}

	public JLEAKGOFMEN(FOLIEOFGDCF HLENOEFFOKD, Vector3 MAFGBGEHLBJ, EFDGBJBDEAE EGDBNFCGDDA)
		: base(HLENOEFFOKD, 0L)
	{
		KDCIIEOGPPL = MAFGBGEHLBJ;
		OGHKGADHKHJ = EGDBNFCGDDA;
	}

	[CompilerGenerated]
	private void ODOFLDGMECH()
	{
		HOBJOPKIAIN(JEOCDBIGPGD: true);
	}

	[CompilerGenerated]
	private unsafe Vector3 JEEGJIBPFGC()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((uint)(*unchecked((sbyte*)(nint)/*Error near IL_0003: Stack underflow*/))))
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0007: Stack underflow*/+ /*Error near IL_0007: Stack underflow*/;
		/*Error near IL_0007: Unknown opcode: 0xBC*/;
	}

	public unsafe override void DGFCIHCNDKP()
	{
		base.DGFCIHCNDKP();
		if (OGHKGADHKHJ.FHGFCABIMMN > 0f)
		{
			NPCHHNHDMCO = DOTween.To(() =>
			{
				//IL_0004: Invalid comparison between Unknown and I4
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((uint)(*unchecked((sbyte*)(nint)/*Error near IL_0003: Stack underflow*/))))
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0007: Stack underflow*/+ /*Error near IL_0007: Stack underflow*/;
				/*Error near IL_0007: Unknown opcode: 0xBC*/;
			}, (Vector3 IMBDBDFDNLH) =>
			{
				//IL_0004: Invalid comparison between Unknown and I8
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((long)/*Error near IL_0006: Stack underflow*/ < (long)checked((ulong)(*unchecked((nint*)(nint)/*Error near IL_0003: Stack underflow*/))))
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0007: Stack underflow*/- /*Error near IL_0007: Stack underflow*/;
				/*Error near IL_0007: Unknown opcode: 0xBF*/;
			}, KDCIIEOGPPL, OGHKGADHKHJ.FHGFCABIMMN).OnComplete(() =>
			{
				HOBJOPKIAIN(JEOCDBIGPGD: true);
			});
		}
		else if (Mathf.Approximately(OGHKGADHKHJ.JENMMJFKBCO, 10f))
		{
			FGHIOHCPJCF.JILALONNJLE.KEDKDBNFCJF = KDCIIEOGPPL;
		}
		else
		{
			if (!(FGHIOHCPJCF is MNLCOEFAPKJ { EBIOPCOGKMC: var eBIOPCOGKMC } mNLCOEFAPKJ))
			{
				return;
			}
			OOEDOMCFFAM oOEDOMCFFAM = eBIOPCOGKMC?.JKBFIAPPDKF;
			if (oOEDOMCFFAM == null || !(mNLCOEFAPKJ.JILALONNJLE is GCDEMCOHMAH gCDEMCOHMAH))
			{
				return;
			}
			OGCMPBPGIFN eMICOHFIPHG = ILNACPKMNON();
			string cNBMGONANMF = LOMFBMFCLCJ(eMICOHFIPHG);
			gCDEMCOHMAH.PADJHECFOCO(oOEDOMCFFAM, cNBMGONANMF, new PMOFCMNLOIB(KCLDMMMIIII: false, OGHKGADHKHJ.JENMMJFKBCO), out var MKLGCENPBKL);
			NPCHHNHDMCO = DOTween.To(() =>
			{
				//IL_0004: Invalid comparison between Unknown and I4
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((uint)(*unchecked((sbyte*)(nint)/*Error near IL_0003: Stack underflow*/))))
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0007: Stack underflow*/+ /*Error near IL_0007: Stack underflow*/;
				/*Error near IL_0007: Unknown opcode: 0xBC*/;
			}, (Vector3 IMBDBDFDNLH) =>
			{
				//IL_0004: Invalid comparison between Unknown and I8
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((long)/*Error near IL_0006: Stack underflow*/ < (long)checked((ulong)(*unchecked((nint*)(nint)/*Error near IL_0003: Stack underflow*/))))
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0007: Stack underflow*/- /*Error near IL_0007: Stack underflow*/;
				/*Error near IL_0007: Unknown opcode: 0xBF*/;
			}, KDCIIEOGPPL, (float)MKLGCENPBKL).OnComplete(() =>
			{
				HOBJOPKIAIN(JEOCDBIGPGD: true);
			});
		}
	}

	private string LOMFBMFCLCJ(OGCMPBPGIFN EMICOHFIPHG)
	{
		if (EMICOHFIPHG == OGCMPBPGIFN.Left || EMICOHFIPHG != OGCMPBPGIFN.Right)
		{
			return "c_{0}_BarrackIdle_TurnLeft";
		}
		return "c_{0}_BarrackIdle_TurnRight";
	}

	public override void Update()
	{
	}
}
