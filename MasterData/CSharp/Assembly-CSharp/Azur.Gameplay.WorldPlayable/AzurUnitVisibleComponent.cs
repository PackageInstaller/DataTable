using System.Collections.Generic;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldPlayable;

public class AzurUnitVisibleComponent : AzurUnitComponentBase
{
	private HashSet<EEntityHideSource> m_HideSource = new HashSet<EEntityHideSource>();

	internal override void OnInit()
	{
		AzurUnitInstanceComponentBase component = m_Target.GetComponent<AzurUnitInstanceComponentBase>();
		if (component != null)
		{
			component.InternalOnInstanceCreated -= OnInstanceCreated;
			component.InternalOnInstanceCreated += OnInstanceCreated;
			component.InternalOnInstanceStateChanged -= InternalOnInstanceStateChanged;
			component.InternalOnInstanceStateChanged += InternalOnInstanceStateChanged;
		}
	}

	protected override void OnDispose()
	{
		AzurUnitInstanceComponentBase component = m_Target.GetComponent<AzurUnitInstanceComponentBase>();
		if (component != null)
		{
			component.InternalOnInstanceCreated -= OnInstanceCreated;
			component.InternalOnInstanceStateChanged -= InternalOnInstanceStateChanged;
		}
		base.OnDispose();
		m_HideSource.Clear();
	}

	internal override void OnStart()
	{
		base.OnStart();
		if (belongObject != null && belongObject.belongUnit != null && !belongObject.belongUnit.Visible.visible)
		{
			SetVisible(belongObject.belongUnit.Visible.visible, belongObject.belongUnit.Visible.reason);
		}
	}

	public void SetVisible(bool show, EEntityHideSource reason)
	{
		if (show)
		{
			if (!m_HideSource.Remove(reason))
			{
				return;
			}
		}
		else if (!m_HideSource.Add(reason))
		{
			return;
		}
		SetInstanceVisible(show, reason);
	}

	private void SetInstanceVisible(bool show, EEntityHideSource reason)
	{
		if (m_Target is WorldUnit worldUnit)
		{
			int num = worldUnit.TryGetEntityId();
			if (num > 0)
			{
				AzurWorld.visbleMgr.SetEntityVisible(show, num, reason);
			}
		}
		else
		{
			if (!(m_Target is EnemyGroupUnit enemyGroupUnit))
			{
				return;
			}
			for (int i = 0; i < enemyGroupUnit.MaxEnemyCount; i++)
			{
				EntityHandle entity = EntityManager.GetEntity(enemyGroupUnit.GetEntityIDByEnemyIndex(i));
				if (entity != null && entity.IsValid() && entity.GetEntity<MonsterEntity>() != null)
				{
					EntityManager.SetEntityHide(entity, reason, !show);
				}
			}
		}
	}

	private void OnInstanceCreated(AzurUnitInstanceComponentBase instanceComp)
	{
		if (belongObject?.belongUnit == null)
		{
			return;
		}
		foreach (EEntityHideSource item in m_HideSource)
		{
			SetInstanceVisible(show: false, item);
		}
	}

	private void InternalOnInstanceStateChanged(AzurUnitInstanceComponentBase instanceComp, EPlayableObjInstanceCreateState preState, EPlayableObjInstanceCreateState newState)
	{
		if (newState != EPlayableObjInstanceCreateState.Creating || belongObject?.belongUnit == null)
		{
			return;
		}
		foreach (EEntityHideSource item in m_HideSource)
		{
			SetInstanceVisible(show: false, item);
		}
	}
}
