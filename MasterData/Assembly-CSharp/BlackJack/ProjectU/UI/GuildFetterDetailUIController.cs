using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildFetterDetailUIController : UIControllerBase
{
	public class FetterDescItemUIController : UIControllerBase
	{
		[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
		protected CommonUIStateController m_mainUIState;

		[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
		protected Text m_title;

		[AutoBind("./LevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
		protected Text m_level;

		[AutoBind("./ScrollRect/ViewPort/Desc/Text", AutoBindAttribute.InitState.NotInit, false)]
		protected Text m_desc;

		public void UpdateView(ConfigDataGuildBattleFetterInfo _1, int _1)
		{
			m_title.text = _1.Title;
			m_level.text = _1.UnlockActorCount.ToString();
			m_desc.text = _1.Description;
			m_mainUIState.SetToUIStateExtra((_1 < _1.UnlockActorCount) ? "Gray" : "Normal");
			gameObject.SetActiveSafely(_1: true);
		}

		public void Hide()
		{
			gameObject.SetActiveSafely(_1: false);
		}
	}

	private readonly List<FetterDescItemUIController> m_fetterDescCtrlList = new List<FetterDescItemUIController>();

	[AutoBind("./Close", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_closeButton;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./Root/FetterName/Icon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_icon;

	[AutoBind("./Root/FetterName/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_levelText;

	[AutoBind("./Root/FetterName/NameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_nameText;

	[AutoBind("./Root/ListGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_listGroup;

	[AutoBind("./Root/ListGroup/SkillDescItem", AutoBindAttribute.InitState.Inactive, false)]
	protected GameObject m_skillDescItemPrefab;

	public void UpdateFetterDescInfo(int _1, int _1)
	{
		m_mainUIState.SetToUIStateExtra("ShowNormal");
		m_levelText.text = _1.ToString();
		ConfigDataGuildFetterInfo configDataGuildFetterInfo = ConfigDataLoader.Instance.GetConfigDataGuildFetterInfo(_1);
		if (configDataGuildFetterInfo != null)
		{
			m_nameText.text = configDataGuildFetterInfo.FetterName;
			m_icon.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(configDataGuildFetterInfo.FetterIcon);
		}
		m_fetterDescCtrlList.ForEach((FetterDescItemUIController fetterDescItemUIController) =>
		{
			fetterDescItemUIController.Hide();
		});
		List<ConfigDataGuildBattleFetterInfo> list = new List<ConfigDataGuildBattleFetterInfo>();
		foreach (KeyValuePair<int, ConfigDataGuildBattleFetterInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataGuildBattleFetterInfo())
		{
			if (item2.Value.FetterAttrType == (GuildBattleFetterAttrType)_1)
			{
				list.Add(item2.Value);
			}
		}
		for (int num = 0; num < list.Count; num++)
		{
			if (m_fetterDescCtrlList.Count <= num)
			{
				FetterDescItemUIController item = GameObjectUtility.AddControllerToGameObject<FetterDescItemUIController>(GameObjectInstanteUtil.Instantiate(m_skillDescItemPrefab, m_listGroup));
				m_fetterDescCtrlList.Add(item);
			}
			m_fetterDescCtrlList.get_Item(num).UpdateView(list.get_Item(num), _1);
		}
	}
}
