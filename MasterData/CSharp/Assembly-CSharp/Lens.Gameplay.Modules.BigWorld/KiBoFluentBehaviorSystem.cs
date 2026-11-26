using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoFluentBehaviorSystem : FluentBehaviorSystem
{
	private EntityHandle m_petEntity;

	public override async UniTask Initialize(EntityHandle entity)
	{
		await base.Initialize(entity);
		m_petEntity = entity;
	}

	public override void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.BackToKiBoCard:
		{
			Vector3 vector = EntityManager.ControllingHeroEntity.GetEntity<HeroEntity>().data.transform.rotation * Vector3.forward;
			KiBoBackToCardBehavior kiBoBackToCardBehavior = ClassManager.Get<KiBoBackToCardBehavior>();
			kiBoBackToCardBehavior.exitDirection = vector;
			AddBehavior(kiBoBackToCardBehavior);
			break;
		}
		case ETransmitType.KiBoCardToBattle:
		{
			KiBoCardToBattleBehavior behavior = ClassManager.Get<KiBoCardToBattleBehavior>();
			AddBehavior(behavior);
			break;
		}
		}
	}

	protected new void ClearBehaviors()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		m_curFluentBehavior = null;
		Enumerator<FluentBehavior> enumerator = m_actions.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				ClassManager.Free(enumerator.Current);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		m_actions.Clear();
	}
}
