using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATTurnTableItemUIController : MonoBehaviour
{
	private BagItem m_bagItemInfo;

	public CommonUIStateController m_stateCtrl;

	public CommonUIStateController m_itemCtrl;

	public ButtonEx m_itemBtn;

	public Transform m_skinParent;

	public Image m_itemImage;

	public Text m_itemCount;

	public Text m_itemName;

	private void Awake()
	{
		m_stateCtrl = GetComponent<CommonUIStateController>();
		m_itemCtrl = base.transform.Find("ItemGroup").GetComponent<CommonUIStateController>();
		m_itemBtn = base.transform.GetComponent<ButtonEx>();
		m_itemImage = base.transform.Find("ItemGroup/IconImage").GetComponent<Image>();
		m_itemCount = base.transform.Find("ItemGroup/ItemCountText").GetComponent<Text>();
		m_skinParent = base.transform.Find("ItemGroup/SkinIconDummy");
		Transform transform = base.transform.Find("NameText");
		if (null != transform)
		{
			m_itemName = transform.GetComponent<Text>();
		}
		m_itemBtn.onClick.AddListener(OnBtnClick);
	}

	public void ShowItemInfo(BagItem p1, string p2)
	{
		if (p1 != null)
		{
			ShowItemInfoWithoutGrade(p1);
			m_stateCtrl.SetToUIStateExtra((p2 == "SSR") ? "Top" : "Normal");
			if (null != m_itemName)
			{
				m_itemName.text = GetGradeTitle(p2);
			}
		}
	}

	public void ShowItemInfoWithoutGrade(BagItem p1)
	{
		m_bagItemInfo = p1;
		m_itemCtrl.SetToUIStateExtra((p1.m_type == ItemType.ItemType_CharacterSkin) ? "Skin" : "Item");
		if (p1.m_type == ItemType.ItemType_CharacterSkin)
		{
			GameObject gameObject = ((m_skinParent.childCount > 0) ? m_skinParent.GetChild(0).gameObject : null);
			if (null == gameObject)
			{
				gameObject = GameObjectInstanteUtil.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>(ConstDefine.m_skinItemResPath), m_skinParent);
			}
			gameObject.transform.Find("SkinIconImage").GetComponent<Image>().sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(p1.ItemConfig.ItemIcon);
		}
		else
		{
			m_itemCount.text = p1.m_count.ToString();
			m_itemImage.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(p1.ItemConfig.ItemIcon);
		}
	}

	private string GetGradeTitle(string p1)
	{
		int p2 = 3;
		switch (p1)
		{
		case "SSR":
			return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityTurnTableReward), ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityTurnTableReward_1));
		case "SR":
			p2 = 1;
			break;
		case "R":
			p2 = 2;
			break;
		}
		return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityTurnTableReward), UIUtility.GetChineseNumbers(p2));
	}

	private void OnBtnClick()
	{
		CommonItemIconUIController.ShowDefaultItemClickDesc(m_bagItemInfo.m_type, m_bagItemInfo.m_itemId, gameObject, m_bagItemInfo);
	}
}
