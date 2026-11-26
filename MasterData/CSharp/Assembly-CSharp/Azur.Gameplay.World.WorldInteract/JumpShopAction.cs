using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.StatisticPoint;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.WorldInteract;

public class JumpShopAction : WorldInteractPageActionBase
{
	private int m_ShopId;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		m_TarHandle = GetHostEntityHandle();
		m_PanelName = Data.overrideParam.Split(',')[0];
		if (int.TryParse(Data.overrideParam.Split(',')[1], out m_ShopId))
		{
			TDMallShopGroup data = TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetData(m_ShopId);
			if (data.shopGroupId != 0)
			{
				Data.SetLangString(data.shopGroupName);
			}
		}
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) <= 1u)
		{
			WorldEntity worldEntity = Host.GetWorldEntity();
			if (worldEntity != null)
			{
				LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
				luaOptions.table.Set("entity", worldEntity.BindHandle);
				luaOptions.table.Set("shopId", m_ShopId);
				UIManager.Open(m_PanelName, luaOptions);
				AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EMainPage2, VarList.Get() < m_PanelName < 1 < $"{AzurWorld.Instance.CurWorldId},{Data.sId},{Data.ConfigId}" < string.Empty);
				RegisterWorldEvent(m_TarHandle, EWorldEvent.OnInteractPageClose, OnPageClose);
			}
		}
	}
}
