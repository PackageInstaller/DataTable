using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ShakeAndFlash : HotBehaviour
{
	public Transform shakeAnchor;

	public RawImage flashUI;

	private const float ShakeOnceTime = 0.5f;

	private const float ShakeOnceTimeForFast = 0.2f;

	private const int ContinuousCount = 5;

	private float _tick;

	private int _continuous;

	private bool _fastShake;

	private bool _shakeAlways;

	private const float FlashOnceTime = 0.5f;

	private const float FlashOnceTimeFast = 0.2f;

	private const float startAlpha = 0.6f;

	private Coroutine _hideFlashCor;

	private Tween _colorFlashTween;

	private const float xRange = 5f;

	private const float yRange = 3f;

	private Vector3 _tempPos = Vector3.zero;

	private Coroutine _shakeCoroutine;

	private const float shakeRange = 15f;

	private int ShakeFrequenceForOnce = 30;

	private int ShakeFrequenceForFast = 10;

	public override void Update()
	{
		if (_fastShake)
		{
			if (_continuous < 5)
			{
				_tick += Time.deltaTime;
				if (_tick > 0.2f)
				{
					_continuous++;
					ShakeFast();
					_tick = 0f;
				}
			}
			else
			{
				_fastShake = false;
			}
		}
		else if (_shakeAlways)
		{
			_tick += Time.deltaTime;
			if (_tick > 0.2f)
			{
				_continuous++;
				ShakeFast();
				_tick = 0f;
			}
		}
	}

	public void Shake(ShakeAndFlashType type)
	{
		StopAll();
		switch (type)
		{
		case ShakeAndFlashType.ShakeOnce:
			ShakeOnce();
			break;
		case ShakeAndFlashType.ShakeTwice:
			ShakeTwice();
			break;
		case ShakeAndFlashType.ContinuousShake:
			AlwaysShake();
			break;
		case ShakeAndFlashType.FlashWhite:
			FlashWhite();
			break;
		case ShakeAndFlashType.FlashRed:
			FlashRed();
			break;
		case ShakeAndFlashType.FlashWhiteAndShakeOnce:
			FlashWhiteAndShakeOnce();
			break;
		case ShakeAndFlashType.FlashWhiteAndShakeTwice:
			FlashWhiteAndShakeTwice();
			break;
		case ShakeAndFlashType.FlashYellowAndShakeTwice:
			FlashYellowAndShakeTwice();
			break;
		case ShakeAndFlashType.FlashWhiteAndRed:
			FlashWhiteAndRed();
			break;
		case ShakeAndFlashType.ShakeAlways:
			AlwaysShake();
			break;
		case ShakeAndFlashType.FlashRedAndShakeTwice:
			FlashRedAndShakeTwice();
			break;
		}
	}

	public void ShakeOnce()
	{
		Shake();
	}

	public void ShakeTwice()
	{
		Shake();
		WMTimer.Delay(0.5f, () =>
		{
			Shake();
		});
	}

	public void ContinuousShake()
	{
		_fastShake = true;
		_continuous = 0;
		_tick = 0f;
	}

	public void AlwaysShake()
	{
		_shakeAlways = true;
	}

	public void FlashWhite()
	{
		ColorFlash(new Color(1f, 1f, 1f, 0.6f), new Color(1f, 1f, 1f, 0f), 0.5f);
	}

	public void FlashRed()
	{
		ColorFlash(new Color(1f, 0f, 0f, 0.6f), new Color(1f, 0f, 0f, 0f), 0.5f);
	}

	public void FlashYellow()
	{
		ColorFlash(new Color(1f, 1f, 0f, 0.6f), new Color(1f, 1f, 0f, 0f), 0.5f);
	}

	public void FlashWhiteAndShakeOnce()
	{
		FlashWhite();
		ShakeOnce();
	}

	public void FlashWhiteAndShakeTwice()
	{
		FlashWhiteAndShakeOnce();
		WMTimer.Delay(0.5f, () =>
		{
			FlashWhiteAndShakeOnce();
		});
	}

	public void FlashYellowAndShakeTwice()
	{
		FlashYellow();
		ShakeOnce();
		WMTimer.Delay(0.5f, () =>
		{
			FlashYellow();
			ShakeOnce();
		});
	}

	public void FlashWhiteAndRed()
	{
		FlashWhiteFast();
		WMTimer.Delay(0.2f, () =>
		{
			FlashRedFast();
		});
		WMTimer.Delay(0.4f, () =>
		{
			FlashWhiteFast();
		});
		WMTimer.Delay(0.6f, () =>
		{
			FlashRedFast();
		});
	}

	public void FlashRedAndShakeTwice()
	{
		FlashRed();
		ShakeOnce();
		WMTimer.Delay(0.5f, () =>
		{
			FlashRed();
			ShakeOnce();
		});
	}

	private void FlashWhiteFast()
	{
		ColorFlash(new Color(1f, 1f, 1f, 0.6f), new Color(1f, 1f, 1f, 0f), 0.2f);
	}

	private void FlashRedFast()
	{
		ColorFlash(new Color(1f, 0f, 0f, 0.6f), new Color(1f, 0f, 0f, 0f), 0.2f);
	}

	private void ColorFlash(Color startColor, Color endColor, float duration)
	{
		if (_hideFlashCor != null)
		{
			StopCoroutine(_hideFlashCor);
			_hideFlashCor = null;
		}
		if (_colorFlashTween != null)
		{
			_colorFlashTween.Kill();
		}
		flashUI.color = startColor;
		flashUI.gameObject.SetActive(value: true);
		_colorFlashTween = flashUI.DOColor(endColor, duration);
		if (gameObject.activeInHierarchy)
		{
			_hideFlashCor = StartCoroutine(HideFlash(duration));
		}
	}

	private IEnumerator HideFlash(float duration)
	{
		yield return new WaitForSeconds(duration);
		flashUI.gameObject.SetActive(value: false);
	}

	private void ShakeFast()
	{
		Shake(ShakeFrequenceForFast);
	}

	private void Shake()
	{
		Shake(ShakeFrequenceForOnce);
	}

	private void Shake(int frequence)
	{
		if (_shakeCoroutine != null)
		{
			StopCoroutine(_shakeCoroutine);
		}
		if (gameObject.activeInHierarchy)
		{
			_shakeCoroutine = StartCoroutine(YieldShake(frequence));
		}
	}

	private IEnumerator YieldShake(int frequence)
	{
		for (int i = 0; i < frequence; i++)
		{
			float factor = (float)(frequence - i) / (float)frequence;
			float radomRadius = UnityEngine.Random.Range(0f, (float)Math.PI * 2f);
			_tempPos.x = 15f * factor * Mathf.Cos(radomRadius);
			_tempPos.y = 15f * factor * Mathf.Sin(radomRadius);
			shakeAnchor.localPosition = _tempPos;
			yield return 0;
		}
		shakeAnchor.localPosition = Vector3.zero;
	}

	private void StopAll()
	{
		_fastShake = false;
		_shakeAlways = false;
		if (_shakeCoroutine != null)
		{
			StopCoroutine(_shakeCoroutine);
		}
		if (_hideFlashCor != null)
		{
			StopCoroutine(_hideFlashCor);
			_hideFlashCor = null;
			flashUI.gameObject.SetActive(value: false);
		}
		if (_colorFlashTween != null)
		{
			_colorFlashTween.Kill();
		}
	}
}
