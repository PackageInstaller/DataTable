using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public struct SkinWareItemData
{
	public ConfigDataCharacterSkinInfo ItemCfg;

	public GoldWareItemData GoldItemDt;

	public DateTime EndShowTime;

	public bool IsWaitRefresh
	{
		get
		{
			ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
			if (GoldItemDt.showrefresh && GoldItemDt.refreshType != StoreItemRefreshType.StoreItemRefreshType_Forever)
			{
				return (GoldItemDt.refreshTime - projectUPlayerContext.GetCurrServerTime()).TotalSeconds < 1.0;
			}
			if (!string.IsNullOrEmpty(GoldItemDt.itemfix.Cfg.ShowEndTimeStr))
			{
				return (EndShowTime - projectUPlayerContext.GetCurrServerTime()).TotalSeconds < 1.0;
			}
			return false;
		}
	}

	public bool IsNew
	{
		get
		{
			if (GameStaticVar.gamePlayer._0024END(ItemCfg.ID))
			{
				return false;
			}
			if (!string.IsNullOrEmpty(GoldItemDt.itemfix.Cfg.NewStateEndTimeStr))
			{
				if (!DateTime.TryParse(GoldItemDt.itemfix.Cfg.NewStateEndTimeStr, out var result))
				{
					return false;
				}
				if (result > GameStaticVar.playerContext.GetCurrServerTime())
				{
					return true;
				}
			}
			return false;
		}
	}
}
