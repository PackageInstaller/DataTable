using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameLogic.UI;

public class UIComponent_damageText : UIComponentBase
{
	private static readonly float UI_DIS_MIN = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_SCENEUI_SCALE_DISTANCE_MIN);

	private static readonly float UI_DIS_MAX = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_SCENEUI_SCALE_DISTANCE_MAX);

	private static readonly float UI_SCALE_MIN = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_SCENEUI_SCALE_MIN);

	private static readonly float UI_SCALE_MAX = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_SCENEUI_SCALE_MAX);

	private static readonly string BUFF_TEXT = "BuffText";

	private static readonly string DAMAGETEXT_PATH = "DamageText";

	private static readonly string DODGE_FONT = "Dodge";

	private static readonly string ABSORB_FONT = "EFF_Absorb";

	private static readonly string WEAK_BG = "weak";

	private static readonly string DAMAGETEXT_ANIM_COMMON = "damageText_common";

	private static readonly string DAMAGETEXT_ANIM_HEAL = "damageText_heal";

	private static readonly string DAMAGETEXT_ANIM_DODGE = "damageText_dodge";

	private static readonly string DAMAGETEXT_ANIM_BUFF = "damageText_buff";

	private static readonly string DAMAGETEXT_ANIM_DEBUFF = "damageText_debuff";

	private static readonly string DAMAGETEXT_ANIM_ELEMENT_REACTION = "damageText_elementReactionText";

	private static readonly string DAMAGETEXT_ANIM_COMMON_CRIT = "damageText_commonCrit";

	private static readonly string DAMAGETEXT_ANIM_HEAL_CRIT = "damageText_healCrit";

	private static readonly string DAMAGETEXT_ANIM_WINDLEAD = "damageText_windLead";

	private static readonly string DAMAGETEXT_ANIM_FIRELEAD = "damageText_fireLead";

	private static readonly string DAMAGETEXT_ANIM_THUNDERLEAD = "damageText_thunderLead";

	private static readonly string DAMAGETEXT_ANIM_WEAK = "damageText_weak";

	private static readonly string DAMAGETEXT_ANIM_WEAK_CRIT = "damageText_weakCrit";

	private static readonly int _EFEECT_COUNT = 2;

	[HideInInspector]
	public float normalScale = 1f;

	[HideInInspector]
	public float elementScale = 1f;

	[HideInInspector]
	public float elementReactionScale = 1.4f;

	[HideInInspector]
	public float healScale = 0.9f;

	[HideInInspector]
	public float hitScale = 1f;

	[HideInInspector]
	public float continuousScale = 0.9f;

	[HideInInspector]
	public float criticalScaleAdd = 0.1f;

	[HideInInspector]
	public float elementSpriteScale = 0.8f;

	[HideInInspector]
	public float _TIME_SHOW_LENGTH = 2f;

	[HideInInspector]
	public float _SPEEDUP_INTERVAL = 2f;

	[HideInInspector]
	public Vector3 _QUICK_PLAY_OFFSET = new Vector3(0f, 60f, 0f);

	[HideInInspector]
	public float _QUICK_PLAY_OFFSETX_DIFF = 100f;

	[HideInInspector]
	public float _SPEED_SCALE = 0.8f;

	[HideInInspector]
	public DamageTextPallet[] colorPallet = new DamageTextPallet[Enum.GetValues(typeof(DamageTextColor)).Length];

	[HideInInspector]
	public float specialThunderRangeMin;

	[HideInInspector]
	public float specialThunderRangeMax;

	[HideInInspector]
	public float specialFireRangeMin;

	[HideInInspector]
	public float specialFireRangeMax;

	[HideInInspector]
	public float specialWindRangeMin;

	[HideInInspector]
	public float specialWindRangeMax;

	public TextMeshProUGUI[] arrTMP_text = new TextMeshProUGUI[_EFEECT_COUNT];

	public Transform[] arrTrans_font = new Transform[_EFEECT_COUNT];

	public RawImage uiImage_buff;

	public GameObject uiObj_break;

	public UIWidget uiTrans_widget;

	public Transform uiTrans_scale;

	public Animation uiAnim;

	public TextMeshProUGUI uiTMP_weak;

	public Material[] mats = new Material[Enum.GetValues(typeof(DamageTextColor)).Length];

	private DCombater _dc;

	private float _startTime;

	private string _anim = string.Empty;

	private bool _from;

	private Vector3 _hitPoint = Vector3.zero;

	public Vector3 _offsetPos = Vector3.zero;

	private List<DamageElement> _listElement = new List<DamageElement>();

	private Camera _camera;

	private GameObject _objBreak;

	private bool _canSpeedup;

	private int _specialType;

	private bool _isBuffText;

	private float _globalScale = 1f;

	private (float x, float y) _randomPos = (x: 0f, y: 0f);

	public bool FromBuff => _from;

	public bool IsBuffText => _isBuffText;

	public float StartTime => _startTime;

	public override void Reset()
	{
		_dc = null;
		_startTime = 0f;
		_anim = null;
		_hitPoint = Vector3.zero;
		_offsetPos = Vector3.zero;
		_listElement.Clear();
		_from = false;
		_camera = null;
		_canSpeedup = false;
		_isBuffText = false;
		_TIME_SHOW_LENGTH = 2f;
		_specialType = 0;
		_randomPos = (x: 0f, y: 0f);
		uiImage_buff.texture = null;
		arrTMP_text[0].fontSize = 50f;
		GLMisc.SetActive(uiImage_buff.gameObject, in_enable: false);
		GLMisc.SetActive(uiTMP_weak.gameObject, in_enable: false);
		for (int i = 0; i < arrTMP_text.Length; i++)
		{
			arrTMP_text[i].text = string.Empty;
		}
		int length = Enum.GetValues(typeof(DamageTextColor)).Length;
		if (length > colorPallet.Length)
		{
			DamageTextPallet[] array = new DamageTextPallet[length];
			for (int j = 0; j < colorPallet.Length; j++)
			{
				array[j] = colorPallet[j];
			}
			colorPallet = array;
		}
		for (int k = 0; k < colorPallet.Length; k++)
		{
			if (colorPallet[k] == null)
			{
				colorPallet[k] = new DamageTextPallet();
			}
		}
		uiTrans_widget.transform.localPosition = Vector3.zero;
		uiTrans_widget.transform.localScale = Vector3.one;
		uiTrans_widget.alpha = 1f;
		if (_objBreak != null)
		{
			GLMisc.SetActive(_objBreak, in_enable: false);
		}
	}

	public void Init(DCombater attacker, DCombater hitter, Vector3 hitPoint, bool isPlayer, HarmValue harm, bool continuous, bool fromBuff)
	{
		if (hitter == null)
		{
			return;
		}
		_startTime = Time.realtimeSinceStartup;
		_dc = hitter;
		_from = fromBuff;
		_offsetPos = Vector3.zero;
		_canSpeedup = true;
		_isBuffText = false;
		_camera = MonoSingleton<GameMain>.Get().MainCamera;
		SetDamageTextScale();
		if (harm.Harm == 0)
		{
			Texture texture = GLMisc.LoadUITexture($"{DODGE_FONT}_{harm.AttackerAttackType}", BUFF_TEXT);
			if (texture != null)
			{
				GLMisc.SetActive(uiImage_buff.gameObject, in_enable: true);
				uiImage_buff.texture = texture;
			}
			uiImage_buff.transform.localScale = Vector3.one * elementSpriteScale;
			_anim = DAMAGETEXT_ANIM_BUFF;
		}
		else if (harm.Harm < 0)
		{
			string text = "+" + (long)(-1 * harm.Harm);
			arrTMP_text[0].text = text;
			_anim = SetFontFormat(0, harm.Harm, isPlayer, DamageElement.None, harm.Critical, continuous, resist: false, inShield: false, inWeak: false);
		}
		else if (isPlayer)
		{
			if (_dc.Core.HaveHpShell)
			{
				if (GLMisc.LoadUITexture(ABSORB_FONT, BUFF_TEXT) != null)
				{
					GLMisc.SetActive(uiImage_buff.gameObject, in_enable: true);
					uiImage_buff.texture = GLMisc.LoadUITexture(ABSORB_FONT, BUFF_TEXT);
				}
				arrTMP_text[0].text = string.Empty;
				_anim = SetFontFormat(0, harm.Harm, isPlayer, DamageElement.None, harm.Critical, continuous, resist: false, inShield: true, inWeak: false);
			}
			else
			{
				string text2 = "-" + harm.Harm;
				arrTMP_text[0].text = text2;
				_anim = SetFontFormat(0, harm.Harm, isPlayer, DamageElement.None, harm.Critical, continuous, resist: false, inShield: false, inWeak: false);
			}
		}
		else
		{
			SetDamageOrder(harm);
			if (harm.ElementReactionType > 0)
			{
				if (_dc.IsInShieldPoint && attacker != null && attacker.BindChar != null)
				{
					int num = attacker.BindChar.Data.element_type.ToInt();
					float num2 = hitter.GetAttributeValue(DCombatDefine.resistTypes[num]);
					Texture texture2 = GLMisc.LoadUITexture(ABSORB_FONT, BUFF_TEXT);
					if (texture2 != null)
					{
						uiImage_buff.texture = texture2;
						GLMisc.SetActive(uiImage_buff.gameObject, in_enable: true);
					}
					if (num2 < 0f)
					{
						_anim = SetFontFormat(0, resisted: false, harm.Critical);
					}
					else
					{
						_anim = SetFontFormat(0, resisted: true, harm.Critical);
					}
					arrTMP_text[0].fontSize = 36f;
				}
				else
				{
					if (harm.IsWeak)
					{
						GLMisc.SetActive(uiTMP_weak.gameObject, in_enable: true);
					}
					else
					{
						GLMisc.SetActive(uiTMP_weak.gameObject, in_enable: false);
					}
					string text3 = harm.Harm.ToString();
					if (continuous)
					{
						arrTMP_text[0].text = "-" + text3;
					}
					else
					{
						arrTMP_text[0].text = text3;
					}
					_anim = SetFontFormat(0, (EnumBulletType)harm.ElementReactionType, harm.Critical, continuous, resist: false);
				}
			}
			else
			{
				_anim = DAMAGETEXT_ANIM_COMMON;
				if (_listElement.Count > 0)
				{
					if (_listElement.get_Item(0) == DamageElement.BuffThunder)
					{
						_from = true;
					}
					int elementHarm = GetElementHarm(harm, _listElement.get_Item(0));
					if (harm.IsWeak)
					{
						GLMisc.SetActive(uiTMP_weak.gameObject, in_enable: true);
					}
					else
					{
						GLMisc.SetActive(uiTMP_weak.gameObject, in_enable: false);
					}
					string text4 = elementHarm.ToString();
					if (continuous)
					{
						arrTMP_text[0].text = "-" + text4;
					}
					else
					{
						arrTMP_text[0].text = text4;
					}
					if (!_from && attacker != null)
					{
						_anim = SetFontFormat(0, elementHarm, isPlayer, _listElement.get_Item(0), GetElementCrit(harm, _listElement.get_Item(0)), continuous, resist: false, inShield: false, harm.IsWeak);
					}
					else
					{
						_anim = SetFontFormat(0, elementHarm, isPlayer, _listElement.get_Item(0), GetElementCrit(harm, _listElement.get_Item(0)), continuous, resist: false, inShield: false, harm.IsWeak);
					}
				}
			}
		}
		uiAnim.Play(_anim, PlayMode.StopAll);
		uiAnim.get_Item(_anim).speed = 1f;
		_hitPoint = hitPoint;
		SetPosition();
	}

	public void Init(DCombater attacker, DCombater hitter, Vector3 hitPoint, int harmValue, int specialType)
	{
		if (hitter != null)
		{
			_startTime = Time.realtimeSinceStartup;
			_dc = hitter;
			_from = false;
			_offsetPos = Vector3.zero;
			_canSpeedup = false;
			_isBuffText = false;
			_camera = MonoSingleton<GameMain>.Get().MainCamera;
			_specialType = specialType;
			arrTMP_text[0].text = harmValue.ToString();
			_anim = SetFontFormat(0, (EnumSpecialHarmType)specialType);
			uiAnim.Play(_anim, PlayMode.StopAll);
			uiAnim.get_Item(_anim).speed = 1f;
			_hitPoint = hitPoint;
			SetPosition();
		}
	}

	public void Init(DCombater dc, Vector3 hitPoint, GameData_Buff buff)
	{
		if (dc == null || buff == null)
		{
			return;
		}
		_startTime = Time.realtimeSinceStartup;
		_dc = dc;
		_offsetPos = Vector3.zero;
		_canSpeedup = false;
		_isBuffText = true;
		arrTrans_font[0].localScale = Vector3.one * normalScale;
		SetDamageTextScale();
		_hitPoint = hitPoint;
		_camera = MonoSingleton<GameMain>.Get().MainCamera;
		if (buff.ID == 6)
		{
			_TIME_SHOW_LENGTH = 4f;
			if (_objBreak != null)
			{
				GLMisc.SetActive(_objBreak, in_enable: true);
			}
			else
			{
				_objBreak = UnityEngine.Object.Instantiate(uiObj_break, uiTrans_widget.transform);
				if (_objBreak != null)
				{
					GLMisc.SetActive(_objBreak, in_enable: true);
					Misc.SetLayer(_objBreak, uiTrans_widget.gameObject.layer);
					_objBreak.transform.localPosition = Vector3.zero;
					_objBreak.transform.localScale = Vector3.one;
				}
			}
			SetPosition();
		}
		else if (buff.show == 1)
		{
			Texture texture = GLMisc.LoadUITexture(buff.font, BUFF_TEXT);
			if (texture != null)
			{
				GLMisc.SetActive(uiImage_buff.gameObject, in_enable: true);
				uiImage_buff.texture = texture;
			}
			uiImage_buff.transform.localScale = Vector3.one * elementSpriteScale;
			uiAnim.Play(DAMAGETEXT_ANIM_BUFF, PlayMode.StopAll);
			uiAnim.get_Item(DAMAGETEXT_ANIM_BUFF).speed = 1f;
			SetPosition();
		}
		else
		{
			Texture texture2 = GLMisc.LoadUITexture(buff.font, BUFF_TEXT);
			if (texture2 != null)
			{
				GLMisc.SetActive(uiImage_buff.gameObject, in_enable: true);
				uiImage_buff.texture = texture2;
			}
			uiImage_buff.transform.localScale = Vector3.one * elementSpriteScale;
			uiAnim.Play(DAMAGETEXT_ANIM_DEBUFF, PlayMode.StopAll);
			uiAnim.get_Item(DAMAGETEXT_ANIM_DEBUFF).speed = 1f;
			SetPosition();
		}
	}

	public bool SpeedUp()
	{
		if (_canSpeedup && Time.realtimeSinceStartup - _startTime <= _SPEEDUP_INTERVAL && !IsOver())
		{
			uiAnim.get_Item(_anim).speed = _SPEED_SCALE;
			return true;
		}
		return false;
	}

	public bool IsOver()
	{
		if (_startTime != 0f)
		{
			return Time.realtimeSinceStartup - _startTime > _TIME_SHOW_LENGTH;
		}
		return true;
	}

	public void SetDamageTextScale()
	{
		if (Singleton<GameSettingManager>.Get().DamageTextModel == 1)
		{
			float num = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_SETTING_DAMAGE_TEXT_SCALE);
			uiTrans_scale.localScale = Vector3.one * num;
		}
		else
		{
			uiTrans_scale.localScale = Vector3.one;
		}
	}

	public void SetBuffTextOffset(UIComponent_damageText offset_src)
	{
		if (!offset_src.IsOver() && Time.realtimeSinceStartup - offset_src.StartTime < 1f)
		{
			_offsetPos = _offsetPos + offset_src._offsetPos + new Vector3(10f, 50f, 0f);
			SetPosition();
		}
	}

	public void ResetPlayMode(UIComponent_damageText lastText, bool diff)
	{
		if (diff)
		{
			_offsetPos.x += lastText._offsetPos.x + _QUICK_PLAY_OFFSETX_DIFF;
		}
		else
		{
			_offsetPos = lastText._offsetPos + _QUICK_PLAY_OFFSET;
		}
		uiAnim.get_Item(_anim).speed = _SPEED_SCALE;
	}

	private void SetPosition()
	{
		if (_camera == null)
		{
			return;
		}
		Vector3 vector = _camera.WorldToViewportPoint(_hitPoint);
		VecInt2 screenSize = MonoSingleton<UIMgr>.Get().GetScreenSize();
		Vector3 localPosition = transform.localPosition;
		localPosition.x = (vector.x - 0.5f) * (float)screenSize.x;
		localPosition.y = (vector.y - 0.5f) * (float)screenSize.y;
		if (_specialType == 0)
		{
			localPosition += _offsetPos;
			transform.localPosition = localPosition;
			return;
		}
		if (_randomPos.x == 0f && _randomPos.y == 0f)
		{
			float num = 0f;
			float f = UnityEngine.Random.Range(0f, MathF.PI * 2f);
			float num2 = Mathf.Clamp((Mathf.Clamp(vector.z, UI_DIS_MIN, UI_DIS_MAX) - UI_DIS_MIN) / (UI_DIS_MAX - UI_DIS_MIN), UI_SCALE_MIN, UI_SCALE_MAX);
			if (_specialType == 1)
			{
				num = UnityEngine.Random.Range(specialWindRangeMin * num2, specialWindRangeMax * num2);
			}
			if (_specialType == 2)
			{
				num = UnityEngine.Random.Range(specialFireRangeMin * num2, specialFireRangeMax * num2);
			}
			if (_specialType == 3)
			{
				num = UnityEngine.Random.Range(specialThunderRangeMin * num2, specialThunderRangeMax * num2);
			}
			_randomPos = (x: num * Mathf.Cos(f), y: num * Mathf.Sin(f));
		}
		localPosition.x += _randomPos.x;
		localPosition.y += _randomPos.y;
		transform.localPosition = localPosition;
	}

	public new void Update()
	{
		if (!IsOver())
		{
			SetPosition();
		}
	}

	private string SetFontFormat(int index, long damage, bool self, DamageElement element, bool crit, bool continuous, bool resist, bool inShield, bool inWeak)
	{
		string dAMAGETEXT_ANIM_COMMON = DAMAGETEXT_ANIM_COMMON;
		DamageTextPallet damageTextPallet = colorPallet[0];
		Material material = mats[0];
		if (damage < 0)
		{
			arrTrans_font[index].localScale = Vector3.one * healScale;
			dAMAGETEXT_ANIM_COMMON = DAMAGETEXT_ANIM_HEAL;
			damageTextPallet = colorPallet[1];
			material = mats[1];
			if (crit)
			{
				arrTrans_font[index].localScale = Vector3.one * (healScale + criticalScaleAdd);
				dAMAGETEXT_ANIM_COMMON = DAMAGETEXT_ANIM_HEAL_CRIT;
			}
		}
		else if (damage == 0L)
		{
			arrTrans_font[index].localScale = Vector3.one * normalScale;
			dAMAGETEXT_ANIM_COMMON = DAMAGETEXT_ANIM_DODGE;
			damageTextPallet = colorPallet[2];
			material = mats[2];
		}
		else if (self)
		{
			if (crit)
			{
				arrTrans_font[index].localScale = Vector3.one * normalScale;
			}
			else
			{
				arrTrans_font[index].localScale = Vector3.one * hitScale;
			}
			dAMAGETEXT_ANIM_COMMON = DAMAGETEXT_ANIM_COMMON;
			if (inShield)
			{
				damageTextPallet = colorPallet[20];
				material = mats[20];
			}
			else
			{
				damageTextPallet = colorPallet[3];
				material = mats[3];
			}
		}
		else
		{
			dAMAGETEXT_ANIM_COMMON = ((!inWeak) ? DAMAGETEXT_ANIM_COMMON : DAMAGETEXT_ANIM_WEAK);
			switch (element)
			{
			case DamageElement.Ice:
				arrTrans_font[index].localScale = Vector3.one * elementScale;
				damageTextPallet = (resist ? colorPallet[12] : colorPallet[4]);
				material = (resist ? mats[12] : mats[4]);
				break;
			case DamageElement.Thunder:
			case DamageElement.BuffThunder:
				arrTrans_font[index].localScale = Vector3.one * elementScale;
				damageTextPallet = (resist ? colorPallet[13] : colorPallet[5]);
				material = (resist ? mats[13] : mats[5]);
				break;
			case DamageElement.Fire:
				arrTrans_font[index].localScale = Vector3.one * elementScale;
				damageTextPallet = (resist ? colorPallet[14] : colorPallet[6]);
				material = (resist ? mats[14] : mats[6]);
				break;
			case DamageElement.Wind:
				arrTrans_font[index].localScale = Vector3.one * elementScale;
				damageTextPallet = (resist ? colorPallet[15] : colorPallet[7]);
				material = (resist ? mats[15] : mats[7]);
				break;
			default:
				damageTextPallet = colorPallet[0];
				material = mats[0];
				break;
			}
			if (crit)
			{
				arrTrans_font[index].localScale = arrTrans_font[index].localScale + Vector3.one * criticalScaleAdd;
				dAMAGETEXT_ANIM_COMMON = ((!inWeak) ? DAMAGETEXT_ANIM_COMMON_CRIT : DAMAGETEXT_ANIM_WEAK_CRIT);
			}
			else if (continuous)
			{
				arrTrans_font[index].localScale = Vector3.one * continuousScale;
			}
		}
		arrTMP_text[index].colorGradient = new VertexGradient(damageTextPallet.gradientTop, damageTextPallet.gradientTop, damageTextPallet.gradientBottom, damageTextPallet.gradientBottom);
		arrTMP_text[index].color = damageTextPallet.color;
		arrTMP_text[index].fontSharedMaterial = material;
		uiTMP_weak.colorGradient = new VertexGradient(damageTextPallet.gradientTop, damageTextPallet.gradientTop, damageTextPallet.gradientBottom, damageTextPallet.gradientBottom);
		uiTMP_weak.color = damageTextPallet.color;
		uiTMP_weak.fontSharedMaterial = material;
		return dAMAGETEXT_ANIM_COMMON;
	}

	private string SetFontFormat(int index, bool resisted, bool crit)
	{
		string result = DAMAGETEXT_ANIM_ELEMENT_REACTION;
		arrTrans_font[index].localScale = Vector3.one * normalScale;
		if (resisted)
		{
			arrTMP_text[index].colorGradient = new VertexGradient(CommonColor.C_DamageDown);
			arrTMP_text[index].color = CommonColor.C_FFFFFF;
			arrTMP_text[index].fontSharedMaterial = mats[0];
		}
		else
		{
			arrTMP_text[index].colorGradient = new VertexGradient(CommonColor.C_DamageUp);
			arrTMP_text[index].color = CommonColor.C_FFFFFF;
			arrTMP_text[index].fontSharedMaterial = mats[0];
		}
		if (crit)
		{
			result = DAMAGETEXT_ANIM_COMMON_CRIT;
		}
		return result;
	}

	private string SetFontFormat(int index, EnumBulletType element, bool crit, bool continuous, bool resist)
	{
		string result = DAMAGETEXT_ANIM_COMMON;
		DamageTextPallet damageTextPallet = colorPallet[0];
		Material fontSharedMaterial = mats[0];
		switch (element)
		{
		case EnumBulletType.Element_Ice:
			arrTrans_font[index].localScale = Vector3.one * elementScale;
			damageTextPallet = (resist ? colorPallet[12] : colorPallet[4]);
			fontSharedMaterial = (resist ? mats[12] : mats[4]);
			break;
		case EnumBulletType.Element_Thunder:
			arrTrans_font[index].localScale = Vector3.one * elementScale;
			damageTextPallet = (resist ? colorPallet[13] : colorPallet[5]);
			fontSharedMaterial = (resist ? mats[13] : mats[5]);
			break;
		case EnumBulletType.Element_Fire:
			arrTrans_font[index].localScale = Vector3.one * elementScale;
			damageTextPallet = (resist ? colorPallet[14] : colorPallet[6]);
			fontSharedMaterial = (resist ? mats[14] : mats[6]);
			break;
		case EnumBulletType.Element_Wind:
			arrTrans_font[index].localScale = Vector3.one * elementScale;
			damageTextPallet = (resist ? colorPallet[15] : colorPallet[7]);
			fontSharedMaterial = (resist ? mats[15] : mats[7]);
			break;
		case EnumBulletType.Normal:
			result = DAMAGETEXT_ANIM_COMMON;
			arrTrans_font[index].localScale = Vector3.one * elementReactionScale;
			break;
		default:
			result = DAMAGETEXT_ANIM_ELEMENT_REACTION;
			switch (element)
			{
			case EnumBulletType.ElementReaction_FireIce:
			case EnumBulletType.ElementReaction_ThunderIce:
			case EnumBulletType.ElementReaction_IceIce:
			case EnumBulletType.ElementReaction_IceWind:
			case EnumBulletType.ElementReaction_WindIce:
				damageTextPallet = (resist ? colorPallet[16] : colorPallet[8]);
				fontSharedMaterial = (resist ? mats[16] : mats[8]);
				break;
			case EnumBulletType.ElementReaction_FireThunder:
			case EnumBulletType.ElementReaction_ThunderThunder:
			case EnumBulletType.ElementReaction_ThunderWind:
			case EnumBulletType.ElementReaction_IceThunder:
			case EnumBulletType.ElementReaction_WindThunder:
				damageTextPallet = (resist ? colorPallet[17] : colorPallet[9]);
				fontSharedMaterial = (resist ? mats[17] : mats[9]);
				break;
			case EnumBulletType.ElementReaction_FireFire:
			case EnumBulletType.ElementReaction_FireWind:
			case EnumBulletType.ElementReaction_ThunderFire:
			case EnumBulletType.ElementReaction_IceFire:
			case EnumBulletType.ElementReaction_WindFire:
				damageTextPallet = (resist ? colorPallet[18] : colorPallet[10]);
				fontSharedMaterial = (resist ? mats[18] : mats[10]);
				break;
			default:
				damageTextPallet = (resist ? colorPallet[19] : colorPallet[11]);
				fontSharedMaterial = (resist ? mats[19] : mats[11]);
				break;
			}
			arrTrans_font[index].localScale = Vector3.one * elementReactionScale;
			break;
		}
		arrTMP_text[index].colorGradient = new VertexGradient(damageTextPallet.gradientTop, damageTextPallet.gradientTop, damageTextPallet.gradientBottom, damageTextPallet.gradientBottom);
		arrTMP_text[index].color = damageTextPallet.color;
		arrTMP_text[index].fontSharedMaterial = fontSharedMaterial;
		uiTMP_weak.colorGradient = new VertexGradient(damageTextPallet.gradientTop, damageTextPallet.gradientTop, damageTextPallet.gradientBottom, damageTextPallet.gradientBottom);
		uiTMP_weak.color = damageTextPallet.color;
		uiTMP_weak.fontSharedMaterial = fontSharedMaterial;
		if (crit)
		{
			arrTrans_font[index].localScale = arrTrans_font[index].localScale + Vector3.one * criticalScaleAdd;
			result = DAMAGETEXT_ANIM_COMMON_CRIT;
		}
		else if (continuous)
		{
			arrTrans_font[index].localScale = Vector3.one * continuousScale;
		}
		return result;
	}

	private string SetFontFormat(int index, EnumSpecialHarmType specialType)
	{
		string result = DAMAGETEXT_ANIM_COMMON;
		DamageTextPallet damageTextPallet = colorPallet[0];
		Material fontSharedMaterial = mats[0];
		switch (specialType)
		{
		case EnumSpecialHarmType.FireLead:
			arrTrans_font[index].localScale = Vector3.one * elementScale;
			damageTextPallet = colorPallet[6];
			fontSharedMaterial = mats[6];
			result = DAMAGETEXT_ANIM_FIRELEAD;
			break;
		case EnumSpecialHarmType.ThunderLead:
			arrTrans_font[index].localScale = Vector3.one * elementScale;
			damageTextPallet = colorPallet[5];
			fontSharedMaterial = mats[5];
			result = DAMAGETEXT_ANIM_THUNDERLEAD;
			break;
		case EnumSpecialHarmType.WindLead:
			arrTrans_font[index].localScale = Vector3.one * elementScale;
			damageTextPallet = colorPallet[7];
			fontSharedMaterial = mats[7];
			result = DAMAGETEXT_ANIM_WINDLEAD;
			break;
		}
		arrTMP_text[index].colorGradient = new VertexGradient(damageTextPallet.gradientTop, damageTextPallet.gradientTop, damageTextPallet.gradientBottom, damageTextPallet.gradientBottom);
		arrTMP_text[index].color = damageTextPallet.color;
		arrTMP_text[index].fontSharedMaterial = fontSharedMaterial;
		return result;
	}

	private void SetDamageOrder(HarmValue harm)
	{
		_listElement.Clear();
		for (int i = 0; i < 6; i++)
		{
			DamageElement damageElement = (DamageElement)i;
			if (GetElementHarm(harm, damageElement) != 0)
			{
				_listElement.Add(damageElement);
			}
		}
	}

	private int GetElementHarm(HarmValue harm, DamageElement element)
	{
		int x = 0;
		switch (element)
		{
		case DamageElement.Physic:
			x = harm.Physic;
			break;
		case DamageElement.Fire:
			x = harm.Fire;
			break;
		case DamageElement.Ice:
			x = harm.Ice;
			break;
		case DamageElement.Thunder:
			x = harm.Thunder;
			break;
		case DamageElement.Wind:
			x = harm.Wind;
			break;
		case DamageElement.BuffThunder:
			x = harm.BuffThunder;
			break;
		}
		return x.Multi(harm.BuffBonus);
	}

	private bool GetElementCrit(HarmValue harm, DamageElement element)
	{
		bool result = false;
		switch (element)
		{
		case DamageElement.Physic:
			result = harm.PhysicCritical;
			break;
		case DamageElement.Fire:
			result = harm.FireCritical;
			break;
		case DamageElement.Ice:
			result = harm.IceCritical;
			break;
		case DamageElement.Thunder:
			result = harm.ThunderCritical;
			break;
		case DamageElement.Wind:
			result = harm.WindCritical;
			break;
		case DamageElement.BuffThunder:
			result = false;
			break;
		}
		return result;
	}

	private string GetElementReactionDesc(EnumBulletType type)
	{
		string result = string.Empty;
		switch (type)
		{
		case EnumBulletType.ElementReaction_FireFire:
			result = "ER_FireFire";
			break;
		case EnumBulletType.ElementReaction_FireThunder:
			result = "ER_FireThunder";
			break;
		case EnumBulletType.ElementReaction_FireIce:
			result = "ER_FireIce";
			break;
		case EnumBulletType.ElementReaction_FireWind:
		case EnumBulletType.ElementReaction_WindFire:
			result = "ER_FireWind";
			break;
		case EnumBulletType.ElementReaction_ThunderFire:
			result = "ER_ThunderFire";
			break;
		case EnumBulletType.ElementReaction_ThunderThunder:
			result = "ER_ThunderThunder";
			break;
		case EnumBulletType.ElementReaction_ThunderIce:
			result = "ER_ThunderIce";
			break;
		case EnumBulletType.ElementReaction_ThunderWind:
		case EnumBulletType.ElementReaction_WindThunder:
			result = "ER_ThunderWind";
			break;
		case EnumBulletType.ElementReaction_IceFire:
			result = "ER_IceFire";
			break;
		case EnumBulletType.ElementReaction_IceThunder:
			result = "ER_IceThunder";
			break;
		case EnumBulletType.ElementReaction_IceIce:
			result = "ER_IceIce";
			break;
		case EnumBulletType.ElementReaction_IceWind:
		case EnumBulletType.ElementReaction_WindIce:
			result = "ER_IceWind";
			break;
		case EnumBulletType.ElementReaction_WindWind:
			result = "ER_WindWind";
			break;
		}
		return result;
	}

	private Texture GetWeakBg(DamageElement damageElement)
	{
		int num = 0;
		switch (damageElement)
		{
		case DamageElement.Fire:
			num = 1;
			break;
		case DamageElement.Thunder:
		case DamageElement.BuffThunder:
			num = 2;
			break;
		case DamageElement.Ice:
			num = 3;
			break;
		case DamageElement.Wind:
			num = 4;
			break;
		}
		if (num > 0)
		{
			return GLMisc.LoadUITexture($"{WEAK_BG}{num}", DAMAGETEXT_PATH);
		}
		return null;
	}

	private Texture GetWeakBg(EnumBulletType bulletType)
	{
		int num = 0;
		switch (bulletType)
		{
		case EnumBulletType.Element_Fire:
			num = 1;
			break;
		case EnumBulletType.Element_Thunder:
			num = 2;
			break;
		case EnumBulletType.Element_Ice:
			num = 3;
			break;
		case EnumBulletType.Element_Wind:
			num = 4;
			break;
		}
		if (num > 0)
		{
			return GLMisc.LoadUITexture($"{WEAK_BG}{num}", DAMAGETEXT_PATH);
		}
		return null;
	}
}
