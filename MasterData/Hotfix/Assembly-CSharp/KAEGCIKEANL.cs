using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class KAEGCIKEANL : global::OPNHILNJIEI<FONLCLKDGJL>
{
	[CompilerGenerated]
	private sealed class GOKLJBEEENE : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public KAEGCIKEANL _003C_003E4__this;

		public string name;

		public int safeCount;

		public bool toRest;

		public float targetNormalizedTime;

		public Vector3 matchPosition;

		public AnimationCurve easingType;

		public Vector3 matchRotation;

		private bool _003CstartPosInited_003E5__2;

		private Vector3 _003CstartPos_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((uint)checked((sbyte)/*Error near IL_0003: Stack underflow*/) < 7u)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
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
				if ((uint)checked((sbyte)/*Error near IL_0003: Stack underflow*/) < 7u)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public GOKLJBEEENE(int _003C_003E1__state)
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
			KAEGCIKEANL kAEGCIKEANL = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				goto IL_004a;
			case 1:
				_003C_003E1__state = -1;
				goto IL_004a;
			case 2:
				_003C_003E1__state = -1;
				goto IL_00e4;
			case 3:
				_003C_003E1__state = -1;
				goto IL_0260;
			case 4:
				{
					_003C_003E1__state = -1;
					goto IL_033a;
				}
				IL_004a:
				if (kAEGCIKEANL.LFPPIPOANDF.MJHNAKGINED(name))
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				kAEGCIKEANL.LFPPIPOANDF.CIAEDPEJOJI("MoveOverCover");
				kAEGCIKEANL.LFPPIPOANDF.Update();
				goto IL_00e4;
				IL_00e4:
				if (!kAEGCIKEANL.LFPPIPOANDF.MJHNAKGINED(name) && safeCount > 0)
				{
					if (kAEGCIKEANL.LFPPIPOANDF.OIGOFJGGCIM())
					{
						if (kAEGCIKEANL.LFPPIPOANDF.DJPCDDEDMMM().IsName(name))
						{
							goto IL_0101;
						}
						safeCount--;
					}
					else
					{
						safeCount--;
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				goto IL_0101;
				IL_0260:
				if (kAEGCIKEANL.LFPPIPOANDF.OIGOFJGGCIM())
				{
					AnimatorStateInfo animatorStateInfo = kAEGCIKEANL.LFPPIPOANDF.DJPCDDEDMMM();
					if (animatorStateInfo.IsName(name))
					{
						float num2 = animatorStateInfo.normalizedTime / targetNormalizedTime;
						if (num2 > 0f && num2 <= 1f)
						{
							if (!_003CstartPosInited_003E5__2)
							{
								_003CstartPosInited_003E5__2 = true;
								_003CstartPos_003E5__3 = kAEGCIKEANL.JOPHHGNACBO.BMPKMJAHGJB;
							}
							kAEGCIKEANL.JOPHHGNACBO.BMPKMJAHGJB = Vector3.Lerp(_003CstartPos_003E5__3, matchPosition, easingType.Evaluate(num2));
							kAEGCIKEANL.JOPHHGNACBO.KEDKDBNFCJF = Vector3.Slerp(kAEGCIKEANL.JOPHHGNACBO.KEDKDBNFCJF, matchRotation, num2);
						}
						_003C_003E2__current = null;
						_003C_003E1__state = 3;
						return true;
					}
				}
				goto IL_033a;
				IL_0101:
				if (safeCount <= 0)
				{
					UnityEngine.Debug.LogError($"frame-<color={DebugCenter.PCJGPPIKIKM(Time.frameCount)}>{Time.frameCount}</color> {name}动画出现预期外错误，容错跳过动画结束等待 当前信息 {kAEGCIKEANL.LFPPIPOANDF}", kAEGCIKEANL.JOPHHGNACBO.JLJJLHALGAD);
					break;
				}
				_003CstartPosInited_003E5__2 = false;
				if (toRest)
				{
					kAEGCIKEANL.GFKBKBMMPCO.GIHKAGKCKEL.NHPOFICHDFB(kAEGCIKEANL.GFKBKBMMPCO.GLIINMBDFHA);
				}
				_003CstartPos_003E5__3 = kAEGCIKEANL.JOPHHGNACBO.BMPKMJAHGJB;
				goto IL_0260;
				IL_033a:
				if (kAEGCIKEANL.LFPPIPOANDF.MJHNAKGINED(name) && !kAEGCIKEANL.LFPPIPOANDF.OIGOFJGGCIM())
				{
					float num3 = kAEGCIKEANL.LFPPIPOANDF.KANFNBPGIFB().normalizedTime / targetNormalizedTime;
					if (num3 > 0f && num3 <= 1f)
					{
						if (!_003CstartPosInited_003E5__2)
						{
							_003CstartPosInited_003E5__2 = true;
							_003CstartPos_003E5__3 = kAEGCIKEANL.JOPHHGNACBO.BMPKMJAHGJB;
						}
						kAEGCIKEANL.JOPHHGNACBO.BMPKMJAHGJB = Vector3.Lerp(_003CstartPos_003E5__3, matchPosition, easingType.Evaluate(num3));
						kAEGCIKEANL.JOPHHGNACBO.KEDKDBNFCJF = Vector3.Slerp(kAEGCIKEANL.JOPHHGNACBO.KEDKDBNFCJF, matchRotation, num3);
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 4;
					return true;
				}
				_003CstartPos_003E5__3 = default;
				break;
			}
			kAEGCIKEANL.MHIOJJOMPLN();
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

	private Vector3 FACKOIGGIED;

	private Vector3 KEDHCOONNDF;

	private float EEKADANACJE;

	protected override void CPBMNOHGBKN()
	{
		LFPPIPOANDF.HOFNHGOGACB("IsTabbing", IMBDBDFDNLH: false);
		if (JOPHHGNACBO.CIENNEBFEHB != null && JOPHHGNACBO.CIENNEBFEHB.BHGIFGCCKJL && JOPHHGNACBO.LHMFELNJBPH != null)
		{
			JOPHHGNACBO.LHMFELNJBPH.JLDODGDMNFG(EEKADANACJE);
		}
		if (GFKBKBMMPCO.CIHOBLAFLGL != null)
		{
			OGAHJJLDFAI.BEPDNMEENHG(GFKBKBMMPCO.CIHOBLAFLGL);
		}
		LFPPIPOANDF.AJCJJBBPHFH("_LastStatus", 0);
	}

	[IteratorStateMachine(typeof(GOKLJBEEENE))]
	protected IEnumerator MNFDOBABHEH(string LOFOELMBDBM, int CNIFMIEAJAD, float CJCHKBKKFEO, Vector3 DAEIKFCDMND, Vector3 EHFPPKLDNLO, bool DGFAFLCKPBM, AnimationCurve HNPGOLMJMEE)
	{
		//yield-return decompiler failed: Could not find currentField
		return new GOKLJBEEENE(0)
		{
			_003C_003E4__this = this,
			name = LOFOELMBDBM,
			safeCount = CNIFMIEAJAD,
			targetNormalizedTime = CJCHKBKKFEO,
			matchPosition = DAEIKFCDMND,
			matchRotation = EHFPPKLDNLO,
			toRest = DGFAFLCKPBM,
			easingType = HNPGOLMJMEE
		};
	}

	protected override void HEDCNIKFCDC()
	{
		if (JOPHHGNACBO.CIENNEBFEHB != null && JOPHHGNACBO.CIENNEBFEHB.BHGIFGCCKJL && JOPHHGNACBO.LHMFELNJBPH != null)
		{
			EEKADANACJE = JOPHHGNACBO.LHMFELNJBPH.BDNNBDCCHAJ;
			JOPHHGNACBO.LHMFELNJBPH.JLDODGDMNFG(0f);
		}
		if (GFKBKBMMPCO.DGFKBOADKAA != null)
		{
			DNJBEJGCEKM dNJBEJGCEKM = new DNJBEJGCEKM(221010u, OGAHJJLDFAI);
			dNJBEJGCEKM.HPBNKJPDKIC("CameraArgs", (object)GFKBKBMMPCO.DGFKBOADKAA);
			Singleton<MessageSystemEx>.Instance.SendMessage(dNJBEJGCEKM);
		}
		LFPPIPOANDF.HOFNHGOGACB("IsTabbing", IMBDBDFDNLH: true);
		KEDHCOONNDF = (GFKBKBMMPCO.CIHOBLAFLGL.DNDDFBCEICN + GFKBKBMMPCO.GKAJGGPDEPI.DNDDFBCEICN) * 0.5f;
		FACKOIGGIED = GFKBKBMMPCO.CIHOBLAFLGL.DNDDFBCEICN - GFKBKBMMPCO.GKAJGGPDEPI.DNDDFBCEICN;
		if (GFKBKBMMPCO.GEGKJDDOPPK && GFKBKBMMPCO.GLIINMBDFHA != null)
		{
			LFPPIPOANDF.AJCJJBBPHFH("_MoveOverCoverStatus", GFKBKBMMPCO.GLIINMBDFHA.AIEFNGJIHOA ? 1 : 2);
			string lOFOELMBDBM = (GFKBKBMMPCO.GLIINMBDFHA.AIEFNGJIHOA ? EGKLCIMIGDP.NCKJMBBKBOL.MoveOverCover_L.ToString() : EGKLCIMIGDP.NCKJMBBKBOL.MoveOverCover_R.ToString());
			IKHAPCFFJFC(MNFDOBABHEH(lOFOELMBDBM, 200, JOPHHGNACBO.KHEOJPKDDPJ.TabbingMatchEndNormalizedTime, KEDHCOONNDF, FACKOIGGIED, DGFAFLCKPBM: true, JOPHHGNACBO.KHEOJPKDDPJ.TabbingMatchCurve), ABNJEPNAJDH: true);
		}
		else
		{
			string lOFOELMBDBM2 = EGKLCIMIGDP.NCKJMBBKBOL.MoveOverCover.ToString();
			LFPPIPOANDF.AJCJJBBPHFH("_MoveOverCoverStatus", 0);
			IKHAPCFFJFC(MNFDOBABHEH(lOFOELMBDBM2, 200, JOPHHGNACBO.KHEOJPKDDPJ.TabbingMatchEndNormalizedTime, KEDHCOONNDF, FACKOIGGIED, DGFAFLCKPBM: false, JOPHHGNACBO.KHEOJPKDDPJ.TabbingMatchCurve), ABNJEPNAJDH: true);
		}
	}
}
