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

	public void FillInfo(int p1, int p2)
	{
		if (!Enum.IsDefined(typeof(SpecialCollectionItemType), p1))
		{
			Debug.LogError("specialCollectionItemType not defined in SpecialCollectionItemType: " + p1);
			return;
		}
		m_specialCollectionItemType = p1;
		m_itemId = p2;
		bool flag = false;
		string p3 = string.Empty;
		m_headFramePath = string.Empty;
		m_nameplatePath = string.Empty;
		m_iconPath = string.Empty;
		if (m_icon.transform.childCount > 0)
		{
			UnityEngine.Object.Destroy(m_icon.transform.GetChild(0).gameObject);
		}
		switch ((SpecialCollectionItemType)p1)
		{
		case SpecialCollectionItemType.SpecialCollectionItemType_HeadFrame:
		{
			flag = GameStaticVar.gamePlayer._0024eKD().Contains(p2);
			ConfigDataHeadFrameInfo configDataHeadFrameInfo = ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(p2);
			GameObject asset2 = AssetUtility.GetAsset<GameObject>(configDataHeadFrameInfo.ResourcePath);
			if (asset2 != null)
			{
				GameObjectInstanteUtil.Instantiate(asset2, m_headFrameDummy).GetComponent<CommonUIStateController>().SetToUIStateExtra(flag ? "Normal" : "Grey");
			}
			m_headFramePath = configDataHeadFrameInfo.ResourcePath;
			m_name = configDataHeadFrameInfo.Name;
			m_desc = configDataHeadFrameInfo.Desc;
			m_count = (flag ? 1 : 0);
			p3 = StringTableId.StringTableId_SpecialCollectionHeadFrame.GetString();
			m_icon.enabled = false;
			break;
		}
		case SpecialCollectionItemType.SpecialCollectionItemType_Nameplate:
		{
			flag = GameStaticVar.gamePlayer._0024skD().Contains(p2);
			ConfigDataNameplateInfo configDataNameplateInfo = ConfigDataLoader.Instance.GetConfigDataNameplateInfo(p2);
			GameObject asset = AssetUtility.GetAsset<GameObject>(configDataNameplateInfo.ResourcePath);
			if (asset != null)
			{
				CommonUIStateController component = GameObjectInstanteUtil.Instantiate(asset, m_headFrameDummy).GetComponent<CommonUIStateController>();
				bool flag2 = component.GetUIStateDescByName("Grey") != null;
				string p4;
				if (flag)
				{
					p4 = "Normal";
				}
				else
				{
					p4 = (flag2 ? "Grey" : "Unavailable");
				}
				component.SetToUIStateExtra(p4);
			}
			m_nameplatePath = configDataNameplateInfo.ResourcePath;
			m_name = configDataNameplateInfo.Name;
			m_desc = configDataNameplateInfo.Desc;
			m_count = -1;
			p3 = StringTableId.StringTableId_SpecialCollectionNameplate.GetString();
			m_icon.enabled = false;
			break;
		}
		case SpecialCollectionItemType.SpecialCollectionItemType_Pet:
		{
			ConfigDataPetInfo configDataPetInfo = ConfigDataLoader.Instance.GetConfigDataPetInfo(p2);
			m_iconPath = configDataPetInfo.Icon;
			m_icon.sprite = AssetUtility.GetSprite(configDataPetInfo.Icon);
			m_icon.enabled = true;
			flag = GameStaticVar.gamePlayer._0024fKD().Contains(p2);
			m_name = configDataPetInfo.Name;
			m_desc = configDataPetInfo.Desc;
			m_count = (flag ? 1 : 0);
			p3 = StringTableId.StringTableId_SpecialCollectionPet.GetString();
			break;
		}
		case SpecialCollectionItemType.SpecialCollectionItemType_EnchantmentScroll:
		{
			ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(p2);
			m_iconPath = configDataEnchantmentScrollInfo.Icon;
			m_icon.sprite = AssetUtility.GetSprite(configDataEnchantmentScrollInfo.Icon);
			m_icon.enabled = true;
			m_name = configDataEnchantmentScrollInfo.Name;
			m_desc = configDataEnchantmentScrollInfo.Desc;
			m_count = GameStaticVar.gamePlayer._0024Sud(p2, ItemType.ItemType_EnchantmentScroll);
			flag = m_count > 0;
			p3 = StringTableId.StringTableId_SpecialCollectionEnchantmentScroll.GetString();
			break;
		}
		}
		m_tag.SetTextSafely(p3);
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
