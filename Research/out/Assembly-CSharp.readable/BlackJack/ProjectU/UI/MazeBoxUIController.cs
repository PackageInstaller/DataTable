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

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(int p1)
	{
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p1);
		m_nameText.text = configDataWorldMapInfo.Name;
		UIUtility.SetGameObjectChildrenActive(m_progressGroup, 0);
		if (configDataWorldMapInfo.Type == WorldMapType.WorldMapType_Maze2)
		{
			UpdateMaze2Info(configDataWorldMapInfo);
		}
		else
		{
			UpdateMonsterAndBoxNum(p1);
		}
	}

	private void UpdateMaze2Info(ConfigDataWorldMapInfo p1)
	{
		int p2 = 0;
		int p3 = 0;
		int p4 = 0;
		int p5 = 0;
		WorldMapUtil.GetMapGroupEventAndMonsterCount(p1.ID, ref p2, ref p3, ref p4, ref p5);
		string text = p5 + "/" + p4;
		m_treasureGroupText.text = UIUtility.AddColorTag(text.ToString(), (p4 == p5) ? m_greenColor : Color.white);
		ConfigDataMazeInfo configDataMazeInfo = null;
		foreach (ConfigDataMazeInfo value in ConfigDataLoader.Instance.GetAllConfigDataMazeInfo().Values)
		{
			if (value.WorldGroupID == p1.GroupId)
			{
				configDataMazeInfo = value;
				break;
			}
		}
		m_rollerGroup.SetActiveSafely(p2: true);
		m_stoneGroup.SetActiveSafely(p2: true);
		m_treasureGroup.SetActiveSafely(p2: true);
		if (configDataMazeInfo != null)
		{
			BagUtilty.GetItemNum(configDataMazeInfo.MirrortemId);
			RepeatedField<int> rollEventList = configDataMazeInfo.RollEventList;
			int count = rollEventList.FindAll((int p6) => GameStaticVar.gamePlayer._0024fXD(p6)).Count;
			RepeatedField<int> stoneEventList = configDataMazeInfo.StoneEventList;
			int count2 = stoneEventList.FindAll((int p6) => GameStaticVar.gamePlayer._0024fXD(p6)).Count;
			text = count + "/" + rollEventList.Count;
			m_rollText.text = UIUtility.AddColorTag(text, (count == rollEventList.Count) ? m_greenColor : Color.white);
			text = count2 + "/" + stoneEventList.Count;
			m_stoneText.text = UIUtility.AddColorTag(text, (count2 == stoneEventList.Count) ? m_greenColor : Color.white);
		}
	}

	private void UpdateMonsterAndBoxNum(int p1)
	{
		m_mosterGroup.SetActiveSafely(p2: true);
		m_treasure.SetActiveSafely(p2: true);
		int p2 = 0;
		int p3 = 0;
		int p4 = 0;
		int p5 = 0;
		WorldMapUtil.GetMapGroupEventAndMonsterCount(p1, ref p2, ref p3, ref p4, ref p5);
		string text = p3 + "/" + p2;
		string text2 = p5 + "/" + p4;
		m_monsterText.text = UIUtility.AddColorTag(text.ToString(), (p2 == p3) ? m_greenColor : Color.white);
		m_treasureText.text = UIUtility.AddColorTag(text2.ToString(), (p4 == p5) ? m_greenColor : Color.white);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
