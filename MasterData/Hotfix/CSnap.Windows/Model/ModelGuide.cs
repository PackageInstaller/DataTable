#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using CSnap.Setting;
using CustomGamePlay;
using Google.Protobuf;
using Net;
using ProtoCsmsg;
using UnityEngine;
using cfg;
using cfg.client;
using cfg.common;

namespace Model;

public class ModelGuide : ModelBase
{
	private const int FORCE_GUIDE_GROUP_ID = 1;

	private bool _isConnect;

	private bool _passGuidePVP;

	private bool _isLoginSet;

	private List<string> blockDSPanelList = new List<string>();

	public bool IsConnect => _isConnect;

	public bool PassGuidePVP => _passGuidePVP;

	public bool IsLoginSet => _isLoginSet;

	protected override void Ctor()
	{
		base.Ctor();
		BindServerMessage(typeof(SC_SaveSetting), On_SC_SaveSetting);
		BindServerMessage(typeof(SC_SettingLoginData), On_SC_LoginInitGuideData);
		Signals.Get<FlowGuideCompleteSignalToServer>().AddListener(CS_SendGuideCheck);
		Signals.Get<FlowGuideModeRecordSignalToServer>().AddListener(CS_SendGuideModeCheck);
		Signals.Get<FlowAddModePlayCountSignal>().AddListener(CS_SendModeCount);
		Signals.Get<FlowGuideSetBlockDSPanelListSignal>().AddListener(SetGuideBlockList);
		Signals.Get<FlowGuideDSTriggerSignal>().AddListener(TriggerDSGuide);
		Signals.Get<GameResultSignals>().AddListener(OnGameResultSignal);
		NetManager.Instance.AddDisconnectListener(OnDisconnected);
		NetManager.Instance.AddReconnectListener(OnReconnect);
		NetManager.Instance.AddTcpConnectListener(OnTcpConnect);
		Signals.Get<FlowGuideRecheckSignal>().AddListener(OnFlowGuideRecheckSignal);
		_isConnect = true;
	}

	protected override void Dtor()
	{
		UnbindServerMessage(typeof(SC_SaveSetting), On_SC_SaveSetting);
		UnbindServerMessage(typeof(SC_SettingLoginData), On_SC_LoginInitGuideData);
		Signals.Get<FlowGuideCompleteSignalToServer>().RemoveListener(CS_SendGuideCheck);
		Signals.Get<FlowGuideModeRecordSignalToServer>().RemoveListener(CS_SendGuideModeCheck);
		Signals.Get<FlowAddModePlayCountSignal>().RemoveListener(CS_SendModeCount);
		Signals.Get<FlowGuideSetBlockDSPanelListSignal>().RemoveListener(SetGuideBlockList);
		Signals.Get<FlowGuideDSTriggerSignal>().RemoveListener(TriggerDSGuide);
		Signals.Get<GameResultSignals>().RemoveListener(OnGameResultSignal);
		NetManager.Instance.RemoveDisconnectListener(OnDisconnected);
		NetManager.Instance.RemoveReconnectListener(OnReconnect);
		NetManager.Instance.RemoveTcpConnectListener(OnTcpConnect);
		Signals.Get<FlowGuideRecheckSignal>().RemoveListener(OnFlowGuideRecheckSignal);
		_isConnect = false;
	}

	protected override void OnReset()
	{
		_isLoginSet = false;
		_passGuidePVP = false;
		MonoSingleton<GuideManager>.Instance.ClearGuideData();
	}

	private void OnDisconnected(TcpTransporter.EDisconnectReason obj)
	{
		_isConnect = false;
		MonoSingleton<GuideManager>.Instance.ClearGuideData();
	}

	private void OnReconnect()
	{
		_isConnect = true;
		MonoSingleton<GuideManager>.Instance.StartLobbyGuideFlow();
		CheckGuideOnStartUp();
	}

	private void OnTcpConnect()
	{
		_isConnect = true;
	}

	private void On_SC_LoginInitGuideData(IMessage iMsg)
	{
		SC_SettingLoginData obj = iMsg as SC_SettingLoginData;
		MonoSingleton<GuideManager>.Instance.HasRoleLoginInitDta = true;
		int key = 2;
		if (obj.AllSetting.TryGetValue(key, out var value))
		{
			MonoSingleton<GuideManager>.Instance.DeSerializeGuideData(value);
		}
		int key2 = 4;
		if (obj.AllSetting.TryGetValue(key2, out var value2))
		{
			MonoSingleton<GuideManager>.Instance.DeSerializeGuideModeCountData(value2);
		}
		int key3 = 5;
		if (obj.AllSetting.TryGetValue(key3, out var value3))
		{
			MonoSingleton<GuideManager>.Instance.DeSerializeModePlayCountData(value3);
		}
		if (obj.AllSetting.ContainsKey(6))
		{
			_passGuidePVP = true;
		}
		if (obj.AllSetting.TryGetValue(8, out var value4))
		{
			MonoSingleton<GuideManager>.Instance.NoviceOrVeteran = (eNoviceOrVeteran)int.Parse(value4);
		}
		_isLoginSet = true;
		MonoSingleton<GuideManager>.Instance.StartLobbyGuideFlow();
		CheckGuideOnStartUp();
	}

	private void On_SC_SaveSetting(IMessage iMsg)
	{
		SC_SaveSetting sC_SaveSetting = iMsg as SC_SaveSetting;
		if (sC_SaveSetting.ErrorCode != 0)
		{
			CSnapLogInstance.Error("SC_SaveSetting Error:{0}", sC_SaveSetting.ErrorCode.ToString());
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_SaveSetting.ErrorCode);
		}
		else if (sC_SaveSetting.AddSetting.ContainsKey(6) && !_passGuidePVP)
		{
			Tables tables = PbConfigManager.GetTables();
			GameConst gameConst = tables.TbGameConst.Get(10037);
			int value = (tables.TbGameModeLobby.Get((gameConst?.IntData).Value)?.Id).Value;
			_passGuidePVP = true;
			Signals.Get<LobbyGameModeChangeSignal>().Dispatch(value, arg2: false);
		}
	}

	public void CS_PassModeGuide()
	{
	}

	public void CS_SendGuideCheck(int guideGroupId, int typeId)
	{
		MonoSingleton<GuideManager>.Instance.RecordGuideData(guideGroupId, typeId);
		CheckResetTargetMode(guideGroupId);
		if (NetManager.Instance.IsTcpConnect && ModelLogin.IsLogined)
		{
			if (1 == guideGroupId && typeId == 0)
			{
				CS_PassModeGuide();
				MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_Tutorial_Compete();
			}
			string value = MonoSingleton<GuideManager>.Instance.SerializeGuideStringData();
			CS_SaveSetting cS_SaveSetting = GenericPool<CS_SaveSetting>.Get();
			cS_SaveSetting.AddSetting.Clear();
			if (cS_SaveSetting.AddSetting.ContainsKey(2))
			{
				cS_SaveSetting.AddSetting.set_Item(2, value);
			}
			else
			{
				cS_SaveSetting.AddSetting.Add(2, value);
			}
			NetManager.Instance.Send(cS_SaveSetting);
			GenericPool<CS_SaveSetting>.Release(cS_SaveSetting, collectionCheck: false);
		}
	}

	public void CS_SendGuideModeCheck()
	{
		if (ModelLogin.IsLogined)
		{
			string value = MonoSingleton<GuideManager>.Instance.SerializeGuideModeCountStringData();
			CS_SaveSetting cS_SaveSetting = GenericPool<CS_SaveSetting>.Get();
			cS_SaveSetting.AddSetting.Clear();
			cS_SaveSetting.AddSetting.set_Item(4, value);
			NetManager.Instance.Send(cS_SaveSetting);
			GenericPool<CS_SaveSetting>.Release(cS_SaveSetting, collectionCheck: false);
		}
	}

	public void CS_SendModeCount()
	{
		if (ModelLogin.IsLogined)
		{
			string value = MonoSingleton<GuideManager>.Instance.SerializeModePlayCountStringData();
			CS_SaveSetting cS_SaveSetting = GenericPool<CS_SaveSetting>.Get();
			cS_SaveSetting.AddSetting.Clear();
			cS_SaveSetting.AddSetting.set_Item(5, value);
			NetManager.Instance.Send(cS_SaveSetting);
			GenericPool<CS_SaveSetting>.Release(cS_SaveSetting, collectionCheck: false);
		}
	}

	public void CheckGuideOnStartUp()
	{
		if (!RuntimeSetting<GameSetting>.inst.enableGuide)
		{
			return;
		}
		List<Guide> dataList = PbConfigManager.GetTables().TbGuide.DataList;
		int num = -1;
		for (int i = 0; i < dataList.Count; i++)
		{
			Guide guide = dataList.get_Item(i);
			if (guide.TypeId == 0 && guide.Examine && !MonoSingleton<GuideManager>.Instance.IsGuideGroupFinish(guide.GroupId) && MonoSingleton<GuideManager>.Instance.HasFinishedPostGuide(guide.GroupId))
			{
				num = guide.GroupId;
				MonoSingleton<GuideManager>.Instance.RecordGuideData(guide.GroupId, guide.TypeId);
			}
		}
		for (int j = 0; j < dataList.Count; j++)
		{
			Guide guide2 = dataList.get_Item(j);
			if (guide2.TypeId == 0 && guide2.Examine && MonoSingleton<GuideManager>.Instance.CheckGuideGroupOpen(guide2.GroupId, guide2.TypeId) && !MonoSingleton<GuideManager>.Instance.IsGuideGroupFinish(guide2.GroupId) && ModelFacade4All.GetModel<ModelCommand>().TryAddSingleCommand(CommandConst.CommandPriority.Guide, guide2.GroupId))
			{
				int guideIndex = 99 - j;
				ModelCommand.AddGuideCommand(CommandPool.Instance.GetCommand<CommandPlayGuide>().Init(guide2.GroupId), CommandConst.CommandPriority.Guide, guideIndex);
			}
		}
		if (num > 0)
		{
			CS_SendGuideCheck(num, 0);
		}
	}

	public void CheckGuideTargetMode()
	{
		int curGuideTargetMode = MonoSingleton<GuideManager>.Instance.CurGuideTargetMode;
		if (curGuideTargetMode > 0)
		{
			ModelConfig model = ModelFacade4All.GetModel<ModelConfig>();
			if (model.selectGameMode != curGuideTargetMode)
			{
				model.selectGameMode = curGuideTargetMode;
				model.DownloadGameModePackage(curGuideTargetMode);
				Signals.Get<LobbyGameModeChangeSignal>().Dispatch(model.selectGameMode, arg2: false);
			}
		}
	}

	public void CheckResetTargetMode(int groupId)
	{
		if (MonoSingleton<GuideManager>.Instance.GuideTargetMode(groupId) > 0)
		{
			Tables tables = PbConfigManager.GetTables();
			GameConst gameConst = tables.TbGameConst.Get(10037);
			GameModeLobby gameModeLobby = tables.TbGameModeLobby.Get((gameConst?.IntData).Value);
			ModelConfig model = ModelFacade4All.GetModel<ModelConfig>();
			if (model.selectGameMode != gameModeLobby.Id)
			{
				model.selectGameMode = gameModeLobby.Id;
				model.DownloadGameModePackage(gameModeLobby.Id);
				Signals.Get<LobbyGameModeChangeSignal>().Dispatch(model.selectGameMode, arg2: false);
			}
		}
	}

	public void SetGuideBlockList(List<string> panelList)
	{
		if (panelList == null)
		{
			blockDSPanelList.Clear();
		}
		else
		{
			blockDSPanelList = panelList;
		}
	}

	public void TriggerDSGuide(int guideGroupId, int guideStepId)
	{
		if (blockDSPanelList != null)
		{
			foreach (string blockDSPanel in blockDSPanelList)
			{
				if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen(blockDSPanel))
				{
					return;
				}
			}
		}
		Signals.Get<FlowGuideGroupStepJumpForce>().Dispatch(guideGroupId, guideStepId);
	}

	public void CheckGuideFunction(string key, int guideFunctionId)
	{
		if (!PlayerPrefs.HasKey(key))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("GuidePanelController", new InfoHintGuide().Init(guideFunctionId));
			PlayerPrefs.SetInt(key, 1);
		}
	}

	private void OnFlowGuideRecheckSignal()
	{
		CheckGuideOnStartUp();
	}

	public void OnGameResultSignal(EGameResultPendState resultPendState)
	{
		if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("GuideTutorialPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("GuideTutorialPanelController");
		}
	}
}
