using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class TweenPlay : TweenMono
{
	public enum KGHNHLPPFKG
	{
		激活模式,
		运行模式,
		脚本模式
	}

	public enum OAGPFHOABLL
	{
		PositionXLocal = 0,
		PositionYLocal = 1,
		PositionZLocal = 2,
		Alpha = 3,
		SizeData = 10,
		Rotation = 20,
		PositionLocal = 21,
		PositionWorld = 22,
		Scale = 23,
		Color = 30
	}

	[CompilerGenerated]
	private sealed class FNALMHLOAPL : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TweenPlay _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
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
				if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public FNALMHLOAPL(int _003C_003E1__state)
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
			TweenPlay tweenPlay = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				tweenPlay.LCCDDKLMOKF();
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				tweenPlay.KPMCJDCJOKB();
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

	public KGHNHLPPFKG currentMode;

	public LoopType loopType;

	public int loopTime = 1;

	public float fromOne;

	public float toOne = 1f;

	public Vector2 fromTwo = Vector2.zero;

	public Vector2 toTwo = Vector2.one;

	public Vector3 fromThree = Vector3.zero;

	public Vector3 toThree = Vector3.one;

	public Color fromColor = Color.white;

	public Color toColor = Color.white;

	public OAGPFHOABLL currentTweenMode;

	public int ChooseMode;

	public bool useChild;

	public List<GameObject> playObject = new List<GameObject>();

	public GameObject addObject;

	public Action StartHandle;

	public Action EndHandle;

	private Dictionary<Image, float> IILFDLDNOJD = new Dictionary<Image, float>();

	private void ONFFGKHEOIM()
	{
		if (!isActiveAndEnabled)
		{
			return;
		}
		for (int i = 0; i < playObject.Count; i++)
		{
			TweenPlay[] components = playObject.get_Item(i).GetComponents<TweenPlay>();
			for (int j = 0; j < components.Length; j++)
			{
				components[j].BGKKAPLEPJK();
			}
		}
	}

	protected override void ILLIIPANEOH()
	{
		StopAllCoroutines();
		transform.DOKill();
	}

	public void BGKKAPLEPJK()
	{
		if (currentMode == KGHNHLPPFKG.脚本模式 && gameObject.activeInHierarchy)
		{
			transform.DOKill();
			StartCoroutine(LCNFEMFILDD());
		}
	}

	public void PNNOLGBHMCH()
	{
		RectTransform component = GetComponent<RectTransform>();
		Image component2 = GetComponent<Image>();
		Text component3 = GetComponent<Text>();
		switch (currentTweenMode)
		{
		case OAGPFHOABLL.PositionXLocal:
			toOne = transform.localPosition.x;
			break;
		case OAGPFHOABLL.PositionYLocal:
			toOne = transform.localPosition.y;
			break;
		case OAGPFHOABLL.PositionZLocal:
			toOne = transform.localPosition.z;
			break;
		case OAGPFHOABLL.Alpha:
			if (component2 != null)
			{
				toOne = component2.color.a;
			}
			if (component3 != null)
			{
				toOne = component3.color.a;
			}
			break;
		case OAGPFHOABLL.SizeData:
			if (component != null)
			{
				toTwo = component.sizeDelta;
			}
			break;
		case OAGPFHOABLL.PositionWorld:
			toThree = transform.position;
			break;
		case OAGPFHOABLL.PositionLocal:
			if (component != null)
			{
				toThree = component.anchoredPosition3D;
			}
			else
			{
				toThree = transform.localPosition;
			}
			break;
		case OAGPFHOABLL.Rotation:
			toThree = transform.rotation.eulerAngles;
			break;
		case OAGPFHOABLL.Scale:
			toThree = transform.localScale;
			break;
		case OAGPFHOABLL.Color:
			if (component2 != null)
			{
				toColor = component2.color;
			}
			if (component3 != null)
			{
				toColor = component3.color;
			}
			break;
		}
	}

	[IteratorStateMachine(typeof(FNALMHLOAPL))]
	private IEnumerator LCNFEMFILDD()
	{
		//yield-return decompiler failed: Could not find currentField
		return new FNALMHLOAPL(0)
		{
			_003C_003E4__this = this
		};
	}

	private void KKJLIOEHFJO()
	{
		if (StartHandle != null)
		{
			StartHandle();
		}
	}

	public override void PADJHECFOCO()
	{
		if (currentMode == KGHNHLPPFKG.运行模式)
		{
			StartCoroutine(LCNFEMFILDD());
		}
	}

	public void LCCDDKLMOKF()
	{
		RectTransform component = GetComponent<RectTransform>();
		Image component2 = GetComponent<Image>();
		Text component3 = GetComponent<Text>();
		switch (currentTweenMode)
		{
		case OAGPFHOABLL.PositionXLocal:
			transform.localPosition = new Vector3(fromOne, transform.localPosition.y, transform.localPosition.z);
			break;
		case OAGPFHOABLL.PositionYLocal:
			transform.localPosition = new Vector3(transform.localPosition.x, fromOne, transform.localPosition.z);
			break;
		case OAGPFHOABLL.PositionZLocal:
			transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, fromOne);
			break;
		case OAGPFHOABLL.Alpha:
		{
			if (component2 != null)
			{
				Color color = component2.color;
				component2.color = new Color(color.r, color.g, color.b, color.a * fromOne);
			}
			if (component3 != null)
			{
				Color color2 = component3.color;
				component3.color = new Color(color2.r, color2.g, color2.b, color2.a * fromOne);
			}
			if (!useChild)
			{
				break;
			}
			Image[] componentsInChildren3 = transform.GetComponentsInChildren<Image>(includeInactive: true);
			for (int k = 0; k < componentsInChildren3.Length; k++)
			{
				Color color3 = componentsInChildren3[k].color;
				componentsInChildren3[k].color = new Color(color3.r, color3.g, color3.b, color3.a * fromOne);
				if (!IILFDLDNOJD.ContainsKey(componentsInChildren3[k]))
				{
					IILFDLDNOJD.Add(componentsInChildren3[k], color3.a);
				}
			}
			Text[] componentsInChildren4 = transform.GetComponentsInChildren<Text>(includeInactive: true);
			for (int l = 0; l < componentsInChildren4.Length; l++)
			{
				Color color4 = componentsInChildren4[l].color;
				componentsInChildren4[l].color = new Color(color4.r, color4.g, color4.b, fromOne);
			}
			break;
		}
		case OAGPFHOABLL.SizeData:
			if (component != null)
			{
				component.sizeDelta = fromTwo;
			}
			break;
		case OAGPFHOABLL.PositionWorld:
			transform.position = toThree;
			break;
		case OAGPFHOABLL.PositionLocal:
			if (component != null)
			{
				component.anchoredPosition3D = fromThree;
			}
			else
			{
				transform.localPosition = fromThree;
			}
			break;
		case OAGPFHOABLL.Rotation:
			transform.rotation = Quaternion.Euler(fromThree.x, fromThree.y, fromThree.z);
			break;
		case OAGPFHOABLL.Scale:
			transform.localScale = fromThree;
			break;
		case OAGPFHOABLL.Color:
			if (component2 != null)
			{
				component2.color = fromColor;
			}
			if (component3 != null)
			{
				component3.color = fromColor;
			}
			if (useChild)
			{
				Image[] componentsInChildren = transform.GetComponentsInChildren<Image>(includeInactive: true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].color = fromColor;
				}
				Text[] componentsInChildren2 = transform.GetComponentsInChildren<Text>(includeInactive: true);
				for (int j = 0; j < componentsInChildren2.Length; j++)
				{
					componentsInChildren2[j].color = fromColor;
				}
			}
			break;
		}
	}

	public void PKOMPAEOIFN()
	{
		RectTransform component = GetComponent<RectTransform>();
		Image component2 = GetComponent<Image>();
		Text component3 = GetComponent<Text>();
		switch (currentTweenMode)
		{
		case OAGPFHOABLL.PositionXLocal:
			fromOne = transform.localPosition.x;
			break;
		case OAGPFHOABLL.PositionYLocal:
			fromOne = transform.localPosition.y;
			break;
		case OAGPFHOABLL.PositionZLocal:
			fromOne = transform.localPosition.z;
			break;
		case OAGPFHOABLL.Alpha:
			if (component2 != null)
			{
				fromOne = component2.color.a;
			}
			if (component3 != null)
			{
				fromOne = component3.color.a;
			}
			break;
		case OAGPFHOABLL.SizeData:
			if (component != null)
			{
				fromTwo = component.sizeDelta;
			}
			break;
		case OAGPFHOABLL.PositionWorld:
			fromThree = transform.position;
			break;
		case OAGPFHOABLL.PositionLocal:
			if (component != null)
			{
				fromThree = component.anchoredPosition3D;
			}
			else
			{
				fromThree = transform.localPosition;
			}
			break;
		case OAGPFHOABLL.Rotation:
			fromThree = transform.rotation.eulerAngles;
			break;
		case OAGPFHOABLL.Scale:
			fromThree = transform.localScale;
			break;
		case OAGPFHOABLL.Color:
			if (component2 != null)
			{
				fromColor = component2.color;
			}
			if (component3 != null)
			{
				fromColor = component3.color;
			}
			break;
		}
	}

	public override void ANGLPNEHDMB()
	{
	}

	public override void OFCHJEBIIKP()
	{
	}

	public override void HBGHGKJEBNF()
	{
	}

	private void KPMCJDCJOKB()
	{
		RectTransform component = GetComponent<RectTransform>();
		Image component2 = GetComponent<Image>();
		Text component3 = GetComponent<Text>();
		switch (currentTweenMode)
		{
		case OAGPFHOABLL.PositionXLocal:
			transform.localPosition = new Vector3(fromOne, transform.localPosition.y, transform.localPosition.z);
			transform.DOLocalMoveX(toOne, duration).SetDelay(delay).SetLoops(loopTime, loopType)
				.SetEase(easeType)
				.Play()
				.OnStart(KKJLIOEHFJO)
				.OnComplete(GIPFCEJHNBE);
			break;
		case OAGPFHOABLL.PositionYLocal:
			transform.localPosition = new Vector3(transform.localPosition.x, fromOne, transform.localPosition.z);
			transform.DOLocalMoveY(toOne, duration).SetDelay(delay).SetLoops(loopTime, loopType)
				.SetEase(easeType)
				.Play()
				.OnStart(KKJLIOEHFJO)
				.OnComplete(GIPFCEJHNBE);
			break;
		case OAGPFHOABLL.PositionZLocal:
			transform.localPosition = new Vector3(transform.localPosition.x, fromOne, transform.localPosition.z);
			transform.DOLocalMoveZ(toOne, duration).SetDelay(delay).SetLoops(loopTime, loopType)
				.SetEase(easeType)
				.Play()
				.OnStart(KKJLIOEHFJO)
				.OnComplete(GIPFCEJHNBE);
			break;
		case OAGPFHOABLL.Alpha:
		{
			if (component2 != null)
			{
				Color color = component2.color;
				component2.color = new Color(color.r, color.g, color.b, fromOne);
				component2.DOFade(toOne, duration).SetDelay(delay).SetLoops(loopTime, loopType)
					.SetEase(easeType)
					.Play()
					.OnStart(KKJLIOEHFJO)
					.OnComplete(GIPFCEJHNBE);
			}
			if (component3 != null)
			{
				Color color2 = component3.color;
				component3.color = new Color(color2.r, color2.g, color2.b, fromOne);
				component3.DOFade(toOne, duration).SetDelay(delay).SetLoops(loopTime, loopType)
					.SetEase(easeType)
					.Play()
					.OnStart(KKJLIOEHFJO)
					.OnComplete(GIPFCEJHNBE);
			}
			if (!useChild)
			{
				break;
			}
			List<Image> list = new List<Image>(IILFDLDNOJD.Keys);
			for (int k = 0; k < list.Count; k++)
			{
				if (!(list.get_Item(k) == null))
				{
					Color color3 = list.get_Item(k).color;
					list.get_Item(k).color = new Color(color3.r, color3.g, color3.b, color3.a * fromOne);
					list.get_Item(k).DOFade(IILFDLDNOJD.get_Item(list.get_Item(k)) * toOne, duration).SetDelay(delay)
						.SetLoops(loopTime, loopType)
						.SetEase(easeType)
						.Play();
				}
			}
			Text[] componentsInChildren3 = transform.GetComponentsInChildren<Text>(includeInactive: true);
			for (int l = 0; l < componentsInChildren3.Length; l++)
			{
				Color color4 = componentsInChildren3[l].color;
				componentsInChildren3[l].color = new Color(color4.r, color4.g, color4.b, fromOne);
				componentsInChildren3[l].DOFade(toOne, duration).SetDelay(delay).SetLoops(loopTime, loopType)
					.SetEase(easeType)
					.Play();
			}
			break;
		}
		case OAGPFHOABLL.SizeData:
			if (component != null)
			{
				component.sizeDelta = fromTwo;
				component.DOSizeDelta(toTwo, duration).SetDelay(delay).SetLoops(loopTime, loopType)
					.SetEase(easeType)
					.Play()
					.OnStart(KKJLIOEHFJO)
					.OnComplete(GIPFCEJHNBE);
			}
			break;
		case OAGPFHOABLL.PositionWorld:
			transform.position = fromThree;
			transform.DOMove(toThree, duration).SetDelay(delay).SetLoops(loopTime, loopType)
				.SetEase(easeType)
				.Play()
				.OnStart(KKJLIOEHFJO)
				.OnComplete(GIPFCEJHNBE);
			break;
		case OAGPFHOABLL.PositionLocal:
			if (component != null)
			{
				component.anchoredPosition3D = fromThree;
				component.DOAnchorPos3D(toThree, duration).SetDelay(delay).SetLoops(loopTime, loopType)
					.SetEase(easeType)
					.Play()
					.OnStart(KKJLIOEHFJO)
					.OnComplete(GIPFCEJHNBE);
			}
			else
			{
				transform.localPosition = fromThree;
				transform.DOLocalMove(toThree, duration).SetDelay(delay).SetLoops(loopTime, loopType)
					.SetEase(easeType)
					.Play()
					.OnStart(KKJLIOEHFJO)
					.OnComplete(GIPFCEJHNBE);
			}
			break;
		case OAGPFHOABLL.Rotation:
			transform.rotation = Quaternion.Euler(fromThree.x, fromThree.y, fromThree.z);
			transform.DORotate(toThree, duration).SetDelay(delay).SetLoops(loopTime, loopType)
				.SetEase(easeType)
				.Play()
				.OnStart(KKJLIOEHFJO)
				.OnComplete(GIPFCEJHNBE);
			break;
		case OAGPFHOABLL.Scale:
			transform.localScale = fromThree;
			transform.DOScale(toThree, duration).SetDelay(delay).SetLoops(loopTime, loopType)
				.SetEase(easeType)
				.Play()
				.OnStart(KKJLIOEHFJO)
				.OnComplete(GIPFCEJHNBE);
			break;
		case OAGPFHOABLL.Color:
			if (component2 != null)
			{
				component2.color = fromColor;
				component2.DOColor(toColor, duration).SetDelay(delay).SetLoops(loopTime, loopType)
					.SetEase(easeType)
					.Play()
					.OnStart(KKJLIOEHFJO)
					.OnComplete(GIPFCEJHNBE);
			}
			if (component3 != null)
			{
				component3.color = fromColor;
				component3.DOColor(toColor, duration).SetDelay(delay).SetLoops(loopTime, loopType)
					.SetEase(easeType)
					.Play()
					.OnStart(KKJLIOEHFJO)
					.OnComplete(GIPFCEJHNBE);
			}
			if (useChild)
			{
				Image[] componentsInChildren = transform.GetComponentsInChildren<Image>(includeInactive: true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].color = fromColor;
					componentsInChildren[i].DOColor(toColor, duration).SetDelay(delay).SetLoops(loopTime, loopType)
						.SetEase(easeType)
						.Play();
				}
				Text[] componentsInChildren2 = transform.GetComponentsInChildren<Text>(includeInactive: true);
				for (int j = 0; j < componentsInChildren2.Length; j++)
				{
					componentsInChildren2[j].color = fromColor;
					componentsInChildren2[j].DOColor(toColor, duration).SetDelay(delay).SetLoops(loopTime, loopType)
						.SetEase(easeType)
						.Play();
				}
			}
			break;
		}
	}

	private void GIPFCEJHNBE()
	{
		ONFFGKHEOIM();
		if (EndHandle != null)
		{
			EndHandle();
		}
	}
}
