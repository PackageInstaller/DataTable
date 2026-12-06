using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;

public class EffectShieldCtrl : HotBehaviour
{
	public int hitCount;

	public float ColorScaleDuration = 0.1f;

	public float HitProgressDuration = 1f;

	public float OnceDuration = 0.3f;

	private const float DELAY_HIDE = 0.8f;

	private bool _isNormal;

	private ParticleSystem _ps;

	private Material _mat;

	private bool _hitting;

	private Transform _topHitPos;

	private Transform _frontHitPos;

	private Transform _parent;

	private Tween _hitTween;

	private Tween _hideTween;

	private WMTimer _delayHide;

	public bool isNormal
	{
		[CompilerGenerated]
		get
		{
			return _isNormal;
		}
	}

	public static EffectShieldCtrl Create(Transform parent, string shieldName)
	{
		GameObject gameObject = Object.Instantiate(WMResources.Load("Effect/RoleEffects/" + shieldName + ".prefab")) as GameObject;
		Transform transform = gameObject.transform;
		transform.SetParent(parent);
		transform.localScale = Vector3.one;
		transform.localPosition = Vector3.zero;
		transform.localEulerAngles = Vector3.zero;
		EffectShieldCtrl effectShieldCtrl = gameObject.RequireHotComponent<EffectShieldCtrl>();
		effectShieldCtrl.Init(parent);
		return effectShieldCtrl;
	}

	private void Init(Transform parent)
	{
		_parent = parent;
		_mat = gameObject.GetComponentInChildren<Renderer>().material;
		_frontHitPos = transform.Find("hit_front");
		_topHitPos = transform.Find("hit_top");
		if (_frontHitPos == null)
		{
			_frontHitPos = transform;
		}
		if (_topHitPos == null)
		{
			_topHitPos = transform;
		}
		_isNormal = _mat.HasProperty("_ColorScale");
		if (!_isNormal)
		{
			_ps = gameObject.GetComponentInChildren<ParticleSystem>();
		}
	}

	public void AddHit(bool attackerOnTop, string hitOnShieldEffectName, string hitEffectName, string attackerCardId)
	{
		hitCount++;
		TryHit(attackerOnTop, hitOnShieldEffectName, hitEffectName, attackerCardId);
	}

	public Vector3 Broken()
	{
		Vector3 localScale = transform.localScale;
		if (_isNormal)
		{
			_mat.DOFloat(0f, "_ColorScale", ColorScaleDuration).OnComplete(() =>
			{
				Object.Destroy(gameObject);
			});
		}
		else
		{
			Object.Destroy(gameObject);
		}
		return localScale;
	}

	private void TryHit(bool attackerOnTop, string hitOnShieldEffectName, string hitEffectName, string attackerCardId)
	{
		if (_hitting)
		{
			return;
		}
		if (_hideTween != null)
		{
			_hideTween.Kill();
			_hideTween = null;
		}
		_hitting = true;
		if (!string.IsNullOrEmpty(hitOnShieldEffectName))
		{
			GameObject gameObject = Common.CreateObj<GameObject>("Effect/RoleEffects/" + hitOnShieldEffectName);
			Transform transform = ((!attackerOnTop) ? _frontHitPos : _topHitPos);
			if (transform == null)
			{
				transform = _parent;
			}
			gameObject.transform.SetParent(transform);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localEulerAngles = Vector3.zero;
			gameObject.transform.localScale = Vector3.one;
			EffectAudioHot effectAudioHot = gameObject.RequireHotComponent<EffectAudioHot>();
			effectAudioHot.SetKeyForAudio(hitEffectName, attackerCardId);
			HotBehaviour.Destroy(gameObject, 2f);
		}
		hitCount--;
		if (_hitTween != null)
		{
			_hitTween.Kill();
		}
		if (_isNormal)
		{
			_mat.SetFloat("_ColorScale", 1.5f);
			_mat.SetFloat("_HitProgress", 0f);
			_mat.SetVector("_HitPos", GetRandomPos(attackerOnTop));
			_hitTween = _mat.DOFloat(1f, "_HitProgress", HitProgressDuration);
		}
		else if ((object)_ps != null)
		{
			_ps.Play();
		}
		WMTimer.Delay(OnceDuration, () =>
		{
			Next(attackerOnTop, hitOnShieldEffectName, hitEffectName, attackerCardId);
		});
	}

	private Vector4 GetRandomPos(bool attackerOnTop)
	{
		if (attackerOnTop)
		{
			return new Vector4(1f, 0.6f, -0.5f, 0f);
		}
		return new Vector4(1f, 0f, -0.5f, 0f);
	}

	private void Next(bool attackerOnTop, string hitOnShieldEffectName, string hitEffectName, string attackerCardId)
	{
		_hitting = false;
		WMTimer.Cancel(_delayHide);
		if (hitCount > 0)
		{
			TryHit(attackerOnTop, hitOnShieldEffectName, hitEffectName, attackerCardId);
		}
		else if (_isNormal)
		{
			_delayHide = WMTimer.Delay(0.8f, () =>
			{
				_hideTween = _mat.DOFloat(0f, "_ColorScale", ColorScaleDuration);
			});
		}
	}
}
