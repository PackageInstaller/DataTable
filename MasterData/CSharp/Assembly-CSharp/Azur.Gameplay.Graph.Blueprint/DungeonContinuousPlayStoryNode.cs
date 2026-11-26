using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Dungeon;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Story;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("副本内连续播放剧情", 0)]
[Description("副本内连续播放剧情，可以选择播放完就副本直接结束")]
public class DungeonContinuousPlayStoryNode : WorldFlowNode
{
	[Name("相对地图对象ID", 0)]
	public BBParameter<int> m_RelativeWorldMapID;

	private ValueInput<List<int>> m_StoryIds;

	private ValueInput<bool> m_IsEnd;

	private ValueInput<bool> m_IsUIEnabled;

	private FlowOutput m_EndOut;

	private FlowOutput m_Out;

	private Flow m_Flow;

	private int m_CurStoryIndex;

	protected override void RegisterPorts()
	{
		m_StoryIds = AddValueInput<List<int>>("连续播放剧情Id数组");
		m_IsEnd = AddValueInput<bool>("是否退出副本");
		m_IsUIEnabled = AddValueInput<bool>("显示UI").SetDefaultAndSerializedValue(v: true);
		m_EndOut = AddFlowOutput("所有剧情播放结束");
		m_Out = AddFlowOutput("不等剧情结束");
		AddFlowInput("开始播放剧情", OnInput);
	}

	private void OnInput(Flow f)
	{
		m_Flow = f;
		if (!TryGetLastestStroyId(m_CurStoryIndex, out var lastestStoryIndex))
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
		}
		else
		{
			m_CurStoryIndex = lastestStoryIndex;
			PlayStory();
			m_Out.Call(m_Flow);
		}
	}

	private bool TryGetLastestStroyId(int beginStoryIndex, out int lastestStoryIndex)
	{
		lastestStoryIndex = beginStoryIndex;
		if (m_StoryIds == null || m_StoryIds.value == null || m_StoryIds.value.Count == 0)
		{
			return false;
		}
		if (beginStoryIndex < 0 || beginStoryIndex >= m_StoryIds.value.Count)
		{
			return false;
		}
		for (int i = beginStoryIndex; i < m_StoryIds.value.Count; i++)
		{
			if (m_StoryIds.value.get_Item(i) > 0)
			{
				lastestStoryIndex = i;
				return true;
			}
		}
		return false;
	}

	private void PlayStory()
	{
		int storyId = m_StoryIds.value.get_Item(m_CurStoryIndex);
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
		bool flag = TryGetLastestStroyId(m_CurStoryIndex + 1, out var _);
		StoryManager storyMgr = AzurWorld.StoryMgr;
		bool isContinuous = flag;
		storyMgr.PlayStory(storyId, OnStoryEnd, isContinuous, null, null, null, storyCallPlayParam);
	}

	private void OnStoryEnd(bool isOver, StoryRealEndCallbackParam param)
	{
		int storyId = m_StoryIds.value.get_Item(m_CurStoryIndex);
		ReqClientRecord(storyId);
		if (!TryGetLastestStroyId(m_CurStoryIndex + 1, out var lastestStoryIndex))
		{
			if (m_IsEnd != null && m_IsEnd.value)
			{
				TransmitDungeon();
			}
			m_EndOut.Call(m_Flow);
		}
		else
		{
			m_CurStoryIndex = lastestStoryIndex;
			PlayStory();
		}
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
