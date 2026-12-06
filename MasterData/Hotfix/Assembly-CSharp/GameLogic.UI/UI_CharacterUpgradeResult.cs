using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.UI;

public class UI_CharacterUpgradeResult : UIBase
{
	[Header("升级")]
	public Transform trans_levelUpPanel;

	public UILabel label_curLv;

	public UILabel label_nextLv;

	public UILabel[] label_lvUpBeforeAttrList = new UILabel[3];

	public UILabel[] label_lvUpAfterAttrList = new UILabel[3];

	[Header("突破")]
	public Transform trans_levelBreakPanel;

	public UILabel uilabel_curLevelLimit;

	public UILabel uilabel_nextLevelLimit;

	public UILabel[] label_lvBreakBeforeAttrList = new UILabel[3];

	public UILabel[] label_lvBreakAfterAttrList = new UILabel[3];

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Character__upgradeData>(sig_upgradeData);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Character__upgradeData>(sig_upgradeData);
	}

	public void Btn_close()
	{
		closeMe();
	}

	private void sig_upgradeData(BuddyUpgradeData in_change)
	{
		if (in_change == null)
		{
			return;
		}
		if (in_change.LvAfter != in_change.LvBefore)
		{
			GLMisc.SetActive(trans_levelUpPanel, in_enable: true);
			GLMisc.SetActive(trans_levelBreakPanel, in_enable: false);
			GLMisc.SetText(label_curLv, in_change.LvBefore.ToString());
			GLMisc.SetText(label_nextLv, in_change.LvAfter.ToString());
			for (int i = 0; i < 3; i++)
			{
				VecInt2 vecInt = in_change.AttrListBefore.get_Item(i);
				VecInt2 vecInt2 = in_change.AttrListAfter.get_Item(i);
				GLMisc.SetText(label_lvUpBeforeAttrList[i], GLMisc.GetAttributeValueText(vecInt.x, vecInt.y));
				string attributeValueText = GLMisc.GetAttributeValueText(vecInt2.x, vecInt2.y);
				Color color = ((vecInt2.y > vecInt.y) ? GLMisc.Color(193, 113, 62) : CommonColor.C_FFFFFF);
				GLMisc.SetText(label_lvUpAfterAttrList[i], attributeValueText, color);
			}
			return;
		}
		GLMisc.SetActive(trans_levelUpPanel, in_enable: false);
		GLMisc.SetActive(trans_levelBreakPanel, in_enable: true);
		int buddyId = in_change.BuddyId;
		Buddy buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(buddyId);
		if (buddy != null)
		{
			int levelBreak = buddy.LevelBreak;
			GameData_CharacterLevelBreak characterLvBreak = DataMisc.GetCharacterLvBreak(buddyId, levelBreak);
			GameData_CharacterLevelBreak characterLvBreak2 = DataMisc.GetCharacterLvBreak(buddyId, levelBreak - 1);
			if (characterLvBreak != null && characterLvBreak2 != null)
			{
				GLMisc.SetText(uilabel_curLevelLimit, characterLvBreak2.levelLimit.ToString());
				GLMisc.SetText(uilabel_nextLevelLimit, characterLvBreak.levelLimit.ToString());
			}
		}
		for (int j = 0; j < 3; j++)
		{
			VecInt2 vecInt3 = in_change.AttrListBefore.get_Item(j);
			VecInt2 vecInt4 = in_change.AttrListAfter.get_Item(j);
			GLMisc.SetText(label_lvBreakBeforeAttrList[j], GLMisc.GetAttributeValueText(vecInt3.x, vecInt3.y));
			string attributeValueText2 = GLMisc.GetAttributeValueText(vecInt4.x, vecInt4.y);
			Color color2 = ((vecInt4.y > vecInt3.y) ? GLMisc.Color(193, 113, 62) : CommonColor.C_FFFFFF);
			GLMisc.SetText(label_lvBreakAfterAttrList[j], attributeValueText2, color2);
		}
	}
}
