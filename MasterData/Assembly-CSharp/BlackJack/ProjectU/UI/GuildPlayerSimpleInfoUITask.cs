using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GuildPlayerSimpleInfoUITask(string _1) : PlayerSimpleInfoUITask(typeof(GuildPlayerSimpleInfoUITask).Name)
{
	private GuildMemberPlayerInfoUIController m_guildCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GuildPlayerSimpleInfoUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/PlayerInformationPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GuildPlayerSimpleInfoUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerSimpleInfoUIController"),
			m_ctrlName = "PlayerSimpleInfoUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GuildPlayerSimpleInfoUITask ShowPlayerInfoPanel(UserSummary _1, Vector3 _1, PostionType _1 = PostionType.Right, UIIntent _1 = null, PlayerSimpleInfoFromType _1 = PlayerSimpleInfoFromType.Guide)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(GuildPlayerSimpleInfoUITask).Name);
		uIIntentCustom.SetParam("PlayerSimpleInfoPanelPostion", _1);
		uIIntentCustom.SetParam("PlayerSimpleInfoPanelType", _1);
		uIIntentCustom.SetParam("PlayerSimpleInfoReturnToIntent", _1);
		uIIntentCustom.SetParam("PlayerSimpleInfoSummar", _1);
		uIIntentCustom.SetParam("PlayerSimplePanelFrom", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom, true) as GuildPlayerSimpleInfoUITask;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_guildCtrl = MainLayer.LayerPrefabRoot.gameObject.AddComponent<GuildMemberPlayerInfoUIController>();
		m_guildCtrl.EventOnKickOut += OnKickOutBtnClick;
		m_guildCtrl.EventOnVice += OnViceBtnClick;
		m_guildCtrl.EventOnDemise += OnDemiseBtnClick;
		m_guildCtrl.EventOnImpeach += OnImpeachClick;
		m_guildCtrl.EventOnPvpButtonClick += OnPvpButtonClick;
		EventOnBusinessCard += PlayerSimpleInfoUITask_GetBusinessCard;
	}

	protected override void UpdateView()
	{
		base.UpdateView();
		UpdateGuildInfo();
	}

	private void PlayerSimpleInfoUITask_GetBusinessCard(PlayerSimpleInfoUITask _1, UserSummary _1)
	{
		PlayerCardUITask.GetBussinessCardAndStartUITask(UIManager.Instance.FindUITaskWithName(typeof(GuildUITask).Name)?.CurrentIntent, _1.UserId);
	}

	protected void UpdateGuildInfo()
	{
		if (m_userSummary != null)
		{
			m_guildCtrl.ShowInfo(m_userSummary.UserId);
		}
	}

	private void OnKickOutBtnClick()
	{
		MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildKickoutHint), () =>
		{
			KickOutImp(m_userSummary.UserId);
		}, null);
	}

	private void KickOutImp(string _1)
	{
		GuildKickNetTask guildKickNetTask = new GuildKickNetTask(_1);
		guildKickNetTask.EventOnStop += (Task task) =>
		{
			GuildKickNetTask guildKickNetTask2 = task as GuildKickNetTask;
			if (guildKickNetTask2.Result == 0)
			{
				GuildUITask.RefreshGuildTask();
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildKickoutSuccessHint));
				Pause();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(guildKickNetTask2.Result);
			}
		};
		guildKickNetTask.Start();
	}

	private void OnViceBtnClick()
	{
		if (GuildUIUtil.GetTitleByUserId(m_userSummary.UserId) == GuildTitle.ViceChairman)
		{
			MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildCancelViceHint), () =>
			{
				DisAppointViceImp(m_userSummary.UserId);
			}, null);
		}
		else
		{
			MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildViceHint), () =>
			{
				AppointViceImp(m_userSummary.UserId);
			}, null);
		}
	}

	private void AppointViceImp(string _1)
	{
		GuildAppointNetTask guildAppointNetTask = new GuildAppointNetTask(_1);
		guildAppointNetTask.EventOnStop += (Task task) =>
		{
			GuildAppointNetTask guildAppointNetTask2 = task as GuildAppointNetTask;
			if (guildAppointNetTask2.Result == 0)
			{
				GuildUITask.RefreshGuildTask();
				UpdateGuildInfo();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(guildAppointNetTask2.Result);
			}
		};
		guildAppointNetTask.Start();
	}

	private void DisAppointViceImp(string _1)
	{
		GuildDisAppointNetWork guildDisAppointNetWork = new GuildDisAppointNetWork(_1);
		guildDisAppointNetWork.EventOnStop += (Task task) =>
		{
			GuildDisAppointNetWork guildDisAppointNetWork2 = task as GuildDisAppointNetWork;
			if (guildDisAppointNetWork2.Result == 0)
			{
				GuildUITask.RefreshGuildTask();
				UpdateGuildInfo();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(guildDisAppointNetWork2.Result);
			}
		};
		guildDisAppointNetWork.Start();
	}

	private void OnImpeachClick()
	{
		MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildImpeachHint), () =>
		{
			ImpeachImp();
		}, null);
	}

	private void ImpeachImp()
	{
		GuildImpeachNetWork guildImpeachNetWork = new GuildImpeachNetWork();
		guildImpeachNetWork.EventOnStop += (Task task) =>
		{
			GuildImpeachNetWork guildImpeachNetWork2 = task as GuildImpeachNetWork;
			if (guildImpeachNetWork2.Result == 0)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildImpeachSuccessHint));
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(guildImpeachNetWork2.Result);
			}
		};
		guildImpeachNetWork.Start();
	}

	private void OnDemiseBtnClick()
	{
		if (m_userSummary.UserId == GuildUIUtil.GetDemiseTargetId())
		{
			MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildCancelDemiseHint), () =>
			{
				CancelDemisImp(m_userSummary.UserId);
				UpdateGuildInfo();
			}, null);
		}
		else
		{
			MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildDemiseHint), () =>
			{
				DemiseImp(m_userSummary.UserId);
			}, null);
		}
	}

	private void DemiseImp(string _1)
	{
		GuildDemissNetWork guildDemissNetWork = new GuildDemissNetWork(_1);
		guildDemissNetWork.EventOnStop += (Task task) =>
		{
			GuildDemissNetWork guildDemissNetWork2 = task as GuildDemissNetWork;
			if (guildDemissNetWork2.Result == 0)
			{
				GuildUITask.RefreshGuildTask();
				UpdateGuildInfo();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(guildDemissNetWork2.Result);
			}
		};
		guildDemissNetWork.Start();
	}

	private void CancelDemisImp(string _1)
	{
		GuildCancelDemissNetWork guildCancelDemissNetWork = new GuildCancelDemissNetWork(_1);
		guildCancelDemissNetWork.EventOnStop += (Task task) =>
		{
			GuildCancelDemissNetWork guildCancelDemissNetWork2 = task as GuildCancelDemissNetWork;
			if (guildCancelDemissNetWork2.Result == 0)
			{
				GuildUITask.RefreshGuildTask();
				UpdateGuildInfo();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(guildCancelDemissNetWork2.Result);
			}
		};
		guildCancelDemissNetWork.Start();
	}

	private void OnPvpButtonClick()
	{
		if (!UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_FriendPVP))
		{
			WaitPVPReplyUITask.StartTaskWithNet(m_userSummary, ArenaBattleMode.Guild);
		}
	}
}
