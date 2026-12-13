using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FestivalWordItemUIController : FestivalWordItemBaseUIController, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler
{
	private bool m_isPointDown;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	public event Action<FestivalWordItemUIController, PointerEventData> EventOnBeginDrag;

	public event Action<FestivalWordItemUIController, PointerEventData> EventOnEndDrag;

	public event Action<FestivalWordItemUIController, PointerEventData> EventOnDrag;

	public event Action<FestivalWordItemUIController, PointerEventData> EventOnDrop;

	public void UpdateNeedTextState()
	{
		m_panelState.SetToUIStateExtra("NeedText");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	protected override void ShowInternal()
	{
		base.ShowInternal();
		m_btn.interactable = false;
		m_valueText.text = m_count.ToString();
	}

	protected override void UpdateState()
	{
		m_panelState.SetToUIStateExtra(m_isGet ? "Normal" : "Grey");
	}

	public void OnBeginDrag(PointerEventData _1)
	{
		if (EventOnBeginDrag != null)
		{
			EventOnBeginDrag(this, _1);
		}
	}

	public void OnEndDrag(PointerEventData _1)
	{
		if (EventOnEndDrag != null)
		{
			EventOnEndDrag(this, _1);
		}
	}

	public void OnDrag(PointerEventData _1)
	{
		if (EventOnDrag != null)
		{
			EventOnDrag(this, _1);
		}
	}
}
