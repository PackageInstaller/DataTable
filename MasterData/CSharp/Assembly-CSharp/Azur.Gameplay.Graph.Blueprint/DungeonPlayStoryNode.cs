using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Dungeon;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Story;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("副本内播放剧情", 0)]
[Description("副本内播放剧情，可以选择播放完就副本直接结束")]
public class DungeonPlayStoryNode : WorldFlowNode
{
	[Name("相对地图对象ID", 0)]
	public BBParameter<int> m_RelativeWorldMapID;

	private ValueInput<int> m_StoryId;

	private ValueInput<bool> m_IsEnd;

	private ValueInput<bool> m_IsUIEnabled;

	private ValueInput<bool> m_IsSkipTip;

	private FlowOutput m_EndOut;

	private FlowOutput m_Out;

	private Flow m_Flow;

	private bool curComfimSkip;

	protected override void RegisterPorts()
	{
		m_StoryId = AddValueInput<int>("播放剧情Id");
		m_IsEnd = AddValueInput<bool>("是否退出副本");
		m_IsUIEnabled = AddValueInput<bool>("显示UI").SetDefaultAndSerializedValue(v: true);
		m_IsSkipTip = AddValueInput<bool>("非初见跳过提示");
		m_EndOut = AddFlowOutput("剧情播放结束");
		m_Out = AddFlowOutput("不等剧情结束");
		AddFlowInput("开始播放剧情", OnInput);
	}

	private void OnInput(Flow f)
	{
		m_Flow = f;
		if (m_StoryId == null || m_StoryId.value == 0)
		{
			m_EndOut.Call(m_Flow);
			m_Out.Call(m_Flow);
			if (m_IsEnd != null && m_IsEnd.value)
			{
				if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.Dungeon)
				{
					AzurWorld.DungeonMgr.RecordDungeonFinish();
				}
				NetManager.SendMessage(CSProtoIDType.CSProtoCampaignQuit);
			}
			return;
		}
		if (m_IsSkipTip.value)
		{
			StoryStore store = StoreManager.GetStore<StoryStore>();
			if (store != null && store.IsStoryRecord(m_StoryId.value))
			{
				PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
				pageCommonTipParams.txtContent = TDWordsTable.Get("ui_repeat_skip");
				pageCommonTipParams.confirmCallback = OnConfirmClick;
				pageCommonTipParams.cancelCallback = OnCancelClick;
				pageCommonTipParams.pageClosedCallback = OnCommonTipPageClose;
				pageCommonTipParams.showNoMoreType = EShowNoMoreType.CurLogin;
				pageCommonTipParams.showNoMoreKey = "ui_story_autoskip_tips";
				pageCommonTipParams.customTips = TDWordsTable.Get("ui_story_autoskip_tips_text");
				GameUtil.ShowCommonTip(pageCommonTipParams);
				goto IL_0126;
			}
		}
		PlayStory();
		goto IL_0126;
		IL_0126:
		m_Out.Call(m_Flow);
	}

	private void OnConfirmClick()
	{
		curComfimSkip = true;
	}

	private void OnCancelClick()
	{
		curComfimSkip = false;
	}

	private void OnCommonTipPageClose()
	{
		if (curComfimSkip)
		{
			OnStoryEnd();
		}
		else
		{
			PlayStory();
		}
	}

	private void PlayStory()
	{
		bool isStoryUIEnabled = true;
		if (m_IsUIEnabled != null)
		{
			isStoryUIEnabled = m_IsUIEnabled.value;
		}
		StoryCallPlayParam storyCallPlayParam = new StoryCallPlayParam
		{
			isStoryUIEnabled = isStoryUIEnabled
		};
		if (m_RelativeWorldMapID != null)
		{
			int value = m_RelativeWorldMapID.value;
			if (value != 0)
			{
				TDWorldmap data = TDWorldmapTable.GetData(value, AzurWorld.Instance.CurWorldId);
				if (data != null)
				{
					storyCallPlayParam.playPosition = data.Position;
					storyCallPlayParam.playRotation = data.Rotation;
					AzurWorld.visbleMgr.SetWorldObjectVisible(show: true, value, EEntityHideSource.DungeonPreloadHide);
				}
			}
		}
		AzurWorld.StoryMgr.PlayStory(m_StoryId.value, OnStoryEnd, isContinuous: false, null, null, null, storyCallPlayParam);
	}

	private void OnStoryEnd(bool isOver, StoryRealEndCallbackParam param)
	{
		OnStoryEnd();
	}

	private void OnStoryEnd()
	{
		ReqClientRecord(m_StoryId.value);
		if (m_IsEnd != null && m_IsEnd.value)
		{
			TransmitDungeon();
		}
		m_EndOut.Call(m_Flow);
	}

	private void TransmitDungeon()
	{
		ServerDungeonInfo serverDungeonInfo = AzurWorld.DungeonMgr.GetServerDungeonInfo();
		List<ServerDungeonSceneData> sceneDatas = serverDungeonInfo.sceneDatas;
		int num = -999;
		for (int i = 0; i < sceneDatas.Count - 1; i++)
		{
			if (sceneDatas.get_Item(i).sceneId == serverDungeonInfo.curSceneId)
			{
				num = sceneDatas.get_Item(i + 1).sceneId;
				break;
			}
		}
		if (num != -999)
		{
			CSEnterDungeonScene cSEnterDungeonScene = ProtoFactory.Get<CSEnterDungeonScene>();
			cSEnterDungeonScene.sceneId = (uint)num;
			cSEnterDungeonScene.pointId = 0;
			NetManager.SendMessage(CSProtoIDType.CSProtoEnterDungeonScene, cSEnterDungeonScene);
		}
		else
		{
			if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.Dungeon)
			{
				AzurWorld.DungeonMgr.RecordDungeonFinish();
			}
			NetManager.SendMessage(CSProtoIDType.CSProtoCampaignQuit);
		}
	}

	private void ReqClientRecord(int storyId)
	{
		CSClientBehaviourRecord cSClientBehaviourRecord = ProtoFactory.Get<CSClientBehaviourRecord>();
		cSClientBehaviourRecord.key = 1004u;
		cSClientBehaviourRecord.args = new uint[2]
		{
			(uint)storyId,
			1u
		};
		NetManager.SendMessage(CSProtoIDType.CSProtoClientBehaviourRecord, cSClientBehaviourRecord, null, isMask: false);
	}
}
