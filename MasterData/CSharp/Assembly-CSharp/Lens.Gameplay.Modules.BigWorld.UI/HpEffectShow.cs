using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HpEffectShow : MonoBehaviour
{
	private enum AnimationType
	{
		None,
		IncreaseHealth,
		DecreaseHealth
	}

	public bool useMaterialMode = true;

	public Image layer1;

	public Image layer2;

	public Graphic healthBarImage;

	private Material healthBarMaterial;

	public float animLength = 0.33f;

	public bool overrideColor;

	public Color IncreaseColor = new Color(0.3537f, 1f, 0.6885f, 1f);

	public Color DecreaseColor = new Color(1f, 0.4418f, 0.3529f, 1f);

	public Animation HurtAnim;

	public string HurtAnimResetName;

	public RectTransform fxTF;

	public Image cover;

	private float currentHealth = -1f;

	private Tween currentTween;

	private AnimationType animationType;

	public Image catchIcon;

	public Animation CatchAnimation;

	private Vector2 anchor = new Vector2(0.5f, 0.5f);

	private int m_CatchHp;

	public RectTransform preCatchIcon;

	private bool m_IsCatchAnimal;

	private bool m_GlobalCanCatchOn = true;

	private Material HealthBarMaterial
	{
		get
		{
			if (healthBarMaterial == null)
			{
				if (healthBarImage == null)
				{
					return null;
				}
				healthBarMaterial = AssetManager.Instance.Instantiate("HpEffectShow", healthBarImage.material);
				healthBarImage.material = healthBarMaterial;
			}
			return healthBarMaterial;
		}
	}

	public void InitHp(float hp)
	{
		if (currentTween != null && currentTween.active)
		{
			currentTween.Kill();
			currentTween = null;
		}
		currentHealth = hp;
		animationType = AnimationType.None;
		m_IsCatchAnimal = false;
		UpdateHealthBar();
	}

	private void Start()
	{
		if (currentHealth == -1f)
		{
			InitHp(1f);
		}
		IncreaseColor = IncreaseColor.linear;
		DecreaseColor = DecreaseColor.linear;
		SetCatchShow(_isShow: false);
		m_IsCatchAnimal = false;
		m_GlobalCanCatchOn = TDGameTable.QueryBool(ConstType.PET_CATCH_ICON_DISPALY);
	}

	private void SetCatchShow(bool _isShow)
	{
		if (m_GlobalCanCatchOn)
		{
			catchIcon?.gameObject.SetActive(_isShow);
		}
	}

	private void OnDestroy()
	{
		if (healthBarMaterial != null)
		{
			AssetManager.Instance.DestroyInstantiatedObj(healthBarMaterial);
		}
		currentTween?.Kill();
		currentTween = null;
	}

	private void OnEnable()
	{
		UpdateHealthBar();
	}

	public void SetMainColor(Color color)
	{
		Color linear = color.linear;
		if (useMaterialMode)
		{
			HealthBarMaterial.SetColor("_MainColor", linear);
			HealthBarMaterial.SetColor("_MainColor2", linear);
		}
		else if (layer1 != null)
		{
			layer1.color = color;
		}
	}

	public void SetCatchIconData(AliveData data)
	{
		if (preCatchIcon == null)
		{
			return;
		}
		SetCatchShow(_isShow: false);
		if (data is MonsterData monsterData)
		{
			if (monsterData.catchProperty.IsCatchMonster)
			{
				Vector2 vector = Vector2.one * 0.5f;
				vector.x = (float)monsterData.catchProperty.catchHP / 10000f;
				m_CatchHp = Mathf.FloorToInt((float)monsterData.catchProperty.catchHP / 10000f * monsterData.aliveProperty.maxHp);
				if (vector.x > 0f && vector.x < 1f)
				{
					if (!preCatchIcon.gameObject.activeSelf)
					{
						preCatchIcon.gameObject.SetActive(value: true);
					}
				}
				else
				{
					preCatchIcon.gameObject.SetActive(value: false);
					SetCatchShow(_isShow: true);
					m_IsCatchAnimal = true;
				}
			}
			else if (preCatchIcon.gameObject.activeSelf)
			{
				preCatchIcon.gameObject.SetActive(value: false);
			}
		}
		else if (preCatchIcon.gameObject.activeSelf)
		{
			preCatchIcon.gameObject.SetActive(value: false);
		}
	}

	public void SetHp(float targetValue)
	{
		if (!Mathf.Approximately(targetValue, currentHealth))
		{
			if (currentTween != null && currentTween.active)
			{
				currentTween.Complete();
				currentTween.Kill();
				currentTween = null;
			}
			if (targetValue > currentHealth)
			{
				animationType = AnimationType.IncreaseHealth;
			}
			else if (targetValue < currentHealth)
			{
				animationType = AnimationType.DecreaseHealth;
			}
			currentHealth = Mathf.Clamp01(targetValue);
			UpdateHealthBar(animationType);
		}
	}

	public void SetHpData(int _curHp)
	{
		UpdateCatchData(_curHp, m_CatchHp);
	}

	public void UpdateCatchData(int _curHp, int _catchHp)
	{
		if (preCatchIcon == null || _catchHp == 0 || _curHp >= _catchHp || m_IsCatchAnimal)
		{
			return;
		}
		SetCatchShow(_isShow: true);
		if (CatchAnimation != null)
		{
			if (preCatchIcon.gameObject.activeSelf)
			{
				preCatchIcon.gameObject.SetActive(value: false);
			}
			m_IsCatchAnimal = true;
		}
	}

	private void UpdateHealthBar(AnimationType animType = AnimationType.None)
	{
		if (cover != null)
		{
			cover.fillAmount = currentHealth;
		}
		if (fxTF != null && animType != AnimationType.None)
		{
			anchor.x = currentHealth;
			fxTF.anchorMax = anchor;
			fxTF.anchorMin = anchor;
			fxTF.anchoredPosition = Vector3.zero;
		}
		if (useMaterialMode)
		{
			if (healthBarImage == null)
			{
				return;
			}
			switch (animType)
			{
			case AnimationType.None:
				HealthBarMaterial.SetFloat("_HPLeft", currentHealth);
				HealthBarMaterial.SetFloat("_HPRight", currentHealth);
				HurtAnimReset();
				if (overrideColor)
				{
					HealthBarMaterial.SetColor("_GapColor", IncreaseColor.gamma);
				}
				break;
			case AnimationType.IncreaseHealth:
				HealthBarMaterial.SetFloat("_HPRight", currentHealth);
				HurtAnimReset();
				if (overrideColor)
				{
					HealthBarMaterial.SetColor("_GapColor", IncreaseColor.gamma);
				}
				currentTween = DOTween.To(() => HealthBarMaterial.GetFloat("_HPLeft"), (float x) =>
				{
					HealthBarMaterial.SetFloat("_HPLeft", x);
				}, currentHealth, animLength).SetEase(Ease.InOutCubic);
				break;
			case AnimationType.DecreaseHealth:
				HealthBarMaterial.SetFloat("_HPLeft", currentHealth);
				if (overrideColor)
				{
					HealthBarMaterial.SetColor("_GapColor", DecreaseColor);
				}
				HurtAnimPlay();
				currentTween = DOTween.To(() => HealthBarMaterial.GetFloat("_HPRight"), (float x) =>
				{
					HealthBarMaterial.SetFloat("_HPRight", x);
				}, currentHealth, animLength).SetEase(Ease.InOutCubic);
				break;
			}
			return;
		}
		switch (animType)
		{
		case AnimationType.None:
			if (layer1 != null)
			{
				layer1.fillAmount = currentHealth;
			}
			if (layer2 != null)
			{
				layer2.fillAmount = currentHealth;
			}
			HurtAnimReset();
			if (overrideColor && layer2 != null)
			{
				layer2.color = IncreaseColor;
			}
			break;
		case AnimationType.IncreaseHealth:
			if (layer2 != null)
			{
				layer2.fillAmount = currentHealth;
			}
			HurtAnimReset();
			if (overrideColor && layer2 != null)
			{
				layer2.color = IncreaseColor;
			}
			if (layer1 != null)
			{
				currentTween = DOTween.To(() => layer1.fillAmount, (float x) =>
				{
					layer1.fillAmount = x;
				}, currentHealth, animLength).SetEase(Ease.InOutCubic);
			}
			break;
		case AnimationType.DecreaseHealth:
			if (layer1 != null)
			{
				layer1.fillAmount = currentHealth;
			}
			if (overrideColor && layer2 != null)
			{
				layer2.color = DecreaseColor;
			}
			HurtAnimPlay();
			if (layer2 != null)
			{
				currentTween = DOTween.To(() => layer2.fillAmount, (float x) =>
				{
					layer2.fillAmount = x;
				}, currentHealth, animLength).SetEase(Ease.InOutCubic);
			}
			break;
		}
	}

	private void HurtAnimReset()
	{
		if (HurtAnim != null)
		{
			HurtAnim.Stop();
			if (!string.IsNullOrEmpty(HurtAnimResetName))
			{
				HurtAnim.Play(HurtAnimResetName);
			}
		}
	}

	private void HurtAnimPlay()
	{
		if (HurtAnim != null)
		{
			HurtAnim.Stop();
			HurtAnim.Play();
		}
	}
}
