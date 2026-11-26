using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Framework.Managers;
using Lens.Framework.Tools.Stats;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModulePlayerHp : UIModule
{
	private enum EShieldBarStatus
	{
		DisableShield,
		UseShield,
		ToHpBar
	}

	private const string TXT_HP = "txt_hp";

	private const string MODULE_BUFF = "moduleBuff";

	private const string ACTIVE_HP_SHIELD = "active_hpShield";

	private const string IMG_HP_SHIELD = "img_hpShield";

	private const string ACTIVE_F_XHP_SHIELD = "active_FXhpShield";

	private const string MODULE_STACK = "moduleStack";

	private const string ACTIVE_FORMATION = "activeFormation";

	private const string CAPTUREPET = "CapturePet";

	private LTextMeshProUGUIBinderWrap<string> m_txtHp;

	private GameObjectBinderWrapBool m_activeHpShield;

	private LImageBinderWrapFloat m_imgHpShield;

	private GameObjectBinderWrapBool m_activeFxhpShield;

	private GameObjectBinderWrapBool m_activeFormation;

	private const string DANGER_ANIM = "dangerAnim";

	private const string ANIM_SHIELD_TO_HP = "anim_ShieldToHp";

	private const string HP_EFFECT_SHOW = "hpEffectShow";

	private const string RECT_HP_SHIELD = "rect_hpShield";

	private const string GO_FX = "go_FX";

	private const string GO_SHIELD_FX = "go_ShieldFX";

	private const string COVER_MASK_1 = "coverMask_1";

	private Animation m_dangerAnim;

	private Animation m_animShieldToHp;

	private HpEffectShow m_hpEffectShow;

	private RectTransform m_rectHpShield;

	private RectTransform m_goFx;

	private RectTransform m_goShieldFx;

	private LImage m_coverMask1;

	private Material m_coverMask;

	private EShieldBarStatus m_status;

	private ModuleBattleBuff _moduleBattleBuff;

	private ModuleBattleStack _moduleBattleStack;

	private TimerComponent _timer;

	private Animation _dangerAnim;

	private HpEffectShow _hpEffectShow;

	private RectTransform _rectHpShield;

	private float _curHp;

	private float _maxHp;

	private float m_curTime;

	private float shieldToHpAnimTime = 0.17f;

	private int _hpState = -1;

	private Vector2 m_ahchor = new Vector2(0.5f, 0.5f);

	private bool mainPlayerIsFight;

	private bool _shieldDirty;

	private bool _heroHpDirty;

	private CellCapturePet _cellCapture;

	private EntityHandle _kiBoEntityHandle;

	private EntityHandle _heroEntityHandle;

	public override void BindComponent()
	{
		base.BindComponent();
		m_dangerAnim = bind.GetComponent<Animation>("dangerAnim");
		m_animShieldToHp = bind.GetComponent<Animation>("anim_ShieldToHp");
		m_hpEffectShow = bind.GetComponent<HpEffectShow>("hpEffectShow");
		m_rectHpShield = bind.GetComponent<RectTransform>("rect_hpShield");
		m_goFx = bind.GetComponent<RectTransform>("go_FX");
		m_goShieldFx = bind.GetComponent<RectTransform>("go_ShieldFX");
		m_coverMask1 = bind.GetComponent<LImage>("coverMask_1");
		m_txtHp = new LTextMeshProUGUIBinderWrap<string>("txt_hp", bind);
		m_activeHpShield = new GameObjectBinderWrapBool("active_hpShield", bind);
		m_imgHpShield = new LImageBinderWrapFloat("img_hpShield", bind);
		m_activeFxhpShield = new GameObjectBinderWrapBool("active_FXhpShield", bind);
		m_activeFormation = new GameObjectBinderWrapBool("activeFormation", bind);
	}

	public override void Created()
	{
		GameObject p = bind.Get<UIBinding>("moduleBuff").gameObject;
		_moduleBattleBuff = AddModule<ModuleBattleBuff, GameObject>(this, p);
		GameObject p2 = bind.Get<UIBinding>("moduleStack").gameObject;
		_moduleBattleStack = AddModule<ModuleBattleStack, GameObject>(this, p2);
		GameObject p3 = bind.Get<UIBinding>("CapturePet").gameObject;
		_cellCapture = AddModule<CellCapturePet, GameObject>(this, p3);
		_cellCapture.SetPcShow(pcCanShow: true);
		GameObject gameObject = bind.Get<GameObject>("activeFormation");
		if (gameObject != null)
		{
			AddModule<ModuleFormationNode, GameObject>(this, gameObject);
		}
		_timer = AddComponent<TimerComponent>();
		_dangerAnim = m_dangerAnim;
		_hpEffectShow = m_hpEffectShow;
		_rectHpShield = m_rectHpShield;
		m_coverMask = m_coverMask1.material;
	}

	public override void OnOpen()
	{
		RegisterListeners();
		InitHpAndBuff();
		mainPlayerIsFight = BattleManager.IsInBattle(EntityManager.MainPlayer);
		OnRefreshEquipment();
		OnCutWorld(EGameFlowEvent.CutWorldComplete, null);
		RefreshCellCatchPetCard();
		_timer.AddTimer(SetTime, 0.05f);
	}

	private void RefreshCellCatchPetCard()
	{
		if (_cellCapture != null)
		{
			_cellCapture.RefreshCapPet();
		}
	}

	private void SetTime(float deltaTime)
	{
		if (_shieldDirty || _heroHpDirty)
		{
			_shieldDirty = false;
			_heroHpDirty = false;
			if (_heroEntityHandle != null && _heroEntityHandle.IsValid())
			{
				HeroEntity entity = _heroEntityHandle.GetEntity<HeroEntity>();
				if (entity != null)
				{
					RefreshMainHeroHP(entity.data.aliveProperty);
				}
			}
		}
		if (m_status != EShieldBarStatus.ToHpBar)
		{
			return;
		}
		if (_heroEntityHandle != null && _heroEntityHandle.IsValid())
		{
			HeroEntity entity2 = _heroEntityHandle.GetEntity<HeroEntity>();
			if (entity2 != null && IsShield(_heroEntityHandle.GetEntity<HeroEntity>().data.aliveProperty))
			{
				Switch2Shield();
				UpdateShield(entity2.data.aliveProperty);
			}
		}
		m_curTime += deltaTime;
		if (m_curTime >= shieldToHpAnimTime)
		{
			m_goFx.gameObject.SetActive(value: false);
			m_goShieldFx.gameObject.SetActive(value: false);
			m_activeHpShield.Value = false;
			m_activeFxhpShield.Value = false;
			m_status = EShieldBarStatus.DisableShield;
		}
	}

	private string GetHpText(int hp, int maxHp)
	{
		using (zstring.Block())
		{
			return zstring.Format("{0}/{1}", hp, maxHp);
		}
	}

	private void InitHpAndBuff()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity?.GetEntity<HeroEntity>() != null)
		{
			_moduleBattleBuff.InitBuff(controllingEntity, 9, 9, subBuff: true);
			_moduleBattleStack.InitStack(EntityManager.MainPlayer.GetEntity<PlayerEntity>()?.data);
			AliveProperty aliveProperty = controllingEntity.GetEntity<HeroEntity>().data.aliveProperty;
			int luaHp = aliveProperty.luaHp;
			int luaMaxHp = aliveProperty.luaMaxHp;
			_curHp = luaHp;
			_maxHp = luaMaxHp;
			m_txtHp.Value = GetHpText(luaHp, luaMaxHp);
			_hpEffectShow.InitHp((float)luaHp / ((float)luaMaxHp * 1f));
			RefreshHpBarDangerEffect(luaHp, luaMaxHp);
		}
	}

	private void RegisterHpChangedListeners()
	{
		RemoveHpChangeListeners();
		if (AzurWorld.playerMgr.myPlayerUnitAdapter != null && AzurWorld.playerMgr.myPlayerData.isKiBoTransformMainControl)
		{
			_kiBoEntityHandle = AzurWorld.playerMgr.myPlayerData.kiBoTransformData.GetEntity();
			if (_kiBoEntityHandle == null || !_kiBoEntityHandle.IsValid())
			{
				return;
			}
			AliveEntity entity = _kiBoEntityHandle.GetEntity<AliveEntity>();
			if (entity != null)
			{
				entity.data.aliveProperty.RegisterSpHpChangeEvent(OnKiBoHpChanged);
				RefreshHp(entity.data.aliveProperty);
				if (m_status == EShieldBarStatus.UseShield)
				{
					Switch2Hp();
				}
			}
			return;
		}
		_heroEntityHandle = EntityManager.ControllingHeroEntity;
		if (_heroEntityHandle == null || !_heroEntityHandle.IsValid())
		{
			_heroEntityHandle = AzurWorld.playerMgr.myPlayerData.GetHeroEntity();
		}
		if (_heroEntityHandle != null && _heroEntityHandle.IsValid())
		{
			HeroEntity entity2 = _heroEntityHandle.GetEntity<HeroEntity>();
			if (entity2 != null)
			{
				entity2.data.aliveProperty.RegisterSpHpChangeEvent(OnHeroHpChanged);
				entity2.data.aliveProperty.RegisterShieldChangeEvent(OnHeroShieldChange);
				RefreshHp(entity2.data.aliveProperty);
				_shieldDirty = true;
			}
		}
	}

	private void OnHeroShieldChange()
	{
		_shieldDirty = true;
	}

	private void OnHeroHpChanged(EAliveSpHpChangeType arg1, int arg2)
	{
		if (arg1 == EAliveSpHpChangeType.HpChange || arg1 == EAliveSpHpChangeType.MaxHpChange)
		{
			_heroHpDirty = true;
		}
	}

	private void OnKiBoHpChanged(EAliveSpHpChangeType arg1, int arg2)
	{
		if (arg1 == EAliveSpHpChangeType.HpChange || arg1 == EAliveSpHpChangeType.MaxHpChange)
		{
			RefreshHp(_kiBoEntityHandle.GetEntity<AliveEntity>().data.aliveProperty);
		}
	}

	private void RefreshHp(AliveProperty aliveProperty)
	{
		int luaHp = aliveProperty.luaHp;
		int luaMaxHp = aliveProperty.luaMaxHp;
		_curHp = luaHp;
		_maxHp = luaMaxHp;
		RefreshHpBarDangerEffect(luaHp, luaMaxHp);
		m_txtHp.Value = GetHpText(luaHp, luaMaxHp);
		_hpEffectShow.SetHp((float)luaHp / ((float)luaMaxHp * 1f));
	}

	private void RefreshMainHeroHP(AliveProperty aliveProperty)
	{
		int luaHp = aliveProperty.luaHp;
		int luaMaxHp = aliveProperty.luaMaxHp;
		if (m_status == EShieldBarStatus.DisableShield)
		{
			if (IsShield(aliveProperty))
			{
				Switch2Shield();
				UpdateShield(aliveProperty);
			}
		}
		else if (m_status == EShieldBarStatus.UseShield)
		{
			UpdateShield(aliveProperty);
			if (!IsShield(aliveProperty))
			{
				Switch2Hp();
			}
		}
		if (!Mathf.Approximately(_curHp, luaHp) || !Mathf.Approximately(_maxHp, luaMaxHp))
		{
			_curHp = luaHp;
			_maxHp = luaMaxHp;
			RefreshHpBarDangerEffect(luaHp, luaMaxHp);
			m_txtHp.Value = GetHpText(luaHp, luaMaxHp);
			_hpEffectShow.SetHp((float)luaHp / ((float)luaMaxHp * 1f));
		}
	}

	private void Switch2Shield()
	{
		m_status = EShieldBarStatus.UseShield;
		m_goFx.gameObject.SetActive(value: true);
		m_goShieldFx.gameObject.SetActive(value: true);
		m_activeHpShield.Value = true;
		m_activeFxhpShield.Value = true;
		m_animShieldToHp.Play("anim_player_hp2shield");
	}

	private void Switch2Hp()
	{
		m_status = EShieldBarStatus.ToHpBar;
		m_goFx.gameObject.SetActive(value: false);
		m_goShieldFx.gameObject.SetActive(value: false);
		m_activeHpShield.Value = false;
		m_activeFxhpShield.Value = false;
		m_curTime = 0f;
		m_animShieldToHp.Play("anim_player_shield2hp");
	}

	private bool IsShield(AliveProperty aliveProperty)
	{
		bool result = false;
		if (aliveProperty.luaShieldOutputCount == 0 && aliveProperty.luaShieldHitCount == 0)
		{
			return result;
		}
		foreach (ShieldData shieldOutputValue in aliveProperty.shieldOutputValueList)
		{
			if (shieldOutputValue.shieldHp > 0)
			{
				result = true;
			}
		}
		foreach (ShieldData shieldHitValue in aliveProperty.shieldHitValueList)
		{
			if (shieldHitValue.shieldHp > 0)
			{
				result = true;
			}
		}
		return result;
	}

	private void RefreshHpBarDangerEffect(int hp, int maxHp)
	{
		int hPState = GetHPState(hp, maxHp);
		if (_hpState != hPState)
		{
			_hpState = hPState;
			if (hPState == 0)
			{
				_dangerAnim.Play("anim_battle_playerHp_danger");
			}
			else
			{
				_dangerAnim.Play("anim_battle_playerHp_reset");
			}
		}
		else if (hp == 0)
		{
			_dangerAnim.Play("anim_battle_playerHp_reset");
		}
	}

	private int GetHPState(int hp, int maxHp)
	{
		if ((double)hp >= (double)maxHp * 0.8)
		{
			return 2;
		}
		if ((double)hp > (double)maxHp * 0.2)
		{
			return 1;
		}
		return 0;
	}

	private void UpdateShield(AliveProperty aliveProperty)
	{
		if (aliveProperty.luaShieldOutputCount > 0)
		{
			updateShieldDisplay(aliveProperty.luaShieldOutputHp, Mathf.FloorToInt(aliveProperty.maxHp));
		}
		else if (aliveProperty.luaShieldHitCount > 0)
		{
			updateShieldDisplay(aliveProperty.luaShieldHitHp, Mathf.FloorToInt(aliveProperty.maxHp));
		}
	}

	private void updateShieldDisplay(int shieldHp, int maxHp)
	{
		if (shieldHp <= maxHp)
		{
			float num = (float)shieldHp / ((float)maxHp * 1f);
			num = num * 0.905f + 0.055f;
			m_coverMask.SetFloat("_Intensity", 1f - num);
			num = Mathf.Clamp(num, 0.055f, 0.96f);
			m_ahchor.x = num;
			_rectHpShield.anchorMax = m_ahchor;
			_rectHpShield.anchorMin = m_ahchor;
			_rectHpShield.anchoredPosition = Vector2.zero;
			m_imgHpShield.Value = num;
			if (!m_activeFxhpShield.Value)
			{
				m_activeFxhpShield.Value = true;
			}
		}
		else
		{
			m_activeFxhpShield.Value = false;
			m_imgHpShield.Value = 1f;
			m_coverMask.SetFloat("_Intensity", 1f);
		}
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		InitHpAndBuff();
		RegisterHpChangedListeners();
	}

	private void OnSwitchControlEntity(Lens.Gameplay.Modules.BigWorld.EEventType type, Lens.Gameplay.Modules.BigWorld.BaseEventArgs args)
	{
		InitHpAndBuff();
		RegisterHpChangedListeners();
	}

	private void OnCutWorld(EGameFlowEvent id, VarList args)
	{
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			switch (TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(AzurWorld.Instance.CurWorldId).WorldType)
			{
			case EWorldType.Home:
			case EWorldType.HomeBase:
			case EWorldType.MultiDungeon:
			case EWorldType.HomeDorm:
			case EWorldType.HomeStory:
				m_activeFormation.Value = false;
				break;
			default:
				m_activeFormation.Value = true;
				break;
			}
		}
		else
		{
			m_activeFormation.Value = false;
		}
	}

	private void RegisterListeners()
	{
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldComplete, OnCutWorld);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		EventManager.AddEvent(Lens.Gameplay.Modules.BigWorld.EEventType.SwitchControlEntity, OnSwitchControlEntity);
		RegisterHpChangedListeners();
	}

	private void RemoveListeners()
	{
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldComplete, OnCutWorld);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		EventManager.RemoveEvent(Lens.Gameplay.Modules.BigWorld.EEventType.SwitchControlEntity, OnSwitchControlEntity);
		RemoveHpChangeListeners();
	}

	private void RemoveHpChangeListeners()
	{
		if (_heroEntityHandle != null && _heroEntityHandle.IsValid())
		{
			HeroEntity entity = _heroEntityHandle.GetEntity<HeroEntity>();
			if (entity != null)
			{
				entity.data.aliveProperty.RemoveSpHpChangeEvent(OnHeroHpChanged);
				entity.data.aliveProperty.RemoveShieldChangeEvent(OnHeroShieldChange);
			}
		}
		_heroEntityHandle = null;
		if (_kiBoEntityHandle != null && _kiBoEntityHandle.IsValid())
		{
			_kiBoEntityHandle.GetEntity<AliveEntity>()?.data.aliveProperty.RemoveSpHpChangeEvent(OnKiBoHpChanged);
		}
		_kiBoEntityHandle = null;
	}

	public override void OnClose()
	{
		RemoveListeners();
		_timer.RemoveTimer("ModulePlayerHp");
	}

	private void OnRefreshEquipment()
	{
	}
}
