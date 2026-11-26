using System;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Map;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Cell;

public class CellKiboArenaWorldDomainItem : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected const string IMG_ICON = "img_icon";

	protected const string ON_CLICK_SELECT_DOMAIN = "onClick_selectDomain";

	protected const string SELECT = "select";

	protected const string GO_NEW = "goNew";

	protected const string IMG_ICON_SELECT = "img_icon_select";

	protected const string TXT_NAME_SELECT = "txt_name_select";

	protected const string NOMAL = "nomal";

	protected const string TXT_NUMBER = "txt_number";

	protected const string GO_LOCK = "go_lock";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LButtonBinderWrap<UnityAction> m_onClickSelectDomain;

	protected GameObjectBinderWrapBool m_select;

	protected GameObjectBinderWrapBool m_goNew;

	protected LImageBinderWrap<string> m_imgIconSelect;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNameSelect;

	protected GameObjectBinderWrapBool m_nomal;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNumber;

	protected GameObjectBinderWrapBool m_goLock;

	protected const string TXT_NUMBER_DARK = "txt_number_dark";

	protected const string NORMAL_ICON_IMG_DARK = "normal_icon_img_dark";

	protected const string SELECT_ICON_IMG_DARK = "select_icon_img_dark";

	protected const string TRANS = "trans";

	protected UIDarkenSafeHelper m_txtNumberDark;

	protected UIDarkenSafeHelper m_normalIconImgDark;

	protected UIDarkenSafeHelper m_selectIconImgDark;

	protected RectTransform m_trans;

	private KiboArenaWorldDomainOption _option;

	public Action<KiboArenaWorldDomainOption> ClickCallback { get; set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtNumberDark = bind.GetComponent<UIDarkenSafeHelper>("txt_number_dark");
		m_normalIconImgDark = bind.GetComponent<UIDarkenSafeHelper>("normal_icon_img_dark");
		m_selectIconImgDark = bind.GetComponent<UIDarkenSafeHelper>("select_icon_img_dark");
		m_trans = bind.GetComponent<RectTransform>("trans");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_onClickSelectDomain = new LButtonBinderWrap<UnityAction>("onClick_selectDomain", bind);
		m_select = new GameObjectBinderWrapBool("select", bind);
		m_goNew = new GameObjectBinderWrapBool("goNew", bind);
		m_imgIconSelect = new LImageBinderWrap<string>("img_icon_select", bind);
		m_txtNameSelect = new LTextMeshProUGUIBinderWrap<string>("txt_name_select", bind);
		m_nomal = new GameObjectBinderWrapBool("nomal", bind);
		m_txtNumber = new LTextMeshProUGUIBinderWrap<string>("txt_number", bind);
		m_goLock = new GameObjectBinderWrapBool("go_lock", bind);
	}

	public override void Created()
	{
		m_onClickSelectDomain.Add = () =>
		{
			OnClickSelectDomain();
		};
	}

	public override void OnClose()
	{
		base.OnClose();
		ClickCallback = null;
	}

	public void InitWorldNode(KiboArenaWorldDomainOption option, MapBuilderData mapData)
	{
		_option = option;
		m_goNew.Value = false;
		m_select.Value = option.config.sceneId == mapData.sceneId;
		m_nomal.Value = option.config.sceneId != mapData.sceneId;
		m_imgIcon.Value = option.Icon;
		m_imgIconSelect.Value = option.Icon;
		m_txtName.Value = option.Name;
		m_txtNameSelect.Value = option.Name;
		m_txtNumber.Value = AzurWorld.DungeonEntrustManager.IntToRoman(option.areaLevel);
		SetLock(option.isLock);
	}

	private void SetLock(bool isLock)
	{
		if (isLock)
		{
			m_txtNumberDark.SetGray();
			m_normalIconImgDark.SetGray();
			m_selectIconImgDark.SetGray();
		}
		else
		{
			m_txtNumberDark.ResetColors();
			m_normalIconImgDark.ResetColors();
			m_selectIconImgDark.ResetColors();
		}
		m_goLock.Value = isLock;
	}

	public void OnClickSelectDomain()
	{
		ClickCallback?.Invoke(_option);
	}
}
