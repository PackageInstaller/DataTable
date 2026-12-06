using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;

public class MonoScrollerFadeManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class PAHENADKMAM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MonoScrollerFadeManager _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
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
				if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public PAHENADKMAM(int _003C_003E1__state)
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
			MonoScrollerFadeManager monoScrollerFadeManager = _003C_003E4__this;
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
				foreach (Transform item in monoScrollerFadeManager.root)
				{
					CanvasGroup componentInChildren = item.GetComponentInChildren<CanvasGroup>();
					if (componentInChildren != null)
					{
						componentInChildren.alpha = 0f;
						if (monoScrollerFadeManager.isVirtualList)
						{
							monoScrollerFadeManager.KPHLOFFFHHF.Add(item);
						}
					}
				}
				monoScrollerFadeManager.StartCoroutine(monoScrollerFadeManager.CCCEDIBMMAM());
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

	[CompilerGenerated]
	private sealed class JGHEDPHDLCL
	{
		public bool isHorizontal;

		public MonoScrollerFadeManager _003C_003E4__this;

		internal int PPBIEJBOFIM(Transform a, Transform b)
		{
			if (isHorizontal)
			{
				return a.position.x.CompareTo(b.position.x);
			}
			int num = b.position.y.CompareTo(a.position.y);
			if (num != 0)
			{
				return num;
			}
			return string.Compare(a.name, b.name, StringComparison.InvariantCulture);
		}

		public JGHEDPHDLCL()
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
	private sealed class JENHCDFHDPL
	{
		public Transform child;

		public JGHEDPHDLCL CS_0024_003C_003E8__locals1;

		public JENHCDFHDPL()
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

		internal void OCPCEEPJIPG()
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.GBGLDCNNAEG?.Invoke(child.gameObject);
		}
	}

	[CompilerGenerated]
	private sealed class DGGPPEOLAHE
	{
		public CanvasGroup child;

		public MonoScrollerFadeManager _003C_003E4__this;

		public DGGPPEOLAHE()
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

		internal void OMJFCKINEPO()
		{
			_003C_003E4__this.GBGLDCNNAEG?.Invoke(child.gameObject);
		}
	}

	[CompilerGenerated]
	private sealed class EHBLPHDHLAD : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MonoScrollerFadeManager _003C_003E4__this;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				Unsafe.Write((void*)(nint)/*Error near IL_0004: Stack underflow*/, /*Error near IL_0002: Stack underflow*/);
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				Unsafe.Write((void*)(nint)/*Error near IL_0004: Stack underflow*/, /*Error near IL_0002: Stack underflow*/);
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public EHBLPHDHLAD(int _003C_003E1__state)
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
			MonoScrollerFadeManager monoScrollerFadeManager = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (monoScrollerFadeManager.fadeInDuration <= 0.001f && monoScrollerFadeManager.firstDelay <= 0.001f && monoScrollerFadeManager.nextItemFadeIn <= 0.001f)
				{
					return false;
				}
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			case 1:
			{
				_003C_003E1__state = -1;
				int num2 = 0;
				if (monoScrollerFadeManager.isVirtualList)
				{
					JGHEDPHDLCL CS_0024_003C_003E8__locals14 = new JGHEDPHDLCL();
					CS_0024_003C_003E8__locals14._003C_003E4__this = monoScrollerFadeManager;
					GPMMKEIEHNJ componentInParent = monoScrollerFadeManager.root.GetComponentInParent<GPMMKEIEHNJ>();
					CS_0024_003C_003E8__locals14.isHorizontal = componentInParent.EBIJOMFBNKF;
					if (monoScrollerFadeManager.KPHLOFFFHHF.Count == 0)
					{
						foreach (Transform item3 in monoScrollerFadeManager.root)
						{
							CanvasGroup componentInChildren = item3.GetComponentInChildren<CanvasGroup>();
							if (componentInChildren != null)
							{
								componentInChildren.alpha = 0f;
								monoScrollerFadeManager.KPHLOFFFHHF.Add(item3);
							}
						}
					}
					monoScrollerFadeManager.KPHLOFFFHHF.Sort((Transform a, Transform b) =>
					{
						if (CS_0024_003C_003E8__locals14.isHorizontal)
						{
							return a.position.x.CompareTo(b.position.x);
						}
						int num3 = b.position.y.CompareTo(a.position.y);
						return (num3 != 0) ? num3 : string.Compare(a.name, b.name, StringComparison.InvariantCulture);
					});
					using List<Transform>.Enumerator enumerator2 = monoScrollerFadeManager.KPHLOFFFHHF.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						JENHCDFHDPL CS_0024_003C_003E8__locals16 = new JENHCDFHDPL();
						CS_0024_003C_003E8__locals16.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals14;
						CS_0024_003C_003E8__locals16.child = enumerator2.Current;
						CanvasGroup componentInChildren2 = CS_0024_003C_003E8__locals16.child.GetComponentInChildren<CanvasGroup>();
						Tweener item = FLDPHCBCHLC.KHCAGBCHCJF(LDFDKFBCNIF: monoScrollerFadeManager.firstDelay + (float)num2 * monoScrollerFadeManager.nextItemFadeIn, PPJGFEAOAKE: componentInChildren2.GetComponent<RectTransform>(), FEJNILNCPEL: 0f, BHPNAHLMIHE: 1f, MKLGCENPBKL: monoScrollerFadeManager.fadeInDuration).OnComplete(() =>
						{
							CS_0024_003C_003E8__locals16.CS_0024_003C_003E8__locals1._003C_003E4__this.GBGLDCNNAEG?.Invoke(CS_0024_003C_003E8__locals16.child.gameObject);
						});
						monoScrollerFadeManager.FJMOPAELCMP.Add(item);
						num2++;
					}
				}
				else
				{
					using List<CanvasGroup>.Enumerator enumerator3 = monoScrollerFadeManager.LBDJLLJLHHG.GetEnumerator();
					while (enumerator3.MoveNext())
					{
						DGGPPEOLAHE CS_0024_003C_003E8__locals18 = new DGGPPEOLAHE();
						CS_0024_003C_003E8__locals18._003C_003E4__this = monoScrollerFadeManager;
						CS_0024_003C_003E8__locals18.child = enumerator3.Current;
						if ((object)CS_0024_003C_003E8__locals18.child != null && !CS_0024_003C_003E8__locals18.child.Equals(null))
						{
							float lDFDKFBCNIF = monoScrollerFadeManager.firstDelay + (float)num2 * monoScrollerFadeManager.nextItemFadeIn;
							Tweener item2 = FLDPHCBCHLC.KHCAGBCHCJF(CS_0024_003C_003E8__locals18.child.GetComponent<RectTransform>(), 0f, 1f, monoScrollerFadeManager.fadeInDuration, lDFDKFBCNIF).OnComplete(() =>
							{
								CS_0024_003C_003E8__locals18._003C_003E4__this.GBGLDCNNAEG?.Invoke(CS_0024_003C_003E8__locals18.child.gameObject);
							});
							monoScrollerFadeManager.FJMOPAELCMP.Add(item2);
							num2++;
						}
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

	public Transform root;

	public float fadeInDuration = 0.2f;

	public float nextItemFadeIn = 0.05f;

	public float firstDelay = 0.1f;

	public bool isVirtualList;

	private List<Transform> KPHLOFFFHHF = new List<Transform>();

	private List<CanvasGroup> LBDJLLJLHHG = new List<CanvasGroup>();

	private List<Tweener> FJMOPAELCMP = new List<Tweener>();

	private GPMMKEIEHNJ KBANMGKGBIL;

	private CanvasGroup DOBGCNIGHBB;

	private float BKAHDCCPEHL;

	private bool PDJLMMFIECF = true;

	public event Action<GameObject> GBGLDCNNAEG;

	[IteratorStateMachine(typeof(EHBLPHDHLAD))]
	private IEnumerator CCCEDIBMMAM()
	{
		//yield-return decompiler failed: Could not find currentField
		return new EHBLPHDHLAD(0)
		{
			_003C_003E4__this = this
		};
	}

	public void KANEFHFILJI()
	{
		BKAHDCCPEHL = Time.realtimeSinceStartup;
		KBANMGKGBIL.DADDPJKJCBI += DGGKOILCEBJ;
		KBANMGKGBIL.PJLNOJGLAJF += JKPOJKJHLAM;
		KBANMGKGBIL.FECMGNGFLIP += FAIHKKEGFJB;
		if (DOBGCNIGHBB != null)
		{
			DOBGCNIGHBB.blocksRaycasts = false;
		}
		(KBANMGKGBIL as VirtualListEx)?.EOGOLICEBPL();
	}

	private void JKPOJKJHLAM(GameObject[] BPNAMLNEDMJ)
	{
		KBANMGKGBIL.DADDPJKJCBI -= DGGKOILCEBJ;
		KBANMGKGBIL.PJLNOJGLAJF -= JKPOJKJHLAM;
		KBANMGKGBIL.FECMGNGFLIP -= FAIHKKEGFJB;
		if (DOBGCNIGHBB != null)
		{
			DOBGCNIGHBB.blocksRaycasts = true;
		}
	}

	private void Awake()
	{
		if (isVirtualList)
		{
			KBANMGKGBIL = GetComponentInParent<GPMMKEIEHNJ>();
			DOBGCNIGHBB = KBANMGKGBIL.KFDHPCJLIPL.parent.GetComponent<CanvasGroup>();
		}
	}

	private void DGGKOILCEBJ(GameObject IIFNEBFEMAN, int JFDBEBMJNEE)
	{
		CanvasGroup canvasGroup = IIFNEBFEMAN.GetComponent<CanvasGroup>();
		if (canvasGroup == null)
		{
			canvasGroup = IIFNEBFEMAN.AddComponent<CanvasGroup>();
		}
		canvasGroup.alpha = 0f;
		float num = firstDelay + (float)JFDBEBMJNEE * nextItemFadeIn;
		if (JFDBEBMJNEE == 0)
		{
			BKAHDCCPEHL = Time.realtimeSinceStartup;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		num = Mathf.Clamp(num - realtimeSinceStartup + BKAHDCCPEHL, 0f, float.PositiveInfinity);
		Tweener item = FLDPHCBCHLC.KHCAGBCHCJF(IIFNEBFEMAN.GetComponent<RectTransform>(), 0f, 1f, fadeInDuration, num);
		FJMOPAELCMP.Add(item);
	}

	private void FAIHKKEGFJB(bool IGPEHFOJPBB = true)
	{
		JHAPCKOLDGK(MKHDLMMIPJG: false);
		StopAllCoroutines();
		BKAHDCCPEHL = Time.realtimeSinceStartup;
		if (IGPEHFOJPBB)
		{
			KBANMGKGBIL.DADDPJKJCBI -= DGGKOILCEBJ;
			KBANMGKGBIL.PJLNOJGLAJF -= JKPOJKJHLAM;
			KBANMGKGBIL.FECMGNGFLIP -= FAIHKKEGFJB;
		}
	}

	protected void OnEnable()
	{
		DHDDIAKBKOB();
	}

	public void NFJLLNCJIPI()
	{
		LBDJLLJLHHG.Clear();
		foreach (Transform item in root)
		{
			CanvasGroup componentInChildren = item.GetComponentInChildren<CanvasGroup>();
			if (componentInChildren != null)
			{
				componentInChildren.alpha = 0f;
				LBDJLLJLHHG.Add(componentInChildren);
			}
		}
		if (root.gameObject.activeInHierarchy)
		{
			StartCoroutine(CCCEDIBMMAM());
		}
	}

	[IteratorStateMachine(typeof(PAHENADKMAM))]
	private IEnumerator NNOLKODONKK()
	{
		//yield-return decompiler failed: Could not find currentField
		return new PAHENADKMAM(0)
		{
			_003C_003E4__this = this
		};
	}

	public void DHDDIAKBKOB()
	{
		KPHLOFFFHHF.Clear();
		JHAPCKOLDGK();
		StopAllCoroutines();
		if (!isVirtualList)
		{
			NFJLLNCJIPI();
		}
		else
		{
			KANEFHFILJI();
			if (!PDJLMMFIECF)
			{
				NFJLLNCJIPI();
			}
		}
		if (PDJLMMFIECF)
		{
			PDJLMMFIECF = false;
		}
	}

	public void JHAPCKOLDGK(bool MKHDLMMIPJG = true)
	{
		foreach (Tweener item in FJMOPAELCMP)
		{
			item.Kill(MKHDLMMIPJG);
		}
		FJMOPAELCMP.Clear();
	}
}
