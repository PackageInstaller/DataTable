using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellChangeBg : UIModule
{
	private const string IMG_BG = "img_bg";

	private const string GO_SELECT = "go_select";

	private const string ON_CLICK_BG = "onClick_bg";

	private LImageBinderWrap<string> m_imgBg;

	private GameObjectBinderWrapBool m_goSelect;

	private LButtonBinderWrap<UnityAction> m_onClickBg;

	private UnityAction<int> m_onClickCallback;

	private int m_bgId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgBg = new LImageBinderWrap<string>("img_bg", bind);
		m_goSelect = new GameObjectBinderWrapBool("go_select", bind);
		m_onClickBg = new LButtonBinderWrap<UnityAction>("onClick_bg", bind);
	}

	public override void Created()
	{
		m_onClickBg.Add = OnClickBg;
	}

	private void OnClickBg()
	{
		m_onClickCallback?.Invoke(m_bgId);
	}

	public void SetClickCallback(UnityAction<int> callback)
	{
		m_onClickCallback = callback;
	}

	public void SetData(int index, int bgId)
	{
		m_bgId = bgId;
		TDClothingWardrobeScene data = TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(bgId);
		m_imgBg.Value = data.icon;
	}

	public void SetSelect(bool select)
	{
		m_goSelect.Value = select;
	}
}
