using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChallengePanelCtrl : HotBehaviour
{
	public RawImage Bg;

	public RawImage Title;

	public Text Describe;

	public GameObject ResContend;

	private CallBackVoid _onClickInter;

	private IReadOnlyDictionary<string, string> config;

	public static ChallengePanelCtrl GetItem(GameObject parent)
	{
		ChallengePanelCtrl hotComponent = LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/ChapterScene/ChallengePanel.prefab", -1, string.Empty).GetHotComponent<ChallengePanelCtrl>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void Init(int type, CallBackVoid onClickInter)
	{
		config = LogicCache.DicFirstPageConfig.get_Item(type);
		WMResourcesHelper.LoadTextureToRawImage(Bg, "Textures/ChapterScene/" + config.get_Item("bg_image").ToString() + ".png", (Texture tex) =>
		{
			Bg.SetNativeSize();
		});
		WMClientLanguage.SetLanguageTexture(Title, "Textures/Activity/" + config.get_Item("title_image").ToString() + ".png", (Texture tex) =>
		{
			Title.SetNativeSize();
		});
		_onClickInter = onClickInter;
		Describe.text = config.get_Item("desc").ToString();
		string[] array = config.get_Item("res_award").Split(';');
		for (int num = 0; num < array.Length; num++)
		{
			ChapterResItemCtrl item = ChapterResItemCtrl.GetItem(ResContend);
			item.ShowResUIWithoutCount(array[num], isJump: true, ChapterResItemBg.GoldenBg);
		}
	}

	public void OnClickInter()
	{
		if (_onClickInter != null)
		{
			_onClickInter();
		}
	}

	public void OpenExplain()
	{
		TrialActivityExplainDialogCtrl dialog = TrialActivityExplainDialogCtrl.GetDialog();
		dialog.Init(config.get_Item("title"), config.get_Item("panel_desc"));
	}
}
