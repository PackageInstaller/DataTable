using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattlePassMissionTabUIController : UIControllerBase
{
	private const string m_selectedMode = "Select";

	private const string m_unselectedMode = "UnSelect";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./LightGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	public MissionType CurMissionType { get; set; }

	public event Action<MissionType> EventOnSwitchMissionType;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Init()
	{
		m_button.onClick.AddListener(OnMissionTabClick);
	}

	public void UpdateTab(MissionType p1, string p2)
	{
		CurMissionType = p1;
		m_nameText.text = p2;
	}

	public void SetSelected(bool p1)
	{
		m_mainStateCtl.SetToUIStateExtra(p1 ? "Select" : "UnSelect", p2: false, p3: false);
	}

	private void OnMissionTabClick()
	{
		if (EventOnSwitchMissionType != null)
		{
			EventOnSwitchMissionType(CurMissionType);
		}
	}
}
