using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public class CellExploreBoss : UIModule
{
	private const string ON_CLICK = "onClick";

	private const string TOGGLE_FINISH = "toggle_finish";

	private const string IMG_BOSS_ON = "img_bossOn";

	private const string IMG_BOSS_OFF = "img_bossOff";

	private LButtonBinderWrap<UnityAction> m_onClick;

	private LToggleBinderWrapBool m_toggleFinish;

	private LImageBinderWrap<string> m_imgBossOn;

	private LImageBinderWrap<string> m_imgBossOff;

	private ExploreBossSightCellData m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_toggleFinish = new LToggleBinderWrapBool("toggle_finish", bind);
		m_imgBossOn = new LImageBinderWrap<string>("img_bossOn", bind);
		m_imgBossOff = new LImageBinderWrap<string>("img_bossOff", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnClickOpenDetail;
	}

	public void SetDataContent(ExploreBossSightCellData data, int index = -1)
	{
		m_data = data;
		m_toggleFinish.Value = data?.toggle_finish ?? false;
		m_imgBossOn.Value = data?.iconOn ?? string.Empty;
		m_imgBossOff.Value = data?.iconOff ?? string.Empty;
	}

	public void setDataContent(ExploreBossSightCellData data, int index = -1)
	{
		SetDataContent(data, index);
	}

	private void OnClickOpenDetail()
	{
		ExploreLuaHelper.OpenLegacyPageExplore(MapExploreDetailType.Boss, m_data);
	}
}
