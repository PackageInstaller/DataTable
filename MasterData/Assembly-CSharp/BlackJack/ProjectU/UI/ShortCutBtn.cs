using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using Google.Protobuf.Collections;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ShortCutBtn : MonoBehaviour
{
	public int ActivityID;

	public UITask BelongTask;

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public void UpdateState()
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(ActivityID);
		if (activityInfo == null)
		{
			gameObject.SetActiveSafely(_1: false);
		}
		else if (!OperateActivityUIUtil.IsActivityOpen(activityInfo))
		{
			gameObject.SetActiveSafely(_1: false);
		}
		else
		{
			gameObject.SetActiveSafely(_1: true);
		}
	}

	public void OnClick()
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(ActivityID);
		if (activityInfo == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
		}
		else if (!OperateActivityUIUtil.IsActivityOpen(activityInfo))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
		}
		else if (activityInfo._0024qIe() == OperationalActivityType.OperationalActivityType_WindowJump)
		{
			GeneralJump(activityInfo);
		}
	}

	private void GeneralJump(ILBOperationalActivityBase _1)
	{
		if (_1 != null && _1._0024QIe() != null)
		{
			RepeatedField<ActivityParam> operationalActivityParms = _1._0024QIe().OperationalActivityParms;
			int num = ((operationalActivityParms != null && operationalActivityParms.Count > 0) ? operationalActivityParms.get_Item(0).P1 : (-1));
			if (Enum.IsDefined(typeof(OperationalActivityType), num) && num == 35)
			{
				WindowJump.JumpToStore(StoreId.StoreId_RechargeActivity, 0, BelongTask.CurrentIntent);
			}
		}
	}
}
