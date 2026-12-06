using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_CombatRank : UIBase
{
	public int SIGN_Y_START = -60;

	public int SIGN_Y_END = 65;

	private readonly string COMBATRANK_D = "CombatRankD";

	private readonly string COMBATRANK_C = "CombatRankC";

	private readonly string COMBATRANK_B = "CombatRankB";

	private readonly string COMBATRANK_A = "CombatRankA";

	private readonly string COMBATRANK_S = "CombatRankS";

	private readonly string COMBATRANK_SMAX = "CombatRankSMax";

	private readonly string COMBATRANK_BG_D = "CombatRankBgD";

	private readonly string COMBATRANK_BG_C = "CombatRankBgC";

	private readonly string COMBATRANK_BG_B = "CombatRankBgB";

	private readonly string COMBATRANK_BG_A = "CombatRankBgA";

	private readonly string COMBATRANK_BG_S = "CombatRankBgS";

	private readonly string MASK_TEXTURE_PATH = "CombatRank";

	private readonly float BEAT_INTERVAL_S = 0.6f;

	private readonly float BEAT_INTERVAL_Common = 0.6f;

	private readonly float BEAT_INTERVAL_D = 0.6f;

	private readonly float BEAT_SCALE_S = 1.6f;

	private readonly float BEAT_SCALE_Common = 1.6f;

	private readonly float BEAT_SCALE_D = 1.4f;

	private readonly float SWITCH_DURATION_COMMON = 0.6f;

	private readonly string COMBATRANK_SWITCH_D = "CombatRankSwitchD";

	private readonly string COMBATRANK_SWITCH_C = "CombatRankSwitchC";

	private readonly string COMBATRANK_SWITCH_B = "CombatRankSwitchB";

	[Header("评级")]
	public GameObject uiObj_rank;

	[Header("评级分数")]
	public UI2DSprite uiSprite_rank;

	[Header("增长特效")]
	public UI2DSprite uiSprite_rankEarn;

	[Header("评级底")]
	public UI2DSprite uiSprite_rankBg;

	[Header("增长光效")]
	public UI2DSprite uiSprite_sign;

	[Header("增长遮罩")]
	public UIPanel uiPanel_mask;

	[Header("阶段效果")]
	public GameObject[] arrObj_effect = new GameObject[3];

	[Header("阶段切换")]
	public UI2DSprite uiSprite_switch;

	[Header("A-S切换效果")]
	public ParticleSystem ps_switchA2S;

	[Header("键位设置")]
	public Transform uiTrans_keyPos;

	[Header("加成说明")]
	public UILabel[] arrLabel_desc = new UILabel[4];

	[Header("B-S父节点")]
	public Transform uiTrans_B_S;

	[Header("特殊状态X")]
	public Transform uiTrans_X;

	public UI2DSprite uiSprite_x;

	public Transform ps_light;

	public float Light_MinPosY = -69.8f;

	public int X_ValidHeight = 157;

	[Header("音量粒子")]
	public GameObject[] arrObj_voiceBg = new GameObject[3];

	private Ctrl_CombatRank _ctrl;

	private bool _switch;

	private ControlMode _controlMode;

	public UIRankBuffShowMgr RankBuffShowMgr;

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CombatRank_Activate>(CallBack_ActivateRank);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CombatRank_SetProgress>(CallBack_SetCurrentProgress);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CombatRank_SetEarnEffect>(CallBack_SetEarnEffect);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CombatRank_Switch>(CallBack_SetSwitch);
		Singleton<SignalManager>.Get().Subscribe<Signal_FLush_SwitchHandMode>(Callback_SwitchHandMode);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__StartBuff>(CallBack_StartBuff);
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon_ShowUI>(CallBack_ShowUI);
		Singleton<SignalManager>.Get().Subscribe<Signal_FLush_SwitchControlMode>(Callback_SetControlMode);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_CombatRank>();
		_controlMode = ControlMode.Combat;
		GLMisc.SetActive(uiObj_rank, in_enable: false);
	}

	public override void ShowUIContent()
	{
		base.ShowUIContent();
		Callback_SetControlMode(_controlMode);
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.InitData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CombatRank_Activate>(CallBack_ActivateRank);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CombatRank_SetProgress>(CallBack_SetCurrentProgress);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CombatRank_SetEarnEffect>(CallBack_SetEarnEffect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CombatRank_Switch>(CallBack_SetSwitch);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_FLush_SwitchHandMode>(Callback_SwitchHandMode);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__StartBuff>(CallBack_StartBuff);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon_ShowUI>(CallBack_ShowUI);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_FLush_SwitchControlMode>(Callback_SetControlMode);
		MonoSingleton<UIControllerMgr>.Get().ReleaseController<Ctrl_CombatRank>();
	}

	private void CallBack_ActivateRank(bool enable)
	{
		GLMisc.SetActive(uiObj_rank, enable);
	}

	private void CallBack_SetCurrentProgress(EnumCombatRank rank, int current, int total)
	{
		if (_switch)
		{
			return;
		}
		if (rank == EnumCombatRank.OD)
		{
			if (total > 0)
			{
				float num = (float)current / (float)total;
				uiSprite_x.fillAmount = num;
				Vector3 localPosition = ps_light.transform.localPosition;
				localPosition.y = Light_MinPosY + (float)X_ValidHeight * num;
				ps_light.transform.localPosition = localPosition;
			}
			else
			{
				uiSprite_x.fillAmount = 0f;
			}
			return;
		}
		if (total > 0)
		{
			uiSprite_rank.fillAmount = (float)current / (float)total;
		}
		else
		{
			uiSprite_rank.fillAmount = 0f;
		}
		if (uiSprite_rank.fillAmount > 0f && uiSprite_rank.fillAmount < 1f)
		{
			Vector3 localPosition2 = uiSprite_sign.gameObject.transform.localPosition;
			localPosition2.y = Mathf.Lerp(SIGN_Y_START, SIGN_Y_END, uiSprite_rank.fillAmount);
			uiSprite_sign.gameObject.transform.localPosition = localPosition2;
			GLMisc.SetActive(uiSprite_sign.gameObject, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(uiSprite_sign.gameObject, in_enable: false);
		}
	}

	private void ShowOD()
	{
		GLMisc.SetActive(uiTrans_B_S, in_enable: false);
		GLMisc.SetActive(uiTrans_X, in_enable: true);
		Animation component = GetComponent<Animation>();
		if (component != null)
		{
			component.Play("UI_CombatRank_Appear");
			component.PlayQueued("UI_CombatRank_Loop");
		}
	}

	private void CallBack_SetEarnEffect(EnumCombatRank rank)
	{
		if (rank != EnumCombatRank.S)
		{
			SetBeats(rank);
		}
	}

	private void CallBack_SetSwitch(EnumCombatRank ori, EnumCombatRank aft, string desc, bool max)
	{
		if (aft != EnumCombatRank.D && ori < aft)
		{
			if (aft != EnumCombatRank.S)
			{
				switch (ori)
				{
				case EnumCombatRank.D:
					uiSprite_switch.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatRank.GetSprite(COMBATRANK_SWITCH_D);
					_switch = true;
					break;
				case EnumCombatRank.C:
					uiSprite_switch.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatRank.GetSprite(COMBATRANK_SWITCH_C);
					_switch = true;
					break;
				case EnumCombatRank.B:
					uiSprite_switch.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatRank.GetSprite(COMBATRANK_SWITCH_B);
					_switch = true;
					break;
				default:
					uiSprite_switch.sprite2D = null;
					_switch = true;
					break;
				}
				if (_switch)
				{
					uiSprite_switch.alpha = 0f;
					TweenAlpha tweenAlpha = TweenAlpha.Begin(uiSprite_switch.gameObject, SWITCH_DURATION_COMMON, 1f);
					tweenAlpha.method = UITweener.Method.EaseOut;
					tweenAlpha.AddOnFinished(() =>
					{
						_switch = false;
						uiSprite_switch.alpha = 0f;
						RefreshRank(aft, desc, max);
					});
				}
				else
				{
					RefreshRank(aft, desc, max);
					SetBeats(aft);
				}
			}
			else
			{
				ps_switchA2S.Play();
				GameTimer.CreateOnce("CombatRankA2S", 0.66f, null, () =>
				{
					_switch = false;
					RefreshRank(aft, desc, max);
					SetBeats(aft);
				});
			}
		}
		else if (!_switch)
		{
			RefreshRank(aft, desc, max);
			SetBeats(aft);
		}
	}

	private void SetBeats(EnumCombatRank rank)
	{
		if (rank != EnumCombatRank.OD && !(uiSprite_rankEarn == null))
		{
			switch (rank)
			{
			case EnumCombatRank.S:
			{
				uiSprite_rankEarn.alpha = 0.9f;
				TweenAlpha tweenAlpha3 = TweenAlpha.Begin(uiSprite_rankEarn.gameObject, BEAT_INTERVAL_S, 0f);
				tweenAlpha3.style = UITweener.Style.Loop;
				tweenAlpha3.method = UITweener.Method.Linear;
				uiSprite_rankEarn.gameObject.transform.localScale = Vector3.one;
				TweenScale tweenScale3 = TweenScale.Begin(uiSprite_rankEarn.gameObject, BEAT_INTERVAL_S, Vector3.one * BEAT_SCALE_S);
				tweenScale3.style = UITweener.Style.Loop;
				tweenScale3.method = UITweener.Method.EaseOut;
				break;
			}
			case EnumCombatRank.D:
			{
				uiSprite_rankEarn.alpha = 0.9f;
				TweenAlpha tweenAlpha2 = TweenAlpha.Begin(uiSprite_rankEarn.gameObject, BEAT_INTERVAL_D, 0f);
				tweenAlpha2.style = UITweener.Style.Once;
				tweenAlpha2.method = UITweener.Method.EaseIn;
				uiSprite_rankEarn.gameObject.transform.localScale = Vector3.one;
				TweenScale tweenScale2 = TweenScale.Begin(uiSprite_rankEarn.gameObject, BEAT_INTERVAL_D, Vector3.one * BEAT_SCALE_D);
				tweenScale2.style = UITweener.Style.Once;
				tweenScale2.method = UITweener.Method.EaseOut;
				break;
			}
			default:
			{
				uiSprite_rankEarn.alpha = 0.9f;
				TweenAlpha tweenAlpha = TweenAlpha.Begin(uiSprite_rankEarn.gameObject, BEAT_INTERVAL_Common, 0f);
				tweenAlpha.style = UITweener.Style.Once;
				tweenAlpha.method = UITweener.Method.EaseIn;
				uiSprite_rankEarn.gameObject.transform.localScale = Vector3.one;
				TweenScale tweenScale = TweenScale.Begin(uiSprite_rankEarn.gameObject, BEAT_INTERVAL_Common, Vector3.one * BEAT_SCALE_Common);
				tweenScale.style = UITweener.Style.Once;
				tweenScale.method = UITweener.Method.EaseOut;
				break;
			}
			}
		}
	}

	private void RefreshRank(EnumCombatRank rank, string desc, bool max)
	{
		if (uiSprite_rank == null || uiSprite_rankEarn == null || uiPanel_mask == null || uiSprite_rankBg == null || arrObj_effect == null || arrLabel_desc == null || uiTrans_B_S == null || uiTrans_X == null)
		{
			return;
		}
		GLMisc.SetActive(uiTrans_B_S, in_enable: true);
		GLMisc.SetActive(uiTrans_X, in_enable: false);
		switch (rank)
		{
		case EnumCombatRank.D:
			uiSprite_rank.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatRank.GetSprite(COMBATRANK_D);
			uiSprite_rankEarn.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatRank.GetSprite(COMBATRANK_D);
			uiPanel_mask.clipTexture = GLMisc.LoadUITexture(COMBATRANK_D, MASK_TEXTURE_PATH) as Texture2D;
			uiSprite_rankBg.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatRank.GetSprite(COMBATRANK_BG_D);
			GLMisc.SetActive(arrObj_effect[0], in_enable: true);
			GLMisc.SetActive(arrObj_effect[1], in_enable: false);
			GLMisc.SetActive(arrObj_effect[2], in_enable: false);
			break;
		case EnumCombatRank.C:
			uiSprite_rank.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatRank.GetSprite(COMBATRANK_C);
			uiSprite_rankEarn.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatRank.GetSprite(COMBATRANK_C);
			uiPanel_mask.clipTexture = GLMisc.LoadUITexture(COMBATRANK_C, MASK_TEXTURE_PATH) as Texture2D;
			uiSprite_rankBg.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatRank.GetSprite(COMBATRANK_BG_C);
			GLMisc.SetActive(arrObj_effect[0], in_enable: true);
			GLMisc.SetActive(arrObj_effect[1], in_enable: false);
			GLMisc.SetActive(arrObj_effect[2], in_enable: false);
			break;
		case EnumCombatRank.B:
			uiSprite_rank.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatRank.GetSprite(COMBATRANK_B);
			uiSprite_rankEarn.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatRank.GetSprite(COMBATRANK_B);
			uiPanel_mask.clipTexture = GLMisc.LoadUITexture(COMBATRANK_B, MASK_TEXTURE_PATH) as Texture2D;
			uiSprite_rankBg.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatRank.GetSprite(COMBATRANK_BG_B);
			GLMisc.SetActive(arrObj_effect[0], in_enable: false);
			GLMisc.SetActive(arrObj_effect[1], in_enable: true);
			GLMisc.SetActive(arrObj_effect[2], in_enable: false);
			break;
		case EnumCombatRank.A:
			uiSprite_rank.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatRank.GetSprite(COMBATRANK_A);
			uiSprite_rankEarn.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatRank.GetSprite(COMBATRANK_A);
			uiPanel_mask.clipTexture = GLMisc.LoadUITexture(COMBATRANK_A, MASK_TEXTURE_PATH) as Texture2D;
			uiSprite_rankBg.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatRank.GetSprite(COMBATRANK_BG_A);
			GLMisc.SetActive(arrObj_effect[0], in_enable: false);
			GLMisc.SetActive(arrObj_effect[1], in_enable: true);
			GLMisc.SetActive(arrObj_effect[2], in_enable: false);
			break;
		case EnumCombatRank.S:
			uiSprite_rank.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatRank.GetSprite(max ? COMBATRANK_SMAX : COMBATRANK_S);
			uiSprite_rankEarn.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatRank.GetSprite(max ? COMBATRANK_SMAX : COMBATRANK_S);
			uiPanel_mask.clipTexture = GLMisc.LoadUITexture(COMBATRANK_S, MASK_TEXTURE_PATH) as Texture2D;
			uiSprite_rankBg.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatRank.GetSprite(COMBATRANK_BG_S);
			GLMisc.SetActive(arrObj_effect[0], in_enable: false);
			GLMisc.SetActive(arrObj_effect[1], in_enable: false);
			GLMisc.SetActive(arrObj_effect[2], in_enable: true);
			break;
		case EnumCombatRank.OD:
			ShowOD();
			break;
		}
		string[] gains = desc.Split('|');
		if (gains == null || gains.Length == 0)
		{
			return;
		}
		for (int i = 0; i < arrLabel_desc.Length; i++)
		{
			TweenAlpha tweenAlpha = TweenAlpha.Begin(arrLabel_desc[i].gameObject, 0.1f, 0.5f);
			int index = i;
			tweenAlpha.SetOnFinished(() =>
			{
				if (index < gains.Length)
				{
					arrLabel_desc[index].text = gains[index];
				}
				else
				{
					arrLabel_desc[index].text = string.Empty;
				}
				TweenAlpha.Begin(arrLabel_desc[index].gameObject, 0.1f, 1f);
			});
		}
	}

	private void CallBack_StartBuff(DCombater dc, int id, GameData_Buff buff)
	{
		if (dc.IsPlayer && dc.Valid && !string.IsNullOrEmpty(buff.rankshow))
		{
			RankBuffShowMgr.ShowNewItem(buff);
		}
	}

	private void Callback_SwitchHandMode(HandMode hand)
	{
	}

	private void CallBack_ShowUI(bool enabled)
	{
		if (enabled)
		{
			if (!_controlMode.Equals(ControlMode.Explore) && !_controlMode.Equals(ControlMode.Dialog))
			{
				TweenAlpha.Begin(uiObj_UIContent, 0.5f, 1f);
				Misc.SetLayer(ps_switchA2S.gameObject, 8);
				Misc.SetLayer(uiTrans_X.gameObject, 8);
				for (int i = 0; i < arrObj_voiceBg.Length; i++)
				{
					Misc.SetLayer(arrObj_voiceBg[i], 8);
				}
			}
			else
			{
				Misc.SetLayer(ps_switchA2S.gameObject, 31);
				Misc.SetLayer(uiTrans_X.gameObject, 31);
				for (int j = 0; j < arrObj_voiceBg.Length; j++)
				{
					Misc.SetLayer(arrObj_voiceBg[j], 31);
				}
			}
		}
		else
		{
			TweenAlpha.Begin(uiObj_UIContent, 0.5f, 0f);
			Misc.SetLayer(ps_switchA2S.gameObject, 31);
			Misc.SetLayer(uiTrans_X.gameObject, 31);
			for (int k = 0; k < arrObj_voiceBg.Length; k++)
			{
				Misc.SetLayer(arrObj_voiceBg[k], 31);
			}
		}
	}

	private void Callback_SetControlMode(ControlMode mode)
	{
		_controlMode = mode;
		if (_controlMode.Equals(ControlMode.Explore) || _controlMode.Equals(ControlMode.Dialog))
		{
			CallBack_ShowUI(enabled: false);
		}
		else if (_controlMode.Equals(ControlMode.Combat))
		{
			CallBack_ShowUI(enabled: true);
		}
		else
		{
			CallBack_ShowUI(enabled: true);
		}
	}
}
