using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterInnerMatUIController : MonoBehaviour
{
	private ItemInfo m_itemInfo;

	public Action<CharacterInnerMatUIController> OnEventProp;

	public ItemInfo ItemInfo => m_itemInfo;

	private void Awake()
	{
		transform.Find("IconImage").gameObject.GetOrAddComponent<Button>().onClick.AddListener(() =>
		{
			if (OnEventProp != null)
			{
				OnEventProp(this);
			}
		});
	}

	public void ShowView(int p1, ItemInfo p2, Action<CharacterInnerMatUIController> p3 = null)
	{
		m_itemInfo = p2;
		OnEventProp = p3;
		if (p2 != null)
		{
			Image component = transform.Find("IconImage").GetComponent<Image>();
			Text component2 = transform.Find("MoneyValueText").GetComponent<Text>();
			Transform p4 = transform.Find("ZhuanShu");
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p2.ItemId);
			int p5 = 0;
			bool flag = SpecificMaterialUtility.HaveCorrespondingExclusiveMaterial(p1, p2.ItemId, out p5, out var _);
			p4.SetActiveSafely(flag);
			string format = "<color=#F39700FF>{0}</color>/{1}";
			string text = "<color=#23ed7dFF>{0}</color>/{1}";
			string text2 = "<color=#ffd553>{0}</color>/{1}";
			ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
			IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(p1);
			int num = 0;
			if (CharacterInnerUIUtil.InnerPointItemId == p2.ItemId)
			{
				string arg = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerNeedInnerPoinNumHint), p2.Count);
				string text3 = ((staticActor != null && staticActor._0024And() >= p2.Count) ? $"<color=#23ed7dFF>{arg}</color>" : $"<color=#F39700FF>{arg}</color>");
				component.sprite = AssetUtility.GetSprite(CharacterInnerUIUtil.selfPointPath);
				component2.text = text3;
			}
			else
			{
				num = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024Sud(p2.ItemId, p2.ItemType) : 0);
				num += p5;
				component.sprite = ((configDataItemInfo != null) ? AssetUtility.GetSprite(configDataItemInfo.ItemIcon) : null);
				string text4 = ((num >= p2.Count) ? string.Format(flag ? text2 : text, num, p2.Count) : string.Format(format, num, p2.Count));
				component2.text = text4;
			}
		}
	}
}
