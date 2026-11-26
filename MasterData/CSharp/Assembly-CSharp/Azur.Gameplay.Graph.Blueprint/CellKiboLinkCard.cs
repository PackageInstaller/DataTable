using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.Graph.Blueprint;

[CSPage("cellKiboLinkCard")]
public class CellKiboLinkCard : UIModule
{
	private const string ON_CLICK = "onClick";

	private const string ON_POINTER_ENTER = "onPointerEnter";

	private const string ON_POINTER_EXIT = "onPointerExit";

	private const string OBJ_ACTIVE = "objActive";

	private const string RECT_POSITION = "rectPosition";

	private const string HINT_ACTIVE = "hintActive";

	private const string SPRITE = "sprite";

	private const string IMG_NONE_ACITVE = "imgNoneAcitve";

	private const string IMG_OWN_ACTIVE = "imgOwnActive";

	private const string HOVER_ACTIVE = "hoverActive";

	private const string SELECT_ACTIVE = "selectActive";

	private const string SPRITE_ACTIVE = "spriteActive";

	private const string CAN_RAYCAST = "canRaycast";

	private LButtonBinderWrap<UnityAction> m_onClick;

	private LButtonBinderWrap<UnityAction> m_onPointerEnter;

	private LButtonBinderWrap<UnityAction> m_onPointerExit;

	private GameObjectBinderWrapBool m_objActive;

	private RectTransformBinderWrapVector3 m_rectPosition;

	private GameObjectBinderWrapBool m_hintActive;

	private LImageBinderWrap<Sprite> m_sprite;

	private GameObjectBinderWrapBool m_imgNoneAcitve;

	private GameObjectBinderWrapBool m_imgOwnActive;

	private GameObjectBinderWrapBool m_hoverActive;

	private GameObjectBinderWrapBool m_selectActive;

	private GameObjectBinderWrapBool m_spriteActive;

	private LImageBinderWrapBool m_canRaycast;

	private const string ANIMATOR = "animator";

	private const string SPRITE_RECT = "spriteRect";

	private const string FX_DISAPPEAR = "fxDisappear";

	private const string REFRESH_ANIMATION = "refreshAnimation";

	private Animator m_animator;

	private RectTransform m_spriteRect;

	private ParticleSystem m_fxDisappear;

	private Animation m_refreshAnimation;

	private CardData m_CardData;

	[SerializeField]
	private SpriteRenderer _cardSpriteRenderer;

	private bool m_IsActive;

	private Vector3 m_OriginPos;

	public event Action<CellKiboLinkCard> OnCardClicked;

	public event Action<CellKiboLinkCard, EKiboLinkCardState> OnStateChanged;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animator = bind.GetComponent<Animator>("animator");
		m_spriteRect = bind.GetComponent<RectTransform>("spriteRect");
		m_fxDisappear = bind.GetComponent<ParticleSystem>("fxDisappear");
		m_refreshAnimation = bind.GetComponent<Animation>("refreshAnimation");
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_onPointerEnter = new LButtonBinderWrap<UnityAction>("onPointerEnter", bind);
		m_onPointerExit = new LButtonBinderWrap<UnityAction>("onPointerExit", bind);
		m_objActive = new GameObjectBinderWrapBool("objActive", bind);
		m_rectPosition = new RectTransformBinderWrapVector3("rectPosition", bind);
		m_hintActive = new GameObjectBinderWrapBool("hintActive", bind);
		m_sprite = new LImageBinderWrap<Sprite>("sprite", bind);
		m_imgNoneAcitve = new GameObjectBinderWrapBool("imgNoneAcitve", bind);
		m_imgOwnActive = new GameObjectBinderWrapBool("imgOwnActive", bind);
		m_hoverActive = new GameObjectBinderWrapBool("hoverActive", bind);
		m_selectActive = new GameObjectBinderWrapBool("selectActive", bind);
		m_spriteActive = new GameObjectBinderWrapBool("spriteActive", bind);
		m_canRaycast = new LImageBinderWrapBool("canRaycast", bind);
	}

	public CardData GetCardData()
	{
		return m_CardData;
	}

	public override void Created()
	{
		m_OriginPos = m_spriteRect.localPosition;
		RegisterEvents();
	}

	public override void Destroy()
	{
		UnregisterEvents();
		base.Destroy();
	}

	public void Initialize(CardData cardData, Sprite cardSprite = null, Vector2 offset = default(Vector2))
	{
		m_CardData = cardData;
		if (m_CardData == null)
		{
			MJLog.LogError("[连连看] CardData不能为空", ELogModule.Playable);
		}
		else if (m_CardData.IsRemoved())
		{
			SetPetSpriteActive(active: false);
			m_imgNoneAcitve.Value = false;
		}
		else
		{
			m_imgNoneAcitve.Value = true;
			SetCardSprite(cardSprite, offset);
			UpdateVisualState();
		}
	}

	private void RegisterEvents()
	{
		UnregisterEvents();
		m_onClick.Add = HandleScreenTouchClick;
		m_onPointerEnter.Add = OnMouseOver;
		m_onPointerExit.Add = OnMouseExit;
	}

	private void UnregisterEvents()
	{
		m_onClick.Remove = HandleScreenTouchClick;
		m_onPointerEnter.Remove = OnMouseOver;
		m_onPointerExit.Remove = OnMouseExit;
	}

	private void HandleScreenTouchClick()
	{
		if (m_CardData != null && m_CardData.CanBeSelected())
		{
			OnCardClicked?.Invoke(this);
		}
	}

	private void OnMouseOver()
	{
		if (!AppConfigManager.IsMobilePlatformForUI && m_CardData != null && m_CardData.CanBeSelected() && m_CardData.state == EKiboLinkCardState.Normal)
		{
			SetCardState(EKiboLinkCardState.Hover);
		}
	}

	private void OnMouseExit()
	{
		if (!AppConfigManager.IsMobilePlatformForUI && m_CardData != null && m_CardData.state == EKiboLinkCardState.Hover)
		{
			SetCardState(EKiboLinkCardState.Normal);
		}
	}

	public void UpdateVisualState()
	{
		if (m_CardData != null)
		{
			SetPetSpriteActive(m_CardData.state != EKiboLinkCardState.Removed);
			switch (m_CardData.state)
			{
			case EKiboLinkCardState.Normal:
				m_animator.SetBool("On", value: false);
				break;
			case EKiboLinkCardState.Removed:
				m_animator.SetBool("On", value: false);
				m_fxDisappear.Play();
				break;
			case EKiboLinkCardState.Selected:
				m_animator.SetBool("On", value: true);
				break;
			case EKiboLinkCardState.Hover:
			case EKiboLinkCardState.Matched:
				break;
			}
		}
	}

	public void SetCardState(EKiboLinkCardState newState)
	{
		if (m_CardData != null)
		{
			_ = m_CardData.state;
			m_CardData.state = newState;
			UpdateVisualState();
			OnStateChanged?.Invoke(this, newState);
		}
	}

	public void HideImmediate()
	{
		if (m_CardData != null)
		{
			m_CardData.state = EKiboLinkCardState.Removed;
			m_imgOwnActive.Value = false;
			m_spriteActive.Value = false;
			m_canRaycast.Value = false;
			m_imgNoneAcitve.Value = false;
			m_fxDisappear.gameObject.SetActive(value: false);
			m_IsActive = false;
			m_animator.SetBool("On", value: false);
		}
	}

	public void ShowHint()
	{
		m_hintActive.Value = true;
	}

	public void HideHint()
	{
		m_hintActive.Value = false;
	}

	private void SetPetSpriteActive(bool active)
	{
		if (m_IsActive ^ active)
		{
			m_imgOwnActive.Value = active;
			m_spriteActive.Value = active;
			m_canRaycast.Value = active;
			m_fxDisappear.gameObject.SetActive(!active);
		}
		m_IsActive = active;
	}

	private void ResetEffects()
	{
		m_hintActive.Value = false;
		m_hoverActive.Value = false;
		m_selectActive.Value = false;
	}

	public void SetCardSprite(Sprite sprite, Vector2 offset)
	{
		if (m_sprite.bindData.obj is LImage lImage)
		{
			lImage.SetSprite(sprite);
		}
		else
		{
			m_sprite.Value = sprite;
		}
		m_spriteRect.localPosition = m_OriginPos;
		m_spriteRect.localPosition += (Vector3)offset;
	}

	public void SetPosition(Vector3 position)
	{
		m_rectPosition.Value = position;
	}

	public void PlayRefreshHideAnim()
	{
		m_refreshAnimation.Play("anim_btn_minigame_cellKiboLinkCard_hide");
	}
}
