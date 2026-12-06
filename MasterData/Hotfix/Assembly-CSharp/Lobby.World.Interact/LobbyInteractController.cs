using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UniRx;
using UnityEngine;

namespace Lobby.World.Interact;

public class LobbyInteractController : MonoBehaviour, DNHECEOMGGL
{
	public enum JHKFCKEDPHH
	{
		SitStart,
		SitLoop,
		SitEnd,
		LieStart,
		LieLoop,
		LieEnd,
		KneelStart,
		KneelLoop,
		KneelEnd,
		SitStart_R,
		SitLoop_R,
		SitEnd_R,
		Interaction,
		Photo
	}

	[CompilerGenerated]
	private sealed class COMLDACGMBD : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LobbyInteractController _003C_003E4__this;

		public int stateHash;

		public float animLength;

		private bool _003Centered_003E5__2;

		private float _003Celapsed_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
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
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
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
		public COMLDACGMBD(int _003C_003E1__state)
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
			LobbyInteractController lobbyInteractController = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003Centered_003E5__2 = false;
				_003Celapsed_003E5__3 = 0f;
				break;
			case 2:
				_003C_003E1__state = -1;
				break;
			}
			if (lobbyInteractController.IOLNINABNNA != null && animLength > 0f)
			{
				AnimatorStateInfo currentAnimatorStateInfo = lobbyInteractController.IOLNINABNNA.GetCurrentAnimatorStateInfo(0);
				bool flag = lobbyInteractController.IOLNINABNNA.IsInTransition(0);
				bool flag2 = currentAnimatorStateInfo.shortNameHash == stateHash;
				bool flag3 = flag && lobbyInteractController.IOLNINABNNA.GetNextAnimatorStateInfo(0).shortNameHash == stateHash;
				_003Centered_003E5__2 |= flag2 | flag3;
				if (_003Centered_003E5__2 && ((!flag2 && !flag3) || (flag2 && !flag && currentAnimatorStateInfo.normalizedTime >= 1f)))
				{
					return false;
				}
				_003Celapsed_003E5__3 += Time.deltaTime;
				if (!_003Centered_003E5__2 && _003Celapsed_003E5__3 >= animLength + 1f)
				{
					LoggerHelper.Error("[Interact] Animator did not enter the requested state.");
					return false;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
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
	private sealed class ADJEMECDMMB
	{
		public LobbyInteractController _003C_003E4__this;

		public float animLength;

		public KIFAHDCJPML lobbySpotData;

		internal IEnumerator JLFNBNNLKMJ()
		{
			return _003C_003E4__this.LBGCKCENODM(animLength, _003C_003E4__this.JCBBFAGNDDN);
		}

		internal void HNNLJOLIEFK(Unit l)
		{
			uint num = BNBIEELLEML.LGGDHPHJAGG(lobbySpotData);
			AGHCPJJAOJM dataById = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(num);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.NOHOLNGGCOI(dataById);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ELKAKJBPDFD(NMBFAHLNFFF: true);
		}

		public ADJEMECDMMB()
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
	private sealed class OCFDNADJNPK
	{
		public LobbyInteractController _003C_003E4__this;

		public float animLength;

		public KIFAHDCJPML lobbySpotData;

		internal void DCLHEKPMEJC(Unit l)
		{
			if (_003C_003E4__this.IOLNINABNNA.applyRootMotion)
			{
				_003C_003E4__this.IOLNINABNNA.applyRootMotion = false;
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FGGOBLEBCAP(NMBFAHLNFFF: true);
			}
			uint num = BNBIEELLEML.LGGDHPHJAGG(lobbySpotData);
			AGHCPJJAOJM dataById = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(num);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.FAHMGCOBOCN(dataById);
			_003C_003E4__this.OMMOHKDIEJN = HKAOFIKCLIO.None;
		}

		internal IEnumerator CJDAKDJLGMJ()
		{
			return _003C_003E4__this.LBGCKCENODM(animLength, _003C_003E4__this.GNADGBDCMPE);
		}

		public OCFDNADJNPK()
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
	private sealed class IOPCDGFOFAL
	{
		public LobbyInteractController _003C_003E4__this;

		public Action endCallback;

		public IOPCDGFOFAL()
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

		internal void DFFGDKHGELA(object obj)
		{
			_003C_003E4__this.LJNPMIJKJDJ = endCallback;
		}
	}

	private Animator IOLNINABNNA;

	private AnimatorOverrideController PDOEMBOKHMO;

	private HKAOFIKCLIO OMMOHKDIEJN;

	private int JCBBFAGNDDN;

	private int GNADGBDCMPE;

	private int PAFADKBKPDO;

	private int JHJNHNAICAM;

	private int JHCEDJIGNPD;

	private KAMKPIPINNP NNEFAAMIPBB;

	public Dictionary<JHKFCKEDPHH, string> AnimByState = new Dictionary<JHKFCKEDPHH, string>();

	private IDisposable APKDABDHGMI;

	private Action LJNPMIJKJDJ;

	private AJKNCHEJGEA KOBGAKNOKKK;

	private AJKNCHEJGEA COJPNFJBPNL;

	private bool GGAMHBKJOHO;

	public void LPGHBBNLIFA()
	{
		CAJFGHGDGID();
		IOLNINABNNA = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ().GetComponent<Animator>();
		LGKHIHHHPFM();
		NGAMEMCGLLO();
		string text = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.BGACJJINPEP();
		AnimByState = new Dictionary<JHKFCKEDPHH, string>
		{
			{
				JHKFCKEDPHH.SitStart,
				"Control_" + text + "_Sit_0_Start"
			},
			{
				JHKFCKEDPHH.SitLoop,
				"Control_" + text + "_Sit_0_Loop"
			},
			{
				JHKFCKEDPHH.SitEnd,
				"Control_" + text + "_Sit_0_End"
			},
			{
				JHKFCKEDPHH.LieStart,
				"Control_" + text + "_Lie_0_Start"
			},
			{
				JHKFCKEDPHH.LieLoop,
				"Control_" + text + "_Lie_0_Loop"
			},
			{
				JHKFCKEDPHH.LieEnd,
				"Control_" + text + "_Lie_0_End"
			},
			{
				JHKFCKEDPHH.KneelStart,
				"Control_" + text + "_Kneel_0_Start"
			},
			{
				JHKFCKEDPHH.KneelLoop,
				"Control_" + text + "_Kneel_0_Loop"
			},
			{
				JHKFCKEDPHH.KneelEnd,
				"Control_" + text + "_Kneel_0_End"
			},
			{
				JHKFCKEDPHH.SitStart_R,
				"Control_" + text + "_Sit_0_Start_R"
			},
			{
				JHKFCKEDPHH.SitLoop_R,
				"Control_" + text + "_Sit_0_Loop"
			},
			{
				JHKFCKEDPHH.SitEnd_R,
				"Control_" + text + "_Sit_0_End_R"
			},
			{
				JHKFCKEDPHH.Interaction,
				"Control_" + text + "_Interaction_0_Loop"
			}
		};
	}

	private void HMLLGKNLNND(string BJJOMCGHLOM, JHKFCKEDPHH DCNCKLOKFJM, bool ENGECHCLIPL = false, bool JJEBFLMBMFK = true)
	{
		if (!AnimByState.TryGetValue(DCNCKLOKFJM, out var value))
		{
			return;
		}
		AnimationClip animationClip = NNEFAAMIPBB.NPEGLAKCHKM(BJJOMCGHLOM);
		if (!(animationClip != null) || !(animationClip.name == value))
		{
			AnimationClip animationClip2 = Singleton<JIHMNDGPNMF>.Instance.PKJKKNAGKFN(value, ENGECHCLIPL);
			if (!(animationClip2 == null))
			{
				NNEFAAMIPBB.BKKMOGLLMNO(BJJOMCGHLOM, animationClip2, JJEBFLMBMFK);
			}
		}
	}

	public AnimationClip NPEGLAKCHKM(HKAOFIKCLIO DCNCKLOKFJM)
	{
		if (NNEFAAMIPBB == null)
		{
			return null;
		}
		return NNEFAAMIPBB.NPEGLAKCHKM(DCNCKLOKFJM.ToString());
	}

	public void NOHOLNGGCOI(AGHCPJJAOJM JDCNJBCDKIP)
	{
		LoggerHelper.Info("[Interact] PlayInteractAnimAfterStart");
	}

	public void JCAGGFOAOOJ(HKAOFIKCLIO MAMBHNAGHMB, bool PGGMJNKNPBB = false, bool JJEBFLMBMFK = true)
	{
		if (IOLNINABNNA == null || (OMMOHKDIEJN == MAMBHNAGHMB && MAMBHNAGHMB != HKAOFIKCLIO.Photo))
		{
			return;
		}
		if (PGGMJNKNPBB)
		{
			IOLNINABNNA.applyRootMotion = true;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FGGOBLEBCAP(NMBFAHLNFFF: false);
		}
		OMMOHKDIEJN = MAMBHNAGHMB;
		IFPBMLBEOBA(MAMBHNAGHMB, JJEBFLMBMFK);
		switch (MAMBHNAGHMB)
		{
		case HKAOFIKCLIO.SitStart:
		case HKAOFIKCLIO.LieStart:
		case HKAOFIKCLIO.KneelStart:
		case HKAOFIKCLIO.SitStart_R:
			IOLNINABNNA.ResetTrigger(GNADGBDCMPE);
			IOLNINABNNA.SetTrigger(JCBBFAGNDDN);
			break;
		case HKAOFIKCLIO.SitEnd:
		case HKAOFIKCLIO.LieEnd:
		case HKAOFIKCLIO.KneelEnd:
		case HKAOFIKCLIO.SitEnd_R:
			IOLNINABNNA.SetTrigger(GNADGBDCMPE);
			break;
		case HKAOFIKCLIO.Interaction:
		{
			IOLNINABNNA.SetTrigger(PAFADKBKPDO);
			float pBJNMIALFIJ = CCKOPMKFFFO(HKAOFIKCLIO.Interaction);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(pBJNMIALFIJ, (object BPHHALPPCME) =>
			{
				OMMOHKDIEJN = HKAOFIKCLIO.None;
			});
			break;
		}
		case HKAOFIKCLIO.Photo:
			IOLNINABNNA.SetTrigger(JHCEDJIGNPD);
			break;
		case HKAOFIKCLIO.LongIdleStart:
		case HKAOFIKCLIO.LongIdleEnd:
			break;
		}
	}

	private float LLFMDKAFLGJ(KIFAHDCJPML JNDFOMBONDE, bool LKDOPCMKDKB)
	{
		uint num = BNBIEELLEML.LGGDHPHJAGG(JNDFOMBONDE);
		AGHCPJJAOJM dataById = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(num);
		if (dataById == null)
		{
			return 0f;
		}
		if (LKDOPCMKDKB)
		{
			switch (num)
			{
			case 101u:
				FCHMLKJBNBE(DMJKOKHDICF.CommanderSit);
				break;
			case 102u:
				FCHMLKJBNBE(DMJKOKHDICF.CommanderLie);
				break;
			case 103u:
				FCHMLKJBNBE(DMJKOKHDICF.CommanderKneel);
				break;
			case 104u:
				FCHMLKJBNBE(DMJKOKHDICF.CommanderSitRM);
				break;
			case 702u:
				FCHMLKJBNBE(DMJKOKHDICF.CommanderInteract);
				break;
			}
		}
		else
		{
			FCHMLKJBNBE(DMJKOKHDICF.None);
		}
		float num2 = 0f;
		if (dataById.ELICMKOKKFL == 101 || dataById.ELICMKOKKFL == 102 || dataById.ELICMKOKKFL == 103 || dataById.ELICMKOKKFL == 104)
		{
			if (dataById.ELICMKOKKFL == 101)
			{
				JCAGGFOAOOJ(LKDOPCMKDKB ? HKAOFIKCLIO.SitStart : HKAOFIKCLIO.SitEnd);
			}
			else if (dataById.ELICMKOKKFL == 102)
			{
				JCAGGFOAOOJ(LKDOPCMKDKB ? HKAOFIKCLIO.LieStart : HKAOFIKCLIO.LieEnd);
			}
			else if (dataById.ELICMKOKKFL == 103)
			{
				JCAGGFOAOOJ(LKDOPCMKDKB ? HKAOFIKCLIO.KneelStart : HKAOFIKCLIO.KneelEnd);
			}
			else if (dataById.ELICMKOKKFL == 104)
			{
				JCAGGFOAOOJ(LKDOPCMKDKB ? HKAOFIKCLIO.SitStart_R : HKAOFIKCLIO.SitEnd_R, PGGMJNKNPBB: true);
			}
			if (LKDOPCMKDKB)
			{
				HKAOFIKCLIO dELIPLNHMHH = HKAOFIKCLIO.None;
				if (dataById.ELICMKOKKFL == 101)
				{
					dELIPLNHMHH = HKAOFIKCLIO.SitStart;
				}
				else if (dataById.ELICMKOKKFL == 102)
				{
					dELIPLNHMHH = HKAOFIKCLIO.LieStart;
				}
				else if (dataById.ELICMKOKKFL == 103)
				{
					dELIPLNHMHH = HKAOFIKCLIO.KneelStart;
				}
				else if (dataById.ELICMKOKKFL == 104)
				{
					dELIPLNHMHH = HKAOFIKCLIO.SitStart_R;
				}
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CLEEAIPNLCE(dELIPLNHMHH, gameObject, JNDFOMBONDE);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LHLHDDLJBCA();
			}
			return CCKOPMKFFFO(LKDOPCMKDKB ? HKAOFIKCLIO.SitStart : HKAOFIKCLIO.SitEnd);
		}
		return 0f;
	}

	public void ICGAIJLPNJK()
	{
		if (OMMOHKDIEJN == HKAOFIKCLIO.None)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LFDIPBEFEPP.AEELGCAMBPL();
			return;
		}
		IFPBMLBEOBA(OMMOHKDIEJN);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ELKAKJBPDFD(OMMOHKDIEJN != HKAOFIKCLIO.None);
		IOLNINABNNA.SetTrigger(JHJNHNAICAM);
	}

	private void LGKHIHHHPFM()
	{
		PDOEMBOKHMO = Singleton<JIHMNDGPNMF>.Instance.ICHAAFLKCJH();
		if (IOLNINABNNA != null && PDOEMBOKHMO != null)
		{
			NNEFAAMIPBB = new KAMKPIPINNP(IOLNINABNNA);
			NNEFAAMIPBB.PBEIAHHDAOP(PDOEMBOKHMO);
			HHIFGHPFEGG();
			NNEFAAMIPBB.DEJOEGKIECJ();
		}
		else
		{
			LoggerHelper.Error("载入动画资源 错误！");
		}
	}

	private void OnDestroy()
	{
		KOBGAKNOKKK?.OFCHJEBIIKP();
		KOBGAKNOKKK = null;
		COJPNFJBPNL?.OFCHJEBIIKP();
		COJPNFJBPNL = null;
		LJNPMIJKJDJ = null;
		GGAMHBKJOHO = false;
		APKDABDHGMI?.Dispose();
		if (null != MonoSingleton<LobbyHelper>.IMEHFOJFKKB && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.LPDKJNBGMBI(this);
		}
		NNEFAAMIPBB?.MHEEICBDOEE();
		NNEFAAMIPBB = null;
	}

	private void Update()
	{
		if (GGAMHBKJOHO)
		{
			AEKOBHPPCLB(HKAOFIKCLIO.Photo.ToString());
		}
	}

	public void IFPBMLBEOBA(HKAOFIKCLIO DCNCKLOKFJM, bool JJEBFLMBMFK = true)
	{
		switch (DCNCKLOKFJM)
		{
		case HKAOFIKCLIO.SitStart:
		case HKAOFIKCLIO.SitEnd:
			HMLLGKNLNND("SitStart", JHKFCKEDPHH.SitStart);
			HMLLGKNLNND("SitLoop", JHKFCKEDPHH.SitLoop);
			HMLLGKNLNND("SitEnd", JHKFCKEDPHH.SitEnd);
			break;
		case HKAOFIKCLIO.LieStart:
		case HKAOFIKCLIO.LieEnd:
			HMLLGKNLNND("SitStart", JHKFCKEDPHH.LieStart);
			HMLLGKNLNND("SitLoop", JHKFCKEDPHH.LieLoop);
			HMLLGKNLNND("SitEnd", JHKFCKEDPHH.LieEnd);
			break;
		case HKAOFIKCLIO.KneelStart:
		case HKAOFIKCLIO.KneelEnd:
			HMLLGKNLNND("SitStart", JHKFCKEDPHH.KneelStart);
			HMLLGKNLNND("SitLoop", JHKFCKEDPHH.KneelLoop);
			HMLLGKNLNND("SitEnd", JHKFCKEDPHH.KneelEnd);
			break;
		case HKAOFIKCLIO.SitStart_R:
		case HKAOFIKCLIO.SitEnd_R:
			HMLLGKNLNND("SitStart", JHKFCKEDPHH.SitStart_R);
			HMLLGKNLNND("SitLoop", JHKFCKEDPHH.SitLoop_R);
			HMLLGKNLNND("SitEnd", JHKFCKEDPHH.SitEnd_R);
			break;
		case HKAOFIKCLIO.Interaction:
			HMLLGKNLNND("Interaction", JHKFCKEDPHH.Interaction);
			break;
		case HKAOFIKCLIO.Photo:
			HMLLGKNLNND("Photo", JHKFCKEDPHH.Photo, ENGECHCLIPL: true, JJEBFLMBMFK);
			break;
		case HKAOFIKCLIO.LongIdleStart:
		case HKAOFIKCLIO.LongIdleEnd:
			break;
		}
	}

	public float AEKOBHPPCLB(string LFGOCJJOAIB)
	{
		AnimatorStateInfo currentAnimatorStateInfo = IOLNINABNNA.GetCurrentAnimatorStateInfo(0);
		if (currentAnimatorStateInfo.IsName(LFGOCJJOAIB))
		{
			float normalizedTime = currentAnimatorStateInfo.normalizedTime;
			if (normalizedTime >= 1f)
			{
				LJNPMIJKJDJ?.Invoke();
				LJNPMIJKJDJ = null;
			}
			return normalizedTime * currentAnimatorStateInfo.length;
		}
		return 0f;
	}

	public void COPMNFEMLDG()
	{
	}

	private void HHIFGHPFEGG()
	{
		if (NNEFAAMIPBB != null)
		{
			NNEFAAMIPBB.FIEHMJNBJOO("SitStart");
			NNEFAAMIPBB.FIEHMJNBJOO("SitLoop");
			NNEFAAMIPBB.FIEHMJNBJOO("SitEnd");
			NNEFAAMIPBB.FIEHMJNBJOO("Interaction");
			NNEFAAMIPBB.FIEHMJNBJOO("Photo");
		}
	}

	public void MKOOGANJHHG(KIFAHDCJPML JNDFOMBONDE)
	{
		ADJEMECDMMB CS_0024_003C_003E8__locals9 = new ADJEMECDMMB();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.lobbySpotData = JNDFOMBONDE;
		CS_0024_003C_003E8__locals9.animLength = LLFMDKAFLGJ(CS_0024_003C_003E8__locals9.lobbySpotData, LKDOPCMKDKB: true);
		LoggerHelper.Info($"[Interact] PlayInteractAnimStart,animLength = {CS_0024_003C_003E8__locals9.animLength}");
		APKDABDHGMI?.Dispose();
		APKDABDHGMI = Observable.FromCoroutine(() => CS_0024_003C_003E8__locals9._003C_003E4__this.LBGCKCENODM(CS_0024_003C_003E8__locals9.animLength, CS_0024_003C_003E8__locals9._003C_003E4__this.JCBBFAGNDDN)).Subscribe((Unit l) =>
		{
			uint num = BNBIEELLEML.LGGDHPHJAGG(CS_0024_003C_003E8__locals9.lobbySpotData);
			AGHCPJJAOJM dataById = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(num);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.NOHOLNGGCOI(dataById);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ELKAKJBPDFD(NMBFAHLNFFF: true);
		});
	}

	public void FBOHKCINHCB(string MCIGEDGMPKK, Action ECEEOMFCHKE, bool JJEBFLMBMFK)
	{
		IOPCDGFOFAL CS_0024_003C_003E8__locals4 = new IOPCDGFOFAL();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.endCallback = ECEEOMFCHKE;
		GGAMHBKJOHO = true;
		KOBGAKNOKKK?.OFCHJEBIIKP();
		KOBGAKNOKKK = null;
		KOBGAKNOKKK = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.3f, (object obj) =>
		{
			CS_0024_003C_003E8__locals4._003C_003E4__this.LJNPMIJKJDJ = CS_0024_003C_003E8__locals4.endCallback;
		});
		string arg = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.BGACJJINPEP();
		AnimByState.set_Item(JHKFCKEDPHH.Photo, string.Format(MCIGEDGMPKK, arg));
		JCAGGFOAOOJ(HKAOFIKCLIO.Photo, PGGMJNKNPBB: false, JJEBFLMBMFK);
		COJPNFJBPNL?.OFCHJEBIIKP();
		COJPNFJBPNL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object o) =>
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ONFBKPJJJML();
		});
		DMJKOKHDICF cLLJHNBMIFP = BNBIEELLEML.APDODDOFJCF(MCIGEDGMPKK);
		FCHMLKJBNBE(cLLJHNBMIFP);
	}

	public float CCKOPMKFFFO(HKAOFIKCLIO DCNCKLOKFJM)
	{
		if (NNEFAAMIPBB == null)
		{
			return 0f;
		}
		return NNEFAAMIPBB.CCKOPMKFFFO(DCNCKLOKFJM.ToString());
	}

	public void FAHMGCOBOCN()
	{
		LoggerHelper.Info("[Interact] PlayInteractAnimAfterEnd");
	}

	[IteratorStateMachine(typeof(COMLDACGMBD))]
	private IEnumerator LBGCKCENODM(float JKEJAJPOGOO, int JEKIDGCPMBD)
	{
		//yield-return decompiler failed: Could not find currentField
		return new COMLDACGMBD(0)
		{
			_003C_003E4__this = this,
			animLength = JKEJAJPOGOO,
			stateHash = JEKIDGCPMBD
		};
	}

	public void MGOOLJEMBGG()
	{
		APKDABDHGMI?.Dispose();
		APKDABDHGMI = null;
		if (IOLNINABNNA.applyRootMotion)
		{
			IOLNINABNNA.applyRootMotion = false;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FGGOBLEBCAP(NMBFAHLNFFF: true);
		}
		OMMOHKDIEJN = HKAOFIKCLIO.None;
		IOLNINABNNA.ResetTrigger(JCBBFAGNDDN);
		IOLNINABNNA.ResetTrigger(GNADGBDCMPE);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LFDIPBEFEPP.AEELGCAMBPL();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LFDIPBEFEPP.GHCJNBAFOOM();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ELKAKJBPDFD(NMBFAHLNFFF: false);
	}

	public void BILJJOLJNMK(KIFAHDCJPML JNDFOMBONDE)
	{
		OCFDNADJNPK CS_0024_003C_003E8__locals12 = new OCFDNADJNPK();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.lobbySpotData = JNDFOMBONDE;
		CS_0024_003C_003E8__locals12.animLength = LLFMDKAFLGJ(CS_0024_003C_003E8__locals12.lobbySpotData, LKDOPCMKDKB: false);
		LoggerHelper.Info($"[Interact] PlayInteractAnimEnd,animLength = {CS_0024_003C_003E8__locals12.animLength}");
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ELKAKJBPDFD(NMBFAHLNFFF: false);
		APKDABDHGMI?.Dispose();
		APKDABDHGMI = Observable.FromCoroutine(() => CS_0024_003C_003E8__locals12._003C_003E4__this.LBGCKCENODM(CS_0024_003C_003E8__locals12.animLength, CS_0024_003C_003E8__locals12._003C_003E4__this.GNADGBDCMPE)).Subscribe((Unit l) =>
		{
			if (CS_0024_003C_003E8__locals12._003C_003E4__this.IOLNINABNNA.applyRootMotion)
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.IOLNINABNNA.applyRootMotion = false;
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FGGOBLEBCAP(NMBFAHLNFFF: true);
			}
			uint num = BNBIEELLEML.LGGDHPHJAGG(CS_0024_003C_003E8__locals12.lobbySpotData);
			AGHCPJJAOJM dataById = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(num);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.FAHMGCOBOCN(dataById);
			CS_0024_003C_003E8__locals12._003C_003E4__this.OMMOHKDIEJN = HKAOFIKCLIO.None;
		});
	}

	private void NGAMEMCGLLO()
	{
		JCBBFAGNDDN = Animator.StringToHash("SitStart");
		GNADGBDCMPE = Animator.StringToHash("SitEnd");
		PAFADKBKPDO = Animator.StringToHash("Interaction_0");
		JHJNHNAICAM = Animator.StringToHash("ForceInteract");
		JHCEDJIGNPD = Animator.StringToHash("Photo");
	}

	[CompilerGenerated]
	private void GOGMANLDLOP(object BPHHALPPCME)
	{
		OMMOHKDIEJN = HKAOFIKCLIO.None;
	}

	public void FCHMLKJBNBE(DMJKOKHDICF CLLJHNBMIFP)
	{
		uint num = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.KMAMEEAPIGE();
		if (num != 0)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ().GGIKAPJFCNL<GunEffectSetting>().GHDLKHFHMOC(num, CLLJHNBMIFP);
		}
	}

	public void CAJFGHGDGID()
	{
		APKDABDHGMI?.Dispose();
		APKDABDHGMI = null;
		if (PDOEMBOKHMO != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(PDOEMBOKHMO);
			PDOEMBOKHMO = null;
		}
		HHIFGHPFEGG();
	}

	public void IMOBCLPONBH()
	{
		GGAMHBKJOHO = false;
	}
}
