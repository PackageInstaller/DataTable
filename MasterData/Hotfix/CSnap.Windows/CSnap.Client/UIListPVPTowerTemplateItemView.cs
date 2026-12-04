using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class UIListPVPTowerTemplateItemView : UIListTemplateBase
{
	[SerializeField]
	public Image img_team_tower;

	[SerializeField]
	public HUDHeadHpItemView hud_hp;

	[SerializeField]
	public Image img_hpLastHit;

	public void DoRefresh(float deltaTime)
	{
		if (hud_hp != null)
		{
			hud_hp.DoRefresh(deltaTime);
		}
	}

	public void SetDefault()
	{
		if (hud_hp != null)
		{
			hud_hp.slider_hpBar.ControlLerp = 0f;
		}
	}
}
