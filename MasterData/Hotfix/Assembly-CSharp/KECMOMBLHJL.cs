using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using LogEngine;
using UnityEngine;

public static class KECMOMBLHJL
{
	[CompilerGenerated]
	private sealed class PKBFELFEANP
	{
		public Action<Action, bool> callback;

		public uint stageId;

		internal void NBAGMEGIKJD()
		{
			callback?.Invoke(null, arg2: false);
		}

		public PKBFELFEANP()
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

		internal bool HMNCDBIOGGE(CNIHEGJDDHA s)
		{
			return s.AKLDKDNDKIP != stageId;
		}
	}

	[CompilerGenerated]
	private sealed class IAOIJDCFNDG
	{
		public uint id;

		public LLPHMABKIKL data;

		public Action<Action, bool> callback;

		public bool playBlackFadeIn;

		public IAOIJDCFNDG()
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

		internal void NCDBKHKGKCG(Action a, bool b1, bool b2)
		{
			LOLCCPCPGBA CS_0024_003C_003E8__locals8 = new LOLCCPCPGBA();
			CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1 = this;
			CS_0024_003C_003E8__locals8.a = a;
			CS_0024_003C_003E8__locals8.b2 = b2;
			NNHFCOKELMB nNHFCOKELMB = new NNHFCOKELMB
			{
				APJLCBGMDML = 1u,
				JAPGHBLFAKE = "gf2",
				MNPDHJCGDIC = id,
				BEKELALCFPO = data.LOFOELMBDBM,
				LCFGHNAJNBF = (CS_0024_003C_003E8__locals8.b2 ? 1u : 0u)
			};
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.PlayAssetLog, null, nNHFCOKELMB);
			Singleton<AccountNetCmdHandler>.Instance.IEFNOKCGEIB(id);
			if (playBlackFadeIn)
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f, () =>
				{
					CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1.callback?.Invoke(CS_0024_003C_003E8__locals8.a, CS_0024_003C_003E8__locals8.b2);
				}, Ease.InBack);
			}
			else
			{
				CS_0024_003C_003E8__locals8.AJMHNGKNEPG();
			}
		}
	}

	[CompilerGenerated]
	private sealed class LOLCCPCPGBA
	{
		public Action a;

		public bool b2;

		public IAOIJDCFNDG CS_0024_003C_003E8__locals1;

		internal void AJMHNGKNEPG()
		{
			CS_0024_003C_003E8__locals1.callback?.Invoke(a, b2);
		}

		public LOLCCPCPGBA()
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
	private sealed class KKPKOBODPAJ
	{
		public uint stageId;

		public KKPKOBODPAJ()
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

		internal bool JMJCNEJCGNF(CNIHEGJDDHA s)
		{
			return s.AKLDKDNDKIP != stageId;
		}
	}

	[CompilerGenerated]
	private sealed class GDMIDACHKID
	{
		public uint id;

		public Action<Action, bool> callback;

		public GDMIDACHKID()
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

		internal void IIOAFJONADK(Action a, bool b1, bool b2)
		{
			Singleton<AccountNetCmdHandler>.Instance.IEFNOKCGEIB(id);
			callback?.Invoke(a, b1);
		}
	}

	[CompilerGenerated]
	private sealed class MKCNJEGMLIG : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string sheet;

		public string name;

		public int curBGMPriority;

		public string curBGMSelector;

		public string curBGMLabel;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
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
				if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public MKCNJEGMLIG(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(0.1f);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				CriWareAudioController.NBHMHMBKFDF(sheet, name, curBGMPriority, curBGMSelector, curBGMLabel);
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

	public static bool DEOHDFPPNPG;

	private static bool CLPFJAMKAHI;

	public static bool DDKKIEHMBEG
	{
		get
		{
			return CLPFJAMKAHI;
		}
		set
		{
			CLPFJAMKAHI = value;
			LoggerHelper.Info($"[Tutorial] AVGController.IsOnPlayAVG={CLPFJAMKAHI}  Frame:{Time.frameCount}");
		}
	}

	public static void MJCGJPPMLNB(uint PAPNJOHELJJ, POAGNKEACJG PAPJDGEPNMB, Action<Action, bool> JJKNCOLEFOO = null, bool FJHIADICLKM = true, bool MIJOBIEIBDJ = true, Dictionary<string, uint> GGNEIDIDMEI = null)
	{
		PKBFELFEANP CS_0024_003C_003E8__locals11 = new PKBFELFEANP();
		CS_0024_003C_003E8__locals11.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals11.stageId = PAPNJOHELJJ;
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.QuickLogInButton) || CS_0024_003C_003E8__locals11.stageId == 0)
		{
			CS_0024_003C_003E8__locals11.callback?.Invoke(null, arg2: false);
			return;
		}
		if (!ResUtils.JEIECDHIJAK(CS_0024_003C_003E8__locals11.stageId))
		{
			Singleton<GLPNLDJOLPF>.Instance.LMCFOKBMDBB(CS_0024_003C_003E8__locals11.stageId, () =>
			{
				CS_0024_003C_003E8__locals11.callback?.Invoke(null, arg2: false);
			});
			return;
		}
		uint num = EGEKMMDHLGO.PFJKCMHFELJ(CS_0024_003C_003E8__locals11.stageId, PAPJDGEPNMB);
		LoggerHelper.Info($"[Tutorial] stageId:{CS_0024_003C_003E8__locals11.stageId} + type:{PAPJDGEPNMB} => AvgId:{num}  Frame:{Time.frameCount}");
		CJCFMJDCPML(num, CS_0024_003C_003E8__locals11.callback, Singleton<ANLAMDLLMCM>.Instance.KKAOKJFIOCA().All((CNIHEGJDDHA s) => s.AKLDKDNDKIP != CS_0024_003C_003E8__locals11.stageId), FJHIADICLKM, MIJOBIEIBDJ, DGMBOBINGML: false, null, GGNEIDIDMEI);
	}

	public static void BPEFCLAPBCC(uint PAPNJOHELJJ, POAGNKEACJG PAPJDGEPNMB, Action<Action, bool> JJKNCOLEFOO = null, bool FJHIADICLKM = true)
	{
		KKPKOBODPAJ CS_0024_003C_003E8__locals4 = new KKPKOBODPAJ();
		CS_0024_003C_003E8__locals4.stageId = PAPNJOHELJJ;
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.QuickLogInButton) || CS_0024_003C_003E8__locals4.stageId == 0)
		{
			JJKNCOLEFOO?.Invoke(null, arg2: false);
			return;
		}
		OEBCMJCMFOM(EGEKMMDHLGO.PFJKCMHFELJ(CS_0024_003C_003E8__locals4.stageId, PAPJDGEPNMB), JJKNCOLEFOO, Singleton<ANLAMDLLMCM>.Instance.KKAOKJFIOCA().All((CNIHEGJDDHA s) => s.AKLDKDNDKIP != CS_0024_003C_003E8__locals4.stageId), FJHIADICLKM);
	}

	public static JMONJFCHFJH CJCFMJDCPML(uint IHCHOJFOAAJ, Action<Action, bool> JJKNCOLEFOO = null, bool CELMLDNPNDJ = true, bool FJHIADICLKM = true, bool MIJOBIEIBDJ = true, bool DGMBOBINGML = false, Action<IONHDDLBOPP.KIDMALPAHNE> NOAAAOPBEDD = null, Dictionary<string, uint> GGNEIDIDMEI = null, bool GLJODAEEPPA = false)
	{
		IAOIJDCFNDG CS_0024_003C_003E8__locals21 = new IAOIJDCFNDG();
		CS_0024_003C_003E8__locals21.id = IHCHOJFOAAJ;
		CS_0024_003C_003E8__locals21.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals21.playBlackFadeIn = DGMBOBINGML;
		if (CLPFJAMKAHI)
		{
			return null;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(10018u, null);
		CS_0024_003C_003E8__locals21.data = LKPKEOCIFAI.JPFGLMGLLJH.GetDataById(CS_0024_003C_003E8__locals21.id, ignoreEmpty: true);
		if (CS_0024_003C_003E8__locals21.data != null && !string.IsNullOrEmpty(CS_0024_003C_003E8__locals21.data.DJAJFGJAAFC))
		{
			DDKKIEHMBEG = true;
			LoggerHelper.Info($"[Tutorial] avgPlotData:{CS_0024_003C_003E8__locals21.data.ToString()}    Frame:{Time.frameCount}");
			return Singleton<FBMILMFLJFI>.Instance.AGONDLCKNOI(CS_0024_003C_003E8__locals21.data, (POAGNKEACJG)(CS_0024_003C_003E8__locals21.id % 100), (Action a, bool b1, bool b2) =>
			{
				LOLCCPCPGBA CS_0024_003C_003E8__locals25 = new LOLCCPCPGBA();
				CS_0024_003C_003E8__locals25.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals21;
				CS_0024_003C_003E8__locals25.a = a;
				CS_0024_003C_003E8__locals25.b2 = b2;
				NNHFCOKELMB nNHFCOKELMB = new NNHFCOKELMB
				{
					APJLCBGMDML = 1u,
					JAPGHBLFAKE = "gf2",
					MNPDHJCGDIC = CS_0024_003C_003E8__locals21.id,
					BEKELALCFPO = CS_0024_003C_003E8__locals21.data.LOFOELMBDBM,
					LCFGHNAJNBF = (CS_0024_003C_003E8__locals25.b2 ? 1u : 0u)
				};
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.PlayAssetLog, null, nNHFCOKELMB);
				Singleton<AccountNetCmdHandler>.Instance.IEFNOKCGEIB(CS_0024_003C_003E8__locals21.id);
				if (CS_0024_003C_003E8__locals21.playBlackFadeIn)
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f, () =>
					{
						CS_0024_003C_003E8__locals25.CS_0024_003C_003E8__locals1.callback?.Invoke(CS_0024_003C_003E8__locals25.a, CS_0024_003C_003E8__locals25.b2);
					}, Ease.InBack);
				}
				else
				{
					CS_0024_003C_003E8__locals25.AJMHNGKNEPG();
				}
			}, CELMLDNPNDJ, FJHIADICLKM, MIJOBIEIBDJ, NOAAAOPBEDD, GGNEIDIDMEI, GLJODAEEPPA);
		}
		CS_0024_003C_003E8__locals21.callback?.Invoke(null, arg2: false);
		return null;
	}

	[IteratorStateMachine(typeof(MKCNJEGMLIG))]
	public static IEnumerator LDNFGLPNJAP(string BDIEBJOKKBI, string LOFOELMBDBM, int DDHCFKAHHAI, string BFJLJLIKOCP, string MEMLBIMHGEO)
	{
		//yield-return decompiler failed: Could not find currentField
		return new MKCNJEGMLIG(0)
		{
			sheet = BDIEBJOKKBI,
			name = LOFOELMBDBM,
			curBGMPriority = DDHCFKAHHAI,
			curBGMSelector = BFJLJLIKOCP,
			curBGMLabel = MEMLBIMHGEO
		};
	}

	public static void OEBCMJCMFOM(uint IHCHOJFOAAJ, Action<Action, bool> JJKNCOLEFOO = null, bool CELMLDNPNDJ = true, bool FJHIADICLKM = true)
	{
		GDMIDACHKID CS_0024_003C_003E8__locals7 = new GDMIDACHKID();
		CS_0024_003C_003E8__locals7.id = IHCHOJFOAAJ;
		CS_0024_003C_003E8__locals7.callback = JJKNCOLEFOO;
		if (CLPFJAMKAHI)
		{
			return;
		}
		LLPHMABKIKL dataById = LKPKEOCIFAI.JPFGLMGLLJH.GetDataById(CS_0024_003C_003E8__locals7.id, ignoreEmpty: true);
		if (dataById != null && !string.IsNullOrEmpty(dataById.DJAJFGJAAFC))
		{
			DDKKIEHMBEG = true;
			Singleton<FBMILMFLJFI>.Instance.AGONDLCKNOI(dataById, (POAGNKEACJG)(CS_0024_003C_003E8__locals7.id % 100), (Action a, bool b1, bool b2) =>
			{
				Singleton<AccountNetCmdHandler>.Instance.IEFNOKCGEIB(CS_0024_003C_003E8__locals7.id);
				CS_0024_003C_003E8__locals7.callback?.Invoke(a, b1);
			}, CELMLDNPNDJ, FJHIADICLKM);
		}
		else
		{
			CS_0024_003C_003E8__locals7.callback?.Invoke(null, arg2: false);
		}
	}

	public static void MJCGJPPMLNB(uint PAPNJOHELJJ, int PAPJDGEPNMB, Action<Action, bool> JJKNCOLEFOO = null)
	{
		MJCGJPPMLNB(PAPNJOHELJJ, (POAGNKEACJG)PAPJDGEPNMB, JJKNCOLEFOO);
	}
}
