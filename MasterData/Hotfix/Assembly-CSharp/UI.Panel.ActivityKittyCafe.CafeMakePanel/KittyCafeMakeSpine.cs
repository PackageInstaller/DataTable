using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using LogEngine;
using Spine;
using UnityEngine;

namespace UI.Panel.ActivityKittyCafe.CafeMakePanel;

public class KittyCafeMakeSpine : MonoBehaviour
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct AHMGLPMJCLL : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public int millisecondsDelay;

		public KittyCafeMakeSpine _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			KittyCafeMakeSpine kittyCafeMakeSpine = _003C_003E4__this;
			try
			{
				UniTask.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = UniTask.Delay(millisecondsDelay).GetAwaiter();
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
				kittyCafeMakeSpine.GGOMNMCKOBJ();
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

	[CompilerGenerated]
	private sealed class IPHOKPGFFMH
	{
		public bool needRelease;

		public Action releaseCall;

		public KittyCafeMakeSpine _003C_003E4__this;

		internal void GPHOHPOAOBP()
		{
			if (needRelease)
			{
				releaseCall?.Invoke();
				_003C_003E4__this.GCOIBHGFMOC();
			}
		}

		public IPHOKPGFFMH()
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct EKAOMHJBNNK : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public int millisecondsDelay;

		public KittyCafeMakeSpine _003C_003E4__this;

		public bool needRelease;

		public bool perfect;

		public Action releaseCall;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			KittyCafeMakeSpine kittyCafeMakeSpine = _003C_003E4__this;
			try
			{
				UniTask.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = UniTask.Delay(millisecondsDelay).GetAwaiter();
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
				kittyCafeMakeSpine.AKLKDJOMNEE(needRelease, perfect, releaseCall);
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

	[CompilerGenerated]
	private sealed class NLFHIMLLKBE
	{
		public bool needRelease;

		public Action releaseCall;

		public KittyCafeMakeSpine _003C_003E4__this;

		internal void AJJADNIACIM()
		{
			if (needRelease)
			{
				releaseCall?.Invoke();
				_003C_003E4__this.GCOIBHGFMOC();
			}
		}

		public NLFHIMLLKBE()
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

	private LKIGGIKILNI JDGHHIHJILB;

	private FNMBMMLEPIP KNBLKNNAPJJ;

	private BJBLJPMPKPL INHCCHCLNCF;

	private Action<KittyCafeMakeSpine> NIAEGEPBLLB;

	private GameObject ICCKHAGODMD;

	private GameObject FKJFBCBJNKC;

	private GameObject NEJKBLMEAAK;

	protected GameObject ACJNKCJIGAD;

	protected Transform ENKDIIPOMBE;

	protected RectTransform AMLENMNDHHA;

	protected GameObject BDADFOGMDCG;

	private GFSpineUI ANKAOONOMAO;

	private Tweener AIJIPAMPBFC;

	protected bool HNLNOGBIPGE;

	private Action<bool> IIEIHNFDAEC;

	public bool IsCat;

	public bool IsDialoguePos;

	private KHLJANAHEGJ LKDGLOCGJGN;

	public bool CJMIODAMPAK => HNLNOGBIPGE;

	[CompilerGenerated]
	private void JKPMGJBPAMM(TrackEntry DNJCBANEIAH)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEC*/;
	}

	private void IKHJGFKHING()
	{
		PADJHECFOCO(1, "happy", ABIFNFEAIOP: true);
	}

	public void CCIKKJPJLHH(bool AGLHHLLCJJN = false, Action JGGNFNPOIKH = null)
	{
		IPHOKPGFFMH CS_0024_003C_003E8__locals6 = new IPHOKPGFFMH();
		CS_0024_003C_003E8__locals6.needRelease = AGLHHLLCJJN;
		CS_0024_003C_003E8__locals6.releaseCall = JGGNFNPOIKH;
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		if (null == AMLENMNDHHA)
		{
			return;
		}
		float endValue = AMLENMNDHHA.anchoredPosition.x + KAMLBAFOHGG.PAHFLKLMAIC * 10f;
		AMLENMNDHHA.DOAnchorPosX(endValue, KAMLBAFOHGG.KNJKKFOFJLB * 10f).SetEase(Ease.Linear).OnComplete(() =>
		{
			if (CS_0024_003C_003E8__locals6.needRelease)
			{
				CS_0024_003C_003E8__locals6.releaseCall?.Invoke();
				CS_0024_003C_003E8__locals6._003C_003E4__this.GCOIBHGFMOC();
			}
		});
		MONCHPKLHJB();
	}

	public void GCOMOJDHOPL(IGFSpine.PPLAIOHHFIO PLCFFDLGPCK)
	{
		if (BDADFOGMDCG != null && ANKAOONOMAO != null)
		{
			ANKAOONOMAO.GCOMOJDHOPL(PLCFFDLGPCK);
		}
	}

	private void BMOEFNIFFON()
	{
		MONCHPKLHJB();
		ODLPHPCMEOB();
	}

	private void Update()
	{
		if (!(ANKAOONOMAO == null) && LKDGLOCGJGN != null && LKDGLOCGJGN.AOJLKMGGJCD)
		{
			LKDGLOCGJGN.FADKNEGGNHE(AMLENMNDHHA);
		}
	}

	private void MONCHPKLHJB()
	{
		JCAGGFOAOOJ("walk");
	}

	public void FBDPGDOINDK(Vector2 DPADODCKOMF, bool DIFALMIJJAK = false)
	{
		AMLENMNDHHA.anchoredPosition = DPADODCKOMF;
		IsDialoguePos = DIFALMIJJAK;
	}

	public void AKLKDJOMNEE(bool AGLHHLLCJJN, bool PHJBMJKAIEC, Action JGGNFNPOIKH = null)
	{
		NLFHIMLLKBE CS_0024_003C_003E8__locals6 = new NLFHIMLLKBE();
		CS_0024_003C_003E8__locals6.needRelease = AGLHHLLCJJN;
		CS_0024_003C_003E8__locals6.releaseCall = JGGNFNPOIKH;
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		if (null == AMLENMNDHHA)
		{
			return;
		}
		float endValue = AMLENMNDHHA.anchoredPosition.x + KAMLBAFOHGG.PAHFLKLMAIC * 10f;
		AMLENMNDHHA.DOAnchorPosX(endValue, KAMLBAFOHGG.KNJKKFOFJLB * 5.5f).SetEase(Ease.Linear).OnComplete(() =>
		{
			if (CS_0024_003C_003E8__locals6.needRelease)
			{
				CS_0024_003C_003E8__locals6.releaseCall?.Invoke();
				CS_0024_003C_003E8__locals6._003C_003E4__this.GCOIBHGFMOC();
			}
		});
		if (PHJBMJKAIEC)
		{
			CEEOFKKJLDO();
		}
		else
		{
			BMOEFNIFFON();
		}
	}

	public void GLMALDFAFJB()
	{
		JCAGGFOAOOJ("serve", ABIFNFEAIOP: false, (TrackEntry DNJCBANEIAH) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEC*/;
		});
	}

	public void MDFFJFIEBAO()
	{
		LKDGLOCGJGN.AGHHMENBCAK(IDJOLHPECMD: false);
	}

	public void CJKPJNKEKGJ(bool MGAENHIMKNK)
	{
		if (ANKAOONOMAO == null)
		{
			LoggerHelper.Error("Spine 还未加载完成");
			return;
		}
		if (FKJFBCBJNKC == null)
		{
			FKJFBCBJNKC = Singleton<JIHMNDGPNMF>.Instance.HGAELDHMNFC("KittyCafe2_VFX_charm");
			FKJFBCBJNKC.transform.SetParent(AMLENMNDHHA, worldPositionStays: false);
			FKJFBCBJNKC.transform.localPosition = new Vector3(30f, 100f, 0f);
		}
		FKJFBCBJNKC.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (MGAENHIMKNK)
		{
			FKJFBCBJNKC.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	private void ODLPHPCMEOB()
	{
		PADJHECFOCO(1, "angry", ABIFNFEAIOP: true);
	}

	private void PAHKIGOFAGM(string AJHOHMNKFJH, UnityEngine.Object BPHHALPPCME, object KBPOAHCNKOE)
	{
		BDADFOGMDCG = (GameObject)BPHHALPPCME;
		if (!(BDADFOGMDCG == null))
		{
			if (IsCat)
			{
				BDADFOGMDCG.name = KNBLKNNAPJJ.BAIDFAAKMIN + " : Cat";
			}
			else
			{
				BDADFOGMDCG.name = $"{KNBLKNNAPJJ.BAIDFAAKMIN} : {JDGHHIHJILB.IHCHOJFOAAJ}";
			}
			BDADFOGMDCG.transform.SetParent(AMLENMNDHHA, worldPositionStays: false);
			BDADFOGMDCG.transform.localPosition = Vector3.zero;
			ANKAOONOMAO = BDADFOGMDCG.GetComponent<GFSpineUI>();
			ANKAOONOMAO.PBEDHJLFBHF(KNBLKNNAPJJ.BAIDFAAKMIN);
			HNLNOGBIPGE = true;
			BFIOPAOHAGE();
			NIAEGEPBLLB?.Invoke(this);
		}
	}

	private void PADJHECFOCO(int MAPPOCOBJGK, string IFJKIICMFLO, bool ABIFNFEAIOP, Spine.AnimationState.TrackEntryDelegate HNLPNIFPNNG = null)
	{
		if (ANKAOONOMAO == null)
		{
			LoggerHelper.Error("Spine 还未加载完成");
		}
		else
		{
			if (ANKAOONOMAO.KNGLGBNKODF == null)
			{
				return;
			}
			Spine.Animation animation = ANKAOONOMAO.LDLIOMMPMLA(IFJKIICMFLO);
			if (animation != null)
			{
				TrackEntry trackEntry = ANKAOONOMAO.PADJHECFOCO(MAPPOCOBJGK, IFJKIICMFLO, ABIFNFEAIOP);
				if (HNLPNIFPNNG != null)
				{
					trackEntry.Complete += HNLPNIFPNNG;
				}
			}
		}
	}

	public void FHCNAMLOJLL()
	{
		BFIOPAOHAGE();
		MDFFJFIEBAO();
	}

	public void GCOIBHGFMOC()
	{
		DOTween.Kill(ACJNKCJIGAD);
		if (BDADFOGMDCG != null)
		{
			if (ANKAOONOMAO != null)
			{
				ANKAOONOMAO.DGGKOILCEBJ(1f);
				ANKAOONOMAO.HAAIFIPANFC();
			}
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BDADFOGMDCG);
		}
		if (ICCKHAGODMD != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(ICCKHAGODMD.transform.gameObject);
			ICCKHAGODMD = null;
		}
		if (FKJFBCBJNKC != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(FKJFBCBJNKC.transform.gameObject);
			FKJFBCBJNKC = null;
		}
		if (NEJKBLMEAAK != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(NEJKBLMEAAK.transform.gameObject);
			NEJKBLMEAAK = null;
		}
		if (AMLENMNDHHA != null)
		{
			UnityEngine.Object.Destroy(AMLENMNDHHA.gameObject);
		}
	}

	public void NECAHOJONCO(BJBLJPMPKPL EENGCDJOFIM)
	{
		INHCCHCLNCF = EENGCDJOFIM;
	}

	public void IPKPIFCJLKM()
	{
		JCAGGFOAOOJ("solicit", ABIFNFEAIOP: false, (TrackEntry DNJCBANEIAH) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEC*/;
		});
	}

	[CompilerGenerated]
	private void HIJECNELCFO(TrackEntry DNJCBANEIAH)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEC*/;
	}

	public void NNJFGDCJCGC()
	{
		INHCCHCLNCF.NNJFGDCJCGC(FMDHHEJLPML: true);
	}

	[AsyncStateMachine(typeof(EKAOMHJBNNK))]
	public UniTaskVoid BEDIPDHAGKL(int FCLKDPPGIHC, bool AGLHHLLCJJN, bool PHJBMJKAIEC, Action JGGNFNPOIKH = null)
	{
		EKAOMHJBNNK stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine.millisecondsDelay = FCLKDPPGIHC;
		stateMachine.needRelease = AGLHHLLCJJN;
		stateMachine.perfect = PHJBMJKAIEC;
		stateMachine.releaseCall = JGGNFNPOIKH;
		stateMachine._003C_003Et__builder = AsyncUniTaskVoidMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public KittyCafeMakeSpine()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static KittyCafeMakeSpine GGIMPGKPCML(Transform OJEBGDAMEPG, LKIGGIKILNI JLBFMGAAAKK, Action<KittyCafeMakeSpine> OLFLJABMGCC)
	{
		if (JLBFMGAAAKK == null)
		{
			return null;
		}
		uint num = JLBFMGAAAKK.OBLCBPDOBOI;
		FNMBMMLEPIP dataById = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(num);
		if (dataById == null)
		{
			return null;
		}
		GameObject gameObject = new GameObject(dataById.BAIDFAAKMIN);
		KittyCafeMakeSpine kittyCafeMakeSpine = gameObject.AddComponent<KittyCafeMakeSpine>();
		kittyCafeMakeSpine.AMLENMNDHHA = gameObject.AddComponent<RectTransform>();
		kittyCafeMakeSpine.ENKDIIPOMBE = OJEBGDAMEPG;
		kittyCafeMakeSpine.AMLENMNDHHA.SetParent(OJEBGDAMEPG, worldPositionStays: false);
		kittyCafeMakeSpine.JDGHHIHJILB = JLBFMGAAAKK;
		kittyCafeMakeSpine.KNBLKNNAPJJ = dataById;
		kittyCafeMakeSpine.NIAEGEPBLLB = OLFLJABMGCC;
		kittyCafeMakeSpine.IsCat = false;
		kittyCafeMakeSpine.MMLKGEJFGGL();
		return kittyCafeMakeSpine;
	}

	private void JCAGGFOAOOJ(string IFJKIICMFLO, bool ABIFNFEAIOP = true, Spine.AnimationState.TrackEntryDelegate HNLPNIFPNNG = null)
	{
		PADJHECFOCO(0, IFJKIICMFLO, ABIFNFEAIOP, HNLPNIFPNNG);
	}

	public static KittyCafeMakeSpine JGFHBEODFEE(Transform OJEBGDAMEPG, uint OBLCBPDOBOI, Action<KittyCafeMakeSpine> OLFLJABMGCC)
	{
		if (OBLCBPDOBOI == 0)
		{
			return null;
		}
		FNMBMMLEPIP dataById = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(OBLCBPDOBOI);
		if (dataById == null)
		{
			return null;
		}
		GameObject gameObject = new GameObject(dataById.BAIDFAAKMIN);
		KittyCafeMakeSpine kittyCafeMakeSpine = gameObject.AddComponent<KittyCafeMakeSpine>();
		kittyCafeMakeSpine.AMLENMNDHHA = gameObject.AddComponent<RectTransform>();
		kittyCafeMakeSpine.ENKDIIPOMBE = OJEBGDAMEPG;
		kittyCafeMakeSpine.AMLENMNDHHA.SetParent(OJEBGDAMEPG, worldPositionStays: false);
		kittyCafeMakeSpine.KNBLKNNAPJJ = dataById;
		kittyCafeMakeSpine.NIAEGEPBLLB = OLFLJABMGCC;
		kittyCafeMakeSpine.IsCat = true;
		kittyCafeMakeSpine.MMLKGEJFGGL();
		return kittyCafeMakeSpine;
	}

	public void DLKLJGCPGML(bool MGAENHIMKNK)
	{
		if (ANKAOONOMAO == null)
		{
			LoggerHelper.Error("Spine 还未加载完成");
			return;
		}
		if (ICCKHAGODMD == null)
		{
			ICCKHAGODMD = Singleton<JIHMNDGPNMF>.Instance.HGAELDHMNFC("KittyCafe2_VFX_angry");
			ICCKHAGODMD.transform.SetParent(AMLENMNDHHA, worldPositionStays: false);
			ICCKHAGODMD.transform.localPosition = new Vector3(30f, 100f, 0f);
		}
		ICCKHAGODMD.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (MGAENHIMKNK)
		{
			ICCKHAGODMD.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	public void GGOMNMCKOBJ()
	{
		if (!(null == AMLENMNDHHA))
		{
			float endValue = AMLENMNDHHA.anchoredPosition.x + KAMLBAFOHGG.PAHFLKLMAIC;
			AMLENMNDHHA.DOAnchorPosX(endValue, KAMLBAFOHGG.KNJKKFOFJLB).SetEase(Ease.Linear).OnComplete(BFIOPAOHAGE);
			MONCHPKLHJB();
			ONNHEAGJNIA();
		}
	}

	private void BFIOPAOHAGE()
	{
		JCAGGFOAOOJ("idle");
	}

	private void CEEOFKKJLDO()
	{
		GIKIGEHJINI();
		IKHJGFKHING();
	}

	public void ONNHEAGJNIA()
	{
		LKDGLOCGJGN.AGHHMENBCAK(IDJOLHPECMD: true);
	}

	private void MMLKGEJFGGL()
	{
		if (KNBLKNNAPJJ.BAIDFAAKMIN.EndsWith("_F"))
		{
			Singleton<JIHMNDGPNMF>.Instance.IPCNIHDMMJP("customer_F", PAHKIGOFAGM);
		}
		else if (KNBLKNNAPJJ.BAIDFAAKMIN.EndsWith("_M"))
		{
			Singleton<JIHMNDGPNMF>.Instance.IPCNIHDMMJP("customer_M", PAHKIGOFAGM);
		}
		else if (KNBLKNNAPJJ.BAIDFAAKMIN.StartsWith("cat_"))
		{
			Singleton<JIHMNDGPNMF>.Instance.IPCNIHDMMJP("Cat", PAHKIGOFAGM);
		}
		else
		{
			Singleton<JIHMNDGPNMF>.Instance.FNKKNOJAHDD(KNBLKNNAPJJ.BAIDFAAKMIN, PAHKIGOFAGM);
		}
	}

	private void GIKIGEHJINI()
	{
		JCAGGFOAOOJ("walk_coffee");
	}

	[AsyncStateMachine(typeof(AHMGLPMJCLL))]
	public UniTaskVoid CPNOBDFEPBA(int FCLKDPPGIHC)
	{
		AHMGLPMJCLL stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine.millisecondsDelay = FCLKDPPGIHC;
		stateMachine._003C_003Et__builder = AsyncUniTaskVoidMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void JPEOECMKEBD()
	{
		if (!(null == AMLENMNDHHA))
		{
			float endValue = AMLENMNDHHA.anchoredPosition.x + KAMLBAFOHGG.PAHFLKLMAIC * 2f;
			AMLENMNDHHA.DOAnchorPosX(endValue, KAMLBAFOHGG.KNJKKFOFJLB * 0.5f).SetEase(Ease.Linear).OnComplete(BFIOPAOHAGE);
			MONCHPKLHJB();
			ONNHEAGJNIA();
		}
	}

	public void OELBFFGPCDD(KHLJANAHEGJ IOEJKGDKPBB)
	{
		LKDGLOCGJGN = IOEJKGDKPBB;
	}

	public void HFNGKPLEFBH(bool MGAENHIMKNK)
	{
		if (ANKAOONOMAO == null)
		{
			LoggerHelper.Error("Spine 还未加载完成");
			return;
		}
		if (NEJKBLMEAAK == null)
		{
			NEJKBLMEAAK = Singleton<JIHMNDGPNMF>.Instance.HGAELDHMNFC("KittyCafe2_VFX_happy");
			NEJKBLMEAAK.transform.SetParent(AMLENMNDHHA, worldPositionStays: false);
			NEJKBLMEAAK.transform.localPosition = new Vector3(30f, 100f, 0f);
		}
		NEJKBLMEAAK.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (MGAENHIMKNK)
		{
			NEJKBLMEAAK.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}
}
