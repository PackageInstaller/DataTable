using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CaveRaidProcesserChapter : CaveRaidProcesser
{
	private enum EState
	{
		None,
		Teleport,
		Enter,
		Nodes,
		Exit
	}

	public CaveRaidChapterInfo chapterInfo;

	public int nodeIndex;

	private CaveRaidProcesserNode m_nodeProcesser;

	private EState m_curState;

	protected override void OnStart()
	{
		SetState(EState.Teleport);
	}

	private void SetState(EState _1)
	{
		m_curState = _1;
		switch (_1)
		{
		case EState.Teleport:
			sceneTask.SetPos(sceneTask.GetPos());
			AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_QianNianZhiYou");
			SetState(EState.Enter);
			break;
		case EState.Enter:
			if (isSkipping)
			{
				sceneTask.ActorEnter(null, _1: true);
				SetState(EState.Nodes);
				break;
			}
			sceneTask.ActorPrepareEnter();
			LoadingUITask.StopLoadingUITask(() =>
			{
				ShowIndexTip(StringTableId.StringTableId_CaveRaidChapterEnter);
				sceneTask.ActorEnter(() =>
				{
					SetState(EState.Nodes);
				});
			});
			break;
		case EState.Nodes:
			StartStateNodes();
			break;
		case EState.Exit:
			if (isSkipping)
			{
				sceneTask.ActorExit(null, _1: true);
				End();
				break;
			}
			if (chapterInfo.isLast)
			{
				CaveRaidResultUITask.StartTask(End);
				break;
			}
			ShowIndexTip(StringTableId.StringTableId_CaveRaidChapterExit);
			sceneTask.ActorExit(() =>
			{
				LoadingUITask.StartLoadingUITask(LoadingType.Black, End);
			});
			break;
		}
	}

	private void StartStateNodes()
	{
		m_nodeProcesser = null;
		int num = nodeIndex;
		nodeIndex++;
		CaveRaidNodeInfo valueSafely = chapterInfo.nodeInfoList.GetValueSafely(num);
		if (valueSafely == null)
		{
			SetState(EState.Exit);
			return;
		}
		CaveRaidProcesserNode caveRaidProcesserNode = null;
		switch (valueSafely.nodeType)
		{
		case MountainNodeType.MountainNodeType_Battle:
			caveRaidProcesserNode = new CaveRaidProcesserBattle();
			break;
		case MountainNodeType.MountainNodeType_Event:
			caveRaidProcesserNode = new CaveRaidProcesserEvent();
			break;
		}
		if (caveRaidProcesserNode != null)
		{
			caveRaidProcesserNode.nodeIndex = num;
			caveRaidProcesserNode.SetNodeInfo(valueSafely);
			caveRaidProcesserNode.Start(m_context, OnNodeProcesserEnd);
			m_nodeProcesser = caveRaidProcesserNode;
		}
		else
		{
			StartStateNodes();
		}
	}

	private void OnNodeProcesserEnd()
	{
		StartStateNodes();
	}

	private void ShowIndexTip(StringTableId _1)
	{
		string format = ConfigDataUtils._0024nGb(_1);
		ConfigDataNumberInfo configDataNumberInfo = ConfigDataLoader.Instance.GetConfigDataNumberInfo(chapterInfo.index + 1);
		TipWindowUITask.ShowTipWindow(string.Format(format, configDataNumberInfo.Complex));
	}

	protected override void OnContinue(object _1)
	{
		if (m_nodeProcesser != null)
		{
			m_nodeProcesser.Continue(_1);
		}
	}
}
