using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace AVG3DSystem;

[RequireComponent(typeof(ScrollRect))]
public class AVG3DUguiListView : MonoBehaviour
{
	public enum CNACKHMMLPI
	{
		Horizontal,
		Vertical
	}

	[CompilerGenerated]
	private sealed class NJEJNHIGKDJ : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AVG3DUguiListView _003C_003E4__this;

		public float verticalPos;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(short*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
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
				_ = *(short*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public NJEJNHIGKDJ(int _003C_003E1__state)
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
			AVG3DUguiListView aVG3DUguiListView = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)aVG3DUguiListView.JCDPLPCPPDA.transform);
				aVG3DUguiListView.JCDPLPCPPDA.verticalNormalizedPosition = verticalPos;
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

	[SerializeField]
	private CNACKHMMLPI scrollType;

	[SerializeField]
	private GameObject itemPrefab;

	[NonSerialized]
	private RectTransform FCMKJABEDAA;

	[SerializeField]
	private bool isStopScroolWithAllInnner = true;

	[SerializeField]
	private bool isAutoCenteringOnRepostion;

	private ScrollRect DGDEAALIDFK;

	private RectTransform NGCHFIGMBMO;

	[SerializeField]
	private GameObject minArrow;

	[SerializeField]
	private GameObject maxArrow;

	private List<ELBANEMMBKH> FJCKKPPFOEF = new List<ELBANEMMBKH>();

	public CNACKHMMLPI MKLDLMFGADA => scrollType;

	public GameObject IIHONMJGNGD
	{
		get
		{
			return itemPrefab;
		}
		set
		{
			itemPrefab = value;
		}
	}

	public RectTransform NGKDJOAJPGD
	{
		get
		{
			if (FCMKJABEDAA == null)
			{
				FCMKJABEDAA = JCDPLPCPPDA.content;
			}
			return FCMKJABEDAA;
		}
	}

	public bool PPLHPFEJGJB => isStopScroolWithAllInnner;

	public bool MDBNICCGPGM => isAutoCenteringOnRepostion;

	public ScrollRect JCDPLPCPPDA => JGEJNDODHIP.MCJFCCOOKJM(this, ref DGDEAALIDFK);

	public RectTransform HDPABIFBPMK
	{
		get
		{
			if (NGCHFIGMBMO == null)
			{
				NGCHFIGMBMO = JCDPLPCPPDA.GetComponent<RectTransform>();
			}
			return NGCHFIGMBMO;
		}
	}

	public GameObject HMJJIJCBDGA
	{
		get
		{
			return minArrow;
		}
		set
		{
			minArrow = value;
		}
	}

	public GameObject BIJHKNIPBCE
	{
		get
		{
			return maxArrow;
		}
		set
		{
			maxArrow = value;
		}
	}

	public List<ELBANEMMBKH> OLDCFFCHHMK => FJCKKPPFOEF;

	public void OKPBBFCEMIP(ScrollListChild FAALMOIFKAC, int KKNJLNOCKJM, Action<ELBANEMMBKH, int> DFPAOCPLPGP)
	{
		IBHCOAFOJMJ();
		for (int i = 0; i < KKNJLNOCKJM; i++)
		{
			Transform transform = FAALMOIFKAC.GHHMGPGKEBD();
			transform.KJKHOEOBEPE(JLDANEKNAAH: true);
			transform.SetParent(NGKDJOAJPGD, worldPositionStays: false);
			transform.localScale = Vector3.one;
			ELBANEMMBKH eLBANEMMBKH = new ELBANEMMBKH(transform);
			FJCKKPPFOEF.Add(eLBANEMMBKH);
			DFPAOCPLPGP?.Invoke(eLBANEMMBKH, i);
		}
		NJGEJIMLEOI();
	}

	[IteratorStateMachine(typeof(NJEJNHIGKDJ))]
	private IEnumerator JCGKMMGJNAJ(float FNBGILLNDFD)
	{
		//yield-return decompiler failed: Could not find currentField
		return new NJEJNHIGKDJ(0)
		{
			_003C_003E4__this = this,
			verticalPos = FNBGILLNDFD
		};
	}

	public void FLHBMKCNJBL(List<GameObject> FJCKKPPFOEF)
	{
		foreach (GameObject item in FJCKKPPFOEF)
		{
			JGEJNDODHIP.LNILLCFJMOJ(NGKDJOAJPGD, item);
		}
	}

	private void Update()
	{
		PBBLMHKOKBC();
	}

	public void IBHCOAFOJMJ()
	{
		foreach (ELBANEMMBKH item in FJCKKPPFOEF)
		{
			item.MHEEICBDOEE();
		}
		FJCKKPPFOEF.Clear();
		JGEJNDODHIP.FEGOPPKBHKH(NGKDJOAJPGD);
		JCDPLPCPPDA.velocity = Vector2.zero;
	}

	private void PBBLMHKOKBC()
	{
		if (NGOEDNGHNFJ())
		{
			if (null != HMJJIJCBDGA)
			{
				HMJJIJCBDGA.SetActive(value: false);
			}
			if (null != BIJHKNIPBCE)
			{
				BIJHKNIPBCE.SetActive(value: false);
			}
			return;
		}
		switch (MKLDLMFGADA)
		{
		case CNACKHMMLPI.Horizontal:
		{
			float verticalNormalizedPosition = JCDPLPCPPDA.horizontalNormalizedPosition;
			if (null != HMJJIJCBDGA)
			{
				HMJJIJCBDGA.SetActive(verticalNormalizedPosition > 0f);
			}
			if (null != BIJHKNIPBCE)
			{
				BIJHKNIPBCE.SetActive(verticalNormalizedPosition < 1f);
			}
			break;
		}
		case CNACKHMMLPI.Vertical:
		{
			float verticalNormalizedPosition = JCDPLPCPPDA.verticalNormalizedPosition;
			if (null != HMJJIJCBDGA)
			{
				HMJJIJCBDGA.SetActive(verticalNormalizedPosition < 1f);
			}
			if (null != BIJHKNIPBCE)
			{
				BIJHKNIPBCE.SetActive(verticalNormalizedPosition > 0f);
			}
			break;
		}
		}
	}

	public void NJGEJIMLEOI()
	{
		NGKDJOAJPGD.anchoredPosition = Vector2.zero;
		JCDPLPCPPDA.velocity = Vector2.zero;
		bool flag = NGOEDNGHNFJ() && PPLHPFEJGJB;
		switch (MKLDLMFGADA)
		{
		case CNACKHMMLPI.Horizontal:
			JCDPLPCPPDA.horizontal = !flag;
			JCDPLPCPPDA.vertical = false;
			if (isAutoCenteringOnRepostion)
			{
				if (flag)
				{
					float x = (HDPABIFBPMK.sizeDelta.x - NGKDJOAJPGD.sizeDelta.x) / 2f;
					NGKDJOAJPGD.anchoredPosition = new Vector3(x, 0f, 0f);
				}
				else
				{
					JCDPLPCPPDA.horizontalNormalizedPosition = 0.5f;
				}
			}
			break;
		case CNACKHMMLPI.Vertical:
			JCDPLPCPPDA.horizontal = false;
			JCDPLPCPPDA.vertical = !flag;
			if (isAutoCenteringOnRepostion)
			{
				if (flag)
				{
					float y = (0f - (HDPABIFBPMK.sizeDelta.y - NGKDJOAJPGD.sizeDelta.y)) / 2f;
					NGKDJOAJPGD.anchoredPosition = new Vector3(0f, y, 0f);
				}
				else
				{
					JCDPLPCPPDA.verticalNormalizedPosition = 0.5f;
				}
			}
			break;
		}
		JCDPLPCPPDA.enabled = !flag;
	}

	public void LMBDJDNOIFM()
	{
		StartCoroutine(JCGKMMGJNAJ(0f));
	}

	private bool NGOEDNGHNFJ()
	{
		return MKLDLMFGADA switch
		{
			CNACKHMMLPI.Horizontal => NGKDJOAJPGD.rect.width <= HDPABIFBPMK.rect.width, 
			CNACKHMMLPI.Vertical => NGKDJOAJPGD.rect.height <= HDPABIFBPMK.rect.height, 
			_ => false, 
		};
	}
}
