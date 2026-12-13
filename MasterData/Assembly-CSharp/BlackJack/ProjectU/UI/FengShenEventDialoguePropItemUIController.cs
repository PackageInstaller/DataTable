using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenEventDialoguePropItemUIController : UIControllerBase
{
	private FengShenTrainingPropertyType m_propertyType;

	private int m_value;

	[AutoBind("./LayOut/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	public void Init(FengShenTrainingPropertyType _1)
	{
		m_propertyType = _1;
	}

	public void UpdateItem()
	{
		m_stateCtrl.SetToUIStateExtra("Normal");
		FengShenTrainingInfo trainingInfo = FengShenEventUtil.GetTrainingInfo();
		m_valueText.SetTextSafely(trainingInfo.Properties.get_Item(m_propertyType));
		m_value = trainingInfo.Properties.get_Item(m_propertyType);
		m_titleText.SetTextSafely(FengShenEventUtil.GetPropStringByPropType(m_propertyType));
	}

	public void PlayIncreaseEffect(int _1)
	{
		if (m_value != _1)
		{
			StopAllCoroutines();
			StartCoroutine(DoPlayIncreaseEffect(_1));
		}
	}

	private IEnumerator DoPlayIncreaseEffect(int _1)
	{
		m_stateCtrl.SetToUIStateExtra("Increase");
		float totalTime = 0.8f;
		float time = 0f;
		while (time <= totalTime)
		{
			time += Time.deltaTime;
			float num = Mathf.Clamp01(time / totalTime);
			int num2 = (int)Mathf.Lerp(m_value, _1, num);
			m_valueText.SetTextSafely(num2);
			yield return null;
		}
		m_valueText.SetTextSafely(_1);
		m_value = _1;
	}
}
