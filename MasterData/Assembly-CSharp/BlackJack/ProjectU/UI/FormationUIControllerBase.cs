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
		GameObject p = GameObjectInstanteUtil.Instantiate(GetAssetInContainer<GameObject>("FilterPanel"), m_componentTransform);
		HeroFilterUICtrl = GameObjectUtility.AddControllerToGameObject<HeroFilterUIController>(p);
		if (HeroFilterUICtrl != null)
		{
			HeroFilterUICtrl.EventOnFilterPanelClose += EventOnFilterChange;
		}
		GameObject p2 = GameObjectInstanteUtil.Instantiate(GetAssetInContainer<GameObject>("BattleAssistUIPrefab"), m_marginTransform);
		AssistUICtrl = GameObjectUtility.AddControllerToGameObject<BattleAssistUIController>(p2);
		GameObject p3 = GameObjectInstanteUtil.Instantiate(GetAssetInContainer<GameObject>("BattleAssistDetailUIPrefab"), m_componentTransform);
		AssistDetailUICtrl = GameObjectUtility.AddControllerToGameObject<BattleAssistDetailInfoUIController>(p3);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_heroItemPrefab);
		if (m_objectPool != null)
		{
			m_objectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
			m_objectPool.CreatePools();
		}
		FacilityUIController = GameObjectUtility.AddControllerToGameObject<FacilityUIController>(m_facilityRoot);
		if (m_dragHeroItem == null && m_dragingRoot != null)
		{
			GameObject p4 = GameObjectInstanteUtil.Instantiate(m_heroItemPrefab, m_dragingRoot.transform);
			m_dragHeroItem = GameObjectUtility.AddControllerToGameObject<HeroItemController>(p4);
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
			Singleton<ClassPoolManager>.Instance.ReleaseCollection(m_validFormationActorWraps, p2: true);
			m_validFormationActorWraps.Clear();
		}
		if (FacilityUIController != null)
		{
			FacilityUIController.Clear();
		}
	}

	public void UpdateContentInfo(List<FormationStaticActor> p1, List<FormationStaticActor> p2, bool p3 = false)
	{
		m_staticActors = p1;
		m_formationedActors = p2;
		IEnumerable<int> formationIgnoreCharIds = GameStaticVar.playerContext.GetFormationIgnoreCharIds();
		m_formationIgnoreIds.Clear();
		if (formationIgnoreCharIds != null)
		{
			m_formationIgnoreIds.AddRange(formationIgnoreCharIds);
		}
		UpdateFormationCharList(p3);
	}

	public void UpdateFormationActorCount(int p1, int p2)
	{
		m_formationNum.SetTextSafely($"{p1}/{p2}");
	}

	public void UpdateFormationActorTotalPower(int p1, bool p2 = false)
	{
		if (p2)
		{
			if (m_currentBattlePower > p1)
			{
				Debug.LogError("[Warning] 战力下降" + (m_currentBattlePower - p1));
			}
			else if (p1 > m_currentBattlePower)
			{
				Debug.LogError("[Warning] 战力上升" + (p1 - m_currentBattlePower));
			}
			else
			{
				Debug.LogError("[Warning] 战力保持不变");
			}
		}
		m_currentBattlePower = p1;
		m_combatPower.SetTextSafely(m_currentBattlePower.ToString());
	}

	public virtual void UpdateFormationWinCondition(string p1)
	{
	}

	public GameObject GetHeroItemObject(int p1)
	{
		foreach (GameObject item in m_loopHorizontalScrollRect.GetActiveGameObjectListInContext())
		{
			HeroItemController component = item.GetComponent<HeroItemController>();
			if (component != null && component.CharacterId == p1)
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

	public void SetDragImagePos(Vector2 p1)
	{
		m_dragHeroItem.SetRectPosition(p1);
	}

	public void ReleaseDragImage()
	{
		if (!(m_dragHeroItem == null))
		{
			m_dragHeroItem.gameObject.SetActive(value: false);
		}
	}

	public void UpdateDragImageInfo(StaticActor p1, string p2, int p3 = 0, int p4 = 0)
	{
		ActorSign actorSign = ActorSign.ActorSign_None;
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null)
		{
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = Singleton<BattleManager>.Instance.mainBattle._0024ied();
			if (configDataBattleSceneInfo != null)
			{
				actorSign = JiuRuFetterFormationUIController.GetActorSign(configDataBattleSceneInfo.CondBufList);
			}
		}
		m_dragHeroItem.Initialize(p1, p2: false, p1._0024XgC() == actorSign, p2, p3, p4);
		m_dragHeroItem.SetActiveSafely(p2: true);
	}

	public virtual void EnableOrDisableButton(bool p1)
	{
		m_sortButton.interactable = p1;
	}

	public void SetDragFlagState(bool p1)
	{
		m_draging = p1;
	}

	public void HideAffixInfoUI()
	{
		if (m_affixInBattleUIController != null)
		{
			m_affixInBattleUIController.ShowUI(p1: false, p2: false);
		}
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		HeroItemController heroItemController = GameObjectUtility.AddControllerToGameObject<HeroItemController>(p2);
		heroItemController.GetFormationListFunc = () => m_formationedActors;
		heroItemController.RegisterItemNeedFillEvent(OnHeroItemNeedFill);
		heroItemController.InitDragEvent(OnHeroItemDragBegin, OnHeroItemDraging, OnHeroItemDragEnd, OnHeroItemClick);
	}

	private void OnHeroItemNeedFill(UIControllerBase p1)
	{
		HeroItemController heroItemController = p1 as HeroItemController;
		if (!(heroItemController == null))
		{
			HeroItemController.FormationType p2 = (m_isReinforceFormation ? HeroItemController.FormationType.Reinforce : HeroItemController.FormationType.Normal);
			int itemIndex = heroItemController.ScrollItemCtrl.ItemIndex;
			if (itemIndex < m_validFormationActorWraps.Count)
			{
				heroItemController.Initialize(m_validFormationActorWraps.get_Item(itemIndex), p2);
			}
		}
	}

	protected virtual bool CheckIsLockedFormationCharId(int p1)
	{
		if (m_formationIgnoreIds != null)
		{
			return m_formationIgnoreIds.Contains(p1);
		}
		return false;
	}

	protected void UpdateFormationCharList(bool p1)
	{
		m_validFormationActorWraps.Clear();
		ActorSign actorSign = ActorSign.ActorSign_None;
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null)
		{
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = Singleton<BattleManager>.Instance.mainBattle._0024ied();
			if (configDataBattleSceneInfo != null)
			{
				actorSign = JiuRuFetterFormationUIController.GetActorSign(configDataBattleSceneInfo.CondBufList);
			}
		}
		foreach (FormationStaticActor staticActor in m_staticActors)
		{
			if (CheckCharacterValid(staticActor))
			{
				bool p2 = false;
				bool p3;
				if (m_isReinforceFormation)
				{
					bool flag = staticActor.m_staticActor._0024aiC().Any();
					p3 = !flag;
					p2 = flag;
				}
				else
				{
					p3 = CheckIsLockedFormationCharId(staticActor.CharacterId);
				}
				staticActor.SetState(FormationStaticActor.State.LearnedReinforceState, p2);
				staticActor.SetState(FormationStaticActor.State.LockState, p3);
				bool p4 = actorSign == staticActor.ActorSign;
				staticActor.SetState(FormationStaticActor.State.FetterBuffActiveState, p4);
				m_validFormationActorWraps.Add(staticActor);
			}
		}
		UpdateBattleExtraFormationInfo(m_validFormationActorWraps);
		m_loopHorizontalScrollRect.totalCount = m_validFormationActorWraps.Count;
		m_loopHorizontalScrollRect.RefillCells((!p1) ? m_loopHorizontalScrollRect.StartItemIndex : 0, p1);
	}

	protected virtual bool CheckCharacterValid(FormationStaticActor p1)
	{
		int characterId = p1.CharacterId;
		if (!m_isReinforceFormation && m_formationedActors.Exists((FormationStaticActor formationStaticActor) => formationStaticActor.IsSameActor(p1)))
		{
			return false;
		}
		if (m_isReinforceFormation && ReinforceHelper._0024UVb(p1.CharacterId))
		{
			return false;
		}
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_CharacterLock, characterId, p3: false))
		{
			return false;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(characterId);
		if (configDataCharacterInfo == null)
		{
			return false;
		}
		if (!PropertyCheck(configDataCharacterInfo.ActorSign) || !CheckCareer(configDataCharacterInfo.Career) || !CheckRarity(p1.m_staticActor._0024aGC(), p1.CharacterId))
		{
			return false;
		}
		if (m_isSupportYongBing)
		{
			bool flag = SourceIsFromYongBing(p1.m_staticActor._0024qMD());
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

	private bool SourceIsFromYongBing(StaticActorSourceFromType p1)
	{
		if (p1 != StaticActorSourceFromType.Mercenary)
		{
			return p1 == StaticActorSourceFromType.PeakArenaPublicBox;
		}
		return true;
	}

	private void UpdateBattleExtraFormationInfo(List<FormationStaticActor> p1)
	{
		if (BattleStaticVar.battleType == BattleType.BattleType_MoziBoss)
		{
			int p2 = GameStaticVar.gamePlayer._0024KKd(0);
			ConfigDataMoziBossInfo configDataMoziBossInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(p2);
			if (configDataMoziBossInfo == null)
			{
				return;
			}
			List<int> recommendHeroIDList = MoziRoadUtils.GetRecommendHeroIDList(configDataMoziBossInfo.ContentId);
			{
				foreach (FormationStaticActor item in p1)
				{
					bool p3 = recommendHeroIDList.Contains(item.CharacterId);
					item.SetState(FormationStaticActor.State.IsUpState, p3);
				}
				return;
			}
		}
		if (BattleStaticVar.battleType == BattleType.BattleType_AbyssReappear)
		{
			UpdateAbyssReappearFormationInfo(p1);
		}
		else
		{
			if (!ReinforceHelper._0024sVb())
			{
				return;
			}
			foreach (FormationStaticActor item2 in p1)
			{
				item2.SetState(FormationStaticActor.State.FormationState, p2: false);
				item2.SetState(FormationStaticActor.State.ReinforceState, p2: false);
				if (m_isReinforceFormation)
				{
					if (BattleActorInfoManager.Instance.GetActor(BattleStaticVar.hostTeamControllerId, item2.CharacterId, CharInstanceSourceFrom.SourceFrom_None) != null)
					{
						item2.SetState(FormationStaticActor.State.FormationState, p2: true);
					}
				}
				else if (ReinforceHelper._0024UVb(item2.CharacterId))
				{
					item2.SetState(FormationStaticActor.State.ReinforceState, p2: true);
				}
			}
		}
	}

	private void UpdateAbyssReappearFormationInfo(List<FormationStaticActor> p1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VZD(OperationalActivityType.OperationalActivityType_AbyssReappear).FirstOrDefault();
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024Mke())
		{
			Debug.LogError("没有开启的妄执之渊活动");
			return;
		}
		ConfigDataAbyssReappearContent value = null;
		if (!ConfigDataAbyssReappearContent.ActivityId2ContentDict.TryGetValue(iLBOperationalActivityBase._0024eke(), out value))
		{
			Debug.LogError("找不到妄执之渊活动配置");
			return;
		}
		foreach (FormationStaticActor item in p1)
		{
			item.SetState(FormationStaticActor.State.IsUpState, p2: false);
			foreach (int upCharacterInfoId in value.UpCharacterInfoIdList)
			{
				ConfigDataAbyssReappearUpCharacterInfo configDataAbyssReappearUpCharacterInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearUpCharacterInfo(upCharacterInfoId);
				if (configDataAbyssReappearUpCharacterInfo != null && configDataAbyssReappearUpCharacterInfo.CharId == item.CharacterId)
				{
					item.SetState(FormationStaticActor.State.IsUpState, p2: true);
					break;
				}
			}
		}
	}

	protected void OnHeroItemDragBegin(int p1, string p2)
	{
		if (m_draging)
		{
			return;
		}
		m_draging = true;
		FormationStaticActor formationStaticActor = m_staticActors.Find((FormationStaticActor formationStaticActor2) => formationStaticActor2.CharacterId == p1);
		if (formationStaticActor != null)
		{
			UpdateDragImageInfo(formationStaticActor.m_staticActor, p2);
			if (EventOnDragBeginInFormation != null)
			{
				EventOnDragBeginInFormation(p1, p2);
			}
		}
	}

	protected void OnHeroItemDraging(Vector2 p1)
	{
		if (EventOnDragingInFormation != null)
		{
			EventOnDragingInFormation(p1);
		}
	}

	protected void OnHeroItemDragEnd(Vector2 p1)
	{
		if (m_draging)
		{
			ReleaseDragImage();
			if (EventOnDragEndInFormation != null)
			{
				EventOnDragEndInFormation(p1);
			}
			m_draging = false;
		}
	}

	protected void OnHeroItemClick(int p1, string p2)
	{
		if (!m_draging)
		{
			ReleaseDragImage();
			if (EventOnClick != null)
			{
				EventOnClick(p1, p2);
			}
		}
	}

	private void EventOnFilterChange(FilterRarity p1, FilterCareer p2, FilterProperty p3)
	{
		m_filterRarity = p1;
		m_filterCareer = p2;
		m_filterProperty = p3;
		UpdateFormationCharList(p1: true);
	}

	protected bool PropertyCheck(ActorSign p1)
	{
		return m_filterProperty switch
		{
			FilterProperty.All => true, 
			FilterProperty.Electricty => p1 == ActorSign.ActorSign_Electricity, 
			FilterProperty.Fire => p1 == ActorSign.ActorSign_Fire, 
			FilterProperty.Ice => p1 == ActorSign.ActorSign_Ice, 
			FilterProperty.Light => p1 == ActorSign.ActorSign_Light, 
			FilterProperty.Shadow => p1 == ActorSign.ActorSign_Shadow, 
			FilterProperty.Dust => p1 == ActorSign.ActorSign_Dusk, 
			FilterProperty.None => p1 == ActorSign.ActorSign_None, 
			FilterProperty.God => p1 == ActorSign.ActorSign_God, 
			FilterProperty.Demon => p1 == ActorSign.ActorSign_Demon, 
			_ => true, 
		};
	}

	protected bool CheckRarity(Rarity p1, int p2)
	{
		switch (m_filterRarity)
		{
		case FilterRarity.All:
			return true;
		case FilterRarity.ULP:
			if (p1 == Rarity.Rarity_SSR)
			{
				return CharacterUtil.IsURLCollectionChr(p2);
			}
			return false;
		case FilterRarity.SSR:
			if (p1 == Rarity.Rarity_SSR)
			{
				return !CharacterUtil.IsURLCollectionChr(p2);
			}
			return false;
		case FilterRarity.SR:
			return p1 == Rarity.Rarity_SR;
		case FilterRarity.R:
			return p1 == Rarity.Rarity_R;
		case FilterRarity.N:
			return p1 == Rarity.Rarity_N;
		default:
			return true;
		}
	}

	protected bool CheckCareer(CareerType p1)
	{
		return m_filterCareer switch
		{
			FilterCareer.All => true, 
			FilterCareer.ShenYin => p1 == CareerType.CareerType_Assassin, 
			FilterCareer.TieWei => p1 == CareerType.CareerType_Guard, 
			FilterCareer.XiaKe => p1 == CareerType.CareerType_Swordsman, 
			FilterCareer.YiShi => p1 == CareerType.CareerType_Physician, 
			FilterCareer.YuShi => p1 == CareerType.CareerType_Rogue, 
			FilterCareer.ZhouShi => p1 == CareerType.CareerType_Warlock, 
			FilterCareer.DouJiang => p1 == CareerType.CareerType_Melee, 
			FilterCareer.Rider => p1 == CareerType.CareerType_Rider, 
			_ => true, 
		};
	}

	public void InitAffixUI(Action p1 = null)
	{
		if (!BuddhaAffixInBattleUIController.IsNeedShowUI())
		{
			return;
		}
		if (m_affixInBattleUIController != null)
		{
			m_affixInBattleUIController.InitByCurrentBattle();
			m_affixInBattleUIController.ShowUI(p1: false, p2: true);
			return;
		}
		GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SealUIPrefab.prefab");
		if (gameObject == null)
		{
			return;
		}
		GameObject p2 = UnityEngine.Object.Instantiate(gameObject, m_marginTransform);
		m_affixInBattleUIController = GameObjectUtility.AddControllerToGameObject<BuddhaAffixInBattleUIController>(p2);
		m_affixInBattleUIController.InitByCurrentBattle();
		m_affixInBattleUIController.m_sealButton.OnClick.AddListener(() =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
		m_affixInBattleUIController.ShowUI(p1: false, p2: true);
	}

	public int GetYongBingSelectState()
	{
		if (!m_isSupportYongBing)
		{
			return 0;
		}
		return PlayerPrefs.GetInt(GameStaticVar.gamePlayer._0024qkD() + "battleFormationYongBing", 1);
	}
}
