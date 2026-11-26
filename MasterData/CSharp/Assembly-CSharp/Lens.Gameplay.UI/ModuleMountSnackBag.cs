using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleMountSnackBag : UIModule
{
	protected const string IMG_SNACK = "img_snack";

	protected const string TXT_SATIETY = "txt_satiety";

	protected const string BTN_SNACK_BAG = "btn_snackBag";

	protected const string GB_BTN_OPEN_PAGE = "gb_btnOpenPage";

	protected const string GB_SNACK_ICON_EMPTY = "gb_snackIconEmpty";

	protected const string GB_SNACK_ICON = "gb_snackIcon";

	protected LImageBinderWrap<string> m_imgSnack;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSatiety;

	protected LButtonBinderWrap<UnityAction> m_btnSnackBag;

	protected GameObjectBinderWrapBool m_gbBtnOpenPage;

	protected GameObjectBinderWrapBool m_gbSnackIconEmpty;

	protected GameObjectBinderWrapBool m_gbSnackIcon;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgSnack = new LImageBinderWrap<string>("img_snack", bind);
		m_txtSatiety = new LTextMeshProUGUIBinderWrap<string>("txt_satiety", bind);
		m_btnSnackBag = new LButtonBinderWrap<UnityAction>("btn_snackBag", bind);
		m_gbBtnOpenPage = new GameObjectBinderWrapBool("gb_btnOpenPage", bind);
		m_gbSnackIconEmpty = new GameObjectBinderWrapBool("gb_snackIconEmpty", bind);
		m_gbSnackIcon = new GameObjectBinderWrapBool("gb_snackIcon", bind);
	}

	public override void Created()
	{
		m_btnSnackBag.Add = OnSnackBagClick;
	}

	public override void OnClose()
	{
		m_btnSnackBag.Remove = OnSnackBagClick;
		base.OnClose();
	}

	public override void OnShow()
	{
		Refresh();
		base.OnShow();
	}

	private void OnSnackBagClick()
	{
		UIManager.Open<PageMountSnackBag>();
	}

	public void Init(bool enableButton)
	{
		uint satiety = GetSatiety();
		m_txtSatiety.Value = satiety.ToString();
		m_gbBtnOpenPage.Value = enableButton;
		Refresh();
	}

	public void Refresh()
	{
		SnackBag snackBag = AzurWorld.BagMgr.GetSnackBag(1);
		if (snackBag == null || snackBag.items == null || snackBag.items.Count == 0)
		{
			m_txtSatiety.Value = "0";
			return;
		}
		bool flag = false;
		uint num = 0u;
		foreach (SnackSlot item in snackBag.items)
		{
			if (item != null && item.itemId != 0)
			{
				flag = true;
				TDFood data = TDBaseTable<TDFoodTable, TDFood, int>.GetData((int)item.itemId);
				if (data != null)
				{
					num += (uint)(int)(data.satietyScore * item.itemNum);
				}
			}
		}
		m_txtSatiety.Value = num.ToString();
		m_gbSnackIcon.Value = flag;
		m_gbSnackIconEmpty.Value = !flag;
	}

	private uint GetSatiety()
	{
		return 0u;
	}
}
