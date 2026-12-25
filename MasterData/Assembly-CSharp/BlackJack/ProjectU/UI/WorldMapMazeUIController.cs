using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WorldMapMazeUIController : UIControllerBase
{
	private int m_mazeMapId;

	private PlayerCurrencyUIController m_currencyCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./PlayerCurrencyPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrencyPanel;

	[AutoBind("./LittleMap/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_mapText;

	[AutoBind("./LittleMap/SkipButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_skipButton;

	[AutoBind("./LittleMap/BossGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bossGroup;

	[AutoBind("./LittleMap/BossGroup/MosterGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_monsterText;

	[AutoBind("./LittleMap/BossGroup/TreasureGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_treasureText;

	[AutoBind("./LittleMap/ItemGroup/MirrorGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mirrorObj;

	[AutoBind("./LittleMap/ItemGroup/MirrorGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_mirrorText;

	[AutoBind("./LittleMap/ItemGroup/RollerGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rollerText;

	[AutoBind("./LittleMap/ItemGroup/StoneGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_stoneText;

	[AutoBind("./LittleMap/ItemGroup/TreasureGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_treasureGroupText;

	[AutoBind("./LittleMap/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup;

	private ConfigDataWorldMapInfo CurMapConf { get; set; }

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<int> EventOnSkip;

	public event Action<int> EventOnRecord;

	public event Action EventOnCharacter;

	public event Action EventOnBag;

	public event Action EventOnPlayerInfo;

	public UIProcess CreateShowUIProcess(int p1)
	{
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p1);
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, (configDataWorldMapInfo != null && configDataWorldMapInfo.Type == WorldMapType.WorldMapType_Maze) ? "Show1" : "Show2", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(int p1)
	{
		m_mazeMapId = p1;
		CurMapConf = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p1);
		m_mapText.text = CurMapConf.Name;
		UpdateTopInfo();
		m_currencyCtrl.UpdatePlayerResource();
	}

	public void ShowOrHidePanel(bool p1)
	{
		string text = ((CurMapConf != null && CurMapConf.Type == WorldMapType.WorldMapType_Maze) ? "Show1" : "Show2");
		m_panelState.SetToUIStateExtra(p1 ? text : "Hide");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_skipButton.onClick.AddListener(OnSkipBtnCb);
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(m_playerCurrencyPanel);
		m_currencyCtrl.InitDefaultCurrencyInfo();
		m_mirrorObj.SetActiveSafely(p2: false);
	}

	public override void Clear()
	{
		m_currencyCtrl.Clear();
		base.Clear();
	}

	public void SetBelongUITask(UITaskBase p1)
	{
		m_currencyCtrl.m_belongTask = p1;
	}

	private void UpdateTopInfo()
	{
		m_bossGroup.SetActiveSafely(p2: false);
		m_itemGroup.SetActiveSafely(p2: false);
		if (CurMapConf.Type == WorldMapType.WorldMapType_Maze)
		{
			m_bossGroup.SetActiveSafely(p2: true);
			UpdateMonsterAndBoxNum();
		}
		else
		{
			m_itemGroup.SetActiveSafely(p2: true);
			UpdateItemGroup();
		}
	}

	private void UpdateMonsterAndBoxNum()
	{
		int p = 0;
		int p2 = 0;
		int p3 = 0;
		int p4 = 0;
		WorldMapUtil.GetMapGroupEventAndMonsterCount(m_mazeMapId, ref p, ref p2, ref p3, ref p4);
		string text = p2 + "/" + p;
		string text2 = p4 + "/" + p3;
		Color color = new Color(0.4666f, 0.949f, 0.675f);
		m_monsterText.text = UIUtility.AddColorTag(text.ToString(), (p == p2) ? color : Color.white);
		m_treasureText.text = UIUtility.AddColorTag(text2.ToString(), (p3 == p4) ? color : Color.white);
	}

	private void UpdateItemGroup()
	{
		int p = 0;
		int p2 = 0;
		int p3 = 0;
		int p4 = 0;
		Color color = new Color(0.4666f, 0.949f, 0.675f);
		WorldMapUtil.GetMapGroupEventAndMonsterCount(m_mazeMapId, ref p, ref p2, ref p3, ref p4);
		string text = p4 + "/" + p3;
		m_treasureGroupText.text = UIUtility.AddColorTag(text.ToString(), (p3 == p4) ? color : Color.white);
		ConfigDataMazeInfo configDataMazeInfo = null;
		foreach (ConfigDataMazeInfo value in ConfigDataLoader.Instance.GetAllConfigDataMazeInfo().Values)
		{
			if (value.WorldGroupID == CurMapConf.GroupId)
			{
				configDataMazeInfo = value;
				break;
			}
		}
		if (configDataMazeInfo != null)
		{
			int num = (int)BagUtilty.GetItemNum(configDataMazeInfo.MirrortemId);
			RepeatedField<int> rollEventList = configDataMazeInfo.RollEventList;
			int count = rollEventList.FindAll((int p5) => m_playerContext.GamePlayer._0024fXD(p5)).Count;
			RepeatedField<int> stoneEventList = configDataMazeInfo.StoneEventList;
			int count2 = stoneEventList.FindAll((int p5) => m_playerContext.GamePlayer._0024fXD(p5)).Count;
			m_mirrorObj.SetActiveSafely(num != 0);
			m_mirrorText.text = num.ToString();
			text = count + "/" + rollEventList.Count;
			m_rollerText.text = UIUtility.AddColorTag(text, (count == rollEventList.Count) ? color : Color.white);
			text = count2 + "/" + stoneEventList.Count;
			m_stoneText.text = UIUtility.AddColorTag(text, (count2 == stoneEventList.Count) ? color : Color.white);
		}
	}

	private void OnSkipBtnCb()
	{
		if (!WorldMapUtil.IsMapGroupBattleAndBoxEventComplete(m_mazeMapId))
		{
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_MazeTip2), () =>
			{
				if (EventOnSkip != null)
				{
					EventOnSkip(m_mazeMapId);
				}
			}, null);
		}
		else if (EventOnSkip != null)
		{
			EventOnSkip(m_mazeMapId);
		}
	}

	private void OnReocrdBtnCb()
	{
		if (EventOnRecord != null)
		{
			EventOnRecord(m_mazeMapId);
		}
	}

	private void OnCharacterCb()
	{
		if (EventOnCharacter != null)
		{
			EventOnCharacter();
		}
	}

	private void OnBagCb()
	{
		if (EventOnBag != null)
		{
			EventOnBag();
		}
	}

	private void OnPlayerInfoCb()
	{
		if (EventOnPlayerInfo != null)
		{
			EventOnPlayerInfo();
		}
	}
}
