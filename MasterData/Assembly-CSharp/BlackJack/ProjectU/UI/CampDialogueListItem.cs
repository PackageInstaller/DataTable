using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CampDialogueListItem : UIControllerBase
{
	private GameObject[] IconObjs = new GameObject[5];

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTitle;

	[AutoBind("./MainRoot/Master", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_MainTask;

	[AutoBind("./MainRoot/Branch", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_SubTask;

	[AutoBind("./MainRoot/Chat", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_Chat;

	[AutoBind("./MainRoot/Think", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_Think;

	[AutoBind("./MainRoot/Ask", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_Ask;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		IconObjs[3] = m_Ask;
		IconObjs[2] = m_SubTask;
		IconObjs[0] = m_Chat;
		IconObjs[1] = m_MainTask;
		IconObjs[4] = m_Think;
	}

	public void ShowDialogue(ConfigDataOperationInCamp _1)
	{
		string[] array = ConfigDataUtils._0024kGb(_1.Title2StrKey).Split('|');
		if (array.Length <= 1)
		{
			m_txtTitle.text = ConfigDataUtils._0024kGb(_1.Title2StrKey);
		}
		else
		{
			m_txtTitle.text = array[Time.frameCount % array.Length];
		}
		for (int i = 0; i < IconObjs.Length; i++)
		{
			IconObjs[i].SetActiveSafely(i == (int)_1.ShowType);
		}
		if (_1.ShowType == DialogueShowTypeEnum.DialogueShowTypeEnum_Master || _1.ShowType == DialogueShowTypeEnum.DialogueShowTypeEnum_Branch)
		{
			m_uiState.SetToUIStateExtra("Yellow");
		}
		else
		{
			m_uiState.SetToUIStateExtra("Normal");
		}
	}

	public void ShowActivityDialogue(ConfigDataActivityOperationInCamp _1)
	{
		string[] array = _1.Title.Split('|');
		if (array.Length <= 1)
		{
			m_txtTitle.text = _1.Title;
		}
		else
		{
			m_txtTitle.text = array[Time.frameCount % array.Length];
		}
		for (int i = 0; i < IconObjs.Length; i++)
		{
			IconObjs[i].SetActiveSafely(i == (int)_1.ShowType);
		}
		if (_1.ShowType == ActivityDialogueShowTypeEnum.ActivityDialogueShowTypeEnum_Master || _1.ShowType == ActivityDialogueShowTypeEnum.ActivityDialogueShowTypeEnum_Branch)
		{
			m_uiState.SetToUIStateExtra("Yellow");
		}
		else
		{
			m_uiState.SetToUIStateExtra("Normal");
		}
	}
}
