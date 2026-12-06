using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cinemachine;
using UnityEngine;
using UnityEngine.UI;

public class DamageValueCtrl : HotBehaviour
{
	private bool _isHide = true;

	private Camera _BFCamera;

	private Camera _UICamera;

	private Animator _anim;

	private RectTransform _rectTransform;

	private RectTransform _parent;

	private TextSizeScaler _textSizeScaler;

	private bool _isImgTip;

	private Transform _unitTransform;

	public Transform content;

	public Text txtTip;

	public Text txtMiss;

	public GameObject tipImg;

	public Text tipText;

	public GameObject anchorForRandomPos;

	public float randomXOffset = 30f;

	public float randomYOffset = 30f;

	public static Vector3 DAMAGE_SCALE_NORMAL = new Vector3(0.4f, 0.4f, 0.4f);

	public static Vector3 DAMAGE_SCALE_SINGLE = Vector3.one;

	private const float STANDARD_RATIO = 1f;

	private const float STANDARD_DISTANCE = 10f;

	private const float STANDARD_FOV = 40f;

	private bool _isCombo;

	private DamageValueAnimType _damageValueAnimType;

	private DamageType _damageType;

	private bool _imgShow;

	private static Dictionary<DamageValueAnimType, string> type2StrCache;

	private static Dictionary<int, float> _damageValueTypeRange;

	public bool isImgTip
	{
		[CompilerGenerated]
		get
		{
			return _isImgTip;
		}
	}

	public void Init()
	{
		_BFCamera = BaseBattleScene.inst.cameraCtrl.camera3D;
		_UICamera = UIRootCtrl.inst.uiCamera;
		_rectTransform = transform as RectTransform;
		_anim = GetComponent<Animator>();
		_parent = transform.parent.GetComponent<RectTransform>();
		_textSizeScaler = GetComponent<TextSizeScaler>();
	}

	private void OnEnable()
	{
		CinemachineCore.CameraUpdatedEvent.AddListener(UpdatePosition);
	}

	private void OnDisable()
	{
		CinemachineCore.CameraUpdatedEvent.RemoveListener(UpdatePosition);
	}

	private void InitWhenShow(Transform unitTS)
	{
		_unitTransform = unitTS;
		anchorForRandomPos.transform.localPosition = Vector3.zero;
	}

	public void Show(BaseUnitModel unitModel, Transform unitTs, int val, bool isCombo, DamageValueAnimType damageValueAnimType, DamageType damageType, bool isImmune, DamageFireCtrlType IsFireCtrlDodge)
	{
		_isImgTip = false;
		_isCombo = isCombo;
		_damageValueAnimType = damageValueAnimType;
		_damageType = damageType;
		InitWhenShow(unitTs);
		if (isImmune)
		{
			ShowImgTip(unitTs, ImgTipType.Immune, SkillStatusInfo.NormalColor);
		}
		else if (IsFireCtrlDodge == DamageFireCtrlType.Miss)
		{
			txtMiss.text = "Miss";
		}
		else if (val == 0)
		{
			ShowImgTip(unitTs, ImgTipType.Shanbi, SkillStatusInfo.NormalColor);
		}
		else if (Mathf.Abs(val) == 1)
		{
			int num = 1;
			if (unitModel.blockForceDead)
			{
				num += (int)unitModel.Hp;
			}
			txtTip.text = (-num).ToString();
			_damageValueAnimType = DamageValueAnimType.InteractNum;
		}
		else
		{
			txtTip.text = Mathf.Abs(val).ToString();
		}
	}

	public void ShowGreenNum(Transform unitTs, int val, DamageValueAnimType damageValueAnimTyp)
	{
		_isImgTip = false;
		InitWhenShow(unitTs);
		_damageValueAnimType = damageValueAnimTyp;
		_damageType = DamageType.None;
		txtTip.text = "+" + val;
	}

	public void ShowImgTip(Transform unitTs, ImgTipType imgTipType, Color color)
	{
		ShowImgTipInternal(unitTs, HotBehaviour.LANG(Define.imgTipType2LanguageId.get_Item(imgTipType)), color);
	}

	public void ShowImgTip(Transform unitTs, string tip, Color color)
	{
		ShowImgTipInternal(unitTs, tip, color);
	}

	private void ShowImgTipInternal(Transform unitTs, string tip, Color color)
	{
		_isImgTip = true;
		_isCombo = false;
		tipImg.SetActive(value: true);
		tipText.text = tip;
		tipText.color = color;
		_textSizeScaler.FontAreaChangesWidth();
		InitWhenShow(unitTs);
		_imgShow = true;
		_damageType = DamageType.None;
	}

	public Vector2 BeginShow(Vector2 lastPos)
	{
		_isHide = false;
		Vector2 vector;
		if (_isCombo)
		{
			vector = new Vector3(UnityEngine.Random.Range(0f - randomXOffset, randomXOffset), UnityEngine.Random.Range(0f, randomYOffset * 2f), 0f);
			if (Mathf.Abs(lastPos.y - vector.y) < randomYOffset * 2f)
			{
				vector.y += lastPos.y + randomYOffset * 2f;
			}
			anchorForRandomPos.transform.localPosition = vector;
			content.localScale = DAMAGE_SCALE_NORMAL;
		}
		else
		{
			anchorForRandomPos.transform.localPosition = Vector3.zero;
			content.localScale = DAMAGE_SCALE_SINGLE;
			vector = Vector2.zero;
		}
		ProcessTween();
		return vector;
	}

	private void UpdatePosition(CinemachineBrain cine)
	{
		if (!_isHide && (bool)_BFCamera && !(_unitTransform == null))
		{
			Vector3 position = _unitTransform.position;
			Vector3 vector = RectTransformUtility.WorldToScreenPoint(_BFCamera, position);
			Vector2 localPoint = Vector2.zero;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(_parent, vector, _UICamera, out localPoint);
			_rectTransform.localPosition = localPoint;
			UpdateScale();
		}
	}

	private void UpdateScale()
	{
		float num = Vector3.Distance(_unitTransform.position, GameCamera.inst.position);
		float num2 = (float)Screen.height / (float)Screen.width;
		if (num2 < 1f)
		{
			num2 = 1f;
		}
		float fov = GameCamera.inst.fov;
		float num3 = 10f / num * (num2 / 1f) * (40f / fov);
		if (_imgShow)
		{
			num3 = Mathf.Max(1f, num3);
		}
		transform.localScale = num3 * Vector3.one;
	}

	private void ProcessTween()
	{
		_anim.Play(GetStrByAnimType(_damageValueAnimType), 0, 0f);
		WMTimer.Delay(2f, RecycleTipGO);
	}

	private string GetStrByAnimType(DamageValueAnimType type)
	{
		if (type2StrCache == null)
		{
			type2StrCache = new Dictionary<DamageValueAnimType, string>();
			foreach (DamageValueAnimType value in Enum.GetValues(typeof(DamageValueAnimType)))
			{
				type2StrCache.Add(value, value.ToString());
			}
		}
		return type2StrCache.get_Item(type);
	}

	public void RefreshUIEditorTest(Transform unitTs, string val)
	{
		txtMiss.text = val;
		InitWhenShow(unitTs);
		_isCombo = false;
		BeginShow(Vector2.zero);
	}

	private void HideImgTip()
	{
		if (_imgShow)
		{
			_imgShow = false;
			tipImg.SetActive(value: false);
		}
	}

	private void HideTextTip()
	{
		txtMiss.text = string.Empty;
		txtTip.text = string.Empty;
	}

	private void RecycleTipGO()
	{
		HideTextTip();
		HideImgTip();
		_isHide = true;
		_isCombo = false;
		BFTipValuePool.RecycleValueTip(this);
	}

	public static DamageValueAnimType GetDamageValueAnimType(float damage, int weaponForce, float forcePercet)
	{
		forcePercet = Mathf.Min(forcePercet, 100f) / 100f;
		float num = damage * 1f / ((float)weaponForce * forcePercet) * 100f;
		if (num < GetDamageValueType(1))
		{
			return DamageValueAnimType.ResistNum;
		}
		if (num < GetDamageValueType(2))
		{
			return DamageValueAnimType.DamageNum;
		}
		if (num < GetDamageValueType(3))
		{
			return DamageValueAnimType.EffectiveNum;
		}
		return DamageValueAnimType.EnhanceNum;
	}

	private static float GetDamageValueType(int id)
	{
		if (_damageValueTypeRange == null)
		{
			_damageValueTypeRange = new Dictionary<int, float>();
			IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> dicDamageValueType = LogicCache.DicDamageValueType;
			_damageValueTypeRange.Add(1, float.Parse(dicDamageValueType.get_Item("1").get_Item("value")));
			_damageValueTypeRange.Add(2, float.Parse(dicDamageValueType.get_Item("2").get_Item("value")));
			_damageValueTypeRange.Add(3, float.Parse(dicDamageValueType.get_Item("3").get_Item("value")));
		}
		return _damageValueTypeRange.get_Item(id);
	}
}
