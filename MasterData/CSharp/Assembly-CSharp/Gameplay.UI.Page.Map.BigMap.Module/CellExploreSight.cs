using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public class CellExploreSight : UIModule
{
	private const string ON_CLICK = "onClick";

	private const string IMG_SIGHT_ON = "img_sightOn";

	private const string IMG_SIGHT_OFF = "img_sightOff";

	private const string TOGGLE_FINISH = "toggle_finish";

	private LButtonBinderWrap<UnityAction> m_onClick;

	private LImageBinderWrap<string> m_imgSightOn;

	private LImageBinderWrap<string> m_imgSightOff;

	private LToggleBinderWrapBool m_toggleFinish;

	private ExploreBossSightCellData m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_imgSightOn = new LImageBinderWrap<string>("img_sightOn", bind);
		m_imgSightOff = new LImageBinderWrap<string>("img_sightOff", bind);
		m_toggleFinish = new LToggleBinderWrapBool("toggle_finish", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnClickOpenDetail;
	}

	public void SetDataContent(ExploreBossSightCellData data, int index = -1)
	{
		m_data = data;
		m_toggleFinish.Value = data?.toggle_finish ?? false;
		m_imgSightOn.Value = data?.iconOn ?? string.Empty;
		m_imgSightOff.Value = data?.iconOff ?? string.Empty;
	}

	public void setDataContent(ExploreBossSightCellData data, int index = -1)
	{
		SetDataContent(data, index);
	}

	private void OnClickOpenDetail()
	{
		ExploreLuaHelper.OpenLegacyPageExplore(MapExploreDetailType.Sight, m_data);
	}
}
