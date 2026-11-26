using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI.Nest.Inside;

public class ModuleNestBlueTowerHp : UIModule
{
	private const string FILL_HP = "fillHp";

	private const string TXT_NUM = "txt_num";

	private LImageBinderWrapFloat m_fillHp;

	private LTextMeshProUGUIBinderWrap<string> m_txtNum;

	private const string ANI_BAR = "ani_bar";

	private Animation m_aniBar;

	private float maxHp;

	public override void BindComponent()
	{
		base.BindComponent();
		m_aniBar = bind.GetComponent<Animation>("ani_bar");
		m_fillHp = new LImageBinderWrapFloat("fillHp", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
	}

	public override void Created()
	{
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.RefreshNestTowerHp, OnHpChanged);
		float nestTowerMaxHp = AzurWorld.KiboDuelSystemMgr.GetNestTowerMaxHp();
		maxHp = nestTowerMaxHp;
		m_txtNum.Value = "100";
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.RefreshNestTowerHp, OnHpChanged);
	}

	private void OnHpChanged(EKiboDuelEvent e, VarList v)
	{
		int num = v.GetInt(0);
		if (maxHp == 0f)
		{
			maxHp = AzurWorld.KiboDuelSystemMgr.GetNestTowerMaxHp();
		}
		if (maxHp != 0f)
		{
			float num2 = (float)num / maxHp;
			m_fillHp.Value = num2;
			m_txtNum.Value = Math.Ceiling(num2 * 100f).ToString();
			m_aniBar.Play("anim_DuelNestCoopInside_crystalBar_hit");
		}
	}
}
