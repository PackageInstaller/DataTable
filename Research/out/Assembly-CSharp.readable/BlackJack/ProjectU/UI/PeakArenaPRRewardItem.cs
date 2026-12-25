using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaPRRewardItem : UIControllerBase
{
	public ConfigDataPeakArenaDanInfo DanCfg;

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./ItemDummyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rwdItemRoot;

	[AutoBind("./LevelIconDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goIconRoot;

	[AutoBind("./LevelNameGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lvNameState;

	[AutoBind("./LevelNameGroup/DengFengText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtDFName;

	[AutoBind("./LevelNameGroup/ZongShiText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtZSName;

	[AutoBind("./LevelNameGroup/HuangJinText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtHJName;

	[AutoBind("./LevelNameGroup/BaiYinText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtBYName;

	[AutoBind("./LevelNameGroup/QingTongText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtQTName;

	public void Show(ConfigDataPeakArenaDanInfo p1, int p2)
	{
		if (p2 % 2 == 0)
		{
			m_panelState.SetToUIStateExtra("White", p2: true);
		}
		else
		{
			m_panelState.SetToUIStateExtra("Normal", p2: true);
		}
		DanCfg = p1;
		ConfigDataMailInfo configDataMailInfo = ConfigDataLoader.Instance.GetConfigDataMailInfo(p1.DanRewardMailTemplateId);
		for (int i = 0; i < 4; i++)
		{
			if (configDataMailInfo != null)
			{
				if (i < configDataMailInfo.Attachments.Count)
				{
					CreateItem(i, configDataMailInfo.Attachments.get_Item(i));
				}
				else
				{
					CreateItem(i, null);
				}
			}
			else
			{
				CreateItem(i, null);
			}
		}
		PeakArenaUtils.AttachGradeIcon(p1.ID, m_goIconRoot.transform, p3: true);
		string text = ConfigDataUtils._0024Shb(p1.NameStrKey);
		switch (p1.DanGroup)
		{
		case 1:
			m_lvNameState.SetToUIStateExtra("Bronze", p2: true);
			m_txtQTName.text = text;
			break;
		case 2:
			m_lvNameState.SetToUIStateExtra("Silver", p2: true);
			m_txtBYName.text = text;
			break;
		case 3:
			m_lvNameState.SetToUIStateExtra("Golden", p2: true);
			m_txtHJName.text = text;
			break;
		case 4:
			m_lvNameState.SetToUIStateExtra("Master", p2: true);
			m_txtZSName.text = text;
			break;
		case 5:
			m_lvNameState.SetToUIStateExtra("Master", p2: true);
			m_txtZSName.text = text;
			break;
		case 6:
			m_lvNameState.SetToUIStateExtra("Top", p2: true);
			m_txtDFName.text = text;
			break;
		}
	}

	public void CreateItem(int p1, ItemInfo p2)
	{
		CommonItemIconUIController commonItemIconUIController = null;
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.name = gameObject.name + "_" + p1;
		commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
		commonItemIconUIController.Init();
		commonItemIconUIController.RegisterDefaultItemClick();
		RectTransform obj = commonItemIconUIController.transform as RectTransform;
		obj.anchorMin = Vector2.zero;
		obj.anchorMax = Vector2.one;
		Vector2 offsetMin = (obj.offsetMax = Vector2.zero);
		obj.offsetMin = offsetMin;
		gameObject.transform.SetParent(m_rwdItemRoot.transform, worldPositionStays: false);
		if (p2 != null)
		{
			commonItemIconUIController.SetItemInfo(p2, p2.Count > 0);
		}
		else
		{
			commonItemIconUIController.SetNoItemInfo();
		}
	}

	public void UpdateState(int p1)
	{
	}
}
