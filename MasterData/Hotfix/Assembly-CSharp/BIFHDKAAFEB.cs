using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GF2.Battle;
using GF2.Message;
using SkillTimeline;
using UnityEngine;

public class BIFHDKAAFEB : MHBCEFDFAKJ
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct GCLNLIBCGAI : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public BIFHDKAAFEB _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BIFHDKAAFEB bIFHDKAAFEB = _003C_003E4__this;
			try
			{
				UniTask.Awaiter awaiter;
				if (num != 0)
				{
					if (!(bIFHDKAAFEB.PNIEMPIIOMO != null))
					{
						goto IL_0097;
					}
					awaiter = bIFHDKAAFEB.PNIEMPIIOMO.HIPOPMFAJFE().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				awaiter.GetResult();
				goto IL_0097;
				IL_0097:
				if (!(bIFHDKAAFEB.AAFLPOEJELP == null) && bIFHDKAAFEB.AAFLPOEJELP.activeSelf && !bIFHDKAAFEB.HKBHLBMIALI())
				{
					bIFHDKAAFEB.ABDJHMBFMBN(NMBFAHLNFFF: false, JNLEFNOFKED.HolderNotInView);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct OCCOOPNGLJF : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public BIFHDKAAFEB _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BIFHDKAAFEB bIFHDKAAFEB = _003C_003E4__this;
			try
			{
				UniTask.Awaiter awaiter;
				if (num != 0)
				{
					if (!(bIFHDKAAFEB.PNIEMPIIOMO != null))
					{
						goto IL_0094;
					}
					awaiter = bIFHDKAAFEB.PNIEMPIIOMO.HIPOPMFAJFE().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				awaiter.GetResult();
				goto IL_0094;
				IL_0094:
				if (bIFHDKAAFEB.AAFLPOEJELP != null)
				{
					bIFHDKAAFEB.IEKIGKAANPC();
				}
				bIFHDKAAFEB.AAFLPOEJELP = null;
				bIFHDKAAFEB.CPOHKEAFDPP();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public uint MCECGOJNAPA;

	public uint LGMFIPNPFAH;

	public bool GALBPNIDNOH;

	private GameObject LAEEMFHIDIA;

	private BattleParticleFadeInOut PNIEMPIIOMO;

	private long ENLJDMPMOBE;

	private bool ILHGPACFKMK;

	private KGKGCEPHPHG EHLGHDDDALL;

	public bool IIMKDAIPGMM;

	internal CGONIFLDBCB? ECFDAMBKJJE;

	private JNLEFNOFKED ONEEEAEFJPI;

	private bool ADALIDLAOOE;

	private void JDPKAGLOAAJ()
	{
		if (GALBPNIDNOH)
		{
			OIBGDOCOIBC kFBFEDAPKKB = JKDMMMKNMEF.PODLLNOBDFO;
			PIMILFHPNJI mDOCGFNIDFG = JKDMMMKNMEF.KINKNDOMGJE;
			if (AIFMOHLJPEG(kFBFEDAPKKB, mDOCGFNIDFG, out var PLDNADKNAIA))
			{
				PLDNADKNAIA.ICAOELBHGKJ();
			}
		}
	}

	private void PFFOLHMDADF(bool NCKJHDHPHCF = false)
	{
		if (!ILHGPACFKMK)
		{
			return;
		}
		if (HKBHLBMIALI())
		{
			if (AAFLPOEJELP != null && !AAFLPOEJELP.activeSelf)
			{
				ABDJHMBFMBN(NMBFAHLNFFF: true, JNLEFNOFKED.HolderNotInView);
				PNIEMPIIOMO?.MGKAGNCAIOI().Forget();
			}
		}
		else if (AAFLPOEJELP != null && (AAFLPOEJELP.activeSelf || ECFDAMBKJJE.HasValue))
		{
			if (NCKJHDHPHCF || !AAFLPOEJELP.activeSelf)
			{
				ABDJHMBFMBN(NMBFAHLNFFF: false, JNLEFNOFKED.HolderNotInView);
			}
			else
			{
				CBHNHJBBJHL().Forget();
			}
		}
	}

	private void COFAAEBCHBH()
	{
		if (JKDMMMKNMEF != null && (JKDMMMKNMEF.IEDGGEOCMPN == 4 || JKDMMMKNMEF.IEDGGEOCMPN == 16) && LAEEMFHIDIA != null)
		{
			UnityEngine.Object.Destroy(LAEEMFHIDIA);
		}
	}

	private void DINPONGPGAK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(625u, KEFJKGHMKAH);
		if (EHLGHDDDALL != null)
		{
			EHLGHDDDALL.RemoveListener(643u, NNPJODLHJNH);
			EHLGHDDDALL.RemoveListener(47u, NMIJDALPKFI);
			EHLGHDDDALL = null;
		}
	}

	public override void ICNEAHCIBDP()
	{
		(KDJMPJPFDOA as PCOHJEMMBED)?.DOGLGDHNHNC(this);
		JDPKAGLOAAJ();
		base.ICNEAHCIBDP();
		COFAAEBCHBH();
	}

	[AsyncStateMachine(typeof(GCLNLIBCGAI))]
	private UniTaskVoid CBHNHJBBJHL()
	{
		GCLNLIBCGAI stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003Et__builder = AsyncUniTaskVoidMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void NNPJODLHJNH(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 122;
	}

	private void BOEPJNHNHLN()
	{
		if (JKDMMMKNMEF != null && (JKDMMMKNMEF.IEDGGEOCMPN == 4 || JKDMMMKNMEF.IEDGGEOCMPN == 16))
		{
			HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(KKGEHCPMFDC.GPNEDNDNELJ);
			Renderer renderer = null;
			if (hCMEGELGGDA is IMIPKEGHHMP iMIPKEGHHMP)
			{
				renderer = iMIPKEGHHMP.JEMOHMDKCNI.IIBJCCNHIAC(1);
			}
			else if (hCMEGELGGDA is MJDGGFCLNLM)
			{
				renderer = JJIHCAPFEHO.IJMJDNOBGLK(hCMEGELGGDA.JEMOHMDKCNI.JLJJLHALGAD as GameObject, 0)?.GetComponent<Renderer>();
			}
			if (!(renderer != null))
			{
				return;
			}
			SkinnedMeshRenderer[] componentsInChildren = AAFLPOEJELP.GetComponentsInChildren<SkinnedMeshRenderer>();
			GameObject gameObject = UnityEngine.Object.Instantiate(renderer.gameObject);
			AAJLENFMMFF(gameObject.transform);
			Renderer component = gameObject.GetComponent<Renderer>();
			if (componentsInChildren.Length != 0)
			{
				Material material = componentsInChildren[0].material;
				if (material != null)
				{
					component.material = UnityEngine.Object.Instantiate(material);
				}
			}
			else
			{
				component.material = Singleton<JIHMNDGPNMF>.Instance.IGGGOOPDAHI("Effect_sub/Materials/FX_StrangeDoll_003");
			}
			component.enabled = true;
			gameObject.SetActive(value: true);
			LAEEMFHIDIA = gameObject;
		}
		else if (JKDMMMKNMEF != null && JKDMMMKNMEF.BJPCFOGOMHG != 0)
		{
			LighteningCtrl lighteningCtrl = AAFLPOEJELP?.GetComponent<LighteningCtrl>();
			if (lighteningCtrl != null)
			{
				Transform cONEILLICCH = FPPDCFMFBAD(JKDMMMKNMEF.PODLLNOBDFO, JKDMMMKNMEF.KINKNDOMGJE);
				Transform jCECOLIPJCB = FPPDCFMFBAD(OIBGDOCOIBC.Maker, (PIMILFHPNJI)JKDMMMKNMEF.BJPCFOGOMHG);
				lighteningCtrl.IAEDOJFGINB(cONEILLICCH, jCECOLIPJCB);
			}
		}
	}

	public override void MIAPJMPMHFI()
	{
		base.MIAPJMPMHFI();
		if (JKDMMMKNMEF != null && (JKDMMMKNMEF.IEDGGEOCMPN == 4 || JKDMMMKNMEF.IEDGGEOCMPN == 16))
		{
			SkinnedMeshMerger component = AAFLPOEJELP.GetComponent<SkinnedMeshMerger>();
			if ((bool)component && Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(KKGEHCPMFDC.GPNEDNDNELJ) is IMIPKEGHHMP)
			{
				component.enabled = false;
				component.enabled = true;
			}
		}
	}

	[AsyncStateMachine(typeof(OCCOOPNGLJF))]
	private UniTaskVoid NNBJNBBCDPK()
	{
		OCCOOPNGLJF stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003Et__builder = AsyncUniTaskVoidMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void NMIJDALPKFI(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.PGLIFEADPLM is uint num && num == ENLJDMPMOBE)
		{
			CBHNHJBBJHL().Forget();
		}
		else
		{
			PFFOLHMDADF();
		}
	}

	public unsafe BIFHDKAAFEB()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		Unsafe.Write((void*)(nint)/*Error near IL_0003: Stack underflow*/, /*Error near IL_0003: Stack underflow*/);
		if ((int)/*Error near IL_0004: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void BGEOHDGJPOC()
	{
		(KDJMPJPFDOA as PCOHJEMMBED)?.DOGLGDHNHNC(this);
		Singleton<INILNBIPACN>.Instance.IHNHFMFCGGM(HCJPPENCLFB);
		if (ILHGPACFKMK)
		{
			DINPONGPGAK();
		}
		if (PNIEMPIIOMO != null && AAFLPOEJELP != null && AAFLPOEJELP.activeInHierarchy)
		{
			CKIJJBECLLK = false;
			Singleton<INILNBIPACN>.Instance.GOMDBFPOGGC(this);
			NLJMIDDLAFP nLJMIDDLAFP = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB;
			if (nLJMIDDLAFP == null || nLJMIDDLAFP.BFNMHCFDELN != JNPLIJFMHMB.eEnd)
			{
				NNBJNBBCDPK();
				return;
			}
		}
		base.BGEOHDGJPOC();
	}

	private void FFOHPDCHNPF()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(625u, KEFJKGHMKAH);
		KGKGCEPHPHG kGKGCEPHPHG = Singleton<OGNDAJIEOHA>.Instance?.IMGJCKONECM?.DBKDFKOEEIF;
		if (kGKGCEPHPHG != null)
		{
			EHLGHDDDALL = kGKGCEPHPHG;
			EHLGHDDDALL.AddListener(643u, NNPJODLHJNH);
			EHLGHDDDALL.AddListener(47u, NMIJDALPKFI);
		}
	}

	public override void PADJHECFOCO()
	{
		if (!CKIJJBECLLK)
		{
			ADALIDLAOOE = ECFDAMBKJJE.HasValue;
			GNHDGGBNDHP();
			JPPCDKNDJDK();
			CAIMMIIHAKO();
			if (ECFDAMBKJJE.HasValue)
			{
				KLILFFHMLEG();
				PCOHJEMMBED pCOHJEMMBED = (PCOHJEMMBED)(KDJMPJPFDOA = new PCOHJEMMBED(this, AAFLPOEJELP.transform, KDJMPJPFDOA, ECFDAMBKJJE.Value));
				base.PADJHECFOCO();
				pCOHJEMMBED.Update(0f, this);
				IHHGFEALAEC(ONEEEAEFJPI);
				ADALIDLAOOE = false;
				IPENKJCNOPB(JEKKLONAJKK);
				LNMMLILOIBA();
			}
			else
			{
				LNMMLILOIBA();
				KLILFFHMLEG();
				base.PADJHECFOCO();
			}
			BOEPJNHNHLN();
			JDPKAGLOAAJ();
			PNIEMPIIOMO = AAFLPOEJELP?.GetComponent<BattleParticleFadeInOut>();
			ILHGPACFKMK = JKDMMMKNMEF != null && JKDMMMKNMEF.FIOIDILAAHM;
			if (ILHGPACFKMK)
			{
				ENLJDMPMOBE = KKGEHCPMFDC.GPNEDNDNELJ;
				PFFOLHMDADF(NCKJHDHPHCF: true);
				FFOHPDCHNPF();
			}
			else
			{
				PNIEMPIIOMO?.MGKAGNCAIOI().Forget();
			}
		}
	}

	internal void IHHGFEALAEC(JNLEFNOFKED BIHOOBHOMMJ)
	{
		JNLEFNOFKED oNEEEAEFJPI = ONEEEAEFJPI;
		ONEEEAEFJPI = BIHOOBHOMMJ;
		if (ECFDAMBKJJE.HasValue && CKIJJBECLLK)
		{
			ABDJHMBFMBN(NMBFAHLNFFF: false, BIHOOBHOMMJ);
			ABDJHMBFMBN(NMBFAHLNFFF: true, oNEEEAEFJPI & ~BIHOOBHOMMJ);
		}
	}

	private void KEFJKGHMKAH(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 122;
	}

	private bool HKBHLBMIALI()
	{
		OGNDAJIEOHA oGNDAJIEOHA = Singleton<OGNDAJIEOHA>.Instance;
		HCMEGELGGDA hCMEGELGGDA = oGNDAJIEOHA.GFBNLIOALJA;
		if (hCMEGELGGDA != null)
		{
			return hCMEGELGGDA.GPNEDNDNELJ == ENLJDMPMOBE;
		}
		HCMEGELGGDA hCMEGELGGDA2 = oGNDAJIEOHA.JHJDBECCFKK;
		if (hCMEGELGGDA2 != null)
		{
			return hCMEGELGGDA2.GPNEDNDNELJ == ENLJDMPMOBE;
		}
		GEDOJPFMCMG gEDOJPFMCMG = oGNDAJIEOHA.MPENGFBMNJI;
		if (gEDOJPFMCMG != null)
		{
			return gEDOJPFMCMG.GPNEDNDNELJ == ENLJDMPMOBE;
		}
		return false;
	}

	protected override void IPENKJCNOPB(bool HAMJCPFIONN)
	{
		if (ECFDAMBKJJE.HasValue && (ADALIDLAOOE || ONEEEAEFJPI != JNLEFNOFKED.None))
		{
			HAMJCPFIONN = false;
		}
		base.IPENKJCNOPB(HAMJCPFIONN);
	}
}
