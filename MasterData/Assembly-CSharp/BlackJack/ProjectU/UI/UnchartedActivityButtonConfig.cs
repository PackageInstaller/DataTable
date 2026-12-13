using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class UnchartedActivityButtonConfig : UnchartedButtonConfig
{
	[SerializeField]
	private int m_activityButtonId;

	public int activityId => ConfigDataLoader.Instance.GetConfigDataOperationalActivityButtonInfo(m_activityButtonId)?.ActivityId ?? 0;

	public OperationalActivityType activityType => ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(activityId)?.ActivityType ?? OperationalActivityType.OperationalActivityType_None;

	public override GameFunctionType gameFuncType => UnchartedUIUtility.AdaptGameFunctionType(activityType);

	public void SetActivityButtonId(int _1)
	{
		m_activityButtonId = _1;
	}

	protected override void OnRefresh()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024eTD(activityId);
		if (iLBOperationalActivityBase != null && !OperateActivityUIUtil.IsPastActivity(activityId))
		{
			DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
			if (currServerTime < iLBOperationalActivityBase._0024fCe())
			{
				RefreshByState(EState.Prepare);
			}
			else if (currServerTime < iLBOperationalActivityBase._0024gCe())
			{
				RefreshByState(EState.During, iLBOperationalActivityBase._0024FCe(), iLBOperationalActivityBase._0024gCe());
			}
			else if (currServerTime < iLBOperationalActivityBase._0024GCe())
			{
				RefreshByState(EState.Reward, iLBOperationalActivityBase._0024GCe());
			}
			else
			{
				RefreshByState(EState.None);
			}
		}
	}
}
