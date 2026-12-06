using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleMonsterInfoItemCtrl : HotBehaviour
{
	public RawImage Monster;

	public Text Name;

	public Text Info;

	public GameObject Line;

	public static BattleMonsterInfoItemCtrl Show(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Battle/BattleUI/BattleMonsterInfoItem.prefab", -1, string.Empty).GetHotComponent<BattleMonsterInfoItemCtrl>();
	}

	public void Init(string monsterId)
	{
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(int.Parse(monsterId), LogicCache.DicMonsterConfig);
		Name.text = dicByKey.get_Item("number_normal");
		if (WMClientLanguage.CurrentLanguage == Language.en)
		{
			Info.text = dicByKey.get_Item("desc");
		}
		else
		{
			Info.text = dicByKey.get_Item("desc").Replace(" ", "\u00a0");
		}
		if (WMClientLanguage.CurrentLanguage == Language.jp)
		{
		}
		FontAreaChanges(Info);
		WMResourcesHelper.LoadTextureToRawImage(Monster, "Textures/MonsterFace/" + dicByKey.get_Item("head1") + ".png", (Texture tex) =>
		{
			Monster.SetNativeSize();
		});
	}

	public float ReturnItemHeight()
	{
		RectTransform component = gameObject.GetComponent<RectTransform>();
		return component.sizeDelta.y;
	}

	private void FontAreaChanges(Text text)
	{
		RectTransform component = text.GetComponent<RectTransform>();
		Vector2 size = component.rect.size;
		if (!((double)text.preferredHeight < 88.164))
		{
			component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x);
			component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, text.preferredHeight);
			FatherAreaChanges(text);
		}
	}

	private void FatherAreaChanges(Text text)
	{
		RectTransform component = text.transform.parent.GetComponent<RectTransform>();
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, component.rect.size.x);
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, text.preferredHeight + 76f);
	}
}
