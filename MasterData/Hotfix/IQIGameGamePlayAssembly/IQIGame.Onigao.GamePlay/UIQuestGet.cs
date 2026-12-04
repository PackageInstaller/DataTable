using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIQuestGet : UIBaseWindow
{
	protected class UIB_UIQuestGet
	{
		public ExButton btnClose { get; protected set; }

		public ExText textTitle { get; protected set; }

		public ExLoopVerticalScrollRect loopVerticalScrollRect { get; protected set; }

		public ExText textDes { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value);
			btnClose = value;
			__binding.TryGetVariableValue<ExText>("textTitle", out var value2);
			textTitle = value2;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopVerticalScrollRect", out var value3);
			loopVerticalScrollRect = value3;
			__binding.TryGetVariableValue<ExText>("textDes", out var value4);
			textDes = value4;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIQuestGet",
		layer = EUILayer.Normal
	};

	private List<ItemShowPOD> _awards = new List<ItemShowPOD>();

	private LoopScrollAdapter<UIN_OneItemGet> loopCell;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIQuestGet ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIQuestGet();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		loopCell = InitLoopScroll<UIN_OneItemGet>(ui.loopVerticalScrollRect, OnLoopItemChanged);
		ui.btnClose.onClick.AddListener(Close);
	}

	protected override void OnDispose()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		if (data is UD_QuestGet uD_QuestGet)
		{
			_awards.Clear();
			_awards.AddRange(uD_QuestGet.rewards);
			CfgQuest cfgQuest = TableCenter.quest.Get(uD_QuestGet.cid);
			ui.textDes.text = cfgQuest.Description;
			ui.textTitle.text = cfgQuest.Name;
			loopCell.RefillCells(uD_QuestGet.rewards.Count);
		}
	}

	protected override void OnHide()
	{
		_awards.Clear();
	}

	private void OnLoopItemChanged(UIN_OneItemGet item, int index)
	{
		ItemShowPOD pod = _awards.get_Item(index);
		item.Show(pod);
	}
}
