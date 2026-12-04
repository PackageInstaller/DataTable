using System;
using System.Collections.Generic;
using System.Linq;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIFormationPopup : UIBaseWindow
{
	protected class UIB_UIFormationPopup
	{
		public ExButton btnFormOperate { get; protected set; }

		public ExButtonBack btnClose { get; protected set; }

		public GameObject heroInfoRoot { get; protected set; }

		public GameObject heroInfoEmpty { get; protected set; }

		public RectTransform portraitPoint { get; protected set; }

		public ExText textHeroName { get; protected set; }

		public ExImage classTypeIcon { get; protected set; }

		public ExImage attributeTypeIcon { get; protected set; }

		public GameObject star { get; protected set; }

		public GameObject attMould { get; protected set; }

		public ExText fightPower { get; protected set; }

		public ExButton btnDetail { get; protected set; }

		public GameObject skillMould { get; protected set; }

		public GameObject equipItem { get; protected set; }

		public GameObject petItem { get; protected set; }

		public ExLoopVerticalScrollRect loopChooseScroll { get; protected set; }

		public GameObject listEmpty { get; protected set; }

		public ExText heroLv { get; protected set; }

		public ExButton btnAddEquip { get; protected set; }

		public ExButton btnAddPet { get; protected set; }

		public GameObject petEmpty { get; protected set; }

		public ExButton equipLock { get; protected set; }

		public ExButton petLock { get; protected set; }

		public GameObject heroSortComponent { get; protected set; }

		public ExButton btnFilter { get; protected set; }

		public GameObject topLeftBack { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnFormOperate", out var value);
			btnFormOperate = value;
			__binding.TryGetVariableValue<ExButtonBack>("btnClose", out var value2);
			btnClose = value2;
			__binding.TryGetVariableValue<GameObject>("heroInfoRoot", out var value3);
			heroInfoRoot = value3;
			__binding.TryGetVariableValue<GameObject>("heroInfoEmpty", out var value4);
			heroInfoEmpty = value4;
			__binding.TryGetVariableValue<RectTransform>("portraitPoint", out var value5);
			portraitPoint = value5;
			__binding.TryGetVariableValue<ExText>("textHeroName", out var value6);
			textHeroName = value6;
			__binding.TryGetVariableValue<ExImage>("classTypeIcon", out var value7);
			classTypeIcon = value7;
			__binding.TryGetVariableValue<ExImage>("attributeTypeIcon", out var value8);
			attributeTypeIcon = value8;
			__binding.TryGetVariableValue<GameObject>("star", out var value9);
			star = value9;
			__binding.TryGetVariableValue<GameObject>("attMould", out var value10);
			attMould = value10;
			__binding.TryGetVariableValue<ExText>("fightPower", out var value11);
			fightPower = value11;
			__binding.TryGetVariableValue<ExButton>("btnDetail", out var value12);
			btnDetail = value12;
			__binding.TryGetVariableValue<GameObject>("skillMould", out var value13);
			skillMould = value13;
			__binding.TryGetVariableValue<GameObject>("equipItem", out var value14);
			equipItem = value14;
			__binding.TryGetVariableValue<GameObject>("petItem", out var value15);
			petItem = value15;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopChooseScroll", out var value16);
			loopChooseScroll = value16;
			__binding.TryGetVariableValue<GameObject>("listEmpty", out var value17);
			listEmpty = value17;
			__binding.TryGetVariableValue<ExText>("heroLv", out var value18);
			heroLv = value18;
			__binding.TryGetVariableValue<ExButton>("btnAddEquip", out var value19);
			btnAddEquip = value19;
			__binding.TryGetVariableValue<ExButton>("btnAddPet", out var value20);
			btnAddPet = value20;
			__binding.TryGetVariableValue<GameObject>("petEmpty", out var value21);
			petEmpty = value21;
			__binding.TryGetVariableValue<ExButton>("equipLock", out var value22);
			equipLock = value22;
			__binding.TryGetVariableValue<ExButton>("petLock", out var value23);
			petLock = value23;
			__binding.TryGetVariableValue<GameObject>("heroSortComponent", out var value24);
			heroSortComponent = value24;
			__binding.TryGetVariableValue<ExButton>("btnFilter", out var value25);
			btnFilter = value25;
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value26);
			topLeftBack = value26;
		}
	}

	private enum OperationType
	{
		Add,
		Exchange,
		Remove
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIFormationPopup",
		layer = EUILayer.Normal
	};

	private LoopScrollAdapter<UIN_CommonHeroBustCell> _loopOwnHeros;

	private ListScrollAdapter<UIN_CommonAttribute> _attrs;

	private ListScrollAdapter<UIN_CommonDarkLight> _stars;

	private ListScrollAdapter<UIN_HeroSkillCell> _skills;

	private UIN_FormationPet _petUnit;

	private UIN_CommonEquip _equipItem;

	private FormationHeroData _operatingFromHeroData;

	private HeroData _selectHeroData;

	private List<HeroData> _filteredHeroList = new List<HeroData>();

	private OperationType _operationBtnState;

	private UIEntityViewHelper _portraitEntityHelper;

	private UIN_HeroSortComponent _heroSortComponent;

	private HeroFilterData _filterData;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIFormationPopup ui { get; set; }

	private UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIFormationPopup();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		_heroSortComponent = InitChildNode<UIN_HeroSortComponent>(ui.heroSortComponent, showFollowParent: true);
		_heroSortComponent.onValueChanged += OnHeroSortComponentValueChanged;
		_loopOwnHeros = InitLoopScroll<UIN_CommonHeroBustCell>(ui.loopChooseScroll, OnHeroChanged);
		_loopOwnHeros.InitSelector(OnHeroSelected);
		_attrs = InitListScroll<UIN_CommonAttribute>(ui.attMould, OnAttrChanged);
		_stars = InitListScroll<UIN_CommonDarkLight>(ui.star, OnStarChanged);
		_skills = InitListScroll<UIN_HeroSkillCell>(ui.skillMould, OnSkillChanged);
		_petUnit = InitChildNode<UIN_FormationPet>(ui.petItem);
		_equipItem = InitChildNode<UIN_CommonEquip>(ui.equipItem);
		_equipItem.SetCallClickSelf(OnClickEquip);
		ui.heroInfoEmpty.SetActive(value: false);
		ui.heroInfoRoot.SetActive(value: false);
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_FormationPopup uD_FormationPopup = (UD_FormationPopup)data;
		int formId = uD_FormationPopup.formId;
		int formPos = uD_FormationPopup.formPos;
		int selectHeroCid = uD_FormationPopup.selectHeroCid;
		PlayerData playerData = GameDataCenter.PlayerData;
		FormationHeroData formationHeroData = playerData.formation.GetFormation(formId).GetFormationHeroData(formPos);
		playerData.hero.FindHeroDataByCid(selectHeroCid, out var heroData);
		_operatingFromHeroData = formationHeroData;
		_selectHeroData = heroData;
		RefreshHeroList();
	}

	protected override void OnHide()
	{
		ClearModel();
		ClearData();
		SetFilterData2Null();
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<int>(MsgEventType.OneHeroChanged, OnHeroChanged);
		uiMsgDispatcher.AddListener<FormationData>(MsgEventType.FormationChanged, OnFormationChanged);
	}

	private void OnHeroChanged(int heroCid)
	{
		_loopOwnHeros.RefreshCells();
		if (_selectHeroData != null && _selectHeroData.cid == heroCid)
		{
			RefreshSelectedHero();
		}
	}

	protected override void AddUGUIListener()
	{
		ui.btnDetail.onClick.AddListener(OnClickBtnHeroDetail);
		ui.btnFormOperate.onClick.AddListener(OnClickBtnFormOperate);
		ui.btnClose.onClick.AddListener(Close);
		ui.btnAddEquip.AddClickEvent(OnClickAddEquip);
		ui.btnAddPet.AddClickEvent(OnClickPet);
		ui.equipLock.AddClickEvent(OnClickEquipLock);
		ui.petLock.AddClickEvent(OnClickPetLock);
		ui.btnFilter.onClick.AddListener(OnClickBtnFilter);
	}

	protected override void OnDispose()
	{
	}

	private void ClearData()
	{
		_operatingFromHeroData = null;
		_selectHeroData = null;
		_filteredHeroList.Clear();
	}

	private async UniTaskVoid HandleFilter()
	{
		await OpenUIAsync<UIHeroListFilter>(UD_HeroListFilter.Create(_filterData));
		UIHeroListFilter interactTaskUI = ManagerCenter.UI.GetInteractTaskUI<UIHeroListFilter>();
		try
		{
			IQIGame.Onigao.Game.UIInteractResult<HeroFilterData> uIInteractResult = await interactTaskUI.AwaitOperation();
			if (uIInteractResult.type == IQIGame.Onigao.Game.UIInteractResultType.Success)
			{
				SetFilterData2Null();
				_filterData = uIInteractResult.value;
				RefreshHeroList();
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
	}

	private void OnHeroSortComponentValueChanged(HeroSortType sortType, bool isAsc)
	{
		RefreshHeroList();
	}

	private void RefreshHeroList()
	{
		List<HeroData> list = ListPool<HeroData>.Get();
		Singleton<HeroModule>.Instance.GetOwnHeros(HeroClassType.None, list);
		_filteredHeroList.Clear();
		HeroListUtil.Filter(list, _filterData, _filteredHeroList);
		ListPool<HeroData>.Put(list);
		HeroListUtil.Sort(_filteredHeroList, _heroSortComponent.sortType, !_heroSortComponent.isAsc, _operatingFromHeroData.formation);
		int selectHeroIndex = GetSelectHeroIndex(_filteredHeroList);
		_loopOwnHeros.RefillCells(_filteredHeroList.Count, (selectHeroIndex >= 0) ? selectHeroIndex : 0);
		ui.listEmpty.SetActive(_filteredHeroList.Count == 0);
	}

	private void SetFilterData2Null()
	{
		if (_filterData != null)
		{
			ClassPool<HeroFilterData>.Put(_filterData);
			_filterData = null;
		}
	}

	private int GetSelectHeroIndex(List<HeroData> ownList)
	{
		if (_selectHeroData != null)
		{
			for (int i = 0; i < ownList.Count; i++)
			{
				if (_selectHeroData == ownList.get_Item(i))
				{
					return i;
				}
			}
		}
		return -1;
	}

	private void OnHeroChanged(UIN_CommonHeroBustCell item, int index)
	{
		HeroData heroData = _filteredHeroList.get_Item(index);
		int formationHeroPosByHeroCid = _operatingFromHeroData.formation.GetFormationHeroPosByHeroCid(heroData.cid);
		bool flag = formationHeroPosByHeroCid != -1;
		FormationPositionType posType = ((flag && _operatingFromHeroData.pos == formationHeroPosByHeroCid) ? FormationPositionType.RightOnThisPos : (flag ? FormationPositionType.InFormation : FormationPositionType.None));
		item.Show(heroData, posType);
	}

	private void OnHeroSelected(int index, UIN_CommonHeroBustCell item, bool isOn)
	{
		if (isOn)
		{
			HeroData selectHeroData = _filteredHeroList.get_Item(index);
			_selectHeroData = selectHeroData;
			RefreshSelectedHero();
		}
	}

	private void RefreshSelectedHero()
	{
		HeroData selectHeroData = _selectHeroData;
		bool flag = selectHeroData != null;
		ui.heroInfoEmpty.SetActive(!flag);
		ui.heroInfoRoot.SetActive(flag);
		ui.btnFormOperate.SetActive(flag);
		if (selectHeroData != null)
		{
			ui.textHeroName.text = Singleton<HeroModule>.Instance.GetHeroName(selectHeroData);
			SetImageSprite(ui.classTypeIcon, APIUIHeroInfo.GetHeroClassTypeIcon(selectHeroData.cfgData.HeroClass));
			SetImageSprite(ui.attributeTypeIcon, APIUIFormationPopup.GetHeroElementTypeIcon(selectHeroData.cfgData.HeroElementType));
			ShowModel(selectHeroData.cfgSkin.MiniL2D_fullPath, ui.portraitPoint);
			ui.heroLv.text = APIUIFormationPopup.GetLvStr(selectHeroData.level, selectHeroData.maxLv);
			_stars.RefillCells(5);
			_skills.RefillCells(APIUIHeroInfo.DefaultSkillCount);
			ExText fightPower = ui.fightPower;
			int key = selectHeroData.fightPower;
			fightPower.text = key.ToString();
			_attrs.RefillCells(APIUIHeroInfo.BasicAttributeIds.Length);
			bool flag2 = _selectHeroData.level >= APIUIHeroInfo.LimitLvUnlockHeroPetColumn && Singleton<FunctionModule>.Instance.CheckIsOpen(10013);
			ui.petLock.SetActive(!flag2);
			ui.btnAddPet.SetActive(flag2);
			bool flag3 = GameDataCenter.PlayerData.pet.TryGetValue(_selectHeroData.petId, out var outPet);
			ui.petEmpty.SetActive(flag2 && !flag3);
			if (flag3)
			{
				_petUnit.Show(outPet);
			}
			else
			{
				_petUnit.Hide();
			}
			bool flag4 = _selectHeroData.level >= APIUIHeroInfo.LimitLvUnlockHeroEquipColumns.get_Item(0) && Singleton<FunctionModule>.Instance.CheckIsOpen(10009);
			ui.equipLock.SetActive(!flag4);
			ui.btnAddEquip.SetActive(flag4 && _selectHeroData.equips.Count == 0);
			_selectHeroData.equips.FirstOrDefault().Deconstruct(out key, out var value);
			long num = value;
			if (num != 0L && Singleton<ItemModule>.Instance.TryGetItem(num, out var item))
			{
				_equipItem.Show((ItemEquipmentData)item, 1);
			}
			else
			{
				_equipItem.Hide();
			}
			OperationType operationType = OperationType.Add;
			if (_operatingFromHeroData.heroData == _selectHeroData)
			{
				operationType = OperationType.Remove;
			}
			else if (_selectHeroData != null && _operatingFromHeroData.formation.GetFormationHeroDataByHeroCid(_selectHeroData.cid) != null)
			{
				operationType = OperationType.Exchange;
			}
			_operationBtnState = operationType;
			ui.btnFormOperate.text = APIUIFormation.GetFormPopBtnText((int)operationType);
		}
	}

	private void ShowModel(string assetPath, Transform parent)
	{
		if (_portraitEntityHelper == null)
		{
			_portraitEntityHelper = UIEntityViewHelper.NewFromPool();
		}
		_portraitEntityHelper.ShowModel(assetPath, parent);
	}

	private void ClearModel()
	{
		if (_portraitEntityHelper != null)
		{
			_portraitEntityHelper.Put2Pool();
			_portraitEntityHelper = null;
		}
	}

	private void OnClickEquip(int index, UIN_CommonEquip cell)
	{
		OnClickAddEquip();
	}

	private void OnAttrChanged(UIN_CommonAttribute item, int index)
	{
		int num = APIUIHeroInfo.BasicAttributeIds[index];
		int attr = _selectHeroData.GetAttr(num);
		item.Show(num, attr);
	}

	private void OnStarChanged(UIN_CommonDarkLight item, int index)
	{
		item.Show(index < _selectHeroData.cfgStar.BigStar);
	}

	private void OnSkillChanged(UIN_HeroSkillCell item, int index)
	{
		int key = _selectHeroData.cfgData.DefaultSkill.get_Item(index);
		HeroSkill skillData = _selectHeroData.skills.get_Item(key);
		item.Show(skillData);
	}

	private void OnClickBtnHeroDetail()
	{
		UD_HeroInfo uData = UD_HeroInfo.NewFromPool().Sync(_selectHeroData, isShowList: false);
		OpenUI<UIHeroInfo>(uData);
	}

	private void OnClickBtnFormOperate()
	{
		int num = _selectHeroData?.cid ?? 0;
		int heroCid = ((_operationBtnState != OperationType.Remove) ? num : 0);
		if (_operatingFromHeroData.formation.formId == Singleton<FormationModule>.Instance.defaultFormId)
		{
			int regularCount = _operatingFromHeroData.formation.GetRegularCount();
			int formationHeroPosByHeroCid = _operatingFromHeroData.formation.GetFormationHeroPosByHeroCid(num);
			if (regularCount == 1 && ((_operatingFromHeroData.pos >= FormationConst.BenchStartPos && _operatingFromHeroData.cid <= 0 && _operationBtnState == OperationType.Exchange) || (_operationBtnState == OperationType.Remove && formationHeroPosByHeroCid < FormationConst.BenchStartPos)))
			{
				NoticeModule.ShowNoticeNoCall(20021);
				return;
			}
		}
		OnClickBtnFormOperateAsync(heroCid).Forget();
	}

	private async UniTaskVoid OnClickBtnFormOperateAsync(int heroCid)
	{
		if ((await FormationModule.NetCore.CS_setHero(_operatingFromHeroData.formation.formId, _operatingFromHeroData.pos, heroCid)).IsSuccess)
		{
			Close();
		}
	}

	private void OnClickAddEquip()
	{
		UD_HeroInfo uData = UD_HeroInfo.NewFromPool().Sync(_selectHeroData, isShowList: false, 0, 1);
		OpenUI<UIHeroInfo>(uData);
	}

	private void OnClickPet()
	{
		OnClickAddEquip();
	}

	private void OnFormationChanged(FormationData formationData)
	{
		if (formationData.formId == _operatingFromHeroData.formation.formId)
		{
			RefreshHeroList();
		}
	}

	private void OnClickEquipLock()
	{
		NoticeModule.ShowNoticeNoCall(Singleton<FunctionModule>.Instance.CheckIsOpen(10009) ? 20111 : 20110);
	}

	private void OnClickPetLock()
	{
		NoticeModule.ShowNoticeNoCall(Singleton<FunctionModule>.Instance.CheckIsOpen(10013) ? 20111 : 20110);
	}

	private void OnClickBtnFilter()
	{
		HandleFilter().Forget();
	}
}
