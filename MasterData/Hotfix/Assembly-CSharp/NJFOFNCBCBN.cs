using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class NJFOFNCBCBN : global::OPNHILNJIEI<LCFHLOGPAGA>
{
	[CompilerGenerated]
	private sealed class DLFHNJOKNHK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public NJFOFNCBCBN _003C_003E4__this;

		public string stateName;

		public int safeCount;

		private float _003Clast_y_003E5__2;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ > (int)(*(ushort*)(nint)/*Error near IL_0004: Stack underflow*/))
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
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ > (int)(*(ushort*)(nint)/*Error near IL_0004: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public DLFHNJOKNHK(int _003C_003E1__state)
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
			NJFOFNCBCBN nJFOFNCBCBN = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				nJFOFNCBCBN.LFPPIPOANDF.CIAEDPEJOJI("Fall");
				if (nJFOFNCBCBN.GFKBKBMMPCO.PLKAJAAHIKJ)
				{
					nJFOFNCBCBN.LFPPIPOANDF.HOFNHGOGACB("IsDead", IMBDBDFDNLH: true);
				}
				nJFOFNCBCBN.LFPPIPOANDF.Update();
				goto IL_00c0;
			case 1:
				_003C_003E1__state = -1;
				goto IL_00c0;
			case 2:
				_003C_003E1__state = -1;
				goto IL_01ba;
			case 3:
				{
					_003C_003E1__state = -1;
					goto IL_02b8;
				}
				IL_02b8:
				if (nJFOFNCBCBN.LFPPIPOANDF.MJHNAKGINED(stateName) && !nJFOFNCBCBN.LFPPIPOANDF.OIGOFJGGCIM())
				{
					float normalizedTime = nJFOFNCBCBN.LFPPIPOANDF.KANFNBPGIFB().normalizedTime;
					Vector3 iMBDBDFDNLH = Vector3.Lerp(nJFOFNCBCBN.KBOBFCDBMMI, nJFOFNCBCBN.GFKBKBMMPCO.JGHHIKAGEDC, NMOGGJMEPDP.OEAEKIHOEPM(normalizedTime));
					if (nJFOFNCBCBN.GFKBKBMMPCO.LPOHPCHDPGP)
					{
						iMBDBDFDNLH.y = _003Clast_y_003E5__2 + (nJFOFNCBCBN.JOPHHGNACBO.BMPKMJAHGJB.y - _003Clast_y_003E5__2) * 2f;
						_003Clast_y_003E5__2 = iMBDBDFDNLH.y;
					}
					else
					{
						iMBDBDFDNLH.y = nJFOFNCBCBN.JOPHHGNACBO.BMPKMJAHGJB.y;
					}
					nJFOFNCBCBN.JOPHHGNACBO.BMPKMJAHGJB = iMBDBDFDNLH;
					if (!(normalizedTime > 0.95f))
					{
						_003C_003E2__current = null;
						_003C_003E1__state = 3;
						return true;
					}
				}
				if (nJFOFNCBCBN.GFKBKBMMPCO.PLKAJAAHIKJ)
				{
					nJFOFNCBCBN.MNCENHJJOHA(0f, (float)nJFOFNCBCBN.JOPHHGNACBO.CIENNEBFEHB.GCAPPLMMMCK / 60f);
					nJFOFNCBCBN.OGAHJJLDFAI.NBPJGNPJDCK = true;
				}
				else
				{
					nJFOFNCBCBN.JOPHHGNACBO.BMPKMJAHGJB = nJFOFNCBCBN.GFKBKBMMPCO.JGHHIKAGEDC;
				}
				break;
				IL_00c0:
				if (!nJFOFNCBCBN.LFPPIPOANDF.MJHNAKGINED(stateName) && safeCount > 0 && (!nJFOFNCBCBN.LFPPIPOANDF.OIGOFJGGCIM() || !nJFOFNCBCBN.LFPPIPOANDF.DJPCDDEDMMM().IsName(stateName)))
				{
					safeCount--;
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				if (safeCount <= 0)
				{
					UnityEngine.Debug.LogError($"frame-<color={DebugCenter.PCJGPPIKIKM(Time.frameCount)}>{Time.frameCount}</color> 预期进入{stateName}动画，容错跳过动画结束等待 当前信息 {nJFOFNCBCBN.LFPPIPOANDF}", nJFOFNCBCBN.JOPHHGNACBO.JLJJLHALGAD);
					break;
				}
				goto IL_01ba;
				IL_01ba:
				if (nJFOFNCBCBN.LFPPIPOANDF.OIGOFJGGCIM())
				{
					AnimatorStateInfo animatorStateInfo = nJFOFNCBCBN.LFPPIPOANDF.DJPCDDEDMMM();
					if (animatorStateInfo.IsName(stateName))
					{
						float normalizedTime2 = animatorStateInfo.normalizedTime;
						Vector3 iMBDBDFDNLH2 = Vector3.Lerp(nJFOFNCBCBN.KBOBFCDBMMI, nJFOFNCBCBN.GFKBKBMMPCO.JGHHIKAGEDC, NMOGGJMEPDP.OEAEKIHOEPM(normalizedTime2));
						iMBDBDFDNLH2.y = nJFOFNCBCBN.JOPHHGNACBO.BMPKMJAHGJB.y;
						nJFOFNCBCBN.JOPHHGNACBO.BMPKMJAHGJB = iMBDBDFDNLH2;
						_003C_003E2__current = null;
						_003C_003E1__state = 2;
						return true;
					}
				}
				_003Clast_y_003E5__2 = nJFOFNCBCBN.JOPHHGNACBO.BMPKMJAHGJB.y;
				goto IL_02b8;
			}
			nJFOFNCBCBN.MHIOJJOMPLN();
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

	private Vector3 KBOBFCDBMMI;

	protected override void HPEMFOAJBLD()
	{
		base.HPEMFOAJBLD();
		if (OGAHJJLDFAI.GFBBPOKJGNF != GFBBPOKJGNF.kAlive)
		{
			MHIOJJOMPLN();
		}
	}

	protected override void HEDCNIKFCDC()
	{
		KBOBFCDBMMI = OGAHJJLDFAI.JILALONNJLE.BMPKMJAHGJB;
		Vector3 vector = GFKBKBMMPCO.JGHHIKAGEDC - KBOBFCDBMMI;
		vector.y = 0f;
		OGAHJJLDFAI.JILALONNJLE.KEDKDBNFCJF = -vector;
		GFKBKBMMPCO.HBDJGJCBFJC?.LBDBKENKPGC(NACNOEBLAGK.Fall);
		if (OGAHJJLDFAI is MJDGGFCLNLM { MJKKDIJGFNA: PNPHCOMDJDL.eNone })
		{
			if (GFKBKBMMPCO.PLKAJAAHIKJ)
			{
				LFPPIPOANDF.HOFNHGOGACB("IsDead", IMBDBDFDNLH: true);
				MNCENHJJOHA(0f, (float)JOPHHGNACBO.CIENNEBFEHB.GCAPPLMMMCK / 60f);
				OGAHJJLDFAI.NBPJGNPJDCK = true;
			}
			else
			{
				JOPHHGNACBO.BMPKMJAHGJB = GFKBKBMMPCO.JGHHIKAGEDC;
			}
			MHIOJJOMPLN();
		}
		else
		{
			IKHAPCFFJFC(MNHLPMCDJMM(EGKLCIMIGDP.NCKJMBBKBOL.Fall.ToString(), 200), ABNJEPNAJDH: true);
		}
	}

	protected override void CPBMNOHGBKN()
	{
		GFKBKBMMPCO.HBDJGJCBFJC?.NKIKONFMCMG(NACNOEBLAGK.Fall);
		if (!GFKBKBMMPCO.PLKAJAAHIKJ)
		{
			NCNLJOAEJGK jCMPGFFGENB = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(GFKBKBMMPCO.BHHDFGNPJGE.GPNEDNDNELJ);
			GFKBKBMMPCO.GIHKAGKCKEL.BEPDNMEENHG(jCMPGFFGENB);
			if (GFKBKBMMPCO.GIHKAGKCKEL is HCMEGELGGDA hCMEGELGGDA)
			{
				hCMEGELGGDA.DIFFLAMCCHH(jCMPGFFGENB);
			}
		}
	}

	[IteratorStateMachine(typeof(DLFHNJOKNHK))]
	private IEnumerator MNHLPMCDJMM(string BJJOMCGHLOM, int CNIFMIEAJAD)
	{
		//yield-return decompiler failed: Could not find currentField
		return new DLFHNJOKNHK(0)
		{
			_003C_003E4__this = this,
			stateName = BJJOMCGHLOM,
			safeCount = CNIFMIEAJAD
		};
	}
}
