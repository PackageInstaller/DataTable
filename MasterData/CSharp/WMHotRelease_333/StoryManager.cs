using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class StoryManager
{
	private static StoryManager _inst;

	public StoryDialogCtrl _dialog;

	private Dictionary<string, ScriptContent> _scriptContent = new Dictionary<string, ScriptContent>();

	public List<string> _prologueStory = new List<string> { "10067", "10068" };

	public List<string> descList = new List<string> { "点击同意", "点击打断", "点击回答", "点击回答2", "点击询问" };

	public List<string> _branchSortLogDic = new List<string>();

	private int j = 1;

	public static StoryManager Inst
	{
		get
		{
			if (_inst == null)
			{
				_inst = new StoryManager();
			}
			return _inst;
		}
	}

	public StoryDialogCtrl storyDialogCtrl
	{
		[CompilerGenerated]
		get
		{
			return _dialog;
		}
	}

	public void Init()
	{
	}

	public Dictionary<string, StoryContent> GetOneScriptStoryContent(string storyTableName, string scriptId)
	{
		string text = "t_story_content";
		if (storyTableName != "1")
		{
			text = text + "_" + storyTableName;
		}
		Dictionary<string, StoryContent> dictionary = new Dictionary<string, StoryContent>();
		if (scriptId != "10067")
		{
			return dictionary;
		}
		List<IReadOnlyDictionary<string, string>> list = LogicCache.DicSP1StoryByScriptId.get_Item(scriptId);
		for (int i = 0; i < list.Count; i++)
		{
			StoryContent storyContent = new StoryContent(list.get_Item(i));
			dictionary.Add(storyContent.sortId, storyContent);
			if (_prologueStory.Contains(scriptId) && storyContent.type == StoryContent.ContentType.Branch)
			{
				_branchSortLogDic.Add(scriptId + ";" + storyContent.sortId + ";0_" + j + ";" + descList.get_Item((j < descList.Count) ? (j - 1) : (descList.Count - 1)));
				j++;
			}
		}
		return dictionary;
	}

	public ScriptContent GetOneScriptContent(string storyTableName, string scriptId)
	{
		if (_scriptContent.ContainsKey(scriptId))
		{
			return _scriptContent.get_Item(scriptId);
		}
		ScriptContent value = new ScriptContent(storyTableName, scriptId);
		_scriptContent.Add(scriptId, value);
		return _scriptContent.get_Item(scriptId);
	}

	public void ShowStoryDialog(string storyTableName, string scriptId, int storyLineID, int storyType, string mapName, string mapId, CallBackVoid onStoryFinish, bool isOnlyStory = false)
	{
		if (_dialog == null)
		{
			_dialog = StoryDialogCtrl.GetDialog(UIRootCtrl.inst.storyAnchor);
		}
		_dialog.InitAndShow(storyTableName, scriptId, storyLineID, storyType, mapName, mapId, onStoryFinish, isOnlyStory);
	}

	public void ForceClose()
	{
		if (_dialog != null)
		{
			_dialog.ForceClear();
		}
	}
}
