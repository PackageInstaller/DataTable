using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class BMOCOEFLPMB : IJNDCEELCJK
{
	[CompilerGenerated]
	private sealed class CLJMHEEBDHB : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public BMOCOEFLPMB _003C_003E4__this;

		public string[] chargeEndStateNames;

		private NCNLJOAEJGK _003CstopGrid_003E5__2;

		private Vector3 _003CtargetPos_003E5__3;

		private Vector3 _003CstartPos_003E5__4;

		private float _003CtotalDis_003E5__5;

		private float _003Coffset_003E5__6;

		private Quaternion _003CcurrentRotation_003E5__7;

		private Quaternion _003CtargetRotation_003E5__8;

		private bool _003CenterChargeEndState_003E5__9;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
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
				/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
			}
		}

		[DebuggerHidden]
		public CLJMHEEBDHB(int _003C_003E1__state)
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
			BMOCOEFLPMB bMOCOEFLPMB = _003C_003E4__this;
			float t;
			Vector3 iMBDBDFDNLH;
			float normalizedTime;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				PJMCJFAEDFP pJMCJFAEDFP = bMOCOEFLPMB.PEIMNEINELE.JINMJKMEGOE.HEKPCLACADD(bMOCOEFLPMB.PJFNKIAKJFB);
				_003CstopGrid_003E5__2 = pJMCJFAEDFP.EFNOKNLJFLE(bMOCOEFLPMB.KLABIGFDHKN);
				NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(bMOCOEFLPMB.PJFNKIAKJFB.BHHDFGNPJGE.GPNEDNDNELJ);
				if (bMOCOEFLPMB.PJFNKIAKJFB.BHHDFGNPJGE.GPNEDNDNELJ != bMOCOEFLPMB.KLABIGFDHKN)
				{
					List<NCNLJOAEJGK> cJGGMGEDAPJ = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
					KOBEGALEFEO.HGLNIKEDBPL(bMOCOEFLPMB.PJFNKIAKJFB.BHHDFGNPJGE, _003CstopGrid_003E5__2, (int)bMOCOEFLPMB.PJFNKIAKJFB.AENAHKGIEBP, cJGGMGEDAPJ, pJMCJFAEDFP);
					_003CtargetPos_003E5__3 = _003CstopGrid_003E5__2.DNDDFBCEICN;
					_003CstartPos_003E5__4 = nCNLJOAEJGK.DNDDFBCEICN;
					Vector3 vector = _003CtargetPos_003E5__3 - _003CstartPos_003E5__4;
					vector.y = 0f;
					_003CtotalDis_003E5__5 = vector.magnitude;
					bMOCOEFLPMB.PJFNKIAKJFB.JEMOHMDKCNI.MBBACMGANGM = Quaternion.LookRotation(vector.normalized);
					_003Coffset_003E5__6 = 0f;
					goto IL_0129;
				}
				bMOCOEFLPMB.LFPPIPOANDF.CIAEDPEJOJI("MoveSkillStop");
				goto IL_0434;
			}
			case 1:
				_003C_003E1__state = -1;
				goto IL_0129;
			case 2:
				_003C_003E1__state = -1;
				goto IL_02ec;
			case 3:
				_003C_003E1__state = -1;
				goto IL_0434;
			case 4:
				{
					_003C_003E1__state = -1;
					break;
				}
				IL_0434:
				bMOCOEFLPMB.PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB = _003CstopGrid_003E5__2.DNDDFBCEICN;
				if (bMOCOEFLPMB.IBIGLPJKNED(chargeEndStateNames))
				{
					bMOCOEFLPMB.GNNNEEMHGBN?.FJJBBJKDPJJ();
					bMOCOEFLPMB.LFPPIPOANDF.BANHLIMPBEM();
				}
				else if (bMOCOEFLPMB.OBNJLNIFDGK(chargeEndStateNames))
				{
					bMOCOEFLPMB.GNNNEEMHGBN?.GBPLLACHKLN(bMOCOEFLPMB.PJFNKIAKJFB.GPNEDNDNELJ);
					break;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 3;
				return true;
				IL_0129:
				_003Coffset_003E5__6 += Vector3.Distance(bMOCOEFLPMB.PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB, bMOCOEFLPMB.OIPKGLJJGCO);
				t = Mathf.Clamp01(_003Coffset_003E5__6 / _003CtotalDis_003E5__5);
				iMBDBDFDNLH = Vector3.Lerp(_003CstartPos_003E5__4, _003CtargetPos_003E5__3, t);
				if (_003Coffset_003E5__6 >= _003CtotalDis_003E5__5 - bMOCOEFLPMB.PJFNKIAKJFB.JEMOHMDKCNI.KHEOJPKDDPJ.ChargeStopDistance)
				{
					if (_003Coffset_003E5__6 >= _003CtotalDis_003E5__5)
					{
						float t2 = Mathf.Clamp01((_003CtotalDis_003E5__5 - bMOCOEFLPMB.PJFNKIAKJFB.JEMOHMDKCNI.KHEOJPKDDPJ.ChargeStopDistance) / _003CtotalDis_003E5__5);
						iMBDBDFDNLH = Vector3.Lerp(_003CstartPos_003E5__4, _003CtargetPos_003E5__3, t2);
						bMOCOEFLPMB.PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB = iMBDBDFDNLH;
					}
					else
					{
						bMOCOEFLPMB.PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB = iMBDBDFDNLH;
					}
					_003CstartPos_003E5__4 = (bMOCOEFLPMB.OIPKGLJJGCO = bMOCOEFLPMB.PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB);
					Vector3 vector = bMOCOEFLPMB.CBIJMMCFJHF.AEMIODFJKKJ.BMPKMJAHGJB - _003CtargetPos_003E5__3;
					vector.y = 0f;
					_003CcurrentRotation_003E5__7 = bMOCOEFLPMB.PJFNKIAKJFB.JEMOHMDKCNI.MBBACMGANGM;
					_003CtargetRotation_003E5__8 = Quaternion.LookRotation(vector.normalized);
					bMOCOEFLPMB.LFPPIPOANDF.CIAEDPEJOJI("MoveSkillStop");
					bMOCOEFLPMB.LFPPIPOANDF.Update();
					_003CenterChargeEndState_003E5__9 = false;
					goto IL_02ec;
				}
				bMOCOEFLPMB.PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB = iMBDBDFDNLH;
				bMOCOEFLPMB.GNNNEEMHGBN?.FJJBBJKDPJJ();
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
				IL_02ec:
				normalizedTime = bMOCOEFLPMB.LFPPIPOANDF.BANHLIMPBEM().normalizedTime;
				bMOCOEFLPMB.PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB = Vector3.Lerp(_003CstartPos_003E5__4, _003CtargetPos_003E5__3, normalizedTime);
				bMOCOEFLPMB.PJFNKIAKJFB.JEMOHMDKCNI.MBBACMGANGM = Quaternion.Lerp(_003CcurrentRotation_003E5__7, _003CtargetRotation_003E5__8, normalizedTime);
				if (!bMOCOEFLPMB.OBNJLNIFDGK(EGKLCIMIGDP.IOBAFMILGLH) | _003CenterChargeEndState_003E5__9)
				{
					bMOCOEFLPMB.PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB = _003CtargetPos_003E5__3;
					bMOCOEFLPMB.PJFNKIAKJFB.JEMOHMDKCNI.MBBACMGANGM = _003CtargetRotation_003E5__8;
					bMOCOEFLPMB.GNNNEEMHGBN?.GBPLLACHKLN(bMOCOEFLPMB.PJFNKIAKJFB.GPNEDNDNELJ);
					_003CtargetPos_003E5__3 = default;
					_003CstartPos_003E5__4 = default;
					_003CcurrentRotation_003E5__7 = default;
					_003CtargetRotation_003E5__8 = default;
					break;
				}
				if (bMOCOEFLPMB.OBNJLNIFDGK(chargeEndStateNames))
				{
					_003CenterChargeEndState_003E5__9 = true;
				}
				bMOCOEFLPMB.GNNNEEMHGBN?.FJJBBJKDPJJ();
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			}
			if (bMOCOEFLPMB.OBNJLNIFDGK(chargeEndStateNames) || bMOCOEFLPMB.IBIGLPJKNED(chargeEndStateNames))
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 4;
				return true;
			}
			bMOCOEFLPMB.PJFNKIAKJFB.BEPDNMEENHG(_003CstopGrid_003E5__2);
			bMOCOEFLPMB.PJFNKIAKJFB.DIFFLAMCCHH(_003CstopGrid_003E5__2);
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

	private int LKJLDLHPFJI;

	private MLGCBFDMNPA PEIMNEINELE;

	private OOFOEMGHCEP GNNNEEMHGBN;

	private HCMEGELGGDA PJFNKIAKJFB;

	private GEDOJPFMCMG CBIJMMCFJHF;

	private PJBHFIBBAGC IOOHBEDHGCI;

	private DFGCIEMFOOG LFPPIPOANDF;

	private bool PBANEPGKCKB = true;

	private Vector3 OIPKGLJJGCO;

	private long JIFNNOAPOLK;

	private uint KLABIGFDHKN;

	public void Update()
	{
		OIPKGLJJGCO = PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB;
	}

	public BMOCOEFLPMB(OOFOEMGHCEP BKAAJALFCPE, long FDNLLFPJDHD, long MDGKPNMCALN, uint MJPLIHPICPI, string[] OEHDNDCLGPF = null)
	{
		PEIMNEINELE = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM;
		JIFNNOAPOLK = MDGKPNMCALN;
		GNNNEEMHGBN = BKAAJALFCPE;
		GNNNEEMHGBN.OPPLCFGAMHA();
		string[] oEHDNDCLGPF = OEHDNDCLGPF ?? EGKLCIMIGDP.DMPJACPNMIP;
		IOOHBEDHGCI = new PJBHFIBBAGC(OLHMHKLOCGD(oEHDNDCLGPF));
		PJFNKIAKJFB = PEIMNEINELE.DKOAFMOOAJI.EPNMLFLMPJF(FDNLLFPJDHD);
		KLABIGFDHKN = ((MJPLIHPICPI == 0) ? PJFNKIAKJFB.BHHDFGNPJGE.GPNEDNDNELJ : MJPLIHPICPI);
		CBIJMMCFJHF = PEIMNEINELE.DKOAFMOOAJI.FCEHIPINJJN(MDGKPNMCALN);
		LFPPIPOANDF = PJFNKIAKJFB.JEMOHMDKCNI.PPLFOJFOEFD;
		OIPKGLJJGCO = PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB;
		PBANEPGKCKB = false;
	}

	public void KBIEPEIGKDF()
	{
		if (IOOHBEDHGCI != null && !IOOHBEDHGCI.Update())
		{
			IOOHBEDHGCI = null;
			PBANEPGKCKB = true;
		}
	}

	private bool OBNJLNIFDGK(string[] EHDELBALJKJ, int DBCJOJGIAGB = 0)
	{
		foreach (string bJJOMCGHLOM in EHDELBALJKJ)
		{
			if (LFPPIPOANDF.MJHNAKGINED(bJJOMCGHLOM, DBCJOJGIAGB))
			{
				return true;
			}
		}
		return false;
	}

	[IteratorStateMachine(typeof(CLJMHEEBDHB))]
	private IEnumerator OLHMHKLOCGD(string[] OEHDNDCLGPF)
	{
		//yield-return decompiler failed: Could not find currentField
		return new CLJMHEEBDHB(0)
		{
			_003C_003E4__this = this,
			chargeEndStateNames = OEHDNDCLGPF
		};
	}

	public bool CHBHOPHEGHL()
	{
		return PBANEPGKCKB;
	}

	private bool IBIGLPJKNED(string[] EHDELBALJKJ, int DBCJOJGIAGB = 0)
	{
		foreach (string bJJOMCGHLOM in EHDELBALJKJ)
		{
			if (LFPPIPOANDF.KFIFKKDFINP(bJJOMCGHLOM, DBCJOJGIAGB))
			{
				return true;
			}
		}
		return false;
	}
}
