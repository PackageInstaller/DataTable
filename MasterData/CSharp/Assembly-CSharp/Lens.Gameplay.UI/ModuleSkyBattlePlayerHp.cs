using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleSkyBattlePlayerHp : UIModule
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

	private LTextMeshProUGUIBinderWrap<string> m_txtHp;

	private GameObjectBinderWrapBool m_activeHpShield;

	private LImageBinderWrapFloat m_imgHpShield;

	private GameObjectBinderWrapBool m_activeFxhpShield;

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
	}

	public override void Created()
	{
		_moduleBattleBuff = AddModule<ModuleBattleBuff, GameObject>(this, bind.Get<UIBinding>("moduleBuff").gameObject);
		_moduleBattleStack = AddModule<ModuleBattleStack, GameObject>(this, bind.Get<UIBinding>("moduleStack").gameObject);
		_timer = AddComponent<TimerComponent>();
		_dangerAnim = m_dangerAnim;
		_hpEffectShow = m_hpEffectShow;
		_rectHpShield = m_rectHpShield;
		m_coverMask = m_coverMask1.material;
		if (options is SkyBattleUiOption skyBattleUiOption)
		{
			_curHp = skyBattleUiOption.heroHp;
			_maxHp = _curHp;
		}
		RegisterListeners();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		InitHpAndBuff();
	}

	private void InitHpAndBuff()
	{
		float curHp = _curHp;
		float maxHp = _maxHp;
		m_txtHp.Value = $"{curHp}/{maxHp}";
		_hpEffectShow.InitHp(curHp / (maxHp * 1f));
		RefreshHpBarDangerEffect(Mathf.FloorToInt(curHp), Mathf.FloorToInt(maxHp));
	}

	private void RefreshHp()
	{
		float curHp = _curHp;
		float maxHp = _maxHp;
		RefreshHpBarDangerEffect(Mathf.FloorToInt(curHp), Mathf.FloorToInt(maxHp));
		m_txtHp.Value = $"{curHp}/{maxHp}";
		_hpEffectShow.SetHp(curHp / (maxHp * 1f));
	}

	private void RefreshHpBarDangerEffect(int hp, int maxHp)
	{
		int hPState = GetHPState(hp, maxHp);
		if (_hpState != hPState)
		{
			_hpState = hPState;
			if (hPState == 0)
			{
				_dangerAnim?.Play("anim_battle_playerHp_danger");
			}
			else
			{
				_dangerAnim?.Play("anim_battle_playerHp_reset");
			}
		}
		else if (hp == 0)
		{
			_dangerAnim?.Play("anim_battle_playerHp_reset");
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

	private void OnFlightChaseHeroHpChanged(EPlayableEvent id, VarList args)
	{
		_maxHp = args.GetFloat(1);
		_curHp = args.GetFloat(2);
		RefreshHp();
	}

	private void OnFlightChaseRestart(EPlayableEvent id, VarList args)
	{
		_curHp = _maxHp;
		InitHpAndBuff();
	}

	private void RegisterListeners()
	{
		AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnFlightChaseRestart, OnFlightChaseRestart);
		AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnFlightChaseHeroHpChanged, OnFlightChaseHeroHpChanged);
		AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnCoolRunningRestart, OnFlightChaseRestart);
		AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnCoolRunningHeroHpChanged, OnFlightChaseHeroHpChanged);
	}

	private void RemoveListeners()
	{
		AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnFlightChaseRestart, OnFlightChaseRestart);
		AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnFlightChaseHeroHpChanged, OnFlightChaseHeroHpChanged);
		AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnCoolRunningRestart, OnFlightChaseRestart);
		AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnCoolRunningHeroHpChanged, OnFlightChaseHeroHpChanged);
	}

	public override void OnClose()
	{
		RemoveListeners();
		_timer.RemoveTimer("ModulePlayerHp");
	}
}
