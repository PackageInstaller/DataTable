using System;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATPanelCollectionItemUICtrl : UIControllerBase
{
	private int m_itemId;

	private int m_specialCollectionItemType;

	private string m_iconPath;

	private string m_headFramePath;

	private string m_nameplatePath;

	private string m_name;

	private string m_desc;

	private int m_count;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./ItemImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_headFrameDummy;

	[AutoBind("./PatternGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tag;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemBtn.AddClickListener(OnItemClick);
	}

	public void FillInfo(int _1, int _1)
	{
		if (!Enum.IsDefined(typeof(SpecialCollectionItemType), _1))
		{
			Debug.LogError("specialCollectionItemType not defined in SpecialCollectionItemType: " + _1);
			return;
		}
		m_specialCollectionItemType = _1;
		m_itemId = _1;
		bool flag = false;
		string text = string.Empty;
		m_headFramePath = string.Empty;
		m_nameplatePath = string.Empty;
		m_iconPath = string.Empty;
		if (m_icon.transform.childCount > 0)
		{
			UnityEngine.Object.Destroy(m_icon.transform.GetChild(0).gameObject);
		}
		switch ((SpecialCollectionItemType)_1)
		{
		case SpecialCollectionItemType.SpecialCollectionItemType_HeadFrame:
		{
			flag = GameStaticVar.gamePlayer._0024DED().Contains(_1);
			ConfigDataHeadFrameInfo configDataHeadFrameInfo = ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(_1);
			GameObject asset2 = AssetUtility.GetAsset<GameObject>(configDataHeadFrameInfo.ResourcePath);
			if (asset2 != null)
			{
				GameObjectInstanteUtil.Instantiate(asset2, m_headFrameDummy).GetComponent<CommonUIStateController>().SetToUIStateExtra(flag ? "Normal" : "Grey");
			}
			m_headFramePath = configDataHeadFrameInfo.ResourcePath;
			m_name = configDataHeadFrameInfo.Name;
			m_desc = configDataHeadFrameInfo.Desc;
			m_count = (flag ? 1 : 0);
			text = StringTableId.StringTableId_SpecialCollectionHeadFrame.GetString();
			m_icon.enabled = false;
			break;
		}
		case SpecialCollectionItemType.SpecialCollectionItemType_Nameplate:
		{
			flag = GameStaticVar.gamePlayer._0024ReD().Contains(_1);
			ConfigDataNameplateInfo configDataNameplateInfo = ConfigDataLoader.Instance.GetConfigDataNameplateInfo(_1);
			GameObject asset = AssetUtility.GetAsset<GameObject>(configDataNameplateInfo.ResourcePath);
			if (asset != null)
			{
				CommonUIStateController component = GameObjectInstanteUtil.Instantiate(asset, m_headFrameDummy).GetComponent<CommonUIStateController>();
				bool flag2 = component.GetUIStateDescByName("Grey") != null;
				string text2;
				if (flag)
				{
					text2 = "Normal";
				}
				else
				{
					text2 = (flag2 ? "Grey" : "Unavailable");
				}
				component.SetToUIStateExtra(text2);
			}
			m_nameplatePath = configDataNameplateInfo.ResourcePath;
			m_name = configDataNameplateInfo.Name;
			m_desc = configDataNameplateInfo.Desc;
			m_count = -1;
			text = StringTableId.StringTableId_SpecialCollectionNameplate.GetString();
			m_icon.enabled = false;
			break;
		}
		case SpecialCollectionItemType.SpecialCollectionItemType_Pet:
		{
			ConfigDataPetInfo configDataPetInfo = ConfigDataLoader.Instance.GetConfigDataPetInfo(_1);
			m_iconPath = configDataPetInfo.Icon;
			m_icon.sprite = AssetUtility.GetSprite(configDataPetInfo.Icon);
			m_icon.enabled = true;
			flag = GameStaticVar.gamePlayer._0024EED().Contains(_1);
			m_name = configDataPetInfo.Name;
			m_desc = configDataPetInfo.Desc;
			m_count = (flag ? 1 : 0);
			text = StringTableId.StringTableId_SpecialCollectionPet.GetString();
			break;
		}
		case SpecialCollectionItemType.SpecialCollectionItemType_EnchantmentScroll:
		{
			ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_1);
			m_iconPath = configDataEnchantmentScrollInfo.Icon;
			m_icon.sprite = AssetUtility.GetSprite(configDataEnchantmentScrollInfo.Icon);
			m_icon.enabled = true;
			m_name = configDataEnchantmentScrollInfo.Name;
			m_desc = configDataEnchantmentScrollInfo.Desc;
			m_count = GameStaticVar.gamePlayer._0024MOd(_1, ItemType.ItemType_EnchantmentScroll);
			flag = m_count > 0;
			text = StringTableId.StringTableId_SpecialCollectionEnchantmentScroll.GetString();
			break;
		}
		}
		m_tag.SetTextSafely(text);
		m_itemState.SetToUIStateExtra(flag ? "Common" : "Grey");
	}

	private void OnItemClick()
	{
		if (m_specialCollectionItemType == 4)
		{
			CommonUITask.Instance.ShowItemDescView(ItemType.ItemType_EnchantmentScroll, m_itemId, gameObject);
		}
		else
		{
			CommonUITask.Instance.ShowSpecialDescInfo(m_iconPath, m_name, m_desc, m_count, gameObject, 0, m_headFramePath, m_nameplatePath);
		}
	}
}
