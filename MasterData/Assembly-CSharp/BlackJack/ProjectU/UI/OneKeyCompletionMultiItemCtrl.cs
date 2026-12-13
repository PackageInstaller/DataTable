using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OneKeyCompletionMultiItemCtrl : UIControllerBase
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnItem;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./MoneyValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_amountText;

	public int NeedItemId { get; private set; }

	public ItemType NeedItemType { get; private set; }

	public int NeedItemCount { get; private set; }

	public GameObject IconGameObject => m_iconImage.gameObject;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Show(int _1, ItemType _1, int _1, int _1)
	{
		NeedItemId = _1;
		NeedItemType = _1;
		NeedItemCount = _1;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo != null)
		{
			m_iconImage.preserveAspect = true;
			m_iconImage.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
		}
		if (_1 < _1)
		{
			m_amountText.supportRichText = true;
			m_amountText.SetTextSafely(string.Format("<color={0}>{1}</color>/{2}", "#F43028", _1, _1));
		}
		else
		{
			m_amountText.supportRichText = true;
			m_amountText.SetTextSafely($"{_1}/{_1}");
		}
		gameObject.SetActiveSafely(_1: true);
	}

	public void SetBtnItemClickListener(Action<OneKeyCompletionMultiItemCtrl> _1)
	{
		if (_1 == null)
		{
			SetButtonClickListener("m_btnItem", null);
			return;
		}
		SetButtonClickListener("m_btnItem", (UIControllerBase uIControllerBase) =>
		{
			_1(uIControllerBase as OneKeyCompletionMultiItemCtrl);
		});
	}
}
