using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleGradeRewardItemUIController : UIControllerBase
{
	private GuildBattleGrade m_grade;

	public List<SimpleRewardBoxUIController> m_itemList = new List<SimpleRewardBoxUIController>();

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bgStateCtrl;

	[AutoBind("./LevelIconGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_gradeIcon;

	[AutoBind("./LevelIconGroup/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_gradeName;

	public event Action<GuildBattleGrade, int> EventOnItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemList.Clear();
		foreach (GameObject child in m_itemRoot.GetChildren())
		{
			m_itemList.Add(GameObjectUtility.AddControllerToGameObject<SimpleRewardBoxUIController>(child));
		}
	}

	public void Init(Action<GuildBattleGrade, int> p1)
	{
		EventOnItemClick = null;
		EventOnItemClick += p1;
	}

	public void UpdateItem(int p1, ConfigDataGuildBattleGradeInfo p2)
	{
		m_grade = p2.Grade;
		m_bgStateCtrl.SetToUIStateExtra((p1 % 2 == 0) ? "White" : "Normal");
		m_gradeIcon.sprite = AssetUtility.GetSprite(p2.ResPath);
		m_gradeName.text = ConfigDataUtils._0024Shb(p2.NameStrKey);
		for (int i = 0; i < m_itemList.Count; i++)
		{
			m_itemList.get_Item(i).Init(OnItemClick);
			m_itemList.get_Item(i).UpdateItem(i);
		}
	}

	private void OnItemClick(int p1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(m_grade, p1);
		}
	}
}
