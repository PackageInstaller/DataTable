using System.Collections.Generic;
using System.Linq;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using NetProtocol.Enum;
using NetProtocol.POD;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIBattleSettlement : UIBaseWindow
{
	protected class UIB_UIBattleSettlement
	{
		public ExButtonBack btnConfirm { get; protected set; }

		public GameObject panelVictory { get; protected set; }

		public GameObject panelFail { get; protected set; }

		public GameObject settlementHero { get; protected set; }

		public GameObject monsterWeak { get; protected set; }

		public RectTransform mvpImg { get; protected set; }

		public ExText mvpTxt { get; protected set; }

		public ExText textPower { get; protected set; }

		public ExButton btn_HeroInfo { get; protected set; }

		public ExButton btn_Shop { get; protected set; }

		public ExButton btn_Lottery { get; protected set; }

		public ExButton btn_Pet { get; protected set; }

		public ExLoopHorizontalScrollRect loopHorizontalScrollRect { get; protected set; }

		public GameObject rewardList { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButtonBack>("btnConfirm", out var value);
			btnConfirm = value;
			__binding.TryGetVariableValue<GameObject>("panelVictory", out var value2);
			panelVictory = value2;
			__binding.TryGetVariableValue<GameObject>("panelFail", out var value3);
			panelFail = value3;
			__binding.TryGetVariableValue<GameObject>("settlementHero", out var value4);
			settlementHero = value4;
			__binding.TryGetVariableValue<GameObject>("monsterWeak", out var value5);
			monsterWeak = value5;
			__binding.TryGetVariableValue<RectTransform>("mvpImg", out var value6);
			mvpImg = value6;
			__binding.TryGetVariableValue<ExText>("mvpTxt", out var value7);
			mvpTxt = value7;
			__binding.TryGetVariableValue<ExText>("textPower", out var value8);
			textPower = value8;
			__binding.TryGetVariableValue<ExButton>("btn_HeroInfo", out var value9);
			btn_HeroInfo = value9;
			__binding.TryGetVariableValue<ExButton>("btn_Shop", out var value10);
			btn_Shop = value10;
			__binding.TryGetVariableValue<ExButton>("btn_Lottery", out var value11);
			btn_Lottery = value11;
			__binding.TryGetVariableValue<ExButton>("btn_Pet", out var value12);
			btn_Pet = value12;
			__binding.TryGetVariableValue<ExLoopHorizontalScrollRect>("loopHorizontalScrollRect", out var value13);
			loopHorizontalScrollRect = value13;
			__binding.TryGetVariableValue<GameObject>("rewardList", out var value14);
			rewardList = value14;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIBattleSettlement",
		layer = EUILayer.Middle,
		isFullScreen = true
	};

	private UIItemPool<UIN_CommonHeroHead> _heroPool;

	private UIItemPool<UIN_WeaknessItem> _weaknessPool;

	private LoopScrollAdapter<UIN_OneItem> questRewards;

	private UIEntityViewHelper _entityHelper;

	private List<(int, int)> rewards;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIBattleSettlement ui { get; set; }

	private UD_BattleSettlement _uD => _data as UD_BattleSettlement;

	protected override void BeforeInit()
	{
		ui = new UIB_UIBattleSettlement();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_heroPool = InitPool<UIN_CommonHeroHead>(ui.settlementHero);
		ui.settlementHero.SetActive(value: false);
		_weaknessPool = InitPool<UIN_WeaknessItem>(ui.monsterWeak);
		ui.monsterWeak.SetActive(value: false);
		questRewards = InitLoopScroll<UIN_OneItem>(ui.loopHorizontalScrollRect, OnRewardChanged);
		ui.btnConfirm.onClick.AddListener(OnClickConfirm);
	}

	protected override void OnShow(UIBaseData data)
	{
		ui.btnConfirm.interactable = true;
		if (!(data is UD_BattleSettlement { settlementData: { } settlementData }))
		{
			return;
		}
		bool flag = settlementData.resultType == BattleResultType.Success;
		ui.panelVictory.SetActive(flag);
		ui.panelFail.SetActive(!flag);
		_heroPool.HideAll();
		ui.textPower.text = settlementData.recommendedCombatPower.ToString();
		if (flag)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			for (int i = 0; i < settlementData.statisticsPods.Count; i++)
			{
				BattleStatisticsUnitPOD battleStatisticsUnitPOD = settlementData.statisticsPods.get_Item(i);
				if (GameDataCenter.PlayerData.hero.dicCidHero.TryGetValue(battleStatisticsUnitPOD.cid, out var value))
				{
					_heroPool.GetOne().Show(value);
				}
				num += battleStatisticsUnitPOD.damage;
				num2 += battleStatisticsUnitPOD.hurt;
				num3 += battleStatisticsUnitPOD.cure;
			}
			rewards = settlementData.rewards;
			int num4 = rewards?.Count ?? 0;
			questRewards.RefillCells(num4);
			ui.rewardList.SetActive(num4 > 0);
			if (settlementData.statisticsPods.Count > 0)
			{
				int index = Random.Range(0, settlementData.statisticsPods.Count);
				BattleStatisticsUnitPOD battleStatisticsUnitPOD2 = settlementData.statisticsPods.get_Item(index);
				CfgSkin cfgSkin = TableCenter.skin.Get(battleStatisticsUnitPOD2.skinCid);
				ShowModel(cfgSkin.MiniL2D_fullPath, ui.mvpImg.gameObject);
				CfgCV cfgCV = TableCenter.cv.Get(cfgSkin.BattleWinCV);
				if (cfgCV.AudioID > 0)
				{
					ManagerCenter.Audio.PlayAudioById(cfgCV.AudioID);
				}
				ui.mvpTxt.text = cfgCV.Text;
			}
			return;
		}
		if (settlementData.statisticsPods.Count > 0)
		{
			int index2 = Random.Range(0, settlementData.statisticsPods.Count);
			BattleStatisticsUnitPOD battleStatisticsUnitPOD3 = settlementData.statisticsPods.get_Item(index2);
			CfgSkin cfgSkin2 = TableCenter.skin.Get(battleStatisticsUnitPOD3.skinCid);
			ShowModel(cfgSkin2.MiniL2D_fullPath, ui.mvpImg.gameObject);
			CfgCV cfgCV2 = TableCenter.cv.Get(cfgSkin2.BattleDefeatCV);
			if (cfgCV2.AudioID > 0)
			{
				ManagerCenter.Audio.PlayAudioById(cfgCV2.AudioID);
			}
			ui.mvpTxt.text = cfgCV2.Text;
		}
		if (settlementData.allMonsterTeam.Count <= 0)
		{
			return;
		}
		List<int> list = ListPool<int>.Get();
		int key = settlementData.allMonsterTeam.get_Item(0);
		CfgMonsterTeam cfgMonsterTeam = TableCenter.monsterTeam.Get(key);
		for (int j = 0; j < cfgMonsterTeam.MonsterId.Count; j++)
		{
			int num5 = cfgMonsterTeam.MonsterId.get_Item(j);
			if (num5 > 0)
			{
				CfgMonster cfgMonster = TableCenter.monster.Get(num5);
				for (int k = 0; k < cfgMonster.WeakType.Count; k++)
				{
					list.Add(cfgMonster.WeakType.get_Item(k));
				}
			}
		}
		List<int> list2 = (from x in list
			group x by x into g
			orderby g.Count() descending
			select g.Key).ToList();
		ListPool<int>.Put(list);
		for (int num6 = 0; num6 < list2.Count; num6++)
		{
			EWeaknessType rType = (EWeaknessType)list2.get_Item(num6);
			_weaknessPool.GetOne().ShowByData(rType);
		}
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		UIEntityViewHelper entityHelper = _entityHelper;
		_entityHelper = null;
		entityHelper?.Put2Pool();
		_heroPool.HideAll();
		_weaknessPool.HideAll();
	}

	protected override void AddUGUIListener()
	{
		ui.btn_HeroInfo.AddClickEvent(OnBtnHeroInfo);
		ui.btn_Shop.AddClickEvent(OnBtnShop);
		ui.btn_Lottery.AddClickEvent(OnBtnLottery);
		ui.btn_Pet.AddClickEvent(OnBtnPet);
	}

	private void OnBtnPet()
	{
		JumpAndClose(300001);
	}

	private void OnBtnLottery()
	{
		JumpAndClose(1600001);
	}

	private void OnBtnShop()
	{
		JumpAndClose(700001);
	}

	private void OnBtnHeroInfo()
	{
		JumpAndClose(200001);
	}

	protected override void OnDispose()
	{
		_heroPool.Dispose();
		_heroPool = null;
		_weaknessPool.Dispose();
		_weaknessPool = null;
	}

	private void OnRewardChanged(UIN_OneItem item, int index)
	{
		(int, int) tuple = rewards.get_Item(index);
		item.Show(tuple.Item1, tuple.Item2);
	}

	public override bool EscapeBack()
	{
		OnClickConfirm();
		return true;
	}

	private void OnClickConfirm()
	{
		Close();
	}

	private void JumpAndClose(int jumpID)
	{
		Singleton<JumpModule>.Instance.JumpTo(jumpID).Forget();
		Close();
	}

	private void ShowModel(string assetPath, GameObject parent)
	{
		if (_entityHelper == null)
		{
			_entityHelper = UIEntityViewHelper.NewFromPool();
		}
		_entityHelper.ShowModel(assetPath, parent);
	}
}
