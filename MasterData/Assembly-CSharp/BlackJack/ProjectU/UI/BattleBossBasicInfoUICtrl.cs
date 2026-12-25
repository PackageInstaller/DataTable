using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleBossBasicInfoUICtrl : UIControllerBase
{
	private int m_actorId;

	private readonly List<Buf> m_buffs = new List<Buf>();

	private readonly List<BattleBuffItemUIController> m_bufItems = new List<BattleBuffItemUIController>();

	private BattleExtraHpBarManager m_hpBarMgr;

	[AutoBind("./BloodBar", AutoBindAttribute.InitState.NotInit, false)]
	private Slider m_bloodBar;

	[AutoBind("./BloodBar/BloodText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_bloodText;

	[AutoBind("./BloodBar/Fill Area/Fill", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_bloodFill;

	[AutoBind("./BloodBar/BloodBarBack/Fill Area/Fill", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_nextBloodFill;

	[AutoBind("./ShieldBar", AutoBindAttribute.InitState.NotInit, false)]
	protected Slider m_shieldBar;

	[AutoBind("./ShieldBar/ShieldText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_shieldTextValue;

	[AutoBind("./ShieldBar/Shield_Image", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_shieldLifeTimeRoot;

	[AutoBind("./ShieldBar/Shield_Image/NumText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_shieldLifeTime;

	[AutoBind("./HeadGroup/HeadIcon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_headIcon;

	[AutoBind("./NameGroup/Name", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_name;

	[AutoBind("./LevelRoot/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelText;

	[AutoBind("./BuffIconGroup/BuffDetailButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_buffDetailButton;

	[AutoBind("./BuffIconGroup/BuffContent", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_buffContent;

	[AutoBind("./BuffIconGroup/BuffContent/BuffIcon", AutoBindAttribute.InitState.Inactive, false)]
	protected GameObject m_buffPrefab;

	[AutoBind("./PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_propertyDummy;

	[AutoBind("./CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_bloodItemParent;

	[AutoBind("./CostGroup/CostItem", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_bloodItemPrefab;

	[AutoBind("./RiderBar", AutoBindAttribute.InitState.Inactive, false)]
	protected Slider m_shiBar;

	public static BattleBossBasicInfoUICtrl Create(Transform p1)
	{
		return GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BossBasicInfoUIPrefab.prefab"), p1, p3: false).AddPrefabController<BattleBossBasicInfoUICtrl>();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_buffDetailButton.onClick.AddListener(OnBufDetailClick);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.UpdateSceneActorBloodState, UpdateActorUI);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.UpdateSceneActorBloodValue, UpdateActorUI);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.ShowSceneActorBlood, ShowSceneBlood);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.UIAttachActorBuf, UpdateActorUI);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.UIDetachActorBuf, UpdateActorUI);
	}

	public override void Clear()
	{
		base.Clear();
		Singleton<EventManager>.Instance._0024zob<int>(EventID.UpdateSceneActorBloodState, UpdateActorUI);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.UpdateSceneActorBloodValue, UpdateActorUI);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.ShowSceneActorBlood, ShowSceneBlood);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.UIAttachActorBuf, UpdateActorUI);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.UIDetachActorBuf, UpdateActorUI);
		m_hpBarMgr = null;
	}

	public void SetBossActorInfo(BattleActorInfo p1)
	{
		m_actorId = p1.ActorId;
		if (m_hpBarMgr == null)
		{
			m_hpBarMgr = BattleExtraHpBarManager.CreateMgr(p1.CharacterId, m_bloodItemPrefab, m_bloodItemParent, m_bloodFill, m_nextBloodFill, null);
		}
		else
		{
			m_hpBarMgr.UpdateConfigInfo(p1.CharacterId);
		}
		m_nextBloodFill.SetActiveSafely(m_hpBarMgr != null);
	}

	public void UpdateBossUI(int p1 = -1)
	{
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(m_actorId);
		if (sceneActor == null)
		{
			Debug.LogError("Boss actor info is null");
			return;
		}
		UpdateInfo(sceneActor.BattleActorInfo, p1);
		UpdateBufView();
	}

	private void ShowSceneBlood(int p1)
	{
		SceneActorBase sceneActorByType = BattleSceneActorManager.Instance.GetSceneActorByType(p1, ActorType.Actor);
		if (sceneActorByType != null && sceneActorByType.BattleActorInfo.CharacterId == BattleStaticVar.mainBattle._0024OWA())
		{
			m_actorId = p1;
		}
		UpdateActorUI(p1);
	}

	private void UpdateActorUI(int p1)
	{
		if (!BattleStaticVar.isSkippingBattlePerformance && m_actorId == p1)
		{
			UpdateBossUI();
		}
	}

	private void UpdateInfo(BattleActorInfo p1, int p2)
	{
		m_headIcon.sprite = Singleton<LoaderManager>.Instance.GetResource(p1.CharacterShowInfo.Head) as Sprite;
		m_name.text = p1.Name;
		m_levelText.text = p1.Level.ToString();
		m_bloodBar.value = (float)p1.Hp * 1f / (float)p1.MaxHp;
		m_bloodText.text = $"{p1.Hp}/{p1.MaxHp}";
		m_shieldBar.SetActiveSafely(p1._0024zTb());
		m_shieldBar.value = ((p1.MaxShield == 0) ? 0f : ((float)p1.Shield * 1f / (float)p1.MaxShield));
		BattleUtility.UpdateShieldLifeTime(m_shieldLifeTimeRoot, m_shieldLifeTime, p1.Shield, p1.ShieldLifeTime);
		m_shieldTextValue.text = $"{p1.Shield}/{p1.MaxShield}";
		ActorSignCareerCtrl.SetInfo(p1, m_propertyDummy);
		if (m_hpBarMgr != null)
		{
			m_hpBarMgr.UpdateBloodInfo(p1, -1, p2);
		}
		if (m_shiBar != null)
		{
			m_shiBar.SetActiveSafely(p1.CareerType == CareerType.CareerType_Rider);
			if (m_shiBar.gameObject.activeSelf)
			{
				m_shiBar.value = (float)p1.RiderShi * 1f / (float)ConfigDataBattleActorRiderInfo.GetCharacterMaxShiLevel(p1.CharacterId);
			}
		}
	}

	private void OnBufDetailClick()
	{
		if (m_buffs.Count > 0)
		{
			BattleBuffInfoGroupUITask.ShowBuffList(m_buffs, p2: false);
		}
	}

	private void UpdateBufView()
	{
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(m_actorId);
		if (sceneActor == null)
		{
			return;
		}
		BattleActorInfo battleActorInfo = sceneActor.BattleActorInfo;
		m_buffs.Clear();
		foreach (BattleBuffItemUIController bufItem in m_bufItems)
		{
			bufItem.SetActiveSafely(p2: false);
		}
		if (battleActorInfo.Bufs == null || battleActorInfo.Bufs.Count == 0)
		{
			return;
		}
		foreach (Buf buf in battleActorInfo.Bufs)
		{
			if (buf != null)
			{
				ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(buf.BufId);
				if (configDataActorBufInfo != null && configDataActorBufInfo.Visible == BuffShowType.BuffShowType_Normal)
				{
					m_buffs.Insert(BattleUtility.IsBuffLifeTimeInfinite(configDataActorBufInfo.LifeTime) ? m_buffs.Count : 0, buf);
				}
			}
		}
		for (int i = 0; i < m_buffs.Count && i < 10; i++)
		{
			BattleBuffItemUIController battleBuffItemUIController;
			if (i >= m_bufItems.Count)
			{
				battleBuffItemUIController = GameObjectUtility.AddControllerToGameObject<BattleBuffItemUIController>(GameObjectInstanteUtil.Instantiate(m_buffPrefab, m_buffContent));
				m_bufItems.Add(battleBuffItemUIController);
			}
			else
			{
				battleBuffItemUIController = m_bufItems.get_Item(i);
			}
			battleBuffItemUIController.SetInfo(m_buffs.get_Item(i));
			battleBuffItemUIController.SetActiveSafely(p2: true);
		}
	}
}
