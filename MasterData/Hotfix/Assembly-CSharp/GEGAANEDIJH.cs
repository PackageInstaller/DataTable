using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using SkillTimeline;
using UnityEngine;
using UnityEngine.Timeline;

public class GEGAANEDIJH : FMKCEJCOOJM, PBPFMACGKLH
{
	[CompilerGenerated]
	private sealed class PJOGJOEPFEF : IEnumerable<HBLOAPNMMHD>, IEnumerable, IEnumerator<HBLOAPNMMHD>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private HBLOAPNMMHD _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private DNIMBFEBHBP group;

		public DNIMBFEBHBP _003C_003E3__group;

		private JAJPAGIEILM skillResult;

		public JAJPAGIEILM _003C_003E3__skillResult;

		private bool _003CfoundSummonedRole_003E5__2;

		private Queue<HHJPNBNEKKO>.Enumerator _003C_003E7__wrap2;

		private IEnumerator<GCENHIFKCIF> _003C_003E7__wrap3;

		private IEnumerator<JMIFFHFICEO> _003C_003E7__wrap4;

		private IEnumerator<FNMEMOPNLLJ> _003C_003E7__wrap5;

		private IEnumerator<GGDOJHAJOOC> _003C_003E7__wrap6;

		HBLOAPNMMHD IEnumerator<HBLOAPNMMHD>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		private void LPPHLEGPGFA()
		{
			_003C_003E1__state = -3;
			if (_003C_003E7__wrap3 != null)
			{
				_003C_003E7__wrap3.Dispose();
			}
		}

		private void LKPDENBADFK()
		{
			_003C_003E1__state = -6;
			if (_003C_003E7__wrap6 != null)
			{
				_003C_003E7__wrap6.Dispose();
			}
		}

		private void CFLOAMBEKHM()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap2/*cast due to constrained. prefix*/).Dispose();
		}

		private bool MoveNext()
		{
			try
			{
				FNMEMOPNLLJ current3;
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
				{
					_003C_003E1__state = -1;
					PJMGLJMCBAL pJMGLJMCBAL = group.JNJMGPMMKMM;
					if (pJMGLJMCBAL == PJMGLJMCBAL.Summon)
					{
						_003CfoundSummonedRole_003E5__2 = false;
						_003C_003E7__wrap2 = group.GetEnumerator();
						_003C_003E1__state = -3;
						goto IL_010f;
					}
					if (pJMGLJMCBAL == PJMGLJMCBAL.MassTransmit)
					{
						_003C_003E7__wrap5 = skillResult.JIGJBMGEHKN.GetEnumerator();
						_003C_003E1__state = -6;
						goto IL_025d;
					}
					_003C_003E7__wrap4 = skillResult.CPKAEMIMMKK.GetEnumerator();
					_003C_003E1__state = -8;
					goto IL_02c9;
				}
				case 1:
					_003C_003E1__state = -4;
					goto IL_00f5;
				case 2:
					_003C_003E1__state = -5;
					goto IL_018c;
				case 3:
					_003C_003E1__state = -7;
					goto IL_0243;
				case 4:
					{
						_003C_003E1__state = -8;
						goto IL_02c9;
					}
					IL_00f5:
					while (_003C_003E7__wrap3.MoveNext())
					{
						GCENHIFKCIF current = _003C_003E7__wrap3.Current;
						if (current.BMNIEEOHEIA == GCENHIFKCIF.LOMKAGNKDEP.AddSummonedRole && current.EPILMNNGJLF.EMELMHEJHPF != null)
						{
							_003CfoundSummonedRole_003E5__2 = true;
							_003C_003E2__current = new HBLOAPNMMHD(current.EPILMNNGJLF.EMELMHEJHPF.JEPIDDBKLIN, KJJGJOKJEMG.eGrid);
							_003C_003E1__state = 1;
							return true;
						}
					}
					LPPHLEGPGFA();
					_003C_003E7__wrap3 = null;
					goto IL_010f;
					IL_010f:
					if (_003C_003E7__wrap2.MoveNext())
					{
						HHJPNBNEKKO current2 = _003C_003E7__wrap2.Current;
						_003C_003E7__wrap3 = current2.MDOEPDEILIN.IHFKPLBOKOJ().GetEnumerator();
						_003C_003E1__state = -4;
						goto IL_00f5;
					}
					CFLOAMBEKHM();
					_003C_003E7__wrap2 = default;
					if (_003CfoundSummonedRole_003E5__2)
					{
						break;
					}
					_003C_003E7__wrap4 = skillResult.CPKAEMIMMKK.GetEnumerator();
					_003C_003E1__state = -5;
					goto IL_018c;
					IL_025d:
					while (_003C_003E7__wrap5.MoveNext())
					{
						current3 = _003C_003E7__wrap5.Current;
						if (current3.BONCCEDJAIE == null)
						{
							continue;
						}
						goto IL_01ec;
					}
					KIKNPGLNOMG();
					_003C_003E7__wrap5 = null;
					break;
					IL_01ec:
					_003C_003E7__wrap6 = current3.BONCCEDJAIE.BPAMDEBIHLO.GetEnumerator();
					_003C_003E1__state = -7;
					goto IL_0243;
					IL_018c:
					if (_003C_003E7__wrap4.MoveNext())
					{
						JMIFFHFICEO current4 = _003C_003E7__wrap4.Current;
						_003C_003E2__current = new HBLOAPNMMHD(current4);
						_003C_003E1__state = 2;
						return true;
					}
					HLPHENMKAMD();
					_003C_003E7__wrap4 = null;
					break;
					IL_0243:
					if (_003C_003E7__wrap6.MoveNext())
					{
						GGDOJHAJOOC current5 = _003C_003E7__wrap6.Current;
						_003C_003E2__current = new HBLOAPNMMHD(current5.NNABKFKCLGO, KJJGJOKJEMG.eRole);
						_003C_003E1__state = 3;
						return true;
					}
					LKPDENBADFK();
					_003C_003E7__wrap6 = null;
					goto IL_025d;
					IL_02c9:
					if (_003C_003E7__wrap4.MoveNext())
					{
						JMIFFHFICEO current6 = _003C_003E7__wrap4.Current;
						_003C_003E2__current = new HBLOAPNMMHD(current6);
						_003C_003E1__state = 4;
						return true;
					}
					LPCIKIIAIEC();
					_003C_003E7__wrap4 = null;
					break;
				}
				return false;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		IEnumerator<HBLOAPNMMHD> IEnumerable<HBLOAPNMMHD>.GetEnumerator()
		{
			PJOGJOEPFEF pJOGJOEPFEF;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				pJOGJOEPFEF = this;
			}
			else
			{
				pJOGJOEPFEF = new PJOGJOEPFEF(0);
			}
			pJOGJOEPFEF.group = _003C_003E3__group;
			pJOGJOEPFEF.skillResult = _003C_003E3__skillResult;
			return pJOGJOEPFEF;
		}

		private void KIKNPGLNOMG()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap5 != null)
			{
				_003C_003E7__wrap5.Dispose();
			}
		}

		private unsafe void LPCIKIIAIEC()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(float*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Not a type handle*/;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<HBLOAPNMMHD>)this).GetEnumerator();
		}

		private unsafe void HLPHENMKAMD()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(float*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Not a type handle*/;
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			switch (num)
			{
			case -4:
			case -3:
			case 1:
				try
				{
					if (num != -4 && num != 1)
					{
						break;
					}
					try
					{
						break;
					}
					finally
					{
						LPPHLEGPGFA();
					}
				}
				finally
				{
					CFLOAMBEKHM();
				}
			case -5:
			case 2:
				try
				{
					break;
				}
				finally
				{
					HLPHENMKAMD();
				}
			case -7:
			case -6:
			case 3:
				try
				{
					if (num != -7 && num != 3)
					{
						break;
					}
					try
					{
						break;
					}
					finally
					{
						LKPDENBADFK();
					}
				}
				finally
				{
					KIKNPGLNOMG();
				}
			case -8:
			case 4:
				try
				{
					break;
				}
				finally
				{
					LPCIKIIAIEC();
				}
			case -2:
			case -1:
			case 0:
				break;
			}
		}

		[DebuggerHidden]
		public PJOGJOEPFEF(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}
	}

	private DNJBEJGCEKM CHLJKJPGIDL;

	private DNNHFEBIFCB OCAKGLHONNM;

	private System.Random HIHEIMDGKII = new System.Random();

	private MLGCBFDMNPA PEIMNEINELE;

	private bool KFNCAGMPFDM;

	private HashSet<EKMJIGDKJOE> POOECGIHKDI;

	private bool JIJKGMCFHBK;

	[CompilerGenerated]
	private bool KLENFCHJLCN__BackingField;

	public MLGCBFDMNPA IMGJCKONECM => PEIMNEINELE;

	internal bool LIPCEIMLGIE
	{
		[CompilerGenerated]
		get
		{
			return KLENFCHJLCN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KLENFCHJLCN__BackingField = value;
		}
	}

	public override void LEMKFBEIBAI()
	{
		base.LEMKFBEIBAI();
		Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.KPLCJBKBDIC.EOGOLICEBPL();
	}

	private void KBIAOOCNPBF(CNOPAMEFNCC MEDPCNCAIFM)
	{
		DNIMBFEBHBP dNIMBFEBHBP = MEDPCNCAIFM.CFCJOGOLDBD;
		if (dNIMBFEBHBP != null && dNIMBFEBHBP.DFHPIOGLCGO)
		{
			CLPEAGHCCID(MEDPCNCAIFM, dNIMBFEBHBP);
		}
	}

	public override void MEPKOMLMABF(GDEKFHEBPLB DMLAAAJAFLL, long FGPMAENBCIF)
	{
		base.MEPKOMLMABF(DMLAAAJAFLL, FGPMAENBCIF);
		if (DMLAAAJAFLL is CNOPAMEFNCC mEDPCNCAIFM)
		{
			DHEBBICGLDA(mEDPCNCAIFM, FGPMAENBCIF, DOAFEMGCIAP: true);
		}
	}

	public override void JLCPGLLGKOJ(BOKIHGAIAGG BJNGHCLFJAL)
	{
		if (!(BJNGHCLFJAL.HMCIPCHCCCH is CNOPAMEFNCC cNOPAMEFNCC) || !cNOPAMEFNCC.ALEHPPIJLMF(PJMGLJMCBAL.SelfTransmit, out var JOCLPKEJGPM))
		{
			return;
		}
		if (JOCLPKEJGPM.Count == 0)
		{
			UnityEngine.Debug.LogError("预期外错误，待执行的冲锋结算数据为空！");
			return;
		}
		HHJPNBNEKKO hCCMMEHPMJH = JOCLPKEJGPM.Peek();
		OOFOEMGHCEP.PADJHECFOCO(this, BJNGHCLFJAL, hCCMMEHPMJH);
		JOCLPKEJGPM.Dequeue();
		if (!KLJELJEHDJM(cNOPAMEFNCC))
		{
			UnityEngine.Debug.LogError($"存在两个冲锋Result,暂时不支持连续冲锋机制,请检查配置! skillID = {cNOPAMEFNCC.HPMBOIHHFED}");
		}
		if (JOCLPKEJGPM.Count > 0)
		{
			UnityEngine.Debug.LogError($"冲锋后存在需要结算的result, 请检查配置! skillID = {cNOPAMEFNCC.HPMBOIHHFED}");
		}
	}

	private void COIMCADFFAB(CNOPAMEFNCC MEDPCNCAIFM)
	{
		if (MEDPCNCAIFM.CFCJOGOLDBD != null && MEDPCNCAIFM.CFCJOGOLDBD.JNJMGPMMKMM == PJMGLJMCBAL.Charge)
		{
			CLPEAGHCCID(MEDPCNCAIFM, MEDPCNCAIFM.CFCJOGOLDBD);
		}
		if (MEDPCNCAIFM.ENINGHCOEAK.Count > 0)
		{
			int num = 0;
			List<BFMOFAPDGPC> list = global::CBJBMMNFNCJ<List<BFMOFAPDGPC>>.BPNNBLKPKGL();
			foreach (KeyValuePair<BFPHKFOMFHD, SortedList<double, List<BFMOFAPDGPC>>> item in MEDPCNCAIFM.OLCAEEFACDD)
			{
				list.Clear();
				foreach (KeyValuePair<double, List<BFMOFAPDGPC>> item2 in item.Value)
				{
					list.AddRange(item2.Value);
				}
				if (MEDPCNCAIFM.OLCAEEFACDD.Count - 1 == num++)
				{
					NBHJJFGLPNN(MEDPCNCAIFM.ENINGHCOEAK, list);
				}
				else
				{
					if (!MEDPCNCAIFM.ENINGHCOEAK.TryGetValue(item.Key, out var value))
					{
						continue;
					}
					NBHJJFGLPNN(value, list);
				}
				MEDPCNCAIFM.ENINGHCOEAK.Remove(item.Key);
			}
			global::CBJBMMNFNCJ<List<BFMOFAPDGPC>>.ReleaseGlobal(list);
		}
		if (!(MEDPCNCAIFM.HDNOFLPMLOE is HCMEGELGGDA hCMEGELGGDA))
		{
			return;
		}
		foreach (FPJOLKOMCBK item3 in hCMEGELGGDA.DIKIAIPKKEG)
		{
			if (item3.OOFNHKBPKHK.NMJILIPOACC.ContainsKey(21) && item3.OOFNHKBPKHK.LILPAONBNFH.Contains((int)MEDPCNCAIFM.HPMBOIHHFED) && MEDPCNCAIFM.MEPGNAHLAMK is HCMEGELGGDA hCMEGELGGDA2)
			{
				hCMEGELGGDA2.ADBOEMBBJBJ();
			}
		}
	}

	private void BKAPBGJPHDD(CNOPAMEFNCC MEDPCNCAIFM, DNIMBFEBHBP KDEJBJPMOKM, bool KIIHJDPHADL = true)
	{
		foreach (HHJPNBNEKKO item in KDEJBJPMOKM)
		{
			if (item is DGLHFLFCPLH dGLHFLFCPLH)
			{
				foreach (CLBHJDDCAFI item2 in dGLHFLFCPLH.BPAMDEBIHLO)
				{
					BDIJGBILHFJ(item2, MEDPCNCAIFM.NNFMPJMFPMP.ODJIFEFPLIO);
				}
			}
			else
			{
				IKLOPGBMBPM.PLMJCJIANLP(item.MDOEPDEILIN, KIIHJDPHADL, MEDPCNCAIFM.NNFMPJMFPMP.ODJIFEFPLIO);
			}
		}
		KDEJBJPMOKM.Clear();
		KLJELJEHDJM(MEDPCNCAIFM);
	}

	private void JMDCNAMIONA(CNOPAMEFNCC MEDPCNCAIFM, DNIMBFEBHBP BMBOOMJCIEM)
	{
		HHJPNBNEKKO hHJPNBNEKKO = BMBOOMJCIEM.Peek();
		if (MEDPCNCAIFM.MEPGNAHLAMK is HCMEGELGGDA hCMEGELGGDA && MEDPCNCAIFM.HDNOFLPMLOE != null)
		{
			MHJENMPDLOM mHJENMPDLOM = hHJPNBNEKKO.MDOEPDEILIN.GKKLJPAENAA;
			NCNLJOAEJGK nCNLJOAEJGK = PEIMNEINELE.JINMJKMEGOE.EFNOKNLJFLE(mHJENMPDLOM.JPEMOBGHGEJ);
			if (MEDPCNCAIFM.HDNOFLPMLOE is HCMEGELGGDA hCMEGELGGDA2)
			{
				hCMEGELGGDA2.BFODDLKDCMK(hCMEGELGGDA.GPNEDNDNELJ);
			}
			hCMEGELGGDA.JLDMHBALGPC(MEDPCNCAIFM.HDNOFLPMLOE.GPNEDNDNELJ);
			hCMEGELGGDA.BEPDNMEENHG(nCNLJOAEJGK);
			hCMEGELGGDA.DIFFLAMCCHH(nCNLJOAEJGK);
			Singleton<INILNBIPACN>.Instance.GHFKEKEHHMO(hCMEGELGGDA.GPNEDNDNELJ, KGLHBNLBMMA: false, JNLEFNOFKED.Aboard);
		}
		BKAPBGJPHDD(MEDPCNCAIFM, BMBOOMJCIEM);
	}

	public override void DMFIFPFHKCF(LocationMarker.CNEDNKMEINL MAFGBGEHLBJ, GDEKFHEBPLB DMLAAAJAFLL)
	{
		base.DMFIFPFHKCF(MAFGBGEHLBJ, DMLAAAJAFLL);
		switch (MAFGBGEHLBJ)
		{
		case LocationMarker.CNEDNKMEINL.Forward:
		{
			NCNLJOAEJGK nCNLJOAEJGK2 = PEIMNEINELE.JINMJKMEGOE.EFNOKNLJFLE(DMLAAAJAFLL.ADAMADEHEIE);
			DMLAAAJAFLL.HDNOFLPMLOE.NHPOFICHDFB(null);
			DMLAAAJAFLL.HDNOFLPMLOE.BEPDNMEENHG(nCNLJOAEJGK2);
			DMLAAAJAFLL.HDNOFLPMLOE.JILALONNJLE.BMPKMJAHGJB = nCNLJOAEJGK2.DNDDFBCEICN;
			if (DMLAAAJAFLL.HDNOFLPMLOE is HCMEGELGGDA hCMEGELGGDA)
			{
				hCMEGELGGDA.DIFFLAMCCHH(nCNLJOAEJGK2);
			}
			DMLAAAJAFLL.HDNOFLPMLOE.JILALONNJLE.BMPKMJAHGJB = nCNLJOAEJGK2.DNDDFBCEICN;
			break;
		}
		case LocationMarker.CNEDNKMEINL.Backward:
		{
			NCNLJOAEJGK nCNLJOAEJGK = PEIMNEINELE.JINMJKMEGOE.EFNOKNLJFLE(DMLAAAJAFLL.ECMLGGIJHNI);
			if (nCNLJOAEJGK != null)
			{
				DMLAAAJAFLL.HDNOFLPMLOE.JILALONNJLE.BMPKMJAHGJB = nCNLJOAEJGK.DNDDFBCEICN;
			}
			break;
		}
		}
	}

	public override int LDDEOKJLFDL(IReadOnlyList<long> FCCLKAPJDNH, GDEKFHEBPLB OODGHJHLMFL, out IList<FOLIEOFGDCF> LAOCNDJGLHF, out IList<string> DPNDBEBCAGB)
	{
		JPIBEPHOMCD jPIBEPHOMCD = PEIMNEINELE.NKGFNBPBCGI<JPIBEPHOMCD>();
		int num = 0;
		LAOCNDJGLHF = new List<FOLIEOFGDCF>();
		DPNDBEBCAGB = new List<string>();
		foreach (long item in FCCLKAPJDNH)
		{
			HCMEGELGGDA hCMEGELGGDA = jPIBEPHOMCD.EPNMLFLMPJF(item);
			if (hCMEGELGGDA != null && hCMEGELGGDA.JEMOHMDKCNI != null && !string.IsNullOrEmpty(hCMEGELGGDA.JEMOHMDKCNI.CIENNEBFEHB.CJIMEEDNNDB))
			{
				DPNDBEBCAGB.Add(hCMEGELGGDA.JEMOHMDKCNI.CIENNEBFEHB.CJIMEEDNNDB);
				LAOCNDJGLHF.Add(hCMEGELGGDA);
				num++;
			}
		}
		return num;
	}

	private void OIKKIBFKHGJ(CNOPAMEFNCC MEDPCNCAIFM)
	{
		IKLOPGBMBPM.NIOPBFDFINI(MEDPCNCAIFM.NNFMPJMFPMP.KDBMOGBEMLH, KIIHJDPHADL: true, MEDPCNCAIFM.NNFMPJMFPMP.ODJIFEFPLIO);
		KBIAOOCNPBF(MEDPCNCAIFM);
		if (!(MEDPCNCAIFM.HDNOFLPMLOE is HCMEGELGGDA hCMEGELGGDA))
		{
			return;
		}
		foreach (FPJOLKOMCBK item in hCMEGELGGDA.DIKIAIPKKEG)
		{
			if ((item.OOFNHKBPKHK.NMJILIPOACC.ContainsKey(36) || item.OOFNHKBPKHK.NMJILIPOACC.ContainsKey(60)) && item.OOFNHKBPKHK.LILPAONBNFH.Contains((int)MEDPCNCAIFM.HPMBOIHHFED) && MEDPCNCAIFM.MEPGNAHLAMK is HCMEGELGGDA hCMEGELGGDA2)
			{
				hCMEGELGGDA2.ADBOEMBBJBJ();
			}
		}
	}

	private void CLPEAGHCCID(CNOPAMEFNCC MEDPCNCAIFM, DNIMBFEBHBP KDEJBJPMOKM)
	{
		switch (KDEJBJPMOKM.JNJMGPMMKMM)
		{
		case PJMGLJMCBAL.Charge:
			IIJIFLMCOFF(MEDPCNCAIFM, KDEJBJPMOKM);
			break;
		case PJMGLJMCBAL.Movement:
			PDEDCJFICPE(MEDPCNCAIFM, KDEJBJPMOKM);
			break;
		case PJMGLJMCBAL.Aboard:
			JMDCNAMIONA(MEDPCNCAIFM, KDEJBJPMOKM);
			break;
		case PJMGLJMCBAL.Rotate:
			JIHIFPBPGKI(MEDPCNCAIFM, KDEJBJPMOKM);
			break;
		default:
			BKAPBGJPHDD(MEDPCNCAIFM, KDEJBJPMOKM);
			break;
		}
	}

	public void GBKFCBIHKOA(GDEKFHEBPLB DMLAAAJAFLL, long MDGKPNMCALN)
	{
		if (DMLAAAJAFLL is CNOPAMEFNCC mEDPCNCAIFM)
		{
			DHEBBICGLDA(mEDPCNCAIFM, MDGKPNMCALN, DOAFEMGCIAP: false);
		}
	}

	public override void MBKJGIMFPED(int EKBHLHACOJD, GDEKFHEBPLB DMLAAAJAFLL)
	{
		base.MBKJGIMFPED(EKBHLHACOJD, DMLAAAJAFLL);
		JIOAFLMMDNB dGJLJFPPCAC = new JIOAFLMMDNB(DMLAAAJAFLL.HDNOFLPMLOE, DMLAAAJAFLL.DPLDDANDCKI(out var HBHJPAJAFIH) ? HBHJPAJAFIH : DMLAAAJAFLL.ADAMADEHEIE, EKBHLHACOJD, JIOAFLMMDNB.IDDLMODFHIL.Move);
		DMLAAAJAFLL.HDNOFLPMLOE.NFDMPGHFJGI(dGJLJFPPCAC);
	}

	public override void KBBFNBBGOFC(float HKBKMKOIBMD, float HIAHDOHAHNB, GDEKFHEBPLB DMLAAAJAFLL)
	{
		base.KBBFNBBGOFC(HKBKMKOIBMD, HIAHDOHAHNB, DMLAAAJAFLL);
		DMLAAAJAFLL.HDNOFLPMLOE.JILALONNJLE.ACPDBHOHOEF.JLDODGDMNFG(HKBKMKOIBMD, KOIOGLNOFPH: false, HIAHDOHAHNB);
	}

	public void IIJIFLMCOFF(CNOPAMEFNCC MEDPCNCAIFM, DNIMBFEBHBP BMBOOMJCIEM)
	{
		if (BMBOOMJCIEM.Count == 0)
		{
			UnityEngine.Debug.LogError("预期外错误，待执行的冲锋结算数据为空！");
			return;
		}
		HHJPNBNEKKO hCCMMEHPMJH = BMBOOMJCIEM.Peek();
		EFDNGGDAFND.PADJHECFOCO(this, MEDPCNCAIFM, hCCMMEHPMJH);
		BMBOOMJCIEM.Dequeue();
		if (!KLJELJEHDJM(MEDPCNCAIFM))
		{
			UnityEngine.Debug.LogError($"存在两个冲锋Result,暂时不支持连续冲锋机制,请检查配置! skillID = {MEDPCNCAIFM.HPMBOIHHFED}");
		}
		if (BMBOOMJCIEM.Count > 0)
		{
			UnityEngine.Debug.LogError($"冲锋后存在需要结算的result, 请检查配置! skillID = {MEDPCNCAIFM.HPMBOIHHFED}");
		}
	}

	public override void GLCLLFJKKEH(GDEKFHEBPLB DMLAAAJAFLL, PJMGLJMCBAL DPGPDCIMDHA)
	{
		base.GLCLLFJKKEH(DMLAAAJAFLL, DPGPDCIMDHA);
		if (DMLAAAJAFLL is CNOPAMEFNCC cNOPAMEFNCC && cNOPAMEFNCC.ALEHPPIJLMF(DPGPDCIMDHA, out var JOCLPKEJGPM))
		{
			if (JOCLPKEJGPM.Count == 0)
			{
				UnityEngine.Debug.LogError("预期外错误，待执行的治疗结算数据为空！");
			}
			else
			{
				BKAPBGJPHDD(cNOPAMEFNCC, JOCLPKEJGPM, KIIHJDPHADL: false);
			}
		}
	}

	public override void GCOIBHGFMOC()
	{
		POOECGIHKDI?.Clear();
		POOECGIHKDI = null;
	}

	[IteratorStateMachine(typeof(PJOGJOEPFEF))]
	private IEnumerable<HBLOAPNMMHD> KJBDHJNNEGK(DNIMBFEBHBP NLNIODAMACF, JAJPAGIEILM JKNGHMEGEDL)
	{
		//yield-return decompiler failed: Could not find currentField
		return new PJOGJOEPFEF(-2)
		{
			_003C_003E3__group = NLNIODAMACF,
			_003C_003E3__skillResult = JKNGHMEGEDL
		};
	}

	public override void GDLHIDCJDCN(HurtInfo OHOBGIGFMNL, LKPBLGBPFFJ LMHECDBDFIA, GDEKFHEBPLB OODGHJHLMFL, bool OEELKNCHMBJ, bool AGIKCMCHMBF, bool HJHNDAJEJKN)
	{
		base.GDLHIDCJDCN(OHOBGIGFMNL, LMHECDBDFIA, OODGHJHLMFL, AGIKCMCHMBF, HJHNDAJEJKN);
		Vector3 eHCEFBFLKHF = PEIMNEINELE.JINMJKMEGOE.EFNOKNLJFLE(OODGHJHLMFL.ADAMADEHEIE).DNDDFBCEICN;
		if (OHOBGIGFMNL.IsAoe)
		{
			if (OODGHJHLMFL.HDNOFLPMLOE == null || OODGHJHLMFL.EHEPIONOFDI.Count <= 0)
			{
				return;
			}
			if (OHOBGIGFMNL.IsUseHurtGridPos)
			{
				foreach (LKPBLGBPFFJ item in OODGHJHLMFL.EHEPIONOFDI)
				{
					BLJMGAJFFDM bLJMGAJFFDM = new BLJMGAJFFDM(item.FGHIOHCPJCF);
					bLJMGAJFFDM.EHCEFBFLKHF = eHCEFBFLKHF;
					bLJMGAJFFDM.EJLEOJLLAEN = OODGHJHLMFL.HDNOFLPMLOE;
					bLJMGAJFFDM.EKOGLCCPAPK = OODGHJHLMFL.EKOGLCCPAPK;
					bLJMGAJFFDM.DCKKIEOLELD = item.EKOGLCCPAPK;
					bLJMGAJFFDM.PIHGINJCBED = true;
					bLJMGAJFFDM.HBADPLHJJAG = OHOBGIGFMNL.Hurtstrength;
					bLJMGAJFFDM.BLNOJHEEKCN = AGIKCMCHMBF;
					bLJMGAJFFDM.AACEDPMKCPB = HJHNDAJEJKN;
					bLJMGAJFFDM.LCGJNNIJAIP = OEELKNCHMBJ;
					item.FGHIOHCPJCF.NFDMPGHFJGI(bLJMGAJFFDM);
				}
				return;
			}
			{
				foreach (LKPBLGBPFFJ item2 in OODGHJHLMFL.EHEPIONOFDI)
				{
					BLJMGAJFFDM bLJMGAJFFDM2 = new BLJMGAJFFDM(item2.FGHIOHCPJCF);
					bLJMGAJFFDM2.EJLEOJLLAEN = OODGHJHLMFL.HDNOFLPMLOE;
					bLJMGAJFFDM2.EKOGLCCPAPK = OODGHJHLMFL.EKOGLCCPAPK;
					bLJMGAJFFDM2.DCKKIEOLELD = item2.EKOGLCCPAPK;
					bLJMGAJFFDM2.HBADPLHJJAG = OHOBGIGFMNL.Hurtstrength;
					bLJMGAJFFDM2.BLNOJHEEKCN = AGIKCMCHMBF;
					bLJMGAJFFDM2.AACEDPMKCPB = HJHNDAJEJKN;
					bLJMGAJFFDM2.LCGJNNIJAIP = OEELKNCHMBJ;
					item2.FGHIOHCPJCF.NFDMPGHFJGI(bLJMGAJFFDM2);
				}
				return;
			}
		}
		if (LMHECDBDFIA != null && OODGHJHLMFL.HDNOFLPMLOE != null)
		{
			if (OHOBGIGFMNL.IsUseHurtGridPos)
			{
				BLJMGAJFFDM bLJMGAJFFDM3 = new BLJMGAJFFDM(LMHECDBDFIA.FGHIOHCPJCF);
				bLJMGAJFFDM3.EHCEFBFLKHF = eHCEFBFLKHF;
				bLJMGAJFFDM3.EJLEOJLLAEN = OODGHJHLMFL.HDNOFLPMLOE;
				bLJMGAJFFDM3.HBADPLHJJAG = OHOBGIGFMNL.Hurtstrength;
				bLJMGAJFFDM3.PIHGINJCBED = true;
				bLJMGAJFFDM3.BLNOJHEEKCN = AGIKCMCHMBF;
				bLJMGAJFFDM3.DCKKIEOLELD = LMHECDBDFIA.EKOGLCCPAPK;
				bLJMGAJFFDM3.AACEDPMKCPB = HJHNDAJEJKN;
				bLJMGAJFFDM3.LCGJNNIJAIP = OEELKNCHMBJ;
				LMHECDBDFIA.FGHIOHCPJCF.NFDMPGHFJGI(bLJMGAJFFDM3);
			}
			else
			{
				BLJMGAJFFDM bLJMGAJFFDM4 = new BLJMGAJFFDM(LMHECDBDFIA.FGHIOHCPJCF);
				bLJMGAJFFDM4.EJLEOJLLAEN = OODGHJHLMFL.HDNOFLPMLOE;
				bLJMGAJFFDM4.HBADPLHJJAG = OHOBGIGFMNL.Hurtstrength;
				bLJMGAJFFDM4.BLNOJHEEKCN = AGIKCMCHMBF;
				bLJMGAJFFDM4.DCKKIEOLELD = LMHECDBDFIA.EKOGLCCPAPK;
				bLJMGAJFFDM4.AACEDPMKCPB = HJHNDAJEJKN;
				bLJMGAJFFDM4.LCGJNNIJAIP = OEELKNCHMBJ;
				LMHECDBDFIA.FGHIOHCPJCF.NFDMPGHFJGI(bLJMGAJFFDM4);
			}
		}
	}

	private void JIHIFPBPGKI(CNOPAMEFNCC MEDPCNCAIFM, DNIMBFEBHBP BMBOOMJCIEM)
	{
		if (BMBOOMJCIEM.Count == 0)
		{
			UnityEngine.Debug.LogError("预期外错误，待执行的旋转结算数据为空！");
			return;
		}
		while (BMBOOMJCIEM.Count > 0)
		{
			HHJPNBNEKKO hHJPNBNEKKO = BMBOOMJCIEM.Dequeue();
			MLOILAHJBKM mLOILAHJBKM = hHJPNBNEKKO.MDOEPDEILIN.PIBKDLHGHEF;
			if (mLOILAHJBKM == null)
			{
				UnityEngine.Debug.LogError($"旋转结算数据为空！SkillID={MEDPCNCAIFM.HPMBOIHHFED}");
				continue;
			}
			if (Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(mLOILAHJBKM.HBLLANIANHO)?.AEMIODFJKKJ is BOJFGPGNBNC bOJFGPGNBNC)
			{
				Vector3 vector = mLOILAHJBKM.KEDKDBNFCJF.BBIDCLOJABF();
				if (vector != Vector3.zero)
				{
					bOJFGPGNBNC.KEDKDBNFCJF = vector;
				}
			}
			foreach (GCENHIFKCIF item in hHJPNBNEKKO.MDOEPDEILIN.DGHIFOILNPO)
			{
				IKLOPGBMBPM.OONAGIBANIC(item);
			}
		}
		KLJELJEHDJM(MEDPCNCAIFM);
	}

	public override void DLPNOBMCNHA(CameraLoadMarker KHBGGLIGKEL)
	{
		NENHNPOMHCE(CHLJKJPGIDL, KHBGGLIGKEL);
	}

	public override void ADNLJCJMPBK(GDEKFHEBPLB DMLAAAJAFLL, EKBOFEGGCDN APBCDMENDDD)
	{
		base.ADNLJCJMPBK(DMLAAAJAFLL, APBCDMENDDD);
		if (APBCDMENDDD == EKBOFEGGCDN.SummonAsMaster && DMLAAAJAFLL.HDNOFLPMLOE is BALGKLDJEIK { CAHMGKCBHIH: var hCMEGELGGDA } bALGKLDJEIK && hCMEGELGGDA?.JILALONNJLE != null && !bALGKLDJEIK.CAHMGKCBHIH.LADOMFNPHAO)
		{
			bALGKLDJEIK.JILALONNJLE.KEDKDBNFCJF = bALGKLDJEIK.CAHMGKCBHIH.JILALONNJLE.KEDKDBNFCJF;
		}
	}

	private void HPJKIPPIEHL(CNOPAMEFNCC MEDPCNCAIFM)
	{
		if (MEDPCNCAIFM.HBNMIBFOBEN.Count != 0)
		{
			return;
		}
		foreach (FNMEMOPNLLJ item in MEDPCNCAIFM.DIIGBPHFIBD)
		{
			IKLOPGBMBPM.PLMJCJIANLP(item, KIIHJDPHADL: true, MEDPCNCAIFM.NNFMPJMFPMP.ODJIFEFPLIO);
		}
		MEDPCNCAIFM.INJAFAGJDNE();
	}

	private void BDIJGBILHFJ(CLBHJDDCAFI PGGHMCGCKDG, bool MJGPJOGEBLB)
	{
		foreach (HHJPNBNEKKO item in PGGHMCGCKDG.JIGJBMGEHKN)
		{
			IKLOPGBMBPM.PLMJCJIANLP(item.MDOEPDEILIN, KIIHJDPHADL: true, MJGPJOGEBLB);
		}
		PGGHMCGCKDG.JIGJBMGEHKN.Clear();
	}

	public override void KBKLCBBMLFE(GDEKFHEBPLB MEDPCNCAIFM)
	{
		base.KBKLCBBMLFE(MEDPCNCAIFM);
		if (MEDPCNCAIFM is CNOPAMEFNCC mEDPCNCAIFM)
		{
			BEGBHBIINNG(mEDPCNCAIFM);
		}
	}

	public override string CAGEDEEIJKO(IReadOnlyList<int> EKBAFBDLKFM, string IAAHBOJGJKI, GDEKFHEBPLB OODGHJHLMFL)
	{
		if (EKBAFBDLKFM != null && EKBAFBDLKFM.Count > 0 && OODGHJHLMFL != null && OODGHJHLMFL.MEPGNAHLAMK is HCMEGELGGDA hCMEGELGGDA && OODGHJHLMFL.HDNOFLPMLOE is HCMEGELGGDA pLKKMOJMPPO)
		{
			INNEPKDCCGK lBAGFFMFJLC = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM;
			for (int i = 0; i < EKBAFBDLKFM.Count; i++)
			{
				ABIKKKHAJBD dataById = LKPKEOCIFAI.ALPHALLLCOP.GetDataById(EKBAFBDLKFM.get_Item(i));
				bool flag = HNIJBMEOMAP.APHGJKGJLOM(lBAGFFMFJLC, dataById.MLGAODMLFIH, hCMEGELGGDA, pLKKMOJMPPO, hCMEGELGGDA);
				if (string.IsNullOrEmpty(dataById.FPGEFLMBLHH))
				{
					if (flag)
					{
						return dataById.EOHBKAJBJOF;
					}
					continue;
				}
				string[] array = dataById.FPGEFLMBLHH.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				for (int j = 0; j < array.Length; j++)
				{
					if (Convert.ToInt32(array[j]) == hCMEGELGGDA.JEMOHMDKCNI.CIENNEBFEHB.BJHIGAPDGBP && flag)
					{
						return dataById.EOHBKAJBJOF;
					}
				}
			}
		}
		return IAAHBOJGJKI;
	}

	public override void CFPBJLJNFIJ(GDEKFHEBPLB DMLAAAJAFLL, TierBuffMarker GKDMIBHGCOH)
	{
		base.CFPBJLJNFIJ(DMLAAAJAFLL, GKDMIBHGCOH);
		if (DMLAAAJAFLL is CNOPAMEFNCC cNOPAMEFNCC)
		{
			int buffId = GKDMIBHGCOH.BuffId;
			HCMEGELGGDA hCMEGELGGDA = cNOPAMEFNCC.HDNOFLPMLOE as HCMEGELGGDA;
			FPJOLKOMCBK fPJOLKOMCBK = hCMEGELGGDA?.JLDFADONOKJ(buffId);
			if (fPJOLKOMCBK != null)
			{
				int val = ((GKDMIBHGCOH.Operation == NFGHADFBKHN.AddLayer) ? (fPJOLKOMCBK.NGPABPFGPOL + 1) : (fPJOLKOMCBK.NGPABPFGPOL - 1));
				val = Math.Max(0, val);
				hCMEGELGGDA.FJPFDLKGNOA(buffId, fPJOLKOMCBK.ECPHDCOPOIK, val, fPJOLKOMCBK.AHNAJHIJAKG);
			}
		}
	}

	private void IJIKPHFODHG(CNOPAMEFNCC MEDPCNCAIFM, uint JECCPCFEEHF)
	{
		if (JECCPCFEEHF != 0)
		{
			HPHIHCPFAAD(MEDPCNCAIFM, JECCPCFEEHF);
		}
	}

	public override void CLFEDKLDAMH(GDEKFHEBPLB DMLAAAJAFLL, PJMGLJMCBAL DPGPDCIMDHA)
	{
		base.CLFEDKLDAMH(DMLAAAJAFLL, DPGPDCIMDHA);
		if (DMLAAAJAFLL is CNOPAMEFNCC mEDPCNCAIFM)
		{
			MNMAGEIHOMO(mEDPCNCAIFM, DPGPDCIMDHA);
		}
	}

	public override NCNLJOAEJGK EFNOKNLJFLE(uint ADGAEJOCILH)
	{
		return PEIMNEINELE.JINMJKMEGOE?.EFNOKNLJFLE(ADGAEJOCILH);
	}

	public override void DMGHADCHOND(AudioMarker ALIJNCEDFFP, GDEKFHEBPLB OODGHJHLMFL)
	{
		base.DMGHADCHOND(ALIJNCEDFFP, OODGHJHLMFL);
		if (ALIJNCEDFFP.AudioId != 0)
		{
			PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(ALIJNCEDFFP.AudioId);
			if (dataById != null && OODGHJHLMFL.HDNOFLPMLOE is IMIPKEGHHMP)
			{
				DEMOGNCILEI(dataById);
			}
		}
	}

	private void KDKNCAOAFIN(NKHLABCOKNA ALLFLFBFAMK)
	{
		OCAKGLHONNM = new DNNHFEBIFCB();
		OCAKGLHONNM.NPDMGKJOMDO(ALLFLFBFAMK);
	}

	public override void LKOLLIOIEBI(double KHKEMDLALPD, GDEKFHEBPLB DMLAAAJAFLL)
	{
		base.LKOLLIOIEBI(KHKEMDLALPD, DMLAAAJAFLL);
		if (!(DMLAAAJAFLL is CNOPAMEFNCC cNOPAMEFNCC))
		{
			return;
		}
		while (cNOPAMEFNCC.AAOCGOCEBGN.Count > 0)
		{
			DNIMBFEBHBP dNIMBFEBHBP = cNOPAMEFNCC.CFCJOGOLDBD;
			if (dNIMBFEBHBP == null || !cNOPAMEFNCC.AAOCGOCEBGN.Contains(dNIMBFEBHBP.JNJMGPMMKMM))
			{
				break;
			}
			cNOPAMEFNCC.AAOCGOCEBGN.Remove(dNIMBFEBHBP.JNJMGPMMKMM);
			CLPEAGHCCID(cNOPAMEFNCC, dNIMBFEBHBP);
		}
		DCIKCOJAKIK(cNOPAMEFNCC);
		DNIMBFEBHBP dNIMBFEBHBP2 = cNOPAMEFNCC.CFCJOGOLDBD;
		if (cNOPAMEFNCC.AAOCGOCEBGN.Count <= 0)
		{
			return;
		}
		foreach (PJMGLJMCBAL item in cNOPAMEFNCC.AAOCGOCEBGN)
		{
			UnityEngine.Debug.LogError((dNIMBFEBHBP2 == null) ? $"执行顺序错误，skillID = {cNOPAMEFNCC.HPMBOIHHFED} 预期执行{item} 当前不存在待执行结算数据" : $"执行顺序错误， skillID = {cNOPAMEFNCC.HPMBOIHHFED} 预期执行{item} 当前待执行 {dNIMBFEBHBP2.JNJMGPMMKMM}");
		}
		cNOPAMEFNCC.AAOCGOCEBGN.Clear();
	}

	public GEGAANEDIJH(MLGCBFDMNPA LBAGFFMFJLC, NKHLABCOKNA PELACHPOKLH)
	{
		PEIMNEINELE = LBAGFFMFJLC;
		KDKNCAOAFIN(PELACHPOKLH);
		FOKLFJGDFBB(PELACHPOKLH);
	}

	private void DOHCIBLILNF(CNOPAMEFNCC MEDPCNCAIFM)
	{
		while (MEDPCNCAIFM.HBNMIBFOBEN.Count > 0)
		{
			DNIMBFEBHBP dNIMBFEBHBP = MEDPCNCAIFM.CFCJOGOLDBD;
			if (dNIMBFEBHBP.JNJMGPMMKMM == PJMGLJMCBAL.Charge)
			{
				UnityEngine.Debug.LogError("冲锋表演无法与其他Result一起结算！");
				break;
			}
			CLPEAGHCCID(MEDPCNCAIFM, dNIMBFEBHBP);
		}
		HPJKIPPIEHL(MEDPCNCAIFM);
		PICHJPKHLKK(MEDPCNCAIFM);
	}

	private void PICHJPKHLKK(CNOPAMEFNCC MEDPCNCAIFM)
	{
		if (MEDPCNCAIFM.HBNMIBFOBEN.Count == 0)
		{
			IKLOPGBMBPM.NIOPBFDFINI(MEDPCNCAIFM.NNFMPJMFPMP.BOCMLDKPOAC, KIIHJDPHADL: true, MEDPCNCAIFM.NNFMPJMFPMP.ODJIFEFPLIO);
			MEDPCNCAIFM.INJAFAGJDNE();
		}
	}

	public override void GMCLLBHDDGA(GDEKFHEBPLB OODGHJHLMFL)
	{
		base.GMCLLBHDDGA(OODGHJHLMFL);
		if (!(OODGHJHLMFL is CNOPAMEFNCC cNOPAMEFNCC))
		{
			return;
		}
		DOHCIBLILNF(cNOPAMEFNCC);
		if (POOECGIHKDI != null)
		{
			if (POOECGIHKDI.Count > 0)
			{
				UnityEngine.Debug.LogWarning($"[SalvoFire] 技能 {cNOPAMEFNCC.HPMBOIHHFED} 正常结束时仍有 {POOECGIHKDI.Count} 个伤害载体未消费，已按原流程补结算。");
			}
			POOECGIHKDI.Clear();
			LIPCEIMLGIE = true;
		}
		NKHLABCOKNA nKHLABCOKNA = cNOPAMEFNCC.NNFMPJMFPMP;
		if (((nKHLABCOKNA == null) ? ((int?)null) : (nKHLABCOKNA.BJLEJMHIFGA?.NNAONEBBOCB - 1)) == cNOPAMEFNCC.NNFMPJMFPMP?.BJLEJMHIFGA?.GKIJLNGMOPO && cNOPAMEFNCC.MEPGNAHLAMK is HCMEGELGGDA hCMEGELGGDA)
		{
			Singleton<ICLOEBCIDHN>.Instance.HLGODHDPFFO(BKDLCFGJCEP.InterruptSkill, hCMEGELGGDA.GPNEDNDNELJ);
		}
		Singleton<ICLOEBCIDHN>.Instance.IOFBGHBMIAN(BKDLCFGJCEP.InterruptSkill);
	}

	private void NBHJJFGLPNN(LFOOFMKHCBP PEIEIOMAKFM, IList<BFMOFAPDGPC> OLCAEEFACDD)
	{
		int count = OLCAEEFACDD.Count;
		if (PEIEIOMAKFM.JNLPOGCOFOC != null)
		{
			ILNBIKJBGNJ jNLPOGCOFOC = PEIEIOMAKFM.JNLPOGCOFOC;
			int num = jNLPOGCOFOC.BEKLIFPBENB;
			int num2 = jNLPOGCOFOC.MIDPMJOAMHM;
			int num3 = jNLPOGCOFOC.KHCPNIKBHAL + jNLPOGCOFOC.POPEBMCJAHC;
			int num4 = (int)Mathf.Floor((float)num3 * 1f / (float)count);
			int num5 = 0;
			for (int i = 0; i < count; i++)
			{
				bool flag = i == count - 1;
				bool bAHAOJPLAEG = i == 0;
				num5 = (flag ? num3 : (num5 + num4));
				int num6 = 0;
				int num7 = 0;
				int pEIGOKOFDKO = 0;
				if (num >= num4)
				{
					num7 = num4;
					num6 = 0;
				}
				else
				{
					num7 = num;
					num6 = num4 - num;
				}
				int num8 = num - num2;
				if (num2 >= num)
				{
					pEIGOKOFDKO = num7;
				}
				else if (num8 < num4)
				{
					pEIGOKOFDKO = num4 - num8;
				}
				OLCAEEFACDD.get_Item(i).DGABOOPACNF(new LFFDHJPLGPD
				{
					OLGAMPAGFCE = jNLPOGCOFOC.OLGAMPAGFCE,
					BAHAOJPLAEG = bAHAOJPLAEG,
					ECMLPHCKBDP = flag,
					AFAIODMAPHE = new DCMHJHEFLHK
					{
						DNKINNAGKKE = (uint)num6,
						KHCPNIKBHAL = (uint)num5,
						OAKDMOHILFD = num,
						GPOOKNOKPHP = (uint)num7,
						LIIMLHOEIMM = num2,
						PEIGOKOFDKO = (uint)pEIGOKOFDKO,
						NNABKFKCLGO = jNLPOGCOFOC.AEBGIGLHENM,
						GFOOCHEGJGC = jNLPOGCOFOC.OLGAMPAGFCE,
						KEHIBFEAHNA = jNLPOGCOFOC.KDEKBDJHHPI,
						LCGJNNIJAIP = jNLPOGCOFOC.CFJAEBJBONN,
						GELINCIAEHE = jNLPOGCOFOC.OGPJLNPPGOC,
						ONDEJCJNEJL = (count == 1),
						PNJBKICKDLH = (jNLPOGCOFOC.JHGIIHOPKMO ? 9 : jNLPOGCOFOC.PNJBKICKDLH),
						DPILJOAINDL = jNLPOGCOFOC.FGAKCODBCLG,
						OMBDKNNCELD = jNLPOGCOFOC.OMBDKNNCELD,
						BANOLNNMFIL = (jNLPOGCOFOC.OGGFMEGPMKO != 0)
					}
				});
				num = Math.Max(0, num - num4);
				num2 = Math.Min(num, num2);
			}
		}
		if (PEIEIOMAKFM.FLPGJPKMLCB != null)
		{
			CCANLEEBCAD fLPGJPKMLCB = PEIEIOMAKFM.FLPGJPKMLCB;
			bool flag2 = fLPGJPKMLCB.GLJALHMCHHP < count;
			int num9 = (int)((!flag2) ? Mathf.Floor((float)fLPGJPKMLCB.GLJALHMCHHP / (float)count) : 0f);
			int num10 = 0;
			int num11 = fLPGJPKMLCB.GLJALHMCHHP;
			for (int j = 0; j < count; j++)
			{
				bool flag3 = j == count - 1;
				if (flag2)
				{
					num9 = FBLHENAKFPK(num11, num9, count);
					num11 = Math.Max(0, num11 - num9);
				}
				else if (flag3)
				{
					num9 = fLPGJPKMLCB.GLJALHMCHHP - num9 * (count - 1);
				}
				num10 += num9;
				OLCAEEFACDD.get_Item(j).BBOBCHAHKDG(new EPAPBEEJIPB
				{
					OLGAMPAGFCE = fLPGJPKMLCB.OLGAMPAGFCE,
					BAHAOJPLAEG = (j == 0),
					ECMLPHCKBDP = flag3,
					AFAIODMAPHE = new NMCPDIPBJFD
					{
						DNKINNAGKKE = (uint)num9,
						GLJALHMCHHP = (uint)num10,
						NNABKFKCLGO = fLPGJPKMLCB.AEBGIGLHENM,
						GFOOCHEGJGC = fLPGJPKMLCB.OLGAMPAGFCE,
						KEHIBFEAHNA = fLPGJPKMLCB.KDEKBDJHHPI,
						ONDEJCJNEJL = (count == 1),
						BANOLNNMFIL = (fLPGJPKMLCB.CEALCHEEMOC != 0)
					}
				});
			}
		}
		if (PEIEIOMAKFM.JAAAPIFMLBO != null && count > 0)
		{
			OLCAEEFACDD.get_Item(count - 1).ICBLFGNLFFA();
		}
	}

	internal void DFHPGKCDFMP()
	{
		POOECGIHKDI = new HashSet<EKMJIGDKJOE>();
		JIJKGMCFHBK = false;
		LIPCEIMLGIE = false;
	}

	private void DHEBBICGLDA(CNOPAMEFNCC MEDPCNCAIFM, long MDGKPNMCALN, bool DOAFEMGCIAP)
	{
		if (!MEDPCNCAIFM.ALEHPPIJLMF(PJMGLJMCBAL.BatchResult, out var JOCLPKEJGPM))
		{
			return;
		}
		if (JOCLPKEJGPM.Count == 0)
		{
			if (DOAFEMGCIAP)
			{
				UnityEngine.Debug.LogError("多弹道技能单独结算BatchResult不存在结算数据！");
			}
			return;
		}
		if (!(JOCLPKEJGPM.Peek() is DGLHFLFCPLH dGLHFLFCPLH))
		{
			if (DOAFEMGCIAP)
			{
				UnityEngine.Debug.LogError("预期外错误，BatchResult 下应该只存在 SourceBatchResult！");
			}
			return;
		}
		if (dGLHFLFCPLH.BPAMDEBIHLO.Count == 0)
		{
			if (DOAFEMGCIAP)
			{
				UnityEngine.Debug.LogError("多弹道技能单独结算BatchResult中目标结算数据为空！");
			}
			return;
		}
		CLBHJDDCAFI cLBHJDDCAFI = dGLHFLFCPLH.BPAMDEBIHLO.Peek();
		if (cLBHJDDCAFI.NNABKFKCLGO != MDGKPNMCALN)
		{
			dGLHFLFCPLH.HFAPKIDPFIN.Add(MDGKPNMCALN);
			return;
		}
		BDIJGBILHFJ(cLBHJDDCAFI, MEDPCNCAIFM.NNFMPJMFPMP.ODJIFEFPLIO);
		dGLHFLFCPLH.BPAMDEBIHLO.Dequeue();
		while (dGLHFLFCPLH.HFAPKIDPFIN.Count > 0 && dGLHFLFCPLH.BPAMDEBIHLO.Count > 0)
		{
			cLBHJDDCAFI = dGLHFLFCPLH.BPAMDEBIHLO.Peek();
			if (!dGLHFLFCPLH.HFAPKIDPFIN.Contains(cLBHJDDCAFI.NNABKFKCLGO))
			{
				break;
			}
			BDIJGBILHFJ(cLBHJDDCAFI, MEDPCNCAIFM.NNFMPJMFPMP.ODJIFEFPLIO);
			dGLHFLFCPLH.HFAPKIDPFIN.Remove(cLBHJDDCAFI.NNABKFKCLGO);
			dGLHFLFCPLH.BPAMDEBIHLO.Dequeue();
		}
		if (dGLHFLFCPLH.BPAMDEBIHLO.Count == 0)
		{
			JOCLPKEJGPM.Dequeue();
			KLJELJEHDJM(MEDPCNCAIFM);
		}
	}

	private bool KLJELJEHDJM(CNOPAMEFNCC MEDPCNCAIFM)
	{
		if (MEDPCNCAIFM.KLJELJEHDJM())
		{
			KBIAOOCNPBF(MEDPCNCAIFM);
			HPJKIPPIEHL(MEDPCNCAIFM);
			PICHJPKHLKK(MEDPCNCAIFM);
			return true;
		}
		return false;
	}

	private void LLBMBFBHFAM(CNOPAMEFNCC OODGHJHLMFL)
	{
		if (POOECGIHKDI == null)
		{
			return;
		}
		foreach (SortedList<double, List<BFMOFAPDGPC>> value in OODGHJHLMFL.OLCAEEFACDD.Values)
		{
			foreach (List<BFMOFAPDGPC> value2 in value.Values)
			{
				foreach (BFMOFAPDGPC item in value2)
				{
					if (item.FKAKMCJCOMF.Count > 0 || item.ILIOHHJGFEC.Count > 0 || item.ELFLLAMOLHD)
					{
						POOECGIHKDI.Add(item);
					}
				}
			}
		}
		JIJKGMCFHBK = POOECGIHKDI.Count > 0;
	}

	public override void OEONAJFANMG(DelaySkillMarker PJIFHJNKMCP)
	{
		base.OEONAJFANMG(PJIFHJNKMCP);
		OCAKGLHONNM?.GIIBKAMBJND();
	}

	public override void BDDLAOHEOEC(GDEKFHEBPLB DMLAAAJAFLL)
	{
		base.BDDLAOHEOEC(DMLAAAJAFLL);
		if (DMLAAAJAFLL is CNOPAMEFNCC mEDPCNCAIFM)
		{
			DOHCIBLILNF(mEDPCNCAIFM);
		}
	}

	private void EOIFMHNFPNN(BOKIHGAIAGG BJNGHCLFJAL, CNOPAMEFNCC MEDPCNCAIFM)
	{
		IReadOnlyList<uint> readOnlyList = MEDPCNCAIFM.NNFMPJMFPMP.EOKPNDLIHHL;
		if (readOnlyList == null || readOnlyList.Count == 0)
		{
			return;
		}
		int pFNPEEJGDCC = MEDPCNCAIFM.NNFMPJMFPMP.BNFMIPDHKBK;
		PJMCJFAEDFP pJMCJFAEDFP = PEIMNEINELE.JINMJKMEGOE.HEKPCLACADD(pFNPEEJGDCC);
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(readOnlyList.get_Item(i));
			IKCHAJCEOOO iEELGIJIDAL = new IKCHAJCEOOO(nCNLJOAEJGK.DNDDFBCEICN);
			foreach (NIAEJFHAPLL item in BJNGHCLFJAL.MBNAMDEHCGB)
			{
				if (item.BJHCINKIEBB.Equals("MagicField") && item is BDOGBKFKIHD bDOGBKFKIHD)
				{
					bDOGBKFKIHD.JNEBBBIFBPC(iEELGIJIDAL);
				}
			}
		}
		foreach (NIAEJFHAPLL item2 in BJNGHCLFJAL.MBNAMDEHCGB)
		{
			if (item2.BJHCINKIEBB.Equals("MagicField") && item2 is BDOGBKFKIHD bDOGBKFKIHD2)
			{
				bDOGBKFKIHD2.EIFBGCJNDIM();
			}
		}
	}

	private void MPJNDHONDBE(LFFDHJPLGPD KGCGKNPFHGD)
	{
		if (KGCGKNPFHGD.BAHAOJPLAEG && KGCGKNPFHGD.AFAIODMAPHE.PNJBKICKDLH != 9 && KGCGKNPFHGD.AFAIODMAPHE.OMBDKNNCELD)
		{
			long nNABKFKCLGO = KGCGKNPFHGD.AFAIODMAPHE.NNABKFKCLGO;
			if (Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(nNABKFKCLGO) != null)
			{
				CJNHBNIKHAO cJNHBNIKHAO = Singleton<INILNBIPACN>.Instance.IDOCLMMMDFD(LKPKEOCIFAI.CJBBBNEDPJE.AJIBFCBOAMJ, new HBLOAPNMMHD(nNABKFKCLGO, KJJGJOKJEMG.eRole), nNABKFKCLGO);
				cJNHBNIKHAO.MBCNPHKFDPN(CDOJPCMCFID.eBindTransNoRotate, PIMILFHPNJI.ChestNode);
				cJNHBNIKHAO.PADJHECFOCO();
			}
		}
	}

	public override void FAGHHFMMNLH(BOKIHGAIAGG BJNGHCLFJAL)
	{
		if (BJNGHCLFJAL == null)
		{
			UnityEngine.Debug.LogError("[Gf2SlgSkillTimelineAdapter.OnInit] instance == null");
		}
		base.FAGHHFMMNLH(BJNGHCLFJAL);
		TimelineAsset timelineAsset = BJNGHCLFJAL.KPOLCAJCBNO;
		if (timelineAsset == null)
		{
			UnityEngine.Debug.LogError("[Gf2SlgSkillTimelineAdapter.OnInit] playableDirector == null" + BJNGHCLFJAL.HMCIPCHCCCH?.GNDOEIPPEHC?.IHCHOJFOAAJ);
		}
		KFNCAGMPFDM = false;
		IEnumerable<TrackAsset> outputTracks = timelineAsset.GetOutputTracks();
		if (outputTracks == null)
		{
			UnityEngine.Debug.LogError("[Gf2SlgSkillTimelineAdapter.OnInit] tracks == null");
		}
		int num = 0;
		foreach (TrackAsset item in outputTracks)
		{
			if (item == null)
			{
				UnityEngine.Debug.LogError($"[Gf2SlgSkillTimelineAdapter.OnInit] trackAsset == null at index {num}, instance={BJNGHCLFJAL}");
			}
			if (item is BuffMarkerTrack buffMarkerTrack && buffMarkerTrack.GetMarkers() is List<IMarker> list)
			{
				list.Sort((IMarker a, IMarker b) => (int)a.time * 1000 - (int)b.time * 1000);
			}
			num++;
		}
	}

	public override void MPPDGCCHJLM(int EKBHLHACOJD, GDEKFHEBPLB DMLAAAJAFLL)
	{
		base.MPPDGCCHJLM(EKBHLHACOJD, DMLAAAJAFLL);
		if (DMLAAAJAFLL.MEPGNAHLAMK is HCMEGELGGDA)
		{
			uint num = DMLAAAJAFLL.MEPGNAHLAMK.BHHDFGNPJGE.GPNEDNDNELJ;
			Vector3 eFBOLMMBNJF = EFNOKNLJFLE(num).DNDDFBCEICN;
			JIOAFLMMDNB dGJLJFPPCAC = new JIOAFLMMDNB(DMLAAAJAFLL.HDNOFLPMLOE, num, EKBHLHACOJD, JIOAFLMMDNB.IDDLMODFHIL.Turn)
			{
				EFBOLMMBNJF = eFBOLMMBNJF
			};
			DMLAAAJAFLL.HDNOFLPMLOE.NFDMPGHFJGI(dGJLJFPPCAC);
		}
	}

	private void MNMAGEIHOMO(CNOPAMEFNCC MEDPCNCAIFM, PJMGLJMCBAL PAPJDGEPNMB)
	{
		if (MEDPCNCAIFM.ALEHPPIJLMF(PAPJDGEPNMB, out var JOCLPKEJGPM))
		{
			switch (PAPJDGEPNMB)
			{
			case PJMGLJMCBAL.Charge:
				IIJIFLMCOFF(MEDPCNCAIFM, JOCLPKEJGPM);
				break;
			case PJMGLJMCBAL.Movement:
				PDEDCJFICPE(MEDPCNCAIFM, JOCLPKEJGPM);
				break;
			case PJMGLJMCBAL.Aboard:
				JMDCNAMIONA(MEDPCNCAIFM, JOCLPKEJGPM);
				break;
			case PJMGLJMCBAL.Rotate:
				JIHIFPBPGKI(MEDPCNCAIFM, JOCLPKEJGPM);
				break;
			default:
				LJEBECDJMFE(MEDPCNCAIFM, JOCLPKEJGPM);
				break;
			}
		}
	}

	public static void NENHNPOMHCE(DNJBEJGCEKM IHIJNGMLPPK, CameraLoadMarker KHBGGLIGKEL)
	{
		if (IHIJNGMLPPK.NGKDJOAJPGD is NKHLABCOKNA dMLAAAJAFLL && KHBGGLIGKEL.IncludeSubSkillTargets)
		{
			IHIJNGMLPPK.HPBNKJPDKIC("TriggerTargets", (object)dMLAAAJAFLL.NBCBCLEGCAN());
		}
		IHIJNGMLPPK.HPBNKJPDKIC("ModifyAttackerByBattleObject", (object)KHBGGLIGKEL.IsBattleObjectSkill);
		IHIJNGMLPPK.HPBNKJPDKIC("AutoModeImpulseGain", (object)KHBGGLIGKEL.AutoModeImpulseGain);
		IHIJNGMLPPK.HPBNKJPDKIC("CustomAutoCamera", (object)KHBGGLIGKEL.CustomAutoCamera);
		IHIJNGMLPPK.HPBNKJPDKIC("CustomAutoCameraTopPriority", (object)KHBGGLIGKEL.IsTopPriority);
		if (KHBGGLIGKEL.CameraId == 0)
		{
			if (string.IsNullOrEmpty(KHBGGLIGKEL.CustomAutoCamera))
			{
				UnityEngine.Debug.LogError("技能镜头配置 CameraId = 0 且 CustomAutoCamera 未填写！");
				return;
			}
			IHIJNGMLPPK.HPBNKJPDKIC("TargetSkillCameraEvent", (object)221059u);
		}
		else
		{
			APGPNMKLKHB aPGPNMKLKHB = HOMJKCMHFCE.PHJGHEGGGIH(KHBGGLIGKEL.CameraId);
			if (aPGPNMKLKHB == null)
			{
				UnityEngine.Debug.LogError($"技能镜头无法读取到配置 CameraData id  = {KHBGGLIGKEL.CameraId}");
			}
			IHIJNGMLPPK.HPBNKJPDKIC("SkillCameraData", (object)aPGPNMKLKHB);
			IHIJNGMLPPK.HPBNKJPDKIC("TargetSkillCameraEvent", (object)221025u);
		}
		IHIJNGMLPPK.LOICCCNFFCA();
	}

	public override void LHFMGIIJMGG(BOKIHGAIAGG BJNGHCLFJAL)
	{
		KMCFGLDFDKF kMCFGLDFDKF = new KMCFGLDFDKF(BJNGHCLFJAL, BJNGHCLFJAL.HMCIPCHCCCH.HDNOFLPMLOE.GPNEDNDNELJ);
		kMCFGLDFDKF.PADJHECFOCO();
		IEDPHCGHNPO.LBOBGMADOCK(kMCFGLDFDKF);
	}

	private void FOKLFJGDFBB(NKHLABCOKNA MBAFEMAKGLC)
	{
		CHLJKJPGIDL = new DNJBEJGCEKM(545u, null);
		GEDOJPFMCMG iMBDBDFDNLH = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(MBAFEMAKGLC.OLGAMPAGFCE);
		CHLJKJPGIDL.HPBNKJPDKIC("SkillAttacker", (object)iMBDBDFDNLH);
		CHLJKJPGIDL.NGKDJOAJPGD = MBAFEMAKGLC;
		HBLOAPNMMHD iEELGIJIDAL = MBAFEMAKGLC.JNJPFNCPPEP;
		CHLJKJPGIDL.HPBNKJPDKIC("TriggerTargets", (object)MBAFEMAKGLC.GADMABPMALH.NBCBCLEGCAN());
		if (iEELGIJIDAL.NLCEOGLCJCH == KJJGJOKJEMG.eRole || iEELGIJIDAL.NLCEOGLCJCH == KJJGJOKJEMG.eBodyPart)
		{
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(iEELGIJIDAL.GPNEDNDNELJ);
			BOJFGPGNBNC bOJFGPGNBNC = gEDOJPFMCMG.AEMIODFJKKJ as BOJFGPGNBNC;
			CHLJKJPGIDL.HPBNKJPDKIC("SkillTargetRole", (object)gEDOJPFMCMG);
			CHLJKJPGIDL.HPBNKJPDKIC("SkillTargetPos", (object)iEELGIJIDAL.BLHBGEOOKFB());
			CHLJKJPGIDL.HPBNKJPDKIC("HurtRolePos", (object)bOJFGPGNBNC.BIMLIPCAPBJ.position);
			CHLJKJPGIDL.HPBNKJPDKIC("hurtRoleDir", (object)bOJFGPGNBNC.BIMLIPCAPBJ.rotation);
		}
		else
		{
			CHLJKJPGIDL.HPBNKJPDKIC("SkillTargetRole", (object)null);
			CHLJKJPGIDL.HPBNKJPDKIC("SkillTargetPos", (object)iEELGIJIDAL.BLHBGEOOKFB());
			CHLJKJPGIDL.HPBNKJPDKIC("HurtRolePos", (object)Vector3.zero);
			CHLJKJPGIDL.HPBNKJPDKIC("hurtRoleDir", (object)Quaternion.LookRotation(Vector3.forward));
		}
	}

	public override void EDEHFJHNFAJ(EKMJIGDKJOE OBLLEGMKPOF, BOKIHGAIAGG ENHHDNEJIAF, bool GPNOLHAILDI = false, bool PGMEGOBINBD = false, float NLEPJEHDPIN = -1f)
	{
		base.EDEHFJHNFAJ(OBLLEGMKPOF, ENHHDNEJIAF, GPNOLHAILDI, PGMEGOBINBD, NLEPJEHDPIN);
		bool mJGPJOGEBLB = ENHHDNEJIAF.HMCIPCHCCCH is CNOPAMEFNCC cNOPAMEFNCC && cNOPAMEFNCC.NNFMPJMFPMP.ODJIFEFPLIO;
		bool flag = OBLLEGMKPOF.ELFLLAMOLHD;
		long num = 0L;
		bool flag2 = false;
		bool flag3 = false;
		foreach (LFFDHJPLGPD item in OBLLEGMKPOF.FKAKMCJCOMF)
		{
			flag2 = true;
			DCMHJHEFLHK aFAIODMAPHE = item.AFAIODMAPHE;
			aFAIODMAPHE.JHBIEEJNNOI = NLEPJEHDPIN;
			if (!IKLOPGBMBPM.BFGMNEIEKJB(mJGPJOGEBLB, (int)aFAIODMAPHE.KHCPNIKBHAL))
			{
				PEIMNEINELE.DBKDFKOEEIF.SendMessage(101091u, aFAIODMAPHE);
			}
			flag |= item.ECMLPHCKBDP;
			num = item.AFAIODMAPHE.NNABKFKCLGO;
			MPJNDHONDBE(item);
			if (item.BAHAOJPLAEG && ENHHDNEJIAF.HMCIPCHCCCH is CNOPAMEFNCC cNOPAMEFNCC2)
			{
				GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(item.AFAIODMAPHE.NNABKFKCLGO);
				if (cNOPAMEFNCC2.NNFMPJMFPMP.BJLEJMHIFGA != null && gEDOJPFMCMG.AEMIODFJKKJ is BOJFGPGNBNC && cNOPAMEFNCC2.NNFMPJMFPMP.BJLEJMHIFGA.GKIJLNGMOPO == 0 && gEDOJPFMCMG is HCMEGELGGDA { GPNEDNDNELJ: var num2 } hCMEGELGGDA && num2 == cNOPAMEFNCC2.MEPGNAHLAMK?.GPNEDNDNELJ)
				{
					Singleton<ICLOEBCIDHN>.Instance.ACEIALCAGCA(BKDLCFGJCEP.InterruptSkill, hCMEGELGGDA.GPNEDNDNELJ, hCMEGELGGDA.JEMOHMDKCNI, 0.1f);
				}
			}
		}
		foreach (EPAPBEEJIPB item2 in OBLLEGMKPOF.ILIOHHJGFEC)
		{
			NMCPDIPBJFD aFAIODMAPHE2 = item2.AFAIODMAPHE;
			aFAIODMAPHE2.LFEDGMHCEJM = NLEPJEHDPIN;
			int nPEJFCGFBMN = (int)(aFAIODMAPHE2.ONDEJCJNEJL ? aFAIODMAPHE2.DNKINNAGKKE : aFAIODMAPHE2.GLJALHMCHHP);
			if (!IKLOPGBMBPM.BFGMNEIEKJB(mJGPJOGEBLB, nPEJFCGFBMN))
			{
				PEIMNEINELE.DBKDFKOEEIF.SendMessage(101092u, aFAIODMAPHE2);
			}
			num = item2.AFAIODMAPHE.NNABKFKCLGO;
			flag |= item2.ECMLPHCKBDP;
			flag3 = true;
		}
		if (flag)
		{
			if (GPNOLHAILDI && num > 0)
			{
				GBKFCBIHKOA(ENHHDNEJIAF.HMCIPCHCCCH, num);
			}
			else if (PGMEGOBINBD)
			{
				if (!KFNCAGMPFDM)
				{
					KFNCAGMPFDM = true;
					if (flag2)
					{
						CLFEDKLDAMH(ENHHDNEJIAF.HMCIPCHCCCH, PJMGLJMCBAL.Hurt);
					}
					if (flag3)
					{
						CLFEDKLDAMH(ENHHDNEJIAF.HMCIPCHCCCH, PJMGLJMCBAL.Heal);
						CLFEDKLDAMH(ENHHDNEJIAF.HMCIPCHCCCH, PJMGLJMCBAL.SpecialRecovery);
					}
				}
			}
			else
			{
				if (flag2)
				{
					CLFEDKLDAMH(ENHHDNEJIAF.HMCIPCHCCCH, PJMGLJMCBAL.Hurt);
				}
				if (flag3)
				{
					CLFEDKLDAMH(ENHHDNEJIAF.HMCIPCHCCCH, PJMGLJMCBAL.Heal);
					CLFEDKLDAMH(ENHHDNEJIAF.HMCIPCHCCCH, PJMGLJMCBAL.SpecialRecovery);
				}
			}
		}
		POOECGIHKDI?.Remove(OBLLEGMKPOF);
	}

	private void HPHIHCPFAAD(CNOPAMEFNCC MEDPCNCAIFM, uint JECCPCFEEHF)
	{
		if (JECCPCFEEHF == 0 || !MEDPCNCAIFM.ALEHPPIJLMF(PJMGLJMCBAL.Buff, out var JOCLPKEJGPM))
		{
			return;
		}
		while (JOCLPKEJGPM.Count > 0)
		{
			HHJPNBNEKKO hHJPNBNEKKO = JOCLPKEJGPM.Peek();
			if (hHJPNBNEKKO.MDOEPDEILIN.GHNIPGEEMII.MCECGOJNAPA != JECCPCFEEHF)
			{
				break;
			}
			IKLOPGBMBPM.PLMJCJIANLP(hHJPNBNEKKO.MDOEPDEILIN, KIIHJDPHADL: true, MEDPCNCAIFM.NNFMPJMFPMP.ODJIFEFPLIO);
			JOCLPKEJGPM.Dequeue();
		}
		KLJELJEHDJM(MEDPCNCAIFM);
	}

	public override bool GPKHBCJMCAF(GDEKFHEBPLB DMLAAAJAFLL, BuffTierCondition FJPEDDJOIPP, IKCHAJCEOOO IEELGIJIDAL)
	{
		if (FJPEDDJOIPP.Enable && DMLAAAJAFLL is CNOPAMEFNCC cNOPAMEFNCC)
		{
			HCMEGELGGDA hCMEGELGGDA = null;
			if (FJPEDDJOIPP.BuffOwnerFilter == MMOHJBOCFCE.Maker && cNOPAMEFNCC.HDNOFLPMLOE is HCMEGELGGDA hCMEGELGGDA2)
			{
				hCMEGELGGDA = hCMEGELGGDA2;
			}
			if (FJPEDDJOIPP.BuffOwnerFilter == MMOHJBOCFCE.Target && IEELGIJIDAL.MEPGNAHLAMK is HCMEGELGGDA hCMEGELGGDA3)
			{
				hCMEGELGGDA = hCMEGELGGDA3;
			}
			if (hCMEGELGGDA == null)
			{
				return true;
			}
			int num = 0;
			foreach (FPJOLKOMCBK item in hCMEGELGGDA.DIKIAIPKKEG)
			{
				if (!item.LADOMFNPHAO && FJPEDDJOIPP.BuffGroup.Contains(item.MCECGOJNAPA))
				{
					num += item.NGPABPFGPOL;
				}
			}
			if (FJPEDDJOIPP.IncludePreAddBuffs && cNOPAMEFNCC.FDDKHOGNMIH != null)
			{
				foreach (KeyValuePair<int, int> item2 in cNOPAMEFNCC.FDDKHOGNMIH)
				{
					if (FJPEDDJOIPP.BuffGroup.Contains(item2.Key))
					{
						num += item2.Value;
					}
				}
			}
			return FJPEDDJOIPP.CompareOperator switch
			{
				IAMFJCPHAJN.Equal => num == FJPEDDJOIPP.TotalTier, 
				IAMFJCPHAJN.GreaterThan => num > FJPEDDJOIPP.TotalTier, 
				IAMFJCPHAJN.LessThan => num < FJPEDDJOIPP.TotalTier, 
				IAMFJCPHAJN.GreaterThanOrEqual => num >= FJPEDDJOIPP.TotalTier, 
				IAMFJCPHAJN.LessThanOrEqual => num <= FJPEDDJOIPP.TotalTier, 
				_ => num == FJPEDDJOIPP.TotalTier, 
			};
		}
		return base.GPKHBCJMCAF(DMLAAAJAFLL, FJPEDDJOIPP, IEELGIJIDAL);
	}

	public override void OMOEGAMLLHN(bool ECACABAAFDJ)
	{
		base.OMOEGAMLLHN(ECACABAAFDJ);
		Singleton<MessageSystemEx>.Instance.SendMessage(221058u, ECACABAAFDJ);
	}

	private void GEFNPPFBEBI(BOKIHGAIAGG BJNGHCLFJAL, CNOPAMEFNCC MEDPCNCAIFM)
	{
		foreach (DNIMBFEBHBP item in MEDPCNCAIFM.HBNMIBFOBEN)
		{
			string mHCLLDKNEPE = item.JNJMGPMMKMM.ToString();
			foreach (HBLOAPNMMHD item2 in KJBDHJNNEGK(item, MEDPCNCAIFM.LEMNENGFMGC))
			{
				KPHJNKJDNFL(mHCLLDKNEPE, item2, BJNGHCLFJAL, MEDPCNCAIFM);
				switch (item2.NLCEOGLCJCH)
				{
				case KJJGJOKJEMG.eRole:
				{
					GEDOJPFMCMG gEDOJPFMCMG2 = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(item2.GPNEDNDNELJ);
					LKPBLGBPFFJ hLENOEFFOKD2 = new LKPBLGBPFFJ(gEDOJPFMCMG2.LJBPBDCPGBG(), gEDOJPFMCMG2.LNEOJBMMHAL());
					MEDPCNCAIFM.ILABONALNDK(hLENOEFFOKD2);
					break;
				}
				case KJJGJOKJEMG.eBodyPart:
				{
					GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(item2.GPNEDNDNELJ);
					LKPBLGBPFFJ hLENOEFFOKD = new LKPBLGBPFFJ(gEDOJPFMCMG.LJBPBDCPGBG(), gEDOJPFMCMG.LNEOJBMMHAL());
					MEDPCNCAIFM.ILABONALNDK(hLENOEFFOKD);
					break;
				}
				}
			}
		}
		foreach (NIAEJFHAPLL item3 in BJNGHCLFJAL.MBNAMDEHCGB)
		{
			if (item3 is BDOGBKFKIHD bDOGBKFKIHD)
			{
				bDOGBKFKIHD.EIFBGCJNDIM();
			}
		}
	}

	public override void NILJBAPIIHD(GDEKFHEBPLB DMLAAAJAFLL, uint JECCPCFEEHF)
	{
		base.NILJBAPIIHD(DMLAAAJAFLL, JECCPCFEEHF);
		if (DMLAAAJAFLL is CNOPAMEFNCC mEDPCNCAIFM)
		{
			IJIKPHFODHG(mEDPCNCAIFM, JECCPCFEEHF);
		}
	}

	private void DCIKCOJAKIK(CNOPAMEFNCC OODGHJHLMFL)
	{
		if (POOECGIHKDI == null || LIPCEIMLGIE || !JIJKGMCFHBK || POOECGIHKDI.Count != 0 || OODGHJHLMFL.AAOCGOCEBGN.Count != 0)
		{
			return;
		}
		foreach (DNIMBFEBHBP item in OODGHJHLMFL.HBNMIBFOBEN)
		{
			if (item.JNJMGPMMKMM == PJMGLJMCBAL.Hurt || item.JNJMGPMMKMM == PJMGLJMCBAL.Heal || item.JNJMGPMMKMM == PJMGLJMCBAL.SpecialRecovery || item.JNJMGPMMKMM == PJMGLJMCBAL.BatchResult)
			{
				return;
			}
		}
		LIPCEIMLGIE = true;
	}

	public override void PBABPKDMMDF(BOKIHGAIAGG BJNGHCLFJAL)
	{
		base.PBABPKDMMDF(BJNGHCLFJAL);
		if (BJNGHCLFJAL.HMCIPCHCCCH is CNOPAMEFNCC cNOPAMEFNCC)
		{
			GEFNPPFBEBI(BJNGHCLFJAL, cNOPAMEFNCC);
			EOIFMHNFPNN(BJNGHCLFJAL, cNOPAMEFNCC);
			cNOPAMEFNCC.AKEJAOHOOBI(BJNGHCLFJAL.KPOLCAJCBNO, BJNGHCLFJAL.MBNAMDEHCGB);
			OIKKIBFKHGJ(cNOPAMEFNCC);
			COIMCADFFAB(cNOPAMEFNCC);
			LLBMBFBHFAM(cNOPAMEFNCC);
		}
	}

	public override void KEGNMDBEALA(int EKBHLHACOJD, Vector3 DHGMFPJDFNG, GDEKFHEBPLB DMLAAAJAFLL)
	{
		base.KEGNMDBEALA(EKBHLHACOJD, DHGMFPJDFNG, DMLAAAJAFLL);
		if (DMLAAAJAFLL.MEPGNAHLAMK is HCMEGELGGDA)
		{
			Vector3 vector = DMLAAAJAFLL.HDNOFLPMLOE.JILALONNJLE.BMPKMJAHGJB;
			Vector3 vector2 = DMLAAAJAFLL.HDNOFLPMLOE.JILALONNJLE.KEDKDBNFCJF;
			Vector3 vector3 = Quaternion.Euler(DHGMFPJDFNG) * vector2;
			Vector3 eFBOLMMBNJF = vector + vector3 * 100f;
			JIOAFLMMDNB dGJLJFPPCAC = new JIOAFLMMDNB(DMLAAAJAFLL.HDNOFLPMLOE, 0u, EKBHLHACOJD, JIOAFLMMDNB.IDDLMODFHIL.Turn)
			{
				EFBOLMMBNJF = eFBOLMMBNJF
			};
			DMLAAAJAFLL.HDNOFLPMLOE.NFDMPGHFJGI(dGJLJFPPCAC);
		}
		else
		{
			Vector3 vector4 = DMLAAAJAFLL.HDNOFLPMLOE.JILALONNJLE.KEDKDBNFCJF;
			Vector3 iMBDBDFDNLH = Quaternion.Euler(DHGMFPJDFNG) * vector4;
			DMLAAAJAFLL.HDNOFLPMLOE.JILALONNJLE.KEDKDBNFCJF = iMBDBDFDNLH;
		}
	}

	private int FBLHENAKFPK(int PHLAELBJCNK, int PBBNFEKLCHD, int BLCHDBKBBIG)
	{
		return Math.Max(0, (PHLAELBJCNK - PBBNFEKLCHD) / BLCHDBKBBIG + HIHEIMDGKII.Next(0, (PHLAELBJCNK <= PBBNFEKLCHD) ? 1 : 2));
	}

	private bool KPHJNKJDNFL(string MHCLLDKNEPE, HBLOAPNMMHD IEELGIJIDAL, BOKIHGAIAGG BJNGHCLFJAL, CNOPAMEFNCC MEDPCNCAIFM)
	{
		IKCHAJCEOOO iEELGIJIDAL;
		if (IEELGIJIDAL.NLCEOGLCJCH == KJJGJOKJEMG.eGrid)
		{
			NCNLJOAEJGK nCNLJOAEJGK = PEIMNEINELE.JINMJKMEGOE.EFNOKNLJFLE((uint)IEELGIJIDAL.GPNEDNDNELJ);
			iEELGIJIDAL = new IKCHAJCEOOO(nCNLJOAEJGK.DNDDFBCEICN);
		}
		else
		{
			if (IEELGIJIDAL.NLCEOGLCJCH != KJJGJOKJEMG.eRole && IEELGIJIDAL.NLCEOGLCJCH != KJJGJOKJEMG.eBodyPart)
			{
				return false;
			}
			GEDOJPFMCMG gEDOJPFMCMG = PEIMNEINELE.DKOAFMOOAJI.FCEHIPINJJN(IEELGIJIDAL.GPNEDNDNELJ);
			if (gEDOJPFMCMG == null)
			{
				UnityEngine.Debug.LogError($"预期外错误，无法找到目标角色{IEELGIJIDAL.GPNEDNDNELJ}");
				return true;
			}
			iEELGIJIDAL = new IKCHAJCEOOO(gEDOJPFMCMG.LJBPBDCPGBG(), gEDOJPFMCMG.LNEOJBMMHAL());
		}
		bool result = true;
		foreach (NIAEJFHAPLL item in BJNGHCLFJAL.MBNAMDEHCGB)
		{
			if (item.BJHCINKIEBB.Equals(MHCLLDKNEPE) && item is BDOGBKFKIHD bDOGBKFKIHD)
			{
				result = false;
				bDOGBKFKIHD.JNEBBBIFBPC(iEELGIJIDAL);
			}
		}
		return result;
	}

	private void PDEDCJFICPE(CNOPAMEFNCC MEDPCNCAIFM, DNIMBFEBHBP BMBOOMJCIEM)
	{
		if (BMBOOMJCIEM.Count == 0)
		{
			UnityEngine.Debug.LogError("预期外错误，待执行的位移结算数据为空！");
			return;
		}
		while (BMBOOMJCIEM.Count > 0)
		{
			HHJPNBNEKKO hHJPNBNEKKO = BMBOOMJCIEM.Dequeue();
			foreach (PBNNMNLLBDO item in hHJPNBNEKKO.MDOEPDEILIN.EECGLANFGAP.BPAMDEBIHLO)
			{
				if (item.NNABKFKCLGO == 0L)
				{
					UnityEngine.Debug.LogError($"位移目标ID为0！SkillID={MEDPCNCAIFM.HPMBOIHHFED} DisplacementID={item.HIEIAKBBOAE} HasSyncData={item.LELMNNBJEFA != null} TargetResultsCount={item.BPAMDEBIHLO.Count}");
				}
				PFHBHGJBDBP.PADJHECFOCO(this, item, MEDPCNCAIFM.NNFMPJMFPMP.ODJIFEFPLIO);
			}
			foreach (GCENHIFKCIF item2 in hHJPNBNEKKO.MDOEPDEILIN.DGHIFOILNPO)
			{
				IKLOPGBMBPM.OONAGIBANIC(item2);
			}
		}
		KLJELJEHDJM(MEDPCNCAIFM);
	}

	private void LJEBECDJMFE(CNOPAMEFNCC MEDPCNCAIFM, DNIMBFEBHBP KDEJBJPMOKM)
	{
		if (KDEJBJPMOKM.Count == 0)
		{
			UnityEngine.Debug.LogError("预期外错误，待执行的结算数据为空！");
		}
		else
		{
			BKAPBGJPHDD(MEDPCNCAIFM, KDEJBJPMOKM);
		}
	}

	private void BEGBHBIINNG(CNOPAMEFNCC MEDPCNCAIFM)
	{
		if (!MEDPCNCAIFM.NAIABGJKADP)
		{
			return;
		}
		foreach (GCENHIFKCIF item in MEDPCNCAIFM.HFNMLIJFDEM)
		{
			IKLOPGBMBPM.JJCDNNLIPNN(item, KIIHJDPHADL: true, MEDPCNCAIFM.NNFMPJMFPMP.ODJIFEFPLIO);
			IKLOPGBMBPM.OONAGIBANIC(item);
		}
		foreach (long kPKAJOLHEIum in MEDPCNCAIFM.KPKAJOLHEIA)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101035u, kPKAJOLHEIum, OJBCJDBKIIP.KFEPNBEHGIC);
		}
	}

	private void NBHJJFGLPNN(Dictionary<BFPHKFOMFHD, LFOOFMKHCBP> ELPCHDDGFPI, IList<BFMOFAPDGPC> OLCAEEFACDD)
	{
		foreach (KeyValuePair<BFPHKFOMFHD, LFOOFMKHCBP> item in ELPCHDDGFPI)
		{
			NBHJJFGLPNN(item.Value, OLCAEEFACDD);
		}
	}
}
