using System;
using System.Collections.Generic;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;

namespace CSnap.Client;

public class UTCAHitFeedBackProcess : IUTCAModelProcess<UTCAHitFeedBackParam>, IUTCAModelProcessBase, IResetable
{
	public UTCAWeaponBaseDataCollection WeaponBaseDataCollection;

	private UTCARoleDataCollection _roleDataCollection;

	private uint eventRoleID;

	public Action DisposeAction { get; set; }

	public UTCAController controller { get; set; }

	public List<IUTCAMonoOperator<UTCAHitFeedBackParam>> monoOperators { get; set; }

	public UTCAHitFeedBackParam Param { get; set; }

	public void RequestProgressDataCollection(UTCAController controller)
	{
		WeaponBaseDataCollection = controller.RequestProgressDataCollection<UTCAWeaponBaseDataCollection>();
		_roleDataCollection = controller.RequestProgressDataCollection<UTCARoleDataCollection>(OnChangeCharacter);
	}

	public void InitProgress()
	{
	}

	public void OnUTCAStart()
	{
		if (WeaponBaseDataCollection.world != null)
		{
			IMessageSystem service = WeaponBaseDataCollection.world.GetService<IMessageSystem>("MessageService");
			RegisterRoleEvent();
			service.AddListenerCB<FBattleOnDeath>(9002u, OnDeath);
		}
	}

	public void OnUTCAPause()
	{
		if (WeaponBaseDataCollection.world != null)
		{
			IMessageSystem service = WeaponBaseDataCollection.world.GetService<IMessageSystem>("MessageService");
			UnRegisterRoleEvent();
			service.RemoveListenerCB<FBattleOnDeath>(9002u, OnDeath);
		}
		Param.HitType = UTCAHitFeedBackParam.FeedBackType.None;
		foreach (IUTCAMonoOperator<UTCAHitFeedBackParam> monoOperator in monoOperators)
		{
			monoOperator.OperateMono(Param);
		}
	}

	public void Reset()
	{
		DisposeProgress();
	}

	public void DisposeProgress()
	{
		WeaponBaseDataCollection = null;
		_roleDataCollection = null;
	}

	protected void UnRegisterRoleEvent()
	{
		if (WeaponBaseDataCollection.world != null && eventRoleID != 0)
		{
			WeaponBaseDataCollection.world.GetService<IMessageSystem>("MessageService").RemoveListenerCB<FTakeDamageNotify>(9016u, eventRoleID, OnHit);
			eventRoleID = 0u;
		}
	}

	protected void RegisterRoleEvent()
	{
		if (WeaponBaseDataCollection.world != null && _roleDataCollection.role != null)
		{
			WeaponBaseDataCollection.world.GetService<IMessageSystem>("MessageService").AddListenerCB<FTakeDamageNotify>(9016u, _roleDataCollection.role.ID, OnHit);
			eventRoleID = _roleDataCollection.role.ID;
		}
	}

	protected void OnHit(FTakeDamageNotify battleOnHit)
	{
		controller?.SendProcessCallBack(() =>
		{
			if (_roleDataCollection != null && _roleDataCollection.role != null)
			{
				Param.HitType = UTCAHitFeedBackParam.FeedBackType.Hit;
				Param.hitInfo = battleOnHit;
				if (monoOperators != null)
				{
					foreach (IUTCAMonoOperator<UTCAHitFeedBackParam> monoOperator in monoOperators)
					{
						monoOperator.OperateMono(Param);
					}
				}
			}
		});
	}

	protected void OnDeath(FBattleOnDeath battleOnDeath)
	{
		if (controller == null || !controller.GetIsEnabled() || WeaponBaseDataCollection == null || _roleDataCollection.role == null || battleOnDeath.CasterID != _roleDataCollection.role.ID)
		{
			return;
		}
		Param.HitType = UTCAHitFeedBackParam.FeedBackType.Kill;
		Param.deathInfo = battleOnDeath;
		if (monoOperators == null)
		{
			return;
		}
		foreach (IUTCAMonoOperator<UTCAHitFeedBackParam> monoOperator in monoOperators)
		{
			monoOperator.OperateMono(Param);
		}
	}

	private void OnChangeCharacter()
	{
		controller?.SendProcessCallBack(() =>
		{
			UnRegisterRoleEvent();
			RegisterRoleEvent();
		});
	}
}
