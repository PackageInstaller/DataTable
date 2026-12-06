using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BuffInfoItemCtrl : HotBehaviour
{
	public GameObject BuffParent;

	public Text Lv;

	public Text Desc;

	public RawImage BuffIcon;

	private BuffIconCtrl _itemCtrl;

	public static BuffInfoItemCtrl Show(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Battle/BattleCardInfo/BuffInfoItem", -1, string.Empty).GetHotComponent<BuffInfoItemCtrl>();
	}

	public void Init(BaseSkillStatus buff)
	{
		BuffIcon.gameObject.SetActive(value: false);
		if (_itemCtrl == null)
		{
			_itemCtrl = BuffIconCtrl.Show(BuffParent);
		}
		_itemCtrl.Init(buff);
		Desc.text = "<color=#0080ff>" + buff.GetStatusName() + "</color>\r\n" + buff.GetStatusDesc();
		FontAreaChanges(Desc);
	}

	public void InitWithStatus(StatusData buff)
	{
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(buff.Id.ToString(), LogicCache.DicSkillStatus);
		WMResourcesHelper.LoadTextureToRawImage(BuffIcon, "BuffIcon/" + dicByKey.get_Item("icon") + ".png", (Texture rst) =>
		{
			BuffIcon.SetNativeSize();
		});
		Desc.text = "<color=#0080ff>" + dicByKey.get_Item("name") + "</color>\t" + dicByKey.get_Item("desc");
		FontAreaChanges(Desc);
	}

	private void FontAreaChanges(Text text)
	{
		RectTransform component = text.GetComponent<RectTransform>();
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, component.rect.size.x);
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, text.preferredHeight);
		FatherAreaChanges(text);
	}

	private void FatherAreaChanges(Text text)
	{
		RectTransform component = gameObject.GetComponent<RectTransform>();
		Vector2 vector = new Vector2(510f, 92f);
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, vector.x);
		if (!(text.preferredHeight + vector.y * 0.5f < vector.y))
		{
			component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, text.preferredHeight + vector.y * 0.5f);
		}
	}
}
