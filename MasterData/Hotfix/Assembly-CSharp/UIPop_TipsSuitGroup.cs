using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_TipsSuitGroup : UIBase
{
	public UI2DSprite sprite_icon;

	public UILabel label_groupName;

	public UILabel label_effect;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_UIPop_TipsSuitGroup_Refresh>(Refresh);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UIPop_TipsSuitGroup_Refresh>(Refresh);
	}

	public void Refresh(int groupId)
	{
		GameData_EquipSuitGroup data = Singleton<DataHub>.Get().GetData<GameData_EquipSuitGroup>(groupId);
		Sprite sprite = MonoSingleton<UIAtlasMgr>.Get().SuitGroup.GetSprite(data.icon);
		GLMisc.SetUI2DSprite(sprite_icon, sprite);
		GLMisc.SetText(label_groupName, data.name);
		string[] suitGroupEffectText = GLMisc.GetSuitGroupEffectText(data);
		string text = "-";
		if (suitGroupEffectText.Length != 0 && !string.IsNullOrEmpty(suitGroupEffectText[0]))
		{
			text = string.Format(Localization.Get("UI_SuitGroupCount"), 2) + ":" + suitGroupEffectText[0];
		}
		if (suitGroupEffectText.Length > 1 && !string.IsNullOrEmpty(suitGroupEffectText[1]))
		{
			text = text + "\n" + string.Format(Localization.Get("UI_SuitGroupCount"), 4) + ":" + suitGroupEffectText[1];
		}
		GLMisc.SetText(label_effect, text);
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
