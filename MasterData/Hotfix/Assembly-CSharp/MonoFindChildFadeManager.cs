using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoFindChildFadeManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class EMJMLPBJAPD
	{
		public bool isHorizontal;

		internal int ACINFPCMADP(RectTransform a, RectTransform b)
		{
			if (isHorizontal)
			{
				return a.anchoredPosition.x.CompareTo(b.anchoredPosition.x);
			}
			return b.anchoredPosition.y.CompareTo(a.anchoredPosition.y);
		}

		public EMJMLPBJAPD()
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
	private sealed class KLGJFGFFIGN : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MonoFindChildFadeManager _003C_003E4__this;

		public float delay;

		public Transform t;

		public int index;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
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
				if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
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
		}

		[DebuggerHidden]
		public KLGJFGFFIGN(int _003C_003E1__state)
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
			MonoFindChildFadeManager monoFindChildFadeManager = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (monoFindChildFadeManager.firstDelay <= 0.001f && monoFindChildFadeManager.nextItemFadeIn <= 0.001f)
				{
					return false;
				}
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(delay);
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				if (!t)
				{
					return false;
				}
				t.gameObject.SetActive(value: true);
				monoFindChildFadeManager.ABFGFMNBKDO?.Invoke(index);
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

	public string FindName = "Root";

	public Transform ParentNode;

	public float nextItemFadeIn = 0.05f;

	public float firstDelay = 0.1f;

	private List<RectTransform> KPHLOFFFHHF = new List<RectTransform>();

	private float NCKFJNCCDBE = 0.01f;

	private bool CLKEKKAJDIG;

	private GPMMKEIEHNJ KBANMGKGBIL;

	public event Action<int> ABFGFMNBKDO;

	[IteratorStateMachine(typeof(KLGJFGFFIGN))]
	private IEnumerator PODAPHOCJIE(float LDFDKFBCNIF, Transform GIANBBJADPH, int JFDBEBMJNEE)
	{
		//yield-return decompiler failed: Could not find currentField
		return new KLGJFGFFIGN(0)
		{
			_003C_003E4__this = this,
			delay = LDFDKFBCNIF,
			t = GIANBBJADPH,
			index = JFDBEBMJNEE
		};
	}

	private void MKJHNEKBBLC()
	{
		EMJMLPBJAPD CS_0024_003C_003E8__locals4 = new EMJMLPBJAPD();
		if (KPHLOFFFHHF.Count == 0)
		{
			foreach (RectTransform item in ParentNode)
			{
				KPHLOFFFHHF.Add(item);
			}
		}
		CS_0024_003C_003E8__locals4.isHorizontal = false;
		if (CLKEKKAJDIG)
		{
			CS_0024_003C_003E8__locals4.isHorizontal = KBANMGKGBIL.EBIJOMFBNKF;
		}
		else if (KPHLOFFFHHF.Count > 2)
		{
			CS_0024_003C_003E8__locals4.isHorizontal = Math.Abs(KPHLOFFFHHF.get_Item(0).anchoredPosition.x - KPHLOFFFHHF.get_Item(1).anchoredPosition.x) < NCKFJNCCDBE;
		}
		KPHLOFFFHHF.Sort((RectTransform a, RectTransform b) => CS_0024_003C_003E8__locals4.isHorizontal ? a.anchoredPosition.x.CompareTo(b.anchoredPosition.x) : b.anchoredPosition.y.CompareTo(a.anchoredPosition.y));
	}

	protected void OnEnable()
	{
		KBANMGKGBIL = GetComponentInParent<GPMMKEIEHNJ>();
		CLKEKKAJDIG = KBANMGKGBIL != null;
		KPHLOFFFHHF.Clear();
		int num = 0;
		if (ParentNode == null)
		{
			ParentNode = base.transform;
		}
		MKJHNEKBBLC();
		foreach (RectTransform item in KPHLOFFFHHF)
		{
			Transform transform = item.Find(FindName);
			if (transform != null)
			{
				transform.gameObject.SetActive(value: false);
				float lDFDKFBCNIF = firstDelay + (float)num * nextItemFadeIn;
				StartCoroutine(PODAPHOCJIE(lDFDKFBCNIF, transform, num));
				num++;
			}
		}
	}

	public void NFJLLNCJIPI()
	{
		if (!gameObject.activeInHierarchy)
		{
			UnityEngine.Debug.LogError($"{gameObject}失活情况下无法启动协程，本次调用容错跳过！", gameObject);
			return;
		}
		int num = 0;
		if (ParentNode == null)
		{
			ParentNode = base.transform;
		}
		foreach (Transform item in ParentNode)
		{
			Transform transform = item.Find(FindName);
			if (transform != null)
			{
				transform.gameObject.SetActive(value: false);
				float lDFDKFBCNIF = firstDelay + (float)num * nextItemFadeIn;
				StartCoroutine(PODAPHOCJIE(lDFDKFBCNIF, transform, num));
				num++;
			}
		}
	}
}
