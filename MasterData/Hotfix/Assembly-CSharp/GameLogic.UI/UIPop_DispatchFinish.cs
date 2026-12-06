using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UIPop_DispatchFinish : UIBase
{
	private static readonly string DISPATCH_SITE_PATH = "Dispatch/Site";

	[Header("基本信息")]
	public UILabel uiLabel_name;

	public UITexture uiTexture_area;

	public UI2DSprite uiSprite_rarity;

	public GameObject[] arrObj_star = new GameObject[GlobalConfig.ITEM_RARITY_MAX];

	[Header("派遣人员")]
	public UICtrl_dispatchTeam uiCtrl_team;

	[Header("获得奖励")]
	public UICtrl_rewardGetList uiCtrl_reward;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DispatchFinish_RefreshInfo>(CallBack_RefreshInfo);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DispatchFinish_RefreshInfo>(CallBack_RefreshInfo);
	}

	private void CallBack_RefreshInfo(CompDispatch data, List<Buddy> team, List<ProtoData_Item> rewards)
	{
		if (!data.Valid())
		{
			return;
		}
		uiTexture_area.mainTexture = GLMisc.LoadUITexture(data.Seat.icon, DISPATCH_SITE_PATH);
		if (data.Dispatch != null)
		{
			uiLabel_name.text = data.Dispatch.name;
			uiSprite_rarity.color = CommonColor.GetRarity(data.Dispatch.rare);
			for (int i = 0; i < arrObj_star.Length; i++)
			{
				GLMisc.SetActive(arrObj_star[i], i < data.Dispatch.rare);
			}
		}
		else if (data.DispatchCharacter != null)
		{
			uiLabel_name.text = data.DispatchCharacter.name;
			uiSprite_rarity.color = CommonColor.GetRarity(data.DispatchCharacter.rare);
			for (int j = 0; j < arrObj_star.Length; j++)
			{
				GLMisc.SetActive(arrObj_star[j], j < data.DispatchCharacter.rare);
			}
		}
		if (team != null)
		{
			uiCtrl_team.RefreshData(team, team.Count, null);
		}
		uiCtrl_reward.RefreshData(rewards, null, null);
	}
}
