using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleMainMenuDormitoryBG : UIModule, ICriWareMovieManager
{
	private const string ONCLICK_ADD1 = "onclick_add1";

	private const string ONCLICK_ADD2 = "onclick_add2";

	private const string ONCLICK_ADD3 = "onclick_add3";

	private const string ONCLICK_ADD4 = "onclick_add4";

	private const string ONCLICK_ADD5 = "onclick_add5";

	private const string ONCLICK_PLAY1 = "onclick_play1";

	private const string ONCLICK_PLAY2 = "onclick_play2";

	private const string ONCLICK_PLAY3 = "onclick_play3";

	private const string ONCLICK_PLAY4 = "onclick_play4";

	private const string ONCLICK_PLAY5 = "onclick_play5";

	private const string ONCLICK_LOOP = "onclick_loop";

	private const string ACTIVE_BG_IMG = "active_bg_img";

	private const string ONCLICK_INTERACTIVE1_BTN = "onclick_interactive1Btn";

	private const string ONCLICK_INTERACTIVE2_BTN = "onclick_interactive2Btn";

	private const string ONCLICK_INTERACTIVE3_BTN = "onclick_interactive3Btn";

	private const string ACTIVE_INTERACTIVE = "active_interactive";

	private LButtonBinderWrap<UnityAction> m_onclickAdd1;

	private LButtonBinderWrap<UnityAction> m_onclickAdd2;

	private LButtonBinderWrap<UnityAction> m_onclickAdd3;

	private LButtonBinderWrap<UnityAction> m_onclickAdd4;

	private LButtonBinderWrap<UnityAction> m_onclickAdd5;

	private LButtonBinderWrap<UnityAction> m_onclickPlay1;

	private LButtonBinderWrap<UnityAction> m_onclickPlay2;

	private LButtonBinderWrap<UnityAction> m_onclickPlay3;

	private LButtonBinderWrap<UnityAction> m_onclickPlay4;

	private LButtonBinderWrap<UnityAction> m_onclickPlay5;

	private LButtonBinderWrap<UnityAction> m_onclickLoop;

	private GameObjectBinderWrapBool m_activeBgImg;

	private LButtonBinderWrap<UnityAction> m_onclickInteractive1Btn;

	private LButtonBinderWrap<UnityAction> m_onclickInteractive2Btn;

	private LButtonBinderWrap<UnityAction> m_onclickInteractive3Btn;

	private GameObjectBinderWrapBool m_activeInteractive;

	private const string RECT_VIDEO_ITEM_ROOT = "rect_video_item_root";

	private const string RECT_VIDEO_ITEM = "rect_video_item";

	private RectTransform m_rectVideoItemRoot;

	private RectTransform m_rectVideoItem;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectVideoItemRoot = bind.GetComponent<RectTransform>("rect_video_item_root");
		m_rectVideoItem = bind.GetComponent<RectTransform>("rect_video_item");
		m_onclickAdd1 = new LButtonBinderWrap<UnityAction>("onclick_add1", bind);
		m_onclickAdd2 = new LButtonBinderWrap<UnityAction>("onclick_add2", bind);
		m_onclickAdd3 = new LButtonBinderWrap<UnityAction>("onclick_add3", bind);
		m_onclickAdd4 = new LButtonBinderWrap<UnityAction>("onclick_add4", bind);
		m_onclickAdd5 = new LButtonBinderWrap<UnityAction>("onclick_add5", bind);
		m_onclickPlay1 = new LButtonBinderWrap<UnityAction>("onclick_play1", bind);
		m_onclickPlay2 = new LButtonBinderWrap<UnityAction>("onclick_play2", bind);
		m_onclickPlay3 = new LButtonBinderWrap<UnityAction>("onclick_play3", bind);
		m_onclickPlay4 = new LButtonBinderWrap<UnityAction>("onclick_play4", bind);
		m_onclickPlay5 = new LButtonBinderWrap<UnityAction>("onclick_play5", bind);
		m_onclickLoop = new LButtonBinderWrap<UnityAction>("onclick_loop", bind);
		m_activeBgImg = new GameObjectBinderWrapBool("active_bg_img", bind);
		m_onclickInteractive1Btn = new LButtonBinderWrap<UnityAction>("onclick_interactive1Btn", bind);
		m_onclickInteractive2Btn = new LButtonBinderWrap<UnityAction>("onclick_interactive2Btn", bind);
		m_onclickInteractive3Btn = new LButtonBinderWrap<UnityAction>("onclick_interactive3Btn", bind);
		m_activeInteractive = new GameObjectBinderWrapBool("active_interactive", bind);
	}

	public override void Created()
	{
	}

	public void OnMoviePlayEnd(int movieId)
	{
	}
}
