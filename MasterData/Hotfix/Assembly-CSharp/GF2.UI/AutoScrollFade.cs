using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GF2.UI;

public sealed class AutoScrollFade : MonoBehaviour, JAPAIAIOMDE
{
	private enum GEJJPJCPKJN
	{
		AlphaAndFadeIn,
		AlphaOnly,
		FadeInOnly,
		AnimationOnly
	}

	private class FOKBFMMHIFN
	{
		[CompilerGenerated]
		private GameObject GCIBALJECAF__BackingField;

		[CompilerGenerated]
		private Animator MGHIKCCHLGE__BackingField;

		[CompilerGenerated]
		private CanvasGroup LIHOOBKCFLO__BackingField;

		[CompilerGenerated]
		private Animation IKFMEMOCHIO__BackingField;

		public GameObject GIHKAGKCKEL
		{
			[CompilerGenerated]
			get
			{
				return GCIBALJECAF__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				GCIBALJECAF__BackingField = value;
			}
		}

		public Animator HOBEMOAPPDO
		{
			[CompilerGenerated]
			get
			{
				return MGHIKCCHLGE__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				MGHIKCCHLGE__BackingField = value;
			}
		}

		public CanvasGroup ADBIBNOJKBJ
		{
			[CompilerGenerated]
			get
			{
				return LIHOOBKCFLO__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				LIHOOBKCFLO__BackingField = value;
			}
		}

		public Animation MBCCGBJCCKM
		{
			[CompilerGenerated]
			get
			{
				return IKFMEMOCHIO__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				IKFMEMOCHIO__BackingField = value;
			}
		}

		public FOKBFMMHIFN(GameObject AGFOOEIJDHF, Animator JODIKCJCEIP, CanvasGroup DOBGCNIGHBB, Animation NGGAGLCLPCC)
		{
			GIHKAGKCKEL = AGFOOEIJDHF;
			HOBEMOAPPDO = JODIKCJCEIP;
			ADBIBNOJKBJ = DOBGCNIGHBB;
			MBCCGBJCCKM = NGGAGLCLPCC;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct AAOBACBNEGG : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public AutoScrollFade _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			AutoScrollFade autoScrollFade = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0058;
				}
				if (autoScrollFade.isActiveAndEnabled && autoScrollFade.gameObject.activeInHierarchy)
				{
					autoScrollFade.DPGGMBLGODM();
					List<GameObject> lFHODIKNEAA = autoScrollFade.EIHLGPIEGNG();
					List<FOKBFMMHIFN> iNLJKLHJDLH = autoScrollFade.IAAHHPCNIPM(lFHODIKNEAA);
					autoScrollFade.DABJLFNNCBB(iNLJKLHJDLH);
					autoScrollFade.MHNBINNBFMF = new CancellationTokenSource();
					goto IL_0058;
				}
				goto end_IL_000e;
				IL_0058:
				try
				{
					UniTask.Awaiter awaiter;
					if (num != 0)
					{
						awaiter = UniTask.DelayFrame(1, PlayerLoopTiming.Update, autoScrollFade.MHNBINNBFMF.Token).GetAwaiter();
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
					List<GameObject> list = autoScrollFade.EIHLGPIEGNG();
					list.Sort((GameObject a, GameObject b) =>
					{
						Vector3 position = a.transform.position;
						Vector3 position2 = b.transform.position;
						int num2 = position.x.CompareTo(position2.x);
						int num3 = -position.y.CompareTo(position2.y);
						return (num3 == 0) ? num2 : num3;
					});
					autoScrollFade.ECHDJPKDBGI(list);
				}
				catch (OperationCanceledException)
				{
					autoScrollFade.DPGGMBLGODM();
				}
				finally
				{
					if (num < 0)
					{
						autoScrollFade.MHNBINNBFMF?.Dispose();
						autoScrollFade.MHNBINNBFMF = null;
					}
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
	private sealed class JNNEFKOJEAI
	{
		public List<FOKBFMMHIFN> fadeCtrlCompsList;

		public AutoScrollFade _003C_003E4__this;

		public JNNEFKOJEAI()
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

		internal void HANIEPHAFHA(int index)
		{
			FOKBFMMHIFN fOKBFMMHIFN = fadeCtrlCompsList.get_Item(index);
			try
			{
				_003C_003E4__this.NCNIJKOHDMM?.Invoke(fOKBFMMHIFN.GIHKAGKCKEL);
			}
			catch (Exception arg)
			{
				LoggerHelper.Error($"{_003C_003E4__this.gameObject.name} AutoScrollFade.onItemFadeIn 回调异常: {arg}");
			}
			_003C_003E4__this.DJENJBHGKFH(fOKBFMMHIFN);
		}
	}

	[CompilerGenerated]
	private sealed class IFMIACLLKHF
	{
		public int tempIndex;

		public JNNEFKOJEAI CS_0024_003C_003E8__locals1;

		public IFMIACLLKHF()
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

		internal void PHHOFNJDLAE(bool suc)
		{
			CS_0024_003C_003E8__locals1.HANIEPHAFHA(tempIndex);
		}
	}

	[SerializeField]
	private float firstDelay = 0.1f;

	[SerializeField]
	private float fadeInterval = 0.05f;

	[SerializeField]
	private float alphaFadeDuration = 0.2f;

	[SerializeField]
	private bool isChildFindAnimator;

	[SerializeField]
	private GEJJPJCPKJN fadeType;

	[SerializeField]
	private ScrollRect scrollRect;

	private NFNBDDBENEL CLHNMDEHIPN;

	private PHFACKBLKDH KHJMMNLMDGL;

	private GPMMKEIEHNJ PFCFBMGOGMH;

	private readonly List<TweenerCore<float, float, FloatOptions>> FJMOPAELCMP = new List<TweenerCore<float, float, FloatOptions>>();

	private readonly List<Tweener> PIAPCMIOMKJ = new List<Tweener>();

	private CancellationTokenSource GBDOOKLOBDH;

	private CancellationTokenSource MHNBINNBFMF;

	private CancellationTokenSource JOOGAGJOOPN;

	private List<FOKBFMMHIFN> MCJCOJBHEEB;

	private List<LoopGridViewItem> NMENJCKEHPA;

	public bool ECBPLKNGJIB
	{
		get
		{
			if (PFCFBMGOGMH == null && CLHNMDEHIPN == null)
			{
				return KHJMMNLMDGL != null;
			}
			return true;
		}
	}

	public float MLPLDBCHBOL
	{
		get
		{
			return firstDelay;
		}
		set
		{
			firstDelay = value;
		}
	}

	private event Action<GameObject> NCNIJKOHDMM;

	private void FFPNPNCMNMH(List<LoopGridViewItem> MPHFINMONLC)
	{
		if (isActiveAndEnabled && gameObject.activeInHierarchy && MPHFINMONLC != null)
		{
			DPGGMBLGODM();
			List<FOKBFMMHIFN> iNLJKLHJDLH = IAAHHPCNIPM(MPHFINMONLC);
			DABJLFNNCBB(iNLJKLHJDLH);
			ECHDJPKDBGI(iNLJKLHJDLH);
			NMENJCKEHPA = MPHFINMONLC;
		}
	}

	public void BBFLEOJBKDK()
	{
		if (!ECBPLKNGJIB)
		{
			DPGGMBLGODM();
			List<GameObject> oBDPAEDIGKK = EIHLGPIEGNG();
			ECHDJPKDBGI(oBDPAEDIGKK);
		}
	}

	private void DADDPJKJCBI(GameObject PJIBLJBPEAO, int JFDBEBMJNEE)
	{
		if (enabled)
		{
			CanvasGroup component = PJIBLJBPEAO.GetComponent<CanvasGroup>();
			if ((bool)component)
			{
				component.alpha = 0f;
			}
		}
	}

	private void PBPEJFGEEEF()
	{
		if (ECBPLKNGJIB)
		{
			IReadOnlyList<GameObject> oBDPAEDIGKK = EAJKOKBEIDD();
			DNHCFIBJKEM(oBDPAEDIGKK);
		}
		else
		{
			List<GameObject> oBDPAEDIGKK2 = EIHLGPIEGNG();
			DNHCFIBJKEM(oBDPAEDIGKK2);
		}
	}

	private void EBBHGBHBHFJ(PointerEventData LBOJDPGAFCH)
	{
	}

	public void JOKLCEBLFAL(Action<GameObject> FGNENDIPBHM)
	{
		NCNIJKOHDMM -= FGNENDIPBHM;
	}

	private void DABJLFNNCBB(List<FOKBFMMHIFN> INLJKLHJDLH)
	{
		MCJCOJBHEEB = INLJKLHJDLH;
		if (INLJKLHJDLH == null)
		{
			return;
		}
		foreach (FOKBFMMHIFN item in INLJKLHJDLH)
		{
			if ((bool)item.MBCCGBJCCKM)
			{
				item.MBCCGBJCCKM.enabled = false;
				item.MBCCGBJCCKM.enabled = true;
			}
			if ((bool)item.HOBEMOAPPDO)
			{
				item.HOBEMOAPPDO.enabled = false;
				item.HOBEMOAPPDO.enabled = true;
			}
			item.ADBIBNOJKBJ.DOKill();
			item.ADBIBNOJKBJ.alpha = 0f;
		}
	}

	public async void EMIDGKKCKEG()
	{
		if (ECBPLKNGJIB || !isActiveAndEnabled)
		{
			return;
		}
		DPGGMBLGODM();
		List<GameObject> goList = EIHLGPIEGNG();
		List<FOKBFMMHIFN> iNLJKLHJDLH = IAAHHPCNIPM(goList);
		DABJLFNNCBB(iNLJKLHJDLH);
		GBDOOKLOBDH = new CancellationTokenSource();
		try
		{
			await UniTask.DelayFrame(1, PlayerLoopTiming.Update, GBDOOKLOBDH.Token);
			ECHDJPKDBGI(goList);
		}
		catch (OperationCanceledException)
		{
			DPGGMBLGODM();
		}
		finally
		{
			GBDOOKLOBDH?.Dispose();
			GBDOOKLOBDH = null;
		}
	}

	private void AEGDELBDDKG()
	{
		if (!(scrollRect != null))
		{
			return;
		}
		CLHNMDEHIPN = scrollRect.GetComponent<SuperGridScrollerController>();
		if (CLHNMDEHIPN != null)
		{
			CLHNMDEHIPN.PJLNOJGLAJF += FFPNPNCMNMH;
			return;
		}
		KHJMMNLMDGL = scrollRect.GetComponent<SuperChatScrollerController>();
		if (KHJMMNLMDGL != null)
		{
			KHJMMNLMDGL.PJLNOJGLAJF += OFIHFCOJKGA;
			return;
		}
		PFCFBMGOGMH = scrollRect.GetComponent<GPMMKEIEHNJ>();
		if (PFCFBMGOGMH != null)
		{
			PFCFBMGOGMH.PJLNOJGLAJF += PJLNOJGLAJF;
			PFCFBMGOGMH.FECMGNGFLIP += BBIEJCPEION;
		}
	}

	private void CAGKKEDCMAP()
	{
		if (CLHNMDEHIPN != null)
		{
			CLHNMDEHIPN.PJLNOJGLAJF -= FFPNPNCMNMH;
		}
		if (KHJMMNLMDGL != null)
		{
			KHJMMNLMDGL.PJLNOJGLAJF -= OFIHFCOJKGA;
		}
		else if (PFCFBMGOGMH != null)
		{
			PFCFBMGOGMH.PJLNOJGLAJF -= PJLNOJGLAJF;
			PFCFBMGOGMH.FECMGNGFLIP -= BBIEJCPEION;
			PFCFBMGOGMH.DADDPJKJCBI -= DADDPJKJCBI;
		}
	}

	private void OnDestroy()
	{
		CAGKKEDCMAP();
		NCNIJKOHDMM = null;
	}

	[CompilerGenerated]
	private int KBPBLBBODAM(GameObject ACCGGGPIHAM, GameObject FMDHHEJLPML)
	{
		if (PFCFBMGOGMH.EBIJOMFBNKF)
		{
			return ACCGGGPIHAM.transform.position.x.CompareTo(FMDHHEJLPML.transform.position.x);
		}
		return FMDHHEJLPML.transform.position.y.CompareTo(ACCGGGPIHAM.transform.position.y);
	}

	private IReadOnlyList<GameObject> EAJKOKBEIDD()
	{
		IReadOnlyList<GameObject> readOnlyList = CLHNMDEHIPN?.MNHIIJICEKM();
		if (readOnlyList == null)
		{
			PHFACKBLKDH kHJMMNLMDGL = KHJMMNLMDGL;
			if (kHJMMNLMDGL == null)
			{
				return null;
			}
			readOnlyList = kHJMMNLMDGL.MNHIIJICEKM();
		}
		return readOnlyList;
	}

	public void BPPOJBOJODO()
	{
		List<GameObject> lFHODIKNEAA = EIHLGPIEGNG();
		List<FOKBFMMHIFN> iNLJKLHJDLH = IAAHHPCNIPM(lFHODIKNEAA);
		DABJLFNNCBB(iNLJKLHJDLH);
	}

	private void ECHDJPKDBGI(List<FOKBFMMHIFN> INLJKLHJDLH)
	{
		if (INLJKLHJDLH != null && INLJKLHJDLH.Count != 0)
		{
			KBDODOAAHDI(INLJKLHJDLH);
		}
	}

	private void BBIEJCPEION(bool IGPEHFOJPBB)
	{
		DPGGMBLGODM();
		PBPEJFGEEEF();
	}

	[AsyncStateMachine(typeof(AAOBACBNEGG))]
	private UniTaskVoid ECONNEBFGAH()
	{
		AAOBACBNEGG stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003Et__builder = AsyncUniTaskVoidMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private async void PJLNOJGLAJF(GameObject[] HMADFAHDCOL)
	{
		if (!isActiveAndEnabled || !gameObject.activeInHierarchy || HMADFAHDCOL == null || HMADFAHDCOL.Length == 0 || FJMOPAELCMP.Count > 0)
		{
			return;
		}
		DPGGMBLGODM();
		List<GameObject> lFHODIKNEAA = EIHLGPIEGNG();
		List<FOKBFMMHIFN> iNLJKLHJDLH = IAAHHPCNIPM(lFHODIKNEAA);
		DABJLFNNCBB(iNLJKLHJDLH);
		JOOGAGJOOPN = new CancellationTokenSource();
		try
		{
			await UniTask.DelayFrame(1, PlayerLoopTiming.Update, JOOGAGJOOPN.Token);
			List<GameObject> list = HMADFAHDCOL.ToList();
			list.Sort((GameObject ACCGGGPIHAM, GameObject FMDHHEJLPML) => PFCFBMGOGMH.EBIJOMFBNKF ? ACCGGGPIHAM.transform.position.x.CompareTo(FMDHHEJLPML.transform.position.x) : FMDHHEJLPML.transform.position.y.CompareTo(ACCGGGPIHAM.transform.position.y));
			ECHDJPKDBGI(list);
		}
		catch (OperationCanceledException)
		{
			DPGGMBLGODM();
		}
		finally
		{
			JOOGAGJOOPN?.Dispose();
			JOOGAGJOOPN = null;
		}
	}

	private void NANNCICGHMO()
	{
		ScrollRect[] componentsInParent = GetComponentsInParent<ScrollRect>(includeInactive: true);
		if (componentsInParent != null && componentsInParent.Length != 0)
		{
			scrollRect = componentsInParent[0];
		}
		else
		{
			LoggerHelper.Error("父节点没有找到ScrollRect");
		}
		if (Application.isPlaying)
		{
			CAGKKEDCMAP();
			AEGDELBDDKG();
		}
	}

	private void OnDisable()
	{
		DPGGMBLGODM();
	}

	private void DNHCFIBJKEM(IReadOnlyList<GameObject> OBDPAEDIGKK)
	{
		if (OBDPAEDIGKK == null)
		{
			return;
		}
		foreach (GameObject item in OBDPAEDIGKK)
		{
			item.GGIKAPJFCNL<CanvasGroup>().alpha = 1f;
		}
	}

	private void OnEnable()
	{
		if (!ECBPLKNGJIB)
		{
			ECONNEBFGAH();
		}
	}

	private List<FOKBFMMHIFN> IAAHHPCNIPM(IEnumerable<LoopListViewItem2ForChat> LFHODIKNEAA)
	{
		List<GameObject> list = new List<GameObject>();
		foreach (LoopListViewItem2ForChat item in LFHODIKNEAA)
		{
			list.Add(item.gameObject);
		}
		return IAAHHPCNIPM(list);
	}

	private void ECHDJPKDBGI(List<GameObject> OBDPAEDIGKK)
	{
		if (OBDPAEDIGKK != null && OBDPAEDIGKK.Count != 0)
		{
			List<FOKBFMMHIFN> iNLJKLHJDLH = IAAHHPCNIPM(OBDPAEDIGKK);
			DABJLFNNCBB(iNLJKLHJDLH);
			KBDODOAAHDI(iNLJKLHJDLH);
		}
	}

	private List<FOKBFMMHIFN> IAAHHPCNIPM(IEnumerable<LoopGridViewItem> LFHODIKNEAA)
	{
		List<GameObject> list = new List<GameObject>();
		foreach (LoopGridViewItem item in LFHODIKNEAA)
		{
			list.Add(item.gameObject);
		}
		return IAAHHPCNIPM(list);
	}

	private void OFIHFCOJKGA(IReadOnlyList<LoopListViewItem2ForChat> MPHFINMONLC)
	{
		if (isActiveAndEnabled && gameObject.activeInHierarchy && MPHFINMONLC != null)
		{
			DPGGMBLGODM();
			List<FOKBFMMHIFN> iNLJKLHJDLH = IAAHHPCNIPM(MPHFINMONLC);
			DABJLFNNCBB(iNLJKLHJDLH);
			ECHDJPKDBGI(iNLJKLHJDLH);
		}
	}

	public void GHAIDCPPPAL()
	{
		DPGGMBLGODM();
		List<GameObject> oBDPAEDIGKK = EIHLGPIEGNG();
		DNHCFIBJKEM(oBDPAEDIGKK);
	}

	private List<FOKBFMMHIFN> IAAHHPCNIPM(IEnumerable<GameObject> LFHODIKNEAA)
	{
		List<FOKBFMMHIFN> list = new List<FOKBFMMHIFN>();
		foreach (GameObject item in LFHODIKNEAA)
		{
			if (!item)
			{
				continue;
			}
			Animator animator = null;
			Animation nGGAGLCLPCC = null;
			switch (fadeType)
			{
			case GEJJPJCPKJN.AlphaAndFadeIn:
			case GEJJPJCPKJN.FadeInOnly:
				if (isChildFindAnimator)
				{
					animator = item.GetComponentInChildren<Animator>();
					break;
				}
				animator = item.GetComponent<Animator>();
				if (animator == null)
				{
					Transform transform = item.transform.Find("Root");
					if ((bool)transform)
					{
						animator = transform.GetComponent<Animator>();
					}
				}
				break;
			case GEJJPJCPKJN.AnimationOnly:
				nGGAGLCLPCC = item.GetComponentInChildren<Animation>();
				break;
			default:
				throw new ArgumentOutOfRangeException();
			case GEJJPJCPKJN.AlphaOnly:
				break;
			}
			CanvasGroup dOBGCNIGHBB = item.GGIKAPJFCNL<CanvasGroup>();
			list.Add(new FOKBFMMHIFN(item, animator, dOBGCNIGHBB, nGGAGLCLPCC));
		}
		return list;
	}

	private void BANOCBCFPPJ()
	{
		if (ECBPLKNGJIB)
		{
			if (NMENJCKEHPA == null)
			{
				return;
			}
			{
				foreach (LoopGridViewItem item in NMENJCKEHPA)
				{
					if ((bool)item)
					{
						item.FCHGPGONDMM(item.GHBBPPICJHA);
					}
				}
				return;
			}
		}
		if (MCJCOJBHEEB == null)
		{
			return;
		}
		foreach (FOKBFMMHIFN item2 in MCJCOJBHEEB)
		{
			if ((bool)item2.ADBIBNOJKBJ)
			{
				item2.ADBIBNOJKBJ.DOKill();
				item2.ADBIBNOJKBJ.alpha = 1f;
			}
		}
	}

	public void JIIOAIEHLDE()
	{
		ECONNEBFGAH();
	}

	private void IIAFENBNPGF()
	{
		if (!ECBPLKNGJIB)
		{
			ECONNEBFGAH();
		}
	}

	private void Awake()
	{
		AEGDELBDDKG();
	}

	private void DPGGMBLGODM()
	{
		foreach (Tweener item in PIAPCMIOMKJ)
		{
			item.Kill();
		}
		PIAPCMIOMKJ.Clear();
		foreach (TweenerCore<float, float, FloatOptions> item2 in FJMOPAELCMP)
		{
			if (item2.target is CanvasGroup target)
			{
				target.DOKill(complete: true);
			}
			item2.Kill(complete: true);
		}
		FJMOPAELCMP.Clear();
		if (GBDOOKLOBDH != null && !GBDOOKLOBDH.IsCancellationRequested)
		{
			GBDOOKLOBDH.Cancel();
		}
		if (MHNBINNBFMF != null && !MHNBINNBFMF.IsCancellationRequested)
		{
			MHNBINNBFMF.Cancel();
		}
		if (JOOGAGJOOPN != null && !JOOGAGJOOPN.IsCancellationRequested)
		{
			JOOGAGJOOPN.Cancel();
		}
		BANOCBCFPPJ();
	}

	private List<GameObject> EIHLGPIEGNG()
	{
		List<GameObject> list = new List<GameObject>();
		if (ECBPLKNGJIB)
		{
			for (int i = 0; i < transform.childCount; i++)
			{
				GameObject gameObject = transform.GetChild(i).gameObject;
				if (!(gameObject.name == "virtualItem"))
				{
					IgnoreAutoScrollFade component = gameObject.GetComponent<IgnoreAutoScrollFade>();
					if (!component || !component.enabled)
					{
						list.Add(gameObject);
					}
				}
			}
		}
		else
		{
			for (int j = 0; j < transform.childCount; j++)
			{
				GameObject gameObject2 = transform.GetChild(j).gameObject;
				IgnoreAutoScrollFade component2 = gameObject2.GetComponent<IgnoreAutoScrollFade>();
				if (!component2 || !component2.enabled)
				{
					list.Add(gameObject2);
				}
			}
		}
		return list;
	}

	private void DJENJBHGKFH(FOKBFMMHIFN BEECKDPAKGG)
	{
		switch (fadeType)
		{
		case GEJJPJCPKJN.AlphaAndFadeIn:
		{
			CanvasGroup canvasGroup = BEECKDPAKGG.ADBIBNOJKBJ;
			if ((bool)canvasGroup)
			{
				TweenerCore<float, float, FloatOptions> item = canvasGroup.DOFade(1f, alphaFadeDuration);
				FJMOPAELCMP.Add(item);
			}
			Animator animator = BEECKDPAKGG.HOBEMOAPPDO;
			if (!animator || !animator.gameObject.activeInHierarchy)
			{
				break;
			}
			for (int i = 0; i < animator.layerCount; i++)
			{
				AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(i);
				if (currentAnimatorStateInfo.IsName("FadeIn") || currentAnimatorStateInfo.IsTag("FadeIn"))
				{
					animator.Play(currentAnimatorStateInfo.shortNameHash, i, 0f);
				}
				AnimationClip[] animationClips = animator.runtimeAnimatorController.animationClips;
				foreach (AnimationClip animationClip in animationClips)
				{
					if (animationClip.name.EndsWith("FadeIn"))
					{
						animator.Play(animationClip.name, i, 0f);
					}
				}
			}
			break;
		}
		case GEJJPJCPKJN.AlphaOnly:
		{
			CanvasGroup canvasGroup2 = BEECKDPAKGG.ADBIBNOJKBJ;
			if ((bool)canvasGroup2)
			{
				TweenerCore<float, float, FloatOptions> item2 = canvasGroup2.DOFade(1f, alphaFadeDuration);
				FJMOPAELCMP.Add(item2);
			}
			break;
		}
		case GEJJPJCPKJN.FadeInOnly:
		{
			Animator animator2 = BEECKDPAKGG.HOBEMOAPPDO;
			if (!animator2 || !animator2.gameObject.activeInHierarchy)
			{
				break;
			}
			for (int k = 0; k < animator2.layerCount; k++)
			{
				AnimatorStateInfo currentAnimatorStateInfo2 = animator2.GetCurrentAnimatorStateInfo(k);
				if (currentAnimatorStateInfo2.IsName("FadeIn") || currentAnimatorStateInfo2.IsTag("FadeIn"))
				{
					animator2.Play(currentAnimatorStateInfo2.shortNameHash, k, 0f);
				}
				AnimationClip[] animationClips = animator2.runtimeAnimatorController.animationClips;
				foreach (AnimationClip animationClip2 in animationClips)
				{
					if (animationClip2.name.EndsWith("FadeIn"))
					{
						animator2.Play(animationClip2.name, k, 0f);
					}
				}
			}
			break;
		}
		case GEJJPJCPKJN.AnimationOnly:
		{
			Animation animation = BEECKDPAKGG.MBCCGBJCCKM;
			if (animation == null)
			{
				LoggerHelper.Error(gameObject.name + " AutoScrollFade 没有找到Animation组件!");
			}
			else
			{
				animation.Play();
			}
			break;
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	private void KBDODOAAHDI(List<FOKBFMMHIFN> INLJKLHJDLH)
	{
		JNNEFKOJEAI jNNEFKOJEAI = new JNNEFKOJEAI();
		jNNEFKOJEAI.fadeCtrlCompsList = INLJKLHJDLH;
		jNNEFKOJEAI._003C_003E4__this = this;
		for (int i = 0; i < jNNEFKOJEAI.fadeCtrlCompsList.Count; i++)
		{
			IFMIACLLKHF CS_0024_003C_003E8__locals4 = new IFMIACLLKHF();
			CS_0024_003C_003E8__locals4.CS_0024_003C_003E8__locals1 = jNNEFKOJEAI;
			CS_0024_003C_003E8__locals4.tempIndex = i;
			Tweener item = HNPDKPBBNJF.AMLHOPDCKDC(firstDelay + (float)i * fadeInterval, (bool suc) =>
			{
				CS_0024_003C_003E8__locals4.CS_0024_003C_003E8__locals1.HANIEPHAFHA(CS_0024_003C_003E8__locals4.tempIndex);
			});
			PIAPCMIOMKJ.Add(item);
		}
	}

	public void BCDBPFOLNFO(Action<GameObject> FGNENDIPBHM)
	{
		NCNIJKOHDMM += FGNENDIPBHM;
	}
}
