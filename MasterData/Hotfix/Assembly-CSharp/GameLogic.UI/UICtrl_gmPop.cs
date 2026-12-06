using GameLogic.Model;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_gmPop : MonoBehaviour
{
	public GameObject uiObj_common;

	public UI2DSprite uiSprite_icon;

	public UILabel uiLabel_desc;

	public GameObject uiObj_inputID;

	public UILabel uiLabel_paramID;

	public UIInput uiInput_paramID;

	public GameObject uiObj_input1;

	public UILabel uiLabel_paramTitle1;

	public UILabel uiLabel_param1;

	public UIInput uiInput_param1;

	public GameObject uiObj_input2;

	public UILabel[] arrLabel_paramTitle2 = new UILabel[2];

	public UILabel[] arrLabel_param2 = new UILabel[2];

	public UIInput[] arrInput_param2 = new UIInput[2];

	public GameObject uiObj_input3;

	public UILabel[] arrLabel_paramTitle3 = new UILabel[3];

	public UILabel[] arrLabel_param3 = new UILabel[3];

	public UIInput[] arrInput_param3 = new UIInput[3];

	public GameObject uiObj_input4;

	public UILabel[] arrLabel_paramTitle4 = new UILabel[4];

	public UILabel[] arrLabel_param4 = new UILabel[4];

	public UIInput[] arrInput_param4 = new UIInput[4];

	public void Reset()
	{
	}

	public void Init(GMEntry entry)
	{
	}

	public void CB_Confirm()
	{
	}

	private void Process_Select_Status(GameObject obj, bool select)
	{
	}
}
