using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellWardrobeItem : UIModule
{
	private const string IMG_SKIN = "img_skin";

	private const string IMG_SKIN_OBJ = "img_skin_obj";

	private const string IMG_ICON = "img_icon";

	private const string GO_ICON = "go_icon";

	private const string IMG_ICON_RECT = "img_icon_rect";

	private const string ON_CLICK_ITEM = "onClick_item";

	private const string GO_LOCKED = "go_locked";

	private const string GO_SELECTED = "go_selected";

	private const string GO_EQUIPED = "go_equiped";

	private const string GO_USING = "go_using";

	private GameObjectBinderWrapBool m_skinObj;

	private LImageBinderWrap<string> m_imageSkin;

	private GameObjectBinderWrapBool m_imageObj;

	private LImageBinderWrap<string> m_imageIcon;

	private RectTransformBinderWrapVector3 m_imageRectScael;

	private LButtonBinderWrap<UnityAction> m_onClickItem;

	private GameObjectBinderWrapBool m_goLocked;

	private GameObjectBinderWrapBool m_goSelected;

	private GameObjectBinderWrapBool m_goEquiped;

	private GameObjectBinderWrapBool m_goUsing;

	private Animator m_animator;

	private Action<int> clickCb;

	private int m_index;

	private const string TIMER_APPEAR_ANIM = "appearAnim";

	public override void BindComponent()
	{
		base.BindComponent();
		m_skinObj = new GameObjectBinderWrapBool("img_skin_obj", bind);
		m_imageSkin = new LImageBinderWrap<string>("img_skin", bind);
		m_imageObj = new GameObjectBinderWrapBool("go_icon", bind);
		m_imageIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_imageRectScael = new RectTransformBinderWrapVector3("img_icon_rect", bind);
		m_goSelected = new GameObjectBinderWrapBool("go_selected", bind);
		m_onClickItem = new LButtonBinderWrap<UnityAction>("onClick_item", bind);
		m_goLocked = new GameObjectBinderWrapBool("go_locked", bind);
		m_goEquiped = new GameObjectBinderWrapBool("go_equiped", bind);
		m_goUsing = new GameObjectBinderWrapBool("go_using", bind);
		m_animator = bind.GetComponent<Animator>("animator");
	}

	public override void Created()
	{
		m_goLocked.Value = false;
		m_goEquiped.Value = false;
		m_onClickItem.Add = OnClickItem;
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
	}

	public void InitItem(int type, int index, int presetId, Action<int> onClicked)
	{
		m_index = index;
		TDColorFormula data = TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetData(presetId);
		if (type == 6 || type == 3 || type == 2)
		{
			m_imageObj.Value = true;
			m_skinObj.Value = false;
			if (data != null)
			{
				m_imageIcon.Value = data.icon[0];
			}
		}
		else
		{
			m_imageObj.Value = false;
			m_skinObj.Value = true;
			LImage component = bind.GetComponent<LImage>("img_skin");
			if (component != null && (bool)component)
			{
				ColorUtility.TryParseHtmlString(data.color1, out var color);
				component.color = color;
			}
		}
		clickCb = onClicked;
		SetScale(type);
		SetSelect(isSelect: false);
		SetIsUsing(isUsing: false);
		SetIsTryOn(isTryOn: false);
		SetIsFlip(type == 3);
		PlayAppearAnim(m_index);
	}

	public void SetScale(int type)
	{
		if (type == 3)
		{
			m_imageRectScael.Value = new Vector3(0.7f, 0.7f, 1f);
		}
		else
		{
			m_imageRectScael.Value = new Vector3(1f, 1f, 1f);
		}
	}

	public void SetSelect(bool isSelect)
	{
		m_goSelected.Value = isSelect;
	}

	public void SetIsUsing(bool isUsing)
	{
		m_goUsing.Value = isUsing;
	}

	public void SetIsTryOn(bool isTryOn)
	{
		m_goEquiped.Value = isTryOn;
	}

	public void SetIsFlip(bool isFlip)
	{
		bind.GetComponent<LImage>("img_icon").flipHorizontal = isFlip;
	}

	private void OnClickItem()
	{
		clickCb?.Invoke(m_index);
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
		index++;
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
}
