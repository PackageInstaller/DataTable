using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;

public class NKNGMLHGACJ : FCLKCDJPPHF
{
	[CompilerGenerated]
	private sealed class GMJAKKBHKMF : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public NKNGMLHGACJ _003C_003E4__this;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and F8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				if ((double)/*Error near IL_0006: Stack underflow*/ > ((double[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and F8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				if ((double)/*Error near IL_0006: Stack underflow*/ > ((double[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public GMJAKKBHKMF(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			NKNGMLHGACJ nKNGMLHGACJ = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				nKNGMLHGACJ.DOOKDDOEPED.FHLGHAJPPBH(BBBHHFHPGEK: false);
				nKNGMLHGACJ.ACABPCJEMGN = nKNGMLHGACJ.DOOKDDOEPED.MGGFPGCCHNP(nKNGMLHGACJ.OMHKNCEOJCI.GMBPGOBFFBD);
				if (nKNGMLHGACJ.ACABPCJEMGN == null)
				{
					LoggerHelper.Error($"[GuildWar]没有创建玩家队伍({nKNGMLHGACJ.OMHKNCEOJCI.GMBPGOBFFBD})实体，无法播放小队移动过程");
					return false;
				}
				nKNGMLHGACJ.DOOKDDOEPED.GBCHPHCJGMO(nKNGMLHGACJ.ACABPCJEMGN);
				nKNGMLHGACJ.LMFDFJNLIDA = nKNGMLHGACJ.DOOKDDOEPED.IBHEAHNHIII(nKNGMLHGACJ.OMHKNCEOJCI.PFDLECHGMLN);
				if (nKNGMLHGACJ.LMFDFJNLIDA == null)
				{
					LoggerHelper.Error($"[GuildWar]玩家队伍移动的目标节点({nKNGMLHGACJ.OMHKNCEOJCI.PFDLECHGMLN})不存在，无法移动");
					return false;
				}
				Vector3 vector = nKNGMLHGACJ.ACABPCJEMGN.DIGBPALPCIE();
				Vector3 vector2 = nKNGMLHGACJ.LMFDFJNLIDA.LNCCMOBJHJA();
				if (Vector3.SqrMagnitude(vector2 - vector) > 1f)
				{
					nKNGMLHGACJ.KIOIBELLMGP(new LBOKLDJCLPD
					{
						LHNLBNABPBD = nKNGMLHGACJ.ACABPCJEMGN,
						KBMIOPOODDH = vector,
						FMNEIAPBPMC = vector2,
						MKLGCENPBKL = EFBEMALADAI.OFJMLEEPPBI()
					});
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				nKNGMLHGACJ.ACABPCJEMGN.IKFEKJOELCN(vector2);
				break;
			}
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			nKNGMLHGACJ.ACABPCJEMGN.BJCLKELGDIL();
			nKNGMLHGACJ.ACABPCJEMGN.JGEMELOJJOJ();
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private ACPFIEJHGEG OMHKNCEOJCI;

	private BCBCGBMKDHJ ACABPCJEMGN;

	private KANCDGPDJMG LMFDFJNLIDA;

	private IEnumerator CALAGKJPPDG;

	[IteratorStateMachine(typeof(GMJAKKBHKMF))]
	private IEnumerator FFNMEJFGEAJ()
	{
		//yield-return decompiler failed: Could not find currentField
		return new GMJAKKBHKMF(0)
		{
			_003C_003E4__this = this
		};
	}

	public override void Update(float PHLIBECGKMO)
	{
		if (!CALAGKJPPDG.MoveNext())
		{
			HHJFKIFEALP();
		}
	}

	public override void MHEEICBDOEE()
	{
		OMHKNCEOJCI = null;
	}

	protected override void LFKEJNDEGJI(NHBONKELLDN DMLAAAJAFLL)
	{
		OMHKNCEOJCI = DMLAAAJAFLL as ACPFIEJHGEG;
	}

	public override void DGFCIHCNDKP()
	{
		CALAGKJPPDG = FFNMEJFGEAJ();
	}
}
