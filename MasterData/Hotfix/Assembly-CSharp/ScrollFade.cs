using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.Serialization;

[ExecuteAlways]
public sealed class ScrollFade : MonoBehaviour
{
	private enum BJBAABIOOAJ
	{
		AlphaAndFadeIn,
		AlphaOnly,
		FadeInOnly
	}

	private class ABAAOGECBNH
	{
		[CompilerGenerated]
		private Animator MGHIKCCHLGE__BackingField;

		[CompilerGenerated]
		private CanvasGroup LIHOOBKCFLO__BackingField;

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

		public ABAAOGECBNH(Animator JODIKCJCEIP, CanvasGroup DOBGCNIGHBB)
		{
			HOBEMOAPPDO = JODIKCJCEIP;
			ADBIBNOJKBJ = DOBGCNIGHBB;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct EILIAAFJBPI : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public ScrollFade _003C_003E4__this;

		public CancellationToken cancellationToken;

		public List<ABAAOGECBNH> fadeCtrlCompsList;

		private int _003Ci_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ScrollFade scrollFade = _003C_003E4__this;
			try
			{
				UniTask.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b9;
				}
				if (num == 1)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012d;
				}
				if (!(scrollFade.firstDelay <= 0.001f) || !(scrollFade.fadeInterval <= 0.001f))
				{
					_003Ci_003E5__2 = 0;
					goto IL_015d;
				}
				goto end_IL_000e;
				IL_00b9:
				awaiter.GetResult();
				goto IL_0134;
				IL_012d:
				awaiter.GetResult();
				goto IL_0134;
				IL_0134:
				scrollFade.DJENJBHGKFH(fadeCtrlCompsList.get_Item(_003Ci_003E5__2));
				_003Ci_003E5__2++;
				goto IL_015d;
				IL_015d:
				if (_003Ci_003E5__2 < fadeCtrlCompsList.Count)
				{
					if (_003Ci_003E5__2 == 0)
					{
						awaiter = UniTask.Delay((int)(scrollFade.firstDelay * 1000f), ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00b9;
					}
					awaiter = UniTask.Delay((int)(scrollFade.fadeInterval * 1000f), ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_012d;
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

	[SerializeField]
	private float firstDelay = 0.1f;

	[SerializeField]
	private float fadeInterval = 0.05f;

	[SerializeField]
	private float itemAlphaFadeDuration = 0.2f;

	[FormerlySerializedAs("onEnableDoScrollFade")]
	[SerializeField]
	private bool onLayoutDoneDoScrollFade;

	[SerializeField]
	private bool onEnableScrollFade = true;

	[SerializeField]
	private BJBAABIOOAJ fadeType;

	private GPMMKEIEHNJ PFCFBMGOGMH;

	private readonly Queue<CancellationTokenSource> IDBLENFJIGC = new Queue<CancellationTokenSource>();

	private readonly List<Tweener> FJMOPAELCMP = new List<Tweener>();

	private ELFHGMIKNKC IGGJIGCDGHA;

	private void DABJLFNNCBB(List<ABAAOGECBNH> INLJKLHJDLH)
	{
		foreach (ABAAOGECBNH item in INLJKLHJDLH)
		{
			item.ADBIBNOJKBJ.alpha = 0f;
		}
	}

	private List<ABAAOGECBNH> IAAHHPCNIPM(IEnumerable<GameObject> LFHODIKNEAA)
	{
		List<ABAAOGECBNH> list = new List<ABAAOGECBNH>();
		foreach (GameObject item in LFHODIKNEAA)
		{
			Animator componentInChildren = item.GetComponentInChildren<Animator>();
			CanvasGroup canvasGroup = item.GetComponent<CanvasGroup>();
			if (!canvasGroup)
			{
				canvasGroup = item.AddComponent<CanvasGroup>();
			}
			list.Add(new ABAAOGECBNH(componentInChildren, canvasGroup));
		}
		return list;
	}

	public void EMIDGKKCKEG()
	{
		FJMOPAELCMP.Clear();
		List<GameObject> lFHODIKNEAA = HHILAJJAMGO();
		List<ABAAOGECBNH> iNLJKLHJDLH = IAAHHPCNIPM(lFHODIKNEAA);
		DABJLFNNCBB(iNLJKLHJDLH);
		KBDODOAAHDI(iNLJKLHJDLH, default).Forget();
	}

	private void Awake()
	{
		PFCFBMGOGMH = GetComponentInParent<GPMMKEIEHNJ>();
		onEnableScrollFade = PFCFBMGOGMH == null;
		onLayoutDoneDoScrollFade = PFCFBMGOGMH != null;
		if (PFCFBMGOGMH != null)
		{
			PFCFBMGOGMH.PJLNOJGLAJF += PJLNOJGLAJF;
			PFCFBMGOGMH.FECMGNGFLIP += BBIEJCPEION;
			PFCFBMGOGMH.DADDPJKJCBI += DADDPJKJCBI;
		}
	}

	private void DADDPJKJCBI(GameObject PJIBLJBPEAO, int JFDBEBMJNEE)
	{
		if (enabled && onLayoutDoneDoScrollFade)
		{
			CanvasGroup component = PJIBLJBPEAO.GetComponent<CanvasGroup>();
			if ((bool)component)
			{
				component.alpha = 0f;
			}
		}
	}

	private void KGIGFEPHBKG()
	{
		if (IDBLENFJIGC.Count > 0)
		{
			CancellationTokenSource cancellationTokenSource = IDBLENFJIGC.Dequeue();
			if (!cancellationTokenSource.IsCancellationRequested)
			{
				cancellationTokenSource.Cancel();
			}
		}
	}

	private void OnEnable()
	{
		if (onEnableScrollFade)
		{
			IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object DMLAAAJAFLL) =>
			{
				EMIDGKKCKEG();
			});
		}
		onLayoutDoneDoScrollFade = PFCFBMGOGMH != null;
	}

	public void JPNLAILKHCC(bool DOPNDNCHIAB)
	{
		onEnableScrollFade = DOPNDNCHIAB;
	}

	[CompilerGenerated]
	private void MPLPMFOKAMP(object DMLAAAJAFLL)
	{
		EMIDGKKCKEG();
	}

	[CompilerGenerated]
	private int GBDFAEHPEOK(GameObject ACCGGGPIHAM, GameObject FMDHHEJLPML)
	{
		if (PFCFBMGOGMH.EBIJOMFBNKF)
		{
			return ACCGGGPIHAM.transform.position.x.CompareTo(FMDHHEJLPML.transform.position.x);
		}
		return FMDHHEJLPML.transform.position.y.CompareTo(ACCGGGPIHAM.transform.position.y);
	}

	private void OnDestroy()
	{
		IGGJIGCDGHA?.OFCHJEBIIKP();
		if (PFCFBMGOGMH != null)
		{
			PFCFBMGOGMH.PJLNOJGLAJF -= PJLNOJGLAJF;
			PFCFBMGOGMH.FECMGNGFLIP -= BBIEJCPEION;
			PFCFBMGOGMH.DADDPJKJCBI -= DADDPJKJCBI;
		}
	}

	private void PJLNOJGLAJF(GameObject[] PJIBLJBPEAO)
	{
		if (enabled && onLayoutDoneDoScrollFade && PJIBLJBPEAO.Length != 0)
		{
			if (!(PFCFBMGOGMH is VirtualListExNew))
			{
				onLayoutDoneDoScrollFade = false;
			}
			CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
			IDBLENFJIGC.Enqueue(cancellationTokenSource);
			List<GameObject> list = PJIBLJBPEAO.ToList();
			list.Sort((GameObject ACCGGGPIHAM, GameObject FMDHHEJLPML) => PFCFBMGOGMH.EBIJOMFBNKF ? ACCGGGPIHAM.transform.position.x.CompareTo(FMDHHEJLPML.transform.position.x) : FMDHHEJLPML.transform.position.y.CompareTo(ACCGGGPIHAM.transform.position.y));
			List<ABAAOGECBNH> iNLJKLHJDLH = IAAHHPCNIPM(list);
			DABJLFNNCBB(iNLJKLHJDLH);
			KBDODOAAHDI(iNLJKLHJDLH, cancellationTokenSource.Token).Forget();
		}
	}

	private List<GameObject> HHILAJJAMGO()
	{
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < transform.childCount; i++)
		{
			list.Add(transform.GetChild(i).gameObject);
		}
		return list;
	}

	[AsyncStateMachine(typeof(EILIAAFJBPI))]
	private UniTaskVoid KBDODOAAHDI(List<ABAAOGECBNH> INLJKLHJDLH, CancellationToken KBCBJCNJBBA)
	{
		EILIAAFJBPI stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine.fadeCtrlCompsList = INLJKLHJDLH;
		stateMachine.cancellationToken = KBCBJCNJBBA;
		stateMachine._003C_003Et__builder = AsyncUniTaskVoidMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void DJENJBHGKFH(ABAAOGECBNH BEECKDPAKGG)
	{
		switch (fadeType)
		{
		case BJBAABIOOAJ.AlphaAndFadeIn:
		{
			CanvasGroup canvasGroup = BEECKDPAKGG.ADBIBNOJKBJ;
			if ((bool)canvasGroup)
			{
				TweenerCore<float, float, FloatOptions> item = canvasGroup.DOFade(1f, itemAlphaFadeDuration);
				FJMOPAELCMP.Add(item);
			}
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
		case BJBAABIOOAJ.AlphaOnly:
		{
			CanvasGroup canvasGroup2 = BEECKDPAKGG.ADBIBNOJKBJ;
			if ((bool)canvasGroup2)
			{
				TweenerCore<float, float, FloatOptions> item2 = canvasGroup2.DOFade(1f, itemAlphaFadeDuration);
				FJMOPAELCMP.Add(item2);
			}
			break;
		}
		case BJBAABIOOAJ.FadeInOnly:
		{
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
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	private void BBIEJCPEION(bool IGPEHFOJPBB)
	{
		KGIGFEPHBKG();
		foreach (Tweener item in FJMOPAELCMP)
		{
			item.Kill();
		}
	}
}
