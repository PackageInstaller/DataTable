using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATTurnTableRewardItemUIController : MonoBehaviour
{
	private BagItem m_bagItemInfo;

	public CommonUIStateController m_stateCtrl;

	public ButtonEx m_itemBtn;

	public Transform m_skinParent;

	public Image m_itemImage;

	public Text m_itemCount;

	private void Awake()
	{
		m_stateCtrl = GetComponent<CommonUIStateController>();
		m_itemBtn = transform.GetComponent<ButtonEx>();
		m_itemImage = transform.Find("IconImage").GetComponent<Image>();
		m_itemCount = transform.Find("ItemCountText").GetComponent<Text>();
		m_skinParent = transform.Find("SkinIconDummy");
		m_itemBtn.onClick.AddListener(OnBtnClick);
	}

	public void ShowItemInfo(BagItem _1, bool _1)
	{
		if (_1 != null)
		{
			ShowItemInfoWithoutGrade(_1);
			m_stateCtrl.SetToUIStateExtra(_1 ? "Got" : "Normal");
		}
	}

	public void ShowItemInfoWithoutGrade(BagItem _1)
	{
		m_bagItemInfo = _1;
		m_skinParent.gameObject.SetActiveSafely(_1.m_type == ItemType.ItemType_CharacterSkin);
		m_itemCount.gameObject.SetActiveSafely(_1.m_type != ItemType.ItemType_CharacterSkin);
		m_itemImage.gameObject.SetActiveSafely(_1.m_type != ItemType.ItemType_CharacterSkin);
		if (_1.m_type == ItemType.ItemType_CharacterSkin)
		{
			GameObject gameObject = ((m_skinParent.childCount > 0) ? m_skinParent.GetChild(0).gameObject : null);
			if (null == gameObject)
			{
				gameObject = GameObjectInstanteUtil.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>(ConstDefine.m_skinItemResPath), m_skinParent);
			}
			gameObject.transform.Find("SkinIconImage").GetComponent<Image>().sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(_1.ItemConfig.ItemIcon);
		}
		else
		{
			m_itemCount.text = _1.m_count.ToString();
			m_itemImage.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(_1.ItemConfig.ItemIcon);
		}
	}

	private void OnBtnClick()
	{
		CommonItemIconUIController.ShowDefaultItemClickDesc(m_bagItemInfo.m_type, m_bagItemInfo.m_itemId, gameObject, m_bagItemInfo);
	}
}
