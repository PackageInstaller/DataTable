using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicComp.DataStruct;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public abstract class ArtifactItemBaseUIController : UIControllerBase
{
	public Action<ArtifactItemBaseUIController> EventOnItemClick;

	private int m_charId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	public ConfigDataDivineWeaponEnhanceUnitInfo UnitInfoConf { get; protected set; }

	public StaticActor StaticActor { get; set; }

	public ConfigDataDivineWeaponEnhanceUnitLevelInfo EnhanceUnitLevelInfoConf
	{
		get
		{
			int p = ((DivineWeaponEnhanceUnitInfo.Level <= 0) ? 1 : DivineWeaponEnhanceUnitInfo.Level);
			return DivineWeaponEnhanceUnitInfo.GetLevelConf(p);
		}
	}

	public CharacterDivineWeaponEnhanceUnitInfo DivineWeaponEnhanceUnitInfo => StaticActor._0024Vmd(UnitInfoConf.ID);

	public bool IsLock => !StaticActor._0024Xmd(DivineWeaponEnhanceUnitInfo);

	protected abstract RedPointComponent RedPointComp { get; }

	public void ShowItem(ConfigDataDivineWeaponEnhanceUnitInfo p1, StaticActor p2)
	{
		StaticActor = p2;
		m_charId = p2._0024IJC();
		UnitInfoConf = p1;
		OnShowItem();
	}

	public virtual void ShowOpeningState(Action<ConfigDataDivineWeaponEnhanceUnitInfo> p1, ConfigDataDivineWeaponEnhanceUnitInfo p2)
	{
		SetNor();
		m_panelState.SetToUIStateExtra("Opening", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1(p2);
			}
		});
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClickCb);
	}

	protected virtual void OnShowItem()
	{
		UpdateState();
		UpdateRedPoint();
	}

	protected void UpdateRedPoint()
	{
		if (RedPointComp != null)
		{
			RedPointComp._0024oPb(0, m_charId.ToString(), p3: false);
			RedPointComp._0024oPb(1, UnitInfoConf.ID.ToString());
			RedPointComp._0024nPb();
		}
	}

	protected void UpdateState()
	{
		int level = DivineWeaponEnhanceUnitInfo.Level;
		if (IsLock)
		{
			m_panelState.SetToUIStateExtra("Gray", p2: true);
		}
		else
		{
			m_panelState.SetToUIStateExtra((level == 0) ? "CanOpen" : "Normal", p2: true, p3: false);
		}
	}

	private void OnClickCb()
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(this);
		}
	}

	protected virtual void SetNor()
	{
	}

	public virtual int GetEnhanceUnitInfoLevel()
	{
		return DivineWeaponEnhanceUnitInfo.Level;
	}
}
