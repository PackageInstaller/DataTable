using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroFateTrajectory : UIBaseNode
{
	protected class UIB_UIN_HeroFateTrajectory
	{
		public GameObject current { get; protected set; }

		public ExButton btnAttribute { get; protected set; }

		public ExText name { get; protected set; }

		public GameObject attributeCurrent { get; protected set; }

		public GameObject commonItem { get; protected set; }

		public GameObject costMoney { get; protected set; }

		public ExButton btnUpdate { get; protected set; }

		public GameObject lockRoot { get; protected set; }

		public ExText textLock { get; protected set; }

		public GameObject completed { get; protected set; }

		public GameObject attributeCompleted { get; protected set; }

		public GameObject tipAllAttribute { get; protected set; }

		public ExImage imageStage { get; protected set; }

		public ExText btnUpdate_Text { get; protected set; }

		public ExButton btnFavor { get; protected set; }

		public ExText txtFavor { get; protected set; }

		public GameObject favor { get; protected set; }

		public ExButtonBack btnBack { get; protected set; }

		public ExRawImage fateTrajectoryImage { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("current", out var value);
			current = value;
			__binding.TryGetVariableValue<ExButton>("btnAttribute", out var value2);
			btnAttribute = value2;
			__binding.TryGetVariableValue<ExText>("name", out var value3);
			name = value3;
			__binding.TryGetVariableValue<GameObject>("attributeCurrent", out var value4);
			attributeCurrent = value4;
			__binding.TryGetVariableValue<GameObject>("commonItem", out var value5);
			commonItem = value5;
			__binding.TryGetVariableValue<GameObject>("costMoney", out var value6);
			costMoney = value6;
			__binding.TryGetVariableValue<ExButton>("btnUpdate", out var value7);
			btnUpdate = value7;
			__binding.TryGetVariableValue<GameObject>("lockRoot", out var value8);
			lockRoot = value8;
			__binding.TryGetVariableValue<ExText>("textLock", out var value9);
			textLock = value9;
			__binding.TryGetVariableValue<GameObject>("completed", out var value10);
			completed = value10;
			__binding.TryGetVariableValue<GameObject>("attributeCompleted", out var value11);
			attributeCompleted = value11;
			__binding.TryGetVariableValue<GameObject>("tipAllAttribute", out var value12);
			tipAllAttribute = value12;
			__binding.TryGetVariableValue<ExImage>("imageStage", out var value13);
			imageStage = value13;
			__binding.TryGetVariableValue<ExText>("btnUpdate_Text", out var value14);
			btnUpdate_Text = value14;
			__binding.TryGetVariableValue<ExButton>("btnFavor", out var value15);
			btnFavor = value15;
			__binding.TryGetVariableValue<ExText>("txtFavor", out var value16);
			txtFavor = value16;
			__binding.TryGetVariableValue<GameObject>("favor", out var value17);
			favor = value17;
			__binding.TryGetVariableValue<ExButtonBack>("btnBack", out var value18);
			btnBack = value18;
			__binding.TryGetVariableValue<ExRawImage>("fateTrajectoryImage", out var value19);
			fateTrajectoryImage = value19;
		}
	}

	private ListScrollAdapter<UIN_CommonAttribute> currentAttrs;

	private ListScrollAdapter<UIN_CostItem> costItems;

	private UIN_CostMoney costMoney;

	private UIN_HeroFateTrajectoryTipAllAttribute tipAllAttribute;

	private ListScrollAdapter<UIN_CommonAttribute> completedAttrs;

	private HeroData heroData;

	private int currentShowStage;

	private CfgHeroFateTrajectory cfgData;

	private bool isMaxStage;

	private Dictionary<int, int> dicAttrCid2Value = new Dictionary<int, int>();

	private List<int> listAttrCid = new List<int>();

	protected UIB_UIN_HeroFateTrajectory ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroFateTrajectory();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		currentAttrs = InitListScroll<UIN_CommonAttribute>(ui.attributeCurrent, OnAttributeChanged);
		costItems = InitListScroll<UIN_CostItem>(ui.commonItem, OnCostItemChanged);
		costMoney = InitChildNode<UIN_CostMoney>(ui.costMoney);
		tipAllAttribute = InitChildNode<UIN_HeroFateTrajectoryTipAllAttribute>(ui.tipAllAttribute);
		completedAttrs = InitListScroll<UIN_CommonAttribute>(ui.attributeCompleted, OnAttributeChanged);
	}

	private void OnClickBack()
	{
		((UIHeroInfo)belongWindow).NavigateTo(UIHeroInfoTabType.Overview);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		dicAttrCid2Value.Clear();
		listAttrCid.Clear();
	}

	protected override void AddUGUIListener()
	{
		ui.btnAttribute.onClick.AddListener(OnClickBtnAttribute);
		ui.btnUpdate.onClick.AddListener(OnClickBtnUpdate);
		ui.btnFavor.onClick.AddListener(OnClickBtnFavor);
		ui.btnBack.onClick.AddListener(OnClickBack);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<SoulData>(MsgEventType.SoulUpdate, OnSoulUpdate);
	}

	private void OnSoulUpdate(SoulData soulData)
	{
		if (isActive && heroData != null && soulData != null && soulData.cid == heroData.cfgSoul.Id)
		{
			ShowFavor();
		}
	}

	protected override void OnDispose()
	{
	}

	public void Show(HeroData data)
	{
		Show();
		SetData(data);
		ShowCurrentStage();
		ShowCompletedStage();
	}

	private void SetData(HeroData data)
	{
		heroData = data;
		InitCurrent();
	}

	private void InitCurrent()
	{
		InitMax();
		int fateTrajectoryStage = heroData.fateTrajectoryStage;
		currentShowStage = (isMaxStage ? fateTrajectoryStage : (fateTrajectoryStage + 1));
		cfgData = TableCenter.heroFateTrajectory.GetCfg(heroData.cid, currentShowStage);
		InitShowAttrs();
		ShowFavor();
	}

	private void InitMax()
	{
		isMaxStage = TableCenter.heroFateTrajectory.MaxStage(heroData.cid) == heroData.fateTrajectoryStage;
	}

	private void InitShowAttrs()
	{
		dicAttrCid2Value.Clear();
		listAttrCid.Clear();
		if (isMaxStage)
		{
			if (cfgData != null)
			{
				for (int i = 0; i < cfgData.AttType.Count; i++)
				{
					int key = cfgData.AttType.get_Item(i);
					int num = cfgData.AttValue.get_Item(i);
					if (num > 0)
					{
						dicAttrCid2Value.set_Item(key, num);
					}
				}
			}
		}
		else
		{
			Dictionary<int, int> dictionary = DictionaryPool<int, int>.Get();
			Dictionary<int, int> dictionary2 = DictionaryPool<int, int>.Get();
			if (heroData.fateTrajectoryStage > 0)
			{
				CfgHeroFateTrajectory cfg = TableCenter.heroFateTrajectory.GetCfg(heroData.cid, heroData.fateTrajectoryStage);
				if (cfg != null)
				{
					for (int j = 0; j < cfg.AttType.Count; j++)
					{
						int key2 = cfg.AttType.get_Item(j);
						int value = cfg.AttValue.get_Item(j);
						dictionary.set_Item(key2, value);
					}
				}
			}
			CfgHeroFateTrajectory nextCfgHeroFateTrajectory = heroData.NextCfgHeroFateTrajectory;
			if (nextCfgHeroFateTrajectory != null)
			{
				for (int k = 0; k < nextCfgHeroFateTrajectory.AttType.Count; k++)
				{
					int key3 = nextCfgHeroFateTrajectory.AttType.get_Item(k);
					int value2 = nextCfgHeroFateTrajectory.AttValue.get_Item(k);
					dictionary2.set_Item(key3, value2);
				}
			}
			foreach (KeyValuePair<int, int> item in dictionary2)
			{
				int num2 = item.Value;
				if (dictionary.TryGetValue(item.Key, out var value3))
				{
					num2 -= value3;
				}
				if (num2 > 0)
				{
					dicAttrCid2Value.set_Item(item.Key, num2);
				}
			}
			DictionaryPool<int, int>.Put(dictionary);
			DictionaryPool<int, int>.Put(dictionary2);
		}
		listAttrCid.AddRange(dicAttrCid2Value.Keys);
	}

	private void ShowFavor()
	{
		bool flag = heroData.cfgSoul.Id == TableCenter.global.RoleSoulId;
		ui.favor.SetActive(!flag);
		if (!flag)
		{
			CfgHeroFateTrajectory cfg = TableCenter.heroFateTrajectory.GetCfg(heroData.cid, currentShowStage);
			if (GameDataCenter.PlayerData.soul.TryGetSoul(heroData.cfgSoul.Id, out var soulData))
			{
				ui.txtFavor.text = APIUIHeroInfo.GetHeroFateTrajectoryFavorStr(soulData.favorLv, cfg.FavorLv);
			}
		}
	}

	private bool CheckFavor()
	{
		if (heroData.cfgSoul.Id == TableCenter.global.RoleSoulId)
		{
			return true;
		}
		CfgHeroFateTrajectory cfg = TableCenter.heroFateTrajectory.GetCfg(heroData.cid, currentShowStage);
		if (GameDataCenter.PlayerData.soul.TryGetSoul(heroData.cfgSoul.Id, out var soulData))
		{
			return soulData.favorLv >= cfg.FavorLv;
		}
		return true;
	}

	private void OnClickBtnFavor()
	{
		if (GameDataCenter.PlayerData.soul.TryGetSoul(heroData.cfgSoul.Id, out var soulData))
		{
			UD_Soul data = UD_Soul.Create(soulData);
			ManagerCenter.UI.ShowWindow<UIGirl>(data);
		}
	}

	private void ShowCurrentStage()
	{
		ShowCurrentStageIcon();
		bool flag = !isMaxStage;
		if (flag)
		{
			ShowCurrentName();
			ShowCurrentAttribute();
			ShowCurrentCostItems();
			ShowCurrentCostMoney();
			ShowCurrentBtnAndLimitInfo();
			ui.btnUpdate_Text.text = APIUIHeroInfo.GetHeroFateTrajectoryUpdateName(currentShowStage);
		}
		ui.current.SetActive(flag);
	}

	private void ShowCurrentName()
	{
		ui.name.text = cfgData.Name;
	}

	private void ShowCurrentAttribute()
	{
		ShowAttribute(currentAttrs);
	}

	private void ShowCurrentStageIcon()
	{
		SetImageSprite(ui.imageStage, APIUIHeroInfo.GetHeroFateTrajectoryStageIcon(currentShowStage));
		SetRawImageTexture(ui.fateTrajectoryImage, heroData.cfgSkin.FateTrajectoryImage_fullPath);
	}

	private void ShowAttribute(ListScrollAdapter<UIN_CommonAttribute> attrs)
	{
		int count = listAttrCid.Count;
		attrs.RefillCells(count);
	}

	private void OnAttributeChanged(UIN_CommonAttribute item, int index)
	{
		int num = listAttrCid.get_Item(index);
		int num2 = dicAttrCid2Value.get_Item(num);
		item.Show(num, num2);
	}

	private void ShowCurrentCostItems()
	{
		int totalCount = cfgData.Cost.Count / 2;
		costItems.RefillCells(totalCount);
	}

	private void OnCostItemChanged(UIN_CostItem item, int index)
	{
		int num = index * 2;
		int itemCid = cfgData.Cost.get_Item(num);
		int numCost = cfgData.Cost.get_Item(num + 1);
		item.Show(itemCid, numCost);
	}

	private void ShowCurrentCostMoney()
	{
		if (cfgData.GoldCost.Count == 2)
		{
			int itemCid = cfgData.GoldCost.get_Item(0);
			int numCost = cfgData.GoldCost.get_Item(1);
			costMoney.Show(itemCid, numCost);
		}
		else
		{
			costMoney.Hide();
		}
	}

	private void ShowCurrentBtnAndLimitInfo()
	{
		int needHeroLevel = cfgData.NeedHeroLevel;
		bool flag = needHeroLevel > heroData.level;
		if (flag)
		{
			ui.textLock.text = APIUIHeroInfo.GetHeroFateTrajectoryStageUnlockStr(needHeroLevel);
		}
		ui.lockRoot.SetActive(flag);
		ui.btnUpdate.SetActive(!flag);
		bool active = heroData.fateTrajectoryStage > 0 && !isMaxStage;
		ui.btnAttribute.SetActive(active);
	}

	private void OnClickBtnUpdate()
	{
		if (!CheckFavor())
		{
			NoticeModule.ShowNoticeNoCall(20161);
			return;
		}
		for (int i = 0; i < cfgData.Cost.Count; i += 2)
		{
			int cid = cfgData.Cost.get_Item(i);
			int num = cfgData.Cost.get_Item(i + 1);
			if (Singleton<ItemModule>.Instance.GetNum(cid) < num)
			{
				NoticeModule.ShowNoticeNoCall(20086);
				return;
			}
		}
		if (!costMoney.CheckIsEnough(isTip: false))
		{
			NoticeModule.ShowNoticeNoCall(20086);
		}
		else
		{
			SendUpdateStage().Forget();
		}
	}

	private async UniTaskVoid SendUpdateStage()
	{
		CNetHero.UpFateTrajectoryResultData upFateTrajectoryResultData = await HeroModule.NetCore.CS_upFateTrajectory(heroData.cid);
		if (upFateTrajectoryResultData.IsSuccess)
		{
			Singleton<HeroModule>.Instance.UpHeroByPOD(upFateTrajectoryResultData.heroPOD);
			RefreshUpdateStageSuccess();
		}
	}

	private void RefreshUpdateStageSuccess()
	{
		InitCurrent();
		ShowCurrentStage();
		ShowCompletedStage();
	}

	private void OnClickBtnAttribute()
	{
		ShowTipAllAttribute();
	}

	private void ShowTipAllAttribute()
	{
		tipAllAttribute.Show(heroData);
	}

	private void ShowCompletedStage()
	{
		bool flag = isMaxStage;
		if (flag)
		{
			ShowCompletedAttribute();
		}
		ui.completed.SetActive(flag);
	}

	private void ShowCompletedAttribute()
	{
		ShowAttribute(completedAttrs);
	}
}
