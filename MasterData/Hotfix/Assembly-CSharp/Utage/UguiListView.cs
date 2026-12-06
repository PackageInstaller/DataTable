using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/Lib/UI/UguiListView")]
[RequireComponent(typeof(ScrollRect))]
public class UguiListView : MonoBehaviour
{
	public enum Type
	{
		Horizontal,
		Vertical
	}

	[CompilerGenerated]
	private sealed class _003CApplyScrollPosition_003Ed__41 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UguiListView _003C_003E4__this;

		public float verticalPos;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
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
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		[DebuggerHidden]
		public _003CApplyScrollPosition_003Ed__41(int _003C_003E1__state)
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
			UguiListView uguiListView = _003C_003E4__this;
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
				LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)uguiListView.ScrollRect.transform);
				uguiListView.ScrollRect.verticalNormalizedPosition = verticalPos;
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
	private Type scrollType;

	[SerializeField]
	private GameObject itemPrefab;

	[NonSerialized]
	private RectTransform content;

	[SerializeField]
	private bool isStopScroolWithAllInnner = true;

	[SerializeField]
	private bool isAutoCenteringOnRepostion;

	private UguiAlignGroup positionGroup;

	private ScrollRect scrollRect;

	private RectTransform scrollRectTransform;

	[SerializeField]
	private GameObject minArrow;

	[SerializeField]
	private GameObject maxArrow;

	private List<GameObject> items = new List<GameObject>();

	public Type ScrollType => scrollType;

	public GameObject ItemPrefab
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

	public RectTransform Content
	{
		get
		{
			if (content == null)
			{
				content = ScrollRect.content;
			}
			return content;
		}
	}

	public bool IsStopScroolWithAllInnner => isStopScroolWithAllInnner;

	public bool IsAutoCenteringOnRepostion => isAutoCenteringOnRepostion;

	public UguiAlignGroup PositionGroup
	{
		get
		{
			if (positionGroup == null)
			{
				positionGroup = Content.GetComponent<UguiAlignGroup>();
			}
			return positionGroup;
		}
	}

	public ScrollRect ScrollRect => LHNGKALMHLN.MCJFCCOOKJM(this, ref scrollRect);

	public RectTransform ScrollRectTransform
	{
		get
		{
			if (scrollRectTransform == null)
			{
				scrollRectTransform = ScrollRect.GetComponent<RectTransform>();
			}
			return scrollRectTransform;
		}
	}

	public GameObject MinArrow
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

	public GameObject MaxArrow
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

	public List<GameObject> Items => items;

	public virtual void CreateItems(int itemNum, Action<GameObject, int> callbackCreateItem)
	{
		ClearItems();
		for (int i = 0; i < itemNum; i++)
		{
			GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("AVG/" + ItemPrefab.name + ".prefab");
			gameObject.transform.SetParent(Content);
			gameObject.transform.localScale = Vector3.one;
			items.Add(gameObject);
			callbackCreateItem?.Invoke(gameObject, i);
		}
		Reposition();
	}

	public void AddItems(List<GameObject> items)
	{
		foreach (GameObject item in items)
		{
			LHNGKALMHLN.LNILLCFJMOJ(Content, item);
		}
	}

	public void Reposition()
	{
		Content.anchoredPosition = Vector2.zero;
		ScrollRect.velocity = Vector2.zero;
		if (PositionGroup != null)
		{
			PositionGroup.Reposition();
		}
		bool flag = IsContentInnerScrollRect() && IsStopScroolWithAllInnner;
		switch (ScrollType)
		{
		case Type.Horizontal:
			ScrollRect.horizontal = !flag;
			ScrollRect.vertical = false;
			if (isAutoCenteringOnRepostion)
			{
				if (flag)
				{
					float x = (ScrollRectTransform.sizeDelta.x - Content.sizeDelta.x) / 2f;
					Content.anchoredPosition = new Vector3(x, 0f, 0f);
				}
				else
				{
					ScrollRect.horizontalNormalizedPosition = 0.5f;
				}
			}
			break;
		case Type.Vertical:
			ScrollRect.horizontal = false;
			ScrollRect.vertical = !flag;
			if (isAutoCenteringOnRepostion)
			{
				if (flag)
				{
					float y = (0f - (ScrollRectTransform.sizeDelta.y - Content.sizeDelta.y)) / 2f;
					Content.anchoredPosition = new Vector3(0f, y, 0f);
				}
				else
				{
					ScrollRect.verticalNormalizedPosition = 0.5f;
				}
			}
			break;
		}
		ScrollRect.enabled = !flag;
	}

	public void ScrollToBottom()
	{
		StartCoroutine(ApplyScrollPosition(0f));
	}

	[IteratorStateMachine(typeof(_003CApplyScrollPosition_003Ed__41))]
	private IEnumerator ApplyScrollPosition(float verticalPos)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CApplyScrollPosition_003Ed__41(0)
		{
			_003C_003E4__this = this,
			verticalPos = verticalPos
		};
	}

	public virtual void ClearItems()
	{
		AdvUguiBacklog[] componentsInChildren = Content.GetComponentsInChildren<AdvUguiBacklog>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].Release();
		}
		items.Clear();
		LHNGKALMHLN.FEGOPPKBHKH(Content);
		ScrollRect.velocity = Vector2.zero;
	}

	private void Update()
	{
		RefreshArrow();
	}

	protected void RefreshArrow()
	{
		if (IsContentInnerScrollRect())
		{
			if (null != MinArrow)
			{
				MinArrow.SetActive(value: false);
			}
			if (null != MaxArrow)
			{
				MaxArrow.SetActive(value: false);
			}
			return;
		}
		switch (ScrollType)
		{
		case Type.Horizontal:
		{
			float verticalNormalizedPosition = ScrollRect.horizontalNormalizedPosition;
			if (null != MinArrow)
			{
				MinArrow.SetActive(verticalNormalizedPosition > 0f);
			}
			if (null != MaxArrow)
			{
				MaxArrow.SetActive(verticalNormalizedPosition < 1f);
			}
			break;
		}
		case Type.Vertical:
		{
			float verticalNormalizedPosition = ScrollRect.verticalNormalizedPosition;
			if (null != MinArrow)
			{
				MinArrow.SetActive(verticalNormalizedPosition < 1f);
			}
			if (null != MaxArrow)
			{
				MaxArrow.SetActive(verticalNormalizedPosition > 0f);
			}
			break;
		}
		}
	}

	private bool IsContentInnerScrollRect()
	{
		return ScrollType switch
		{
			Type.Horizontal => Content.rect.width <= ScrollRectTransform.rect.width, 
			Type.Vertical => Content.rect.height <= ScrollRectTransform.rect.height, 
			_ => false, 
		};
	}
}
