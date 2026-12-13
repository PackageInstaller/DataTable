using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.RewardToastUI;

public class RewardToastView : BaseToastView<RewardToastData>
{
	[AutoBind("./Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtInfo;

	[AutoBind("./Detail/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgIcon;

	protected override string PathOfAnimStateCtrl => "./Detail";

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetEmpty();
	}

	public void SetEmpty()
	{
		m_txtInfo.SetTextSafely(string.Empty);
		m_imgIcon.SetSpriteSafely(null);
	}

	public override void Inflate(IToastData _1)
	{
		base.Inflate(_1);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_data.ItemId);
		string text = ((configDataItemInfo != null) ? ConfigDataUtils._0024kGb(configDataItemInfo.ItemNameStrKey) : "???");
		if (m_data.ItemCount > 0)
		{
			m_txtInfo.SetTextSafely($"{text}×{m_data.ItemCount}");
		}
		else
		{
			m_txtInfo.SetTextSafely(text);
		}
		Sprite sprite = ((configDataItemInfo != null) ? AssetUtility.GetSprite(configDataItemInfo.ItemIcon) : null);
		m_imgIcon.SetSpriteSafely(sprite);
	}

	public override void Play(Action _1)
	{
		base.Play(_1);
		if (!(m_animStateCtrl != null))
		{
			return;
		}
		m_animStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			SetActive(_1: false);
			if (_1 != null)
			{
				_1();
			}
		});
	}
}
