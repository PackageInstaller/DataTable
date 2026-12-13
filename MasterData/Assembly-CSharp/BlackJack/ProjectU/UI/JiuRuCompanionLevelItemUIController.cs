using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuCompanionLevelItemUIController : UIControllerBase
{
	private int m_type;

	[AutoBind("./ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_gradeText;

	[AutoBind("./LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	[AutoBind("./LevelState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	public int Type => m_type;

	public event Action<int> EventOnButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_button", OnButtonClick);
	}

	public void InitItem(JiuruCompanionEnterType _1)
	{
		m_type = (int)_1;
		EventOnButtonClick = null;
	}

	public void UpdateItem(int _1, int _1)
	{
		Dictionary<int, JiuruCompanionEnterInfo> dictionary = GameStaticVar.gamePlayer._0024Ktd();
		JiuruCompanionEnterInfo jiuruCompanionEnterInfo = (dictionary.ContainsKey(m_type) ? dictionary.get_Item(m_type) : null);
		bool flag = jiuruCompanionEnterInfo != null;
		if (jiuruCompanionEnterInfo != null)
		{
			_1 = jiuruCompanionEnterInfo.DifficultyLevel;
			_1 = jiuruCompanionEnterInfo.Grade;
		}
		ConfigDataJiuruCompanionGradeInfo configDataJiuruCompanionGradeInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionGradeInfo(_1);
		m_gradeText.SetTextSafely(configDataJiuruCompanionGradeInfo.Name);
		m_levelText.SetTextSafely(_1);
		m_selectStateCtrl.SetToUIStateExtra(flag ? "Finish" : "Normal");
		string text = ((jiuruCompanionEnterInfo != null) ? ((jiuruCompanionEnterInfo.Grade % 10 + 1) / 2).ToString() : ((_1 % 10 + 1) / 2).ToString());
		m_stateCtrl.SetToUIStateExtra(text);
	}

	private void OnButtonClick(UIControllerBase _1)
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_type);
		}
	}
}
