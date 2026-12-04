using System;
using CustomGamePlay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class DirectionGuideItem : MonoBehaviour
{
	[Header("图标Trans")]
	public Transform IconTrans;

	[Header("导航图标")]
	public Image IconImage;

	[Header("导航图标2(可空)")]
	public Image IconImage2;

	[Header("导航图标3(可空)")]
	public Image IconImage3;

	[Header("导航文本")]
	public TextMeshProUGUI Text;

	[Header("箭头Trans")]
	public Transform ArrowTrans;

	[Header("箭头样式")]
	public GameObject[] ArrowGoArr;

	[Header("导航椭圆范围")]
	public Vector2 ArrowRange = new Vector2(800f, 400f);

	[Header("CanvasGroup")]
	[SerializeField]
	private CanvasGroup CanvasGroup;

	[SerializeField]
	private CanvasGroup[] FxCanvasGroup;

	private RectTransform mParentRectTrans;

	private Transform mTrans;

	private GameObject mObj;

	private RectTransform mRectTrans;

	private Animation _animation;

	protected const string Direction_In = "Ani_DirectionGuideMultiPanelController_In";

	protected const string Turret_BeAtk = "Ani_DirectionGuide_Attack";

	protected DirectionGuideType m_displayType;

	[SerializeField]
	protected uint m_entityId;

	private float mFixEllipseHalfA = 1f;

	private float mFixEllipseHalfB = 1f;

	private bool isVisible;

	private EDirectionGuideTargetType mNavigationType;

	private Vector2 mTargetPosition;

	private Vector2 mCurrentPosition;

	private bool mNeedLerp;

	private bool mIsPositionReached = true;

	private const float LerpSpeed = 25f;

	private const float PositionThreshold = 0.1f;

	public virtual void InitData(RectTransform _parentRectTrans, DirectionGuideDataBase _guideData)
	{
		m_entityId = _guideData.TargetEntityId;
		mNavigationType = _guideData.NavigationType;
		mParentRectTrans = _parentRectTrans;
		mRectTrans = gameObject.GetComponent<RectTransform>();
		mFixEllipseHalfA = 1f / (ArrowRange.x * ArrowRange.x);
		mFixEllipseHalfB = 1f / (ArrowRange.y * ArrowRange.y);
		m_displayType = (DirectionGuideType)_guideData.NavigationXls.DisplayType;
		if (_animation == null)
		{
			_animation = GetComponentInChildren<Animation>();
		}
		_animation.Stop();
		CanvasGroup[] fxCanvasGroup = FxCanvasGroup;
		for (int i = 0; i < fxCanvasGroup.Length; i++)
		{
			fxCanvasGroup[i].alpha = 0f;
		}
		InitIcon(_guideData);
		RefreshData(_guideData);
	}

	protected virtual void InitIcon(DirectionGuideDataBase _guideData)
	{
		bool flag = false;
		LevelMissionNavigation navigationXls = _guideData.NavigationXls;
		if (navigationXls != null && navigationXls.Icon != null && navigationXls.Icon.Count > 0)
		{
			string text = navigationXls.Icon.get_Item(0);
			if (!string.IsNullOrEmpty(text))
			{
				Sprite sprite = AssetFacade4Battle.LoadSprite(text);
				if (sprite != null)
				{
					flag = true;
					IconImage.sprite = sprite;
					InitIconExtension(_guideData, sprite);
				}
			}
		}
		UIUtils.SetActive(IconTrans.gameObject, flag);
		if (IconImage2 != null)
		{
			IconImage2.transform.localScale = Vector3.zero;
		}
		if (m_displayType == DirectionGuideType.Monster)
		{
			UIUtils.SetActive(ArrowGoArr[0], flag: false);
			UIUtils.SetActive(ArrowGoArr[1], flag: true);
		}
		else
		{
			UIUtils.SetActive(ArrowGoArr[0], flag: true);
			UIUtils.SetActive(ArrowGoArr[1], flag: false);
		}
	}

	protected virtual void InitIconExtension(DirectionGuideDataBase _guideData, Sprite _defaultIcon)
	{
		if (null != IconImage2)
		{
			IconImage2.sprite = _defaultIcon;
		}
	}

	public void RefreshData(DirectionGuideDataBase _guideData)
	{
		Vector2 vector;
		if (_guideData.ViewPos.z > 0f && CheckInEllipse(_guideData.ViewPos.x, _guideData.ViewPos.y))
		{
			if (Text != null)
			{
				if (_guideData.Distance < 0)
				{
					UIUtils.SetActive(Text.gameObject, flag: false);
				}
				else
				{
					UIUtils.SetActive(Text.gameObject, flag: true);
					Text.SetText($"{_guideData.Distance}m");
				}
			}
			if (ArrowTrans.gameObject.activeSelf)
			{
				ArrowTrans.gameObject.SetActive(value: false);
			}
			vector = _guideData.ViewPos;
		}
		else
		{
			if (Text != null)
			{
				UIUtils.SetActive(Text.gameObject, flag: false);
			}
			if (!ArrowTrans.gameObject.activeSelf)
			{
				ArrowTrans.gameObject.SetActive(value: true);
			}
			float num = MathF.Sqrt(MathF.Pow(ArrowRange.x * ArrowRange.y * _guideData.ViewPos.x, 2f) / (MathF.Pow(_guideData.ViewPos.x * ArrowRange.y, 2f) + MathF.Pow(ArrowRange.x * _guideData.ViewPos.y, 2f)));
			if (Mathf.Sign(num) != Mathf.Sign(_guideData.ViewPos.x))
			{
				num *= -1f;
			}
			float y = num * (_guideData.ViewPos.y / _guideData.ViewPos.x);
			vector = new Vector2(num, y);
			Vector2 to = CalculateTangentDirection(vector, ArrowRange.y, ArrowRange.x);
			ArrowTrans.localEulerAngles = new Vector3(0f, 0f, Vector2.SignedAngle(Vector2.up, to));
		}
		if (Vector2.Distance(mTargetPosition, vector) > 0.1f)
		{
			mTargetPosition = vector;
			mIsPositionReached = false;
			if (!mNeedLerp)
			{
				mCurrentPosition = vector;
				mRectTrans.anchoredPosition = vector;
				mNeedLerp = true;
			}
		}
		else
		{
			mIsPositionReached = true;
		}
		OnRefreshData(_guideData);
	}

	private void Update()
	{
		if (!mIsPositionReached && mNeedLerp && !(mRectTrans == null))
		{
			mCurrentPosition = Vector2.Lerp(mCurrentPosition, mTargetPosition, Time.deltaTime * 25f);
			mRectTrans.anchoredPosition = mCurrentPosition;
			if (Vector2.Distance(mCurrentPosition, mTargetPosition) < 0.1f)
			{
				mCurrentPosition = mTargetPosition;
				mRectTrans.anchoredPosition = mTargetPosition;
				mIsPositionReached = true;
			}
		}
	}

	protected virtual void OnRefreshData(DirectionGuideDataBase _guideData)
	{
	}

	public static Vector2 CalculateTangentDirection(Vector2 point, float a, float b)
	{
		return new Vector2((0f - point.y) * b * b, point.x * a * a).normalized;
	}

	private bool CheckInEllipse(float _x, float _y)
	{
		return _x * _x * mFixEllipseHalfA + _y * _y * mFixEllipseHalfB < 1f;
	}

	public bool GetVisible()
	{
		return isVisible;
	}

	public void SetVisible(bool isShow)
	{
		isVisible = isShow;
		if (CanvasGroup != null)
		{
			CanvasGroup.alpha = (isShow ? 1 : 0);
		}
		if (isShow)
		{
			OnShow();
			return;
		}
		OnHide();
		mNeedLerp = false;
		mIsPositionReached = true;
	}

	protected virtual void OnShow()
	{
	}

	protected virtual void OnHide()
	{
		if (_animation != null && _animation.isPlaying)
		{
			_animation.Stop();
		}
	}

	public void PlayStartAnim()
	{
		switch (m_displayType)
		{
		case DirectionGuideType.Monster:
			StopAnimation();
			break;
		default:
			PlayAnimation("Ani_DirectionGuideMultiPanelController_In");
			break;
		case DirectionGuideType.Turret:
			break;
		}
	}

	protected void PlayAnimation(string animClip)
	{
		if (_animation != null && _animation.GetClip(animClip) != null)
		{
			_animation.Play(animClip);
		}
	}

	protected void StopAnimation()
	{
		if (_animation != null)
		{
			_animation.Stop();
		}
		CanvasGroup[] fxCanvasGroup = FxCanvasGroup;
		for (int i = 0; i < fxCanvasGroup.Length; i++)
		{
			fxCanvasGroup[i].alpha = 0f;
		}
	}
}
