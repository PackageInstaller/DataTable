using UnityEngine;
using UnityEngine.UI;

public class BattleCardTalentItemCtrl : HotBehaviour
{
	public Text Talent;

	public RawImage BG;

	public bool IsChangeSize;

	public static BattleCardTalentItemCtrl Show(GameObject parent, string path)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, path, -1, string.Empty).GetHotComponent<BattleCardTalentItemCtrl>();
	}

	public void Init(string talent)
	{
		Talent.text = talent;
		if (IsChangeSize)
		{
			FontAreaChanges(Talent);
		}
	}

	public void InitWithChangeBG(string talent, string picturePath)
	{
		Talent.text = talent;
		WMResourcesHelper.LoadTextureToRawImage(BG, picturePath, (Texture rst) =>
		{
			BG.SetNativeSize();
		});
		if (IsChangeSize)
		{
			FontAreaChanges(Talent);
		}
	}

	private void FontAreaChanges(Text text)
	{
		RectTransform rectTransform = text.rectTransform;
		rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, rectTransform.rect.size.y);
		rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, text.preferredWidth);
		FatherAreaChanges(text);
	}

	private void FatherAreaChanges(Text text)
	{
		RectTransform component = gameObject.GetComponent<RectTransform>();
		Vector2 size = component.rect.size;
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size.y);
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, text.preferredWidth + size.x * 0.23f);
	}
}
