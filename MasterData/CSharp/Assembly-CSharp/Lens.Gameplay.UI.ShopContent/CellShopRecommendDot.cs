using Azur.Gameplay.UI;
using Lens.Framework;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.ShopContent;

public class CellShopRecommendDot : UIModule
{
	private const string ACTIVE_SELECT = "activeSelect";

	private const string ACTIVE_UN_SELECT = "activeUnSelect";

	private const string BTN_CLICK = "btnClick";

	private GameObjectBinderWrapBool m_activeSelect;

	private GameObjectBinderWrapBool m_activeUnSelect;

	private LButtonBinderWrap<UnityAction> m_btnClick;

	private int m_recommendId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeSelect = new GameObjectBinderWrapBool("activeSelect", bind);
		m_activeUnSelect = new GameObjectBinderWrapBool("activeUnSelect", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("btnClick", bind);
	}

	public override void Created()
	{
		m_btnClick.Add = OnBtnClick;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RefreshIsSelectDot(isSelected: false);
	}

	private void OnBtnClick()
	{
		ShopRecommendTabEventArgs e = ClassManager.Get<ShopRecommendTabEventArgs>();
		e.recommendId = m_recommendId;
		Emit(EModuleShopRecommendEvent.TabChanged, (BaseModuleEventArgs)e);
		ClassManager.Free(e);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_btnClick.Remove = OnBtnClick;
	}

	public void RefreshIsSelectDot(bool isSelected)
	{
		if (bind != null)
		{
			m_activeSelect.Value = isSelected;
			m_activeUnSelect.Value = !isSelected;
		}
	}

	public int GetRecommendId()
	{
		return m_recommendId;
	}

	public void SetCellData(int recommendId, bool isSelected)
	{
		m_recommendId = recommendId;
		RefreshIsSelectDot(isSelected);
	}
}
