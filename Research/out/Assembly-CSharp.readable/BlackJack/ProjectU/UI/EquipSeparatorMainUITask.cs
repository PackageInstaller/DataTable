using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorMainUITask(string p1) : UITask(typeof(EquipSeparatorMainUITask).Name)
{
	public class PvpTeamData
	{
		public List<int> m_myTeamList;

		public List<int> m_spareTeamList;
	}

	[Flags]
	private enum StateMask
	{
		None = 0,
		Init = 2
	}

	private StateMask m_stateMask;

	private const string InitStrKey = "InitStrKey";

	private EquipSeparatorMainUIController m_mainCtrl;

	private EquipSeparatorHeroDetailUI m_heroDetailUI;

	private EquipSeparatorHeroListUI m_heroListUI;

	private CharacterSelectSkillUIController _m_selectSkillUI;

	private EquipSeparatorHeroSyncUI _m_heroSyncUI;

	private EquipSeparatorChuanGongUI m_chuanGongUI;

	private StaticActor m_selectedStaticActor;

	private EquipSeparatorType m_equipSeparatorType;

	private IEnumerable<IStaticActor> m_staticActorsHeroList;

	private List<IStaticActor> m_filterHeroList;

	private CharacterShowInfo m_charShowInfo = new CharacterShowInfo();

	private List<Type> m_filtrateTypeList = new List<Type>
	{
		typeof(Rarity),
		typeof(ActorSign),
		typeof(CareerType)
	};

	private CharFiltrateInfo m_heroFiltrateInfo = new CharFiltrateInfo();

	private bool m_isAscend = true;

	private CharacterSortType m_characterSortType;

	private HashSet<int> m_collectHeroHashSet;

	private PvpTeamData m_pvpTeamData;

	private EquipSeparatorData m_equipData;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "EquipSeparatorMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/PeiZhuangSeparationUIPrefab.prefab",
			m_isUILayer = true,
			m_index = 0
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[4]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "EquipSeparatorMainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.EquipSeparatorMainUIController"),
			m_ctrlName = "EquipSeparatorMainUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "EquipSeparatorMainUILayer",
			m_attachPath = "./Margin/HeroListPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.EquipSeparatorHeroListUI"),
			m_ctrlName = "EquipSeparatorHeroListUI"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "EquipSeparatorMainUILayer",
			m_attachPath = "./Margin/HeroListPanel/Group",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.EquipSeparatorHeroDetailUI"),
			m_ctrlName = "EquipSeparatorHeroDetailUI"
		},
		new UIControllerDesc
		{
			m_ctrlName = "EquipSeparatorChuanGongUI",
			m_attachPath = "./Margin/PassOnGroup",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.EquipSeparatorChuanGongUI"),
			m_attachLayerName = "EquipSeparatorMainUILayer"
		}
	};

	private CharacterSelectSkillUIController m_selectSkillUI
	{
		get
		{
			if (null == _m_selectSkillUI)
			{
				GameObject p = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(ConstDefine.m_selectSkillResPath), m_layerArray[0].LayerPrefabRoot.transform);
				_m_selectSkillUI = GameObjectUtility.AddControllerToGameObject<CharacterSelectSkillUIController>(p);
				_m_selectSkillUI.EventOnClose += OnSelectSKillUIClose;
				_m_selectSkillUI.EventOnHeroSkillsSelect += OnCharacterSkillSelect;
			}
			return _m_selectSkillUI;
		}
	}

	private EquipSeparatorHeroSyncUI m_heroSyncUI
	{
		get
		{
			if (null == _m_heroSyncUI)
			{
				GameObject p = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/HeroicSpiritSynchronizationPanel.prefab"), m_layerArray[0].LayerPrefabRoot.transform);
				_m_heroSyncUI = GameObjectUtility.AddControllerToGameObject<EquipSeparatorHeroSyncUI>(p);
				_m_heroSyncUI.SetButtonClickListener("m_heroicSpiritSyncButton", OnHeroSyncConfirmBtnClick);
				_m_heroSyncUI.SetButtonClickListener("m_bGBtn", OnHeroSyncBgBtnClick);
			}
			return _m_heroSyncUI;
		}
	}

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(OperationalActivityType p1, UIIntent p2, Action<bool> p3, CharacterSortType p4 = CharacterSortType.Power, int p5 = 0, PvpTeamData p6 = null)
	{
		ConfigDataEquipSeparatorTypeInfo equipSeparatorTypeInfoByActivity = EquipSeparatorWrapper.GetEquipSeparatorTypeInfoByActivity(p1, 0);
		if (equipSeparatorTypeInfoByActivity == null)
		{
			p3?.Invoke(obj: false);
			TipWindowUITask.ShowTipWindow(14620, TipWindowUITask.TipType.Normal);
			return;
		}
		EquipSeparatorData equipSeparatorData = new EquipSeparatorData(equipSeparatorTypeInfoByActivity.ESType);
		equipSeparatorData.SelectCharId = p5;
		equipSeparatorData.SetPvpTeamData(p6);
		equipSeparatorData.SortType = p4;
		StartUITask(p2, equipSeparatorData, p3);
	}

	public static void StartUITask(int p1, UIIntent p2, Action<bool> p3, CharacterSortType p4 = CharacterSortType.Power, int p5 = 0, PvpTeamData p6 = null)
	{
		ConfigDataEquipSeparatorTypeInfo equipSeparatorTypeInfoByActivity = EquipSeparatorWrapper.GetEquipSeparatorTypeInfoByActivity(OperationalActivityType.OperationalActivityType_None, p1);
		if (equipSeparatorTypeInfoByActivity == null)
		{
			p3?.Invoke(obj: false);
			TipWindowUITask.ShowTipWindow(14620, TipWindowUITask.TipType.Normal);
			return;
		}
		EquipSeparatorData equipSeparatorData = new EquipSeparatorData(equipSeparatorTypeInfoByActivity.ESType);
		equipSeparatorData.SelectCharId = p5;
		equipSeparatorData.SetPvpTeamData(p6);
		equipSeparatorData.SortType = p4;
		StartUITask(p2, equipSeparatorData, p3);
	}

	public static void StartUITask(EquipSeparatorType p1, UIIntent p2, Action<bool> p3, CharacterSortType p4 = CharacterSortType.Power, int p5 = 0, PvpTeamData p6 = null)
	{
		int p7 = 0;
		if (!GameStaticVar.gamePlayer._0024btD(p1, out p7) || !GameStaticVar.gamePlayer._0024BtD(p1, out p7))
		{
			p3?.Invoke(obj: false);
			TipWindowUITask.ShowTipWindow(14621, TipWindowUITask.TipType.Normal);
			return;
		}
		EquipSeparatorData equipSeparatorData = new EquipSeparatorData(p1);
		equipSeparatorData.SelectCharId = p5;
		equipSeparatorData.SetPvpTeamData(p6);
		equipSeparatorData.SortType = p4;
		StartUITask(p2, equipSeparatorData, p3);
	}

	public static void StartUITask(UIIntent p1, EquipSeparatorData p2, Action<bool> p3)
	{
		int p4 = 0;
		if (!GameStaticVar.gamePlayer._0024btD(p2.EquipType, out p4) || !GameStaticVar.gamePlayer._0024BtD(p2.EquipType, out p4))
		{
			p3?.Invoke(obj: false);
			TipWindowUITask.ShowTipWindow(14621, TipWindowUITask.TipType.Normal);
			return;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(EquipSeparatorMainUITask).Name);
		uIIntentReturnable.SetParam("InitStrKey", true);
		uIIntentReturnable.SetParam("data", p2);
		UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p3);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as EquipSeparatorMainUIController;
			m_heroListUI = m_uiCtrlArray[1] as EquipSeparatorHeroListUI;
			m_heroDetailUI = m_uiCtrlArray[2] as EquipSeparatorHeroDetailUI;
			m_chuanGongUI = m_uiCtrlArray[3] as EquipSeparatorChuanGongUI;
		}
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackBtnClick);
			m_mainCtrl.SetButtonClickListener("m_menuButton", OnMenuBtnClick);
			m_mainCtrl.SetButtonClickListener("m_soulInjectionButton", OnSoulInjectionBtnClick);
			m_mainCtrl.SetButtonClickListener("m_accessoriesButton", OnAccessoriesBtnClick);
			m_mainCtrl.SetButtonClickListener("m_allSyncButton", OnAllSyncBtnClick);
			m_mainCtrl.SetButtonClickListener("m_heroicSpiritSyncButton", OnHeroicSyncBtnClick);
			m_mainCtrl.SetButtonClickListener("m_filterButton", OnFilterBtnClick);
			m_mainCtrl.SetButtonClickListener("m_filterOrangeBtn", OnFilterBtnClick);
			m_mainCtrl.EventOnChooseCharacterSortType += OnChangeCharacterSortType;
			m_mainCtrl.SetButtonClickListener("m_ordertButton", OnSortOrderBtnClick);
			m_mainCtrl.SetButtonClickListener("m_sortButton", OnSortBtnClick);
			m_mainCtrl.SetButtonClickListener("m_chuanGongBtn", OnChuanGongBtnClick);
		}
		if ((bool)m_heroListUI)
		{
			m_heroListUI.EventOnClcikHeroItem += OnHeroItemBtnClick;
		}
		if ((bool)m_heroDetailUI)
		{
			m_heroDetailUI.m_skillDesDummy = m_mainCtrl.m_skillDesDummy;
			m_heroDetailUI.m_skillUI.SetButtonClickListener("m_changeButton", OnChangeSkillBtnClick);
			m_heroDetailUI.m_starSoulUI.SetButtonClickListener("m_changeButton", OnStarSoulChangeBtnClick);
			m_heroDetailUI.m_weaponUI.SetButtonClickListener("m_carryButton", OnAddFabaoBtnClick);
			m_heroDetailUI.m_weaponUI.SetButtonClickListener("m_changeButton", OnChangeSoulBtnClick);
			m_heroDetailUI.m_weaponUI.SetButtonClickListener("m_slot1", OnChangeSoulBtnClick);
			m_heroDetailUI.m_weaponUI.SetButtonClickListener("m_slot2", OnChangeSoulBtnClick);
			m_heroDetailUI.m_weaponUI.SetButtonClickListener("m_slot3", OnChangeSoulBtnClick);
			m_heroDetailUI.m_accessoriesUI.SetButtonClickListener("m_changeButton", OnChangeAccessoriesBtnClick);
			m_heroDetailUI.EventOnHunLianSlotClick += OnHunLianClickCb;
		}
		if ((bool)m_chuanGongUI)
		{
			m_chuanGongUI.SetButtonClickListener("m_chuanGongBGBtn", OnChuanGongBGBtnClick);
			m_chuanGongUI.SetButtonClickListener("m_chuanGongExplainBtn", OnChuanGongExplainBtnClick);
		}
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		if (!GameStaticVar.gamePlayer._0024HWd(m_equipSeparatorType))
		{
			TipWindowUITask.ShowTipWindow(14620, TipWindowUITask.TipType.Normal);
			ReturnPrevUITask();
			Pause();
			return false;
		}
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		Singleton<EquipSeparatorDataManager>.DestroyInstance();
	}

	protected override void UpdateView()
	{
		UIIntentReturnable uIIntentReturnable = m_currIntent as UIIntentReturnable;
		m_equipData = uIIntentReturnable.GetClassParam<EquipSeparatorData>("data");
		EquipSeparatorType equipType = m_equipData.EquipType;
		m_equipSeparatorType = equipType;
		EquipSeparatorWrapper.EnterEquipSeparator(typeof(EquipSeparatorMainUITask).Name, m_equipSeparatorType, p3: true);
		if (uIIntentReturnable.GetStructParam<bool>("InitStrKey"))
		{
			m_stateMask |= StateMask.Init;
			uIIntentReturnable.SetParam("InitStrKey", false);
		}
		if ((m_stateMask & StateMask.Init) != 0)
		{
			Clear();
			CloseOtherUILayer();
			int selectCharId = m_equipData.SelectCharId;
			m_pvpTeamData = m_equipData.PvpTeamData;
			CharacterSortType sortType = m_equipData.SortType;
			m_heroListUI.SetEquipSeparatorData(m_equipData);
			m_staticActorsHeroList = Singleton<EquipSeparatorDataManager>.Instance.GetAllActorList();
			InitSortFilterUI(sortType);
			OnReloadAllActorAndRefreshUI(p1: false, selectCharId);
			PlayUIProcess(m_mainCtrl.ShowMainUI(p1: true));
			bool p = GameStaticVar.gamePlayer._0024QWd(m_equipSeparatorType);
			m_mainCtrl.m_chuanGongBtn.SetActiveSafely(p);
		}
		else
		{
			OnReloadAllActorAndRefreshUI(p1: false, m_selectedStaticActor._0024IJC());
		}
		m_mainCtrl.SetFilterBtnUI(m_heroFiltrateInfo.HasValue());
		m_stateMask = StateMask.None;
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (State == TaskState.Running && !m_currPipeLineCtx.m_isRuning && IsUIInputEnable && !GameStaticVar.gamePlayer._0024HWd(m_equipSeparatorType))
		{
			TipWindowUITask.ShowTipWindow(14620, TipWindowUITask.TipType.Normal);
			OnBackBtnClick(null);
		}
	}

	private void OnBackBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.ShowMainUI(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask((bool flag2) =>
			{
				if (flag2)
				{
					Pause();
				}
			});
		});
	}

	private void OnMenuBtnClick(UIControllerBase p1)
	{
		QuickEnterUITask.SetBelongUITask(this);
	}

	private void OnSoulInjectionBtnClick(UIControllerBase p1)
	{
		Debug.Log("EquipSeparatorMainUITask-OnSoulInjectionBtnClick-" + m_equipSeparatorType);
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SoulSetChange) || !UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulSetChange) || !EquipSeparatorWrapper.IsEquipValid(m_equipSeparatorType, p2: true))
		{
			return;
		}
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = m_selectedStaticActor._0024iNd();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Key == WeaponSlotStatus.CantUnlock || array[i].Key == WeaponSlotStatus.CanUnlock)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulSetTip1);
				return;
			}
		}
		SoulPackSetUITask.StartTask(m_selectedStaticActor._0024JNd(), m_currIntent, CharacterDetailDataType.EquipSeparator, m_equipSeparatorType, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnAccessoriesBtnClick(UIControllerBase p1)
	{
		if (EquipSeparatorWrapper.IsEquipValid(m_equipSeparatorType, p2: true))
		{
			Debug.Log("EquipSeparatorMainUITask-OnAccessoriesBtnClick-" + m_equipSeparatorType);
			EnchantmentSetUITask.StartUITask(m_selectedStaticActor._0024IJC(), CharacterDetailDataType.EquipSeparator, m_equipSeparatorType, m_currIntent);
		}
	}

	private void OnAllSyncBtnClick(UIControllerBase p1)
	{
		MessageBox.Show(StringTableId.StringTableId_EquipmentSeparationTip4.GetString(), () =>
		{
			OnAllSyncReq();
		}, null);
	}

	private void OnAllSyncReq()
	{
		new EquipSeparatorEntitySyncReqNetTask(m_equipSeparatorType).Send((EquipSeparatorEntitySyncReqNetTask p1) =>
		{
			if (p1.Result == 0)
			{
				Singleton<EquipSeparatorDataManager>.Instance.ReloadAllActor();
				StartUpdatePipeLine();
			}
		});
	}

	private void OnHeroicSyncBtnClick(UIControllerBase p1)
	{
		m_heroSyncUI.SetActiveSafely(p2: true);
		m_heroSyncUI.RefreshUI(m_selectedStaticActor, m_equipSeparatorType);
	}

	private void OnHeroSyncConfirmBtnClick(UIControllerBase p1)
	{
		string name = m_selectedStaticActor._0024Qmd().Name;
		if (MessageBox.NeedConfirm(ENMessageBoxConfirmMask.EquipSeparatorHeroSync))
		{
			MessageBox.Show(string.Format(StringTableId.StringTableId_EquipmentSeparationTip3.GetString(), name, name), HandleHeroSyncConfirm, null, (bool flag) =>
			{
				MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.EquipSeparatorHeroSync, !flag);
			});
		}
		else
		{
			HandleHeroSyncConfirm();
		}
	}

	private void HandleHeroSyncConfirm()
	{
		string p = string.Empty;
		if (CheckHasConflict(m_selectedStaticActor._0024IJC(), out p))
		{
			MessageBox.ShowByScrollView(p, () =>
			{
				OnHeroSyncApply(p1: true);
			}, () =>
			{
				OnHeroSyncApply(p1: false);
			});
		}
		else
		{
			OnHeroSyncApply(p1: false);
		}
	}

	private bool CheckHasConflict(int p1, out string p2)
	{
		bool flag = false;
		p2 = "";
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(string.Format(StringTableId.StringTableId_EquipmentSeparationTip1.GetString(), m_selectedStaticActor._0024Qmd().Name));
		if (!(GameStaticVar.gamePlayer._0024ItD(m_equipSeparatorType, p1) is StaticActor staticActor))
		{
			return false;
		}
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = staticActor._0024iNd();
		for (int i = 0; i < array.Length; i++)
		{
			KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair = array[i];
			if (keyValuePair.Key == WeaponSlotStatus.Inlayed)
			{
				int num = GameStaticVar.gamePlayer._0024OWd(m_equipSeparatorType, keyValuePair.Value.InstanceId);
				if (num != 0 && num != p1)
				{
					flag = true;
					string arg = StringTableId.StringTableId_EquipmentSeparationTip5.GetString();
					string itemName = keyValuePair.Value.ItemConfig.ItemName;
					IStaticActor staticActor2 = GameStaticVar.gamePlayer._0024ItD(m_equipSeparatorType, num);
					string arg2 = ((staticActor2 != null) ? staticActor2._0024Qmd().Name : string.Empty);
					stringBuilder.AppendLine(string.Format(StringTableId.StringTableId_EquipmentSeparationTip2.GetString(), arg, itemName, arg2));
				}
			}
		}
		foreach (CharacterEquipInfo item in staticActor._0024gMd())
		{
			int num2 = GameStaticVar.gamePlayer._0024pWd(m_equipSeparatorType, item.ScrollInstanceId);
			if (num2 != 0 && num2 != p1)
			{
				flag = true;
				string arg3 = StringTableId.StringTableId_SpecialCollectionEnchantmentScroll.GetString();
				string itemName2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.ScrollId).ItemName;
				IStaticActor staticActor3 = GameStaticVar.gamePlayer._0024ItD(m_equipSeparatorType, num2);
				string arg4 = ((staticActor3 != null) ? staticActor3._0024Qmd().Name : string.Empty);
				stringBuilder.AppendLine(string.Format(StringTableId.StringTableId_EquipmentSeparationTip2.GetString(), arg3, itemName2, arg4));
			}
		}
		int p3 = 0;
		int charWeaponUsingFaBao = staticActor.GetCharWeaponUsingFaBao(out p3);
		if (charWeaponUsingFaBao > 0)
		{
			int num3 = GameStaticVar.gamePlayer._0024PWd(m_equipSeparatorType, charWeaponUsingFaBao, p3);
			if (num3 != 0 && num3 != p1)
			{
				flag = true;
				string arg5 = StringTableId.StringTableId_EquipmentSeparationTip6.GetString();
				string name = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(charWeaponUsingFaBao).Name;
				IStaticActor staticActor4 = GameStaticVar.gamePlayer._0024ItD(m_equipSeparatorType, num3);
				string arg6 = ((staticActor4 != null) ? staticActor4._0024Qmd().Name : string.Empty);
				stringBuilder.AppendLine(string.Format(StringTableId.StringTableId_EquipmentSeparationTip2.GetString(), arg5, name, arg6));
			}
		}
		bool flag2 = false;
		StringBuilder stringBuilder2 = null;
		if (GodDemonUIUtil.IsGodDemon(staticActor._0024XgC()))
		{
			foreach (int item2 in staticActor._0024XjC())
			{
				int charJoinedToGodDemonId = EquipSeparatorWrapper.GetCharJoinedToGodDemonId(item2);
				if (charJoinedToGodDemonId != 0 && charJoinedToGodDemonId != p1)
				{
					flag2 = true;
					if (stringBuilder2 == null)
					{
						stringBuilder2 = new StringBuilder();
						stringBuilder2.AppendLine(string.Format(StringTableId.StringTableId_GodDemonEquipTip1.GetString(), m_selectedStaticActor._0024Qmd().Name));
					}
					IStaticActor staticActor5 = GameStaticVar.gamePlayer._0024ItD(m_equipSeparatorType, item2);
					IStaticActor staticActor6 = GameStaticVar.gamePlayer._0024ItD(m_equipSeparatorType, charJoinedToGodDemonId);
					string arg7 = ((staticActor5 != null) ? staticActor5._0024Qmd().Name : string.Empty);
					string arg8 = ((staticActor6 != null) ? staticActor6._0024Qmd().Name : string.Empty);
					stringBuilder2.AppendLine(string.Format(StringTableId.StringTableId_EquipmentSeparationTip2.GetString(), arg7, arg8, string.Empty));
				}
			}
		}
		bool result = flag | flag2;
		StringBuilder stringBuilder3;
		if (flag)
		{
			stringBuilder3 = stringBuilder;
		}
		else
		{
			stringBuilder3 = (flag2 ? stringBuilder2 : null);
		}
		if (stringBuilder3 != null)
		{
			if (flag & flag2)
			{
				stringBuilder3.AppendLine();
				stringBuilder3.Append(stringBuilder2.ToString());
			}
			p2 = stringBuilder3.ToString();
		}
		return result;
	}

	private void OnHeroSyncApply(bool p1)
	{
		new EquipSeparatorCharacterSyncReqNetTask(m_equipSeparatorType, m_selectedStaticActor._0024IJC(), p1).Send((EquipSeparatorCharacterSyncReqNetTask equipSeparatorCharacterSyncReqNetTask) =>
		{
			m_heroSyncUI.SetActiveSafely(p2: false);
			Singleton<EquipSeparatorDataManager>.Instance.ReloadAllActor();
			StartUpdatePipeLine();
		});
	}

	private void OnHeroSyncBgBtnClick(UIControllerBase p1)
	{
		m_heroSyncUI.SetActiveSafely(p2: false);
	}

	private void OnChangeSkillBtnClick(UIControllerBase p1)
	{
		if (EquipSeparatorWrapper.IsEquipValid(m_equipSeparatorType, p2: true))
		{
			m_selectSkillUI.SetActiveSafely(p2: true);
			m_charShowInfo._0024gTb(GetRealStaticActor(m_selectedStaticActor._0024IJC()));
			m_selectSkillUI.UpdateCharacterView(m_charShowInfo, CharacterSelectChgType.EquipSeparator, null, m_equipSeparatorType);
		}
	}

	private void OnAddFabaoBtnClick(UIControllerBase p1)
	{
		if (EquipSeparatorWrapper.IsEquipValid(m_equipSeparatorType, p2: true))
		{
			Debug.Log("EquipSeparatorMainUITask-OnAddFabaoBtnClick-" + m_equipSeparatorType);
			CharacterWeaponUseFaBaoUITask.StartTask(CurrentIntent, m_selectedStaticActor._0024IJC(), null, m_equipSeparatorType, CharacterDetailDataType.EquipSeparator);
		}
	}

	private void OnChangeSoulBtnClick(UIControllerBase p1)
	{
		if (!EquipSeparatorWrapper.IsEquipValid(m_equipSeparatorType, p2: true))
		{
			return;
		}
		Debug.Log("EquipSeparatorMainUITask-OnChangeSoulBtnClick-" + m_equipSeparatorType);
		SoulInsertUITask.StartTask(m_selectedStaticActor._0024JNd(), 0, m_currIntent, p4: false, CharacterDetailDataType.EquipSeparator, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		}, m_equipSeparatorType);
	}

	private void OnChangeAccessoriesBtnClick(UIControllerBase p1)
	{
		Debug.Log("EquipSeparatorMainUITask-OnChangeAccessoriesBtnClick-" + m_equipSeparatorType);
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EquipEnhance) || !UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EquipEnhantment) || !EquipSeparatorWrapper.IsEquipValid(m_equipSeparatorType, p2: true))
		{
			return;
		}
		CharacterEquipInfo characterEquipInfo = m_selectedStaticActor._0024FMd(CharacterEquipType.CharacterEquipType_Cuirass);
		if (characterEquipInfo == null)
		{
			return;
		}
		CharacterEquipForgeUITask.StartTask(m_selectedStaticActor._0024IJC(), characterEquipInfo, m_currIntent, CharacterEquipForgeUITask.ForgePanelMode.Enchante, p5: false, CharacterDetailDataType.EquipSeparator, m_equipSeparatorType, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnStarSoulChangeBtnClick(UIControllerBase p1)
	{
		if (EquipSeparatorWrapper.IsEquipValid(m_equipSeparatorType, p2: true))
		{
			DestinyUISkillTask.StartUITask(m_currIntent, m_selectedStaticActor, m_equipSeparatorType, (bool flag) =>
			{
				Pause();
			});
		}
	}

	private void OnHeroItemBtnClick(StaticActor p1)
	{
		if (p1 != null)
		{
			m_heroListUI.SetSelectUI(p1._0024IJC());
			m_selectedStaticActor = GetRealStaticActor(p1._0024IJC());
			m_heroDetailUI.RefreshUI(m_selectedStaticActor, p2: true);
		}
	}

	private void OnSelectSKillUIClose()
	{
		m_selectSkillUI.SetActiveSafely(p2: false);
	}

	private void OnCharacterSkillSelect(int p1, int p2, bool p3, bool p4, string p5)
	{
		Debug.Log("OnCharacterSkillSelect");
		m_charShowInfo._0024gTb(GetRealStaticActor(m_selectedStaticActor._0024IJC()));
		m_selectSkillUI.UpdateCharacterView(m_charShowInfo, CharacterSelectChgType.EquipSeparator, null, m_equipSeparatorType);
		StartUpdatePipeLine();
	}

	private void OnFilterBtnClick(UIControllerBase p1)
	{
		CharFiltrateInfo filtrateInfo = new CharFiltrateInfo();
		filtrateInfo.Copy(m_heroFiltrateInfo);
		CharacterFiltrateUITask.StartUITask(null, filtrateInfo, m_filtrateTypeList, () =>
		{
			if (!m_staticActorsHeroList.Where((IStaticActor p2) => IsFilterHero(p2, filtrateInfo)).Any())
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CharacterFiltrateFailTip);
			}
			else
			{
				m_heroFiltrateInfo.Copy(filtrateInfo);
				OnFilterConfirm();
			}
		});
	}

	private void OnSortOrderBtnClick(UIControllerBase p1)
	{
		m_isAscend = !m_isAscend;
		m_mainCtrl.SetSortOrderUI(m_isAscend);
		OnReloadAllActorAndRefreshUI(p1: false);
	}

	private void OnSortBtnClick(UIControllerBase p1)
	{
		m_mainCtrl.ShowSortGroupPanel(m_characterSortType);
	}

	private void OnChuanGongBtnClick(UIControllerBase p1)
	{
		m_chuanGongUI.RefreshUI(m_equipSeparatorType);
		PlayUIProcess(m_chuanGongUI.ShowUI(p1: true));
	}

	private void OnChuanGongBGBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_chuanGongUI.ShowUI(p1: false));
	}

	private void OnChuanGongExplainBtnClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_EquipSeparatorShiTu);
	}

	private void OnHunLianClickCb(int p1, int p2)
	{
		if (EquipSeparatorWrapper.IsEquipValid(m_equipSeparatorType, p2: true))
		{
			GodDemonChangeJoinUITask.StartTask(m_selectedStaticActor, m_currIntent, new GodDemonChangeJoinIntentData(p2, m_equipSeparatorType), (bool flag) =>
			{
				Pause();
			});
		}
	}

	private void Clear()
	{
		m_selectedStaticActor = null;
	}

	private void OnReloadAllActorAndRefreshUI(bool p1 = true, int p2 = 0)
	{
		if (p1)
		{
			Singleton<EquipSeparatorDataManager>.Instance.ReloadAllActor();
		}
		UpdateFilterHeroList();
		UpdateHeroListBySortState();
		if (p2 != 0)
		{
			m_selectedStaticActor = m_filterHeroList.Find((IStaticActor staticActor) => staticActor._0024IJC() == p2) as StaticActor;
		}
		else
		{
			m_selectedStaticActor = m_filterHeroList.First() as StaticActor;
		}
		m_heroListUI.UpdateView(p1: true, m_filterHeroList, p2);
		OnHeroItemBtnClick(m_selectedStaticActor);
	}

	public StaticActor GetRealStaticActor(int p1, bool p2 = false)
	{
		return Singleton<EquipSeparatorDataManager>.Instance.GetActor(p1, p2);
	}

	private void CloseOtherUILayer()
	{
		if (_m_selectSkillUI != null)
		{
			_m_selectSkillUI.SetActiveSafely(p2: false);
		}
		if (_m_heroSyncUI != null)
		{
			_m_heroSyncUI.SetActiveSafely(p2: false);
		}
	}

	private void ReLoadSelectedActor()
	{
		if (m_selectedStaticActor == null)
		{
			Debug.LogError("m_selectedStaticActor==null");
		}
		else
		{
			m_selectedStaticActor = GetRealStaticActor(m_selectedStaticActor._0024IJC(), p2: true);
		}
	}

	private void UpdateFilterHeroList()
	{
		m_filterHeroList = m_staticActorsHeroList.Where((IStaticActor p1) => IsFilterHero(p1, m_heroFiltrateInfo)).ToList();
	}

	private bool IsFilterHero(IStaticActor p1, CharFiltrateInfo p2)
	{
		if (p1 == null)
		{
			return false;
		}
		if (m_equipData.OnlyShowCharIds != null && m_equipData.OnlyShowCharIds.Count > 0 && !m_equipData.OnlyShowCharIds.Contains(p1._0024IJC()))
		{
			return false;
		}
		return p2?.FiltrateChar(p1._0024IJC()) ?? true;
	}

	private void OnFilterConfirm()
	{
		m_mainCtrl.SetFilterBtnUI(m_heroFiltrateInfo.HasValue());
		UpdateFilterHeroList();
		UpdateHeroListBySortState();
		m_heroListUI.UpdateView(p1: true, m_filterHeroList);
		m_selectedStaticActor = m_filterHeroList.First() as StaticActor;
		OnHeroItemBtnClick(m_selectedStaticActor);
	}

	private void OnChangeCharacterSortType(CharacterSortType p1)
	{
		m_characterSortType = p1;
		UpdateFilterHeroList();
		UpdateHeroListBySortState();
		m_heroListUI.UpdateView(p1: true, m_filterHeroList);
		m_selectedStaticActor = m_filterHeroList.First() as StaticActor;
		OnHeroItemBtnClick(m_selectedStaticActor);
	}

	private void UpdateHeroListBySortState()
	{
		m_filterHeroList.Sort(HeroCompare);
	}

	private int HeroCompare(IStaticActor p1, IStaticActor p2)
	{
		return CompareHeroes(p1, p2, m_characterSortType, m_isAscend, m_equipData.OrderFirstCharIds);
	}

	public static int CompareHeroes(IStaticActor p1, IStaticActor p2, CharacterSortType p3 = CharacterSortType.Power, bool p4 = true, List<int> p5 = null)
	{
		bool flag = p5?.Contains(p1._0024IJC()) ?? false;
		bool flag2 = p5?.Contains(p2._0024IJC()) ?? false;
		if (flag != flag2)
		{
			if (!flag)
			{
				return 1;
			}
			return -1;
		}
		StaticActor actor = Singleton<EquipSeparatorDataManager>.Instance.GetActor(p1._0024IJC());
		StaticActor actor2 = Singleton<EquipSeparatorDataManager>.Instance.GetActor(p2._0024IJC());
		int num = Mathf.Clamp(p2._0024WgC() - p1._0024WgC(), -1, 1);
		int num2 = Mathf.Clamp(p2._0024xgC() - p1._0024xgC(), -1, 1);
		int num3 = (int)p2._0024aGC();
		if (CharacterUtil.IsURLCollectionChr(p2._0024IJC()))
		{
			num3++;
		}
		int num4 = (int)p1._0024aGC();
		if (CharacterUtil.IsURLCollectionChr(p1._0024IJC()))
		{
			num4++;
		}
		int num5 = Mathf.Clamp(num3 - num4, -1, 1);
		int num6 = 0;
		if (actor2 != null && actor != null)
		{
			num6 = Mathf.Clamp(actor2._0024AKC() - actor._0024AKC(), -1, 1);
		}
		int num7 = Mathf.Clamp(p2._0024IJC() - p1._0024IJC(), -1, 1);
		int num8 = Mathf.Clamp(p2._0024XgC() - p1._0024XgC(), -1, 1);
		int num9 = Mathf.Clamp(p2._0024ZgC() - p1._0024ZgC(), -1, 1);
		int num10 = Mathf.Clamp(((p1._0024qMD() != StaticActorSourceFromType.ESKongFu) ? 1 : 0) - ((p2._0024qMD() != StaticActorSourceFromType.ESKongFu) ? 1 : 0), -1, 1) << 20;
		num = ((p3 == CharacterSortType.Lv) ? (num << 19) : (num << 7));
		num2 = ((p3 == CharacterSortType.StarLv) ? (num2 << 19) : (num2 << 6));
		num5 = ((p3 == CharacterSortType.Rarity) ? (num5 << 19) : (num5 << 5));
		num8 = ((p3 == CharacterSortType.Property) ? (num8 << 19) : (num8 << 4));
		num9 = ((p3 == CharacterSortType.Professsion) ? (num9 << 19) : (num9 << 3));
		num6 = ((p3 == CharacterSortType.Power) ? (num6 << 19) : (num6 << 2));
		num7 <<= 1;
		return Mathf.Clamp(num10 + num + num2 + num5 + num8 + num9 + num6 + num7, -1, 1) * (p4 ? 1 : (-1));
	}

	private void InitSortFilterUI(CharacterSortType p1)
	{
		m_characterSortType = p1;
		m_isAscend = true;
		m_heroFiltrateInfo.ClearValue();
		m_mainCtrl.UpdateSortToggle(m_characterSortType);
		m_mainCtrl.SetSortOrderUI(m_isAscend);
		m_mainCtrl.SetFilterBtnUI(p1: false);
	}
}
