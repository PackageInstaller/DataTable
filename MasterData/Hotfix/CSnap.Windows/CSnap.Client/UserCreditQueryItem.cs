using System;
using System.Collections;
using CSnap.Core;
using CSnap.Setting;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class UserCreditQueryItem : AUILoopCell
{
	private MonoUserCreditQueryItem monoData;

	private int _curIndex;

	private ModelReputation modelReputation;

	public override void OnInitCell()
	{
		base.OnInitCell();
		monoData = GetComponent<MonoUserCreditQueryItem>();
		if (modelReputation == null)
		{
			modelReputation = ModelFacade4Lobby.GetModel<ModelReputation>();
		}
		monoData.btnAppeal.onClick.AddListener(ClickAppeal);
	}

	public override void OnRecycleCell()
	{
		base.OnRecycleCell();
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		_curIndex = (int)dataList.get_Item(index);
		RefreshUI();
	}

	private void RefreshUI()
	{
		UserReputationBehavior userReputationBehavior = modelReputation.GetUserReputationBehavior(_curIndex);
		if (userReputationBehavior != null)
		{
			monoData.txtTime.text = ConvertTimestampToDateTime(userReputationBehavior.Base.EffectiveTime).ToString("yyyy/MM/dd");
			CreditBehaviorEvent creditBehaviorEvent = PbConfigManager.GetTables().TbCreditBehaviorEvent.Get(userReputationBehavior.Base.Id);
			if (creditBehaviorEvent.Delta > 0)
			{
				monoData.txtScore1.color = Color.black;
				monoData.txtScore1.text = "+" + creditBehaviorEvent.Delta / 100;
			}
			else
			{
				monoData.txtScore1.color = Color.red;
				monoData.txtScore1.text = (creditBehaviorEvent.Delta / 100).ToString();
			}
			monoData.txtScore2.text = (userReputationBehavior.ScoreAfter / 100).ToString();
			monoData.txtDetail.SetTBText(creditBehaviorEvent.DescId);
			monoData.btnAppeal.gameObject.SetActive(value: false);
			monoData.txtAppealed.gameObject.SetActive(value: false);
		}
	}

	public static DateTime ConvertTimestampToDateTime(long timestamp)
	{
		return DateTime.SpecifyKind(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(timestamp).ToLocalTime(), DateTimeKind.Utc);
	}

	private void ClickAppeal()
	{
		UserReputationBehavior userReputationBehavior = modelReputation.GetUserReputationBehavior(_curIndex);
		if (userReputationBehavior != null)
		{
			monoData.btnAppeal.gameObject.SetActive(value: false);
			monoData.txtAppealed.gameObject.SetActive(value: true);
			modelReputation.Req_AppealRecord(userReputationBehavior.Base.Guid);
			if (!RuntimeSetting<GameSetting>.inst.EnterLocalDS)
			{
				MonoSingleton<ChannelSDKManager>.Instance.ClearCustomerServiceMsg();
				MonoSingleton<ChannelSDKManager>.Instance.OpenCustomerService();
			}
		}
	}
}
