using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class ComboTextController : MonoBehaviour
{
	[SerializeField]
	private Animation m_RootAnim;

	[SerializeField]
	private string m_RootAnimName;

	[SerializeField]
	private string m_RootCloseAnimName;

	[SerializeField]
	private ParticleSystem m_StarParticle;

	[SerializeField]
	private Vector2 m_NumberRandomAngleRange;

	[SerializeField]
	private float m_NumberAnimDelay = 0.033f;

	[SerializeField]
	private List<ComboSingleTextController> m_Numbers;

	[SerializeField]
	[Range(1f, 5f)]
	private int m_MaxDigit = 3;

	private int m_MaxNumber;

	private int m_PreviousNumber;

	private Coroutine m_SetNumberCoroutine;

	private float m_CloseAnimDelay = 0.2f;

	public void Init()
	{
		m_MaxNumber = (int)Mathf.Pow(10f, m_MaxDigit) - 1;
		for (int i = 0; i < m_Numbers.Count; i++)
		{
			ComboSingleTextController comboSingleTextController = m_Numbers.get_Item(i);
			comboSingleTextController.gameObject.SetActive(i < m_MaxDigit);
			comboSingleTextController.InitNumber(0);
		}
		m_PreviousNumber = 0;
	}

	public void Init(int number)
	{
		m_PreviousNumber = number;
		m_MaxNumber = (int)Mathf.Pow(10f, m_MaxDigit) - 1;
		for (int i = 0; i < m_Numbers.Count; i++)
		{
			ComboSingleTextController comboSingleTextController = m_Numbers.get_Item(i);
			comboSingleTextController.gameObject.SetActive(i < m_MaxDigit);
			comboSingleTextController.InitNumber(number % 10);
			number /= 10;
		}
	}

	public void Close()
	{
		StartCoroutine(PlayCloseAnim());
	}

	public void SetNumber(int number)
	{
		int num = Mathf.Clamp(number, 0, m_MaxNumber);
		if (m_PreviousNumber != num)
		{
			if (m_StarParticle != null)
			{
				m_StarParticle.Emit(1);
			}
			if ((bool)m_RootAnim)
			{
				m_RootAnim.Stop();
				m_RootAnim.Play(m_RootAnimName);
			}
			m_PreviousNumber = num;
			if (m_SetNumberCoroutine != null)
			{
				StopCoroutine(m_SetNumberCoroutine);
			}
			m_SetNumberCoroutine = StartCoroutine(PlaySetNumber(num));
		}
	}

	public void ResetNumber()
	{
		if ((bool)m_RootAnim)
		{
			m_RootAnim.Stop();
			m_RootAnim.Play(m_RootAnimName);
		}
		if (m_SetNumberCoroutine != null)
		{
			StopCoroutine(m_SetNumberCoroutine);
		}
		int num = m_PreviousNumber;
		for (int i = 0; i < m_MaxDigit; i++)
		{
			ComboSingleTextController comboSingleTextController = m_Numbers.get_Item(i);
			int number = num % 10;
			comboSingleTextController.SetNumber(number);
			num /= 10;
		}
	}

	private IEnumerator PlaySetNumber(int newNumber)
	{
		int number = newNumber;
		int i = 0;
		while (i < m_MaxDigit)
		{
			ComboSingleTextController comboSingleTextController = m_Numbers.get_Item(i);
			int number2 = number % 10;
			comboSingleTextController.SetNumber(number2);
			number /= 10;
			comboSingleTextController.SetRandomAngle(m_NumberRandomAngleRange);
			if (i != m_MaxDigit - 1)
			{
				yield return new WaitForSeconds(m_NumberAnimDelay);
			}
			int num = i + 1;
			i = num;
		}
	}

	private IEnumerator PlayCloseAnim()
	{
		if ((bool)m_RootAnim)
		{
			m_RootAnim.Stop();
			m_RootAnim.Play(m_RootCloseAnimName);
		}
		yield return new WaitForSeconds(m_CloseAnimDelay);
		gameObject?.SetActive(value: false);
	}
}
