using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MultiRaidBuffsPanelCtrl : WMBaseDialog
{
	public RawImage BG;

	public Text BuffDesc;

	public static MultiRaidBuffsPanelCtrl GetPanel()
	{
		MultiRaidBuffsPanelCtrl hotComponent = LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/ChapterScene/MultiRaidBuffsPanel", -1, string.Empty).GetHotComponent<MultiRaidBuffsPanelCtrl>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void Init()
	{
		EffectUtils.ShowBlurEffect(gameObject, BG, () =>
		{
			int raid_buffer_id = LocalPlayer.inst.model.raid_buffer_id;
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicSkillStatus.get_Item(raid_buffer_id.ToString());
			BuffDesc.text = readOnlyDictionary.get_Item("desc");
			FontAreaChanges(BuffDesc);
		});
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
		RectTransform component = text.transform.parent.GetComponent<RectTransform>();
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, component.rect.size.x);
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, text.preferredHeight + 311f);
	}

	public void OnClickClose()
	{
		HotBehaviour.Destroy(gameObject);
	}
}
