using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MonsterInfoItemCtrl : HotBehaviour
{
	public RawImage Monster;

	public Text Name;

	public TextMeshProUGUI Info;

	public GameObject New;

	public Text Lv;

	private float _size;

	private bool isShow;

	public static MonsterInfoItemCtrl Show(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/ChapterStoryLine/MonsterInfoItem.prefab", -1, string.Empty).GetHotComponent<MonsterInfoItemCtrl>();
	}

	public void Init(string monsterId, bool isNew, int eliteLv, int lv)
	{
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(int.Parse(monsterId), LogicCache.DicMonsterConfig);
		Name.text = dicByKey.get_Item("number_normal");
		Info.text = dicByKey.get_Item("detailed_desc");
		WMResourcesHelper.LoadTextureToRawImage(Monster, "Textures/MonsterFace/" + dicByKey.get_Item("head1") + ".png", (Texture tex) =>
		{
			Monster.SetNativeSize();
		});
		New.SetActive(isNew);
		if (eliteLv == 0)
		{
			Lv.text = HotBehaviour.LANG("20") + lv;
			return;
		}
		Lv.text = HotBehaviour.LANG("47") + eliteLv + " " + lv + HotBehaviour.LANG("1632");
	}

	private void FontAreaChanges(TextMeshProUGUI text)
	{
		RectTransform component = text.GetComponent<RectTransform>();
		Vector2 size = component.rect.size;
		_size = 180f;
		if (!(text.preferredHeight < 100f))
		{
			component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x);
			component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, text.preferredHeight);
			RectTransform component2 = transform.GetComponent<RectTransform>();
			component2.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, component2.rect.size.x);
			component2.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, text.preferredHeight + 70f);
			_size = text.preferredHeight + 70f + 10f;
		}
	}

	public float GetSize()
	{
		return _size;
	}
}
