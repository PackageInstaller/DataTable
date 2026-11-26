using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellClothesItem : UIModule
{
	private const string IMG_ICON = "img_icon";

	private const string GO_EQUIPED = "go_equiped";

	private const string GO_SELECTED = "go_selected";

	private const string GO_CLICKED = "go_clicked";

	private const string ON_CLICK_ITEM = "onClick_item";

	private const string GO_LOCKED = "go_locked";

	private LImageBinderWrap<string> m_imgIcon;

	private GameObjectBinderWrapBool m_goEquiped;

	private GameObjectBinderWrapBool m_goSelected;

	private GameObjectBinderWrapBool m_goClicked;

	private LButtonBinderWrap<UnityAction> m_onClickItem;

	private GameObjectBinderWrapBool m_goLocked;

	private const string TIMER_APPEAR_ANIM = "appearAnim";

	private CellClothesItemParams m_Data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_goEquiped = new GameObjectBinderWrapBool("go_equiped", bind);
		m_goSelected = new GameObjectBinderWrapBool("go_selected", bind);
		m_goClicked = new GameObjectBinderWrapBool("go_clicked", bind);
		m_onClickItem = new LButtonBinderWrap<UnityAction>("onClick_item", bind);
		m_goLocked = new GameObjectBinderWrapBool("go_locked", bind);
	}

	public override void Created()
	{
		m_onClickItem.Add = OnClickItem;
	}

	private void OnClickItem()
	{
		if (parent is PageCustomClothes pageCustomClothes)
		{
			pageCustomClothes.OnClothesItemClick(m_Data);
		}
	}

	public void SetData(CellClothesItemParams data)
	{
		m_Data = data;
		m_imgIcon.Value = data.iconPath;
		m_goClicked.Value = data.isClicked;
		m_goSelected.Value = data.isSelected;
		m_goEquiped.Value = data.isEquipped;
		m_goLocked.Value = !data.isUnlocked;
		if (data.appearAnimIndex >= 0)
		{
			PlayAppearAnim(data.appearAnimIndex);
			data.appearAnimIndex = -1;
		}
		else
		{
			ResetAppearState();
		}
	}

	private void PlayAppearAnim(int index)
	{
		StopTimer("appearAnim");
		GameObject gameObject = base.gameObject;
		CanvasGroup canvasGroup = gameObject.GetComponent<CanvasGroup>();
		if (canvasGroup == null)
		{
			canvasGroup = gameObject.AddComponent<CanvasGroup>();
		}
		canvasGroup.alpha = 0f;
		float delayTime = (float)index * 0.04f;
		Animator animator = gameObject.GetComponent<Animator>();
		if (animator != null)
		{
			NewOrResetTimer("appearAnim", (float _) =>
			{
				canvasGroup.alpha = 1f;
				animator.Play("Show", -1, 0f);
			}, delayTime);
		}
		else
		{
			canvasGroup.alpha = 1f;
		}
	}

	private void ResetAppearState()
	{
		StopTimer("appearAnim");
		CanvasGroup component = gameObject.GetComponent<CanvasGroup>();
		if (component != null)
		{
			component.alpha = 1f;
		}
	}
}
