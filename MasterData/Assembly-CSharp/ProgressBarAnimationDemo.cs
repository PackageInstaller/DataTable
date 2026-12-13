using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ProgressBarAnimationDemo : MonoBehaviour
{
	public Image m_image;

	public float m_amount;

	public float m_duration;

	public Ease m_ease;

	private void Start()
	{
		m_image.fillAmount = 0.2f;
		m_image.DOFillAmount(m_amount, m_duration).SetEase(m_ease);
	}
}
