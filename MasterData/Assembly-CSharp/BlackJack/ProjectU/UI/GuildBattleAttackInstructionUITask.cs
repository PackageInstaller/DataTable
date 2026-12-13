using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GuildBattleAttackInstructionUITask(string _1) : UITask(typeof(GuildBattleAttackInstructionUITask).Name)
{
	private GuildBattleAttackInstructionUIController m_mainCtrl;

	private LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "GuildBattleAttackInstructionUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionBattlePrefab_ABS/UnionBattleAttackOrderUIPrefab.prefab"
		}
	};

	private UIControllerDesc[] m_ctrlers = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachPath = "./",
			m_attachLayerName = "GuildBattleAttackInstructionUILayer",
			m_ctrlName = "GuildBattleAttackInstructionUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuildBattleAttackInstructionUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrlers;

	public static void StartTask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(GuildBattleAttackInstructionUITask).Name);
		UIManager.Instance.StartUITask(uIIntentReturnable);
		GetGuildBattleInfoAndUpdate();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as GuildBattleAttackInstructionUIController;
		m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
		m_mainCtrl.SetButtonClickListener("m_backBtn", OnCloseBtnClick);
		m_mainCtrl.EventOnSetInstruction = SendAttackInstruction;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			if (GuildBattleMainUIUtil.isBattle() && GuildBattleMainUIUtil.GetLastInstructionSeasonId() != GuildBattleMainUIUtil.GetSeasonId())
			{
				GuildBattleMainUIUtil.UpdateLastInstructionSeasonId(GuildBattleMainUIUtil.GetSeasonId());
			}
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
		m_mainCtrl.UpdateView();
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		Pause();
		ReturnPrevUITask();
	}

	private void SendAttackInstruction(ulong _1, int _1)
	{
		if (!GuildBattleMainUIUtil.IsInGuild(_1: false))
		{
			return;
		}
		GuildBattleAttackInstructionReqNetTask guildBattleAttackInstructionReqNetTask = new GuildBattleAttackInstructionReqNetTask(_1, _1);
		guildBattleAttackInstructionReqNetTask.EventOnStop += (Task task) =>
		{
			GuildBattleAttackInstructionReqNetTask guildBattleAttackInstructionReqNetTask2 = task as GuildBattleAttackInstructionReqNetTask;
			if (guildBattleAttackInstructionReqNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(guildBattleAttackInstructionReqNetTask2.Result);
			}
			else
			{
				m_mainCtrl.UpdateView(guildBattleAttackInstructionReqNetTask2.GuildId);
			}
		};
		guildBattleAttackInstructionReqNetTask.Start();
	}

	private static void GetGuildBattleInfoAndUpdate()
	{
		if (!GuildBattleMainUIUtil.IsInGuild(_1: false))
		{
			return;
		}
		GuildBattleMainUIUtil.SendGetGuildBattleInfoReq((bool flag) =>
		{
			if (flag && UIManager.Instance.FindUITaskWithName(typeof(GuildBattleAttackInstructionUITask).Name) is GuildBattleAttackInstructionUITask { State: TaskState.Running } guildBattleAttackInstructionUITask)
			{
				guildBattleAttackInstructionUITask.StartUpdatePipeLine();
			}
		});
	}
}
