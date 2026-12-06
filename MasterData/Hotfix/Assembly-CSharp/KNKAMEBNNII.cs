using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.FixedMath;
using GF2.Message;
using UnityEngine;

public class KNKAMEBNNII : global::OPNHILNJIEI<IMGMOOIBFEE>
{
	[CompilerGenerated]
	private sealed class DLGNKINKMLL : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public KNKAMEBNNII _003C_003E4__this;

		public string name;

		public int safeCount;

		public Vector3 matchRotation;

		public float startNormalizedTime;

		public float targetNormalizedTime;

		public Vector3 matchPosition;

		private bool _003CfinalMatch_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Expected Obj, but got Unknown
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Expected Obj, but got Unknown
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public DLGNKINKMLL(int _003C_003E1__state)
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
			KNKAMEBNNII kNKAMEBNNII = _003C_003E4__this;
			float num2;
			bool flag;
			float normalizedTime;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				goto IL_008e;
			case 1:
				_003C_003E1__state = -1;
				goto IL_008e;
			case 2:
				{
					_003C_003E1__state = -1;
					goto IL_011d;
				}
				IL_008e:
				if (!kNKAMEBNNII.LFPPIPOANDF.MJHNAKGINED(name) && safeCount > 0)
				{
					if (kNKAMEBNNII.LFPPIPOANDF.OIGOFJGGCIM())
					{
						if (kNKAMEBNNII.LFPPIPOANDF.DJPCDDEDMMM().IsName(name))
						{
							goto IL_00ab;
						}
						safeCount--;
					}
					else
					{
						safeCount--;
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_00ab;
				IL_0196:
				num2 = (normalizedTime - startNormalizedTime) / (targetNormalizedTime - startNormalizedTime);
				if (!_003CfinalMatch_003E5__2 && num2 > 0f)
				{
					if (num2 <= 1f)
					{
						Vector3 iMBDBDFDNLH = Vector3.Lerp(kNKAMEBNNII.JOPHHGNACBO.BMPKMJAHGJB, matchPosition, num2);
						iMBDBDFDNLH.y = kNKAMEBNNII.JOPHHGNACBO.BMPKMJAHGJB.y;
						kNKAMEBNNII.JOPHHGNACBO.BMPKMJAHGJB = iMBDBDFDNLH;
						kNKAMEBNNII.JOPHHGNACBO.KEDKDBNFCJF = Vector3.Slerp(kNKAMEBNNII.JOPHHGNACBO.KEDKDBNFCJF, matchRotation, num2);
					}
					else
					{
						kNKAMEBNNII.JDABHHFGDOP(matchPosition, matchRotation);
						_003CfinalMatch_003E5__2 = true;
					}
				}
				kNKAMEBNNII.GFKBKBMMPCO.EDIHDDEOMGA = true;
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
				IL_00ab:
				if (safeCount <= 0)
				{
					UnityEngine.Debug.LogError($"frame-<color={DebugCenter.PCJGPPIKIKM(Time.frameCount)}>{Time.frameCount}</color> {name}动画出现预期外错误，容错跳过动画结束等待 当前信息 {kNKAMEBNNII.LFPPIPOANDF}", kNKAMEBNNII.JOPHHGNACBO.JLJJLHALGAD);
					break;
				}
				matchRotation = matchRotation.normalized;
				_003CfinalMatch_003E5__2 = false;
				goto IL_011d;
				IL_011d:
				flag = kNKAMEBNNII.LFPPIPOANDF.OIGOFJGGCIM();
				normalizedTime = 0f;
				if (kNKAMEBNNII.LFPPIPOANDF.MJHNAKGINED(name))
				{
					if (!flag)
					{
						normalizedTime = kNKAMEBNNII.LFPPIPOANDF.KANFNBPGIFB().normalizedTime;
						goto IL_0196;
					}
				}
				else if (flag)
				{
					AnimatorStateInfo animatorStateInfo = kNKAMEBNNII.LFPPIPOANDF.DJPCDDEDMMM();
					if (animatorStateInfo.IsName(name))
					{
						normalizedTime = animatorStateInfo.normalizedTime;
						goto IL_0196;
					}
				}
				if (!_003CfinalMatch_003E5__2)
				{
					kNKAMEBNNII.JDABHHFGDOP(matchPosition, matchRotation);
				}
				break;
			}
			kNKAMEBNNII.MHIOJJOMPLN();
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

	[CompilerGenerated]
	private sealed class DPCDLBEKJAI : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public KNKAMEBNNII _003C_003E4__this;

		public Vector3 matchRotation;

		public string name;

		public int matchFrameIndex;

		public int safeCount;

		public Vector3 matchPosition;

		private Vector3 _003CstartPosition_003E5__2;

		private Vector3 _003CstartRotation_003E5__3;

		private float _003CtargetNormalizedTime_003E5__4;

		private bool _003Cinited_003E5__5;

		private bool _003CfinalMatch_003E5__6;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Expected Obj, but got I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Expected Obj, but got I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public DPCDLBEKJAI(int _003C_003E1__state)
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
			KNKAMEBNNII kNKAMEBNNII = _003C_003E4__this;
			bool flag;
			float num2;
			float num3;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003CstartPosition_003E5__2 = kNKAMEBNNII.JOPHHGNACBO.BMPKMJAHGJB;
				_003CstartRotation_003E5__3 = kNKAMEBNNII.JOPHHGNACBO.KEDKDBNFCJF;
				_003CtargetNormalizedTime_003E5__4 = 0.3f;
				matchRotation = matchRotation.normalized;
				_003Cinited_003E5__5 = false;
				goto IL_0128;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0128;
			case 2:
				{
					_003C_003E1__state = -1;
					goto IL_0269;
				}
				IL_0128:
				if (!kNKAMEBNNII.LFPPIPOANDF.MJHNAKGINED(name) && safeCount > 0)
				{
					if (kNKAMEBNNII.LFPPIPOANDF.OIGOFJGGCIM())
					{
						AnimatorStateInfo animatorStateInfo = kNKAMEBNNII.LFPPIPOANDF.DJPCDDEDMMM();
						if (animatorStateInfo.IsName(name))
						{
							_003CstartPosition_003E5__2 = kNKAMEBNNII.JOPHHGNACBO.BMPKMJAHGJB;
							_003CstartRotation_003E5__3 = kNKAMEBNNII.JOPHHGNACBO.KEDKDBNFCJF.normalized;
							_003CtargetNormalizedTime_003E5__4 = (float)matchFrameIndex / (60f * animatorStateInfo.length);
							_003Cinited_003E5__5 = true;
							goto IL_0148;
						}
						safeCount--;
					}
					else
					{
						safeCount--;
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_0148;
				IL_0269:
				flag = kNKAMEBNNII.LFPPIPOANDF.OIGOFJGGCIM();
				num2 = 0f;
				if (kNKAMEBNNII.LFPPIPOANDF.MJHNAKGINED(name))
				{
					if (!flag)
					{
						num2 = kNKAMEBNNII.LFPPIPOANDF.KANFNBPGIFB().normalizedTime;
						goto IL_02e2;
					}
				}
				else if (flag)
				{
					AnimatorStateInfo animatorStateInfo2 = kNKAMEBNNII.LFPPIPOANDF.DJPCDDEDMMM();
					if (animatorStateInfo2.IsName(name))
					{
						num2 = animatorStateInfo2.normalizedTime;
						goto IL_02e2;
					}
				}
				if (!_003CfinalMatch_003E5__6)
				{
					kNKAMEBNNII.JDABHHFGDOP(matchPosition, matchRotation);
				}
				break;
				IL_0148:
				if (safeCount <= 0)
				{
					UnityEngine.Debug.LogError($"frame-<color={DebugCenter.PCJGPPIKIKM(Time.frameCount)}>{Time.frameCount}</color> {name}动画出现预期外错误，容错跳过动画结束等待 当前信息 {kNKAMEBNNII.LFPPIPOANDF}", kNKAMEBNNII.JOPHHGNACBO.JLJJLHALGAD);
					break;
				}
				if (!_003Cinited_003E5__5)
				{
					_003CstartPosition_003E5__2 = kNKAMEBNNII.JOPHHGNACBO.BMPKMJAHGJB;
					_003CstartRotation_003E5__3 = kNKAMEBNNII.JOPHHGNACBO.KEDKDBNFCJF.normalized;
					if (kNKAMEBNNII.LFPPIPOANDF.MJHNAKGINED(name))
					{
						AnimatorStateInfo animatorStateInfo3 = kNKAMEBNNII.LFPPIPOANDF.KANFNBPGIFB();
						_003CtargetNormalizedTime_003E5__4 = (float)matchFrameIndex / (60f * animatorStateInfo3.length);
					}
					else
					{
						UnityEngine.Debug.LogError($"frame-<color={DebugCenter.PCJGPPIKIKM(Time.frameCount)}>{Time.frameCount}</color> {name}动画出现预期外状态， 当前信息 {kNKAMEBNNII.LFPPIPOANDF}", kNKAMEBNNII.JOPHHGNACBO.JLJJLHALGAD);
					}
				}
				_003CfinalMatch_003E5__6 = false;
				goto IL_0269;
				IL_02e2:
				num3 = num2 / _003CtargetNormalizedTime_003E5__4;
				if (num3 <= 1f)
				{
					Vector3 iMBDBDFDNLH = Vector3.Lerp(_003CstartPosition_003E5__2, matchPosition, num3);
					iMBDBDFDNLH.y = kNKAMEBNNII.JOPHHGNACBO.BMPKMJAHGJB.y;
					kNKAMEBNNII.JOPHHGNACBO.BMPKMJAHGJB = iMBDBDFDNLH;
					kNKAMEBNNII.JOPHHGNACBO.KEDKDBNFCJF = Vector3.Slerp(_003CstartRotation_003E5__3, matchRotation, num3);
				}
				else if (!_003CfinalMatch_003E5__6)
				{
					kNKAMEBNNII.JDABHHFGDOP(matchPosition, matchRotation);
					_003CfinalMatch_003E5__6 = true;
				}
				if (Mathf.Abs(kNKAMEBNNII.GFKBKBMMPCO.NOKABCIEPAB.DNDDFBCEICN.z - kNKAMEBNNII.JOPHHGNACBO.BMPKMJAHGJB.z) < 0.1f)
				{
					kNKAMEBNNII.GFKBKBMMPCO.EDIHDDEOMGA = true;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			}
			kNKAMEBNNII.MHIOJJOMPLN();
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

	private float EEKADANACJE;

	[IteratorStateMachine(typeof(DPCDLBEKJAI))]
	protected IEnumerator AAGNHLKKJEB(string LOFOELMBDBM, int CNIFMIEAJAD, Vector3 DAEIKFCDMND, int AMJGNAKBMMD, Vector3 EHFPPKLDNLO)
	{
		//yield-return decompiler failed: Could not find currentField
		return new DPCDLBEKJAI(0)
		{
			_003C_003E4__this = this,
			name = LOFOELMBDBM,
			safeCount = CNIFMIEAJAD,
			matchPosition = DAEIKFCDMND,
			matchFrameIndex = AMJGNAKBMMD,
			matchRotation = EHFPPKLDNLO
		};
	}

	[IteratorStateMachine(typeof(DLGNKINKMLL))]
	protected IEnumerator CHLCBGADBID(string LOFOELMBDBM, int CNIFMIEAJAD, Vector3 DAEIKFCDMND, Vector3 EHFPPKLDNLO, float FNGHNCOLEOK, float CJCHKBKKFEO)
	{
		//yield-return decompiler failed: Could not find currentField
		return new DLGNKINKMLL(0)
		{
			_003C_003E4__this = this,
			name = LOFOELMBDBM,
			safeCount = CNIFMIEAJAD,
			matchPosition = DAEIKFCDMND,
			matchRotation = EHFPPKLDNLO,
			startNormalizedTime = FNGHNCOLEOK,
			targetNormalizedTime = CJCHKBKKFEO
		};
	}

	private void JDABHHFGDOP(Vector3 DAEIKFCDMND, Vector3 EHFPPKLDNLO)
	{
		Vector3 iMBDBDFDNLH = DAEIKFCDMND;
		iMBDBDFDNLH.y = JOPHHGNACBO.BMPKMJAHGJB.y;
		if (GFKBKBMMPCO.NOKABCIEPAB.PDJKLHDPGMC == GFKBKBMMPCO.OGCNGGFPIIO.PDJKLHDPGMC)
		{
			iMBDBDFDNLH.z = DAEIKFCDMND.z;
			iMBDBDFDNLH.x = JOPHHGNACBO.BMPKMJAHGJB.x;
			if (Math.Abs(iMBDBDFDNLH.x - GFKBKBMMPCO.OGCNGGFPIIO.DNDDFBCEICN.x) < Math.Abs(DAEIKFCDMND.x - GFKBKBMMPCO.OGCNGGFPIIO.DNDDFBCEICN.x))
			{
				iMBDBDFDNLH.x = DAEIKFCDMND.x;
			}
		}
		else
		{
			iMBDBDFDNLH.x = DAEIKFCDMND.x;
			iMBDBDFDNLH.z = JOPHHGNACBO.BMPKMJAHGJB.z;
			if (Math.Abs(iMBDBDFDNLH.z - GFKBKBMMPCO.OGCNGGFPIIO.DNDDFBCEICN.z) < Math.Abs(DAEIKFCDMND.z - GFKBKBMMPCO.OGCNGGFPIIO.DNDDFBCEICN.z))
			{
				iMBDBDFDNLH.z = DAEIKFCDMND.z;
			}
		}
		JOPHHGNACBO.BMPKMJAHGJB = iMBDBDFDNLH;
		JOPHHGNACBO.KEDKDBNFCJF = EHFPPKLDNLO;
	}

	protected override void CPBMNOHGBKN()
	{
		LFPPIPOANDF.HOFNHGOGACB("IsClimb", IMBDBDFDNLH: false);
		if (GFKBKBMMPCO.NOKABCIEPAB != null)
		{
			OGAHJJLDFAI.BEPDNMEENHG(GFKBKBMMPCO.NOKABCIEPAB);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(221036u, OGAHJJLDFAI, GFKBKBMMPCO.CEBLNJAOLOK);
		if (JOPHHGNACBO.CIENNEBFEHB.BHGIFGCCKJL && JOPHHGNACBO.LHMFELNJBPH != null)
		{
			JOPHHGNACBO.LHMFELNJBPH.JLDODGDMNFG(EEKADANACJE);
		}
		LFPPIPOANDF.AJCJJBBPHFH("_LastStatus", 0);
	}

	protected override void HEDCNIKFCDC()
	{
		if (JOPHHGNACBO.CIENNEBFEHB.BHGIFGCCKJL && JOPHHGNACBO.LHMFELNJBPH != null)
		{
			EEKADANACJE = JOPHHGNACBO.LHMFELNJBPH.BDNNBDCCHAJ;
			JOPHHGNACBO.LHMFELNJBPH.JLDODGDMNFG(0f);
		}
		_ = JOPHHGNACBO.KEDKDBNFCJF;
		Vector3 normalized = (GFKBKBMMPCO.NOKABCIEPAB.FIKBKOKEOIB - GFKBKBMMPCO.OGCNGGFPIIO.FIKBKOKEOIB).normalized;
		bool flag = false;
		string lOFOELMBDBM;
		if (fix64.FNCJFNAMCBH(GFKBKBMMPCO.OGCNGGFPIIO.KLCPEBDGJAM, GFKBKBMMPCO.NOKABCIEPAB.KLCPEBDGJAM))
		{
			LFPPIPOANDF.EHMDJBPDNHP("Climb");
			LFPPIPOANDF.CIAEDPEJOJI("ClimbDown");
			LFPPIPOANDF.Update();
			lOFOELMBDBM = EGKLCIMIGDP.NCKJMBBKBOL.ClimbDown.ToString();
			flag = false;
		}
		else
		{
			if (!fix64.GJFPPBMKEJA(GFKBKBMMPCO.OGCNGGFPIIO.KLCPEBDGJAM, GFKBKBMMPCO.NOKABCIEPAB.KLCPEBDGJAM))
			{
				UnityEngine.Debug.LogError("试图攀爬但是相对高度不符预期");
				MHIOJJOMPLN();
				return;
			}
			LFPPIPOANDF.CIAEDPEJOJI("Climb");
			LFPPIPOANDF.EHMDJBPDNHP("ClimbDown");
			LFPPIPOANDF.Update();
			lOFOELMBDBM = EGKLCIMIGDP.NCKJMBBKBOL.ClimbUp.ToString();
			flag = true;
		}
		LFPPIPOANDF.HOFNHGOGACB("IsClimb", IMBDBDFDNLH: true);
		if (GFKBKBMMPCO.DGFKBOADKAA != null && GFKBKBMMPCO.GIHKAGKCKEL is HCMEGELGGDA kLEKEKBHFIK)
		{
			DNJBEJGCEKM dNJBEJGCEKM = new DNJBEJGCEKM(221035u, kLEKEKBHFIK, flag);
			dNJBEJGCEKM.HPBNKJPDKIC("CameraArgs", (object)GFKBKBMMPCO.DGFKBOADKAA);
			dNJBEJGCEKM.HPBNKJPDKIC("ClimbPosition", (object)GFKBKBMMPCO.OGCNGGFPIIO.DNDDFBCEICN);
			dNJBEJGCEKM.HPBNKJPDKIC("ClimbForward", (object)normalized);
			Singleton<MessageSystemEx>.Instance.SendMessage(dNJBEJGCEKM);
		}
		if (flag)
		{
			Vector3 dAEIKFCDMND = GFKBKBMMPCO.OGCNGGFPIIO.DNDDFBCEICN + normalized * JOPHHGNACBO.KHEOJPKDDPJ.ENKHEDFMEMH();
			IKHAPCFFJFC(AAGNHLKKJEB(lOFOELMBDBM, 200, dAEIKFCDMND, (int)JOPHHGNACBO.KHEOJPKDDPJ.ClimbUpMatchFrameIndex, normalized), ABNJEPNAJDH: true);
		}
		else
		{
			Vector3 dAEIKFCDMND2 = GFKBKBMMPCO.OGCNGGFPIIO.DNDDFBCEICN + normalized * JOPHHGNACBO.KHEOJPKDDPJ.BCKANLHAOPK();
			IKHAPCFFJFC(CHLCBGADBID(lOFOELMBDBM, 200, dAEIKFCDMND2, normalized, 0.2f, 0.3f), ABNJEPNAJDH: true);
		}
	}
}
