using System;
using System.Collections.Generic;
using UnityEngine;

public class BattleStoryContent
{
	public string scriptId;

	public int sortId;

	public string name;

	public string head;

	public string content;

	public string bgImage;

	public string bgMusic;

	public string contentAudio;

	public string effectAudio;

	public ShakeAndFlashType shakeType;

	public GridVector focusPos = GridVector.INVALID;

	public GridVector focusPosWhenTalking = GridVector.INVALID;

	public List<GridVector> importantGrids = new List<GridVector>();

	public string gridEffect;

	public List<GridVector> triggerBornPointPos = new List<GridVector>();

	public BattleStoryContent(IReadOnlyDictionary<string, string> info)
	{
		scriptId = info.get_Item("script_id");
		sortId = int.Parse(info.get_Item("sort_id"));
		try
		{
			name = info.get_Item("name").Replace("#self", LocalPlayer.inst.model.nickname);
			head = info.get_Item("talker_head");
			content = info.get_Item("content");
			bgImage = info.get_Item("bg");
			bgMusic = info.get_Item("bg_music");
			contentAudio = info.get_Item("content_audio");
			effectAudio = info.get_Item("effect_audio");
			shakeType = ((!(info.get_Item("shake") == string.Empty)) ? ((ShakeAndFlashType)int.Parse(info.get_Item("shake"))) : ShakeAndFlashType.None);
			focusPos = ((!(info.get_Item("focus_pos") == string.Empty)) ? GridVector.FromString(info.get_Item("focus_pos")) : GridVector.INVALID);
			focusPosWhenTalking = ((!(info.get_Item("focus_pos_when_talking") == string.Empty)) ? GridVector.FromString(info.get_Item("focus_pos_when_talking")) : GridVector.INVALID);
			ParseTriggerBornPos(info);
			string text = ((!info.ContainsKey("grid_effect")) ? string.Empty : info.get_Item("grid_effect"));
			text = text.TrimEnd(';');
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split(';');
				gridEffect = array[0];
				for (int i = 1; i < array.Length; i++)
				{
					importantGrids.Add(GridVector.FromString(array[i]));
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("战中剧情配置错误! scriptId:" + scriptId + "  sortId:" + sortId);
			Debug.LogError("BattleStoryContent error: " + ex.ToString());
		}
	}

	private void ParseTriggerBornPos(IReadOnlyDictionary<string, string> info)
	{
		if (!info.ContainsKey("trigger_born_point"))
		{
			return;
		}
		string text = info.get_Item("trigger_born_point");
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				triggerBornPointPos.Add(GridVector.FromString(array[i]));
			}
		}
	}
}
