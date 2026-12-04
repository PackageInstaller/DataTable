using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIStoryReview : UIBaseWindow
{
	protected class UIB_UIStoryReview
	{
		public GameObject mould_01 { get; protected set; }

		public ExLoopVerticalScrollRect reviewScroll { get; protected set; }

		public ExButtonBack button_Close { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("mould_01", out var value);
			mould_01 = value;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("reviewScroll", out var value2);
			reviewScroll = value2;
			__binding.TryGetVariableValue<ExButtonBack>("button_Close", out var value3);
			button_Close = value3;
		}
	}

	public class StoryReviewData : IReusableClass
	{
		public string name;

		public string contents;

		public uint MaxStore => 20u;

		public void OnReset()
		{
			name = null;
			contents = null;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIStoryReview",
		layer = EUILayer.Normal
	};

	private LoopScrollAdapter<UIN_StoryReviewItem> _review;

	private readonly List<StoryReviewData> _reviewData = new List<StoryReviewData>();

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIStoryReview ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIStoryReview();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		UIN_StoryReviewItem.initRefreshing = true;
		_review = InitLoopScroll<UIN_StoryReviewItem>(ui.reviewScroll, OnReviewChanged);
	}

	protected override void OnShow(UIBaseData data)
	{
		_reviewData.Clear();
		if (Singleton<StoryManager>.Instance.contextHistory == null || Singleton<StoryManager>.Instance.context == null)
		{
			Close();
			return;
		}
		for (int i = 0; i < Singleton<StoryManager>.Instance.contextHistory.Count; i++)
		{
			StoryContext storyContext = Singleton<StoryManager>.Instance.contextHistory.get_Item(i);
			AddHistoryData(storyContext.config, storyContext.history);
		}
		StoryConfig config = Singleton<StoryManager>.Instance.context.config;
		List<(int, int)> history = Singleton<StoryManager>.Instance.context.history;
		AddHistoryData(config, history);
		if (_reviewData.Count > 0)
		{
			_review.RefillCellsToIndex(_reviewData.Count, _reviewData.Count - 1);
			UIN_StoryReviewItem.initRefreshing = false;
		}
		else
		{
			UIN_StoryReviewItem.initRefreshing = false;
			Close();
		}
	}

	protected override void OnHide()
	{
		for (int i = 0; i < _reviewData.Count; i++)
		{
			ClassPool.Put(_reviewData.get_Item(i));
		}
		_reviewData.Clear();
	}

	protected override void AddUGUIListener()
	{
		ui.button_Close.onClick.AddListener(Close);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnReviewChanged(UIN_StoryReviewItem cell, int index)
	{
		if (index >= 0 && index < _reviewData.Count)
		{
			cell.ShowReview(_reviewData.get_Item(index));
		}
	}

	private void AddHistoryData(StoryConfig config, List<(int, int)> history)
	{
		for (int i = 0; i < history.Count; i++)
		{
			int item = history.get_Item(i).Item1;
			int item2 = history.get_Item(i).Item2;
			StoryNodeConfig storyNodeConfig = config.nodes.get_Item(item);
			if (storyNodeConfig.customConfig.TryGetValue(EStoryNodeType.Normal, out var value) && value is StoryNode_Normal storyNode_Normal)
			{
				StoryReviewData storyReviewData = ClassPool.Get<StoryReviewData>();
				if (storyNode_Normal.speakerID > 0)
				{
					CfgStoryNpc cfgStoryNpc = TableCenter.storyNpc.Get(storyNode_Normal.speakerID);
					if (cfgStoryNpc != null)
					{
						storyReviewData.name = cfgStoryNpc.Name;
					}
				}
				else if (storyNode_Normal.speakerID < 0)
				{
					storyReviewData.name = "{PlayerName}";
				}
				else
				{
					storyReviewData.name = storyNode_Normal.speaker;
				}
				if (GameDataCenter.PlayerData != null)
				{
					storyReviewData.name = storyReviewData.name.Replace("{PlayerName}", GameDataCenter.PlayerData.playerName);
				}
				storyReviewData.contents = GetContents(storyNode_Normal.contents);
				if (!string.IsNullOrEmpty(storyReviewData.contents) || !string.IsNullOrEmpty(storyReviewData.name))
				{
					_reviewData.Add(storyReviewData);
				}
			}
			if (storyNodeConfig.customConfig.TryGetValue(EStoryNodeType.Option, out value) && value is StoryNode_Option storyNode_Option && item2 >= 0 && item2 < storyNode_Option.choose.Count)
			{
				StoryReviewData storyReviewData2 = ClassPool.Get<StoryReviewData>();
				storyReviewData2.contents = GetContents(storyNode_Option.choose.get_Item(item2).contents);
				_reviewData.Add(storyReviewData2);
			}
		}
	}

	private string GetContents(string content)
	{
		if (GameDataCenter.PlayerData != null)
		{
			content = content.Replace("{PlayerName}", GameDataCenter.PlayerData.playerName);
		}
		return content;
	}
}
