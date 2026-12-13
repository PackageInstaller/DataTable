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
			int num = ((DivineWeaponEnhanceUnitInfo.Level <= 0) ? 1 : DivineWeaponEnhanceUnitInfo.Level);
			return DivineWeaponEnhanceUnitInfo.GetLevelConf(num);
		}
	}

	public CharacterDivineWeaponEnhanceUnitInfo DivineWeaponEnhanceUnitInfo => StaticActor._0024rGd(UnitInfoConf.ID);

	public bool IsLock => !StaticActor._0024tGd(DivineWeaponEnhanceUnitInfo);

	protected abstract RedPointComponent RedPointComp { get; }

	public void ShowItem(ConfigDataDivineWeaponEnhanceUnitInfo _1, StaticActor _1)
	{
		StaticActor = _1;
		m_charId = _1._0024QeC();
		UnitInfoConf = _1;
		OnShowItem();
	}

	public virtual void ShowOpeningState(Action<ConfigDataDivineWeaponEnhanceUnitInfo> _1, ConfigDataDivineWeaponEnhanceUnitInfo _1)
	{
		SetNor();
		m_panelState.SetToUIStateExtra("Opening", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1(_1);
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
			RedPointComp._0024dpb(0, m_charId.ToString(), _1: false);
			RedPointComp._0024dpb(1, UnitInfoConf.ID.ToString());
			RedPointComp._0024cpb();
		}
	}

	protected void UpdateState()
	{
		int level = DivineWeaponEnhanceUnitInfo.Level;
		if (IsLock)
		{
			m_panelState.SetToUIStateExtra("Gray", true);
		}
		else
		{
			m_panelState.SetToUIStateExtra((level == 0) ? "CanOpen" : "Normal", true, false);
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
