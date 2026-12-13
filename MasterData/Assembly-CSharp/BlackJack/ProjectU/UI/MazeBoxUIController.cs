using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MazeBoxUIController : UIControllerBase
{
	private Color m_greenColor = new Color(0.4666f, 0.949f, 0.675f);

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail/ButtonGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_cancelButton;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmButton;

	[AutoBind("./Detail/ProgressGroup/MosterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mosterGroup;

	[AutoBind("./Detail/ProgressGroup/MosterGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_monsterText;

	[AutoBind("./Detail/ProgressGroup/TreasureGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_treasure;

	[AutoBind("./Detail/ProgressGroup/TreasureGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_treasureText;

	[AutoBind("./Detail/ProgressGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_progressGroup;

	[AutoBind("./Detail/ProgressGroup/RollerGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rollerGroup;

	[AutoBind("./Detail/ProgressGroup/RollerGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rollText;

	[AutoBind("./Detail/ProgressGroup/StoneGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_stoneGroup;

	[AutoBind("./Detail/ProgressGroup/StoneGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_stoneText;

	[AutoBind("./Detail/ProgressGroup/TreasureGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_treasureGroup;

	[AutoBind("./Detail/ProgressGroup/TreasureGroup2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_treasureGroupText;

	[AutoBind("./Detail/TitleGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(int _1)
	{
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(_1);
		m_nameText.text = configDataWorldMapInfo.Name;
		UIUtility.SetGameObjectChildrenActive(m_progressGroup, 0);
		if (configDataWorldMapInfo.Type == WorldMapType.WorldMapType_Maze2)
		{
			UpdateMaze2Info(configDataWorldMapInfo);
		}
		else
		{
			UpdateMonsterAndBoxNum(_1);
		}
	}

	private void UpdateMaze2Info(ConfigDataWorldMapInfo _1)
	{
		int _2 = 0;
		int _3 = 0;
		int _4 = 0;
		int _5 = 0;
		WorldMapUtil.GetMapGroupEventAndMonsterCount(_1.ID, ref _2, ref _3, ref _4, ref _5);
		string text = _5 + "/" + _4;
		m_treasureGroupText.text = UIUtility.AddColorTag(text.ToString(), (_4 == _5) ? m_greenColor : Color.white);
		ConfigDataMazeInfo configDataMazeInfo = null;
		foreach (ConfigDataMazeInfo value in ConfigDataLoader.Instance.GetAllConfigDataMazeInfo().Values)
		{
			if (value.WorldGroupID == _1.GroupId)
			{
				configDataMazeInfo = value;
				break;
			}
		}
		m_rollerGroup.SetActiveSafely(_1: true);
		m_stoneGroup.SetActiveSafely(_1: true);
		m_treasureGroup.SetActiveSafely(_1: true);
		if (configDataMazeInfo != null)
		{
			BagUtilty.GetItemNum(configDataMazeInfo.MirrortemId);
			RepeatedField<int> rollEventList = configDataMazeInfo.RollEventList;
			int count = rollEventList.FindAll((int num) => GameStaticVar.gamePlayer._0024LrD(num)).Count;
			RepeatedField<int> stoneEventList = configDataMazeInfo.StoneEventList;
			int count2 = stoneEventList.FindAll((int num) => GameStaticVar.gamePlayer._0024LrD(num)).Count;
			text = count + "/" + rollEventList.Count;
			m_rollText.text = UIUtility.AddColorTag(text, (count == rollEventList.Count) ? m_greenColor : Color.white);
			text = count2 + "/" + stoneEventList.Count;
			m_stoneText.text = UIUtility.AddColorTag(text, (count2 == stoneEventList.Count) ? m_greenColor : Color.white);
		}
	}

	private void UpdateMonsterAndBoxNum(int _1)
	{
		m_mosterGroup.SetActiveSafely(_1: true);
		m_treasure.SetActiveSafely(_1: true);
		int _2 = 0;
		int _3 = 0;
		int _4 = 0;
		int _5 = 0;
		WorldMapUtil.GetMapGroupEventAndMonsterCount(_1, ref _2, ref _3, ref _4, ref _5);
		string text = _3 + "/" + _2;
		string text2 = _5 + "/" + _4;
		m_monsterText.text = UIUtility.AddColorTag(text.ToString(), (_2 == _3) ? m_greenColor : Color.white);
		m_treasureText.text = UIUtility.AddColorTag(text2.ToString(), (_4 == _5) ? m_greenColor : Color.white);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
