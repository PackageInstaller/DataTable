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

	public void Init(FengShenTrainingPropertyType p1)
	{
		m_propertyType = p1;
	}

	public void UpdateItem()
	{
		m_stateCtrl.SetToUIStateExtra("Normal");
		FengShenTrainingInfo trainingInfo = FengShenEventUtil.GetTrainingInfo();
		m_valueText.SetTextSafely(trainingInfo.Properties.get_Item(m_propertyType));
		m_value = trainingInfo.Properties.get_Item(m_propertyType);
		m_titleText.SetTextSafely(FengShenEventUtil.GetPropStringByPropType(m_propertyType));
	}

	public void PlayIncreaseEffect(int p1)
	{
		if (m_value != p1)
		{
			StopAllCoroutines();
			StartCoroutine(DoPlayIncreaseEffect(p1));
		}
	}

	private IEnumerator DoPlayIncreaseEffect(int p1)
	{
		m_stateCtrl.SetToUIStateExtra("Increase");
		float totalTime = 0.8f;
		float time = 0f;
		while (time <= totalTime)
		{
			time += Time.deltaTime;
			float num = Mathf.Clamp01(time / totalTime);
			int p2 = (int)Mathf.Lerp(m_value, p1, num);
			m_valueText.SetTextSafely(p2);
			yield return null;
		}
		m_valueText.SetTextSafely(p1);
		m_value = p1;
	}
}
