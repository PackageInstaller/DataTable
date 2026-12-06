using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class PageDungeonResult_Victory_BuddyPlay : MonoBehaviour
{
	[Header("Animator")]
	public Animator anim;

	public UIWidget animContent;

	[Header("头像")]
	public UI2DSprite uiSprite_portrait;

	public UI2DSprite uiSprite_box;

	[Header("标题")]
	public UILabel uiLabel_dungeonName;

	[Header("耗时")]
	public UILabel uiLabel_time;

	[Header("玩家经验")]
	public UILabel uiLabel_level;

	public DEffect_Letter de_exp;

	public UILabel uiLabel_exp;

	public UILabel uiLabel_expMax;

	public UILabel uiLabel_expAdd;

	public UI2DSprite uiSprite_exp;

	private TweenFillAmount _tween;

	private bool _canQuit = true;

	[Header("按钮")]
	public GameObject uiObj_buttonGrid;

	[Header("胜利特效")]
	public GameObject uiObj_effect;

	private Ctrl_DungeonResult _ctrl_result;

	private int _expAdd;

	private List<int> starStateList;

	public void Init()
	{
		animContent.alpha = 0f;
		_ctrl_result = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_DungeonResult>();
		if (_ctrl_result == null)
		{
			Debug.LogError("_ctrl_result null");
			return;
		}
		_ctrl_result.RP_RefreshVictoryPage();
		_expAdd = Singleton<PlayerManager>.Get().Master.CurrentPlayerExpGain;
		Singleton<PlayerManager>.Get().Master.CurrentPlayerExpGain = 0;
		GLMisc.SetActive(uiObj_effect, in_enable: false);
		GLMisc.SetActive(gameObject, in_enable: true);
		anim.SetBool("Show", value: true);
		anim.SetBool("Star", value: false);
		_tween = null;
		_canQuit = true;
	}

	public void CB_Quit()
	{
		if (!_canQuit)
		{
			StopExpEffect();
		}
		else
		{
			_ctrl_result.RP_QuitLevel();
		}
	}

	public void CB_NextOrRetry()
	{
		if (!_canQuit)
		{
			StopExpEffect();
		}
		else
		{
			_ctrl_result.RP_NextOrRetry();
		}
	}

	public void CB_CheckStatistics()
	{
		List<DCombater> list = new List<DCombater>();
		DCombatTeam manualCombatTeam = Singleton<DCombatManager>.Get().GetManualCombatTeam();
		if (manualCombatTeam != null && manualCombatTeam.Members != null)
		{
			for (int i = 0; i < manualCombatTeam.Members.Count; i++)
			{
				list.Add(manualCombatTeam.Members.get_Item(i).combater);
			}
		}
		CommonUI.ShowStatistics(list);
	}

	public void TweenAnim_AddPlayerExp()
	{
		Player master = Singleton<PlayerManager>.Get().Master;
		uiLabel_expAdd.text = "+" + _expAdd;
		RefreshPlayerExp(master.OriExp, _expAdd, master.OriLevel);
	}

	public void Anim_ShowTitle()
	{
		anim.SetBool("ShowTitle", value: true);
		GLMisc.SetActive(uiObj_effect, in_enable: true);
	}

	public void Anim_VictoryEnd()
	{
		TweenAnim_AddPlayerExp();
	}

	public void RefreshPlayerInfo(GameData_Portrait portraitData, GameData_Portrait boxData)
	{
		if (portraitData != null)
		{
			uiSprite_portrait.sprite2D = MonoSingleton<UIAtlasMgr>.Get().PortraitPlayer.GetSprite(portraitData.res);
		}
		else
		{
			uiSprite_portrait.sprite2D = null;
		}
		if (boxData != null)
		{
			uiSprite_box.sprite2D = MonoSingleton<UIAtlasMgr>.Get().PortraitPlayer.GetSprite(boxData.res);
		}
		else
		{
			uiSprite_box.sprite2D = null;
		}
		Player master = Singleton<PlayerManager>.Get().Master;
		uiLabel_expAdd.text = string.Empty;
		uiLabel_level.text = master.OriLevel.ToString("00");
		uiLabel_exp.text = master.OriExp.ToString();
		GameData_GamePlayer data = Singleton<DataHub>.Get().GetData<GameData_GamePlayer>(master.OriLevel);
		if (data != null)
		{
			uiLabel_expMax.text = "/" + data.needExp;
			uiSprite_exp.fillAmount = (float)master.OriExp / (float)data.needExp;
		}
	}

	public void RefreshTitle(GameData_Dungeon dungeonData, bool mainLine)
	{
		if (dungeonData != null)
		{
			uiLabel_dungeonName.text = dungeonData.name.Replace('|', ':');
		}
	}

	private void RefreshPlayerExp(int expOri, int expAdd, int level)
	{
		_canQuit = false;
		GameData_GamePlayer data = Singleton<DataHub>.Get().GetData<GameData_GamePlayer>(level);
		int total = expOri + expAdd;
		if (data == null)
		{
			return;
		}
		uiLabel_level.text = level.ToString("00");
		int max = data.needExp;
		uiLabel_expMax.text = "/" + max;
		PlayExpEffect(expOri, total, max, () =>
		{
			if (total >= max)
			{
				int num = level + 1;
				level = num;
				expOri = 0;
				total -= max;
				RefreshPlayerExp(expOri, total, level);
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_DungeonResult_ExpAnimEnd>()?.Invoke();
				_canQuit = true;
				GLMisc.SetActive(uiObj_buttonGrid, in_enable: true);
			}
		});
	}

	private void PlayExpEffect(int from, int to, int max, Action finish)
	{
		de_exp.Begin((float)from, (float)to, 1f, 0.04f, (Action<float>)null, (Action)null);
		uiSprite_exp.fillAmount = (float)from / (float)max;
		_tween = UITweener.Begin<TweenFillAmount>(uiSprite_exp.gameObject, 1f);
		_tween.from = uiSprite_exp.fillAmount;
		_tween.to = (float)Mathf.Min(to, max) / (float)max;
		_tween.method = UITweener.Method.EaseOut;
		_tween.SetOnFinished(() =>
		{
			finish?.Invoke();
			_tween = null;
		});
	}

	private void StopExpEffect()
	{
		_tween?.Finish();
		_tween = null;
		Singleton<SignalManager>.Get().Find<Signal_DungeonResult_ExpAnimEnd>()?.Invoke();
		_canQuit = true;
		GLMisc.SetActive(uiObj_buttonGrid, in_enable: true);
	}

	public void RefreshStatistics(List<VecFloat2> listStatistics)
	{
		if (listStatistics != null && listStatistics.Count > 1)
		{
			uiLabel_time.text = Misc.SecondsFormattedString((long)listStatistics.get_Item(1).x);
		}
	}
}
