using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class UnchartedSpecialActivityButtonConfig : UnchartedButtonConfig
{
	[SerializeField]
	private GameFunctionType m_gameFuncType;

	public override GameFunctionType gameFuncType => m_gameFuncType;

	public void SetGameFuncType(GameFunctionType p1)
	{
		m_gameFuncType = p1;
	}

	public bool CheckActive()
	{
		return GameStaticVar.gamePlayer._0024DVD(m_gameFuncType);
	}

	protected override void OnRefresh()
	{
		if (m_gameFuncType == GameFunctionType.GameFunctionType_OldRegionBattle)
		{
			int? num = GameStaticVar.gamePlayer._0024Qzd();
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
