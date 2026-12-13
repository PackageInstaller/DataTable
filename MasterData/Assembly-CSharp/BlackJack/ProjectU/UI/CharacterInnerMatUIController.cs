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

	public void ShowView(int _1, ItemInfo _1, Action<CharacterInnerMatUIController> _1 = null)
	{
		m_itemInfo = _1;
		OnEventProp = _1;
		if (_1 != null)
		{
			Image component = base.transform.Find("IconImage").GetComponent<Image>();
			Text component2 = base.transform.Find("MoneyValueText").GetComponent<Text>();
			Transform transform = base.transform.Find("ZhuanShu");
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.ItemId);
			int _2 = 0;
			bool flag = SpecificMaterialUtility.HaveCorrespondingExclusiveMaterial(_1, _1.ItemId, out _2, out var _);
			transform.SetActiveSafely(flag);
			string format = "<color=#F39700FF>{0}</color>/{1}";
			string text = "<color=#23ed7dFF>{0}</color>/{1}";
			string text2 = "<color=#ffd553>{0}</color>/{1}";
			ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
			IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(_1);
			int num = 0;
			if (CharacterInnerUIUtil.InnerPointItemId == _1.ItemId)
			{
				string arg = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_InnerNeedInnerPoinNumHint), _1.Count);
				string text3 = ((staticActor != null && staticActor._0024YLd() >= _1.Count) ? $"<color=#23ed7dFF>{arg}</color>" : $"<color=#F39700FF>{arg}</color>");
				component.sprite = AssetUtility.GetSprite(CharacterInnerUIUtil.selfPointPath);
				component2.text = text3;
			}
			else
			{
				num = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024Qtd(_1.ItemId, _1.ItemType) : 0);
				num += _2;
				component.sprite = ((configDataItemInfo != null) ? AssetUtility.GetSprite(configDataItemInfo.ItemIcon) : null);
				string text4 = ((num >= _1.Count) ? string.Format(flag ? text2 : text, num, _1.Count) : string.Format(format, num, _1.Count));
				component2.text = text4;
			}
		}
	}
}
