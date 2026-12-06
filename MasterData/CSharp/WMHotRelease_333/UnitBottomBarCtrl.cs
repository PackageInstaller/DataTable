using System.Runtime.CompilerServices;
using Cinemachine;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class UnitBottomBarCtrl : HotBehaviour
{
	public enum StatusCountType
	{
		Add,
		Del
	}

	public GameObject bloodContent;

	public Transform signAnchor;

	public Transform bottomBarAnchor;

	public Image HPImg;

	public Image VirtualHPImg;

	public Image ArmorImg;

	public Image VirtualArmorImg;

	public Text textName;

	public GameObject attackSign;

	public Transform cannotBeAttackedSign;

	public Transform RepairSign;

	public RectTransform dangerousSign;

	public RectTransform deadSign;

	public GameObject warningAlert;

	private Camera _mapCamera;

	private Camera _uiCamera;

	private BaseUnitCtrl _unit;

	private Sequence _realHPSq;

	private Sequence _realArmorSq;

	private bool _hasLoadRepairSign;

	private RectTransform _parent;

	private const float STANDARD_FOV = 22f;

	private const float STANDARD_DISTANCE = 17.3954f;

	private const float STANDARD_RATIO = 0.5625f;

	private float _cameraY;

	private float _cameraZ;

	private float _fov;

	private float _standardDistansSq;

	private bool _hasWeaknessSign;

	private GameObject _attackSignForSuperbig;

	private GameObject _weaknessSignForSuperbig;

	private bool _useBitBar;

	private RectTransform _rectTransform;

	private bool _isAttackSignShow;

	private Vector3 _hitGridPos;

	private Vector3 _dangerSignOriginPos;

	private bool _dangerIsShow;

	private bool _deadSignIsShow;

	private Transform _bigUnitDangerAnchor;

	private bool _contentIsShow;

	public Transform PositiveStatus;

	public Transform NoPositiveStatus;

	private int _positiveStatusCount;

	private int _noPositiveStatusCount;

	public bool IsBuffUP
	{
		[CompilerGenerated]
		get
		{
			return _positiveStatusCount > 0;
		}
	}

	public bool IsBuffDown
	{
		[CompilerGenerated]
		get
		{
			return _noPositiveStatusCount > 0;
		}
	}

	public static UnitBottomBarCtrl Create(Transform parent, BaseUnitCtrl unit)
	{
		Transform transform;
		if (UnitForcesManager.Inst.IsPlayerFriend(unit.model.unitForce))
		{
			transform = Common.AddChild(parent, "UIPrefabsInMap/InMap/UnitBottomBar");
		}
		else
		{
			transform = ((!UseBigBar(unit)) ? Common.AddChild(parent, "UIPrefabsInMap/InMap/UnitBottomBarEnemy") : Common.AddChild(parent, "UIPrefabsInMap/InMap/UnitBottomBarBoss"));
		}
		UnitBottomBarCtrl hotComponent = transform.gameObject.GetHotComponent<UnitBottomBarCtrl>();
		hotComponent.Init(unit);
		return hotComponent;
	}

	private static bool UseBigBar(BaseUnitCtrl unit)
	{
		return unit.model.isBoss && unit.view.size.x > 1;
	}

	private void Init(BaseUnitCtrl unit)
	{
		_rectTransform = (RectTransform)transform;
		_rectTransform.localScale = Vector3.one;
		textName.gameObject.SetActive(value: false);
		_mapCamera = UIRootCtrl.inst.defaultCamera;
		_uiCamera = UIRootCtrl.inst.uiCamera;
		_cameraY = _mapCamera.transform.position.y;
		_cameraZ = _mapCamera.transform.position.z;
		_standardDistansSq = 302.5999f;
		_fov = _mapCamera.fieldOfView;
		_unit = unit;
		_useBitBar = UseBigBar(unit);
		if ((int)_unit.model.MaxArmor > 0)
		{
			ArmorImg.gameObject.SetActive(value: true);
		}
		textName.text = unit.model.Name;
		SetHpRatio((float)(int)unit.model.Hp / (float)(int)unit.model.MaxHp);
		float armorRatio = 0f;
		if ((int)unit.model.MaxArmor > 0)
		{
			armorRatio = (float)(int)unit.model.Armor / (float)(int)unit.model.MaxArmor;
		}
		SetArmorRatio(armorRatio);
		_parent = transform.parent.GetComponent<RectTransform>();
		UpdatePosition(null);
		_hasWeaknessSign = _unit.model.isSupBigUnit;
		if (_hasWeaknessSign)
		{
			_attackSignForSuperbig = Common.AddChild(attackSign.transform, "Effect/UIEffect/Aim_normal").gameObject;
			_weaknessSignForSuperbig = Common.AddChild(attackSign.transform, "Effect/UIEffect/Aim_weak").gameObject;
			_attackSignForSuperbig.SetActive(value: false);
			_weaknessSignForSuperbig.SetActive(value: false);
		}
		else
		{
			Common.AddChild(attackSign.transform, "Effect/UIEffect/Aim_normal");
			attackSign.SetActive(value: false);
		}
		if (unit.model.isBlock)
		{
			gameObject.GetComponentInChildren<CanvasGroup>().alpha = 0f;
		}
		ShowStatus();
		RecordDangerSignOriginPos();
	}

	private void OnEnable()
	{
		CinemachineCore.CameraUpdatedEvent.AddListener(UpdatePosition);
		BattleEventSystem.Inst.AddEventListener(63, OnClickIssueSkill, this);
	}

	private void OnDisable()
	{
		CinemachineCore.CameraUpdatedEvent.RemoveListener(UpdatePosition);
		BattleEventSystem.Inst.RemoveEventListener(63, OnClickIssueSkill, this);
	}

	private void OnClickIssueSkill(int id, IParam param)
	{
		ShowDeadSign(show: false);
	}

	public void RefreshArmorAndHpBar()
	{
		SetHpRatio((float)(int)_unit.model.Hp / (float)(int)_unit.model.MaxHp);
		float armorRatio = 0f;
		if ((int)_unit.model.MaxArmor > 0)
		{
			armorRatio = (float)(int)_unit.model.Armor / (float)(int)_unit.model.MaxArmor;
		}
		SetArmorRatio(armorRatio);
	}

	public void SetHpRatio(float hpRatio)
	{
		if (_realHPSq != null)
		{
			_realHPSq.Kill();
		}
		if (_useBitBar)
		{
			hpRatio = Mathf.Min(hpRatio, 1f);
			HPImg.transform.localScale = new Vector3(hpRatio, 1f, 1f);
			VirtualHPImg.transform.localScale = new Vector3(hpRatio, 1f, 1f);
		}
		else
		{
			HPImg.fillAmount = hpRatio;
			VirtualHPImg.fillAmount = hpRatio;
		}
	}

	public void SetArmorRatio(float hpRatio)
	{
		if (_realArmorSq != null)
		{
			_realArmorSq.Kill();
		}
		if ((int)_unit.model.MaxArmor == 0)
		{
			hpRatio = 0f;
		}
		if (_useBitBar)
		{
			hpRatio = Mathf.Min(hpRatio, 1f);
			ArmorImg.transform.localScale = new Vector3(hpRatio, 1f, 1f);
			VirtualArmorImg.transform.localScale = new Vector3(hpRatio, 1f, 1f);
		}
		else
		{
			ArmorImg.fillAmount = hpRatio;
			VirtualArmorImg.fillAmount = hpRatio;
		}
	}

	public void ShowHpAnimation(float virtualHpRatio, bool isRepair)
	{
		if (_useBitBar)
		{
			virtualHpRatio = Mathf.Min(virtualHpRatio, 1f);
			VirtualHPImg.transform.localScale = new Vector3(virtualHpRatio, 1f, 1f);
		}
		else
		{
			VirtualHPImg.fillAmount = virtualHpRatio;
		}
		VirtualHPImg.gameObject.SetActive(value: true);
		if (_realHPSq != null)
		{
			_realHPSq.Kill();
		}
		Image target = ((!(VirtualHPImg.fillAmount > HPImg.fillAmount)) ? HPImg : VirtualHPImg);
		_realHPSq = DOTween.Sequence();
		_realHPSq.Append(target.DOFade(0f, 1f));
		_realHPSq.Append(target.DOFade(1f, 1f));
		_realHPSq.SetLoops(-1);
	}

	public void ShowArmorAnimation(float virtualArmorRatio, bool isRepair)
	{
		if ((int)_unit.model.MaxArmor != 0)
		{
			if (_useBitBar)
			{
				virtualArmorRatio = Mathf.Min(virtualArmorRatio, 1f);
				VirtualArmorImg.transform.localScale = new Vector3(virtualArmorRatio, 1f, 1f);
			}
			else
			{
				VirtualArmorImg.fillAmount = virtualArmorRatio;
			}
			VirtualArmorImg.gameObject.SetActive(value: true);
			if (_realArmorSq != null)
			{
				_realArmorSq.Kill();
			}
			Image target = ((!(VirtualArmorImg.fillAmount > ArmorImg.fillAmount)) ? ArmorImg : VirtualArmorImg);
			_realArmorSq = DOTween.Sequence();
			_realArmorSq.Append(target.DOFade(0f, 1f));
			_realArmorSq.Append(target.DOFade(1f, 1f));
			_realArmorSq.SetLoops(-1);
		}
	}

	public void HideVirtualAnimation()
	{
		if (_realHPSq != null)
		{
			_realHPSq.Kill();
			_realHPSq = null;
			VirtualHPImg.DOFade(1f, 0f);
			VirtualHPImg.gameObject.SetActive(value: false);
			HPImg.DOFade(1f, 0f);
		}
		if ((int)_unit.model.MaxArmor != 0 && _realArmorSq != null)
		{
			_realArmorSq.Kill();
			_realArmorSq = null;
			VirtualArmorImg.DOFade(1f, 0f);
			VirtualArmorImg.gameObject.SetActive(value: false);
			ArmorImg.DOFade(1f, 0f);
		}
	}

	private void UpdatePosition(CinemachineBrain cine)
	{
		Vector3 vector = RectTransformUtility.WorldToScreenPoint(_mapCamera, _unit.view.bloodAnchor.position);
		Vector2 localPoint = Vector2.zero;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(_parent, vector, _uiCamera, out localPoint);
		bottomBarAnchor.localPosition = localPoint;
		UpdateScale();
		if (_isAttackSignShow)
		{
			UpdateAttackSignPos();
		}
	}

	private void UpdateAttackSignPos()
	{
		Vector3 vector = RectTransformUtility.WorldToScreenPoint(_mapCamera, _hitGridPos);
		Vector2 localPoint = Vector2.zero;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(_parent, vector, _uiCamera, out localPoint);
		signAnchor.localPosition = localPoint;
	}

	private void UpdateScale()
	{
		float num = Vector3.Distance(_unit.transform.position, GameCamera.inst.position);
		float num2 = (float)Screen.height / (float)Screen.width;
		if (num2 < 0.5625f)
		{
			num2 = 0.5625f;
		}
		float fov = GameCamera.inst.fov;
		Vector3 localScale = 17.3954f / num * (num2 / 0.5625f) * (22f / fov) * Vector3.one;
		if (_useBitBar)
		{
			localScale *= 1.5f;
		}
		bottomBarAnchor.localScale = localScale;
		if (_isAttackSignShow)
		{
			signAnchor.localScale = localScale;
		}
		if (!_contentIsShow && _dangerIsShow)
		{
			dangerousSign.anchoredPosition3D = _dangerSignOriginPos + Define.NEGATIVE_HIDE_POS / localScale.x;
		}
		if (!_contentIsShow && _deadSignIsShow)
		{
			deadSign.anchoredPosition3D = _dangerSignOriginPos + Define.NEGATIVE_HIDE_POS / localScale.x;
		}
	}

	public void ShowAttackSign(bool repair, Vector3 gridPos)
	{
		_hitGridPos = gridPos;
		_isAttackSignShow = true;
		if (repair)
		{
			if (!_hasLoadRepairSign)
			{
				_hasLoadRepairSign = true;
				Common.AddChild(RepairSign, "Effect/UIEffect/quan_miaozhun_1");
			}
			RepairSign.localScale = Vector3.one;
		}
		else if (_hasWeaknessSign)
		{
			GridVector pos = MapGridLayout.inst.ToGridPos(gridPos);
			bool flag = _unit.model.IsWeaknessPoint(pos);
			_weaknessSignForSuperbig.SetActive(flag);
			_attackSignForSuperbig.SetActive(!flag);
		}
		else
		{
			attackSign.SetActive(value: true);
		}
	}

	public void ShowCannotBeAttackedSign()
	{
		cannotBeAttackedSign.localScale = Vector3.one;
	}

	public void HideCannotBeAttackedSign()
	{
		cannotBeAttackedSign.localScale = Vector3.zero;
	}

	public void SetDangerousSign(bool show)
	{
		if (dangerousSign == null)
		{
			_dangerIsShow = false;
			return;
		}
		_dangerIsShow = show;
		dangerousSign.anchoredPosition3D = _dangerSignOriginPos;
		dangerousSign.localScale = ((!show) ? Vector3.zero : Vector3.one);
	}

	public void ShowDeadSign(bool show)
	{
		if (show)
		{
			if (_dangerIsShow)
			{
				dangerousSign.localScale = Vector3.zero;
			}
		}
		else if (_dangerIsShow)
		{
			SetDangerousSign(show: true);
		}
		if (deadSign != null)
		{
			_deadSignIsShow = show;
			deadSign.anchoredPosition3D = _dangerSignOriginPos;
			deadSign.localScale = ((!show) ? Vector3.zero : Vector3.one);
		}
	}

	private void RecordDangerSignOriginPos()
	{
		if (!(dangerousSign == null))
		{
			_dangerSignOriginPos = dangerousSign.anchoredPosition3D;
			if (_unit.model.isBigUnit)
			{
				_bigUnitDangerAnchor = dangerousSign.parent;
				_bigUnitDangerAnchor.localPosition = Define.BigUnitDangerRightOffset;
			}
		}
	}

	public void HideAttackSign()
	{
		_isAttackSignShow = false;
		RepairSign.localScale = Vector3.zero;
		if (_hasWeaknessSign)
		{
			_weaknessSignForSuperbig.SetActive(value: false);
			_attackSignForSuperbig.SetActive(value: false);
		}
		else
		{
			attackSign.SetActive(value: false);
		}
	}

	public void ShowSelfSkillSign(bool show)
	{
	}

	public void SetContentState(bool show)
	{
		_contentIsShow = show;
		if (show)
		{
			bloodContent.transform.localPosition = Vector3.zero;
			if (dangerousSign != null)
			{
				dangerousSign.anchoredPosition3D = _dangerSignOriginPos;
			}
		}
		else
		{
			bloodContent.transform.localPosition = Define.HIDE_POS;
			HideVirtualAnimation();
		}
	}

	public bool GetContentState()
	{
		return _contentIsShow;
	}

	private void ShowStatus()
	{
		PositiveStatus.localScale = ((!IsBuffUP) ? Vector3.zero : Vector3.one);
		NoPositiveStatus.localScale = ((!IsBuffDown) ? Vector3.zero : Vector3.one);
	}

	public void AddOrDelStatusCount(bool IsPositive, int number, StatusCountType countType)
	{
		if (IsPositive)
		{
			if (countType == StatusCountType.Add)
			{
				_positiveStatusCount += number;
			}
			else
			{
				_positiveStatusCount -= number;
			}
		}
		else if (countType == StatusCountType.Add)
		{
			_noPositiveStatusCount += number;
		}
		else
		{
			_noPositiveStatusCount -= number;
		}
		ShowStatus();
	}

	public void ShowWarningAlert()
	{
		warningAlert.SetActive(value: true);
		WMTimer.Delay(Define.WarningAlertShowTime, () =>
		{
			warningAlert.SetActive(value: false);
		});
	}

	public void OnDead()
	{
		gameObject.SetActive(value: false);
	}

	public void UndoDead()
	{
		gameObject.SetActive(value: true);
		SetContentState(show: true);
		SetDangerousSign(show: false);
		ShowDeadSign(show: false);
	}
}
