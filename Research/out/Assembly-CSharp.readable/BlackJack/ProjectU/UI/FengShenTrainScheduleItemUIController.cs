using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenTrainScheduleItemUIController : UIControllerBase
{
	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./NameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./TagGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	public int Index { get; private set; }

	public event Action<int> EventActionOnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_button", OnButtonClick);
	}

	public void InitItem(int p1)
	{
		Index = p1;
	}

	public void UpdateItem(FengShenTrainingInstructionInfo p1)
	{
		m_stateCtrl.SetToUIStateExtra((p1 != null) ? "Normal" : "Empty");
		if (p1 != null)
		{
			ConfigDataFengShenTrainingInstructionInfo configDataFengShenTrainingInstructionInfo = ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(p1.Id);
			m_image.sprite = AssetUtility.GetSprite(configDataFengShenTrainingInstructionInfo.Icon);
			string[] array = configDataFengShenTrainingInstructionInfo.Name.Split('·');
			m_titleText.SetTextSafely((array.Length != 0) ? array[0] : configDataFengShenTrainingInstructionInfo.Name);
			m_levelText.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_LevelTip), UIUtility.GetComplexChineseNumber(configDataFengShenTrainingInstructionInfo.Level)));
		}
	}

	public void UpdateEfficient(int p1)
	{
	}

	private void OnButtonClick(UIControllerBase p1)
	{
		if (EventActionOnClick != null)
		{
			EventActionOnClick(Index);
		}
	}
}
