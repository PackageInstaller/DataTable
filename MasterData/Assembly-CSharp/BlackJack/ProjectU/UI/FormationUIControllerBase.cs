using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FormationUIControllerBase : UIControllerBase
{
	private bool m_draging;

	public int m_currentBattlePower;

	public bool m_isSupportYongBing;

	public bool m_isReinforceFormation;

	protected List<FormationStaticActor> m_staticActors = new List<FormationStaticActor>();

	protected List<FormationStaticActor> m_formationedActors = new List<FormationStaticActor>();

	private readonly List<FormationStaticActor> m_validFormationActorWraps = new List<FormationStaticActor>();

	private HeroItemController m_dragHeroItem;

	private FilterRarity m_filterRarity;

	private FilterCareer m_filterCareer;

	private FilterProperty m_filterProperty;

	private List<int> m_formationIgnoreIds = new List<int>();

	[AutoBind("./TopInfo/CombatPowerRoot/CombatPower", AutoBindAttribute.InitState.NotInit, true)]
	protected Text m_combatPower;

	[AutoBind("./TopInfo/FormationNumRoot/FormationNum", AutoBindAttribute.InitState.NotInit, true)]
	protected Text m_formationNum;

	[AutoBind("./BottomRoot/HeroGroup/HeroContent", AutoBindAttribute.InitState.NotInit, true)]
	protected LoopHorizontalScrollRect m_loopHorizontalScrollRect;

	[AutoBind("./BottomRoot/HeroGroup/HeroContent", AutoBindAttribute.InitState.NotInit, true)]
	protected EasyObjectPool m_objectPool;

	[AutoBind("./BottomRoot/HeroGroup/SortButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_sortButton;

	[AutoBind("./DragingRoot", AutoBindAttribute.InitState.NotInit, true)]
	protected GameObject m_dragingRoot;

	[AutoBind("./Prefab/HeroItemPrefab", AutoBindAttribute.InitState.NotInit, true)]
	protected GameObject m_heroItemPrefab;

	[AutoBind("./Margin", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_marginTransform;

	[AutoBind("./Components", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_componentTransform;

	[AutoBind("./FacilityRoot", AutoBindAttribute.InitState.NotInit, true)]
	protected GameObject m_facilityRoot;

	public BattleAssistUIController AssistUICtrl { get; private set; }

	public BattleAssistDetailInfoUIController AssistDetailUICtrl { get; private set; }

	public HeroFilterUIController HeroFilterUICtrl { get; private set; }

	public BuddhaAffixInBattleUIController m_affixInBattleUIController { get; private set; }

	public FacilityUIController FacilityUIController { get; private set; }

	public event Action<int, string> EventOnClick;

	public event Action<int, string> EventOnDragBeginInFormation;

	public event Action<Vector2> EventOnDragEndInFormation;

	public event Action<Vector2> EventOnDragingInFormation;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(GetAssetInContainer<GameObject>("FilterPanel"), m_componentTransform);
		HeroFilterUICtrl = GameObjectUtility.AddControllerToGameObject<HeroFilterUIController>(gameObject);
		if (HeroFilterUICtrl != null)
		{
			HeroFilterUICtrl.EventOnFilterPanelClose += EventOnFilterChange;
		}
		GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(GetAssetInContainer<GameObject>("BattleAssistUIPrefab"), m_marginTransform);
		AssistUICtrl = GameObjectUtility.AddControllerToGameObject<BattleAssistUIController>(gameObject2);
		GameObject gameObject3 = GameObjectInstanteUtil.Instantiate(GetAssetInContainer<GameObject>("BattleAssistDetailUIPrefab"), m_componentTransform);
		AssistDetailUICtrl = GameObjectUtility.AddControllerToGameObject<BattleAssistDetailInfoUIController>(gameObject3);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_heroItemPrefab);
		if (m_objectPool != null)
		{
			m_objectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
			m_objectPool.CreatePools();
		}
		FacilityUIController = GameObjectUtility.AddControllerToGameObject<FacilityUIController>(m_facilityRoot);
		if (m_dragHeroItem == null && m_dragingRoot != null)
		{
			GameObject gameObject4 = GameObjectInstanteUtil.Instantiate(m_heroItemPrefab, m_dragingRoot.transform);
			m_dragHeroItem = GameObjectUtility.AddControllerToGameObject<HeroItemController>(gameObject4);
			m_dragHeroItem.DisableUpdate();
			m_dragHeroItem.gameObject.SetActive(value: false);
		}
	}

	public override void Clear()
	{
		base.Clear();
		if (m_dragHeroItem != null)
		{
			m_dragHeroItem.Clear();
			m_dragHeroItem = null;
		}
		m_staticActors.Clear();
		m_formationIgnoreIds.Clear();
		m_filterRarity = FilterRarity.All;
		m_filterCareer = FilterCareer.All;
		m_filterProperty = FilterProperty.All;
		if (HeroFilterUICtrl != null)
		{
			HeroFilterUICtrl.EventOnFilterPanelClose -= EventOnFilterChange;
		}
		if (AssistUICtrl != null)
		{
			AssistUICtrl.Clear();
		}
		if (AssistDetailUICtrl != null)
		{
			AssistDetailUICtrl.Clear();
		}
		if (m_validFormationActorWraps != null && m_validFormationActorWraps.Count > 0)
		{
			Singleton<ClassPoolManager>.Instance.ReleaseCollection(m_validFormationActorWraps, _1: true);
			m_validFormationActorWraps.Clear();
		}
		if (FacilityUIController != null)
		{
			FacilityUIController.Clear();
		}
	}

	public void UpdateContentInfo(List<FormationStaticActor> _1, List<FormationStaticActor> _1, bool _1 = false)
	{
		m_staticActors = _1;
		m_formationedActors = _1;
		IEnumerable<int> formationIgnoreCharIds = GameStaticVar.playerContext.GetFormationIgnoreCharIds();
		m_formationIgnoreIds.Clear();
		if (formationIgnoreCharIds != null)
		{
			m_formationIgnoreIds.AddRange(formationIgnoreCharIds);
		}
		UpdateFormationCharList(_1);
	}

	public void UpdateFormationActorCount(int _1, int _1)
	{
		m_formationNum.SetTextSafely($"{_1}/{_1}");
	}

	public void UpdateFormationActorTotalPower(int _1, bool _1 = false)
	{
		if (_1)
		{
			if (m_currentBattlePower > _1)
			{
				Debug.LogError("[Warning] 战力下降" + (m_currentBattlePower - _1));
			}
			else if (_1 > m_currentBattlePower)
			{
				Debug.LogError("[Warning] 战力上升" + (_1 - m_currentBattlePower));
			}
			else
			{
				Debug.LogError("[Warning] 战力保持不变");
			}
		}
		m_currentBattlePower = _1;
		m_combatPower.SetTextSafely(m_currentBattlePower.ToString());
	}

	public virtual void UpdateFormationWinCondition(string _1)
	{
	}

	public GameObject GetHeroItemObject(int _1)
	{
		foreach (GameObject item in m_loopHorizontalScrollRect.GetActiveGameObjectListInContext())
		{
			HeroItemController component = item.GetComponent<HeroItemController>();
			if (component != null && component.CharacterId == _1)
			{
				return item;
			}
		}
		return null;
	}

	public void FilterButtonClick()
	{
		HeroFilterUICtrl.UpdatePanelInfo(m_filterRarity, m_filterCareer, m_filterProperty);
	}

	public void SetDragImagePos(Vector2 _1)
	{
		m_dragHeroItem.SetRectPosition(_1);
	}

	public void ReleaseDragImage()
	{
		if (!(m_dragHeroItem == null))
		{
			m_dragHeroItem.gameObject.SetActive(value: false);
		}
	}

	public void UpdateDragImageInfo(StaticActor _1, string _1, int _1 = 0, int _1 = 0)
	{
		ActorSign actorSign = ActorSign.ActorSign_None;
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null)
		{
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = Singleton<BattleManager>.Instance.mainBattle._0024eYC();
			if (configDataBattleSceneInfo != null)
			{
				actorSign = JiuRuFetterFormationUIController.GetActorSign(configDataBattleSceneInfo.CondBufList);
			}
		}
		m_dragHeroItem.Initialize(_1, _1: false, _1._0024gbC() == actorSign, _1, _1, _1);
		m_dragHeroItem.SetActiveSafely(_1: true);
	}

	public virtual void EnableOrDisableButton(bool _1)
	{
		m_sortButton.interactable = _1;
	}

	public void SetDragFlagState(bool _1)
	{
		m_draging = _1;
	}

	public void HideAffixInfoUI()
	{
		if (m_affixInBattleUIController != null)
		{
			m_affixInBattleUIController.ShowUI(false, false);
		}
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		HeroItemController heroItemController = GameObjectUtility.AddControllerToGameObject<HeroItemController>(_1);
		heroItemController.GetFormationListFunc = () => m_formationedActors;
		heroItemController.RegisterItemNeedFillEvent(OnHeroItemNeedFill);
		heroItemController.InitDragEvent(OnHeroItemDragBegin, OnHeroItemDraging, OnHeroItemDragEnd, OnHeroItemClick);
	}

	private void OnHeroItemNeedFill(UIControllerBase _1)
	{
		HeroItemController heroItemController = _1 as HeroItemController;
		if (!(heroItemController == null))
		{
			HeroItemController.FormationType formationType = (m_isReinforceFormation ? HeroItemController.FormationType.Reinforce : HeroItemController.FormationType.Normal);
			int itemIndex = heroItemController.ScrollItemCtrl.ItemIndex;
			if (itemIndex < m_validFormationActorWraps.Count)
			{
				heroItemController.Initialize(m_validFormationActorWraps.get_Item(itemIndex), formationType);
			}
		}
	}

	protected virtual bool CheckIsLockedFormationCharId(int _1)
	{
		if (m_formationIgnoreIds != null)
		{
			return m_formationIgnoreIds.Contains(_1);
		}
		return false;
	}

	protected void UpdateFormationCharList(bool _1)
	{
		m_validFormationActorWraps.Clear();
		ActorSign actorSign = ActorSign.ActorSign_None;
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null)
		{
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = Singleton<BattleManager>.Instance.mainBattle._0024eYC();
			if (configDataBattleSceneInfo != null)
			{
				actorSign = JiuRuFetterFormationUIController.GetActorSign(configDataBattleSceneInfo.CondBufList);
			}
		}
		foreach (FormationStaticActor staticActor in m_staticActors)
		{
			if (CheckCharacterValid(staticActor))
			{
				bool flag = false;
				bool flag3;
				if (m_isReinforceFormation)
				{
					bool flag2 = staticActor.m_staticActor._0024ICC().Any();
					flag3 = !flag2;
					flag = flag2;
				}
				else
				{
					flag3 = CheckIsLockedFormationCharId(staticActor.CharacterId);
				}
				staticActor.SetState(FormationStaticActor.State.LearnedReinforceState, flag);
				staticActor.SetState(FormationStaticActor.State.LockState, flag3);
				bool flag4 = actorSign == staticActor.ActorSign;
				staticActor.SetState(FormationStaticActor.State.FetterBuffActiveState, flag4);
				m_validFormationActorWraps.Add(staticActor);
			}
		}
		UpdateBattleExtraFormationInfo(m_validFormationActorWraps);
		m_loopHorizontalScrollRect.totalCount = m_validFormationActorWraps.Count;
		m_loopHorizontalScrollRect.RefillCells((!_1) ? m_loopHorizontalScrollRect.StartItemIndex : 0, _1);
	}

	protected virtual bool CheckCharacterValid(FormationStaticActor _1)
	{
		int characterId = _1.CharacterId;
		if (!m_isReinforceFormation && m_formationedActors.Exists((FormationStaticActor formationStaticActor) => formationStaticActor.IsSameActor(_1)))
		{
			return false;
		}
		if (m_isReinforceFormation && ReinforceHelper._0024Ivb(_1.CharacterId))
		{
			return false;
		}
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_CharacterLock, characterId, false))
		{
			return false;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(characterId);
		if (configDataCharacterInfo == null)
		{
			return false;
		}
		if (!PropertyCheck(configDataCharacterInfo.ActorSign) || !CheckCareer(configDataCharacterInfo.Career) || !CheckRarity(_1.m_staticActor._0024IbC(), _1.CharacterId))
		{
			return false;
		}
		if (m_isSupportYongBing)
		{
			bool flag = SourceIsFromYongBing(_1.m_staticActor._0024PGD());
			if (m_isReinforceFormation & flag)
			{
				return false;
			}
			int yongBingSelectState = GetYongBingSelectState();
			if ((yongBingSelectState == 1) & flag)
			{
				return false;
			}
			if (yongBingSelectState != 1 && !flag)
			{
				return false;
			}
		}
		return true;
	}

	private bool SourceIsFromYongBing(StaticActorSourceFromType _1)
	{
		if (_1 != StaticActorSourceFromType.Mercenary)
		{
			return _1 == StaticActorSourceFromType.PeakArenaPublicBox;
		}
		return true;
	}

	private void UpdateBattleExtraFormationInfo(List<FormationStaticActor> _1)
	{
		if (BattleStaticVar.battleType == BattleType.BattleType_MoziBoss)
		{
			int num = GameStaticVar.gamePlayer._0024Gfd(0);
			ConfigDataMoziBossInfo configDataMoziBossInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(num);
			if (configDataMoziBossInfo == null)
			{
				return;
			}
			List<int> recommendHeroIDList = MoziRoadUtils.GetRecommendHeroIDList(configDataMoziBossInfo.ContentId);
			{
				foreach (FormationStaticActor item in _1)
				{
					bool flag = recommendHeroIDList.Contains(item.CharacterId);
					item.SetState(FormationStaticActor.State.IsUpState, flag);
				}
				return;
			}
		}
		if (BattleStaticVar.battleType == BattleType.BattleType_AbyssReappear)
		{
			UpdateAbyssReappearFormationInfo(_1);
		}
		else
		{
			if (!ReinforceHelper._0024gvb())
			{
				return;
			}
			foreach (FormationStaticActor item2 in _1)
			{
				item2.SetState(FormationStaticActor.State.FormationState, _1: false);
				item2.SetState(FormationStaticActor.State.ReinforceState, _1: false);
				if (m_isReinforceFormation)
				{
					if (BattleActorInfoManager.Instance.GetActor(BattleStaticVar.hostTeamControllerId, item2.CharacterId, CharInstanceSourceFrom.SourceFrom_None) != null)
					{
						item2.SetState(FormationStaticActor.State.FormationState, _1: true);
					}
				}
				else if (ReinforceHelper._0024Ivb(item2.CharacterId))
				{
					item2.SetState(FormationStaticActor.State.ReinforceState, _1: true);
				}
			}
		}
	}

	private void UpdateAbyssReappearFormationInfo(List<FormationStaticActor> _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024cTD(OperationalActivityType.OperationalActivityType_AbyssReappear).FirstOrDefault();
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024LCe())
		{
			Debug.LogError("没有开启的妄执之渊活动");
			return;
		}
		ConfigDataAbyssReappearContent value = null;
		if (!ConfigDataAbyssReappearContent.ActivityId2ContentDict.TryGetValue(iLBOperationalActivityBase._0024dCe(), out value))
		{
			Debug.LogError("找不到妄执之渊活动配置");
			return;
		}
		foreach (FormationStaticActor item in _1)
		{
			item.SetState(FormationStaticActor.State.IsUpState, _1: false);
			foreach (int upCharacterInfoId in value.UpCharacterInfoIdList)
			{
				ConfigDataAbyssReappearUpCharacterInfo configDataAbyssReappearUpCharacterInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearUpCharacterInfo(upCharacterInfoId);
				if (configDataAbyssReappearUpCharacterInfo != null && configDataAbyssReappearUpCharacterInfo.CharId == item.CharacterId)
				{
					item.SetState(FormationStaticActor.State.IsUpState, _1: true);
					break;
				}
			}
		}
	}

	protected void OnHeroItemDragBegin(int _1, string _1)
	{
		if (m_draging)
		{
			return;
		}
		m_draging = true;
		FormationStaticActor formationStaticActor = m_staticActors.Find((FormationStaticActor formationStaticActor2) => formationStaticActor2.CharacterId == _1);
		if (formationStaticActor != null)
		{
			UpdateDragImageInfo(formationStaticActor.m_staticActor, _1);
			if (EventOnDragBeginInFormation != null)
			{
				EventOnDragBeginInFormation(_1, _1);
			}
		}
	}

	protected void OnHeroItemDraging(Vector2 _1)
	{
		if (EventOnDragingInFormation != null)
		{
			EventOnDragingInFormation(_1);
		}
	}

	protected void OnHeroItemDragEnd(Vector2 _1)
	{
		if (m_draging)
		{
			ReleaseDragImage();
			if (EventOnDragEndInFormation != null)
			{
				EventOnDragEndInFormation(_1);
			}
			m_draging = false;
		}
	}

	protected void OnHeroItemClick(int _1, string _1)
	{
		if (!m_draging)
		{
			ReleaseDragImage();
			if (EventOnClick != null)
			{
				EventOnClick(_1, _1);
			}
		}
	}

	private void EventOnFilterChange(FilterRarity _1, FilterCareer _1, FilterProperty _1)
	{
		m_filterRarity = _1;
		m_filterCareer = _1;
		m_filterProperty = _1;
		UpdateFormationCharList(_1: true);
	}

	protected bool PropertyCheck(ActorSign _1)
	{
		return m_filterProperty switch
		{
			FilterProperty.All => true, 
			FilterProperty.Electricty => _1 == ActorSign.ActorSign_Electricity, 
			FilterProperty.Fire => _1 == ActorSign.ActorSign_Fire, 
			FilterProperty.Ice => _1 == ActorSign.ActorSign_Ice, 
			FilterProperty.Light => _1 == ActorSign.ActorSign_Light, 
			FilterProperty.Shadow => _1 == ActorSign.ActorSign_Shadow, 
			FilterProperty.Dust => _1 == ActorSign.ActorSign_Dusk, 
			FilterProperty.None => _1 == ActorSign.ActorSign_None, 
			FilterProperty.God => _1 == ActorSign.ActorSign_God, 
			FilterProperty.Demon => _1 == ActorSign.ActorSign_Demon, 
			_ => true, 
		};
	}

	protected bool CheckRarity(Rarity _1, int _1)
	{
		switch (m_filterRarity)
		{
		case FilterRarity.All:
			return true;
		case FilterRarity.ULP:
			if (_1 == Rarity.Rarity_SSR)
			{
				return CharacterUtil.IsURLCollectionChr(_1);
			}
			return false;
		case FilterRarity.SSR:
			if (_1 == Rarity.Rarity_SSR)
			{
				return !CharacterUtil.IsURLCollectionChr(_1);
			}
			return false;
		case FilterRarity.SR:
			return _1 == Rarity.Rarity_SR;
		case FilterRarity.R:
			return _1 == Rarity.Rarity_R;
		case FilterRarity.N:
			return _1 == Rarity.Rarity_N;
		default:
			return true;
		}
	}

	protected bool CheckCareer(CareerType _1)
	{
		return m_filterCareer switch
		{
			FilterCareer.All => true, 
			FilterCareer.ShenYin => _1 == CareerType.CareerType_Assassin, 
			FilterCareer.TieWei => _1 == CareerType.CareerType_Guard, 
			FilterCareer.XiaKe => _1 == CareerType.CareerType_Swordsman, 
			FilterCareer.YiShi => _1 == CareerType.CareerType_Physician, 
			FilterCareer.YuShi => _1 == CareerType.CareerType_Rogue, 
			FilterCareer.ZhouShi => _1 == CareerType.CareerType_Warlock, 
			FilterCareer.DouJiang => _1 == CareerType.CareerType_Melee, 
			FilterCareer.Rider => _1 == CareerType.CareerType_Rider, 
			_ => true, 
		};
	}

	public void InitAffixUI(Action _1 = null)
	{
		if (!BuddhaAffixInBattleUIController.IsNeedShowUI())
		{
			return;
		}
		if (m_affixInBattleUIController != null)
		{
			m_affixInBattleUIController.InitByCurrentBattle();
			m_affixInBattleUIController.ShowUI(false, true);
			return;
		}
		GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SealUIPrefab.prefab");
		if (gameObject == null)
		{
			return;
		}
		GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, m_marginTransform);
		m_affixInBattleUIController = GameObjectUtility.AddControllerToGameObject<BuddhaAffixInBattleUIController>(gameObject2);
		m_affixInBattleUIController.InitByCurrentBattle();
		m_affixInBattleUIController.m_sealButton.OnClick.AddListener(() =>
		{
			if (_1 != null)
			{
				_1();
			}
		});
		m_affixInBattleUIController.ShowUI(false, true);
	}

	public int GetYongBingSelectState()
	{
		if (!m_isSupportYongBing)
		{
			return 0;
		}
		return PlayerPrefs.GetInt(GameStaticVar.gamePlayer._0024PeD() + "battleFormationYongBing", 1);
	}
}
