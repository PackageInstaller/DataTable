using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenTrainTargetSkillPropItemUIController : UIControllerBase
{
	private FengShenTrainingPropertyType m_propertyType;

	private bool m_isEmpty;

	private int m_needPropertyValue;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateController;

	[AutoBind("./PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_propStateCtrl;

	[AutoBind("./NumTextGroup/NumText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_propText;

	[AutoBind("./NumTextGroup/NumText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_needPropertyValueText;

	[AutoBind("./PropertyGroup/PropText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_propNameText;

	public FengShenTrainingPropertyType PropertyType => m_propertyType;

	public void InitItem(FengShenTrainingPropertyType p1, bool p2, int p3)
	{
		m_propertyType = p1;
		m_isEmpty = p2;
		m_needPropertyValue = p3;
	}

	public void UpdateItem(int p1)
	{
		if (m_isEmpty)
		{
			m_stateController.SetToUIStateExtra("Empty");
			return;
		}
		m_stateController.SetToUIStateExtra((m_needPropertyValue > p1) ? "Inactivate" : "Activate");
		switch (m_propertyType)
		{
		case FengShenTrainingPropertyType.FengShenTrainingPropertyType_Command:
			m_propStateCtrl.SetToUIStateExtra("Command");
			break;
		case FengShenTrainingPropertyType.FengShenTrainingPropertyType_Charm:
			m_propStateCtrl.SetToUIStateExtra("Charm");
			break;
		case FengShenTrainingPropertyType.FengShenTrainingPropertyType_Force:
			m_propStateCtrl.SetToUIStateExtra("Force");
			break;
		case FengShenTrainingPropertyType.FengShenTrainingPropertyType_Intellect:
			m_propStateCtrl.SetToUIStateExtra("Intellect");
			break;
		default:
			m_propStateCtrl.SetToUIStateExtra("Command");
			break;
		}
		m_propNameText.SetTextSafely(FengShenEventUtil.GetPropStringByPropType(m_propertyType));
		m_propText.SetTextSafely(p1);
		m_needPropertyValueText.SetTextSafely(m_needPropertyValue);
	}
}
