using System.Collections.Generic;

public class ScriptContent
{
	public string ScriptId;

	public string StoryTableName;

	public Dictionary<string, StoryContent> StoryContentDic = new Dictionary<string, StoryContent>();

	public ScriptContent(string storyTableName, string scriptId)
	{
		ScriptId = scriptId;
		StoryTableName = storyTableName;
		StoryContentDic = StoryManager.Inst.GetOneScriptStoryContent(storyTableName, scriptId);
	}

	public ScriptContent(string storyTableName, string scriptId, Dictionary<string, StoryContent> storyContentDic)
	{
		ScriptId = scriptId;
		StoryTableName = storyTableName;
		StoryContentDic = storyContentDic;
	}
}
