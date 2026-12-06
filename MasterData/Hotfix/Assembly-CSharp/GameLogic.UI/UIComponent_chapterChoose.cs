using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_chapterChoose : UIComponentBase
{
	private static readonly string CHAPTER_BG_PATH = "Chapter";

	[Header("背景图")]
	public UITexture uiTextre_bg;

	[Header("困难模式")]
	public GameObject uiObj_hard;

	[Header("进度")]
	public GameObject uiObj_prog;

	public UILabel uiLabel_prog;

	public UI2DSprite uiSprite_prog;

	[Header("锁定状态")]
	public GameObject uiObj_lock;

	public GameObject[] arrObj_lockMask;

	public UILabel uiLabel_lock;

	[Header("解锁动画")]
	public Animation uiAnim_lock;

	[Header("困难标签")]
	public Animation uiAnim_hard;

	private CompChapter _chapter = CompChapter.Default;

	public CompChapter CompChapter => _chapter;

	public override void Reset()
	{
		_chapter = CompChapter.Default;
	}

	public override void DoClick()
	{
		base.DoClick();
		Singleton<SignalManager>.Get().Find<Signal_Flush_Chapter_EnterChapter>()?.Invoke(_chapter);
	}

	public void Init(CompChapter data)
	{
		if (data.Valid())
		{
			_chapter = data;
			RefreshInfo(data.Chapter);
			RefreshProg(data);
			RefreshDiff(data.Chapter);
		}
	}

	public void RefreshInfo(GameData_DungeonChapter chapterData)
	{
		if (chapterData != null)
		{
			uiTextre_bg.mainTexture = GLMisc.LoadUITexture(chapterData.pic, CHAPTER_BG_PATH);
		}
	}

	public void RefreshProg(CompChapter chapter)
	{
		if (!chapter.Valid())
		{
			return;
		}
		int count = chapter.DramaList.Count;
		int num = 0;
		Dictionary<int, DungeonHistory> dungeonHistory = Singleton<DungeonDataManager>.Get().DungeonHistory;
		for (int i = 0; i < count; i++)
		{
			int iD = chapter.DramaList.get_Item(i).ID;
			if (iD > 0 && dungeonHistory.ContainsKey(iD))
			{
				num++;
			}
		}
		float num2 = (float)num / (float)count;
		uiSprite_prog.fillAmount = num2;
		uiLabel_prog.text = Mathf.FloorToInt(num2 * 100f) + "%";
	}

	public void RefreshDiff(GameData_DungeonChapter chapterData)
	{
		if (chapterData != null)
		{
			if (chapterData.diff == 1)
			{
				GLMisc.SetActive(uiObj_hard, in_enable: true);
				uiAnim_hard.Play("UI_SwitchHardlabel_label");
			}
			else
			{
				GLMisc.SetActive(uiObj_hard, in_enable: false);
			}
		}
	}

	public void RefreshLockState(bool isLock, bool prepare, GameData_DungeonChapter chapter)
	{
		GLMisc.SetActive(uiObj_prog, !isLock && !prepare);
		GLMisc.SetActive(uiObj_lock, isLock);
		GLMisc.SetActive(arrObj_lockMask, isLock | prepare);
		GLMisc.SetActive(uiAnim_lock.gameObject, prepare);
		if (!GLMisc.CheckChapterLock(chapter, out var listLocked))
		{
			return;
		}
		if (chapter.playerLevel > Singleton<PlayerManager>.Get().Master.Level)
		{
			uiLabel_lock.text = string.Format(Localization.Get("UI_ChapterPlayerLimit"), chapter.playerLevel);
		}
		else if (listLocked.Count > 0)
		{
			GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(listLocked.get_Item(0));
			if (data != null)
			{
				uiLabel_lock.text = GLMisc.StringText("Common_DungeonLock_Tip3", data.name);
			}
		}
	}

	public void RefreshSize(float rate)
	{
		transform.localScale = new Vector3(rate, rate, rate);
	}

	public void PlayUnlockAnim()
	{
		GLMisc.SetActive(uiObj_lock, in_enable: false);
		GLMisc.SetActive(uiAnim_lock.gameObject, in_enable: true);
		float animationDuration = uiAnim_lock.GetAnimationDuration("UI_lock");
		uiAnim_lock.Play();
		if (animationDuration > 0f)
		{
			GameTimer.Create(animationDuration, null, () =>
			{
				GLMisc.SetActive(uiObj_prog, in_enable: true);
				GLMisc.SetActive(arrObj_lockMask, in_enable: false);
			});
		}
		else
		{
			GLMisc.SetActive(uiObj_prog, in_enable: true);
			GLMisc.SetActive(arrObj_lockMask, in_enable: false);
		}
	}
}
