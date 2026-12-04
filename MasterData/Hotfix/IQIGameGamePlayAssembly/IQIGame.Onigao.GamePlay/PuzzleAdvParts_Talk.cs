using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class PuzzleAdvParts_Talk : PuzzleAdvParts
{
	private const int StoryNpc_Image = 1;

	private const int StoryNpc_L2d = 2;

	private const int StoryNpc_Spine = 3;

	private UIItemPool<UIN_PuzzleTalkOptionItem> _optionPool;

	private AutoResetUniTaskCompletionSource _talkTask;

	private CfgPuzzleAdvTalk _curTalkConfig;

	private PuzzleBehaviorController _controller;

	private bool _partComplete;

	private int _uniAnim;

	private int _storyNpcType;

	private string _curNpcPath;

	private int _animVersion;

	private int _talkVersion;

	private Action<int> _onOptionClicked;

	private float _curTalkTime;

	private Action<int> onOptionClicked
	{
		get
		{
			if (_onOptionClicked == null)
			{
				_onOptionClicked = OnOptionClicked;
			}
			return _onOptionClicked;
		}
	}

	private float curTalkTime
	{
		get
		{
			return _curTalkTime;
		}
		set
		{
			_curTalkTime = value;
			if ((bool)_controller && (bool)_controller.nextGameObject)
			{
				if (_curTalkTime > 1f)
				{
					_controller.nextGameObject.SetActive(value: true);
				}
				else if (_curTalkTime <= 0f)
				{
					_controller.nextGameObject.SetActive(value: false);
				}
			}
		}
	}

	protected override bool OnOpenParts()
	{
		_partComplete = false;
		Talk().Forget();
		return false;
	}

	public override void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		base.OnUpdate(deltaTime, unscaledDeltaTime);
		if (isOpened)
		{
			curTalkTime += deltaTime;
		}
	}

	private async UniTaskVoid Talk()
	{
		PuzzleBehaviorController puzzleBehaviorController = Singleton<PuzzleAdvModule>.Instance.manualEntity?.controller;
		if (!(Singleton<PuzzleAdvModule>.Instance.manualEntity?.gameObject))
		{
			return;
		}
		if (!puzzleBehaviorController || puzzleBehaviorController.type != EPuzzle2DPartsType.Talk)
		{
			if (puzzleBehaviorController == null)
			{
				LogGame.LogWarning($"解密{cid}未找到对应的对话控制器，应已经被移除");
			}
			else
			{
				LogGame.LogError($"预设{puzzleBehaviorController.name} 与 {cid} 机关类型不匹配");
			}
			return;
		}
		CfgPuzzleAdvParts cfgPuzzleAdvParts = TableCenter.puzzleAdvParts.Get(cid);
		if (puzzleBehaviorController.optionParent != null)
		{
			puzzleBehaviorController.optionParent.gameObject.SetActive(value: false);
		}
		puzzleBehaviorController.RegisterOnTalkClicked(OnTalkClicked);
		_optionPool = new UIItemPool<UIN_PuzzleTalkOptionItem>(puzzleBehaviorController.optionPrefab);
		CancelTalkTask();
		_talkTask = AutoResetUniTaskCompletionSource.Create();
		_controller = puzzleBehaviorController;
		UniTask task = _talkTask.Task;
		ShowTalk(cfgPuzzleAdvParts.Param.get_Item(0));
		BeginOperation();
		try
		{
			await task;
		}
		finally
		{
			EndOperation();
		}
		if (isActive)
		{
			Close();
		}
	}

	private void ShowTalk(int talkId)
	{
		if (_controller == null)
		{
			return;
		}
		_talkVersion++;
		if (_curTalkConfig != null)
		{
			if (_curTalkConfig.GetClue.Count > 0)
			{
				Singleton<PuzzleAdvModule>.Instance.GotClue(_curTalkConfig.GetClue).Forget();
			}
			if (_curTalkConfig.DelClue.Count > 0)
			{
				for (int i = 0; i < _curTalkConfig.DelClue.Count; i++)
				{
					Singleton<PuzzleAdvModule>.Instance.RemoveClue(_curTalkConfig.DelClue.get_Item(i));
				}
			}
		}
		if (talkId < 0)
		{
			_partComplete = talkId == -1;
			if (_talkTask != null)
			{
				AutoResetUniTaskCompletionSource talkTask = _talkTask;
				_talkTask = null;
				talkTask.TrySetResult();
			}
			return;
		}
		_curTalkConfig = TableCenter.puzzleAdvTalk.Get(talkId);
		curTalkTime = 0f;
		if (!string.IsNullOrEmpty(_curTalkConfig.BG))
		{
			manualUI.SetRawImage(_controller.bg, _curTalkConfig.BG_fullPath);
		}
		if (_curTalkConfig.BGPositon.Count > 1)
		{
			_controller.bg.transform.localPosition = new Vector3(_curTalkConfig.BGPositon.get_Item(0), _curTalkConfig.BGPositon.get_Item(1), 0f);
		}
		if (_curTalkConfig.StoryNpcType > 0)
		{
			CfgStoryNpc cfgStoryNpc = TableCenter.storyNpc.Get(_curTalkConfig.StoryNpc);
			switch (_curTalkConfig.StoryNpcType)
			{
			case 1:
				SetImage(cfgStoryNpc.BodyPrefab_fullPath, 1);
				break;
			case 2:
				SetUniAnim(_curTalkConfig, UniAnimType.Live2D, _controller.roleCanvas.currCav.sortingLayerName, _controller.roleCanvas.currCav.sortingOrder).Forget();
				break;
			case 3:
				SetUniAnim(_curTalkConfig, UniAnimType.Spine, string.Empty, 0).Forget();
				break;
			}
		}
		if ((bool)_controller.optionParent)
		{
			_controller.optionParent.gameObject.SetActive(_curTalkConfig.Type == 2);
		}
		if ((bool)_controller.itemGameObject)
		{
			_controller.itemGameObject.SetActive(_curTalkConfig.Type == 3);
		}
		switch (_curTalkConfig.Type)
		{
		case 1:
			if (!string.IsNullOrEmpty(_curTalkConfig.Desc) && (bool)_controller.talkText)
			{
				_controller.talkText.text = _curTalkConfig.Desc;
			}
			if (!string.IsNullOrEmpty(_curTalkConfig.Name) && (bool)_controller.talkSpeakerName)
			{
				_controller.talkSpeakerName.text = _curTalkConfig.Name;
			}
			break;
		case 2:
		{
			foreach (UIN_PuzzleTalkOptionItem listItem in _optionPool.listItems)
			{
				listItem.Refresh(0, string.Empty, null, null);
			}
			_optionPool.HideAll();
			for (int j = 0; j < _curTalkConfig.OptionText.Count; j++)
			{
				string value = _curTalkConfig.OptionText.get_Item(j);
				if (string.IsNullOrEmpty(value))
				{
					break;
				}
				IReadOnlyList<int> readOnlyList = _curTalkConfig.OptionPreClue.get_Item(j);
				List<int> list = ListPool<int>.Get();
				for (int k = 0; k < readOnlyList.Count; k++)
				{
					int num = _curTalkConfig.OptionPreClue.get_Item(j).get_Item(k);
					if (num > 0 && !Singleton<PuzzleAdvModule>.Instance.ExistClue(num))
					{
						list.Add(num);
					}
				}
				if (list.Count > 0 && !_curTalkConfig.IsShow.get_Item(j))
				{
					ListPool<int>.Put(list);
					continue;
				}
				if (list.Count <= 0)
				{
					ListPool<int>.Put(list);
					list = null;
				}
				_optionPool.GetOne().Refresh(j, value, list, onOptionClicked);
			}
			_controller.optionParent.gameObject.SetActive(value: true);
			break;
		}
		case 3:
			if ((bool)_controller.itemImage)
			{
				CfgPuzzleAdvClue cfgPuzzleAdvClue = TableCenter.puzzleAdvClue.Get(_curTalkConfig.ShowClue);
				manualUI.SetSprite(_controller.itemImage, cfgPuzzleAdvClue.icon_fullPath);
			}
			break;
		}
	}

	private void SetImage(string npcPath, int type)
	{
		_animVersion++;
		if (_uniAnim > 0)
		{
			Singleton<UniAnimModule>.Instance.Remove(_uniAnim);
			_uniAnim = 0;
		}
		manualUI.HideModel();
		manualUI.ShowModel(npcPath, _controller.roleParent);
		_storyNpcType = type;
		_curNpcPath = npcPath;
	}

	private async UniTaskVoid SetUniAnim(CfgPuzzleAdvTalk config, UniAnimType animType, string layerName, int orderLayer)
	{
		int version = ++_animVersion;
		CfgStoryNpc cfgStoryNpc = TableCenter.storyNpc.Get(config.StoryNpc);
		int type;
		string npcPath;
		switch (animType)
		{
		default:
			return;
		case UniAnimType.Live2D:
			type = 2;
			npcPath = cfgStoryNpc.Live2D;
			break;
		case UniAnimType.Spine:
			type = 3;
			npcPath = cfgStoryNpc.Spine;
			break;
		}
		manualUI.HideModel();
		if (_uniAnim > 0 && (_storyNpcType != type || _curNpcPath != npcPath))
		{
			Singleton<UniAnimModule>.Instance.Remove(_uniAnim);
			_uniAnim = 0;
		}
		if (_uniAnim > 0)
		{
			_storyNpcType = type;
			_curNpcPath = npcPath;
			if (config.StoryNpcAction > 0)
			{
				Singleton<UniAnimModule>.Instance.Get(_uniAnim).PlayAction(config.StoryNpcAction).Forget();
			}
			return;
		}
		BeginOperation();
		try
		{
			int num = await Singleton<UniAnimModule>.Instance.CreateAsync(animType, npcPath, _controller.roleParent, layerName, orderLayer, isInteractive: false);
			if (num <= 0)
			{
				return;
			}
			if (version != _animVersion || _curTalkConfig != config)
			{
				Singleton<UniAnimModule>.Instance.Remove(num);
				return;
			}
			_storyNpcType = type;
			_curNpcPath = npcPath;
			_uniAnim = num;
			if (_uniAnim > 0 && config.StoryNpcAction > 0)
			{
				Singleton<UniAnimModule>.Instance.Get(_uniAnim).PlayAction(config.StoryNpcAction).Forget();
			}
		}
		finally
		{
			EndOperation();
		}
	}

	private void OnTalkClicked()
	{
		if (!Singleton<PuzzleAdvModule>.Instance.isInputBlocked && _curTalkConfig != null && (_curTalkConfig.Type == 1 || _curTalkConfig.Type == 3))
		{
			ShowTalk(_curTalkConfig.NextDescID);
		}
	}

	private void OnOptionClicked(int index)
	{
		if (Singleton<PuzzleAdvModule>.Instance.isInputBlocked)
		{
			return;
		}
		CfgPuzzleAdvTalk config = _curTalkConfig;
		if (config == null || config.Type != 2)
		{
			return;
		}
		int nextTalk = config.OptionNextTalk.get_Item(index);
		if (config.CloseTip == index + 1)
		{
			int version = _talkVersion;
			PuzzleAdvContext partsContext = context;
			int partsCid = cid;
			UIPuzzleAdvManual ui = manualUI;
			int showVersion = ui.showVersion;
			NoticeModule.ShowNotice(20114, () =>
			{
				if (partsContext.isActive && ui.showVersion == showVersion && !Singleton<PuzzleAdvModule>.Instance.isInputBlocked && partsContext.FindParts(partsCid) is PuzzleAdvParts_Talk puzzleAdvParts_Talk && puzzleAdvParts_Talk._talkVersion == version && puzzleAdvParts_Talk._curTalkConfig == config)
				{
					puzzleAdvParts_Talk.ShowTalk(nextTalk);
				}
			}, null, null);
		}
		else
		{
			ShowTalk(nextTalk);
		}
	}

	protected override bool Check()
	{
		return _partComplete;
	}

	public override void Release()
	{
		_talkVersion++;
		_animVersion++;
		if (_controller != null)
		{
			_controller.RegisterOnTalkClicked(null);
		}
		UIItemPool<UIN_PuzzleTalkOptionItem> optionPool = _optionPool;
		int uniAnim = _uniAnim;
		UIPuzzleAdvManual uIPuzzleAdvManual = manualUI;
		_curTalkConfig = null;
		_controller = null;
		_optionPool = null;
		_uniAnim = 0;
		_curTalkTime = 0f;
		_storyNpcType = 0;
		_curNpcPath = null;
		CancelTalkTask();
		if (optionPool != null)
		{
			foreach (UIN_PuzzleTalkOptionItem listItem in optionPool.listItems)
			{
				listItem.Refresh(0, string.Empty, null, null);
			}
			optionPool.Dispose();
		}
		if (uniAnim > 0)
		{
			Singleton<UniAnimModule>.Instance.Remove(uniAnim);
		}
		uIPuzzleAdvManual?.HideModel();
		base.Release();
	}

	private void CancelTalkTask()
	{
		if (_talkTask != null)
		{
			AutoResetUniTaskCompletionSource talkTask = _talkTask;
			_talkTask = null;
			talkTask.TrySetCanceled();
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		_talkVersion = 0;
		_animVersion = 0;
		_curTalkConfig = null;
		_controller = null;
		_onOptionClicked = null;
		_optionPool?.Dispose();
		_optionPool = null;
		_curTalkTime = 0f;
		_partComplete = false;
		if (_uniAnim > 0)
		{
			Singleton<UniAnimModule>.Instance.Remove(_uniAnim);
			_uniAnim = 0;
		}
		_storyNpcType = 0;
		_curNpcPath = null;
	}
}
