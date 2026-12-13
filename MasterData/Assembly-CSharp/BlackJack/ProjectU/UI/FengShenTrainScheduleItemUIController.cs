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

	public void InitItem(int _1)
	{
		Index = _1;
	}

	public void UpdateItem(FengShenTrainingInstructionInfo _1)
	{
		m_stateCtrl.SetToUIStateExtra((_1 != null) ? "Normal" : "Empty");
		if (_1 != null)
		{
			ConfigDataFengShenTrainingInstructionInfo configDataFengShenTrainingInstructionInfo = ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(_1.Id);
			m_image.sprite = AssetUtility.GetSprite(configDataFengShenTrainingInstructionInfo.Icon);
			string[] array = configDataFengShenTrainingInstructionInfo.Name.Split('·');
			m_titleText.SetTextSafely((array.Length != 0) ? array[0] : configDataFengShenTrainingInstructionInfo.Name);
			m_levelText.SetTextSafely(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_LevelTip), UIUtility.GetComplexChineseNumber(configDataFengShenTrainingInstructionInfo.Level)));
		}
	}

	public void UpdateEfficient(int _1)
	{
	}

	private void OnButtonClick(UIControllerBase _1)
	{
		if (EventActionOnClick != null)
		{
			EventActionOnClick(Index);
		}
	}
}
