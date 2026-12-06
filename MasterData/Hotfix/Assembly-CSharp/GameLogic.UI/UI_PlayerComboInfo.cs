using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_PlayerComboInfo : UIBase
{
	private static readonly int[] _RANK_NUMBER = new int[6] { 99, 79, 59, 39, 19, 0 };

	private static readonly float[] _STAGE_SCALE = new float[5] { 0.35f, 0.4f, 0.55f, 0.6f, 0.65f };

	public Transform[] uiObj_uiSwitchHandComponent;

	public UI2DSprite uiSprite_comboTitle;

	public Animation uiAnim;

	public UI2DSprite[] uiArrSprite_combo1 = new UI2DSprite[1];

	public UI2DSprite[] uiArrSprite_combo2 = new UI2DSprite[2];

	public UI2DSprite[] uiArrSprite_combo3 = new UI2DSprite[3];

	public GameObject[] uiArr_Combo = new GameObject[3];

	public GameObject uiNodeText;

	public UI2DSprite uiSprite_comboBG;

	private float _comboShowTime;

	private List<int> _listComboShowNumber = new List<int>();

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__HitByFloat>(callBack_Signal_Combat__HitByFloat);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__FloatBuffStart>(callback_FloatBuffStart);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__FloatBuffFinish>(callback_FloatBuffFinish);
		Singleton<SignalManager>.Get().Subscribe<Signal_Setting__PlayerControlTypeChange>(callback_PlayerControlTypeChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Setting__PlayerControlKeyChange>(callback_PlayerControlKeyChange);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__HitByFloat>(callBack_Signal_Combat__HitByFloat);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__FloatBuffStart>(callback_FloatBuffStart);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__FloatBuffFinish>(callback_FloatBuffFinish);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Setting__PlayerControlTypeChange>(callback_PlayerControlTypeChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Setting__PlayerControlKeyChange>(callback_PlayerControlKeyChange);
	}

	private void callback_PlayerControlTypeChange(int in_value)
	{
		setPosByKeyMap();
	}

	private void callback_PlayerControlKeyChange()
	{
		setPosByKeyMap();
	}

	protected override void setupDelegateCmd()
	{
		registerDelegateFunc(new UICmd_UI_PlayerComboInfo__Refresh(cmd_Refresh));
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		_comboShowTime = 0f;
		_listComboShowNumber.Clear();
		uiSprite_comboBG.alpha = 0f;
		uiSprite_comboTitle.alpha = 0f;
		GLMisc.SetActive(uiArr_Combo, in_enable: false);
		setPosByKeyMap();
	}

	private void setPosByKeyMap()
	{
	}

	protected override void UIUpdate()
	{
		base.UIUpdate();
		if (_comboShowTime != 0f)
		{
			if (_listComboShowNumber.Count > 0)
			{
				int comboNumberText = _listComboShowNumber.get_Item(0);
				_listComboShowNumber.RemoveAt(0);
				setComboNumberText(comboNumberText);
			}
			if (Time.realtimeSinceStartup - _comboShowTime > (float)GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_COMBO_TIME))
			{
				_comboShowTime = 0f;
				uiSprite_comboBG.alpha = 0f;
				GLMisc.SetActive(uiArr_Combo, in_enable: false);
				uiSprite_comboTitle.alpha = 0f;
			}
		}
	}

	private void setComboNumberText(int in_comboNum)
	{
		int stageInedx = getStageInedx(in_comboNum);
		int a = _RANK_NUMBER.Length - 1 - stageInedx;
		a = Mathf.Min(a, 4);
		uiSprite_comboBG.alpha = 1f;
		Color stageColorOutline = getStageColorOutline(a);
		uiSprite_comboTitle.color = stageColorOutline;
		_ = 99;
	}

	private int getStageInedx(int in_comboNum)
	{
		for (int i = 0; i < _RANK_NUMBER.Length; i++)
		{
			if (in_comboNum > _RANK_NUMBER[i])
			{
				return i;
			}
		}
		return 0;
	}

	private Color getStageColorTop(int in_stage)
	{
		return in_stage switch
		{
			0 => GLMisc.Color(255, 255, 255), 
			1 => GLMisc.Color(202, 244, 33), 
			2 => GLMisc.Color(45, 248, 255), 
			3 => GLMisc.Color(252, 0, 255), 
			4 => GLMisc.Color(255, 60, 0), 
			5 => GLMisc.Color(255, 210, 0), 
			_ => Color.black, 
		};
	}

	private Color getStageColorBottom(int in_stage)
	{
		return in_stage switch
		{
			0 => GLMisc.Color(213, 213, 213), 
			1 => GLMisc.Color(128, 182, 24), 
			2 => GLMisc.Color(66, 97, 255), 
			3 => GLMisc.Color(75, 0, 127), 
			4 => GLMisc.Color(127, 0, 0), 
			5 => GLMisc.Color(255, 116, 32), 
			_ => Color.black, 
		};
	}

	private Color getStageColorOutline(int in_stage)
	{
		return in_stage switch
		{
			0 => GLMisc.Color(243, 255, 255), 
			1 => GLMisc.Color(74, 255, 101), 
			2 => GLMisc.Color(74, 197, 255), 
			3 => GLMisc.Color(238, 79, 255), 
			4 => GLMisc.Color(255, 215, 78), 
			5 => GLMisc.Color(255, 215, 78), 
			_ => Color.black, 
		};
	}

	private void setFloatNumberText(int in_floatNum)
	{
	}

	private void cmd_Refresh(int in_comboNum)
	{
		if (in_comboNum > 0)
		{
			uiSprite_comboBG.alpha = 1f;
			uiSprite_comboTitle.alpha = 1f;
			_listComboShowNumber.Add(in_comboNum);
			_comboShowTime = Time.realtimeSinceStartup;
		}
	}

	private void callBack_Signal_Combat__HitByFloat(DCombater in_foot, DCombater in_ass)
	{
		if (in_foot != null && in_foot.InManual && in_ass.Valid)
		{
			_ = in_ass.Alive;
		}
	}

	private void callback_FloatBuffStart(DCombater in_combater)
	{
		_ = in_combater?.InManual;
	}

	private void callback_FloatBuffFinish(DCombater in_combater)
	{
		_ = in_combater?.InManual;
	}

	private void Callback_switchHandMode()
	{
		for (int i = 0; i < uiObj_uiSwitchHandComponent.Length; i++)
		{
			Vector3 position = uiObj_uiSwitchHandComponent[i].position;
			position.x = 0f - position.x;
			uiObj_uiSwitchHandComponent[i].position = position;
		}
	}
}
