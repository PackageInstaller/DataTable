using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using Framework.State;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameStates;
using GameLogic.Helper;
using GameLogic.WorldModule;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class PageDungeonResult_Victory : MonoBehaviour
{
	private static readonly int REWARD_POSY_WITH_STAR = -419;

	private static readonly int REWARD_POSY_WITHOUT_STAR = -14;

	private static readonly int BUTTON_OFFSET_X_L = -196;

	private static readonly int BUTTON_OFFSET_X_R = 203;

	private static readonly int LEVEL_STAR_COUNT = 3;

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

	[Header("分支评分")]
	public GameObject uiObj_branchRes;

	[Header("评星")]
	public Transform trans_starItem;

	public Transform trans_starItemParent;

	public UILayoutTable layoutTable_star;

	private List<UINode_DungeonResultStar> resultStars = new List<UINode_DungeonResultStar>();

	[Header("玩家经验")]
	public UILabel uiLabel_level;

	public DEffect_Letter de_exp;

	public UILabel uiLabel_exp;

	public UILabel uiLabel_expMax;

	public UILabel uiLabel_expAdd;

	public UI2DSprite uiSprite_exp;

	private TweenFillAmount _tween;

	private bool _canQuit = true;

	[Header("角色列表")]
	public UICtrl_LevelResult_buddyExp uiCtrl_buddyLikeExp;

	[Header("掉落列表")]
	public GameObject uiObj_reward;

	public UICtrl_LevelResult_reward uiCtrl_reward;

	[Header("按钮")]
	public GameObject uiObj_buttonGrid;

	public GameObject uiObj_btnRetry;

	public GameObject uiObj_btnBack;

	public UILabel uiLabel_btnText;

	public UILabel uiLabel_consum;

	public UI2DSprite sprite_backBg;

	[Header("胜利特效")]
	public GameObject uiObj_effect;

	[Header("体力")]
	public GameObject uiObj_stamina;

	[Header("双倍奖励")]
	public GameObject uiObj_dungeonDrop;

	public UILabel uiLabel_dungeonDrop;

	[Header("额外奖励")]
	public GameObject uiObj_dungeonExtraDrop;

	private Ctrl_DungeonResult _ctrl_result;

	private int _expAdd;

	private List<int> starStateList;

	public void Init(bool showStar)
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
		GLMisc.SetActive(trans_starItem, in_enable: false);
		anim.SetBool("Show", value: true);
		anim.SetBool("Star", showStar);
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
		if (dungeonData == null)
		{
			return;
		}
		if (dungeonData.subType == 16)
		{
			ProtoData_BountyEvent currentBountyEvent = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_BountyEvent>().CurrentBountyEvent;
			if (currentBountyEvent != null)
			{
				GameData_WantedDungeon data = Singleton<DataHub>.Get().GetData<GameData_WantedDungeon>(currentBountyEvent.wantedId);
				if (data != null)
				{
					uiLabel_dungeonName.text = data.Name;
				}
			}
		}
		else
		{
			uiLabel_dungeonName.text = dungeonData.name.Replace('|', ':');
		}
		RefreshDungeonDrop(dungeonData);
		RefreshDungeonExtraDrop(dungeonData);
	}

	private void RefreshPlayerExp(int expOri, int expAdd, int level)
	{
		_canQuit = false;
		GameData_GamePlayer data = Singleton<DataHub>.Get().GetData<GameData_GamePlayer>(level);
		int total = expOri + expAdd;
		if (data != null)
		{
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
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_DungeonResult_ExpAnimEnd>()?.Invoke();
			_canQuit = true;
			GLMisc.SetActive(uiObj_buttonGrid, in_enable: true);
		}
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

	public void RefreshStar(List<GameData_DungeonStar> stars, List<VecInt2> wantedDifficultyReward)
	{
		if ((stars == null || stars.Count == 0) && (wantedDifficultyReward == null || wantedDifficultyReward.Count == 0))
		{
			GLMisc.SetActive(uiObj_branchRes, in_enable: false);
			Vector3 localPosition = uiObj_reward.transform.localPosition;
			localPosition.y = REWARD_POSY_WITHOUT_STAR;
			uiObj_reward.transform.localPosition = localPosition;
			return;
		}
		for (int i = 0; i < resultStars.Count; i++)
		{
			GLMisc.SetActive(resultStars.get_Item(i), in_enable: false);
		}
		if (wantedDifficultyReward != null && wantedDifficultyReward.Count > 0)
		{
			GLMisc.SetActive(uiObj_branchRes, in_enable: true);
			Vector3 localPosition2 = uiObj_reward.transform.localPosition;
			localPosition2.y = REWARD_POSY_WITH_STAR;
			uiObj_reward.transform.localPosition = localPosition2;
			for (int j = 0; j < LEVEL_STAR_COUNT; j++)
			{
				if (j < wantedDifficultyReward.Count)
				{
					UINode_DungeonResultStar dungeonResultStar = GetDungeonResultStar(j);
					if (dungeonResultStar != null)
					{
						dungeonResultStar.RefreshStar(wantedDifficultyReward.get_Item(j), j);
					}
				}
			}
		}
		if (stars != null && stars.Count > 0)
		{
			GLMisc.SetActive(uiObj_branchRes, in_enable: true);
			Vector3 localPosition3 = uiObj_reward.transform.localPosition;
			localPosition3.y = REWARD_POSY_WITH_STAR;
			uiObj_reward.transform.localPosition = localPosition3;
			for (int k = 0; k < stars.Count; k++)
			{
				UINode_DungeonResultStar dungeonResultStar2 = GetDungeonResultStar(k);
				if (dungeonResultStar2 != null)
				{
					dungeonResultStar2.RefreshStar(stars.get_Item(k));
				}
			}
		}
		layoutTable_star.Reposition();
	}

	private UINode_DungeonResultStar GetDungeonResultStar(int index)
	{
		if (index >= resultStars.Count)
		{
			UINode_DungeonResultStar component = GLMisc.GetChildWithClone(trans_starItemParent, index.ToString(), trans_starItem).GetComponent<UINode_DungeonResultStar>();
			if (component != null)
			{
				resultStars.Add(component);
				return component;
			}
			return null;
		}
		return resultStars.get_Item(index);
	}

	public void RefreshStarState(List<int> stars, bool showTitle)
	{
		if (showTitle)
		{
			starStateList = stars;
		}
		else
		{
			starStateList = null;
		}
		if (stars == null || stars.Count == 0)
		{
			return;
		}
		for (int i = 0; i < stars.Count; i++)
		{
			UINode_DungeonResultStar dungeonResultStar = GetDungeonResultStar(i);
			if (dungeonResultStar != null)
			{
				dungeonResultStar.RefreshStarState(stars.get_Item(i));
			}
		}
	}

	public void RefreshStatistics(List<VecFloat2> listStatistics)
	{
		if (listStatistics != null && listStatistics.Count > 1)
		{
			uiLabel_time.text = Misc.SecondsFormattedString((long)listStatistics.get_Item(1).x);
		}
	}

	public void RefreshBuddyExp(List<Buddy> listBuddy, List<(int, int)> likeRes)
	{
		uiCtrl_buddyLikeExp.RefreshData(listBuddy, likeRes);
	}

	public void RefreshReward(List<ProtoData_Item> listFirstItem, List<ProtoData_Item> listCommonItem, List<ProtoData_Item> listEffectItem, List<ProtoData_Item> listExtraItem, List<ProtoData_Item> listStarItem)
	{
		uiCtrl_reward.RefreshData(listFirstItem, listCommonItem, listEffectItem, listExtraItem, listStarItem, starStateList);
	}

	public void RefreshRightButton(bool canQuit, bool canNext, bool canRetry)
	{
		GLMisc.SetActive(uiObj_btnBack, canQuit);
		if (canNext)
		{
			uiLabel_btnText.text = Localization.Get("UI_ChallengeNext");
			GLMisc.SetActive(uiObj_btnRetry, in_enable: true);
		}
		else if (canRetry)
		{
			uiLabel_btnText.text = Localization.Get("UI_ChallengeAgain");
			GLMisc.SetActive(uiObj_btnRetry, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(uiObj_btnRetry, in_enable: false);
			Vector3 localPosition = uiObj_btnBack.transform.localPosition;
			localPosition.x = 0f;
			uiObj_btnBack.transform.localPosition = localPosition;
		}
		if (canQuit && !canNext && !canRetry)
		{
			GLMisc.SetColor(sprite_backBg, CommonColor.C_FF8560);
		}
		else
		{
			GLMisc.SetColor(sprite_backBg, Color.white);
		}
		if (MonoSingleton<DungeonSwitchMgr>.Valid())
		{
			DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
			if (dungeonContext != null && dungeonContext.DungeonGameData != null)
			{
				List<int> tutorialDungeonId = DataMisc.GetTutorialDungeonId();
				if (tutorialDungeonId.Contains(dungeonContext.DungeonGameData.ID))
				{
					if (dungeonContext.DungeonGameData.ID == tutorialDungeonId.get_Item(tutorialDungeonId.Count - 1))
					{
						Singleton<StateManager>.Get().PushState<InGameState>();
					}
					else
					{
						GLMisc.SetActive(uiObj_btnBack, in_enable: false);
						uiLabel_btnText.text = Localization.Get("UI_ChallengeNext");
					}
				}
			}
		}
		if (GLMisc.GetActive(uiObj_btnRetry) && GLMisc.GetActive(uiObj_btnBack))
		{
			GLMisc.SetLocalX(uiObj_btnRetry.transform, BUTTON_OFFSET_X_R);
			GLMisc.SetLocalX(uiObj_btnBack.transform, BUTTON_OFFSET_X_L);
		}
		else
		{
			GLMisc.SetLocalX(uiObj_btnRetry.transform, 0f);
			GLMisc.SetLocalX(uiObj_btnBack.transform, 0f);
		}
		GLMisc.SetActive(uiObj_buttonGrid, in_enable: false);
	}

	public void RefreshConsum(VecInt2 consum)
	{
		if (Singleton<DataHub>.Get().GetData<GameData_Item>(consum.x) != null)
		{
			if (consum.y > 0)
			{
				GLMisc.SetActive(uiObj_stamina, in_enable: true);
				uiLabel_consum.text = consum.y.ToString();
			}
			else
			{
				GLMisc.SetActive(uiObj_stamina, in_enable: false);
			}
		}
		else if (Singleton<DataHub>.Get().GetData<GameData_Item>(GlobalConfig.ITEM_CSV_ID_GOLD) != null && consum.y > 0)
		{
			GLMisc.SetActive(uiObj_stamina, in_enable: true);
			uiLabel_consum.text = consum.y.ToString();
		}
		else
		{
			GLMisc.SetActive(uiObj_stamina, in_enable: false);
		}
	}

	private void RefreshDungeonDrop(GameData_Dungeon dungeonData)
	{
		GLMisc.SetActive(uiObj_dungeonDrop, in_enable: false);
		if (dungeonData == null)
		{
			return;
		}
		GameData_DungeonGeneral data = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneral>(dungeonData.ID);
		if (data != null && data.type != 10)
		{
			Ctrl_ActivityEntrance controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>();
			GameData_ActivityDungeonDrop dungeonDropGamedata = controller.GetDungeonDropGamedata(data.type);
			if (dungeonDropGamedata != null)
			{
				GLMisc.SetActive(uiObj_dungeonDrop, in_enable: true);
				int dungeonDropRewardCount = controller.GetDungeonDropRewardCount(dungeonDropGamedata.ID);
				int limitNum = dungeonDropGamedata.LimitNum;
				string current = ((dungeonDropRewardCount >= limitNum) ? "[ff0000]0[-]" : (limitNum - dungeonDropRewardCount).ToString());
				string dungeonDropRewardCountDesc = controller.GetDungeonDropRewardCountDesc(dungeonDropGamedata, current, limitNum);
				GLMisc.SetText(uiLabel_dungeonDrop, dungeonDropRewardCountDesc);
			}
		}
	}

	private void RefreshDungeonExtraDrop(GameData_Dungeon dungeonData)
	{
		GLMisc.SetActive(uiObj_dungeonExtraDrop, in_enable: false);
		if (dungeonData != null)
		{
			GameData_DungeonGeneral data = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneral>(dungeonData.ID);
			if (data != null && data.type != 10 && !data.extraItems.IsNullOrEmpty())
			{
				GLMisc.SetActive(uiObj_dungeonExtraDrop, Singleton<ActivityCharacterManager>.Get().IsExtraDrop().drop);
			}
		}
	}
}
