using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class CGCCHFPOPNE
{
	public class AHHADFFOCPN
	{
		public readonly HCMEGELGGDA AGFOOEIJDHF;

		public readonly HKGPJAKNMDP NBPCJJMAGEI;

		private float FIKGBNBAOAI;

		public bool EEJJBNKHACL;

		public HCMEGELGGDA IEELGIJIDAL;

		public uint DCONDKJNOEE;

		public uint IGBOHMGMOHL;

		public KCNPOLDKKPG EABEPMLJLNH;

		public BGBMJCLOKCO HBDFNMAPAMI;

		public bool OKLKJLAPMGP()
		{
			FIKGBNBAOAI -= Time.deltaTime;
			if (FIKGBNBAOAI <= 0f)
			{
				FIKGBNBAOAI = FLIHCECHCPN();
				return true;
			}
			return false;
		}

		private float FLIHCECHCPN()
		{
			return (float)LKPKEOCIFAI.CJBBBNEDPJE.GHMIIELJNJH + (UnityEngine.Random.value - 0.5f) * 2f * (float)LKPKEOCIFAI.CJBBBNEDPJE.EPONPPGOODA;
		}

		public AHHADFFOCPN(HCMEGELGGDA IOJPEFJHEJM)
		{
			NBPCJJMAGEI = IOJPEFJHEJM.PMLGOPCMMLM(JBIKOJNGKIP.NormalSkill);
			AGFOOEIJDHF = IOJPEFJHEJM;
			FIKGBNBAOAI = FLIHCECHCPN();
		}
	}

	[CompilerGenerated]
	private sealed class HIOEKIPPFDE : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AHHADFFOCPN data;

		public CGCCHFPOPNE _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0005: Stack underflow*/ > checked(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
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
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0005: Stack underflow*/ > checked(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public HIOEKIPPFDE(int _003C_003E1__state)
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
			CGCCHFPOPNE cGCCHFPOPNE = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(0.5f);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (data.EABEPMLJLNH != null && !data.EABEPMLJLNH.EJDNGDNKGOK())
				{
					data.EABEPMLJLNH.DEOLKPJOOIJ();
				}
				data.EABEPMLJLNH = new KCNPOLDKKPG(data.AGFOOEIJDHF, data.IEELGIJIDAL, data.NBPCJJMAGEI);
				cGCCHFPOPNE.EFFCDELKGKN.PMGDPILBKOB(data.EABEPMLJLNH);
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				return false;
			}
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

	private List<AHHADFFOCPN> LBMEPKIKGEG = new List<AHHADFFOCPN>();

	private OILMPPCEINN EFFCDELKGKN;

	private MLGCBFDMNPA PEIMNEINELE;

	private global::KNKMJFCBJNF<IMACBEIAMOK> CDFBJOCHJKK;

	private AHHADFFOCPN JICBBPKPFFC(HCMEGELGGDA IOJPEFJHEJM)
	{
		for (int i = 0; i < LBMEPKIKGEG.Count; i++)
		{
			if (LBMEPKIKGEG.get_Item(i).AGFOOEIJDHF == IOJPEFJHEJM)
			{
				return LBMEPKIKGEG.get_Item(i);
			}
		}
		return null;
	}

	public bool OLHJHPNJCMF(HCMEGELGGDA IOJPEFJHEJM, HCMEGELGGDA IEELGIJIDAL, bool IEKENHGJGHD = false)
	{
		AHHADFFOCPN aHHADFFOCPN = JICBBPKPFFC(IOJPEFJHEJM);
		if (aHHADFFOCPN != null && IEELGIJIDAL != null && IEELGIJIDAL.GFBBPOKJGNF == GFBBPOKJGNF.kAlive && FEIGEFKHBMM.OOGGGLJHJKG(IEELGIJIDAL.HPMLIOLJFFH, IOJPEFJHEJM.HPMLIOLJFFH) && MLNHPLEMJGN(aHHADFFOCPN, IEELGIJIDAL))
		{
			aHHADFFOCPN.IEELGIJIDAL = IEELGIJIDAL;
			aHHADFFOCPN.IGBOHMGMOHL = IEELGIJIDAL.HCPKAHOHHNO.GPNEDNDNELJ;
			if (IEKENHGJGHD)
			{
				Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(MOPDHFGNLGI(aHHADFFOCPN));
			}
			return true;
		}
		return false;
	}

	public void Update()
	{
		for (int num = LBMEPKIKGEG.Count - 1; num >= 0; num--)
		{
			AHHADFFOCPN aHHADFFOCPN = LBMEPKIKGEG.get_Item(num);
			if (aHHADFFOCPN.EEJJBNKHACL)
			{
				LBMEPKIKGEG.RemoveAt(num);
			}
			else if (aHHADFFOCPN.OKLKJLAPMGP())
			{
				if (aHHADFFOCPN.EABEPMLJLNH != null)
				{
					if (aHHADFFOCPN.EABEPMLJLNH.EJDNGDNKGOK())
					{
						aHHADFFOCPN.EABEPMLJLNH = null;
					}
				}
				else if (aHHADFFOCPN.HBDFNMAPAMI != null)
				{
					if (aHHADFFOCPN.HBDFNMAPAMI.EJDNGDNKGOK())
					{
						aHHADFFOCPN.HBDFNMAPAMI = null;
					}
				}
				else if (aHHADFFOCPN.IEELGIJIDAL != null && aHHADFFOCPN.IEELGIJIDAL.GFBBPOKJGNF == GFBBPOKJGNF.kAlive && aHHADFFOCPN.AGFOOEIJDHF.GFBBPOKJGNF == GFBBPOKJGNF.kAlive && !aHHADFFOCPN.AGFOOEIJDHF.MPBBNIJPGEH && !aHHADFFOCPN.AGFOOEIJDHF.JOJLFHCLIDE && !MCJDBFNLHFE(aHHADFFOCPN.AGFOOEIJDHF) && EFFCDELKGKN.KGMBFFGHNDI(aHHADFFOCPN.AGFOOEIJDHF.GPNEDNDNELJ) && FDFNPLDGPGD(aHHADFFOCPN))
				{
					aHHADFFOCPN.EABEPMLJLNH = new KCNPOLDKKPG(aHHADFFOCPN.AGFOOEIJDHF, aHHADFFOCPN.IEELGIJIDAL, aHHADFFOCPN.NBPCJJMAGEI);
					EFFCDELKGKN.PMGDPILBKOB(aHHADFFOCPN.EABEPMLJLNH);
				}
			}
		}
	}

	public void NIJCKENBIHJ()
	{
		for (int i = 0; i < LBMEPKIKGEG.Count; i++)
		{
			AHHADFFOCPN aHHADFFOCPN = LBMEPKIKGEG.get_Item(i);
			if (aHHADFFOCPN.EABEPMLJLNH != null && !aHHADFFOCPN.EABEPMLJLNH.EJDNGDNKGOK())
			{
				aHHADFFOCPN.EABEPMLJLNH.CMDIPCEEPHO();
			}
			if (aHHADFFOCPN.HBDFNMAPAMI != null && !aHHADFFOCPN.HBDFNMAPAMI.EJDNGDNKGOK())
			{
				aHHADFFOCPN.HBDFNMAPAMI.CMDIPCEEPHO();
			}
		}
		LBMEPKIKGEG.Clear();
	}

	public void LGCKBJKNCHG(HCMEGELGGDA IOJPEFJHEJM)
	{
		AHHADFFOCPN aHHADFFOCPN = JICBBPKPFFC(IOJPEFJHEJM);
		if (aHHADFFOCPN != null && aHHADFFOCPN.EABEPMLJLNH != null && !aHHADFFOCPN.EABEPMLJLNH.EJDNGDNKGOK())
		{
			aHHADFFOCPN.EABEPMLJLNH.DEOLKPJOOIJ();
		}
	}

	private bool MLNHPLEMJGN(AHHADFFOCPN DMLAAAJAFLL, HCMEGELGGDA IEELGIJIDAL)
	{
		if (IEELGIJIDAL.NLCEOGLCJCH == FEEBKCEFLHH.eSupport)
		{
			return false;
		}
		NCNLJOAEJGK aHPBDLGGLLM = IEELGIJIDAL.HCPKAHOHHNO;
		NCNLJOAEJGK nCNLJOAEJGK = DMLAAAJAFLL.AGFOOEIJDHF.HCPKAHOHHNO;
		PFCALOHBMDJ oNPBCOBKFAG = new PFCALOHBMDJ(nCNLJOAEJGK, DMLAAAJAFLL.AGFOOEIJDHF.JJFJOECBHPM);
		PFCALOHBMDJ cGPKBOLDIDH = new PFCALOHBMDJ(aHPBDLGGLLM, IEELGIJIDAL.JJFJOECBHPM);
		Vector3 vector = IEELGIJIDAL.JEMOHMDKCNI.BMPKMJAHGJB - DMLAAAJAFLL.AGFOOEIJDHF.JEMOHMDKCNI.BMPKMJAHGJB;
		vector.y = 0f;
		if (vector.magnitude > (float)LKPKEOCIFAI.CJBBBNEDPJE.MOAOCFLACOC * 0.001f && CNCNIMPHOAM.MLNHPLEMJGN(PEIMNEINELE.JINMJKMEGOE.HEKPCLACADD(IEELGIJIDAL), PEIMNEINELE.NAGCHEHLIDE, PEIMNEINELE.PHOLBPNDNGM, oNPBCOBKFAG, cGPKBOLDIDH, DMLAAAJAFLL.NBPCJJMAGEI, nCNLJOAEJGK, JHEMHIPNCMC: true))
		{
			return true;
		}
		return false;
	}

	public void HBADCEFODGB(HCMEGELGGDA IOJPEFJHEJM)
	{
		LBMEPKIKGEG.Add(new AHHADFFOCPN(IOJPEFJHEJM));
	}

	[IteratorStateMachine(typeof(HIOEKIPPFDE))]
	public IEnumerator MOPDHFGNLGI(AHHADFFOCPN DMLAAAJAFLL)
	{
		//yield-return decompiler failed: Could not find currentField
		return new HIOEKIPPFDE(0)
		{
			_003C_003E4__this = this,
			data = DMLAAAJAFLL
		};
	}

	public void GNCHLMIOCBK(HCMEGELGGDA IOJPEFJHEJM)
	{
		AHHADFFOCPN aHHADFFOCPN = JICBBPKPFFC(IOJPEFJHEJM);
		if (aHHADFFOCPN != null)
		{
			aHHADFFOCPN.EEJJBNKHACL = true;
		}
	}

	public bool BEGGBFENNHH(HCMEGELGGDA IOJPEFJHEJM)
	{
		AHHADFFOCPN aHHADFFOCPN = JICBBPKPFFC(IOJPEFJHEJM);
		if (aHHADFFOCPN != null)
		{
			if (aHHADFFOCPN.EABEPMLJLNH == null || aHHADFFOCPN.EABEPMLJLNH.EJDNGDNKGOK())
			{
				if (aHHADFFOCPN.HBDFNMAPAMI != null)
				{
					return !aHHADFFOCPN.HBDFNMAPAMI.EJDNGDNKGOK();
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public void EEMGOMMFNIA()
	{
		for (int i = 0; i < LBMEPKIKGEG.Count; i++)
		{
			AHHADFFOCPN aHHADFFOCPN = LBMEPKIKGEG.get_Item(i);
			if (aHHADFFOCPN != null && aHHADFFOCPN.EABEPMLJLNH != null && !aHHADFFOCPN.EABEPMLJLNH.EJDNGDNKGOK())
			{
				aHHADFFOCPN.EABEPMLJLNH.DEOLKPJOOIJ();
			}
		}
	}

	private bool FDFNPLDGPGD(AHHADFFOCPN DMLAAAJAFLL)
	{
		NCNLJOAEJGK nCNLJOAEJGK = DMLAAAJAFLL.IEELGIJIDAL.HCPKAHOHHNO;
		NCNLJOAEJGK nCNLJOAEJGK2 = DMLAAAJAFLL.AGFOOEIJDHF.HCPKAHOHHNO;
		if (nCNLJOAEJGK.GPNEDNDNELJ != DMLAAAJAFLL.IGBOHMGMOHL || nCNLJOAEJGK2.GPNEDNDNELJ != DMLAAAJAFLL.DCONDKJNOEE)
		{
			if (!MLNHPLEMJGN(DMLAAAJAFLL, DMLAAAJAFLL.IEELGIJIDAL))
			{
				DMLAAAJAFLL.IEELGIJIDAL = null;
				return false;
			}
			DMLAAAJAFLL.IGBOHMGMOHL = nCNLJOAEJGK.GPNEDNDNELJ;
			DMLAAAJAFLL.DCONDKJNOEE = nCNLJOAEJGK2.GPNEDNDNELJ;
		}
		return true;
	}

	private bool MCJDBFNLHFE(HCMEGELGGDA IOJPEFJHEJM)
	{
		if (Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI != IOJPEFJHEJM)
		{
			if (Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI != null && Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE == IOJPEFJHEJM)
			{
				return Singleton<OGNDAJIEOHA>.Instance.DBMGDBBBBCD;
			}
			return false;
		}
		return true;
	}

	public void LPGHBBNLIFA(INNEPKDCCGK LBAGFFMFJLC)
	{
		PEIMNEINELE = LBAGFFMFJLC as MLGCBFDMNPA;
		EFFCDELKGKN = LBAGFFMFJLC.NKGFNBPBCGI<OILMPPCEINN>();
	}
}
