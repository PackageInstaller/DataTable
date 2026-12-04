using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UISkillLvPreview : UIBaseWindow
{
	protected class UIB_UISkillLvPreview
	{
		public ExButtonBack btnClose { get; protected set; }

		public ExLoopVerticalScrollRect loopVerticalScrollRect { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButtonBack>("btnClose", out var value);
			btnClose = value;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopVerticalScrollRect", out var value2);
			loopVerticalScrollRect = value2;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UISkillLvPreview",
		layer = EUILayer.Pop
	};

	private LoopScrollAdapter<UIN_SkillLvPreviewCell> loopCells;

	private List<int> listLves;

	public override IUICreateConfig createConfig => _createConfig;

	private UD_HeroSkillLvPreview uiData => _data as UD_HeroSkillLvPreview;

	protected UIB_UISkillLvPreview ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UISkillLvPreview();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		loopCells = InitLoopScroll<UIN_SkillLvPreviewCell>(ui.loopVerticalScrollRect, OnSkillLvChanged);
		ui.btnClose.onClick.AddListener(Close);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		if (listLves != null)
		{
			ListPool<int>.Put(listLves);
		}
		listLves = null;
	}

	protected override void OnDispose()
	{
		loopCells = null;
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_HeroSkillLvPreview uD_HeroSkillLvPreview = (UD_HeroSkillLvPreview)data;
		if (uD_HeroSkillLvPreview == null)
		{
			return;
		}
		HeroSkill heroSkill = uD_HeroSkillLvPreview.heroSkill;
		int maxLv = heroSkill.maxLv;
		listLves = ListPool<int>.Get();
		for (int i = 1; i <= maxLv; i++)
		{
			CfgSkillLevel cfgSkillLevel = heroSkill.GetCfgSkillLevel(i);
			if (cfgSkillLevel != null && cfgSkillLevel.IsShow)
			{
				listLves.Add(i);
			}
		}
		loopCells.RefillCells(listLves.Count);
	}

	private void OnSkillLvChanged(UIN_SkillLvPreviewCell item, int index)
	{
		int num = listLves.get_Item(index);
		int num2 = ((index > 0) ? listLves.get_Item(index - 1) : 0);
		bool unlocking = num > uiData.heroSkill.lv && num2 <= uiData.heroSkill.lv;
		CfgSkillLevel cfgSkillLevel = uiData.heroSkill.GetCfgSkillLevel(num);
		item.Show(uiData.heroSkill.lv, cfgSkillLevel, unlocking);
	}
}
