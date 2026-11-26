using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Units.World;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.UI.Home;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudHomeDormRoleDailyTopicComponent : HudSubBaseComponent
{
	private HudSysView m_hudSysView;

	private EntityHandle m_worldEntity;

	private WorldUnit m_worldUnit;

	private HomeRoleDailyTopicComponent m_homeDormRoleDailyTopicComponent;

	[SerializeField]
	private LImage m_iconImg;

	public override void Reset2Cache()
	{
		EventAdapter<EHomeDormStoreEvent>.instance.Cancel(EHomeDormStoreEvent.HomeRoleDailyTopicDataRefreshComplete, OnHomeRoleDailyTopicDataRefreshComplete);
		m_iconImg = null;
		m_homeDormRoleDailyTopicComponent = null;
		m_worldUnit = null;
		m_worldEntity = null;
		m_hudSysView = null;
		base.Reset2Cache();
	}

	public override void Init(HudSysView view)
	{
		base.Init(view);
		EventAdapter<EHomeDormStoreEvent>.instance.Listen(EHomeDormStoreEvent.HomeRoleDailyTopicDataRefreshComplete, OnHomeRoleDailyTopicDataRefreshComplete);
		m_hudSysView = view;
		m_hudSysView.SetVisible(visible: false);
		m_worldEntity = ((EntityToken)view.userToken).owner;
		if (m_worldEntity == null)
		{
			m_hudSysView.SetVisible(visible: false);
			return;
		}
		m_worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(m_worldEntity.GetEntity<WorldEntity>().worldData.worldUnitId);
		if (m_worldUnit == null)
		{
			m_hudSysView.SetVisible(visible: false);
			return;
		}
		m_homeDormRoleDailyTopicComponent = m_worldUnit.GetComponent<HomeRoleDailyTopicComponent>();
		if (m_homeDormRoleDailyTopicComponent == null)
		{
			m_hudSysView.SetVisible(visible: false);
		}
		else if (m_homeDormRoleDailyTopicComponent.GetCanTriggerHomeRoleDailyTopicAction())
		{
			m_hudSysView.SetVisible(visible: true);
		}
	}

	private void OnHomeRoleDailyTopicDataRefreshComplete(EHomeDormStoreEvent eHomeDormStoreEvent, VarList varList)
	{
		m_hudSysView.SetVisible(m_homeDormRoleDailyTopicComponent.GetCanTriggerHomeRoleDailyTopicAction());
	}
}
