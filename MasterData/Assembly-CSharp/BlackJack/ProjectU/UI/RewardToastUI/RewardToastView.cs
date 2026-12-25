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

	public override void Inflate(IToastData p1)
	{
		base.Inflate(p1);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_data.ItemId);
		string text = ((configDataItemInfo != null) ? ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey) : "???");
		if (m_data.ItemCount > 0)
		{
			m_txtInfo.SetTextSafely($"{text}×{m_data.ItemCount}");
		}
		else
		{
			m_txtInfo.SetTextSafely(text);
		}
		Sprite p2 = ((configDataItemInfo != null) ? AssetUtility.GetSprite(configDataItemInfo.ItemIcon) : null);
		m_imgIcon.SetSpriteSafely(p2);
	}

	public override void Play(Action p1)
	{
		base.Play(p1);
		if (!(m_animStateCtrl != null))
		{
			return;
		}
		m_animStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			SetActive(p1: false);
			if (p1 != null)
			{
				p1();
			}
		});
	}
}
