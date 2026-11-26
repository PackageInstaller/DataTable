using Azur.Gameplay.Table;
using UnityEngine;
using UnityEngine.UI;

namespace Azur.Gameplay.UI;

public class CellRogueDragonBuffInfo : UIModule
{
	private const string GO_ICON_DARK = "go_iconDark";

	private const string GO_ICON_BRIGHT = "go_iconBright";

	private const string GO_BRIGHT = "go_bright";

	private const string TXT_BRIGHT = "txt_bright";

	private const string GO_DARK = "go_dark";

	private const string TXT_DARK = "txt_dark";

	private GameObjectBinderWrapBool m_goIconDark;

	private GameObjectBinderWrapBool m_goIconBright;

	private GameObjectBinderWrapBool m_goBright;

	private LTextMeshProUGUIBinderWrap<string> m_txtBright;

	private GameObjectBinderWrapBool m_goDark;

	private LTextMeshProUGUIBinderWrap<string> m_txtDark;

	private const string TSF_BRIGHT = "tsf_bright";

	private const string TSF_DARK = "tsf_dark";

	private RectTransform m_tsfBright;

	private RectTransform m_tsfDark;

	private int m_dragonId;

	private int m_index;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tsfBright = bind.GetComponent<RectTransform>("tsf_bright");
		m_tsfDark = bind.GetComponent<RectTransform>("tsf_dark");
		m_goIconDark = new GameObjectBinderWrapBool("go_iconDark", bind);
		m_goIconBright = new GameObjectBinderWrapBool("go_iconBright", bind);
		m_goBright = new GameObjectBinderWrapBool("go_bright", bind);
		m_txtBright = new LTextMeshProUGUIBinderWrap<string>("txt_bright", bind);
		m_goDark = new GameObjectBinderWrapBool("go_dark", bind);
		m_txtDark = new LTextMeshProUGUIBinderWrap<string>("txt_dark", bind);
	}

	public override void Created()
	{
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void SetOptions(UIModuleOptions options)
	{
		base.SetOptions(options);
		if (options is CellRogueDragonBuffInfoOptions cellRogueDragonBuffInfoOptions)
		{
			m_dragonId = cellRogueDragonBuffInfoOptions.dragonId;
			m_index = cellRogueDragonBuffInfoOptions.index;
		}
	}

	public void RefreshUI()
	{
		if (m_dragonId != 0)
		{
			TDRogueDragon data = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(m_dragonId);
			bool flag = m_index == 0;
			m_goBright.Value = flag;
			m_goDark.Value = !flag;
			m_goIconBright.Value = flag;
			m_goIconDark.Value = !flag;
			string value = data.newfullDesc.get_Item(m_index).value;
			if (flag)
			{
				m_txtBright.Value = value;
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_tsfBright);
			}
			else
			{
				m_txtDark.Value = value;
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_tsfDark);
			}
		}
	}
}
