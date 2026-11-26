using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellPetSkinItem : UIModule
{
	protected const string GO_NODE_GET = "goNodeGet";

	protected const string IMG_PET_SKIN = "imgPetSkin";

	protected const string GO_LOCK = "goLock";

	protected const string ON_CLICK_SKIN = "onClickSkin";

	protected const string REDDOT = "reddot";

	protected GameObjectBinderWrapBool m_goNodeGet;

	protected LImageBinderWrap<string> m_imgPetSkin;

	protected GameObjectBinderWrapBool m_goLock;

	protected LButtonBinderWrap<UnityAction> m_onClickSkin;

	protected GameObjectBinderWrapBool m_reddot;

	protected const string ANIM = "anim";

	protected Animation m_anim;

	private const string ANIM_SELECT = "anim_petskinitem_select";

	private const string ANIM_NO_SELECT = "anim_petskinitem_noselect";

	private const float SELECTED_ALPHA = 1f;

	private const float UNSELECTED_ALPHA = 0.6f;

	private UnityAction m_clickAction;

	private bool m_hasRefresh;

	private CanvasGroup m_canvasGroup;

	public int SkinId { get; private set; }

	public bool IsSelected { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animation>("anim");
		m_goNodeGet = new GameObjectBinderWrapBool("goNodeGet", bind);
		m_imgPetSkin = new LImageBinderWrap<string>("imgPetSkin", bind);
		m_goLock = new GameObjectBinderWrapBool("goLock", bind);
		m_onClickSkin = new LButtonBinderWrap<UnityAction>("onClickSkin", bind);
		m_reddot = new GameObjectBinderWrapBool("reddot", bind);
	}

	public override void Created()
	{
		m_canvasGroup = gameObject.GetComponent<CanvasGroup>();
		if (m_canvasGroup == null)
		{
			m_canvasGroup = gameObject.AddComponent<CanvasGroup>();
		}
	}

	public void Refresh(int skinId, string iconPath, bool isOwned, bool isWearing, bool isSelected, bool showRedDot, UnityAction clickAction)
	{
		bool playAnim = ((!m_hasRefresh) ? isSelected : (IsSelected != isSelected));
		SkinId = skinId;
		IsSelected = isSelected;
		m_hasRefresh = true;
		m_imgPetSkin.Value = iconPath;
		m_goLock.Value = !isOwned;
		m_goNodeGet.Value = isWearing;
		m_reddot.Value = showRedDot;
		RefreshSelectedState(playAnim);
		if (m_clickAction != null)
		{
			m_onClickSkin.Remove = m_clickAction;
		}
		m_clickAction = clickAction;
		if (m_clickAction != null)
		{
			m_onClickSkin.Add = m_clickAction;
		}
	}

	private void RefreshSelectedState(bool playAnim)
	{
		if (playAnim && m_anim != null)
		{
			m_anim.Stop();
			m_anim.Play(IsSelected ? "anim_petskinitem_select" : "anim_petskinitem_noselect");
		}
		if (m_canvasGroup != null)
		{
			m_canvasGroup.alpha = (IsSelected ? 1f : 0.6f);
		}
	}

	public void ReplaySelectedState()
	{
		RefreshSelectedState(IsSelected);
	}
}
