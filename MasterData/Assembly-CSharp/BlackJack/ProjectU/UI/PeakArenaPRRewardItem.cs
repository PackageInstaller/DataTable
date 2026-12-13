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

	public void Show(ConfigDataPeakArenaDanInfo _1, int _1)
	{
		if (_1 % 2 == 0)
		{
			m_panelState.SetToUIStateExtra("White", true);
		}
		else
		{
			m_panelState.SetToUIStateExtra("Normal", true);
		}
		DanCfg = _1;
		ConfigDataMailInfo configDataMailInfo = ConfigDataLoader.Instance.GetConfigDataMailInfo(_1.DanRewardMailTemplateId);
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
		PeakArenaUtils.AttachGradeIcon(_1.ID, m_goIconRoot.transform, _1: true);
		string text = ConfigDataUtils._0024kGb(_1.NameStrKey);
		switch (_1.DanGroup)
		{
		case 1:
			m_lvNameState.SetToUIStateExtra("Bronze", true);
			m_txtQTName.text = text;
			break;
		case 2:
			m_lvNameState.SetToUIStateExtra("Silver", true);
			m_txtBYName.text = text;
			break;
		case 3:
			m_lvNameState.SetToUIStateExtra("Golden", true);
			m_txtHJName.text = text;
			break;
		case 4:
			m_lvNameState.SetToUIStateExtra("Master", true);
			m_txtZSName.text = text;
			break;
		case 5:
			m_lvNameState.SetToUIStateExtra("Master", true);
			m_txtZSName.text = text;
			break;
		case 6:
			m_lvNameState.SetToUIStateExtra("Top", true);
			m_txtDFName.text = text;
			break;
		}
	}

	public void CreateItem(int _1, ItemInfo _1)
	{
		CommonItemIconUIController commonItemIconUIController = null;
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.name = gameObject.name + "_" + _1;
		commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
		commonItemIconUIController.Init();
		commonItemIconUIController.RegisterDefaultItemClick();
		RectTransform obj = commonItemIconUIController.transform as RectTransform;
		obj.anchorMin = Vector2.zero;
		obj.anchorMax = Vector2.one;
		Vector2 offsetMin = (obj.offsetMax = Vector2.zero);
		obj.offsetMin = offsetMin;
		gameObject.transform.SetParent(m_rwdItemRoot.transform, worldPositionStays: false);
		if (_1 != null)
		{
			commonItemIconUIController.SetItemInfo(_1, _1.Count > 0);
		}
		else
		{
			commonItemIconUIController.SetNoItemInfo();
		}
	}

	public void UpdateState(int _1)
	{
	}
}
