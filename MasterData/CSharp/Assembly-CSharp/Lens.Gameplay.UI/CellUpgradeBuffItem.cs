using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellUpgradeBuffItem : UIModule
{
	protected const string TXT_BUFF_NUM01 = "txt_buff_num01";

	protected const string TXT_BUFF_NUM02 = "txt_buff_num02";

	protected const string ACTIVE_ARROW = "active_arrow";

	protected const string TXT_BUFF_NAME = "txt_buff_name";

	protected const string ICON_BUFF = "icon_buff";

	protected const string ACTIVE_BUFF_NUM02 = "active_buff_num02";

	protected LTextMeshProUGUIBinderWrap<string> m_txtBuffNum01;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBuffNum02;

	protected GameObjectBinderWrapBool m_activeArrow;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBuffName;

	protected LImageBinderWrap<string> m_iconBuff;

	protected GameObjectBinderWrapBool m_activeBuffNum02;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtBuffNum01 = new LTextMeshProUGUIBinderWrap<string>("txt_buff_num01", bind);
		m_txtBuffNum02 = new LTextMeshProUGUIBinderWrap<string>("txt_buff_num02", bind);
		m_activeArrow = new GameObjectBinderWrapBool("active_arrow", bind);
		m_txtBuffName = new LTextMeshProUGUIBinderWrap<string>("txt_buff_name", bind);
		m_iconBuff = new LImageBinderWrap<string>("icon_buff", bind);
		m_activeBuffNum02 = new GameObjectBinderWrapBool("active_buff_num02", bind);
	}

	public override void Created()
	{
	}

	public void RefreshUI(bool isFull, int id, string icon, string name, int n1, int n2)
	{
		m_activeArrow.Value = !isFull;
		m_activeBuffNum02.Value = !isFull;
		m_iconBuff.Value = icon;
		if (id >= 51 && id <= 60)
		{
			m_txtBuffNum01.Value = FormatBuffValue(n1) + "%";
			m_txtBuffNum02.Value = FormatBuffValue(n2) + "%";
		}
		else
		{
			m_txtBuffNum01.Value = $"{n1}";
			m_txtBuffNum02.Value = $"{n2}";
		}
		m_txtBuffName.Value = name;
	}

	private static string FormatBuffValue(int raw)
	{
		return (Math.Floor((decimal)raw / 100m * 1000m) / 1000m).ToString("0.###");
	}
}
