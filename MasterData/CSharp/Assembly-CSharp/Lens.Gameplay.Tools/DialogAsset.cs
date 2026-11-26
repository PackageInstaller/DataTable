using System;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Playables;
using XLua;

namespace Lens.Gameplay.Tools;

[Serializable]
public class DialogAsset : PlayableBehaviour
{
	[Serializable]
	public class Dialog
	{
		public long dialogIndex;

		public bool pauseOnEnd = true;
	}

	[Tooltip("文字播放完毕后自动播放下一条的延迟")]
	[SerializeField]
	public float DISAPPEAR_DELAY = 2f;

	[Tooltip("每秒显示的字数")]
	public double playSpeed = 10.0;

	[SerializeField]
	public Dialog dialogs = new Dialog();

	private int currentContentIndex;

	private bool ignore_pause;

	private bool isShow;

	public LuaTable mLuaTable;

	public override void OnGraphStop(Playable playable)
	{
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (playable.GetTime() <= playable.GetDuration())
		{
			ShowContent((float)playable.GetTime());
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		CloseDialogUI();
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		base.OnPlayableDestroy(playable);
		CloseDialogUI();
	}

	public void CloseDialogUI()
	{
		if (isShow)
		{
			isShow = false;
			LuaManager.GetTable("L_Util")?.Get<LuaFunction>("hideDialogTip").Action();
		}
	}

	public void ShowDialogUI(string text, string name, int roleID, float oneCharTime, int bg)
	{
		if (!isShow)
		{
			isShow = true;
			LuaManager.GetTable("L_Util")?.Get<LuaFunction>("doDialogTip").Action(new dialogParams
			{
				roleID = roleID,
				name = name,
				desc = text,
				timeSpace = oneCharTime,
				background = bg
			});
		}
	}

	public void ResumeGame()
	{
		ignore_pause = true;
	}

	public void PlayTimeline()
	{
	}

	public void OnDialogFinished()
	{
	}

	public void ShowContent(float playerTime)
	{
	}

	public double CalcDisplayTime(string _string)
	{
		return (double)_string.Length / playSpeed + (double)DISAPPEAR_DELAY;
	}
}
