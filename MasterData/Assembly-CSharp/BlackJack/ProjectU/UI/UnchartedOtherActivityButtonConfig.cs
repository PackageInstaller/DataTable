using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class UnchartedOtherActivityButtonConfig : UnchartedButtonConfig
{
	[SerializeField]
	private GameFunctionType m_gameFuncType;

	public override GameFunctionType gameFuncType => m_gameFuncType;

	public void SetGameFuncType(GameFunctionType _1)
	{
		m_gameFuncType = _1;
	}

	public bool CheckActive()
	{
		if (m_gameFuncType == GameFunctionType.GameFunctionType_OldRegionBattle)
		{
			if (OldWorldClassicUtil.OldWorldClassicOpen)
			{
				return false;
			}
			return GameStaticVar.gamePlayer._0024Oyd().HasValue;
		}
		return false;
	}

	protected override void OnRefresh()
	{
		if (m_gameFuncType == GameFunctionType.GameFunctionType_OldRegionBattle)
		{
			int? num = GameStaticVar.gamePlayer._0024Oyd();
			if (num.HasValue)
			{
				ConfigDataOldRegionInfo configDataOldRegionInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionInfo(num.Value);
				if (configDataOldRegionInfo != null)
				{
					RefreshByState(EState.During, DateTime.Parse(configDataOldRegionInfo.StartTime), DateTime.Parse(configDataOldRegionInfo.EndTime));
				}
			}
		}
		else
		{
			RefreshByState(EState.None);
		}
	}
}
