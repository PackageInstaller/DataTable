using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenEventDialogueMoraleItemUIController : UIControllerBase
{
	private int m_value;

	private int m_maxValue = 100;

	[AutoBind("./NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./NormalFillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_moraleValueImage;

	[AutoBind("./IncreaseFillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_moraleIncreaseValueImage;

	[AutoBind("./DecreaseFillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_moraleDecreaseValueImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_maxValue = FengShenEventUtil.GetMaxMoraleValue();
	}

	public void UpdateItem()
	{
		m_moraleIncreaseValueImage.SetActiveSafely(p2: false);
		m_moraleDecreaseValueImage.SetActiveSafely(p2: false);
		int num = FengShenEventUtil.GetTrainingInfo().Properties.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale);
		m_valueText.SetTextSafely(num);
		m_value = num;
		m_moraleValueImage.fillAmount = (float)num * 1f / (float)m_maxValue;
	}

	public void PlayChangeEffect(int p1)
	{
		p1 = Mathf.Min(p1, m_maxValue);
		if (m_value != p1)
		{
			StopAllCoroutines();
			StartCoroutine(DoPlayIncreaseEffect(p1));
		}
	}

	private IEnumerator DoPlayIncreaseEffect(int p1)
	{
		float totalTime = 0.8f;
		float time = 0f;
		while (time <= totalTime)
		{
			time += Time.deltaTime;
			float num = Mathf.Clamp01(time / totalTime);
			float num2 = (int)Mathf.Lerp(m_value, p1, num);
			m_valueText.SetTextSafely((int)num2);
			if ((int)num2 == m_value)
			{
				m_moraleIncreaseValueImage.SetActiveSafely(p2: false);
				m_moraleDecreaseValueImage.SetActiveSafely(p2: false);
			}
			else if ((int)num2 > m_value)
			{
				m_moraleIncreaseValueImage.SetActiveSafely(p2: true);
				m_moraleDecreaseValueImage.SetActiveSafely(p2: false);
				m_moraleIncreaseValueImage.fillAmount = num2 / (float)m_maxValue;
				m_moraleValueImage.fillAmount = (float)m_value * 1f / (float)m_maxValue;
			}
			else
			{
				m_moraleIncreaseValueImage.SetActiveSafely(p2: false);
				m_moraleDecreaseValueImage.SetActiveSafely(p2: true);
				m_moraleValueImage.fillAmount = num2 / (float)m_maxValue;
				m_moraleDecreaseValueImage.fillAmount = (float)m_value * 1f / (float)m_maxValue;
			}
			yield return null;
		}
		m_valueText.SetTextSafely(p1);
	}
}
