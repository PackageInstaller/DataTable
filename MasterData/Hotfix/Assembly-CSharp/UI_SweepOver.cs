using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UI_SweepOver : UIBase
{
	[Header("头像")]
	public UI2DSprite uiSprite_portrait;

	public UI2DSprite uiSprite_box;

	[Header("标题")]
	public UILabel uiLabel_dungeonName;

	[Header("玩家经验")]
	public UILabel uiLabel_level;

	public DEffect_Letter de_exp;

	public UILabel uiLabel_exp;

	public UILabel uiLabel_expMax;

	public UILabel uiLabel_expAdd;

	public UI2DSprite uiSprite_exp;

	private TweenFillAmount _tween;

	[Header("角色列表")]
	public UICtrl_LevelResult_buddyExp uiCtrl_buddyLikeExp;

	[Header("掉落列表")]
	public GameObject uiObj_reward;

	public UICtrl_LevelResult_reward uiCtrl_reward;

	[Header("胜利特效")]
	public GameObject uiObj_effect;

	[Header("多倍掉落")]
	public GameObject uiObj_dungeonDrop;

	public UILabel label_dungeonDropNum;

	private Ctrl_Sweep _ctrl;

	private int _expAdd;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SweepOver_RefreshPlayerInfo>(CallBack_RefreshPlayerInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SweepOver_RefreshTitle>(CallBack_RefreshTitle);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SweepOver_RefreshDungeonDrop>(CallBack_RefreshDungeonDrop);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SweepOver_RefreshLikeExp>(CallBack_RefreshBuddyExp);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SweepOver_RefreshReward>(CallBack_RefreshReward);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Sweep>();
		GLMisc.SetActive(uiObj_effect, in_enable: false);
		GLMisc.SetActive(gameObject, in_enable: true);
		SetAnimState("Show", val: true);
		SetAnimState("Star", val: false);
		_tween = null;
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RefreshSweepResult();
		_expAdd = Singleton<PlayerManager>.Get().Master.CurrentPlayerExpGain;
		Singleton<PlayerManager>.Get().Master.CurrentPlayerExpGain = 0;
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SweepOver_RefreshPlayerInfo>(CallBack_RefreshPlayerInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SweepOver_RefreshTitle>(CallBack_RefreshTitle);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SweepOver_RefreshDungeonDrop>(CallBack_RefreshDungeonDrop);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SweepOver_RefreshLikeExp>(CallBack_RefreshBuddyExp);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SweepOver_RefreshReward>(CallBack_RefreshReward);
	}

	public void CB_Retry()
	{
		closeMe();
		_ctrl.RP_Retry();
	}

	public void TweenAnim_AddPlayerExp()
	{
		Player master = Singleton<PlayerManager>.Get().Master;
		uiLabel_expAdd.text = "+" + _expAdd;
		RefreshPlayerExp(master.OriExp, _expAdd, master.OriLevel);
	}

	public void Anim_ShowTitle()
	{
		SetAnimState("ShowTitle", val: true);
		GLMisc.SetActive(uiObj_effect, in_enable: true);
	}

	public void Anim_VictoryEnd()
	{
		TweenAnim_AddPlayerExp();
	}

	public void CallBack_RefreshPlayerInfo(GameData_Portrait portraitData, GameData_Portrait boxData)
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

	public void CallBack_RefreshTitle(GameData_Dungeon dungeonData)
	{
		if (dungeonData != null)
		{
			uiLabel_dungeonName.text = dungeonData.name.Replace('|', ':');
		}
	}

	public void CallBack_RefreshDungeonDrop(GameData_Dungeon dungeonData)
	{
		if (dungeonData == null)
		{
			return;
		}
		GLMisc.SetActive(uiObj_dungeonDrop, in_enable: false);
		if (dungeonData == null)
		{
			return;
		}
		GameData_DungeonGeneral data = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneral>(dungeonData.ID);
		if (data != null)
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
				GLMisc.SetText(label_dungeonDropNum, dungeonDropRewardCountDesc);
			}
		}
	}

	public void CallBack_RefreshBuddyExp(List<Buddy> listBuddy, List<(int, int)> likeRes)
	{
		uiCtrl_buddyLikeExp.RefreshData(listBuddy, likeRes);
	}

	public void CallBack_RefreshReward(List<ProtoData_Item> listFirstItem, List<ProtoData_Item> listCommonItem, List<ProtoData_Item> listEffectItem, List<ProtoData_Item> listExtraItem, List<ProtoData_Item> listStarItem)
	{
		uiCtrl_reward.RefreshData(listFirstItem, listCommonItem, listEffectItem, listExtraItem, listStarItem, null);
	}

	private void RefreshPlayerExp(int expOri, int expAdd, int level)
	{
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
	}
}
