using System;
using System.Collections.Generic;
using CfgStory;
using Cysharp.Threading.Tasks;

namespace IQIGame.Onigao.GamePlay;

public class StoryPlayContext
{
	private Func<List<int>, List<int>, UniTask> _sendServiceFunc;

	private CfgStoryShow _curStoryFrament;

	private int _curChoiceOptionIndex;

	private readonly List<int> _idForOptions = new List<int>();

	private readonly List<int> _selectionIndexes = new List<int>();

	private bool _needSendServiceForce;

	public TbCfgStoryShow tbStory { get; private set; }

	public int currentIndex { get; private set; }

	public string storyName => tbStory.StoryName;

	public bool isSendedEndService { get; private set; }

	public StoryPlayContext(TbCfgStoryShow tbStory, int jumpCid)
	{
		this.tbStory = tbStory;
		if (jumpCid <= 0)
		{
			currentIndex = 0;
		}
		else
		{
			currentIndex = GetNewIndexByJumpId(jumpCid);
		}
	}

	public void InitMessageSend(Func<List<int>, List<int>, UniTask> sendServiceFunc)
	{
		_sendServiceFunc = sendServiceFunc;
	}

	public StoryPlayContext NextIndex()
	{
		currentIndex++;
		return this;
	}

	public StoryPlayContext JumpToIndex(int newIndex)
	{
		currentIndex = newIndex;
		return this;
	}

	public bool IsStoryEnd()
	{
		if (currentIndex >= tbStory.DataList.Count || currentIndex < 0)
		{
			return true;
		}
		return false;
	}

	public bool EnterCurrentStoryFragmentCfg(out CfgStoryShow storyCfg)
	{
		_curChoiceOptionIndex = -1;
		if (IsStoryEnd())
		{
			_curStoryFrament = (storyCfg = null);
			return false;
		}
		_curStoryFrament = (storyCfg = tbStory.DataList.get_Item(currentIndex));
		return true;
	}

	public int GetNewIndexByJumpId(int jumpId, int defaultValue = -1)
	{
		if (jumpId > 0 && tbStory.Id2IndexMapping.TryGetValue(jumpId, out var value))
		{
			return value;
		}
		return defaultValue;
	}

	public void SaveChoiceOption(int id, int selectIndex)
	{
		_curChoiceOptionIndex = selectIndex;
		_idForOptions.Add(id);
		_selectionIndexes.Add(selectIndex);
	}

	public bool CheckerStoryService()
	{
		if (_needSendServiceForce)
		{
			_needSendServiceForce = false;
			return true;
		}
		if (_curStoryFrament == null)
		{
			return false;
		}
		IReadOnlyList<int> readOnlyList = null;
		if (_curChoiceOptionIndex < 0)
		{
			readOnlyList = ((_curStoryFrament.Service.Count > 0) ? _curStoryFrament.Service.get_Item(0) : null);
		}
		else
		{
			readOnlyList = ((_curStoryFrament.Service.Count > _curChoiceOptionIndex) ? _curStoryFrament.Service.get_Item(_curChoiceOptionIndex) : null);
			if (_curStoryFrament.JumpID.get_Item(_curChoiceOptionIndex) == -1)
			{
				isSendedEndService = true;
				return true;
			}
		}
		if (_curStoryFrament.JumpID.Count > 0 && _curStoryFrament.JumpID.get_Item(0) == -1)
		{
			isSendedEndService = true;
			if (_curChoiceOptionIndex < 0)
			{
				_idForOptions.Add(_curStoryFrament.Id);
				_selectionIndexes.Add(0);
			}
			return true;
		}
		if (readOnlyList == null || readOnlyList.Count == 0)
		{
			return false;
		}
		if (_curChoiceOptionIndex < 0)
		{
			_idForOptions.Add(_curStoryFrament.Id);
			_selectionIndexes.Add(0);
		}
		return true;
	}

	public async UniTask SendStoryService()
	{
		await _sendServiceFunc(_idForOptions, _selectionIndexes);
		_idForOptions.Clear();
		_selectionIndexes.Clear();
	}

	public int SkipStory()
	{
		if (currentIndex < 0)
		{
			return -1;
		}
		int num = currentIndex;
		CfgStoryShow cfgStoryShow;
		bool flag;
		while (true)
		{
			if (num >= tbStory.DataList.Count || num < 0)
			{
				return -1;
			}
			cfgStoryShow = tbStory.DataList.get_Item(num);
			if (cfgStoryShow.JumpID.Count > 1)
			{
				return num;
			}
			flag = false;
			if (cfgStoryShow.Service.Count > 0 && cfgStoryShow.Service.get_Item(0).Count > 0)
			{
				flag = true;
				_needSendServiceForce = true;
				SaveChoiceOption(cfgStoryShow.Id, 0);
				_curChoiceOptionIndex = -1;
			}
			if (cfgStoryShow.JumpID.Count > 0 && cfgStoryShow.JumpID.get_Item(0) == -1)
			{
				break;
			}
			num = ((cfgStoryShow.JumpID.Count != 0) ? tbStory.Id2IndexMapping.get_Item(cfgStoryShow.JumpID.get_Item(0)) : (num + 1));
		}
		if (!flag)
		{
			SaveChoiceOption(cfgStoryShow.Id, 0);
			_curChoiceOptionIndex = -1;
		}
		isSendedEndService = true;
		return -1;
	}
}
