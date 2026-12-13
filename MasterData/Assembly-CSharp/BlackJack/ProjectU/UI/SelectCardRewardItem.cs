using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SelectCardRewardItem : UIControllerBase, IPointerClickHandler, IEventSystemHandler
{
	public bool m_isNew;

	public BagItem m_item;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./State", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_changeUIState;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgIcon;

	[AutoBind("./QualityImg", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgQuality;

	[AutoBind("./PieceIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgItem;

	[AutoBind("./PieceIcon/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCount;

	[AutoBind("./StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_starState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void ShowData(BagItem _1, bool _1)
	{
		m_isNew = _1;
		m_txtCount.text = _1.m_count.ToString();
		m_item = _1;
		if (_1.m_type == ItemType.ItemType_CharacterFragment)
		{
			int num = CharacterUtil.FragmentToCharId(_1.m_itemId);
			CharacterUtil.GetCharIcon(num, _1: true);
			UIUtility.SetSmallHeadIcon(m_imgIcon, m_imgQuality, num);
			m_imgItem.sprite = m_imgIcon.sprite;
			m_imgQuality.SetActiveSafely(_1: true);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
			m_starState.SetToUIStateExtra(configDataCharacterInfo.InitStar.ToString());
		}
		else if (_1.m_type == ItemType.ItemType_Character)
		{
			UIUtility.SetSmallHeadIcon(m_imgIcon, m_imgQuality, _1.m_itemId);
			m_imgItem.sprite = m_imgIcon.sprite;
			m_imgQuality.SetActiveSafely(_1: true);
			ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.m_itemId);
			m_starState.SetToUIStateExtra(configDataCharacterInfo2.InitStar.ToString());
		}
		else
		{
			Image imgIcon = m_imgIcon;
			Sprite sprite = (m_imgItem.sprite = AssetUtility.GetSprite(UIUtility.GetItemIcon(_1.m_itemId, _1.m_type)));
			imgIcon.sprite = sprite;
			m_imgQuality.SetActiveSafely(_1: false);
		}
		m_commonUIState.SetToUIStateExtra("Show");
		m_changeUIState.SetToUIStateExtra("Hero");
	}

	public void FinalStateChange()
	{
		if (m_isNew)
		{
			m_changeUIState.SetToUIStateExtra("HeroNew");
			return;
		}
		AudioPlayUtility.PlaySoundIndependently("UI_Drawcard_ResultItemFrag_Gather");
		m_changeUIState.SetToUIStateExtra("ChangeToPiece", _1: false, _1: true, delegate
		{
			m_imgQuality.SetActiveSafely(_1: false);
			Image imgIcon = m_imgIcon;
			Sprite sprite = (m_imgItem.sprite = AssetUtility.GetSprite(UIUtility.GetItemIcon(m_item.m_itemId, m_item.m_type)));
			imgIcon.sprite = sprite;
		});
		m_starState.SetActiveSafely(_1: false);
	}

	public void OnPointerClick(PointerEventData _1)
	{
		CommonUITask.Instance.ShowItemDescView(m_item.m_type, m_item.m_itemId, gameObject);
	}
}
