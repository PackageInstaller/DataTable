using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroEvolution : UIBaseNode
{
	protected class UIB_UIN_HeroEvolution
	{
		public GameObject infoPrevious { get; protected set; }

		public ExText namePrevious { get; protected set; }

		public ExHrefText descPrevious { get; protected set; }

		public GameObject attributeMould { get; protected set; }

		public GameObject attributeMouldGrow { get; protected set; }

		public GameObject update { get; protected set; }

		public GameObject commonItem { get; protected set; }

		public GameObject costMoney { get; protected set; }

		public ExButton btnUpdate { get; protected set; }

		public GameObject finished { get; protected set; }

		public GameObject evolutionInfo { get; protected set; }

		public ExButton allInfo { get; protected set; }

		public ExCanvas point { get; protected set; }

		public GameObject upStarTitle { get; protected set; }

		public ExButtonBack btnBack { get; protected set; }

		public ExButton btnPreview { get; protected set; }

		public GameObject fx { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("infoPrevious", out var value);
			infoPrevious = value;
			__binding.TryGetVariableValue<ExText>("namePrevious", out var value2);
			namePrevious = value2;
			__binding.TryGetVariableValue<ExHrefText>("descPrevious", out var value3);
			descPrevious = value3;
			__binding.TryGetVariableValue<GameObject>("attributeMould", out var value4);
			attributeMould = value4;
			__binding.TryGetVariableValue<GameObject>("attributeMouldGrow", out var value5);
			attributeMouldGrow = value5;
			__binding.TryGetVariableValue<GameObject>("update", out var value6);
			update = value6;
			__binding.TryGetVariableValue<GameObject>("commonItem", out var value7);
			commonItem = value7;
			__binding.TryGetVariableValue<GameObject>("costMoney", out var value8);
			costMoney = value8;
			__binding.TryGetVariableValue<ExButton>("btnUpdate", out var value9);
			btnUpdate = value9;
			__binding.TryGetVariableValue<GameObject>("finished", out var value10);
			finished = value10;
			__binding.TryGetVariableValue<GameObject>("evolutionInfo", out var value11);
			evolutionInfo = value11;
			__binding.TryGetVariableValue<ExButton>("allInfo", out var value12);
			allInfo = value12;
			__binding.TryGetVariableValue<ExCanvas>("point", out var value13);
			point = value13;
			__binding.TryGetVariableValue<GameObject>("upStarTitle", out var value14);
			upStarTitle = value14;
			__binding.TryGetVariableValue<ExButtonBack>("btnBack", out var value15);
			btnBack = value15;
			__binding.TryGetVariableValue<ExButton>("btnPreview", out var value16);
			btnPreview = value16;
			__binding.TryGetVariableValue<GameObject>("fx", out var value17);
			fx = value17;
		}
	}

	private ListScrollAdapter<UIN_CommonAttribute> baseAttrs;

	private ListScrollAdapter<UIN_CommonAttribute> growthAttrs;

	private ListScrollAdapter<UIN_CostItem> costItems;

	private UIN_CostMoney costMoney;

	private UIN_EvolutionInfo _evolutionInfo;

	private HeroData heroData;

	private CfgHeroStar cfgHeroStar;

	private CfgHeroStar nextCfgHeroStar;

	private CfgHeroStar maxCfgHeroStar;

	private bool isMaxStarLv;

	private UIEntityViewHelper entityHelper;

	private Transform starModel;

	private ExImage starBackground;

	private readonly List<(UIEffectEntityView effect, int id)> upgradeEffects = new List<(UIEffectEntityView, int)>(2);

	private int upgradeVersion;

	private bool isUpgrading;

	protected UIB_UIN_HeroEvolution ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroEvolution();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		baseAttrs = InitListScroll<UIN_CommonAttribute>(ui.attributeMould, OnAttrChanged);
		growthAttrs = InitListScroll<UIN_CommonAttribute>(ui.attributeMouldGrow, OnGrowthAttrChanged);
		costItems = InitListScroll<UIN_CostItem>(ui.commonItem, OnCostItemChanged);
		costMoney = InitChildNode<UIN_CostMoney>(ui.costMoney);
		_evolutionInfo = InitChildNode<UIN_EvolutionInfo>(ui.evolutionInfo);
	}

	private void OnClickBack()
	{
		((UIHeroInfo)belongWindow).NavigateTo(UIHeroInfoTabType.Overview);
	}

	private void OnClickBtnPreview()
	{
		OpenUI<UIHeroFeatureTips>(UD_HeroFeatureTip.Create(heroData));
	}

	protected override void OnShow()
	{
		ui.evolutionInfo.SetActive(value: false);
	}

	protected override void OnHide()
	{
		ClearUpgrade();
		ClearModel();
		ClearData();
	}

	protected override void AddUGUIListener()
	{
		ui.btnUpdate.onClick.AddListener(OnClickBtnUpdate);
		ui.allInfo.onClick.AddListener(OnClickBtnAllInfo);
		ui.btnPreview.onClick.AddListener(OnClickBtnPreview);
		ui.btnBack.onClick.AddListener(OnClickBack);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		ClearUpgrade();
		ClearModel();
	}

	private void ClearData()
	{
		heroData = null;
		cfgHeroStar = null;
		nextCfgHeroStar = null;
		maxCfgHeroStar = null;
		isMaxStarLv = false;
	}

	public void Show(HeroData data)
	{
		ClearUpgrade();
		Show();
		SetData(data);
		ShowStarModel();
		RefreshShow();
	}

	private void SetData(HeroData data)
	{
		heroData = data;
		maxCfgHeroStar = TableCenter.heroStar.MaxCfg(heroData.cid);
		RefreshData();
	}

	private void RefreshData()
	{
		int cid = heroData.cid;
		int star = heroData.star;
		cfgHeroStar = heroData.cfgStar;
		isMaxStarLv = maxCfgHeroStar == cfgHeroStar;
		nextCfgHeroStar = (isMaxStarLv ? null : TableCenter.heroStar.GetCfg(cid, star + 1));
	}

	private void ShowStarModel()
	{
		CfgHero cfgData = heroData.cfgData;
		ShowModel(cfgData.StarPrefab_fullPath, ui.point.transform);
	}

	private void ShowModel(string assetPath, Transform parent)
	{
		if (entityHelper == null)
		{
			entityHelper = UIEntityViewHelper.NewFromPool().Sync(OnLoadedModel);
		}
		starModel = null;
		starBackground = null;
		entityHelper.ShowModel(assetPath, parent);
	}

	private void OnLoadedModel(UIEntityView uiModel)
	{
		ShowStarModelStarInfos(uiModel.transform);
		ParticleSystemRenderer[] componentsInChildren = uiModel.transform.GetComponentsInChildren<ParticleSystemRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].sortingLayerName = ui.point.sortingLayerName;
			componentsInChildren[i].sortingOrder = ui.point.sortingOrder;
		}
	}

	private void ClearModel()
	{
		entityHelper?.Put2Pool();
		entityHelper = null;
		starModel = null;
		starBackground = null;
	}

	private void ShowStarModelStarInfos(Transform starModel)
	{
		this.starModel = starModel;
		Transform transform = starModel.Find("Stars/Bg/ImageBg_02");
		starBackground = ((transform != null) ? transform.GetComponent<ExImage>() : null);
		RefreshStarModelStarInfos();
	}

	private void RefreshStarModelStarInfos()
	{
		if (starModel == null)
		{
			return;
		}
		if (starBackground != null)
		{
			Color color = starBackground.color;
			color.a = (float)Mathf.Clamp((cfgHeroStar.BigStar - 1) * 64, 0, 255) / 255f;
			starBackground.color = color;
			starBackground.gameObject.SetActive(value: true);
		}
		Transform transform = starModel.Find("Stars");
		if (!transform || transform.childCount <= 0)
		{
			return;
		}
		int star = heroData.star;
		int num = star + 1;
		int childCount = transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (int.TryParse(child.gameObject.name, out var result))
			{
				bool active = result == num;
				child.GetChild(1).gameObject.SetActive(active);
				GameObject gameObject = child.GetChild(2).gameObject;
				bool active2 = result <= star;
				gameObject.SetActive(active2);
			}
		}
	}

	private void RefreshShow()
	{
		ShowSkillPrevious();
		ShowBaseAttributes();
		ShowGrouthAttributes();
		ShowUpStarState();
		ParticleSystemRenderer[] componentsInChildren = ui.point.GetComponentsInChildren<ParticleSystemRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].sortingLayerName = ui.point.sortingLayerName;
			componentsInChildren[i].sortingOrder = ui.point.sortingOrder;
		}
	}

	private void ShowSkillPrevious()
	{
		CfgHeroStar cfgHeroStar = nextCfgHeroStar;
		if (cfgHeroStar == null || isMaxStarLv)
		{
			cfgHeroStar = maxCfgHeroStar;
		}
		bool flag = cfgHeroStar?.IsShowFeature ?? false;
		if (flag)
		{
			ui.namePrevious.text = cfgHeroStar.SkillName;
			ui.descPrevious.text = cfgHeroStar.SkillEffectText;
		}
		ui.infoPrevious.SetActive(flag);
	}

	private void ShowBaseAttributes()
	{
		CfgHeroStar cfgHeroStar = this.cfgHeroStar;
		baseAttrs.RefillCells(cfgHeroStar.AttTypes.Count);
	}

	private void OnAttrChanged(UIN_CommonAttribute item, int index)
	{
		CfgHeroStar cfgHeroStar = this.cfgHeroStar;
		int attrCid = cfgHeroStar.AttTypes.get_Item(index);
		int num = cfgHeroStar.AttValues.get_Item(index);
		float changeNum = 0f;
		if (nextCfgHeroStar != null)
		{
			changeNum = nextCfgHeroStar.AttValues.get_Item(index) - num;
		}
		item.Show(attrCid, num, changeNum);
	}

	private void ShowGrouthAttributes()
	{
		CfgHeroStar cfgHeroStar = this.cfgHeroStar;
		growthAttrs.RefillCells(cfgHeroStar.AttTypes.Count);
	}

	private void OnGrowthAttrChanged(UIN_CommonAttribute item, int index)
	{
		CfgHeroStar cfgHeroStar = this.cfgHeroStar;
		int attrCid = cfgHeroStar.AttTypes.get_Item(index);
		float num = cfgHeroStar.DeltaAttrValues.get_Item(index);
		float changeNum = 0f;
		if (nextCfgHeroStar != null)
		{
			changeNum = nextCfgHeroStar.DeltaAttrValues.get_Item(index) - num;
		}
		item.Show(attrCid, num, changeNum, isGrow: true);
	}

	private void ShowUpStarState()
	{
		ShowUpStarInfo();
		ui.finished.SetActive(isMaxStarLv);
		ui.upStarTitle.SetActive(!isMaxStarLv);
		ui.allInfo.SetActive(!isMaxStarLv);
		if (!isMaxStarLv)
		{
			ShowCostItems();
			ShowCostMoney();
		}
		else
		{
			ShowSkillPrevious();
		}
	}

	private void ShowUpStarInfo()
	{
		ui.update.SetActive(!isMaxStarLv);
	}

	private void ShowCostItems()
	{
		int totalCount = cfgHeroStar.Cost.Count / 2;
		costItems.RefillCells(totalCount);
	}

	private void OnCostItemChanged(UIN_CostItem item, int index)
	{
		CfgHeroStar cfgHeroStar = this.cfgHeroStar;
		int num = index * 2;
		int itemCid = cfgHeroStar.Cost.get_Item(num);
		int numCost = cfgHeroStar.Cost.get_Item(num + 1);
		item.Show(itemCid, numCost);
	}

	private void ShowCostMoney()
	{
		CfgHeroStar cfgHeroStar = this.cfgHeroStar;
		if (cfgHeroStar.GoldCost.Count < 2)
		{
			costMoney.Hide();
		}
		else
		{
			costMoney.Show(cfgHeroStar.GoldCost.get_Item(0), cfgHeroStar.GoldCost.get_Item(1));
		}
	}

	private bool CheckCost()
	{
		CfgHeroStar cfgHeroStar = this.cfgHeroStar;
		int num = cfgHeroStar.Cost.Count / 2;
		for (int i = 0; i < num; i++)
		{
			int num2 = i * 2;
			int cid = cfgHeroStar.Cost.get_Item(num2);
			int num3 = cfgHeroStar.Cost.get_Item(num2 + 1);
			if (Singleton<ItemModule>.Instance.GetNum(cid) < num3)
			{
				return false;
			}
		}
		return true;
	}

	private void OnClickBtnUpdate()
	{
		if (!isUpgrading && !isMaxStarLv && costMoney.CheckIsEnough())
		{
			if (!CheckCost())
			{
				NoticeModule.ShowNoticeNoCall(20086);
			}
			else
			{
				SendUpdateHeroStar().Forget();
			}
		}
	}

	private async UniTaskVoid SendUpdateHeroStar()
	{
		int version = upgradeVersion;
		int cid = heroData.cid;
		isUpgrading = true;
		ui.btnUpdate.interactable = false;
		try
		{
			CNetHero.UpStarResultData upStarResultData = await HeroModule.NetCore.CS_upStar(cid);
			if (!upStarResultData.IsSuccess)
			{
				return;
			}
			Singleton<HeroModule>.Instance.UpHeroByPOD(upStarResultData.heroPOD);
			if (IsUpgradeCurrent(version))
			{
				RefreshData();
				RefreshStarModelStarInfos();
				RefreshShow();
				await PlayUnlockEffect(heroData.star, version);
				if (IsUpgradeCurrent(version))
				{
					await OpenUIAsync<UIHeroEvolutionPop>(UD_HeroEvolutionPop.Create(heroData));
				}
			}
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			if (version == upgradeVersion)
			{
				isUpgrading = false;
				ui.btnUpdate.interactable = true;
			}
		}
	}

	private bool IsUpgradeCurrent(int version)
	{
		if (version == upgradeVersion)
		{
			return isActive;
		}
		return false;
	}

	private async UniTask PlayUnlockEffect(int nodeIndex, int version)
	{
		Transform parent = ((starModel != null) ? starModel.Find($"Stars/{nodeIndex}") : null);
		await UniTask.WhenAll(PlayUpgradeEffect(APIUIHeroInfo.GetEvolutionUnlockEffectPath(nodeIndex), parent, version), PlayUpgradeEffect(APIUIHeroInfo.EvolutionFxPath, ui.fx.transform, version));
	}

	private async UniTask PlayUpgradeEffect(string path, Transform parent, int version)
	{
		if (!IsUpgradeCurrent(version))
		{
			return;
		}
		if (parent == null || string.IsNullOrEmpty(path))
		{
			LogGame.LogError("回路升级特效缺少挂点或配置：" + path);
			return;
		}
		UIEffectEntityView effect = null;
		int effectId = 0;
		try
		{
			effect = Singleton<UIEffectManager>.Instance.CreateEntity(path);
			effectId = effect.Id;
			upgradeEffects.Add((effect, effectId));
			EntityLoadState entityLoadState = await Singleton<UIEffectManager>.Instance.LoadEntity(effect, parent);
			if (!IsUpgradeCurrent(version) || effect.Id != effectId)
			{
				return;
			}
			if (entityLoadState == EntityLoadState.Error)
			{
				LogGame.LogError("回路升级特效加载失败：" + path);
				return;
			}
			Renderer[] renderers = effect.renderers;
			foreach (Renderer obj in renderers)
			{
				obj.sortingLayerID = ui.point.sortingLayerID;
				obj.sortingOrder += ui.point.sortingOrder;
			}
			ParticleSystem[] componentsInChildren = effect.gameObject.GetComponentsInChildren<ParticleSystem>();
			foreach (ParticleSystem obj2 in componentsInChildren)
			{
				obj2.Stop(withChildren: false, ParticleSystemStopBehavior.StopEmittingAndClear);
				obj2.Play(withChildren: false);
			}
			await UniTask.Delay(APIUIHeroInfo.EvolutionDelayTime);
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			ReleaseUpgradeEffect(effect, effectId);
		}
	}

	private void ReleaseUpgradeEffect(UIEffectEntityView effect, int effectId)
	{
		if (effect != null && upgradeEffects.Remove((effect, effectId)) && effect.Id == effectId)
		{
			Singleton<UIEffectManager>.Instance.HideEntity(effect);
		}
	}

	private void ClearUpgrade()
	{
		upgradeVersion++;
		isUpgrading = false;
		ui.btnUpdate.interactable = true;
		(UIEffectEntityView, int)[] array = upgradeEffects.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			(UIEffectEntityView, int) tuple = array[i];
			ReleaseUpgradeEffect(tuple.Item1, tuple.Item2);
		}
	}

	private void OnClickBtnAllInfo()
	{
		_evolutionInfo.Refresh(heroData);
		ui.evolutionInfo.SetActive(value: true);
	}
}
