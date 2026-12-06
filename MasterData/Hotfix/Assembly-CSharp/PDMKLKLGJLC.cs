using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.Playables;

public class PDMKLKLGJLC : global::GHFAAMMIEKH<FNGMJBPNEIF>
{
	[CompilerGenerated]
	private sealed class BDPNOHCCNBG
	{
		public PDMKLKLGJLC _003C_003E4__this;

		public DOIAAKIFOEE.JEIFNAKHAIM primeTimeScale;

		public BDPNOHCCNBG()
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
	private sealed class IABLPECBPBB
	{
		public List<HCMEGELGGDA> roles;

		public bool enabled;

		public BDPNOHCCNBG CS_0024_003C_003E8__locals1;

		internal void ICJEBCHAKAF(bool isSkip)
		{
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGINJPHMCPM = enabled;
			Singleton<MessageSystemEx>.Instance.SendMessage(101140u, true);
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.MMMEBNLMPOD(ECACABAAFDJ: true);
			if (CS_0024_003C_003E8__locals1._003C_003E4__this.MAEJIINHCMH.MBBABFGIIPJ && roles != null)
			{
				foreach (HCMEGELGGDA item in roles)
				{
					item.JEMOHMDKCNI.OGBAHCALEMB = false;
				}
				global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobal(roles);
			}
			CS_0024_003C_003E8__locals1._003C_003E4__this.GDCDALOHFHG.JEMOHMDKCNI.FOILKELLMPC(0);
			foreach (GIINKEMJOJA item2 in CS_0024_003C_003E8__locals1._003C_003E4__this.GDCDALOHFHG.BONNJGHCNBD)
			{
				((BOJFGPGNBNC)item2.KANGBKKPBOB()).FOILKELLMPC(0);
			}
			CS_0024_003C_003E8__locals1._003C_003E4__this.GDCDALOHFHG.IILFOCDAFBK();
			if (isSkip)
			{
				Singleton<EAFCGEBEOOI>.Instance.OMLLIAFNJAH(CS_0024_003C_003E8__locals1._003C_003E4__this.JJBFCNEGNBM);
				CS_0024_003C_003E8__locals1._003C_003E4__this.JJBFCNEGNBM = null;
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(101193u, CS_0024_003C_003E8__locals1.primeTimeScale);
			Singleton<MessageSystemEx>.Instance.SendMessage(610u, CS_0024_003C_003E8__locals1._003C_003E4__this.GDCDALOHFHG.GPNEDNDNELJ);
			CS_0024_003C_003E8__locals1._003C_003E4__this.KIKIGOOBEJP();
		}

		public IABLPECBPBB()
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

		internal void PPGJNDJMJJG(PlayableDirector director)
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.GDCDALOHFHG.JEMOHMDKCNI.OGBAHCALEMB = false;
			CS_0024_003C_003E8__locals1._003C_003E4__this.GDCDALOHFHG.JEMOHMDKCNI.FOILKELLMPC(0, NFLBBPIPLCH: true);
			foreach (GIINKEMJOJA item in CS_0024_003C_003E8__locals1._003C_003E4__this.GDCDALOHFHG.BONNJGHCNBD)
			{
				((BOJFGPGNBNC)item.KANGBKKPBOB()).FOILKELLMPC(0, NFLBBPIPLCH: true);
			}
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGINJPHMCPM = false;
			Singleton<MessageSystemEx>.Instance.SendMessage(101140u, false);
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.MMMEBNLMPOD(ECACABAAFDJ: false);
			if (CS_0024_003C_003E8__locals1.primeTimeScale != DOIAAKIFOEE.JEIFNAKHAIM.Normal)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(101193u, DOIAAKIFOEE.JEIFNAKHAIM.Normal);
			}
			if (CS_0024_003C_003E8__locals1._003C_003E4__this.MAEJIINHCMH.MBBABFGIIPJ)
			{
				roles = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
				Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.DBGMCFJCLMG(roles, Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG);
				for (int num = roles.Count - 1; num >= 0; num--)
				{
					HCMEGELGGDA hCMEGELGGDA = roles.get_Item(num);
					if (hCMEGELGGDA != CS_0024_003C_003E8__locals1._003C_003E4__this.GDCDALOHFHG && hCMEGELGGDA.JEMOHMDKCNI != null)
					{
						hCMEGELGGDA.JEMOHMDKCNI.OGBAHCALEMB = true;
					}
					else
					{
						roles.RemoveAt(num);
					}
				}
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(642u, CS_0024_003C_003E8__locals1._003C_003E4__this.GDCDALOHFHG);
			CS_0024_003C_003E8__locals1._003C_003E4__this.JJBFCNEGNBM = Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(CS_0024_003C_003E8__locals1._003C_003E4__this.ENICFEPPDOI(director));
		}
	}

	[CompilerGenerated]
	private sealed class CEBDOGJPIBI : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlayableDirector director;

		public PDMKLKLGJLC _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 3.912899E-23f;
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
				_ = 3.912899E-23f;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public CEBDOGJPIBI(int _003C_003E1__state)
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
			PDMKLKLGJLC pDMKLKLGJLC = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (!director.Equals(null) && director != null && director.duration - director.time > 0.10000000149011612)
			{
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			}
			if (!pDMKLKLGJLC.MAEJIINHCMH.ECJLFMNOMJF)
			{
				pDMKLKLGJLC.FPPHHOMGMML(DODIOJALIDM: true, pDMKLKLGJLC.MAEJIINHCMH.NFGAFNGCBHL, null);
				pDMKLKLGJLC.JJBFCNEGNBM = null;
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
	private sealed class FPDEEKKDKPJ
	{
		public Action fadeInEndCallBack;

		public PDMKLKLGJLC _003C_003E4__this;

		public float fadeoutDelayTime;

		public Action<object> _003C_003E9__1;

		internal void JJFEPMOEMMN(object obj)
		{
			Singleton<KOOODOBOGBA>.Instance.CCCAGDFBFGD(GMAAODLDPNI: false);
			_003C_003E4__this.FOFEOPALOIJ = null;
		}

		internal void CLJJIDGAGKD(object data)
		{
			fadeInEndCallBack?.Invoke();
			_003C_003E4__this.KEMJCIKNCGF = null;
			_003C_003E4__this.FOFEOPALOIJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(fadeoutDelayTime, (object obj) =>
			{
				Singleton<KOOODOBOGBA>.Instance.CCCAGDFBFGD(GMAAODLDPNI: false);
				_003C_003E4__this.FOFEOPALOIJ = null;
			});
		}

		public FPDEEKKDKPJ()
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

	private JLHMKBPLDGB GDCDALOHFHG;

	private AJKNCHEJGEA KEMJCIKNCGF;

	private AJKNCHEJGEA FOFEOPALOIJ;

	private Coroutine JJBFCNEGNBM;

	private IBNMKMMAJFP.ABICDNALIEF MAEJIINHCMH;

	private void DPKCMOCMNLC()
	{
		BDPNOHCCNBG bDPNOHCCNBG = new BDPNOHCCNBG();
		bDPNOHCCNBG._003C_003E4__this = this;
		bDPNOHCCNBG.primeTimeScale = Singleton<OGNDAJIEOHA>.Instance.AJMJMLOJEIL;
		List<HCMEGELGGDA> list = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.DBGMCFJCLMG(list, Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG);
		foreach (HCMEGELGGDA item in list)
		{
			if (item.MCGAGLHLLPG == MAEJIINHCMH.EPIJGMPGNDG)
			{
				GDCDALOHFHG = (JLHMKBPLDGB)item;
				break;
			}
		}
		global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobal(list);
		if (GDCDALOHFHG != null)
		{
			IABLPECBPBB CS_0024_003C_003E8__locals30 = new IABLPECBPBB();
			CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1 = bDPNOHCCNBG;
			CS_0024_003C_003E8__locals30.enabled = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGINJPHMCPM;
			CKHHAGIJBNH dataById = LKPKEOCIFAI.HKFCIPKNHAN.GetDataById(GDCDALOHFHG.MPFHIJHNEIP);
			CS_0024_003C_003E8__locals30.roles = null;
			JJIHCAPFEHO.CMLIJGLFKAI(GDCDALOHFHG, dataById.OIHEGFCFBPG, MAEJIINHCMH.IFPFEPOKMOK, (PlayableDirector director) =>
			{
				CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1._003C_003E4__this.GDCDALOHFHG.JEMOHMDKCNI.OGBAHCALEMB = false;
				CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1._003C_003E4__this.GDCDALOHFHG.JEMOHMDKCNI.FOILKELLMPC(0, NFLBBPIPLCH: true);
				foreach (GIINKEMJOJA item2 in CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1._003C_003E4__this.GDCDALOHFHG.BONNJGHCNBD)
				{
					((BOJFGPGNBNC)item2.KANGBKKPBOB()).FOILKELLMPC(0, NFLBBPIPLCH: true);
				}
				Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGINJPHMCPM = false;
				Singleton<MessageSystemEx>.Instance.SendMessage(101140u, false);
				Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.MMMEBNLMPOD(ECACABAAFDJ: false);
				if (CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1.primeTimeScale != DOIAAKIFOEE.JEIFNAKHAIM.Normal)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(101193u, DOIAAKIFOEE.JEIFNAKHAIM.Normal);
				}
				if (CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1._003C_003E4__this.MAEJIINHCMH.MBBABFGIIPJ)
				{
					CS_0024_003C_003E8__locals30.roles = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
					Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.DBGMCFJCLMG(CS_0024_003C_003E8__locals30.roles, Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG);
					for (int num = CS_0024_003C_003E8__locals30.roles.Count - 1; num >= 0; num--)
					{
						HCMEGELGGDA hCMEGELGGDA = CS_0024_003C_003E8__locals30.roles.get_Item(num);
						if (hCMEGELGGDA != CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1._003C_003E4__this.GDCDALOHFHG && hCMEGELGGDA.JEMOHMDKCNI != null)
						{
							hCMEGELGGDA.JEMOHMDKCNI.OGBAHCALEMB = true;
						}
						else
						{
							CS_0024_003C_003E8__locals30.roles.RemoveAt(num);
						}
					}
				}
				Singleton<MessageSystemEx>.Instance.SendMessage(642u, CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1._003C_003E4__this.GDCDALOHFHG);
				CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1._003C_003E4__this.JJBFCNEGNBM = Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1._003C_003E4__this.ENICFEPPDOI(director));
			}, (bool isSkip) =>
			{
				Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGINJPHMCPM = CS_0024_003C_003E8__locals30.enabled;
				Singleton<MessageSystemEx>.Instance.SendMessage(101140u, true);
				Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.MMMEBNLMPOD(ECACABAAFDJ: true);
				if (CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1._003C_003E4__this.MAEJIINHCMH.MBBABFGIIPJ && CS_0024_003C_003E8__locals30.roles != null)
				{
					foreach (HCMEGELGGDA item3 in CS_0024_003C_003E8__locals30.roles)
					{
						item3.JEMOHMDKCNI.OGBAHCALEMB = false;
					}
					global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobal(CS_0024_003C_003E8__locals30.roles);
				}
				CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1._003C_003E4__this.GDCDALOHFHG.JEMOHMDKCNI.FOILKELLMPC(0);
				foreach (GIINKEMJOJA item4 in CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1._003C_003E4__this.GDCDALOHFHG.BONNJGHCNBD)
				{
					((BOJFGPGNBNC)item4.KANGBKKPBOB()).FOILKELLMPC(0);
				}
				CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1._003C_003E4__this.GDCDALOHFHG.IILFOCDAFBK();
				if (isSkip)
				{
					Singleton<EAFCGEBEOOI>.Instance.OMLLIAFNJAH(CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1._003C_003E4__this.JJBFCNEGNBM);
					CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1._003C_003E4__this.JJBFCNEGNBM = null;
				}
				Singleton<MessageSystemEx>.Instance.SendMessage(101193u, CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1.primeTimeScale);
				Singleton<MessageSystemEx>.Instance.SendMessage(610u, CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1._003C_003E4__this.GDCDALOHFHG.GPNEDNDNELJ);
				CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1._003C_003E4__this.KIKIGOOBEJP();
			}, MAEJIINHCMH.DGFNHEKFACP);
		}
		else
		{
			UnityEngine.Debug.LogError($"Boss出场表演异常 找不到怪物 id = {MAEJIINHCMH.EPIJGMPGNDG}");
			KIKIGOOBEJP();
		}
	}

	[CompilerGenerated]
	private void KOIGIAFPPBH()
	{
		DPKCMOCMNLC();
	}

	[IteratorStateMachine(typeof(CEBDOGJPIBI))]
	private IEnumerator ENICFEPPDOI(PlayableDirector DGHDEHALJAN)
	{
		//yield-return decompiler failed: Could not find currentField
		return new CEBDOGJPIBI(0)
		{
			_003C_003E4__this = this,
			director = DGHDEHALJAN
		};
	}

	private void FPPHHOMGMML(bool DODIOJALIDM, float GDAIIIEABGM, Action KBFKFJGBKGK, float CCKHCDELPPB = 0.1f, float JPALGMLNEEC = 0.05f)
	{
		FPDEEKKDKPJ CS_0024_003C_003E8__locals8 = new FPDEEKKDKPJ();
		CS_0024_003C_003E8__locals8.fadeInEndCallBack = KBFKFJGBKGK;
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.fadeoutDelayTime = JPALGMLNEEC;
		if (KEMJCIKNCGF != null)
		{
			KEMJCIKNCGF.CMDIPCEEPHO();
			KEMJCIKNCGF = null;
		}
		if (FOFEOPALOIJ != null)
		{
			FOFEOPALOIJ.CMDIPCEEPHO();
			FOFEOPALOIJ = null;
		}
		if (!DODIOJALIDM)
		{
			return;
		}
		Singleton<KOOODOBOGBA>.Instance.KHMPKLBOKIJ(GMAAODLDPNI: false, CCKHCDELPPB);
		KEMJCIKNCGF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(GDAIIIEABGM + CCKHCDELPPB, (object data) =>
		{
			CS_0024_003C_003E8__locals8.fadeInEndCallBack?.Invoke();
			CS_0024_003C_003E8__locals8._003C_003E4__this.KEMJCIKNCGF = null;
			CS_0024_003C_003E8__locals8._003C_003E4__this.FOFEOPALOIJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(CS_0024_003C_003E8__locals8.fadeoutDelayTime, (object obj) =>
			{
				Singleton<KOOODOBOGBA>.Instance.CCCAGDFBFGD(GMAAODLDPNI: false);
				CS_0024_003C_003E8__locals8._003C_003E4__this.FOFEOPALOIJ = null;
			});
		});
	}

	public PDMKLKLGJLC(MLGCBFDMNPA LBAGFFMFJLC)
		: base(LBAGFFMFJLC)
	{
	}

	protected override void HPEMFOAJBLD()
	{
		IBNMKMMAJFP dataById = LKPKEOCIFAI.PIOKPAOAMHC.GetDataById(FDGBMNHFJAL);
		MAEJIINHCMH = dataById.MKEGMGFOIGM;
		Action action = () =>
		{
			DPKCMOCMNLC();
		};
		if (!MAEJIINHCMH.EJIJDBJPIGF)
		{
			FPPHHOMGMML(DODIOJALIDM: true, MAEJIINHCMH.DEILIDDKFMJ, action);
		}
		else
		{
			action();
		}
	}
}
