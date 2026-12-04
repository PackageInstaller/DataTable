using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UINewStoryChapter : UIBaseWindow
{
	protected class UIB_UINewStoryChapter
	{
		public ExText txt_Title { get; protected set; }

		public ExRawImage image_Background { get; protected set; }

		public ExRawImage image_CG { get; protected set; }

		public GameObject chapterItem { get; protected set; }

		public GameObject topLeftBack { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("txt_Title", out var value);
			txt_Title = value;
			__binding.TryGetVariableValue<ExRawImage>("image_Background", out var value2);
			image_Background = value2;
			__binding.TryGetVariableValue<ExRawImage>("image_CG", out var value3);
			image_CG = value3;
			__binding.TryGetVariableValue<GameObject>("chapterItem", out var value4);
			chapterItem = value4;
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value5);
			topLeftBack = value5;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UINewStoryChapter",
		layer = EUILayer.Normal,
		isFullScreen = true
	};

	private ListScrollAdapter<UIN_SoulPlotChapterItem> _items;

	private readonly List<UIN_SoulPlotChapterItem.ChapterItem> _chapterData = new List<UIN_SoulPlotChapterItem.ChapterItem>();

	private readonly Dictionary<int, UIN_SoulPlotChapterItem.ChapterItem> _chapterMap = new Dictionary<int, UIN_SoulPlotChapterItem.ChapterItem>();

	private SoulData _soul;

	private CfgSoulPlotGroup _groupConfig;

	private int _selectChapterId;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UINewStoryChapter ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UINewStoryChapter();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_items = InitListScroll<UIN_SoulPlotChapterItem>(ui.chapterItem, OnChapterChanged);
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
	}

	protected override void OnShow(UIBaseData data)
	{
		if (data is UD_NewStoryChapter { soul: not null } uD_NewStoryChapter)
		{
			CfgSoulPlotGroup cfgSoulPlotGroup = TableCenter.soulPlotGroup.Get(uD_NewStoryChapter.groupId);
			if (cfgSoulPlotGroup == null)
			{
				LogGame.LogError($"[UINewStoryChapter] Group config not found. groupId={uD_NewStoryChapter.groupId}");
				Close();
				return;
			}
			_soul = uD_NewStoryChapter.soul;
			_groupConfig = cfgSoulPlotGroup;
			_selectChapterId = uD_NewStoryChapter.selectChapterId;
			Refresh();
		}
		else
		{
			LogGame.LogError("[UINewStoryChapter] Invalid window data.");
			Close();
		}
	}

	protected override void OnHide()
	{
		Singleton<SoulModule>.Instance.RefreshRedDotDelay();
		ReleaseChapterData();
		ResetImages();
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<SoulData>(MsgEventType.NewMemoryChanged, OnNewMemoryChanged);
	}

	protected override void OnDispose()
	{
		ReleaseChapterData();
		_soul = null;
		_groupConfig = null;
	}

	private void Refresh()
	{
		Singleton<SoulModule>.Instance.RefreshRedDotDelay();
		ReleaseChapterData();
		ResetImages();
		ui.txt_Title.text = _groupConfig.Name;
		RefreshImages();
		if (!TableCenter.soulPlotChapter.GroupIdMap.TryGetValue(_groupConfig.Id, out var value))
		{
			_items.RefillCells(0);
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			int num = value.get_Item(i);
			CfgSoulPlotChapter cfgSoulPlotChapter = TableCenter.soulPlotChapter.Get(num);
			if (cfgSoulPlotChapter == null)
			{
				LogGame.LogError($"[UINewStoryChapter] Chapter config not found. groupId={_groupConfig.Id}, chapterId={num}");
				continue;
			}
			UIN_SoulPlotChapterItem.ChapterItem chapterItem = ClassPool<UIN_SoulPlotChapterItem.ChapterItem>.Get();
			chapterItem.cid = num;
			chapterItem.config = cfgSoulPlotChapter;
			chapterItem.soul = _soul;
			_chapterData.Add(chapterItem);
			_chapterMap.set_Item(num, chapterItem);
		}
		_items.RefillCells(_chapterData.Count);
	}

	private void OnChapterChanged(UIN_SoulPlotChapterItem item, int index)
	{
		UIN_SoulPlotChapterItem.ChapterItem lastChapterItem = ((index > 0) ? _chapterData.get_Item(index - 1) : null);
		UIN_SoulPlotChapterItem.ChapterItem chapterItem = _chapterData.get_Item(index);
		item.SetChapterIndex(index + 1);
		item.Refresh(chapterItem, chapterItem.IsComplete(), lastChapterItem, OnChapterClicked);
		item.CheckRedPoint();
	}

	private void OnChapterClicked(int chapterId)
	{
		if (_chapterMap.TryGetValue(chapterId, out var value) && value?.config != null)
		{
			CfgSoulPlotChapter config = value.config;
			if (config.StoryDialog == 0)
			{
				LogGame.LogError($"[UINewStoryChapter] StoryDialog is 0. groupId={config.SoulPlotGroupId}, chapterId={config.Id}, storyDialog={config.StoryDialog}");
				return;
			}
			_selectChapterId = chapterId;
			Singleton<SoulModule>.Instance.StartSoulPlot(chapterId, value.IsComplete()).Forget();
		}
	}

	private void OnNewMemoryChanged(SoulData soul)
	{
		if (soul != null && _groupConfig != null && soul.cid == _groupConfig.SoulId)
		{
			_soul = soul;
			Refresh();
		}
	}

	private void RefreshImages()
	{
		if (!string.IsNullOrEmpty(_groupConfig.SoulBgImage))
		{
			ui.image_Background.gameObject.SetActive(value: true);
			SetRawImageTexture(ui.image_Background, _groupConfig.SoulBgImage_fullPath);
		}
		if (!string.IsNullOrEmpty(_groupConfig.SoulCgImage))
		{
			ui.image_CG.gameObject.SetActive(value: true);
			SetRawImageTexture(ui.image_CG, _groupConfig.SoulCgImage_fullPath);
		}
	}

	private void ResetImages()
	{
		ui.image_Background.gameObject.SetActive(value: false);
		ui.image_CG.gameObject.SetActive(value: false);
	}

	private void ReleaseChapterData()
	{
		for (int i = 0; i < _chapterData.Count; i++)
		{
			ClassPool.Put(_chapterData.get_Item(i));
		}
		_chapterData.Clear();
		_chapterMap.Clear();
	}
}
