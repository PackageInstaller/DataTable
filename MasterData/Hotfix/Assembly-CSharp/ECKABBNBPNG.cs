using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ECKABBNBPNG : KADEMHEBALC
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct PJHAFMIPJAI : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public ECKABBNBPNG _003C_003E4__this;

		public int pageIndex;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<GameObject>.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ECKABBNBPNG eCKABBNBPNG = _003C_003E4__this;
			try
			{
				if ((uint)num > 1u)
				{
					POIKMNKBCAF.BCPIIMECPEP.KABDKCMGNEC();
					eCKABBNBPNG.EMFNLJPPGHH.CIHOBLAFLGL();
					eCKABBNBPNG.CIHLDELBCJO?.CIHOBLAFLGL();
					eCKABBNBPNG.DBMJBPFBJPE();
					eCKABBNBPNG.FHPEEMBKMJD.CIHOBLAFLGL();
					if (eCKABBNBPNG.NPOPPLBGGHK != null && !eCKABBNBPNG.NPOPPLBGGHK.IsCancellationRequested)
					{
						eCKABBNBPNG.NPOPPLBGGHK.Cancel();
					}
					POIKMNKBCAF.BCPIIMECPEP.AGPKIANAALG();
				}
				try
				{
					UniTask.Awaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0208;
					}
					UniTask<GameObject>.Awaiter awaiter2;
					if (num == 1)
					{
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0281;
					}
					eCKABBNBPNG.NPOPPLBGGHK = new CancellationTokenSource();
					if (pageIndex < eCKABBNBPNG.DEOMKOCICPL.Count)
					{
						if (pageIndex == 0)
						{
							eCKABBNBPNG.MEGDOMCDANJ = Time.frameCount;
						}
						eCKABBNBPNG.FCHGPGONDMM(KGLHBNLBMMA: false);
						eCKABBNBPNG.CPAEECNNONN = false;
						eCKABBNBPNG.LIMJDFENFNB = pageIndex;
						uint num2 = eCKABBNBPNG.DEOMKOCICPL.get_Item(eCKABBNBPNG.LIMJDFENFNB);
						Singleton<POIKMNKBCAF>.Instance.HCCMKAJFPMO(num2);
						NGMJHIMHDBK dataById = LKPKEOCIFAI.HGLGBJNGGHP.GetDataById(num2);
						eCKABBNBPNG.PEALIMKGOEH = new NKLPIPAEHCL(dataById);
						eCKABBNBPNG.KFKMAFFBONI = false;
						LoggerHelper.Info($"<color=cyan> [Tutorial - {eCKABBNBPNG.IADFPNDOMEK}] {eCKABBNBPNG.PEALIMKGOEH}  FrameCount: {Time.frameCount}</color>");
						eCKABBNBPNG.KGPGHBLGCHM();
						awaiter = eCKABBNBPNG.DPDPJPAJJIL((int)(Math.Max(eCKABBNBPNG.PEALIMKGOEH.MHNLELMDLHI, 0.15000000596046448) * 1000.0), 10, eCKABBNBPNG.NPOPPLBGGHK.Token).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0208;
					}
					Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC($"引导已经是最后一页, 但引导ui没有正常关闭!  GroupId: {eCKABBNBPNG.PEALIMKGOEH.NIGNAOPNOIE}  pageId: {eCKABBNBPNG.DEOMKOCICPL.get_Item(eCKABBNBPNG.LIMJDFENFNB)}");
					goto end_IL_000e;
					IL_0208:
					awaiter.GetResult();
					awaiter2 = eCKABBNBPNG.DHJNDBBAECF.AELGLIAFNOM(eCKABBNBPNG.PEALIMKGOEH, eCKABBNBPNG.NPOPPLBGGHK.Token).GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
					goto IL_0281;
					IL_0281:
					awaiter2.GetResult();
					eCKABBNBPNG.GLDLAPMOOHD = eCKABBNBPNG.JCIFJCEANNC();
					eCKABBNBPNG.FCHGPGONDMM(KGLHBNLBMMA: true);
					eCKABBNBPNG.FBDHPGBNBBB();
					eCKABBNBPNG.EEKOEMKFJIP();
					eCKABBNBPNG.CPAEECNNONN = true;
					POIKMNKBCAF.BCPIIMECPEP.DFIHOGBGGCL();
					if (eCKABBNBPNG.CGCHHGFFLJO != null)
					{
						if (eCKABBNBPNG.PEALIMKGOEH.BNFCFLKDEGN)
						{
							eCKABBNBPNG.CGCHHGFFLJO.FODDKIJLOPH(NLANONOBGJO.UserHide);
						}
						else
						{
							eCKABBNBPNG.CGCHHGFFLJO.EJCDAKPPOKM(NLANONOBGJO.UserHide);
						}
					}
					if (eCKABBNBPNG.PEALIMKGOEH.OOKEJGOGFFC != NBMNIIABCEE.ClickUiHighlight)
					{
						if (!KECMOMBLHJL.DDKKIEHMBEG)
						{
							POIKMNKBCAF.BCPIIMECPEP.MEJOIDPEHDG(eCKABBNBPNG.DHJNDBBAECF.DEEIBJADCBF);
						}
						else
						{
							LoggerHelper.Info($"[Tutorial - {eCKABBNBPNG.IADFPNDOMEK}] Avg中不检查GoTarget可见性, 等待Avg结束后再开始检测GoTarget可见性!    Frame:{Time.frameCount}");
						}
					}
				}
				catch (OperationCanceledException)
				{
					LoggerHelper.Info($"[Tutorial - {eCKABBNBPNG.IADFPNDOMEK}] Cancel ctsForNextPage!     Frame:{Time.frameCount}");
					goto end_IL_000e;
				}
				catch (Exception aCBCOICCOFJ)
				{
					Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC(eCKABBNBPNG.PEALIMKGOEH?.ToString(), aCBCOICCOFJ);
					goto end_IL_000e;
				}
				finally
				{
					if (num < 0)
					{
						eCKABBNBPNG.NPOPPLBGGHK?.Dispose();
						eCKABBNBPNG.NPOPPLBGGHK = null;
					}
				}
				try
				{
					eCKABBNBPNG.NBMEAGKABKL();
				}
				catch (Exception aCBCOICCOFJ2)
				{
					Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC(eCKABBNBPNG.PEALIMKGOEH?.ToString(), aCBCOICCOFJ2);
				}
				end_IL_000e:;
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
	private sealed class BCEGNCFCIMK
	{
		public NKLPIPAEHCL nextPage;

		public BCEGNCFCIMK()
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

		internal bool GLMHMGDOHNE(int uiType)
		{
			return FFDJIEBKKFN.FBAACGLAFNB(nextPage, uiType);
		}
	}

	private HEDNOBONEBE JHJAADNOPOK = new HEDNOBONEBE();

	private NKLPIPAEHCL PEALIMKGOEH;

	private uint DONIJOKCEHD;

	private IList<uint> DEOMKOCICPL;

	private int LIMJDFENFNB = -1;

	private readonly EPGJDHKJILJ DHJNDBBAECF = new EPGJDHKJILJ(ADMOHHHBPKL.System);

	private SystemGuideHighlightUI BHMOGHKHCEI;

	private Button HADNKOFILIA;

	private Text ALMMPFIOPIG;

	private Text EAIBPEIAFOL;

	private Image JIBNDNKLMPI;

	private GameObject GLDLAPMOOHD;

	private RectTransform NGJJHKIJHML;

	private RectTransform AKELKEOAJHF;

	private RectTransform GDIOPFEDDKM;

	private RectTransform NOHGJFLFEEJ;

	private GFPSHintContainer CGCHHGFFLJO;

	private RectTransform OHOICLOHIOE;

	private RectTransform GKCFKDLPJCN;

	private bool CPAEECNNONN;

	private int MEGDOMCDANJ;

	private CancellationTokenSource NPOPPLBGGHK;

	private bool PGEKOMFHJCF;

	private bool PFONOJJAPMJ;

	private bool JGDIBEAGKPF;

	private bool CPGONPBLLII;

	private bool KFKMAFFBONI;

	private KLDDCOLKPDO CIHLDELBCJO;

	private readonly AOFGDGJCHIC EMFNLJPPGHH = new AOFGDGJCHIC();

	private readonly LKGEHHACIOM FHPEEMBKMJD = new LKGEHHACIOM();

	private bool POALKJEIIDD;

	private CanvasGroup BDNEKNNIMOB;

	private GFGamepadGuideMask OKCGLIODNDM;

	public bool NIEHANNOGHF => EMFNLJPPGHH.EENMNDALKDO;

	protected override ADMOHHHBPKL IADFPNDOMEK
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	protected override void KCBJEEABHAM(PointerEventData IKDKPBFGCLO)
	{
		try
		{
			if (MIALDPGNMMJ(IKDKPBFGCLO))
			{
				NBMNIIABCEE nBMNIIABCEE = PEALIMKGOEH.OOKEJGOGFFC;
				if (nBMNIIABCEE == NBMNIIABCEE.ClickDrag)
				{
					JMCDKEMHECG(IKDKPBFGCLO, ExecuteEvents.beginDragHandler);
				}
			}
		}
		catch (Exception arg)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC($"{arg}     {PEALIMKGOEH}");
		}
	}

	private void JGLGHCNBABA()
	{
		DBMJBPFBJPE();
		CIHLDELBCJO?.CIHOBLAFLGL();
		CIHLDELBCJO = null;
		MBFFCJKFKJA();
		DHJNDBBAECF.GGMBBFPLMHH();
		if ((bool)GLDLAPMOOHD)
		{
			GLDLAPMOOHD = null;
		}
		FDOCGMJCEED();
		foreach (UnityEngine.Object item in JNLCGEAMOMI)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item);
		}
		JNLCGEAMOMI.Clear();
	}

	private void NBMEAGKABKL()
	{
		if (PEALIMKGOEH == null)
		{
			return;
		}
		if (PFONOJJAPMJ)
		{
			LoggerHelper.Info($"等待从服务器收到道具后, 再触发立即下一页类型!    Frame: {Time.frameCount}");
			return;
		}
		NBMNIIABCEE nBMNIIABCEE = PEALIMKGOEH.OOKEJGOGFFC;
		if (nBMNIIABCEE == NBMNIIABCEE.ClickUiHighlight)
		{
			LPIJNBGEPOF();
		}
	}

	private GameObject JCIFJCEANNC()
	{
		if (string.IsNullOrEmpty(PEALIMKGOEH.AEMIODFJKKJ))
		{
			return null;
		}
		int num = PEALIMKGOEH.AEMIODFJKKJ.IndexOf('/');
		string name = PEALIMKGOEH.AEMIODFJKKJ.Substring(0, num);
		string n = PEALIMKGOEH.AEMIODFJKKJ.Substring(num + 1, PEALIMKGOEH.AEMIODFJKKJ.Length - num - 1);
		GameObject gameObject = GameObject.Find(name);
		if (gameObject == null)
		{
			EMKPGLBFOED.JBPHMFJGDDE(IADFPNDOMEK, "TargetModel未找到, 请检查Model字段!");
			return null;
		}
		Transform transform = gameObject.transform.Find(n);
		if (transform == null)
		{
			EMKPGLBFOED.JBPHMFJGDDE(IADFPNDOMEK, "TargetModel未找到, 请检查Model字段!");
			return null;
		}
		return transform.gameObject;
	}

	private void JLNILHCODEM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (POIKMNKBCAF.BJFDOJOFELG.LMJOHLCNKHD && CPGONPBLLII)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC("引导中点击未解锁系统！！！");
		}
	}

	protected override void FALCDMCOLAO()
	{
		JGLGHCNBABA();
		FHPEEMBKMJD.CIHOBLAFLGL();
		EMFNLJPPGHH.CIHOBLAFLGL();
		Singleton<MessageSystemEx>.Instance.RemoveListener(301056u, EDAAMHDBBHO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301061u, PLHNPGOAGCI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301067u, JLNILHCODEM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301059u, LIFLABKHNNH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301098u, CPACDKMPJPI);
		MLLNNPOCEDM.GetComponent<LuaBindingNew>().BOMPAAMLPKN();
		base.FALCDMCOLAO();
	}

	protected override void GKHEACBCKAK(PointerEventData IKDKPBFGCLO)
	{
		try
		{
			if (IKDKPBFGCLO.button == PointerEventData.InputButton.Middle || IKDKPBFGCLO.button == PointerEventData.InputButton.Right)
			{
				return;
			}
			PGEKOMFHJCF = false;
			if (POIKMNKBCAF.BJFDOJOFELG.LCOMBHINNGE)
			{
				LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 不可点击状态，正在跳过或容错中!    {PEALIMKGOEH}");
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(113049));
				return;
			}
			if (PEALIMKGOEH == null)
			{
				Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC("尝试关闭 systemGuideCmdData is null的页???");
				HMOFOGPNMMH();
				FCHGPGONDMM(KGLHBNLBMMA: false);
				return;
			}
			if (PFONOJJAPMJ)
			{
				LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 等待道具领取完后才能下一步!    {PEALIMKGOEH}");
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(113049));
				if (JGDIBEAGKPF)
				{
					LoggerHelper.Info($"[Tutorial] 等待服务器返回道具领取结果!    {PEALIMKGOEH}");
					return;
				}
				LoggerHelper.Info($"[Tutorial] 尝试再次领取道具!    {PEALIMKGOEH}");
				KGPGHBLGCHM();
				return;
			}
			if (!CPAEECNNONN)
			{
				LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 全屏点击 需要等待显示时长{PEALIMKGOEH.MHNLELMDLHI}s后才能触发点击!    Frame: {Time.frameCount}");
				return;
			}
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN() ?? Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			if (mCCHHLJGDBF != null && !mCCHHLJGDBF.PDOHBMDKNGL)
			{
				LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 当前界面处于不可点击状态!    {PEALIMKGOEH}");
				return;
			}
			LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] onPointerClick   {PEALIMKGOEH}");
			if (PEALIMKGOEH.BNFCFLKDEGN)
			{
				PDPFKJJNJMM(IKDKPBFGCLO);
				return;
			}
			switch (PEALIMKGOEH.OOKEJGOGFFC)
			{
			case NBMNIIABCEE.ClickUi:
				BJDLLJKAKNP(IKDKPBFGCLO);
				break;
			case NBMNIIABCEE.ClickUiArea:
			case NBMNIIABCEE.ClickHighlight:
				JPOMFHHCEIN(IKDKPBFGCLO);
				break;
			default:
				throw new Exception($"[策划Bug] 点击类型{PEALIMKGOEH.OOKEJGOGFFC}-{(int)PEALIMKGOEH.OOKEJGOGFFC}未实现  {PEALIMKGOEH}");
			case NBMNIIABCEE.ClickDrag:
			case NBMNIIABCEE.ClickModel:
				break;
			}
		}
		catch (Exception arg)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC($"{arg}     {PEALIMKGOEH}");
		}
		finally
		{
			if (!PGEKOMFHJCF && !POIKMNKBCAF.BJFDOJOFELG.HCOFMDLCOBC.BNJFFKPALHN)
			{
				POIKMNKBCAF.BCPIIMECPEP.AIGDFCCINAJ();
			}
		}
	}

	protected override void IAGLIDFNKFO(bool KGLHBNLBMMA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (true)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	protected override void HKKODEKGBIG(PointerEventData IKDKPBFGCLO)
	{
		try
		{
			if (MIALDPGNMMJ(IKDKPBFGCLO))
			{
				NBMNIIABCEE nBMNIIABCEE = PEALIMKGOEH.OOKEJGOGFFC;
				if (nBMNIIABCEE == NBMNIIABCEE.ClickDrag)
				{
					JMCDKEMHECG(IKDKPBFGCLO, ExecuteEvents.pointerDownHandler);
				}
			}
		}
		catch (Exception arg)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC($"{arg}     {PEALIMKGOEH}");
		}
	}

	private void LALBGBMDOGJ(RectTransform OFMMBJAKPIN)
	{
		BHMOGHKHCEI.MLCBIPNBJLE(OFMMBJAKPIN, FEIIHLLIMLL);
	}

	private void FBDHPGBNBBB()
	{
		if (PEALIMKGOEH == null)
		{
			return;
		}
		if (PEALIMKGOEH.BDJPGEOPJPG != 0)
		{
			DLHAOHNLNBL dLHAOHNLNBL = new DLHAOHNLNBL();
			dLHAOHNLNBL.NIGNAOPNOIE = (int)PEALIMKGOEH.BDJPGEOPJPG;
			dLHAOHNLNBL.EKNGGLBKLLF = GLPNOHEJACP;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComGuideDialogV2PPT, dLHAOHNLNBL, 0u, KOOODOBOGBA.OFPKOLFGBEM.Tutorial);
			FCHGPGONDMM(KGLHBNLBMMA: false);
		}
		else if (PEALIMKGOEH.GLMNLGDJLGO != 0)
		{
			KECMOMBLHJL.CJCFMJDCPML(PEALIMKGOEH.GLMNLGDJLGO, (Action ACCGGGPIHAM, bool FMDHHEJLPML) =>
			{
				HINJJMHJPNJ();
			});
			FCHGPGONDMM(KGLHBNLBMMA: false);
		}
		else if (PEALIMKGOEH.KKGLEBGLMLO != 0)
		{
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)PEALIMKGOEH.KKGLEBGLMLO, NKMHJCKPONM: false, null, DHDAHHJCONM, null, OHFNIBHKDAG);
			FCHGPGONDMM(KGLHBNLBMMA: false);
		}
		else
		{
			FIAOILNJIEM();
			OJLINGHEBKI();
		}
	}

	private void IMMHKJJAPAE()
	{
		if (Singleton<POIKMNKBCAF>.Instance.POHHGJNEIFP && Time.frameCount != MEGDOMCDANJ && PEALIMKGOEH != null && PEALIMKGOEH.BDJPGEOPJPG == 0)
		{
			NKLPIPAEHCL nKLPIPAEHCL = DKDMNIAGGMG();
			if (nKLPIPAEHCL == null)
			{
				HNLPNIFPNNG();
				return;
			}
			FCHGPGONDMM(KGLHBNLBMMA: false);
			FIAILBNLPDJ();
			POIKMNKBCAF.BCPIIMECPEP.AGPKIANAALG();
			POIKMNKBCAF.BCPIIMECPEP.KABDKCMGNEC();
			EMFNLJPPGHH.DPKIFEBIKEK(nKLPIPAEHCL, AAGAABHDFMB);
		}
	}

	private void MAMLIPGIDLP()
	{
		POALKJEIIDD = true;
		Singleton<KOOODOBOGBA>.Instance.HGPODHCFINM(KOOODOBOGBA.OFPKOLFGBEM.Tutorial, NMBFAHLNFFF: false);
		if (MLLNNPOCEDM.activeSelf)
		{
			BDNEKNNIMOB.blocksRaycasts = false;
			OKCGLIODNDM.enabled = false;
		}
		LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}][ClickAction] remove click mask for await {PEALIMKGOEH.JKAHAIIIGFM}    Frame: {Time.frameCount}");
	}

	protected override void BMAJHCJJHOO()
	{
		OEGILHIJKMA(KGLHBNLBMMA: false);
		JGLGHCNBABA();
		DONIJOKCEHD = 0u;
		LIMJDFENFNB = -1;
		LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] onFinishTutorial {PEALIMKGOEH}");
		PEALIMKGOEH = null;
		CPAEECNNONN = false;
		PFONOJJAPMJ = false;
		JGDIBEAGKPF = false;
		EMFNLJPPGHH.CIHOBLAFLGL();
		CIHLDELBCJO?.CIHOBLAFLGL();
		CIHLDELBCJO = null;
		JHJAADNOPOK.GCOIBHGFMOC();
		POIKMNKBCAF.BCPIIMECPEP.AGPKIANAALG();
		if (NPOPPLBGGHK != null && !NPOPPLBGGHK.IsCancellationRequested)
		{
			NPOPPLBGGHK.Cancel();
		}
		POIKMNKBCAF.BCPIIMECPEP.KABDKCMGNEC();
	}

	private void LPIJNBGEPOF()
	{
		if (LIMJDFENFNB >= DEOMKOCICPL.Count - 1)
		{
			HNLPNIFPNNG();
		}
		else
		{
			AAGAABHDFMB();
		}
	}

	protected override void NCFONHLGGKK(PointerEventData IKDKPBFGCLO)
	{
		try
		{
			if (MIALDPGNMMJ(IKDKPBFGCLO))
			{
				NBMNIIABCEE nBMNIIABCEE = PEALIMKGOEH.OOKEJGOGFFC;
				if (nBMNIIABCEE == NBMNIIABCEE.ClickDrag)
				{
					JMCDKEMHECG(IKDKPBFGCLO, ExecuteEvents.pointerUpHandler, HCBHMIDNMDG: true);
				}
			}
		}
		catch (Exception arg)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC($"{arg}     {PEALIMKGOEH}");
		}
	}

	protected override void FGIGFEIJEMG()
	{
		DBMJBPFBJPE();
		FHPEEMBKMJD.CIHOBLAFLGL();
		if (POIKMNKBCAF.BJFDOJOFELG.LMJOHLCNKHD)
		{
			if (CIHLDELBCJO != null)
			{
				LoggerHelper.Info($"[Tutorial] 重连后等待取消ClickAction等待, 玩家可再次点击!    Frame: {Time.frameCount}");
				CIHLDELBCJO.CIHOBLAFLGL();
			}
			if (NIEHANNOGHF)
			{
				LoggerHelper.Info($"[Tutorial] 重连后等待取消IsAwaitForTargetUIOpen, 玩家可再次点击!    Frame: {Time.frameCount}");
				EMFNLJPPGHH.CIHOBLAFLGL();
			}
			if (!MLLNNPOCEDM.activeSelf)
			{
				FCHGPGONDMM(KGLHBNLBMMA: true);
			}
		}
	}

	private void JMCDKEMHECG<T>(PointerEventData IKDKPBFGCLO, ExecuteEvents.EventFunction<T> MHKIACKALAG, bool HCBHMIDNMDG = false) where T : IEventSystemHandler
	{
		if (DHJNDBBAECF.DEEIBJADCBF == null)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC("在没有找到目标节点的情况下, 尝试通过触发点击!    targetManager.TargetGo is null");
		}
		else
		{
			if (!DHJNDBBAECF.DEEIBJADCBF.activeInHierarchy)
			{
				return;
			}
			List<RaycastResult> list = ListPool<RaycastResult>.Get();
			EventSystem.current.RaycastAll(IKDKPBFGCLO, list);
			foreach (RaycastResult item in list)
			{
				if (!HCBHMIDNMDG)
				{
					GameObject gameObject = item.gameObject;
					if (gameObject != DHJNDBBAECF.DEEIBJADCBF)
					{
						continue;
					}
					if (!gameObject.activeInHierarchy)
					{
						LoggerHelper.Error($"[Tutorial - {IADFPNDOMEK}] Btn目标组件不可见!  activeInHierarchy    {ENGMGLPAKGK.LFABLBHJIIM(gameObject.gameObject)} ");
						return;
					}
				}
				CPGONPBLLII = true;
				if (DHJNDBBAECF.DEEIBJADCBF.transform != null && DHJNDBBAECF.DEEIBJADCBF.transform.parent != null)
				{
					ExecuteEvents.Execute(DHJNDBBAECF.DEEIBJADCBF.transform.parent.gameObject, IKDKPBFGCLO, MHKIACKALAG);
				}
				else
				{
					ExecuteEvents.Execute(DHJNDBBAECF.DEEIBJADCBF, IKDKPBFGCLO, MHKIACKALAG);
				}
				CPGONPBLLII = false;
				break;
			}
			list.Clear();
			ListPool<RaycastResult>.Release(list);
		}
	}

	private void FIAILBNLPDJ(bool IGFDKGHPMNP = false)
	{
		if (KFKMAFFBONI)
		{
			return;
		}
		JHJAADNOPOK.LOIAIOPNAIB();
		if (PEALIMKGOEH == null)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC("尝试关闭 systemGuideCmdData is null的页???");
			HMOFOGPNMMH();
			FCHGPGONDMM(KGLHBNLBMMA: false);
			return;
		}
		if (PEALIMKGOEH.MAFCOOCCNNC)
		{
			if (PEALIMKGOEH.MEMPOFNAOKJ != 0 && !Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(PEALIMKGOEH.MEMPOFNAOKJ))
			{
				LoggerHelper.Info($"[Tutorial] 有完成页但是成就没有完成!    {PEALIMKGOEH}");
			}
			Singleton<BPEPFPEMNPD>.Instance.MNGDGJKNOMC(DONIJOKCEHD, IADFPNDOMEK);
			Singleton<BPEPFPEMNPD>.Instance.BPHNMCHFPIF(PEALIMKGOEH.KBOHHHCGPCA, IADFPNDOMEK);
		}
		bool oEGCNIKIGCE = !PEALIMKGOEH.DGFNHEKFACP && PEALIMKGOEH.OOKEJGOGFFC != NBMNIIABCEE.ClickUiHighlight;
		uint pKLHLHFFCLD = 1u;
		if (LIMJDFENFNB == 0)
		{
			pKLHLHFFCLD = 0u;
		}
		else if (LIMJDFENFNB == DEOMKOCICPL.Count - 1)
		{
			pKLHLHFFCLD = 2u;
		}
		IHLIFMDAJCD.PKBKGFGNFBL(PEALIMKGOEH, IGFDKGHPMNP, oEGCNIKIGCE, pKLHLHFFCLD);
		KHKBNDHAHPG.NGKDJOAJPGD = IHLIFMDAJCD;
		Singleton<MessageSystemEx>.Instance.SendMessage(KHKBNDHAHPG);
		Singleton<MessageSystemEx>.Instance.SendMessage(300007u, PEALIMKGOEH.JIHMJKMMILL);
		JGLGHCNBABA();
		KFKMAFFBONI = true;
	}

	[CompilerGenerated]
	private void OOCBDJOPLPE(Action ACCGGGPIHAM, bool FMDHHEJLPML)
	{
		HINJJMHJPNJ();
	}

	private void KGPGHBLGCHM()
	{
		if (PEALIMKGOEH.ABJNGLFKMGK == null || PEALIMKGOEH.ABJNGLFKMGK.Count == 0)
		{
			return;
		}
		if (!Singleton<BPEPFPEMNPD>.Instance.PDFNJAHLJND(IADFPNDOMEK, PEALIMKGOEH.JIHMJKMMILL))
		{
			PFONOJJAPMJ = true;
			JGDIBEAGKPF = true;
			Singleton<BPEPFPEMNPD>.Instance.GIDJHHNGOFP(PEALIMKGOEH.JIHMJKMMILL, IADFPNDOMEK, (int FBALCCPOKGO) =>
			{
				JGDIBEAGKPF = false;
				if (FBALCCPOKGO != -1000001)
				{
					LoggerHelper.Info($"[Tutorial] 领取道具失败!    {PEALIMKGOEH}");
				}
				else
				{
					PFONOJJAPMJ = false;
					LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 收到道具 {PEALIMKGOEH?.ABJNGLFKMGK}    Frame: {Time.frameCount}");
					NBMEAGKABKL();
					Singleton<KOOODOBOGBA>.Instance.CMEKMJCLAOD();
				}
			});
		}
		else
		{
			LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 道具已领取过 {PEALIMKGOEH.ABJNGLFKMGK}    Frame: {Time.frameCount}");
		}
	}

	private void MBFFCJKFKJA()
	{
		if ((bool)BHMOGHKHCEI)
		{
			BHMOGHKHCEI.MLCBIPNBJLE(new Vector2(0f, 0f), Vector3.zero, FEIIHLLIMLL);
		}
	}

	private async void EDAAMHDBBHO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!Singleton<POIKMNKBCAF>.Instance.LMJOHLCNKHD || PEALIMKGOEH == null || PEALIMKGOEH.DELEFPEPFFN == null || PEALIMKGOEH.DELEFPEPFFN.Count == 0)
		{
			return;
		}
		ALDGCMEKPEA data = (ALDGCMEKPEA)DKMPBDOFJNA.PGLIFEADPLM;
		if (DHJNDBBAECF.KBANMGKGBIL.OJPOIHFEIFG == null || DHJNDBBAECF.KBANMGKGBIL.JGHOMMNALCB < 0 || data.JGHOMMNALCB != DHJNDBBAECF.KBANMGKGBIL.JGHOMMNALCB)
		{
			return;
		}
		ClickResponseComponent componentInChildren = data.AMGEEMKONGM.GetComponentInChildren<ClickResponseComponent>();
		if (componentInChildren == null)
		{
			return;
		}
		DHJNDBBAECF.NNAGOKJGBGC(componentInChildren.gameObject);
		await UniTask.Yield(PlayerLoopTiming.LastUpdate);
		EEKOEMKFJIP();
		NBMNIIABCEE nBMNIIABCEE = PEALIMKGOEH.OOKEJGOGFFC;
		if (nBMNIIABCEE == NBMNIIABCEE.ClickUiHighlight)
		{
			if (!POIKMNKBCAF.BJFDOJOFELG.GHAAGJAKKKI(DHJNDBBAECF.DEEIBJADCBF))
			{
				LPIJNBGEPOF();
				return;
			}
			LPIJNBGEPOF();
		}
		LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 虚拟列表选中 ItemId: {data.HFECNFHCGGM}   索引: {data.JGHOMMNALCB}    Frame: {Time.frameCount}");
	}

	private void MDNLBHHLPLH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (POIKMNKBCAF.BJFDOJOFELG.LMJOHLCNKHD && CPGONPBLLII)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC("引导中点击未解锁系统页签！！！");
		}
	}

	public ECKABBNBPNG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		FDGMEDJLBBA = true;
	}

	protected override void FAGHHFMMNLH()
	{
		PKBKGFGNFBL((uint)MMCIMBBDCPD.CEGOMBCLFEM);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301056u, EDAAMHDBBHO);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301061u, PLHNPGOAGCI);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301067u, JLNILHCODEM);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301059u, LIFLABKHNNH);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301098u, CPACDKMPJPI);
	}

	private void HINJJMHJPNJ()
	{
		FCHGPGONDMM(KGLHBNLBMMA: true);
		LoggerHelper.Info($"Tutorial - {IADFPNDOMEK}] Avg结束, 自动触发下一页! 当前页:{PEALIMKGOEH}");
		LPIJNBGEPOF();
	}

	protected override bool EHILOGHDJLP()
	{
		if (PEALIMKGOEH != null && (!string.IsNullOrEmpty(PEALIMKGOEH.FJFJHNBDGDA) || !string.IsNullOrEmpty(PEALIMKGOEH.FOBAMNDJMAL)))
		{
			LoggerHelper.Info($"[Tutorial] 存在对话框, 不可以触发ESC!    Frame: {Time.frameCount}");
			return false;
		}
		if (DHJNDBBAECF.DEEIBJADCBF != null)
		{
			LoggerHelper.Info($"[Tutorial] 存在点击按钮, 不可以触发ESC!    Frame: {Time.frameCount}");
			return false;
		}
		if (!CPAEECNNONN)
		{
			LoggerHelper.Info($"[Tutorial] 引导异步处理流程中, 不可以触发ESC!    Frame: {Time.frameCount}");
			return false;
		}
		if (POIKMNKBCAF.BJFDOJOFELG.LCOMBHINNGE)
		{
			LoggerHelper.Info($"[Tutorial] 容错或跳过引导中, 不可以触发ESC!    Frame: {Time.frameCount}");
			return false;
		}
		return true;
	}

	private void AAGAABHDFMB()
	{
		if (PFONOJJAPMJ)
		{
			LoggerHelper.Info($"Tutorial - {IADFPNDOMEK}] 下一页播放取消, 等待从服务器收到道具!    {PEALIMKGOEH}");
			return;
		}
		FIAILBNLPDJ();
		AOJPJBLKCPJ(LIMJDFENFNB + 1);
	}

	private bool FKLPJMAJMGH()
	{
		if (CIHLDELBCJO != null)
		{
			LoggerHelper.Info($"[Tutorial] 点击屏蔽, 当前正在等待TargetClickActionEvent!    Frame: {Time.frameCount}");
			return false;
		}
		if (NIEHANNOGHF)
		{
			LoggerHelper.Info($"[Tutorial] 点击屏蔽, 当前正在等待IsAwaitForTargetUIOpen!    Frame: {Time.frameCount}");
			return false;
		}
		KLDDCOLKPDO kLDDCOLKPDO = IDIMKDECMJB.GMBACJEEACH(PEALIMKGOEH.JKAHAIIIGFM);
		if (kLDDCOLKPDO == null)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC($"存在未定义的枚举类型!    {PEALIMKGOEH}");
			return false;
		}
		return kLDDCOLKPDO.LCNHONFJENJ(PEALIMKGOEH);
	}

	protected override void HNHGEIBBBEJ(PointerEventData IKDKPBFGCLO)
	{
		try
		{
			if (!POIKMNKBCAF.BJFDOJOFELG.HCOFMDLCOBC.BNJFFKPALHN)
			{
				POIKMNKBCAF.BCPIIMECPEP.AIGDFCCINAJ();
			}
			if (MIALDPGNMMJ(IKDKPBFGCLO))
			{
				NBMNIIABCEE nBMNIIABCEE = PEALIMKGOEH.OOKEJGOGFFC;
				if (nBMNIIABCEE == NBMNIIABCEE.ClickDrag)
				{
					JMCDKEMHECG(IKDKPBFGCLO, ExecuteEvents.endDragHandler, HCBHMIDNMDG: true);
				}
			}
		}
		catch (Exception arg)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC($"{arg}     {PEALIMKGOEH}");
		}
	}

	[AsyncStateMachine(typeof(PJHAFMIPJAI))]
	private UniTaskVoid AOJPJBLKCPJ(int NPIKBOHEJED)
	{
		PJHAFMIPJAI stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine.pageIndex = NPIKBOHEJED;
		stateMachine._003C_003Et__builder = AsyncUniTaskVoidMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void HNLPNIFPNNG()
	{
		FIAILBNLPDJ();
		Singleton<POIKMNKBCAF>.Instance.IJDMNONJGDJ();
	}

	private void LKPANPKJGKA()
	{
		BCEGNCFCIMK CS_0024_003C_003E8__locals2 = new BCEGNCFCIMK();
		DBMJBPFBJPE();
		LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}][ClickAction] 等待的目标事件{PEALIMKGOEH.JKAHAIIIGFM}已经完成");
		CS_0024_003C_003E8__locals2.nextPage = DKDMNIAGGMG();
		FHPEEMBKMJD.LBAADCKBIHM(IMMHKJJAPAE, (int uiType) => FFDJIEBKKFN.FBAACGLAFNB(CS_0024_003C_003E8__locals2.nextPage, uiType));
	}

	private void DBMJBPFBJPE()
	{
		if (POALKJEIIDD)
		{
			POALKJEIIDD = false;
			BDNEKNNIMOB.blocksRaycasts = true;
			OKCGLIODNDM.enabled = NGJJHKIJHML != null && NGJJHKIJHML.gameObject.activeSelf;
			if (POIKMNKBCAF.BJFDOJOFELG.LMJOHLCNKHD)
			{
				Singleton<KOOODOBOGBA>.Instance.HGPODHCFINM(KOOODOBOGBA.OFPKOLFGBEM.Tutorial, NMBFAHLNFFF: true);
			}
			LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}][ClickAction] restore click mask for await {PEALIMKGOEH?.JKAHAIIIGFM}    Frame: {Time.frameCount}");
		}
	}

	private void EEKOEMKFJIP()
	{
		if (DHJNDBBAECF.DEEIBJADCBF == null)
		{
			return;
		}
		switch (PEALIMKGOEH.OOKEJGOGFFC)
		{
		case NBMNIIABCEE.ClickUi:
		case NBMNIIABCEE.ClickUiArea:
		case NBMNIIABCEE.ClickDrag:
			if (PEALIMKGOEH != null && !PEALIMKGOEH.DDIJHOMJGFG)
			{
				GameObject gameObject3 = JHJAADNOPOK.OJKNEBNAKBP(DHJNDBBAECF.DEEIBJADCBF);
				if (gameObject3 == DHJNDBBAECF.DEEIBJADCBF)
				{
					MKLGCPMBMJM(PEALIMKGOEH.PBKAEAIGMIM, DHJNDBBAECF.DEEIBJADCBF, PEALIMKGOEH.IEGMBBIOBEE);
				}
				else
				{
					DHJNDBBAECF.NNAGOKJGBGC(gameObject3);
					MKLGCPMBMJM(PEALIMKGOEH.PBKAEAIGMIM, DHJNDBBAECF.DEEIBJADCBF, DHJNDBBAECF.DEEIBJADCBF.transform, PEALIMKGOEH.IEGMBBIOBEE);
				}
				JHJAADNOPOK.JNCNKBEBLFJ(LHCIAPDMPDP);
			}
			break;
		case NBMNIIABCEE.ClickHighlight:
			DHJNDBBAECF.NNAGOKJGBGC(JHJAADNOPOK.OJKNEBNAKBP(DHJNDBBAECF.DEEIBJADCBF));
			LALBGBMDOGJ(DHJNDBBAECF.DEEIBJADCBF.GetComponent<RectTransform>());
			JHJAADNOPOK.JNCNKBEBLFJ(LHCIAPDMPDP);
			break;
		case NBMNIIABCEE.ClickUiHighlight:
		{
			GameObject gameObject = DHJNDBBAECF.DEEIBJADCBF;
			DHJNDBBAECF.NNAGOKJGBGC(JHJAADNOPOK.OJKNEBNAKBP(DHJNDBBAECF.DEEIBJADCBF));
			if (POIKMNKBCAF.BJFDOJOFELG.GHAAGJAKKKI(DHJNDBBAECF.DEEIBJADCBF) && PEALIMKGOEH != null && !PEALIMKGOEH.DDIJHOMJGFG)
			{
				GameObject gameObject2 = ((!(gameObject == DHJNDBBAECF.DEEIBJADCBF)) ? MKLGCPMBMJM(PEALIMKGOEH.PBKAEAIGMIM, DHJNDBBAECF.DEEIBJADCBF, DHJNDBBAECF.DEEIBJADCBF.transform, PEALIMKGOEH.IEGMBBIOBEE, HKAPDAGGPIH: false) : MKLGCPMBMJM(PEALIMKGOEH.PBKAEAIGMIM, DHJNDBBAECF.DEEIBJADCBF, PEALIMKGOEH.IEGMBBIOBEE, HKAPDAGGPIH: false));
				if (!gameObject2)
				{
					LoggerHelper.Error($"[Tutorial] 弱引导必须要有正确的引导特效!  {PEALIMKGOEH}");
					break;
				}
				LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 弱引导开启 {PEALIMKGOEH}");
				gameObject2.AddComponent<WeakTutorialEffect>().MLCBIPNBJLE(DHJNDBBAECF.DEEIBJADCBF);
			}
			break;
		}
		}
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		BHMOGHKHCEI = MLLNNPOCEDM.GetComponentInChildren<SystemGuideHighlightUI>(includeInactive: true);
		LuaBindingNew component = MLLNNPOCEDM.GetComponent<LuaBindingNew>();
		EAIBPEIAFOL = component.JOKJKBCBJAG("m_PanelText") as Text;
		ALMMPFIOPIG = component.JOKJKBCBJAG("m_TextName") as Text;
		HADNKOFILIA = component.JOKJKBCBJAG("m_SkipButton") as GFButton;
		JIBNDNKLMPI = component.JOKJKBCBJAG("m_ImageAvatar") as Image;
		NGJJHKIJHML = component.JOKJKBCBJAG("mTrans_Root") as RectTransform;
		AKELKEOAJHF = component.JOKJKBCBJAG("m_TransAvatar") as RectTransform;
		GDIOPFEDDKM = component.JOKJKBCBJAG("GrpName") as RectTransform;
		NOHGJFLFEEJ = component.JOKJKBCBJAG("mTrans_NextPageHint") as RectTransform;
		OHOICLOHIOE = component.JOKJKBCBJAG("mTransPSTips") as RectTransform;
		GKCFKDLPJCN = component.JOKJKBCBJAG("mTransPSTipsHint") as RectTransform;
		if (NOHGJFLFEEJ != null)
		{
			CGCHHGFFLJO = NOHGJFLFEEJ.GetComponent<GFPSHintContainer>();
		}
		HADNKOFILIA.onClick.AddListener(CNKDGGHJBID);
		component.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, NOHGJFLFEEJ, DDPBIGBDOHN);
		BDNEKNNIMOB = MLLNNPOCEDM.GGIKAPJFCNL<CanvasGroup>();
		OKCGLIODNDM = MLLNNPOCEDM.GGIKAPJFCNL<GFGamepadGuideMask>();
		OEGILHIJKMA(KGLHBNLBMMA: false);
		OHOICLOHIOE.EJIOKCJNFOL(JMIBAFKJDJF: false);
	}

	private void OJLINGHEBKI()
	{
		if (string.IsNullOrEmpty(PEALIMKGOEH.FJFJHNBDGDA) && string.IsNullOrEmpty(PEALIMKGOEH.FOBAMNDJMAL))
		{
			OEGILHIJKMA(KGLHBNLBMMA: false);
			return;
		}
		HADNKOFILIA.gameObject.EJIOKCJNFOL(PEALIMKGOEH.DGFNHEKFACP);
		ALMMPFIOPIG.text = PEALIMKGOEH.MOLMKCBPIAH;
		EAIBPEIAFOL.text = PEALIMKGOEH.ODABMLGKIBL;
		switch (Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH())
		{
		case CKAPHICAFCE.Male:
			JIBNDNKLMPI.sprite = APCFNMEIDEM.AFDBCCAENOM(PEALIMKGOEH.FJFJHNBDGDA);
			break;
		case CKAPHICAFCE.Female:
			JIBNDNKLMPI.sprite = APCFNMEIDEM.AFDBCCAENOM(PEALIMKGOEH.FOBAMNDJMAL);
			break;
		}
		if (PEALIMKGOEH.OOKEJGOGFFC != NBMNIIABCEE.ClickUiArea || !PEALIMKGOEH.DDIJHOMJGFG)
		{
			LJPPFIFCJCK(NGJJHKIJHML, PEALIMKGOEH.HOBPOADFJMG, PEALIMKGOEH.LMJOECIGCGG, AKELKEOAJHF, GDIOPFEDDKM);
		}
		OEGILHIJKMA(KGLHBNLBMMA: true);
	}

	private void LHCIAPDMPDP(Button IGFOELMFLOP)
	{
		if (!PEALIMKGOEH.HIPAIGGNBMC)
		{
			if (FKLPJMAJMGH())
			{
				KEHGCHPHNLM();
				CPGONPBLLII = true;
				IGFOELMFLOP.onClick?.Invoke();
				NDLPBGGFIIO.BGPEAPFFLBI(IGFOELMFLOP.transform, BBIDFCCAKMM: false);
				CPGONPBLLII = false;
				JHNKHFOLNGA();
			}
		}
		else
		{
			JHNKHFOLNGA();
		}
	}

	public override void POCADIOFKLJ()
	{
		HEIOIBOCHLK();
	}

	public bool NBJCANJMBPJ()
	{
		return FHPEEMBKMJD.HPBCAOOBENG();
	}

	private void KEHGCHPHNLM()
	{
		KLDDCOLKPDO kLDDCOLKPDO = IDIMKDECMJB.GMBACJEEACH(PEALIMKGOEH.JKAHAIIIGFM);
		if (kLDDCOLKPDO == null)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC($"存在未定义的枚举类型!    {PEALIMKGOEH}");
			return;
		}
		CIHLDELBCJO = kLDDCOLKPDO;
		FHPEEMBKMJD.DPKIFEBIKEK();
		LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}][ClickAction] 隐藏引导界面, 等待目标事件{PEALIMKGOEH.JKAHAIIIGFM}   当前点击不会自动触发下一页.    {PEALIMKGOEH}");
		CIHLDELBCJO.DPKIFEBIKEK(PEALIMKGOEH, LKPANPKJGKA);
		if (CIHLDELBCJO.HHDHKACBPJN)
		{
			FCHGPGONDMM(KGLHBNLBMMA: false);
		}
	}

	private void GLPNOHEJACP()
	{
		FCHGPGONDMM(KGLHBNLBMMA: true);
		LoggerHelper.Info($"Tutorial - {IADFPNDOMEK}] PPT结束, 自动触发下一页! 当前页:{PEALIMKGOEH}");
		LPIJNBGEPOF();
	}

	private void DDPBIGBDOHN()
	{
		if (!PEALIMKGOEH.HIPAIGGNBMC)
		{
			KEHGCHPHNLM();
			JHNKHFOLNGA();
		}
		else
		{
			JHNKHFOLNGA();
		}
	}

	private void JPOMFHHCEIN(PointerEventData IKDKPBFGCLO)
	{
		if (DHJNDBBAECF.DEEIBJADCBF == null)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC("targetManager.TargetGo is null!   handleClickUIArea");
			return;
		}
		RectTransform component = DHJNDBBAECF.DEEIBJADCBF.GetComponent<RectTransform>();
		Vector2 screenPoint = IKDKPBFGCLO.position + IKDKPBFGCLO.delta;
		if (!RectTransformUtility.RectangleContainsScreenPoint(component, screenPoint, KADEMHEBALC.MGMHNNGBGMA))
		{
			return;
		}
		if (!PEALIMKGOEH.HIPAIGGNBMC)
		{
			Button componentInParent = DHJNDBBAECF.DEEIBJADCBF.GetComponentInParent<Button>();
			if ((bool)componentInParent)
			{
				if (!componentInParent.enabled)
				{
					Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC("Btn组件Enable未激活!");
				}
				else if (!componentInParent.gameObject.activeInHierarchy)
				{
					LoggerHelper.Error($"[Tutorial - {IADFPNDOMEK}] Btn目标组件不可见!  activeInHierarchy    {ENGMGLPAKGK.LFABLBHJIIM(componentInParent.gameObject)} ");
				}
				else if (FKLPJMAJMGH())
				{
					KEHGCHPHNLM();
					CPGONPBLLII = true;
					ExecuteEvents.Execute(componentInParent.gameObject, IKDKPBFGCLO, ExecuteEvents.pointerClickHandler);
					ExecuteEvents.Execute(componentInParent.gameObject, IKDKPBFGCLO, ExecuteEvents.pointerDownHandler);
					ExecuteEvents.Execute(componentInParent.gameObject, IKDKPBFGCLO, ExecuteEvents.pointerUpHandler);
					CPGONPBLLII = false;
					JHNKHFOLNGA();
				}
			}
		}
		else
		{
			JHNKHFOLNGA();
		}
	}

	public bool DJCBHHIBEJO()
	{
		return POIKMNKBCAF.BJFDOJOFELG.GHAAGJAKKKI(DHJNDBBAECF.DEEIBJADCBF);
	}

	protected override IList<uint> KNBMICMFPHH(uint DONIJOKCEHD)
	{
		KCNOJELENCL dataById = LKPKEOCIFAI.HHLGOKBEMOE.GetDataById(DONIJOKCEHD);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			LoggerHelper.Error($"[Tutorial - {IADFPNDOMEK}] GroupId:{DONIJOKCEHD} 没有对应的PageId!");
			return null;
		}
		return dataById.BJHIGAPDGBP;
	}

	private void OHFNIBHKDAG()
	{
		FCHGPGONDMM(KGLHBNLBMMA: true);
		LoggerHelper.Info($"Tutorial - {IADFPNDOMEK}] Jump跳转未发生(被拦截), 自动触发下一页! 当前页:{PEALIMKGOEH}");
		LPIJNBGEPOF();
	}

	protected override void HOIFFIIGKMB(PointerEventData IKDKPBFGCLO)
	{
		try
		{
			if (MIALDPGNMMJ(IKDKPBFGCLO))
			{
				NBMNIIABCEE nBMNIIABCEE = PEALIMKGOEH.OOKEJGOGFFC;
				if (nBMNIIABCEE == NBMNIIABCEE.ClickDrag)
				{
					JMCDKEMHECG(IKDKPBFGCLO, ExecuteEvents.dragHandler, HCBHMIDNMDG: true);
				}
			}
		}
		catch (Exception arg)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC($"{arg}     {PEALIMKGOEH}");
		}
	}

	private void PDPFKJJNJMM(PointerEventData IKDKPBFGCLO)
	{
		if (PEALIMKGOEH == null)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC("尝试关闭 systemGuideCmdData is null的页???");
			HMOFOGPNMMH();
			FCHGPGONDMM(KGLHBNLBMMA: false);
		}
		else if (!PEALIMKGOEH.HIPAIGGNBMC)
		{
			GameObject gameObject = Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.gameObject;
			RectTransform component = gameObject.transform.GetComponent<RectTransform>();
			Vector2 screenPoint = IKDKPBFGCLO.position + IKDKPBFGCLO.delta;
			if (RectTransformUtility.RectangleContainsScreenPoint(component, screenPoint, KADEMHEBALC.MGMHNNGBGMA) && FKLPJMAJMGH())
			{
				KEHGCHPHNLM();
				CPGONPBLLII = true;
				ExecuteEvents.Execute(gameObject, IKDKPBFGCLO, ExecuteEvents.pointerClickHandler);
				ExecuteEvents.Execute(gameObject, IKDKPBFGCLO, ExecuteEvents.pointerDownHandler);
				ExecuteEvents.Execute(gameObject, IKDKPBFGCLO, ExecuteEvents.pointerUpHandler);
				CPGONPBLLII = false;
				JHNKHFOLNGA();
			}
		}
		else
		{
			JHNKHFOLNGA();
		}
	}

	private void CNKDGGHJBID()
	{
		if (POIKMNKBCAF.BJFDOJOFELG.LCOMBHINNGE)
		{
			LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 不可点击跳过，正在跳过或容错中!    {PEALIMKGOEH}");
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(113049));
		}
		else
		{
			FIAILBNLPDJ(IGFDKGHPMNP: true);
			Singleton<POIKMNKBCAF>.Instance.KIGBFEGFPLL();
		}
	}

	private void FIAOILNJIEM()
	{
		if (!string.IsNullOrEmpty(PEALIMKGOEH.AEMIODFJKKJ))
		{
			if (GLDLAPMOOHD == null)
			{
				EMKPGLBFOED.CKINMDOCLOA("goTargetModel is null");
			}
			else
			{
				PLPKAPBMKBK(1u, GLDLAPMOOHD, 2.5f, new Vector2(-60f, 30f));
			}
		}
	}

	private void PLHNPGOAGCI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		try
		{
			if (POIKMNKBCAF.BJFDOJOFELG.LMJOHLCNKHD && PEALIMKGOEH != null && PEALIMKGOEH.OOKEJGOGFFC == NBMNIIABCEE.ClickModel && MLLNNPOCEDM.activeSelf)
			{
				LoggerHelper.Info($"[Tutorial] onClickPuppy Suc    Frame: {Time.frameCount}");
				if (FKLPJMAJMGH())
				{
					KEHGCHPHNLM();
					Singleton<MessageSystemEx>.Instance.SendMessage(1390u, null);
					JHNKHFOLNGA();
				}
			}
		}
		catch (Exception arg)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC($"点击触发报错: {arg}     {PEALIMKGOEH}");
		}
	}

	private NKLPIPAEHCL DKDMNIAGGMG()
	{
		if (DEOMKOCICPL == null || LIMJDFENFNB >= DEOMKOCICPL.Count - 1)
		{
			return null;
		}
		return new NKLPIPAEHCL(LKPKEOCIFAI.HGLGBJNGGHP.GetDataById(DEOMKOCICPL.get_Item(LIMJDFENFNB + 1)));
	}

	public void PKBKGFGNFBL(uint DONIJOKCEHD)
	{
		this.DONIJOKCEHD = DONIJOKCEHD;
		LIMJDFENFNB = -1;
		PEALIMKGOEH = null;
	}

	private bool MIALDPGNMMJ(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.button == PointerEventData.InputButton.Middle || IKDKPBFGCLO.button == PointerEventData.InputButton.Right)
		{
			return false;
		}
		if (POIKMNKBCAF.BJFDOJOFELG.LCOMBHINNGE)
		{
			LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 不可点击状态，正在跳过或容错中!    {PEALIMKGOEH}");
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(113049));
			return false;
		}
		if (PEALIMKGOEH == null)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC("尝试关闭 systemGuideCmdData is null的页???");
			HMOFOGPNMMH();
			FCHGPGONDMM(KGLHBNLBMMA: false);
			return false;
		}
		if (PFONOJJAPMJ)
		{
			LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 等待道具领取完后才能下一步!    {PEALIMKGOEH}");
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(113049));
			if (JGDIBEAGKPF)
			{
				LoggerHelper.Info($"[Tutorial] 等待服务器返回道具领取结果!    {PEALIMKGOEH}");
			}
			else
			{
				LoggerHelper.Info($"[Tutorial] 尝试再次领取道具!    {PEALIMKGOEH}");
				KGPGHBLGCHM();
			}
			return false;
		}
		if (!CPAEECNNONN)
		{
			LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 全屏点击 需要等待显示时长{PEALIMKGOEH.MHNLELMDLHI}s后才能触发点击!    Frame: {Time.frameCount}");
			return false;
		}
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN() ?? Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		if (mCCHHLJGDBF != null && !mCCHHLJGDBF.PDOHBMDKNGL)
		{
			LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 当前界面处于不可点击状态!    {PEALIMKGOEH}");
			return false;
		}
		return true;
	}

	private void DHDAHHJCONM()
	{
		FCHGPGONDMM(KGLHBNLBMMA: true);
		LoggerHelper.Info($"Tutorial - {IADFPNDOMEK}] Jump目标UI已打开, 自动触发下一页! 当前页:{PEALIMKGOEH}");
		LPIJNBGEPOF();
	}

	[CompilerGenerated]
	private void FLMHGLOIFIO(int FBALCCPOKGO)
	{
		JGDIBEAGKPF = false;
		if (FBALCCPOKGO != -1000001)
		{
			LoggerHelper.Info($"[Tutorial] 领取道具失败!    {PEALIMKGOEH}");
			return;
		}
		PFONOJJAPMJ = false;
		LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] 收到道具 {PEALIMKGOEH?.ABJNGLFKMGK}    Frame: {Time.frameCount}");
		NBMEAGKABKL();
		Singleton<KOOODOBOGBA>.Instance.CMEKMJCLAOD();
	}

	private void CPACDKMPJPI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LoggerHelper.Info("[Tutorial] 外部触发引导播放下一页!");
		LPIJNBGEPOF();
	}

	protected override void HEIOIBOCHLK()
	{
		FCHGPGONDMM(KGLHBNLBMMA: false);
		if (Singleton<POIKMNKBCAF>.Instance.LMJOHLCNKHD && DONIJOKCEHD != 0)
		{
			DEOMKOCICPL = KNBMICMFPHH(DONIJOKCEHD);
			if (DEOMKOCICPL != null && DEOMKOCICPL.Count != 0)
			{
				AOJPJBLKCPJ((LIMJDFENFNB > 0) ? LIMJDFENFNB : 0);
			}
		}
	}

	private void JHNKHFOLNGA()
	{
		PGEKOMFHJCF = true;
		POIKMNKBCAF.BCPIIMECPEP.AGPKIANAALG();
		POIKMNKBCAF.BCPIIMECPEP.KABDKCMGNEC();
		if (CIHLDELBCJO != null && CIHLDELBCJO.JGPFGEPBHFO)
		{
			MAMLIPGIDLP();
		}
		CIHLDELBCJO?.HDMKMLKGCML();
	}

	private void BJDLLJKAKNP(PointerEventData IKDKPBFGCLO)
	{
		if (DHJNDBBAECF.DEEIBJADCBF == null)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC("在没有找到目标节点的情况下, 尝试通过触发点击!    targetManager.TargetGo is null");
		}
		else
		{
			if (!DHJNDBBAECF.DEEIBJADCBF.activeInHierarchy)
			{
				return;
			}
			List<RaycastResult> list = ListPool<RaycastResult>.Get();
			EventSystem.current.RaycastAll(IKDKPBFGCLO, list);
			GameObject gameObject = IKDKPBFGCLO.pointerCurrentRaycast.gameObject;
			foreach (RaycastResult item in list)
			{
				GameObject gameObject2 = item.gameObject;
				if (!(gameObject2 != DHJNDBBAECF.DEEIBJADCBF) && !(gameObject == gameObject2))
				{
					Button component = gameObject2.GetComponent<Button>();
					if (component == null)
					{
						component = gameObject2.transform.parent.GetComponent<Button>();
					}
					if (component == null && gameObject2.name.ToLower().Equals("cast"))
					{
						component = gameObject2.transform.parent.parent.GetComponent<Button>();
					}
					if (component == null && gameObject2.name.ToLower().Equals("cast"))
					{
						LoggerHelper.Error($"[Tutorial - {IADFPNDOMEK}] Cast控件没有找到对应的Button");
						break;
					}
					if (!component)
					{
						break;
					}
					if (!PEALIMKGOEH.HIPAIGGNBMC)
					{
						if (!component.enabled)
						{
							LoggerHelper.Error($"[Tutorial - {IADFPNDOMEK}] Btn组件Enable未激活! {ENGMGLPAKGK.LFABLBHJIIM(component.gameObject)} ");
						}
						else if (!component.gameObject.activeInHierarchy)
						{
							LoggerHelper.Error($"[Tutorial - {IADFPNDOMEK}] Btn目标组件不可见!  activeInHierarchy    {ENGMGLPAKGK.LFABLBHJIIM(component.gameObject)} ");
						}
						else if (FKLPJMAJMGH())
						{
							KEHGCHPHNLM();
							CPGONPBLLII = true;
							ExecuteEvents.Execute(component.gameObject, IKDKPBFGCLO, ExecuteEvents.pointerClickHandler);
							ExecuteEvents.Execute(component.gameObject, IKDKPBFGCLO, ExecuteEvents.pointerDownHandler);
							ExecuteEvents.Execute(component.gameObject, IKDKPBFGCLO, ExecuteEvents.pointerUpHandler);
							CPGONPBLLII = false;
							JHNKHFOLNGA();
							break;
						}
						return;
					}
					JHNKHFOLNGA();
					break;
				}
			}
			list.Clear();
			ListPool<RaycastResult>.Release(list);
		}
	}

	private void OEGILHIJKMA(bool KGLHBNLBMMA)
	{
		if ((bool)NGJJHKIJHML)
		{
			NGJJHKIJHML.gameObject.SetActive(KGLHBNLBMMA);
		}
		GFGamepadGuideMask gFGamepadGuideMask = MLLNNPOCEDM.GGIKAPJFCNL<GFGamepadGuideMask>();
		gFGamepadGuideMask.CustomGamepadMask = true;
		gFGamepadGuideMask.GroupMask = KOOODOBOGBA.OFPKOLFGBEM.Default;
		gFGamepadGuideMask.enabled = KGLHBNLBMMA;
		JHJAADNOPOK.JEJJNDHLGHB(KGLHBNLBMMA);
	}

	private void LIFLABKHNNH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DHJNDBBAECF.KBANMGKGBIL.OJPOIHFEIFG == null)
		{
			LoggerHelper.Info($"[Tutorial - {IADFPNDOMEK}] Avg结束, 开始GoTarget可见性测试    Frame: {Time.frameCount}");
			POIKMNKBCAF.BCPIIMECPEP.MEJOIDPEHDG(DHJNDBBAECF.DEEIBJADCBF);
		}
	}
}
