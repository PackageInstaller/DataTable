using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UIPop_AbyssGroupInfo : UIBase
{
	public Transform trans_itemPlayerInfo;

	public UILayoutTable uILayoutTable;

	public UILabel label_up;

	public UILabel label_middle;

	public UILabel label_down;

	public UI2DSprite sprite_up;

	public UI2DSprite sprite_middle;

	public UI2DSprite sprite_down;

	public Transform[] trans_up;

	public UIGrid upGrid;

	public Transform[] trans_middle;

	public UIGrid middleGrid;

	public Transform[] trans_down;

	public UIGrid downGrid;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_AbyssGroupInfo_RefreshPanel>(RefreshPanel);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_AbyssGroupInfo_RefreshPanel>(RefreshPanel);
	}

	public void RefreshPanel(List<ProtoData_Abyss_groupPlayerInfo> playerDataList, GameData_AbyssRank abyssRank)
	{
		if (abyssRank == null)
		{
			return;
		}
		GLMisc.SetActive(trans_up, abyssRank.ID != 7);
		GLMisc.SetActive(trans_down, abyssRank.ID != 1);
		GLMisc.HideAllChild(upGrid.transform);
		GLMisc.HideAllChild(middleGrid.transform);
		GLMisc.HideAllChild(downGrid.transform);
		for (int i = 0; i < playerDataList.Count; i++)
		{
			ProtoData_Abyss_groupPlayerInfo protoData_Abyss_groupPlayerInfo = playerDataList.get_Item(i);
			switch (Singleton<AbyssManager>.Get().GetAbyssPlayerUpRankInfo(abyssRank, i + 1, protoData_Abyss_groupPlayerInfo.abyss_score, playerDataList.Count))
			{
			case 1:
			{
				Transform childWithClone2 = GLMisc.GetChildWithClone(upGrid.transform, i.ToString(), trans_itemPlayerInfo);
				if (childWithClone2 != null && protoData_Abyss_groupPlayerInfo != null)
				{
					childWithClone2.GetComponent<UIComponent_AbyssGroupPlayer>()?.RefreshData(protoData_Abyss_groupPlayerInfo, i + 1, total: false);
					if (protoData_Abyss_groupPlayerInfo.user_code == Singleton<PlayerManager>.Get().Master.Code)
					{
						RefreshLabelColor(1);
					}
				}
				continue;
			}
			case 0:
			{
				Transform childWithClone = GLMisc.GetChildWithClone(middleGrid.transform, i.ToString(), trans_itemPlayerInfo);
				if (childWithClone != null && protoData_Abyss_groupPlayerInfo != null)
				{
					childWithClone.GetComponent<UIComponent_AbyssGroupPlayer>()?.RefreshData(protoData_Abyss_groupPlayerInfo, i + 1, total: false);
					if (protoData_Abyss_groupPlayerInfo.user_code == Singleton<PlayerManager>.Get().Master.Code)
					{
						RefreshLabelColor(0);
					}
				}
				continue;
			}
			}
			Transform childWithClone3 = GLMisc.GetChildWithClone(downGrid.transform, i.ToString(), trans_itemPlayerInfo);
			if (childWithClone3 != null && protoData_Abyss_groupPlayerInfo != null)
			{
				childWithClone3.GetComponent<UIComponent_AbyssGroupPlayer>()?.RefreshData(protoData_Abyss_groupPlayerInfo, i + 1, total: false);
				if (protoData_Abyss_groupPlayerInfo.user_code == Singleton<PlayerManager>.Get().Master.Code)
				{
					RefreshLabelColor(-1);
				}
			}
		}
		upGrid.Reposition();
		middleGrid.Reposition();
		downGrid.Reposition();
		uILayoutTable.Reposition();
	}

	private void RefreshLabelColor(int upState)
	{
		switch (upState)
		{
		case 1:
			sprite_up.color = Color.white;
			label_up.color = Color.white;
			sprite_middle.color = Color.black;
			label_middle.color = Color.black;
			sprite_down.color = Color.black;
			label_down.color = Color.black;
			break;
		case 0:
			sprite_middle.color = Color.white;
			label_middle.color = Color.white;
			sprite_up.color = Color.black;
			label_up.color = Color.black;
			sprite_down.color = Color.black;
			label_down.color = Color.black;
			break;
		default:
			sprite_down.color = Color.white;
			label_down.color = Color.white;
			sprite_up.color = Color.black;
			label_up.color = Color.black;
			sprite_middle.color = Color.black;
			label_middle.color = Color.black;
			break;
		}
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}
}
