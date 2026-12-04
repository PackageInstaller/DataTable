using System;
using System.Collections.Generic;
using System.Linq;
using CfgTable;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroInfoOverview : UIBaseNode
{
	protected class UIB_UIN_HeroInfoOverview
	{
		public ExButton btnFeatureDetail { get; protected set; }

		public ExButton btnAttrDetail { get; protected set; }

		public ExImage typeIcon { get; protected set; }

		public ExText text_Name { get; protected set; }

		public GameObject point { get; protected set; }

		public ExProgressBar expBar { get; protected set; }

		public GameObject star { get; protected set; }

		public GameObject attMould { get; protected set; }

		public ExText textLvMax { get; protected set; }

		public ExText textLv { get; protected set; }

		public ExText textPower { get; protected set; }

		public ExImage heroElement { get; protected set; }

		public GameObject skillRoot { get; protected set; }

		public ExText talentTitle { get; protected set; }

		public ExText talentValue { get; protected set; }

		public ExButton talentBtn { get; protected set; }

		public ExImage img_Feature { get; protected set; }

		public ExButton button_Clothes { get; protected set; }

		public ExText favorLv { get; protected set; }

		public ExButton button_Feeling { get; protected set; }

		public ExText text_SoulName { get; protected set; }

		public ExButton btnEquip { get; protected set; }

		public ExButton btnEvolution { get; protected set; }

		public ExButton btnSkill { get; protected set; }

		public ExButton btnUpLevel { get; protected set; }

		public ExLoopHorizontalScrollRect soulList { get; protected set; }

		public GameObject left { get; protected set; }

		public GameObject right { get; protected set; }

		public GameObject chooseSoul { get; protected set; }

		public ExText textExp { get; protected set; }

		public ExText textExpMax { get; protected set; }

		public GameObject equipItem { get; protected set; }

		public GameObject equipLock { get; protected set; }

		public GameObject petItem { get; protected set; }

		public GameObject petLock { get; protected set; }

		public GameObject soulNameBg { get; protected set; }

		public DynamicRedDotComponent evolutionRedDot { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnFeatureDetail", out var value);
			btnFeatureDetail = value;
			__binding.TryGetVariableValue<ExButton>("btnAttrDetail", out var value2);
			btnAttrDetail = value2;
			__binding.TryGetVariableValue<ExImage>("typeIcon", out var value3);
			typeIcon = value3;
			__binding.TryGetVariableValue<ExText>("text_Name", out var value4);
			text_Name = value4;
			__binding.TryGetVariableValue<GameObject>("point", out var value5);
			point = value5;
			__binding.TryGetVariableValue<ExProgressBar>("expBar", out var value6);
			expBar = value6;
			__binding.TryGetVariableValue<GameObject>("star", out var value7);
			star = value7;
			__binding.TryGetVariableValue<GameObject>("attMould", out var value8);
			attMould = value8;
			__binding.TryGetVariableValue<ExText>("textLvMax", out var value9);
			textLvMax = value9;
			__binding.TryGetVariableValue<ExText>("textLv", out var value10);
			textLv = value10;
			__binding.TryGetVariableValue<ExText>("textPower", out var value11);
			textPower = value11;
			__binding.TryGetVariableValue<ExImage>("heroElement", out var value12);
			heroElement = value12;
			__binding.TryGetVariableValue<GameObject>("skillRoot", out var value13);
			skillRoot = value13;
			__binding.TryGetVariableValue<ExText>("talentTitle", out var value14);
			talentTitle = value14;
			__binding.TryGetVariableValue<ExText>("talentValue", out var value15);
			talentValue = value15;
			__binding.TryGetVariableValue<ExButton>("talentBtn", out var value16);
			talentBtn = value16;
			__binding.TryGetVariableValue<ExImage>("img_Feature", out var value17);
			img_Feature = value17;
			__binding.TryGetVariableValue<ExButton>("button_Clothes", out var value18);
			button_Clothes = value18;
			__binding.TryGetVariableValue<ExText>("favorLv", out var value19);
			favorLv = value19;
			__binding.TryGetVariableValue<ExButton>("button_Feeling", out var value20);
			button_Feeling = value20;
			__binding.TryGetVariableValue<ExText>("text_SoulName", out var value21);
			text_SoulName = value21;
			__binding.TryGetVariableValue<ExButton>("btnEquip", out var value22);
			btnEquip = value22;
			__binding.TryGetVariableValue<ExButton>("btnEvolution", out var value23);
			btnEvolution = value23;
			__binding.TryGetVariableValue<ExButton>("btnSkill", out var value24);
			btnSkill = value24;
			__binding.TryGetVariableValue<ExButton>("btnUpLevel", out var value25);
			btnUpLevel = value25;
			__binding.TryGetVariableValue<ExLoopHorizontalScrollRect>("soulList", out var value26);
			soulList = value26;
			__binding.TryGetVariableValue<GameObject>("left", out var value27);
			left = value27;
			__binding.TryGetVariableValue<GameObject>("right", out var value28);
			right = value28;
			__binding.TryGetVariableValue<GameObject>("chooseSoul", out var value29);
			chooseSoul = value29;
			__binding.TryGetVariableValue<ExText>("textExp", out var value30);
			textExp = value30;
			__binding.TryGetVariableValue<ExText>("textExpMax", out var value31);
			textExpMax = value31;
			__binding.TryGetVariableValue<GameObject>("equipItem", out var value32);
			equipItem = value32;
			__binding.TryGetVariableValue<GameObject>("equipLock", out var value33);
			equipLock = value33;
			__binding.TryGetVariableValue<GameObject>("petItem", out var value34);
			petItem = value34;
			__binding.TryGetVariableValue<GameObject>("petLock", out var value35);
			petLock = value35;
			__binding.TryGetVariableValue<GameObject>("soulNameBg", out var value36);
			soulNameBg = value36;
			__binding.TryGetVariableValue<DynamicRedDotComponent>("evolutionRedDot", out var value37);
			evolutionRedDot = value37;
		}
	}

	private ListScrollAdapter<UIN_CommonDarkLight> listStar;

	private PrearrangedListAdapter<UIN_HeroSkillCell> listSkill;

	private ListScrollAdapter<UIN_CommonAttribute> listAttr;

	private LoopScrollAdapter<UIN_HeroInfoListHead> soulList;

	private UIN_CommonEquip overviewEquip;

	private UIN_FormationPet overviewPet;

	private readonly List<HeroData> soulHeroes = new List<HeroData>();

	private readonly List<HeroData> refreshedSoulHeroes = new List<HeroData>();

	private HeroData heroData;

	private CfgHero cfgHero;

	private bool showOverviewModel = true;

	private Action<UIHeroInfoTabType> _onNavigateRequested;

	private UIEntityViewHelper _entityHelper;

	private RectTransform _modelPoint;

	private Vector2 _defaultModelPointAnchoredPosition;

	private Tween _modelLayoutTween;

	protected UIB_UIN_HeroInfoOverview ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroInfoOverview();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		listStar = InitListScroll<UIN_CommonDarkLight>(ui.star, OnStarChanged);
		listSkill = InitPrearrangedList<UIN_HeroSkillCell>(ui.skillRoot, OnSkillChanged);
		listAttr = InitListScroll<UIN_CommonAttribute>(ui.attMould, OnAttrChanged);
		soulList = InitLoopScroll<UIN_HeroInfoListHead>(ui.soulList, OnSoulChanged);
		soulList.InitSelector(UnitSelectType.ByExToggle, OnSoulSelected);
		overviewEquip = InitChildNode<UIN_CommonEquip>(ui.equipItem);
		overviewPet = InitChildNode<UIN_FormationPet>(ui.petItem);
		_modelPoint = ui.point.transform as RectTransform;
		if (_modelPoint != null)
		{
			_defaultModelPointAnchoredPosition = _modelPoint.anchoredPosition;
		}
	}

	protected override void AddUGUIListener()
	{
		base.AddUGUIListener();
		ui.btnAttrDetail.onClick.AddListener(OnClickBtnShowAttrDetails);
		ui.btnFeatureDetail.onClick.AddListener(OnClickBtnShowFeatureDetail);
		ui.talentBtn.onClick.AddListener(() =>
		{
			RequestNavigate(UIHeroInfoTabType.FateTrajectory);
		});
		ui.btnEquip.onClick.AddListener(() =>
		{
			RequestNavigate(UIHeroInfoTabType.Equip);
		});
		ui.btnEvolution.onClick.AddListener(() =>
		{
			RequestNavigate(UIHeroInfoTabType.UpStar);
		});
		ui.btnSkill.onClick.AddListener(() =>
		{
			RequestNavigate(UIHeroInfoTabType.Skill);
		});
		ui.btnUpLevel.onClick.AddListener(() =>
		{
			RequestNavigate(UIHeroInfoTabType.UpLevel);
		});
		ui.button_Clothes.onClick.AddListener(OnClothesBtn_Clicked);
		ui.button_Feeling.onClick.AddListener(OnFeelingBtn_Clicked);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		CancelModelLayout();
		ui.evolutionRedDot.RemoveSelf();
		heroData = null;
		cfgHero = null;
		soulHeroes.Clear();
		refreshedSoulHeroes.Clear();
		ClearModel();
	}

	protected override void OnDispose()
	{
		CancelModelLayout();
	}

	public void Show(HeroData heroData)
	{
		ui.evolutionRedDot.RemoveSelf();
		this.heroData = heroData;
		cfgHero = null;
		if (heroData != null)
		{
			Show();
			if (heroData.isGeted)
			{
				ui.evolutionRedDot.Refresh(RedDotId.HeroEvolution, heroData.cid);
			}
			int maxLv = heroData.maxLv;
			ui.text_Name.text = Singleton<HeroModule>.Instance.GetHeroName(heroData);
			string soulName = Singleton<HeroModule>.Instance.GetSoulName(heroData);
			ui.text_SoulName.text = soulName;
			ui.soulNameBg.SetActive(!string.IsNullOrEmpty(soulName));
			SetImageSprite(ui.heroElement, APIUIFormationPopup.GetHeroElementTypeIcon(heroData.cfgData.HeroElementType));
			LayoutRebuilder.ForceRebuildLayoutImmediate(ui.text_Name.transform.parent as RectTransform);
			SetImageSprite(spriteAssetPath: APIUIHeroInfo.GetHeroClassTypeIcon((cfgHero = heroData.cfgData).HeroClass), img: ui.typeIcon);
			CfgSkin cfgSkin = heroData.cfgSkin;
			if (showOverviewModel)
			{
				ShowModel(cfgSkin, ui.point);
			}
			else
			{
				ClearModel();
			}
			bool flag = heroData.level >= maxLv;
			ui.textLv.text = heroData.level.ToString();
			ui.textLvMax.text = "/" + maxLv;
			int num = Mathf.Max(0, heroData.exp);
			int num2 = heroData.cfgLv?.NextEXP ?? 0;
			ui.expBar.SetValue((!flag) ? num : 0, (flag || num2 <= 0) ? 1 : num2);
			ui.textExp.gameObject.SetActive(!flag);
			ui.textExpMax.gameObject.SetActive(!flag);
			if (!flag)
			{
				ui.textExp.text = num.ToString();
				ui.textExpMax.text = "/" + num2;
			}
			listStar.RefillCells(5);
			int defaultSkillCount = APIUIHeroInfo.DefaultSkillCount;
			listSkill.RefillCells(defaultSkillCount);
			ExText textPower = ui.textPower;
			int key = this.heroData.fightPower;
			textPower.text = key.ToString();
			int[] basicAttributeIds = APIUIHeroInfo.BasicAttributeIds;
			listAttr.RefillCells(basicAttributeIds.Length);
			CfgHeroFateTrajectory obj = ((heroData.fateTrajectoryStage > 0) ? TableCenter.heroFateTrajectory.GetCfg(heroData.cid, heroData.fateTrajectoryStage) : null);
			ui.talentValue.text = obj?.Name ?? APIUIHeroInfo.ZeroHeroFateTrajectoryName;
			SetImageSprite(ui.img_Feature, APIUIHeroInfo.GetHeroFeatureIcon(heroData.star));
			heroData.equips.FirstOrDefault().Deconstruct(out key, out var value);
			long num3 = value;
			if (num3 != 0L && Singleton<ItemModule>.Instance.TryGetItem(num3, out var item))
			{
				ui.equipLock.SetActive(value: false);
				overviewEquip.Show((ItemEquipmentData)item, 1);
			}
			else
			{
				ui.equipLock.SetActive(value: true);
				overviewEquip.Hide();
			}
			if (GameDataCenter.PlayerData.pet.TryGetValue(heroData.petId, out var outPet))
			{
				ui.petLock.SetActive(value: false);
				overviewPet.Show(outPet);
			}
			else
			{
				ui.petLock.SetActive(value: true);
				overviewPet.Hide();
			}
			RefreshSoulList();
			int id = this.heroData.cfgSoul.Id;
			bool flag2 = id != TableCenter.global.RoleSoulId;
			ui.button_Feeling.gameObject.SetActive(flag2);
			if (flag2 && GameDataCenter.PlayerData.soul.TryGetSoul(id, out var soulData))
			{
				ui.favorLv.text = soulData.favorLv.ToString();
			}
			else
			{
				ui.favorLv.text = "1";
			}
		}
	}

	private Vector2 GetModelLayoutPosition(UIHeroInfoTabType page)
	{
		if (page == UIHeroInfoTabType.Overview || page == UIHeroInfoTabType.UpLevel || page == UIHeroInfoTabType.UpStar)
		{
			return _defaultModelPointAnchoredPosition;
		}
		return APIUIHeroInfo.GetTabMiniL2DPos(page);
	}

	public void SetModelLayout(UIHeroInfoTabType page)
	{
		CancelModelLayout();
		if (_modelPoint != null)
		{
			_modelPoint.anchoredPosition = GetModelLayoutPosition(page);
		}
	}

	public void BeginModelTransition(HeroData data)
	{
		ui.left.SetActive(value: false);
		ui.right.SetActive(value: false);
		showOverviewModel = true;
		ui.point.SetActive(value: true);
		ShowModel(data.cfgSkin, ui.point);
	}

	public async UniTask MoveModelLayoutAsync(UIHeroInfoTabType page)
	{
		CancelModelLayout();
		if (_modelPoint == null)
		{
			return;
		}
		Vector2 modelLayoutPosition = GetModelLayoutPosition(page);
		if (_modelPoint.anchoredPosition == modelLayoutPosition)
		{
			return;
		}
		TweenerCore<Vector2, Vector2, VectorOptions> tween = (TweenerCore<Vector2, Vector2, VectorOptions>)(_modelLayoutTween = _modelPoint.DOAnchorPos(modelLayoutPosition, 0.5f).SetEase(Ease.OutCubic).SetUpdate(isIndependentUpdate: true));
		try
		{
			await tween.ToUniTask();
		}
		finally
		{
			if (_modelLayoutTween == tween)
			{
				_modelLayoutTween = null;
			}
		}
	}

	public void CancelModelLayout()
	{
		Tween modelLayoutTween = _modelLayoutTween;
		_modelLayoutTween = null;
		modelLayoutTween?.Kill();
	}

	public void SetDisplayMode(bool showOverview, bool showFullLeft, bool showModel)
	{
		showOverviewModel = showModel;
		ui.point.SetActive(showModel);
		ui.right.SetActive(showOverview);
		ui.left.SetActive(value: true);
		Transform transform = ui.left.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			GameObject gameObject = transform.GetChild(i).gameObject;
			gameObject.SetActive(showFullLeft || gameObject == ui.chooseSoul);
		}
		if (!showModel)
		{
			ClearModel();
		}
	}

	public void SetChooseSoulVisible(bool visible)
	{
		ui.chooseSoul.SetActive(visible);
	}

	public void RegisterOnNavigateRequested(Action<UIHeroInfoTabType> onNavigateRequested)
	{
		_onNavigateRequested = onNavigateRequested;
	}

	private void RequestNavigate(UIHeroInfoTabType page)
	{
		_onNavigateRequested?.Invoke(page);
	}

	private void ShowModel(CfgSkin cfgSkin, GameObject parent)
	{
		if (_entityHelper == null)
		{
			_entityHelper = UIEntityViewHelper.NewFromPool();
		}
		_entityHelper.ShowModel(cfgSkin.MiniL2D_fullPath, parent);
	}

	private void ClearModel()
	{
		_entityHelper?.Put2Pool();
		_entityHelper = null;
	}

	private void OnStarChanged(UIN_CommonDarkLight item, int index)
	{
		int num = 5 - index;
		bool isLight = (heroData.cfgStar?.BigStar ?? 0) >= num;
		item.Show(isLight);
	}

	private void OnSkillChanged(UIN_HeroSkillCell item, int index)
	{
		int key = cfgHero.DefaultSkill.get_Item(index);
		HeroSkill skillData = heroData.skills.get_Item(key);
		item.Show(skillData);
	}

	private void OnAttrChanged(UIN_CommonAttribute item, int index)
	{
		int num = APIUIHeroInfo.BasicAttributeIds[index];
		int attr = heroData.GetAttr(num);
		item.Show(num, attr);
	}

	public HeroData GetFirstSoulHero()
	{
		RefreshSoulHeroes();
		if (refreshedSoulHeroes.Count <= 0)
		{
			return null;
		}
		return refreshedSoulHeroes.get_Item(0);
	}

	private void RefreshSoulHeroes()
	{
		refreshedSoulHeroes.Clear();
		Singleton<HeroModule>.Instance.GetOwnHeros(HeroClassType.None, refreshedSoulHeroes);
		APIUIHeroInfo.SortSoulHeroes(refreshedSoulHeroes);
	}

	private void RefreshSoulList()
	{
		if (soulHeroes.Count == 0)
		{
			RefreshSoulHeroes();
			soulHeroes.AddRange(refreshedSoulHeroes);
			int num = soulHeroes.IndexOf(heroData);
			soulList.RefillCells(soulHeroes.Count, num);
			if (num >= 0)
			{
				soulList.ScrollToCellWithinTime(num, 0.2f);
			}
			return;
		}
		int num2 = soulHeroes.IndexOf(heroData);
		int singleSelectedIndex = soulList.singleSelectedIndex;
		if (singleSelectedIndex != num2)
		{
			soulList.SetSelected(singleSelectedIndex, isOn: false, needNotify: false);
			soulList.SetSelected(num2, isOn: true, needNotify: false);
		}
		soulList.RefreshCells();
		if (singleSelectedIndex != num2 && num2 >= 0)
		{
			soulList.ScrollToCellWithinTime(num2, 0.2f);
		}
	}

	private void OnSoulChanged(UIN_HeroInfoListHead item, int index)
	{
		item.RefreshIcon(soulHeroes.get_Item(index));
		item.CheckRedPoint();
	}

	private void OnSoulSelected(int index, UIN_HeroInfoListHead item, bool isOn)
	{
		if (isOn && index >= 0 && index < soulHeroes.Count)
		{
			HeroData heroData = soulHeroes.get_Item(index);
			if (heroData != this.heroData)
			{
				MsgDispatcher.Broadcast(MsgEventType.HeroInfoRefreshByChangeHero, heroData);
			}
		}
	}

	private void OnClickBtnShowAttrDetails()
	{
		MsgDispatcher.Broadcast(MsgEventType.HeroInfoShowAttrDetails);
	}

	private void OnClickBtnShowFeatureDetail()
	{
		OpenUI<UIHeroFeatureTips>(UD_HeroFeatureTip.Create(heroData));
	}

	private void OnClothesBtn_Clicked()
	{
		if (belongWindow is UIHeroInfo uIHeroInfo)
		{
			uIHeroInfo.OpenSkin();
		}
	}

	private void OnFeelingBtn_Clicked()
	{
		int id = heroData.cfgSoul.Id;
		if (id != TableCenter.global.RoleSoulId && GameDataCenter.PlayerData.soul.TryGetSoul(id, out var soulData))
		{
			ManagerCenter.UI.ShowWindow<UIGirl>(UD_Soul.Create(soulData));
		}
	}
}
