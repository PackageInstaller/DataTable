using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;
using GF2.FixedMath;
using GF2.Message;
using UnityEngine;

public class MHNANCHBMJF
{
	private struct EOEENALFMJG(GameObject MPKNKOHEBDC, Transform DBJOIDADKOE, MeshRenderer CLIFEGJBLGN)
	{
		public GameObject BPNAMLNEDMJ = MPKNKOHEBDC;

		public Transform PPJGFEAOAKE = DBJOIDADKOE;

		public MeshRenderer BBDIJKAODIH = CLIFEGJBLGN;
	}

	private struct KOBNHCAGIGD
	{
		public long FDJILAAJAHE;

		public uint HBHJPAJAFIH;

		public int PKAFPGJOBBG;

		public int HMNAAPHAJFE;
	}

	private class KAFKHEECIAE : EqualityComparer<KOBNHCAGIGD>
	{
		public override bool Equals(KOBNHCAGIGD MDLJCPCEJCM, KOBNHCAGIGD JNMGEKPDOCF)
		{
			if (MDLJCPCEJCM.FDJILAAJAHE == JNMGEKPDOCF.FDJILAAJAHE && MDLJCPCEJCM.HBHJPAJAFIH == JNMGEKPDOCF.HBHJPAJAFIH && MDLJCPCEJCM.PKAFPGJOBBG == JNMGEKPDOCF.PKAFPGJOBBG)
			{
				return MDLJCPCEJCM.HMNAAPHAJFE == JNMGEKPDOCF.HMNAAPHAJFE;
			}
			return false;
		}

		public override int GetHashCode(KOBNHCAGIGD BPNAMLNEDMJ)
		{
			return BPNAMLNEDMJ.GetHashCode();
		}
	}

	[CompilerGenerated]
	private sealed class MKLOAGOCKFA : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MHNANCHBMJF _003C_003E4__this;

		public GEDOJPFMCMG currentRole;

		private PJMCJFAEDFP _003CgridMap_003E5__2;

		private KOBNHCAGIGD _003CroleCoverStrKey_003E5__3;

		private List<PAOAFHGGCAE> _003CcoverSignList_003E5__4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between I4 and Unknown
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (2 < (int)/*Error near IL_0003: ldarg 3 (out-of-bounds)*/)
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
				//IL_0004: Invalid comparison between I4 and Unknown
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (2 < (int)/*Error near IL_0003: ldarg 3 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public MKLOAGOCKFA(int _003C_003E1__state)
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
			MHNANCHBMJF mHNANCHBMJF = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003CgridMap_003E5__2 = mHNANCHBMJF.PEIMNEINELE.JINMJKMEGOE.HEKPCLACADD(currentRole);
				_003CroleCoverStrKey_003E5__3 = new KOBNHCAGIGD
				{
					FDJILAAJAHE = currentRole.GPNEDNDNELJ,
					HBHJPAJAFIH = currentRole.HCPKAHOHHNO.GPNEDNDNELJ,
					HMNAAPHAJFE = mHNANCHBMJF.PKFBHGIBLAH.IAFJDOGNNLM,
					PKAFPGJOBBG = _003CgridMap_003E5__2.IAFJDOGNNLM
				};
				_003CcoverSignList_003E5__4 = global::CBJBMMNFNCJ<List<PAOAFHGGCAE>>.BPNNBLKPKGL();
				if (mHNANCHBMJF.NJDGMDHMLDF.TryGetValue(_003CroleCoverStrKey_003E5__3, out var value))
				{
					_003CcoverSignList_003E5__4 = value;
					break;
				}
				_003C_003E2__current = mHNANCHBMJF.GGCOOAPHBGO(_003CcoverSignList_003E5__4, currentRole);
				_003C_003E1__state = 1;
				return true;
			}
			case 1:
				_003C_003E1__state = -1;
				mHNANCHBMJF.NJDGMDHMLDF.set_Item(_003CroleCoverStrKey_003E5__3, _003CcoverSignList_003E5__4);
				break;
			}
			if (_003CcoverSignList_003E5__4.Count == 0)
			{
				return false;
			}
			GEOBAEMHBHB iODBNOAGLBD = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NAGCHEHLIDE;
			for (int i = 0; i < _003CcoverSignList_003E5__4.Count; i++)
			{
				PAOAFHGGCAE pAOAFHGGCAE = _003CcoverSignList_003E5__4.get_Item(i);
				NCNLJOAEJGK nCNLJOAEJGK = _003CgridMap_003E5__2.EFNOKNLJFLE(pAOAFHGGCAE.LMNMFPMKKPH);
				bool flag = pAOAFHGGCAE.ACMIPPJGMKE.EGPMHBPAEAA(nCNLJOAEJGK);
				EKCFANBOHEA eKCFANBOHEA = FJFPBNGMIDK.EIOFOFOCCEL(iODBNOAGLBD, pAOAFHGGCAE.ACMIPPJGMKE, pAOAFHGGCAE.NLNIOFKGBOH, flag);
				if (eKCFANBOHEA == null)
				{
					continue;
				}
				NCNLJOAEJGK jCMPGFFGENB = _003CgridMap_003E5__2.EFNOKNLJFLE(eKCFANBOHEA.LLKEKCFKIME[0].BMIIGAFHLBN);
				if (!nCNLJOAEJGK.HIIPEIBDAAI(jCMPGFFGENB))
				{
					continue;
				}
				EOEENALFMJG item = mHNANCHBMJF.EIPDGKJBLEB();
				item.PPJGFEAOAKE.name = eKCFANBOHEA.EGFEGPBOOPE.ToString();
				mHNANCHBMJF.LGEFOOEGOJI.Add(item);
				AFHHPBFIOKF aFHHPBFIOKF = eKCFANBOHEA.DMLAAAJAFLL;
				if (aFHHPBFIOKF != null && !EMEMEDBHHFH(aFHHPBFIOKF) && eKCFANBOHEA.DNDFLBCKGKM(currentRole.GPNEDNDNELJ, currentRole.HPMLIOLJFFH))
				{
					item.BPNAMLNEDMJ.SetActive(value: true);
					if (item.BBDIJKAODIH != null)
					{
						item.BBDIJKAODIH.material = mHNANCHBMJF.MIKDCAMGIGC;
						float a = 0.25f;
						ColorUtility.TryParseHtmlString("#B8B8B8", out var color);
						color = new Color(color.r, color.g, color.b, a);
						item.BBDIJKAODIH.material.SetColor("_TintColor", color);
					}
					mHNANCHBMJF.MOFCMNPONNC = ((mHNANCHBMJF.PEIMNEINELE.NAGCHEHLIDE.PPPNJMKFDJB(pAOAFHGGCAE.ACMIPPJGMKE.GPNEDNDNELJ) && !flag) ? 0.3f : 1.1f);
					Vector3 vector = eKCFANBOHEA.BEGGJMADLDC;
					if (eKCFANBOHEA.BEGGJMADLDC == Vector3.zero)
					{
						vector = pAOAFHGGCAE.ACMIPPJGMKE.DNDDFBCEICN;
					}
					float y = nCNLJOAEJGK.DNDDFBCEICN.y;
					if (pAOAFHGGCAE.NLNIOFKGBOH == PHIKKEPADGA.eLeft)
					{
						item.PPJGFEAOAKE.position = new Vector3(vector.x + mHNANCHBMJF.MOFCMNPONNC, y, vector.z);
						item.PPJGFEAOAKE.eulerAngles = new Vector3(0f, 90f, 0f);
					}
					else if (pAOAFHGGCAE.NLNIOFKGBOH == PHIKKEPADGA.eRight)
					{
						item.PPJGFEAOAKE.position = new Vector3(vector.x - mHNANCHBMJF.MOFCMNPONNC, y, vector.z);
						item.PPJGFEAOAKE.eulerAngles = new Vector3(0f, 270f, 0f);
					}
					else if (pAOAFHGGCAE.NLNIOFKGBOH == PHIKKEPADGA.eDown)
					{
						item.PPJGFEAOAKE.position = new Vector3(vector.x, y, vector.z + mHNANCHBMJF.MOFCMNPONNC);
						item.PPJGFEAOAKE.eulerAngles = new Vector3(0f, 180f, 0f);
					}
					else if (pAOAFHGGCAE.NLNIOFKGBOH == PHIKKEPADGA.eUp)
					{
						item.PPJGFEAOAKE.position = new Vector3(vector.x, y, vector.z - mHNANCHBMJF.MOFCMNPONNC);
						item.PPJGFEAOAKE.eulerAngles = new Vector3(0f, 0f, 0f);
					}
				}
			}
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
	private sealed class DOJFDIEGBEJ : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MHNANCHBMJF _003C_003E4__this;

		public NCNLJOAEJGK curClickPoint;

		private List<PAOAFHGGCAE> _003CcoverSignList_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ < 5)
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
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ < 5)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public DOJFDIEGBEJ(int _003C_003E1__state)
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
			MHNANCHBMJF mHNANCHBMJF = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003CcoverSignList_003E5__2 = global::CBJBMMNFNCJ<List<PAOAFHGGCAE>>.BPNNBLKPKGL();
				_003C_003E2__current = mHNANCHBMJF.KEEIGMOGALF(_003CcoverSignList_003E5__2, curClickPoint);
				_003C_003E1__state = 1;
				return true;
			case 1:
			{
				_003C_003E1__state = -1;
				if (_003CcoverSignList_003E5__2.Count == 0)
				{
					return false;
				}
				HCEJBJJELAC hCEJBJJELAC = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NAGCHEHLIDE;
				JPIBEPHOMCD jPIBEPHOMCD = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI;
				PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(curClickPoint);
				for (int i = 0; i < _003CcoverSignList_003E5__2.Count; i++)
				{
					PAOAFHGGCAE pAOAFHGGCAE = _003CcoverSignList_003E5__2.get_Item(i);
					NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(pAOAFHGGCAE.LMNMFPMKKPH);
					GEDOJPFMCMG gEDOJPFMCMG = jPIBEPHOMCD.OPBKGIGJJMN(nCNLJOAEJGK);
					bool flag = nCNLJOAEJGK.DNDDFBCEICN.y != pAOAFHGGCAE.ACMIPPJGMKE.DNDDFBCEICN.y && nCNLJOAEJGK.DNDDFBCEICN.y < pAOAFHGGCAE.ACMIPPJGMKE.DNDDFBCEICN.y;
					EKCFANBOHEA eKCFANBOHEA = FJFPBNGMIDK.EIOFOFOCCEL(hCEJBJJELAC, pAOAFHGGCAE.ACMIPPJGMKE, pAOAFHGGCAE.NLNIOFKGBOH, flag);
					if (eKCFANBOHEA == null)
					{
						continue;
					}
					if (hCEJBJJELAC.IELDPCDONIK(nCNLJOAEJGK.GPNEDNDNELJ) || nCNLJOAEJGK.AFLEEEPAHJC)
					{
						break;
					}
					NCNLJOAEJGK jCMPGFFGENB = pJMCJFAEDFP.EFNOKNLJFLE(eKCFANBOHEA.LLKEKCFKIME[0].BMIIGAFHLBN);
					if (!nCNLJOAEJGK.HIIPEIBDAAI(jCMPGFFGENB))
					{
						continue;
					}
					AFHHPBFIOKF aFHHPBFIOKF = eKCFANBOHEA.DMLAAAJAFLL;
					if (aFHHPBFIOKF == null || EMEMEDBHHFH(aFHHPBFIOKF) || (gEDOJPFMCMG != null && !eKCFANBOHEA.DNDFLBCKGKM(gEDOJPFMCMG.GPNEDNDNELJ, gEDOJPFMCMG.HPMLIOLJFFH)))
					{
						continue;
					}
					EOEENALFMJG item = mHNANCHBMJF.EIPDGKJBLEB();
					item.BPNAMLNEDMJ.SetActive(value: true);
					item.PPJGFEAOAKE.name = eKCFANBOHEA.EGFEGPBOOPE.ToString();
					mHNANCHBMJF.MNLIOKLCNCB.Add(item);
					if (item.BBDIJKAODIH != null)
					{
						item.BBDIJKAODIH.material = mHNANCHBMJF.ENPHGGFIJHI;
						float a = 0.25f;
						if (pAOAFHGGCAE.LMNMFPMKKPH == curClickPoint.GPNEDNDNELJ)
						{
							a = 0.8f;
						}
						ColorUtility.TryParseHtmlString("#4EC6F1", out var color);
						color = new Color(color.r, color.g, color.b, a);
						item.BBDIJKAODIH.material.SetColor("_TintColor", color);
					}
					mHNANCHBMJF.MOFCMNPONNC = ((hCEJBJJELAC.PPPNJMKFDJB(pAOAFHGGCAE.ACMIPPJGMKE.GPNEDNDNELJ) && !flag) ? 0.3f : 1.1f);
					Vector3 vector = eKCFANBOHEA.BEGGJMADLDC;
					if (eKCFANBOHEA.BEGGJMADLDC == Vector3.zero)
					{
						vector = pAOAFHGGCAE.ACMIPPJGMKE.DNDDFBCEICN;
					}
					float y = nCNLJOAEJGK.DNDDFBCEICN.y;
					if (pAOAFHGGCAE.NLNIOFKGBOH == PHIKKEPADGA.eLeft)
					{
						item.PPJGFEAOAKE.position = new Vector3(vector.x + mHNANCHBMJF.MOFCMNPONNC, y, vector.z);
						item.PPJGFEAOAKE.eulerAngles = new Vector3(0f, 90f, 0f);
					}
					else if (pAOAFHGGCAE.NLNIOFKGBOH == PHIKKEPADGA.eRight)
					{
						item.PPJGFEAOAKE.position = new Vector3(vector.x - mHNANCHBMJF.MOFCMNPONNC, y, vector.z);
						item.PPJGFEAOAKE.eulerAngles = new Vector3(0f, 270f, 0f);
					}
					else if (pAOAFHGGCAE.NLNIOFKGBOH == PHIKKEPADGA.eDown)
					{
						item.PPJGFEAOAKE.position = new Vector3(vector.x, y, vector.z + mHNANCHBMJF.MOFCMNPONNC);
						item.PPJGFEAOAKE.eulerAngles = new Vector3(0f, 180f, 0f);
					}
					else if (pAOAFHGGCAE.NLNIOFKGBOH == PHIKKEPADGA.eUp)
					{
						item.PPJGFEAOAKE.position = new Vector3(vector.x, y, vector.z - mHNANCHBMJF.MOFCMNPONNC);
						item.PPJGFEAOAKE.eulerAngles = new Vector3(0f, 0f, 0f);
					}
				}
				return false;
			}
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

	[CompilerGenerated]
	private sealed class GIIBNGJMDBM
	{
		public HCMEGELGGDA battleRole;

		public List<uint> gridIdList;

		public GIIBNGJMDBM()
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

		internal void BLINJHIFFFO()
		{
			battleRole.DJBJAINKOFD.JOFMBOLFMAG(gridIdList);
		}
	}

	[CompilerGenerated]
	private sealed class JLMHGEFOOON : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GEDOJPFMCMG currentRole;

		private GIIBNGJMDBM _003C_003E8__1;

		public MHNANCHBMJF _003C_003E4__this;

		public List<PAOAFHGGCAE> coverIconList;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0002: ldloc 0 (out-of-bounds)*/ < /*Error near IL_0003: ldarg 3 (out-of-bounds)*/)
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
				if (/*Error near IL_0002: ldloc 0 (out-of-bounds)*/ < /*Error near IL_0003: ldarg 3 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public JLMHGEFOOON(int _003C_003E1__state)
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
			MHNANCHBMJF mHNANCHBMJF = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003C_003E8__1 = new GIIBNGJMDBM();
				OGNDAJIEOHA oGNDAJIEOHA = Singleton<OGNDAJIEOHA>.Instance;
				float dPMJPOOHALF = ((currentRole.HPMLIOLJFFH == oGNDAJIEOHA.GBMIEDHBDOM) ? ((float)currentRole.LBGONFHHELL * 0.01f) : ((float)currentRole.MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.MaxAp, false) * 0.01f));
				_003C_003E8__1.gridIdList = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
				_003C_003E8__1.gridIdList.Clear();
				if ((_003C_003E8__1.battleRole = currentRole as HCMEGELGGDA) != null)
				{
					_003C_003E2__current = _003C_003E8__1.battleRole.DJBJAINKOFD.COFPKJFPHOM(dPMJPOOHALF, () =>
					{
						_003C_003E8__1.battleRole.DJBJAINKOFD.JOFMBOLFMAG(_003C_003E8__1.gridIdList);
					});
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			}
			case 1:
				_003C_003E1__state = -1;
				break;
			case 2:
				_003C_003E1__state = -1;
				break;
			}
			if (_003C_003E8__1.gridIdList.Count == 0)
			{
				global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(_003C_003E8__1.gridIdList);
				return false;
			}
			PJMCJFAEDFP pJMCJFAEDFP = null;
			foreach (uint item in _003C_003E8__1.gridIdList)
			{
				if (pJMCJFAEDFP == null)
				{
					pJMCJFAEDFP = mHNANCHBMJF.PEIMNEINELE.JINMJKMEGOE.ICELANLPIMM(item);
				}
				NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(item);
				HLIFHJGLMIJ(coverIconList, nCNLJOAEJGK);
				if (mHNANCHBMJF.PEIMNEINELE.NAGCHEHLIDE.PPPNJMKFDJB(nCNLJOAEJGK.GPNEDNDNELJ))
				{
					JNLPAGIIECI(pJMCJFAEDFP, mHNANCHBMJF.PEIMNEINELE.NAGCHEHLIDE, coverIconList, nCNLJOAEJGK);
				}
			}
			global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(_003C_003E8__1.gridIdList);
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
	private sealed class FLPHJMHHLDM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public NCNLJOAEJGK gridPoint;

		public List<PAOAFHGGCAE> coverIconList;

		public MHNANCHBMJF _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: stloc 2 (out-of-bounds)*/;
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0003: ldarg 3 (out-of-bounds)*/)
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
				/*Error near IL_0002: stloc 2 (out-of-bounds)*/;
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0003: ldarg 3 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public FLPHJMHHLDM(int _003C_003E1__state)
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
			MHNANCHBMJF mHNANCHBMJF = _003C_003E4__this;
			if (num != 0)
			{
				return false;
			}
			_003C_003E1__state = -1;
			NCNLJOAEJGK nCNLJOAEJGK = gridPoint;
			HLIFHJGLMIJ(coverIconList, nCNLJOAEJGK);
			if (mHNANCHBMJF.PEIMNEINELE.NAGCHEHLIDE.PPPNJMKFDJB(nCNLJOAEJGK.GPNEDNDNELJ))
			{
				JNLPAGIIECI(mHNANCHBMJF.PEIMNEINELE.JINMJKMEGOE.HEKPCLACADD(nCNLJOAEJGK), mHNANCHBMJF.PEIMNEINELE.NAGCHEHLIDE, coverIconList, nCNLJOAEJGK);
			}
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

	private readonly Vector3 KPDDOGEFCFM = new Vector3(0.09f, 0.045f, 0.09f);

	private readonly Vector3 KHJJFPDIOKM = new Vector3(0f, 0.7f, 0f);

	private MLGCBFDMNPA PEIMNEINELE;

	private NCNLJOAEJGK JFALBMDDMJM;

	private float MOFCMNPONNC = 1.1f;

	private StageSide PMPEMCDFAAC;

	private List<EOEENALFMJG> LGEFOOEGOJI = new List<EOEENALFMJG>();

	private List<EOEENALFMJG> MNLIOKLCNCB = new List<EOEENALFMJG>();

	private const string OPHEBHDIIOH = "CoverEffect_FullCover_Safe";

	private Material MIKDCAMGIGC;

	private Material ENPHGGFIJHI;

	private Transform BKINPDLIKHN;

	private Queue<EOEENALFMJG> MJNBNNHBNIO = new Queue<EOEENALFMJG>();

	private readonly CCNHLBBPHCM PKFBHGIBLAH;

	private Dictionary<KOBNHCAGIGD, List<PAOAFHGGCAE>> NJDGMDHMLDF = new Dictionary<KOBNHCAGIGD, List<PAOAFHGGCAE>>(new KAFKHEECIAE());

	private PJBHFIBBAGC DKBDKDIICOO;

	private PJBHFIBBAGC ONMHLJHMLAP;

	private Transform FEKOGHLICOF
	{
		get
		{
			if (BKINPDLIKHN == null)
			{
				BKINPDLIKHN = new GameObject("CoverHintRoot").transform;
			}
			return BKINPDLIKHN;
		}
	}

	public void FOEHLCLOBOJ()
	{
		foreach (EOEENALFMJG item in LGEFOOEGOJI)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.BPNAMLNEDMJ);
		}
		LGEFOOEGOJI.Clear();
		foreach (EOEENALFMJG item2 in MNLIOKLCNCB)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item2.BPNAMLNEDMJ);
		}
		MNLIOKLCNCB.Clear();
		foreach (EOEENALFMJG item3 in MJNBNNHBNIO)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item3.BPNAMLNEDMJ);
		}
		MJNBNNHBNIO.Clear();
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(MIKDCAMGIGC);
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(ENPHGGFIJHI);
		NJDGMDHMLDF.Clear();
		NJDGMDHMLDF = null;
	}

	private void MIPNGCOFDML(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (ONMHLJHMLAP != null)
		{
			ONMHLJHMLAP.OFCHJEBIIKP();
			ONMHLJHMLAP = null;
		}
		foreach (EOEENALFMJG item in MNLIOKLCNCB)
		{
			AICNKKOFBEN(item);
		}
		MNLIOKLCNCB.Clear();
	}

	private void NIKFGBFCANK(DNJBEJGCEKM DEBMNNHHPOB)
	{
		if (ONMHLJHMLAP != null)
		{
			ONMHLJHMLAP.OFCHJEBIIKP();
			ONMHLJHMLAP = null;
		}
		foreach (EOEENALFMJG item in MNLIOKLCNCB)
		{
			AICNKKOFBEN(item);
		}
		MNLIOKLCNCB.Clear();
		NCNLJOAEJGK gJOFHOLFBJH = DEBMNNHHPOB.NGKDJOAJPGD as NCNLJOAEJGK;
		if (ONMHLJHMLAP != null && ONMHLJHMLAP.OFCHBADIANN == NEFIHGOBJFD.Running)
		{
			ONMHLJHMLAP.OFCHJEBIIKP();
		}
		ONMHLJHMLAP = new PJBHFIBBAGC(IGGIJJGHADA(gJOFHOLFBJH));
	}

	public void Update()
	{
		if (DKBDKDIICOO != null && !DKBDKDIICOO.Update())
		{
			DKBDKDIICOO = null;
		}
		if (ONMHLJHMLAP != null && !ONMHLJHMLAP.Update())
		{
			ONMHLJHMLAP = null;
		}
	}

	private static void JNLPAGIIECI(PJMCJFAEDFP MCFCFONAKIL, HCEJBJJELAC IODBNOAGLBD, List<PAOAFHGGCAE> EOAFHHHMABG, NCNLJOAEJGK GFLKPJLMHPH)
	{
		List<EKCFANBOHEA> list = global::CBJBMMNFNCJ<List<EKCFANBOHEA>>.BPNNBLKPKGL();
		IODBNOAGLBD.NOALNHBLECI(GFLKPJLMHPH.GPNEDNDNELJ, list);
		for (int i = 0; i < 4; i++)
		{
			PHIKKEPADGA pHIKKEPADGA = (PHIKKEPADGA)i;
			if (IODBNOAGLBD.KBIKDFPICMO(GFLKPJLMHPH.GPNEDNDNELJ, pHIKKEPADGA, out var PDDNCBMGJHJ) && PDDNCBMGJHJ.BFNMHCFDELN != BOKGBPANEEH.Destruction && (PDDNCBMGJHJ.ADDOOPDCIEJ(GFLKPJLMHPH.GPNEDNDNELJ, out var GJOMOCPDACP) || GFLKPJLMHPH.BEKHOLNEJPB) && !MCFCFONAKIL.EFNOKNLJFLE(GJOMOCPDACP).EGPMHBPAEAA(GFLKPJLMHPH))
			{
				PAOAFHGGCAE pAOAFHGGCAE = new PAOAFHGGCAE();
				pAOAFHGGCAE.PKBKGFGNFBL(GFLKPJLMHPH, pHIKKEPADGA, fix64.MEKONCAOKFG(0));
				bool iMBDBDFDNLH = false;
				pAOAFHGGCAE.CKLDEEMEOLH = iMBDBDFDNLH;
				pAOAFHGGCAE.LMNMFPMKKPH = GFLKPJLMHPH.GPNEDNDNELJ;
				EOAFHHHMABG.Add(pAOAFHGGCAE);
			}
		}
		global::CBJBMMNFNCJ<List<EKCFANBOHEA>>.ReleaseGlobal(list);
	}

	public MHNANCHBMJF(StageSide ECPLMNIMDGH, MLGCBFDMNPA IMGJCKONECM)
	{
		PMPEMCDFAAC = ECPLMNIMDGH;
		PEIMNEINELE = IMGJCKONECM;
		PKFBHGIBLAH = IMGJCKONECM.PHOLBPNDNGM;
		Singleton<MessageSystemEx>.Instance.AddListener(619u, JADGHGKGOOK);
		Singleton<MessageSystemEx>.Instance.AddListener(618u, AFKNHGEJLDE);
		Singleton<MessageSystemEx>.Instance.AddListener(669u, AFKNHGEJLDE);
		Singleton<MessageSystemEx>.Instance.AddListener(18u, JFGPLALGIPM);
		Singleton<MessageSystemEx>.Instance.AddListener(101152u, NIKFGBFCANK);
		Singleton<MessageSystemEx>.Instance.AddListener(101153u, MIPNGCOFDML);
	}

	private EOEENALFMJG EIPDGKJBLEB()
	{
		if (MJNBNNHBNIO.Count > 0)
		{
			return MJNBNNHBNIO.Dequeue();
		}
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.FEFGPJKFHJM("Effect/Cover/CoverEffect.prefab");
		MeshRenderer meshRenderer = BJELBPNBMGF.HFDJAMHIMAA<MeshRenderer>(gameObject.transform, "CoverImg");
		Transform transform = meshRenderer.gameObject.transform;
		transform.localScale = KPDDOGEFCFM;
		transform.localPosition = KHJJFPDIOKM;
		gameObject.transform.SetParent(FEKOGHLICOF);
		return new EOEENALFMJG(gameObject, gameObject.transform, meshRenderer);
	}

	public void CNPBKPOBKKB()
	{
		for (int i = 0; i < 5; i++)
		{
			EOEENALFMJG kAABCJHOAGA = EIPDGKJBLEB();
			AICNKKOFBEN(kAABCJHOAGA);
		}
		MIKDCAMGIGC = Singleton<JIHMNDGPNMF>.Instance.GDMFDCCOAHO("CoverEffect_FullCover_Safe");
		ENPHGGFIJHI = Singleton<JIHMNDGPNMF>.Instance.GDMFDCCOAHO("CoverEffect_FullCover_Safe");
	}

	private void AFKNHGEJLDE(DNJBEJGCEKM DEBMNNHHPOB)
	{
		JDFNHEMIBHD();
		if (Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI != null && Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI.HPMLIOLJFFH == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB && Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI.OHAAPMNAEPF)
		{
			NCNLJOAEJGK gJOFHOLFBJH = DEBMNNHHPOB.NGKDJOAJPGD as NCNLJOAEJGK;
			if (DKBDKDIICOO != null && DKBDKDIICOO.OFCHBADIANN == NEFIHGOBJFD.Running)
			{
				DKBDKDIICOO.OFCHJEBIIKP();
			}
			DKBDKDIICOO = new PJBHFIBBAGC(GFIEBPNHHBL(Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI, gJOFHOLFBJH));
		}
	}

	private static bool EMEMEDBHHFH(AFHHPBFIOKF IBINDMKGBAJ)
	{
		bool flag = true;
		foreach (int item in IBINDMKGBAJ.ALMBMCEOMPN)
		{
			if (item != 0)
			{
				flag = false;
			}
		}
		foreach (int item2 in IBINDMKGBAJ.CJLIDOAFMHN)
		{
			if (item2 != 0)
			{
				flag = false;
			}
		}
		if (flag)
		{
			return true;
		}
		return false;
	}

	private void JFGPLALGIPM(DNJBEJGCEKM DEBMNNHHPOB)
	{
		if (NJDGMDHMLDF != null)
		{
			foreach (KeyValuePair<KOBNHCAGIGD, List<PAOAFHGGCAE>> item in NJDGMDHMLDF)
			{
				global::CBJBMMNFNCJ<List<PAOAFHGGCAE>>.ReleaseGlobal(item.Value);
			}
		}
		NJDGMDHMLDF?.Clear();
	}

	private static void HLIFHJGLMIJ(List<PAOAFHGGCAE> EOAFHHHMABG, NCNLJOAEJGK GFLKPJLMHPH)
	{
		GEOBAEMHBHB gEOBAEMHBHB = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NAGCHEHLIDE;
		PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(GFLKPJLMHPH);
		for (int i = 0; i < 4; i++)
		{
			PHIKKEPADGA mAFGBGEHLBJ = (PHIKKEPADGA)i;
			NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.BOGCIJHBKPK(GFLKPJLMHPH, mAFGBGEHLBJ);
			if (nCNLJOAEJGK != null && ((gEOBAEMHBHB.PNHJJGEINKO(nCNLJOAEJGK.GPNEDNDNELJ, out var PDDNCBMGJHJ) && PDDNCBMGJHJ.BFNMHCFDELN != BOKGBPANEEH.Destruction && (!GFLKPJLMHPH.BEKHOLNEJPB || nCNLJOAEJGK.BEKHOLNEJPB)) || (!GFLKPJLMHPH.BEKHOLNEJPB && nCNLJOAEJGK.BEKHOLNEJPB)))
			{
				PAOAFHGGCAE pAOAFHGGCAE = new PAOAFHGGCAE();
				pAOAFHGGCAE.PKBKGFGNFBL(nCNLJOAEJGK, mAFGBGEHLBJ, fix64.MEKONCAOKFG(0));
				pAOAFHGGCAE.LMNMFPMKKPH = GFLKPJLMHPH.GPNEDNDNELJ;
				pAOAFHGGCAE.CKLDEEMEOLH = false;
				EOAFHHHMABG.Add(pAOAFHGGCAE);
			}
		}
	}

	private void JDFNHEMIBHD()
	{
		if (DKBDKDIICOO != null)
		{
			DKBDKDIICOO.OFCHJEBIIKP();
			DKBDKDIICOO = null;
		}
		foreach (EOEENALFMJG item in LGEFOOEGOJI)
		{
			AICNKKOFBEN(item);
		}
		LGEFOOEGOJI.Clear();
	}

	[IteratorStateMachine(typeof(DOJFDIEGBEJ))]
	private IEnumerator IGGIJJGHADA(NCNLJOAEJGK GJOFHOLFBJH)
	{
		//yield-return decompiler failed: Could not find currentField
		return new DOJFDIEGBEJ(0)
		{
			_003C_003E4__this = this,
			curClickPoint = GJOFHOLFBJH
		};
	}

	private void AICNKKOFBEN(EOEENALFMJG KAABCJHOAGA)
	{
		KAABCJHOAGA.BPNAMLNEDMJ.SetActive(value: false);
		MJNBNNHBNIO.Enqueue(KAABCJHOAGA);
	}

	[IteratorStateMachine(typeof(MKLOAGOCKFA))]
	private IEnumerator GFIEBPNHHBL(GEDOJPFMCMG BAMFPGGINAK, NCNLJOAEJGK GJOFHOLFBJH)
	{
		//yield-return decompiler failed: Could not find currentField
		return new MKLOAGOCKFA(0)
		{
			_003C_003E4__this = this,
			currentRole = BAMFPGGINAK
		};
	}

	public void MHEEICBDOEE()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(619u, JADGHGKGOOK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(618u, AFKNHGEJLDE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(669u, AFKNHGEJLDE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(18u, JFGPLALGIPM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101152u, NIKFGBFCANK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101153u, MIPNGCOFDML);
		FOEHLCLOBOJ();
	}

	[IteratorStateMachine(typeof(JLMHGEFOOON))]
	private IEnumerator GGCOOAPHBGO(List<PAOAFHGGCAE> EOAFHHHMABG, GEDOJPFMCMG BAMFPGGINAK)
	{
		//yield-return decompiler failed: Could not find currentField
		return new JLMHGEFOOON(0)
		{
			_003C_003E4__this = this,
			coverIconList = EOAFHHHMABG,
			currentRole = BAMFPGGINAK
		};
	}

	[IteratorStateMachine(typeof(FLPHJMHHLDM))]
	private IEnumerator KEEIGMOGALF(List<PAOAFHGGCAE> EOAFHHHMABG, NCNLJOAEJGK AHPBDLGGLLM)
	{
		//yield-return decompiler failed: Could not find currentField
		return new FLPHJMHHLDM(0)
		{
			_003C_003E4__this = this,
			coverIconList = EOAFHHHMABG,
			gridPoint = AHPBDLGGLLM
		};
	}

	private void JADGHGKGOOK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		JDFNHEMIBHD();
	}
}
