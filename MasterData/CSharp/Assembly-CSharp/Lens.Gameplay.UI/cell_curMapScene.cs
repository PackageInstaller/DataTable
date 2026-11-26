using System;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class cell_curMapScene : UIModule
{
	protected const string MAP_ICON = "map_Icon";

	protected const string MAP_LEVEL = "map_Level";

	protected const string MAP_NAME = "map_name";

	protected const string MAP_ONCLICK = "map_onclick";

	protected const string MAP_ICON_OUTLINE = "map_IconOutline";

	protected LImageBinderWrap<string> m_mapIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_mapLevel;

	protected LTextMeshProUGUIBinderWrap<string> m_mapName;

	protected LButtonBinderWrap<UnityAction> m_mapOnclick;

	protected LImageBinderWrap<string> m_mapIconOutline;

	private Action m_onClick;

	public override void BindComponent()
	{
		base.BindComponent();
		m_mapIcon = new LImageBinderWrap<string>("map_Icon", bind);
		m_mapLevel = new LTextMeshProUGUIBinderWrap<string>("map_Level", bind);
		m_mapName = new LTextMeshProUGUIBinderWrap<string>("map_name", bind);
		m_mapOnclick = new LButtonBinderWrap<UnityAction>("map_onclick", bind);
		m_mapIconOutline = new LImageBinderWrap<string>("map_IconOutline", bind);
	}

	public override void Created()
	{
		m_mapOnclick.Add = () =>
		{
			m_onClick?.Invoke();
		};
	}

	public void SetData(string name, string level, string icon, Action onClick)
	{
		m_onClick = onClick;
		m_mapName.Value = name ?? string.Empty;
		m_mapLevel.Value = level ?? string.Empty;
		m_mapIcon.Value = icon ?? string.Empty;
		m_mapIconOutline.Value = icon ?? string.Empty;
	}
}
