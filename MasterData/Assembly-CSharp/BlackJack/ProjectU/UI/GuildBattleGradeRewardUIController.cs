using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Client;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleGradeRewardUIController : UIControllerBase
{
	private GameObjectPool<GuildBattleGradeRewardItemUIController> m_itemPool = new GameObjectPool<GuildBattleGradeRewardItemUIController>();

	private List<GameObject> m_starBgList = new List<GameObject>();

	private List<GameObject> m_starList = new List<GameObject>();

	[AutoBind("./ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./PlayerInfoGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_guildName;

	[AutoBind("./PlayerInfoGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_gradeName;

	[AutoBind("./PlayerInfoGroup/CharImage/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./PlayerInfoGroup/CharImage/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./PlayerInfoGroup/CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_frameImage;

	[AutoBind("./PlayerInfoGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_gradeImage;

	[AutoBind("./PlayerInfoGroup/StarGroup/BGGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starBgRoot;

	[AutoBind("./PlayerInfoGroup/StarGroup/StarImageGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starRoot;

	public event Action<GuildBattleGrade, int> EventOnRewardBoxClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_starBgList.Clear();
		m_starList.Clear();
		m_starBgList.AddRange(m_starBgRoot.GetChildren());
		m_starList.AddRange(m_starRoot.GetChildren());
		foreach (GameObject star in m_starList)
		{
			star.SetActiveSafely(p2: false);
		}
	}

	public void InitItemPool(GameObject p1)
	{
		GameObjectUtility.AddControllerToGameObject<GuildBattleGradeRewardItemUIController>(p1);
		m_itemPool.Setup(p1, m_itemRoot);
	}

	public void UpdatePanel()
	{
		IGuild guild = GameStaticVar.playerContext.GamePlayer._0024oyd();
		GuildBattleEntityBasicInfo basicInfo = GameStaticVar.playerContext.GamePlayer._0024oyd().GetGuildBattleEntityStaticInfo().BasicInfo;
		m_guildName.text = guild._0024RBC();
		UIUtility.SetPlayerHeadIcon(guild._0024YcC().Summary, m_charImage, m_rarityImage, m_frameImage);
		GuildBattleGrade p = GuildBattleGrade.GuildBattleGrade_Unknow;
		int p2 = 0;
		GuildBattleUtil.ParseGradeScore(basicInfo.GradeScore, out p, out p2);
		if (p == GuildBattleGrade.GuildBattleGrade_Unknow)
		{
			return;
		}
		ConfigDataGuildBattleGradeInfo configDataGuildBattleGradeInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattleGradeInfo((int)p);
		m_gradeName.text = ConfigDataUtils._0024Shb(configDataGuildBattleGradeInfo.NameStrKey);
		m_gradeImage.sprite = AssetUtility.GetSprite(configDataGuildBattleGradeInfo.ResPath);
		for (int i = 0; i < m_starBgList.Count; i++)
		{
			m_starBgList.get_Item(i).SetActiveSafely(i < configDataGuildBattleGradeInfo.StarLimit);
			if (i < m_starList.Count)
			{
				m_starList.get_Item(i).SetActiveSafely(i < p2);
			}
		}
		List<ConfigDataGuildBattleGradeInfo> list = new List<ConfigDataGuildBattleGradeInfo>();
		list.AddRange(ConfigDataLoader.Instance.GetAllConfigDataGuildBattleGradeInfo().Values);
		list.Sort((ConfigDataGuildBattleGradeInfo configDataGuildBattleGradeInfo3, ConfigDataGuildBattleGradeInfo configDataGuildBattleGradeInfo2) => configDataGuildBattleGradeInfo2.ID - configDataGuildBattleGradeInfo3.ID);
		int num = 0;
		m_itemPool.Deactive();
		foreach (ConfigDataGuildBattleGradeInfo item in list)
		{
			bool p3 = false;
			GuildBattleGradeRewardItemUIController guildBattleGradeRewardItemUIController = m_itemPool.Allocate(out p3);
			if (p3)
			{
				guildBattleGradeRewardItemUIController.Init(OnItemClick);
			}
			guildBattleGradeRewardItemUIController.UpdateItem(num, item);
			num++;
		}
	}

	private void OnItemClick(GuildBattleGrade p1, int p2)
	{
		if (EventOnRewardBoxClick != null)
		{
			EventOnRewardBoxClick(p1, p2);
		}
	}
}
