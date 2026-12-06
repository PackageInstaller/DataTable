using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CPCJKNDFFEM : global::OPNHILNJIEI<LLEPKNAFIDD>
{
	[CompilerGenerated]
	private sealed class EOJGHNALHFC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CPCJKNDFFEM _003C_003E4__this;

		public int safeCount;

		public string trigger;

		public float matchStartNormalizedTime;

		public float matchEndNormalizedTime;

		public Vector3 position;

		public Vector3 forward;

		public string nextStateName;

		private string _003CIdleName_003E5__2;

		private Vector3 _003CstartPosition_003E5__3;

		private Vector3 _003CstartForward_003E5__4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAC*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAC*/;
			}
		}

		[DebuggerHidden]
		public EOJGHNALHFC(int _003C_003E1__state)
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
			CPCJKNDFFEM cPCJKNDFFEM = _003C_003E4__this;
			GLIINMBDFHA gLIINMBDFHA;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003CIdleName_003E5__2 = EGKLCIMIGDP.NCKJMBBKBOL.Idle.ToString();
				bool flag = false;
				if (cPCJKNDFFEM.GFKBKBMMPCO.GLIINMBDFHA != null && ((cPCJKNDFFEM.GFKBKBMMPCO.GLIINMBDFHA.MOBOMJOGPIK.FLCALEBFJAH && cPCJKNDFFEM.LFPPIPOANDF.MJHNAKGINED(EGKLCIMIGDP.NCKJMBBKBOL.LowCoverIdle.ToString())) || (cPCJKNDFFEM.GFKBKBMMPCO.GLIINMBDFHA.MOBOMJOGPIK.COOBGELKIEI && cPCJKNDFFEM.LFPPIPOANDF.MJHNAKGINED(EGKLCIMIGDP.NCKJMBBKBOL.HighCoverIdle.ToString()))))
				{
					flag = true;
				}
				if (!flag)
				{
					goto IL_00de;
				}
				goto IL_0109;
			}
			case 1:
				_003C_003E1__state = -1;
				goto IL_00de;
			case 2:
				_003C_003E1__state = -1;
				goto IL_01cf;
			case 3:
				_003C_003E1__state = -1;
				goto IL_0288;
			case 4:
				{
					_003C_003E1__state = -1;
					goto IL_0328;
				}
				IL_0288:
				if (cPCJKNDFFEM.LFPPIPOANDF.MJHNAKGINED(_003CIdleName_003E5__2))
				{
					if (cPCJKNDFFEM.LFPPIPOANDF.OIGOFJGGCIM())
					{
						float t = Mathf.Clamp01((cPCJKNDFFEM.LFPPIPOANDF.DJPCDDEDMMM().normalizedTime - matchStartNormalizedTime) / (matchEndNormalizedTime - matchStartNormalizedTime));
						cPCJKNDFFEM.JOPHHGNACBO.BMPKMJAHGJB = Vector3.Lerp(_003CstartPosition_003E5__3, position, t);
						cPCJKNDFFEM.JOPHHGNACBO.KEDKDBNFCJF = Vector3.Slerp(_003CstartForward_003E5__4, forward, t);
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 3;
					return true;
				}
				goto IL_0328;
				IL_0109:
				if (safeCount <= 0)
				{
					UnityEngine.Debug.LogError($"frame-<color={DebugCenter.PCJGPPIKIKM(Time.frameCount)}>{Time.frameCount}</color> {_003CIdleName_003E5__2}动画出现预期外错误，容错跳过动画结束等待 当前信息 {cPCJKNDFFEM.LFPPIPOANDF}", cPCJKNDFFEM.JOPHHGNACBO.JLJJLHALGAD);
					break;
				}
				gLIINMBDFHA = cPCJKNDFFEM.GFKBKBMMPCO.GLIINMBDFHA;
				if (gLIINMBDFHA != null)
				{
					cPCJKNDFFEM.OGAHJJLDFAI.NHPOFICHDFB(gLIINMBDFHA);
					if (cPCJKNDFFEM.OGAHJJLDFAI.HCNPPNMBPCP == HHICNJACKJF.kStand)
					{
						cPCJKNDFFEM.MHIOJJOMPLN();
						_003C_003E2__current = null;
						_003C_003E1__state = 2;
						return true;
					}
					cPCJKNDFFEM.LFPPIPOANDF.CIAEDPEJOJI(trigger);
					cPCJKNDFFEM.LFPPIPOANDF.Update();
				}
				goto IL_01cf;
				IL_01cf:
				_003CstartPosition_003E5__3 = cPCJKNDFFEM.JOPHHGNACBO.BMPKMJAHGJB;
				_003CstartForward_003E5__4 = cPCJKNDFFEM.JOPHHGNACBO.KEDKDBNFCJF;
				goto IL_0288;
				IL_0328:
				if (cPCJKNDFFEM.LFPPIPOANDF.MJHNAKGINED(nextStateName) && cPCJKNDFFEM.OGAHJJLDFAI.HCNPPNMBPCP != HHICNJACKJF.kStand)
				{
					float t2 = Mathf.Clamp01((cPCJKNDFFEM.LFPPIPOANDF.KANFNBPGIFB().normalizedTime - matchStartNormalizedTime) / (matchEndNormalizedTime - matchStartNormalizedTime));
					cPCJKNDFFEM.JOPHHGNACBO.BMPKMJAHGJB = Vector3.Lerp(_003CstartPosition_003E5__3, position, t2);
					cPCJKNDFFEM.JOPHHGNACBO.KEDKDBNFCJF = Vector3.Slerp(_003CstartForward_003E5__4, forward, t2);
					_003C_003E2__current = null;
					_003C_003E1__state = 4;
					return true;
				}
				_003CstartPosition_003E5__3 = default;
				_003CstartForward_003E5__4 = default;
				break;
				IL_00de:
				if (!cPCJKNDFFEM.LFPPIPOANDF.MJHNAKGINED(_003CIdleName_003E5__2) && safeCount-- > 0)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_0109;
			}
			cPCJKNDFFEM.JOPHHGNACBO.BMPKMJAHGJB = position;
			cPCJKNDFFEM.JOPHHGNACBO.KEDKDBNFCJF = forward;
			cPCJKNDFFEM.MHIOJJOMPLN();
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

	protected virtual void FKFMNOOCBCL()
	{
		if (GFKBKBMMPCO.GLIINMBDFHA.MOBOMJOGPIK.FLCALEBFJAH && OGAHJJLDFAI.HCNPPNMBPCP != HHICNJACKJF.kSquat)
		{
			string cNFABFCBMFH = EGKLCIMIGDP.NCKJMBBKBOL.IdleToLC.ToString();
			float lCMatchStartNormalizedTime = GFKBKBMMPCO.GIHKAGKCKEL.JILALONNJLE.KHEOJPKDDPJ.LCMatchStartNormalizedTime;
			float lCMatchEndNormalizedTime = GFKBKBMMPCO.GIHKAGKCKEL.JILALONNJLE.KHEOJPKDDPJ.LCMatchEndNormalizedTime;
			IKHAPCFFJFC(DLMPJEBIAAM(cNFABFCBMFH, 200, GFKBKBMMPCO.GLIINMBDFHA.EMIPJPODKKC, GFKBKBMMPCO.GLIINMBDFHA.PGBPKIDOLAC, lCMatchStartNormalizedTime, lCMatchEndNormalizedTime, "IdleToCoverIdle"), ABNJEPNAJDH: true);
		}
		else if (GFKBKBMMPCO.GLIINMBDFHA.MOBOMJOGPIK.COOBGELKIEI && OGAHJJLDFAI.HCNPPNMBPCP != HHICNJACKJF.kLean)
		{
			string cNFABFCBMFH = EGKLCIMIGDP.NCKJMBBKBOL.IdleToHC.ToString();
			float lCMatchStartNormalizedTime = GFKBKBMMPCO.GIHKAGKCKEL.JILALONNJLE.KHEOJPKDDPJ.HCMatchStartNormalizedTime;
			float lCMatchEndNormalizedTime = GFKBKBMMPCO.GIHKAGKCKEL.JILALONNJLE.KHEOJPKDDPJ.HCMatchEndNormalizedTime;
			IKHAPCFFJFC(DLMPJEBIAAM(cNFABFCBMFH, 200, GFKBKBMMPCO.GLIINMBDFHA.EMIPJPODKKC, GFKBKBMMPCO.GLIINMBDFHA.PGBPKIDOLAC, lCMatchStartNormalizedTime, lCMatchEndNormalizedTime, "IdleToCoverIdle"), ABNJEPNAJDH: true);
		}
		else
		{
			MHIOJJOMPLN();
		}
	}

	protected override void HPEMFOAJBLD()
	{
		base.HPEMFOAJBLD();
		if (OGAHJJLDFAI.GFBBPOKJGNF != GFBBPOKJGNF.kAlive)
		{
			MHIOJJOMPLN();
		}
	}

	protected override void CPBMNOHGBKN()
	{
	}

	private bool LCNHONFJENJ()
	{
		if (OGAHJJLDFAI.GFBBPOKJGNF != GFBBPOKJGNF.kAlive)
		{
			return false;
		}
		if (GFKBKBMMPCO.GLIINMBDFHA == null || GFKBKBMMPCO.GLIINMBDFHA.MOBOMJOGPIK == null || !GFKBKBMMPCO.GLIINMBDFHA.MOBOMJOGPIK.MAOAIACCANA || GFKBKBMMPCO.GLIINMBDFHA.OOLAJGDDLJA.GPNEDNDNELJ != GFKBKBMMPCO.GIHKAGKCKEL.BHHDFGNPJGE.GPNEDNDNELJ)
		{
			GLIINMBDFHA gLIINMBDFHA = LAPHFPGPNCG.EHBPEOELGEM(GFKBKBMMPCO.NLFNBAOCONH, GFKBKBMMPCO.BONJLMMGMMJ, GFKBKBMMPCO.GIHKAGKCKEL.BHHDFGNPJGE, GFKBKBMMPCO.GIHKAGKCKEL.JILALONNJLE.KEDKDBNFCJF, null, null, GFKBKBMMPCO.GIHKAGKCKEL);
			if (gLIINMBDFHA != null)
			{
				ENCNFDNCNNN eNCNFDNCNNN = GFKBKBMMPCO.GIHKAGKCKEL.JILALONNJLE;
				LAPHFPGPNCG.LKFIODFBJLA(GFKBKBMMPCO.NLFNBAOCONH, GFKBKBMMPCO.BONJLMMGMMJ, gLIINMBDFHA.OOLAJGDDLJA, gLIINMBDFHA.IOFMEMLHHPC, eNCNFDNCNNN.KEDKDBNFCJF, eNCNFDNCNNN.KHEOJPKDDPJ.RoleRadius, out var NKKMGCMFOII, out var PLDOMCMDAKH, eNCNFDNCNNN.KHEOJPKDDPJ.LeaningOffset);
				gLIINMBDFHA.HOCBLFNGGFG(PLDOMCMDAKH, NKKMGCMFOII);
			}
			if (gLIINMBDFHA != null && gLIINMBDFHA.MOBOMJOGPIK != null && gLIINMBDFHA.MOBOMJOGPIK.MAOAIACCANA)
			{
				GFKBKBMMPCO.GLIINMBDFHA = gLIINMBDFHA;
			}
			else
			{
				GFKBKBMMPCO.GLIINMBDFHA = null;
			}
		}
		if (GFKBKBMMPCO.GLIINMBDFHA == null)
		{
			return false;
		}
		return true;
	}

	protected override void HEDCNIKFCDC()
	{
		if (LCNHONFJENJ())
		{
			FKFMNOOCBCL();
		}
		else
		{
			MHIOJJOMPLN();
		}
	}

	[IteratorStateMachine(typeof(EOJGHNALHFC))]
	protected IEnumerator DLMPJEBIAAM(string CNFABFCBMFH, int CNIFMIEAJAD, Vector3 OPADFCOKLIM, Vector3 KJHBGFCCFCE, float HIFOOINEMDM, float MPNGBBECBJG, string MGECHKNIMJO)
	{
		//yield-return decompiler failed: Could not find currentField
		return new EOJGHNALHFC(0)
		{
			_003C_003E4__this = this,
			nextStateName = CNFABFCBMFH,
			safeCount = CNIFMIEAJAD,
			position = OPADFCOKLIM,
			forward = KJHBGFCCFCE,
			matchStartNormalizedTime = HIFOOINEMDM,
			matchEndNormalizedTime = MPNGBBECBJG,
			trigger = MGECHKNIMJO
		};
	}

	public CPCJKNDFFEM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: ldarg 3 (out-of-bounds)*/;
		/*Error near IL_0003: stloc 2 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
