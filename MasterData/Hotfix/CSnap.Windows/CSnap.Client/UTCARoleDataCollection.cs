using System;
using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class UTCARoleDataCollection : IUTCADataCollection, IResetable
{
	public Entity role;

	public World world;

	public UTCAController Controller { get; set; }

	public Action OnValueUpdated { get; set; }

	public void Init()
	{
		world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		_ = world;
		role = PawnUtil.LocalRoleEntity(world);
		_ = role;
	}

	public void OnUTCAStart()
	{
	}

	public void OnUTCAPause()
	{
	}

	public void Dispose()
	{
		role = null;
		world = null;
	}

	public void TickValue()
	{
		world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		Entity entity = XSingleton<HudDataManager>.Instance.GetCurrentRoleEntity();
		if (entity == null)
		{
			entity = PawnUtil.LocalRoleEntity(world);
		}
		if (role != entity)
		{
			role = entity;
			Controller?.SendDataCallBack(OnValueUpdated);
		}
	}

	public void Reset()
	{
	}
}
