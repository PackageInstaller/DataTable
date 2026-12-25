using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueTalentGroupItemUIController : UIControllerBase
{
	private List<XiYouRogueTalentItemUIController> m_talentItemList = new List<XiYouRogueTalentItemUIController>();

	[AutoBind("./TitleGroup/ItemImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./TitleGroup/TagGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	public event Action<int> EventOnTalentItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_talentItemList.Clear();
		foreach (GameObject child in gameObject.GetChildren())
		{
			if (child.transform.name.Contains("IconPrefab"))
			{
				XiYouRogueTalentItemUIController xiYouRogueTalentItemUIController = GameObjectUtility.AddControllerToGameObject<XiYouRogueTalentItemUIController>(child);
				xiYouRogueTalentItemUIController.EventOnButtonClick += OnTalentItemClick;
				m_talentItemList.Add(xiYouRogueTalentItemUIController);
			}
		}
	}

	public void UpdateItem(int p1, List<int> p2)
	{
		ConfigDataXiyouFacultyGroupInfo configDataXiyouFacultyGroupInfo = ConfigDataLoader.Instance.GetConfigDataXiyouFacultyGroupInfo(p1);
		m_image.sprite = AssetUtility.GetSprite(configDataXiyouFacultyGroupInfo.Icon);
		m_nameText.text = configDataXiyouFacultyGroupInfo.Name;
		for (int i = 0; i < m_talentItemList.Count; i++)
		{
			if (i < p2.Count)
			{
				m_talentItemList.get_Item(i).UpdateItem(p2.get_Item(i));
			}
		}
	}

	public void RefreshItem()
	{
		foreach (XiYouRogueTalentItemUIController talentItem in m_talentItemList)
		{
			talentItem.UpdateItem(talentItem.TalentId);
		}
	}

	private void OnTalentItemClick(int p1)
	{
		if (EventOnTalentItemClick != null)
		{
			EventOnTalentItemClick(p1);
		}
	}
}
