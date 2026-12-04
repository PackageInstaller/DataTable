using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SubmitItemCell : UIBaseNode
{
	protected class UIB_UIN_SubmitItemCell
	{
		public GameObject commonItem { get; protected set; }

		public ExText orderText { get; protected set; }

		public GameObject num { get; protected set; }

		public GameObject slot { get; protected set; }

		public ExText textHave { get; protected set; }

		public ExText textNeed { get; protected set; }

		public GameObject costOrHave { get; protected set; }

		public ExImage cornerMark { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("commonItem", out var value);
			commonItem = value;
			__binding.TryGetVariableValue<ExText>("orderText", out var value2);
			orderText = value2;
			__binding.TryGetVariableValue<GameObject>("num", out var value3);
			num = value3;
			__binding.TryGetVariableValue<GameObject>("slot", out var value4);
			slot = value4;
			__binding.TryGetVariableValue<ExText>("textHave", out var value5);
			textHave = value5;
			__binding.TryGetVariableValue<ExText>("textNeed", out var value6);
			textNeed = value6;
			__binding.TryGetVariableValue<GameObject>("costOrHave", out var value7);
			costOrHave = value7;
			__binding.TryGetVariableValue<ExImage>("cornerMark", out var value8);
			cornerMark = value8;
		}
	}

	private UIN_OneItem _costItem;

	protected UIB_UIN_SubmitItemCell ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SubmitItemCell();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_costItem = InitChildNode<UIN_CostItem>(ui.commonItem);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	public void RefreshCell(int index, ItemData itemData = null, int needCount = 0, bool showNum = false, QuestType questType = QuestType.None)
	{
		if (itemData == null)
		{
			ui.slot.SetActive(value: true);
			_costItem.gameObject.SetActive(value: false);
			ui.costOrHave.SetActive(value: false);
			ui.num.gameObject.SetActive(value: false);
			ui.cornerMark.SetActive(isActive: false);
			return;
		}
		ui.slot.SetActive(value: false);
		_costItem.gameObject.SetActive(value: true);
		ui.costOrHave.SetActive(value: true);
		ui.num.gameObject.SetActive(showNum);
		ui.orderText.text = (index + 1).ToString();
		_costItem.Show(itemData.cid, needCount);
		int num = Singleton<ItemModule>.Instance.GetNum(itemData.cid);
		bool flag = num >= needCount;
		ui.textHave.text = (flag ? $"<color=#ace35d>{num}</color>" : $"<color=#e38c5d>{num}</color>");
		ui.textNeed.text = (flag ? $"<color=#ace35d>/{needCount}</color>" : $"<color=#e38c5d>/{needCount}</color>");
		ui.cornerMark.gameObject.SetActive(questType != QuestType.None);
		if (questType != QuestType.None)
		{
			SetImageSprite(ui.cornerMark, APICommon.GetItemQuestCornerMark(questType));
		}
	}

	protected override void OnDispose()
	{
	}
}
