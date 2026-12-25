using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueEnterRelicItemUIController : ScrollItemBaseUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./TipsButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_tipButton;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./ChooseImage", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_selectTrans;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockTipText;

	public int RelicId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_tipButton.OnClick.AddListener(OnTipButtonClick);
	}

	public void UpdateView(int p1)
	{
		RelicId = p1;
		ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = ConfigDataLoader.Instance.GetConfigDataXiyouRelicsInfo(p1);
		if (configDataXiyouRelicsInfo != null)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataXiyouRelicsInfo.ItemId);
			m_iconImage.sprite = ((configDataItemInfo != null) ? AssetUtility.GetSprite(configDataItemInfo.ItemIcon) : null);
			XiYouRogueUIUtil.SetRelicRarityImage(configDataItemInfo.Rarity, null, m_rarityImage);
			m_unlockTipText.SetTextSafely(configDataXiyouRelicsInfo.UnlockDesc);
			m_mainStateCtrl.SetToUIStateExtra(XiYouRogueEnterRelicsSelectUIController.IsRelicUnlock(p1) ? "Common" : "Gray");
		}
	}

	public void UpdateSelect(int p1)
	{
		m_selectTrans.SetActiveSafely(p1 == RelicId);
	}

	private void OnTipButtonClick()
	{
		XiYouRelicTipUITask.StartUITask(null, RelicId, gameObject, null);
	}
}
