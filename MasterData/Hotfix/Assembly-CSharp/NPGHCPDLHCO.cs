using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class NPGHCPDLHCO : IJNDCEELCJK
{
	[CompilerGenerated]
	private sealed class INHPLGJIJBL
	{
		public uint curGrid;

		public INHPLGJIJBL()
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

		internal bool LANOCNGFFAL(NCNLJOAEJGK point)
		{
			return point.GPNEDNDNELJ == curGrid;
		}
	}

	[CompilerGenerated]
	private sealed class CLNPLBOPMPA
	{
		public uint curGrid;

		internal bool OHJMDLJLJEI(NCNLJOAEJGK point)
		{
			return point.GPNEDNDNELJ == curGrid;
		}

		public CLNPLBOPMPA()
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
	private sealed class EHBAHAKPAPK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public NPGHCPDLHCO _003C_003E4__this;

		public string[] chargeEndStateNames;

		private NCNLJOAEJGK _003CstopGrid_003E5__2;

		private bool _003CinplaceCharge_003E5__3;

		private float _003CChargeStopScale_003E5__4;

		private List<NCNLJOAEJGK> _003Cpath_003E5__5;

		private int _003ClastIndex_003E5__6;

		private uint _003ClastGrid_003E5__7;

		private Vector3 _003CtargetPos_003E5__8;

		private Vector3 _003CstartPos_003E5__9;

		private float _003CtotalDis_003E5__10;

		private float _003Coffset_003E5__11;

		private bool _003CenterChargeEndState_003E5__12;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				return (object)/*Error near IL_0003: Stack underflow*/;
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
				return (object)/*Error near IL_0003: Stack underflow*/;
			}
		}

		[DebuggerHidden]
		public EHBAHAKPAPK(int _003C_003E1__state)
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
			NPGHCPDLHCO nPGHCPDLHCO = _003C_003E4__this;
			INHPLGJIJBL CS_0024_003C_003E8__locals8;
			float t;
			Vector3 vector2;
			CLNPLBOPMPA CS_0024_003C_003E8__locals9;
			float t3;
			Vector3 vector3;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				PJMCJFAEDFP pJMCJFAEDFP = nPGHCPDLHCO.PEIMNEINELE.JINMJKMEGOE.HEKPCLACADD(nPGHCPDLHCO.PJFNKIAKJFB);
				_003CstopGrid_003E5__2 = pJMCJFAEDFP.EFNOKNLJFLE(nPGHCPDLHCO.FEDDAOIGABO.JPEMOBGHGEJ);
				_003CinplaceCharge_003E5__3 = nPGHCPDLHCO.PJFNKIAKJFB.BHHDFGNPJGE.GPNEDNDNELJ == nPGHCPDLHCO.FEDDAOIGABO.JPEMOBGHGEJ;
				if (!_003CinplaceCharge_003E5__3)
				{
					_003Cpath_003E5__5 = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
					KOBEGALEFEO.HGLNIKEDBPL(nPGHCPDLHCO.PJFNKIAKJFB.BHHDFGNPJGE, _003CstopGrid_003E5__2, (int)nPGHCPDLHCO.PJFNKIAKJFB.AENAHKGIEBP, _003Cpath_003E5__5, pJMCJFAEDFP);
					_003ClastIndex_003E5__6 = 0;
					_003ClastGrid_003E5__7 = _003Cpath_003E5__5.get_Item(_003ClastIndex_003E5__6).GPNEDNDNELJ;
					_003CtargetPos_003E5__8 = _003CstopGrid_003E5__2.DNDDFBCEICN;
					_003CstartPos_003E5__9 = nPGHCPDLHCO.PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB;
					Vector3 vector = _003CtargetPos_003E5__8 - _003CstartPos_003E5__9;
					vector.y = 0f;
					_003CtotalDis_003E5__10 = vector.magnitude;
					nPGHCPDLHCO.PJFNKIAKJFB.JEMOHMDKCNI.KEDKDBNFCJF = (nPGHCPDLHCO.EDKIAFPGMKE ? (-vector.normalized) : vector.normalized);
					_003Coffset_003E5__11 = 0f;
					goto IL_016e;
				}
				nPGHCPDLHCO.LFPPIPOANDF.CIAEDPEJOJI("MoveSkillStop");
				goto IL_05c6;
			}
			case 1:
				_003C_003E1__state = -1;
				goto IL_016e;
			case 2:
				_003C_003E1__state = -1;
				goto IL_03c1;
			case 3:
				_003C_003E1__state = -1;
				goto IL_05c6;
			case 4:
				{
					_003C_003E1__state = -1;
					break;
				}
				IL_016e:
				CS_0024_003C_003E8__locals8 = new INHPLGJIJBL();
				_003Coffset_003E5__11 += Vector3.Distance(nPGHCPDLHCO.PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB, nPGHCPDLHCO.OIPKGLJJGCO);
				t = Mathf.Clamp01(_003Coffset_003E5__11 / _003CtotalDis_003E5__10);
				vector2 = Vector3.Lerp(_003CstartPos_003E5__9, _003CtargetPos_003E5__8, t);
				CS_0024_003C_003E8__locals8.curGrid = OEOECJDKKGM.BOHFMGEONNH(vector2);
				if (CS_0024_003C_003E8__locals8.curGrid != _003ClastGrid_003E5__7)
				{
					int num2 = _003Cpath_003E5__5.FindIndex((NCNLJOAEJGK point) => point.GPNEDNDNELJ == CS_0024_003C_003E8__locals8.curGrid);
					for (int num3 = _003ClastIndex_003E5__6 + 1; num3 <= num2; num3++)
					{
						long num4 = nPGHCPDLHCO.PEIMNEINELE.PHOLBPNDNGM.HIHGMJKGBID(_003Cpath_003E5__5.get_Item(num3).GPNEDNDNELJ);
						if (nPGHCPDLHCO.FEDDAOIGABO.GLKLEFGAELL.Contains(num4))
						{
							nPGHCPDLHCO.JLFNPHFFEBK?.ODMILLEJGPM(num4);
						}
					}
					_003ClastGrid_003E5__7 = CS_0024_003C_003E8__locals8.curGrid;
					_003ClastIndex_003E5__6 = num2;
				}
				if (_003Coffset_003E5__11 >= _003CtotalDis_003E5__10 - nPGHCPDLHCO.PJFNKIAKJFB.JEMOHMDKCNI.KHEOJPKDDPJ.ChargeStopDistance)
				{
					if (_003Coffset_003E5__11 >= _003CtotalDis_003E5__10)
					{
						float t2 = Mathf.Clamp01((_003CtotalDis_003E5__10 - nPGHCPDLHCO.PJFNKIAKJFB.JEMOHMDKCNI.KHEOJPKDDPJ.ChargeStopDistance) / _003CtotalDis_003E5__10);
						vector2 = Vector3.Lerp(_003CstartPos_003E5__9, _003CtargetPos_003E5__8, t2);
						nPGHCPDLHCO.PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB = vector2;
					}
					else
					{
						nPGHCPDLHCO.PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB = vector2;
					}
					_003Coffset_003E5__11 = 0f;
					_003CstartPos_003E5__9 = (nPGHCPDLHCO.OIPKGLJJGCO = nPGHCPDLHCO.PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB);
					_003CChargeStopScale_003E5__4 = Vector3.Distance(_003CstartPos_003E5__9, _003CtargetPos_003E5__8) / nPGHCPDLHCO.PJFNKIAKJFB.JEMOHMDKCNI.KHEOJPKDDPJ.ChargeStopDistance;
					nPGHCPDLHCO.LFPPIPOANDF.CIAEDPEJOJI("MoveSkillStop");
					nPGHCPDLHCO.LFPPIPOANDF.Update();
					_003CenterChargeEndState_003E5__12 = false;
					goto IL_03c1;
				}
				nPGHCPDLHCO.PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB = vector2;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
				IL_05c6:
				nPGHCPDLHCO.PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB = _003CstopGrid_003E5__2.DNDDFBCEICN;
				if (nPGHCPDLHCO.OBNJLNIFDGK(chargeEndStateNames))
				{
					nPGHCPDLHCO.JLFNPHFFEBK?.GBPLLACHKLN(nPGHCPDLHCO.PJFNKIAKJFB.GPNEDNDNELJ);
					break;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 3;
				return true;
				IL_03c1:
				CS_0024_003C_003E8__locals9 = new CLNPLBOPMPA();
				_003Coffset_003E5__11 += Vector3.Distance(nPGHCPDLHCO.PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB, nPGHCPDLHCO.OIPKGLJJGCO) * _003CChargeStopScale_003E5__4;
				t3 = Mathf.Clamp01(_003Coffset_003E5__11 / nPGHCPDLHCO.PJFNKIAKJFB.JEMOHMDKCNI.KHEOJPKDDPJ.ChargeStopDistance);
				vector3 = Vector3.Lerp(_003CstartPos_003E5__9, _003CtargetPos_003E5__8, t3);
				CS_0024_003C_003E8__locals9.curGrid = OEOECJDKKGM.BOHFMGEONNH(vector3);
				if (CS_0024_003C_003E8__locals9.curGrid != _003ClastGrid_003E5__7)
				{
					int num5 = _003Cpath_003E5__5.FindIndex((NCNLJOAEJGK point) => point.GPNEDNDNELJ == CS_0024_003C_003E8__locals9.curGrid);
					for (int num6 = _003ClastIndex_003E5__6 + 1; num6 <= num5; num6++)
					{
						long num7 = nPGHCPDLHCO.PEIMNEINELE.PHOLBPNDNGM.HIHGMJKGBID(_003Cpath_003E5__5.get_Item(num6).GPNEDNDNELJ);
						if (nPGHCPDLHCO.FEDDAOIGABO.GLKLEFGAELL.Contains(num7))
						{
							nPGHCPDLHCO.JLFNPHFFEBK?.ODMILLEJGPM(num7);
						}
					}
					_003ClastGrid_003E5__7 = CS_0024_003C_003E8__locals9.curGrid;
					_003ClastIndex_003E5__6 = num5;
				}
				nPGHCPDLHCO.PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB = vector3;
				if (_003Coffset_003E5__11 >= nPGHCPDLHCO.PJFNKIAKJFB.JEMOHMDKCNI.KHEOJPKDDPJ.ChargeStopDistance && (!nPGHCPDLHCO.OBNJLNIFDGK(EGKLCIMIGDP.IOBAFMILGLH) | _003CenterChargeEndState_003E5__12))
				{
					nPGHCPDLHCO.JLFNPHFFEBK?.GBPLLACHKLN(nPGHCPDLHCO.PJFNKIAKJFB.GPNEDNDNELJ);
					_003Cpath_003E5__5 = null;
					_003CtargetPos_003E5__8 = default;
					_003CstartPos_003E5__9 = default;
					break;
				}
				if (nPGHCPDLHCO.OBNJLNIFDGK(chargeEndStateNames))
				{
					_003CenterChargeEndState_003E5__12 = true;
					_003Coffset_003E5__11 = nPGHCPDLHCO.PJFNKIAKJFB.JEMOHMDKCNI.KHEOJPKDDPJ.ChargeStopDistance;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			}
			if (_003CinplaceCharge_003E5__3)
			{
				nPGHCPDLHCO.PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB = _003CstopGrid_003E5__2.DNDDFBCEICN;
			}
			if (nPGHCPDLHCO.OBNJLNIFDGK(chargeEndStateNames) || nPGHCPDLHCO.IBIGLPJKNED(chargeEndStateNames))
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 4;
				return true;
			}
			nPGHCPDLHCO.PJFNKIAKJFB.BEPDNMEENHG(_003CstopGrid_003E5__2);
			nPGHCPDLHCO.PJFNKIAKJFB.DIFFLAMCCHH(_003CstopGrid_003E5__2);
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

	private JNNOPMJGDFF FEDDAOIGABO;

	private POCOJELBBBA JLFNPHFFEBK;

	private HCMEGELGGDA PJFNKIAKJFB;

	private PJBHFIBBAGC IOOHBEDHGCI;

	private DFGCIEMFOOG LFPPIPOANDF;

	private bool PBANEPGKCKB = true;

	private bool EDKIAFPGMKE;

	private Vector3 OIPKGLJJGCO;

	public NPGHCPDLHCO(POCOJELBBBA BKAAJALFCPE, JNNOPMJGDFF IIHJPGFPLCB, uint GKLHHGOAMFB, string[] OEHDNDCLGPF = null)
	{
		PEIMNEINELE = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM;
		FEDDAOIGABO = IIHJPGFPLCB;
		JLFNPHFFEBK = BKAAJALFCPE;
		string[] oEHDNDCLGPF = OEHDNDCLGPF ?? EGKLCIMIGDP.DMPJACPNMIP;
		IOOHBEDHGCI = new PJBHFIBBAGC(OLHMHKLOCGD(oEHDNDCLGPF));
		PJFNKIAKJFB = PEIMNEINELE.DKOAFMOOAJI.EPNMLFLMPJF(IIHJPGFPLCB.AEBGIGLHENM);
		LFPPIPOANDF = PJFNKIAKJFB.JEMOHMDKCNI.PPLFOJFOEFD;
		OIPKGLJJGCO = PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB;
		PBANEPGKCKB = false;
		MNBHGAAKAKH dataById = LKPKEOCIFAI.NILHOFNNNJI.GetDataById(GKLHHGOAMFB);
		EDKIAFPGMKE = dataById != null && dataById.KCNOLAOLOAC.BGEHJPHGIKO() == 1;
	}

	public void KBIEPEIGKDF()
	{
		if (IOOHBEDHGCI != null && !IOOHBEDHGCI.Update())
		{
			IOOHBEDHGCI = null;
			PBANEPGKCKB = true;
		}
	}

	[IteratorStateMachine(typeof(EHBAHAKPAPK))]
	private IEnumerator OLHMHKLOCGD(string[] OEHDNDCLGPF)
	{
		//yield-return decompiler failed: Could not find currentField
		return new EHBAHAKPAPK(0)
		{
			_003C_003E4__this = this,
			chargeEndStateNames = OEHDNDCLGPF
		};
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

	public bool CHBHOPHEGHL()
	{
		return PBANEPGKCKB;
	}

	public void Update()
	{
		OIPKGLJJGCO = PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB;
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
