using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkillCutinType1 : SkillCutinBase
{
	private const int MAX_SIZE = 80;

	private const int MIN_SIZE = 40;

	private const int MIN_LENGTH = 16;

	private const int MAX_LENGTH = 30;

	private RawImage headIcon;

	private Text skillNameText;

	private Text skillNameShadowText;

	private Text dialogueText;

	public static SkillCutinType1 Create(Transform parent)
	{
		Transform transform = Common.AddChild(parent, "ScenePrefabs/Battle/BattleUI/BattleCutin_1.prefab");
		SkillCutinType1 skillCutinType = transform.gameObject.AddHotComponent<SkillCutinType1>();
		skillCutinType.Init();
		return skillCutinType;
	}

	protected override void Init()
	{
		base.Init();
		headIcon = transform.Find("headicon").GetComponent<RawImage>();
		skillNameText = transform.Find("BG/text/Text").GetComponent<Text>();
		skillNameShadowText = transform.Find("BG/text/Text_shadow").GetComponent<Text>();
		dialogueText = transform.Find("BG/dialogue_text").GetComponent<Text>();
		Hide();
	}

	protected override void RefreshUI(SkillBase skillBase, BaseUnitCtrl caster)
	{
		gameObject.SetActive(value: true);
		List<string> list = new List<string>();
		foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in LogicCache.DicCardCommanderConfig)
		{
			IReadOnlyDictionary<string, string> value = item.Value;
			list.Add(value.get_Item("id"));
		}
		PlayerModel model = LocalPlayer.inst.model;
		string text = caster.model.skinId.ToString();
		if (model.sex == 1 && list.Contains(caster.model.cardId.ToString().Substring(0, 4)))
		{
			text += "_f";
		}
		WMResourcesHelper.LoadTextureToRawImage(headIcon, "Textures/CardFace/CutinHead/headicon_01/ui-zd-dxg-" + caster.model.cardId + "_" + text + ".png", (Texture tex) =>
		{
			headIcon.SetNativeSize();
		});
		skillNameText.text = skillBase.Name;
		skillNameShadowText.text = skillBase.Name;
		dialogueText.text = skillBase.GetCutinDialogue(caster.model.cardId);
		int length = dialogueText.text.Length;
		float value2 = ((float)length - 16f) / 14f;
		value2 = Mathf.Clamp01(value2);
		float f = Mathf.Lerp(80f, 40f, value2);
		dialogueText.fontSize = Mathf.RoundToInt(f);
	}

	protected override void Hide()
	{
		headIcon.gameObject.SetActive(value: false);
		gameObject.SetActive(value: false);
	}
}
