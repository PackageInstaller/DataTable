using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_CatalogSuit : UIBase
{
	public UILabel label_suitName;

	public UI2DSprite sprite_suitIcon;

	public Transform[] suitItems;

	public UILabel label_effect_two;

	public UILabel label_effect_four;

	public UILabel label_story;

	public UILayoutTable layoutTable;

	private bool layout_dirty;

	public override void Init()
	{
		base.Init();
		GameData_EquipSuitGroup selectSuitGroup = Singleton<CatalogMgr>.Get().SelectSuitGroup;
		GLMisc.SetUI2DSprite(sprite_suitIcon, MonoSingleton<UIAtlasMgr>.Get().SuitGroup.GetSprite(selectSuitGroup.icon));
		GLMisc.SetText(label_suitName, selectSuitGroup.name);
		string[] suitGroupEffectText = GLMisc.GetSuitGroupEffectText(selectSuitGroup);
		if (suitGroupEffectText.Length != 0 && !string.IsNullOrEmpty(suitGroupEffectText[0]))
		{
			GLMisc.SetText(label_effect_two, string.Format(Localization.Get("UI_SuitGroupCount"), 2) + ":" + suitGroupEffectText[0]);
		}
		if (suitGroupEffectText.Length > 1 && !string.IsNullOrEmpty(suitGroupEffectText[1]))
		{
			GLMisc.SetActive(label_effect_four.parent, in_enable: true);
			GLMisc.SetText(label_effect_four, string.Format(Localization.Get("UI_SuitGroupCount"), 4) + ":" + suitGroupEffectText[1]);
		}
		else
		{
			GLMisc.SetActive(label_effect_four.parent, in_enable: false);
		}
		string[] array = selectSuitGroup.synthetic_item.Split("|");
		for (int i = 0; i < suitItems.Length; i++)
		{
			Transform transform = suitItems[i];
			if (i < array.Length && int.TryParse(array[i], out var result))
			{
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(result);
				GLMisc.SetUI2DSprite(transform, "sprite_icon", MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(data.icon));
				GLMisc.SetActive(transform, "sprite_icon", in_enable: true);
				GLMisc.SetActive(transform, "sprite_null", in_enable: false);
				if (i == 0)
				{
					GLMisc.SetText(label_story, GLMisc.ReplaceSpace(data.desc));
				}
			}
			else
			{
				GLMisc.SetActive(transform, "sprite_icon", in_enable: false);
				GLMisc.SetActive(transform, "sprite_null", in_enable: true);
			}
		}
		layout_dirty = true;
	}

	public override void Term()
	{
		base.Term();
	}

	protected override void UIUpdate()
	{
		if (layout_dirty)
		{
			layoutTable.Reposition();
			layout_dirty = false;
		}
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CatalogSuitTitle", PrefabName);
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}
}
