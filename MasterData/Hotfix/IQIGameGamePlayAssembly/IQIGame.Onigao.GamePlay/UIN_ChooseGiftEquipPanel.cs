using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_ChooseGiftEquipPanel : UIBaseNode
{
	protected class UIB_UIN_ChooseGiftEquipPanel
	{
		public ExText textTitle { get; protected set; }

		public ExLoopVerticalScrollRect scrollArea { get; protected set; }

		public GameObject slider { get; protected set; }

		public ExButton btnCancel { get; protected set; }

		public ExButton btnSure { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textTitle", out var value);
			textTitle = value;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("scrollArea", out var value2);
			scrollArea = value2;
			__binding.TryGetVariableValue<GameObject>("slider", out var value3);
			slider = value3;
			__binding.TryGetVariableValue<ExButton>("btnCancel", out var value4);
			btnCancel = value4;
			__binding.TryGetVariableValue<ExButton>("btnSure", out var value5);
			btnSure = value5;
		}
	}

	private LoopScrollAdapter<UIN_ChooseGiftEquipCell> chooseCells;

	private UIN_ChooseGiftSlider slider;

	private ItemData itemData;

	private IReadOnlyList<int> optionItemList;

	private int maxChooseNum = 1;

	private int useNum = 1;

	private HashSet<int> selectedGiftIndexes { get; set; }

	protected UIB_UIN_ChooseGiftEquipPanel ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_ChooseGiftEquipPanel();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		chooseCells = InitLoopScroll<UIN_ChooseGiftEquipCell>(ui.scrollArea, OnChooseCellChanged);
		chooseCells.InitSelector(UnitSelectType.ByExToggle, OnChooseCellSelected);
		slider = InitChildNode<UIN_ChooseGiftSlider>(ui.slider);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btnCancel.onClick.AddListener(OnClickBtnCancel);
		ui.btnSure.onClick.AddListener(OnClickBtnSure);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(ItemData itemData)
	{
		SetData(itemData);
		Show();
		ShowTitle();
		ShowList();
		ShowSlider();
	}

	private void SetData(ItemData itemData)
	{
		this.itemData = itemData;
		CfgSystemEffect cfgSystemEffect = TableCenter.systemEffect.Get(itemData.cfgData.ItemEffectID);
		maxChooseNum = cfgSystemEffect.Params.get_Item(0);
		optionItemList = cfgSystemEffect.ExtraParams;
	}

	private void ShowTitle()
	{
		ui.textTitle.text = APIUIChooseGift.GetChooseEquipTitle(maxChooseNum);
	}

	private void ShowList()
	{
		chooseCells.SetMaxSelectCount(maxChooseNum, OnCallFullWhenSelectOtherCell);
		int num = optionItemList.Count / 2;
		chooseCells.RefillCells(num);
		for (int i = 0; i < num; i++)
		{
			chooseCells.SetSelected(i, isOn: false);
		}
	}

	private void OnCallFullWhenSelectOtherCell()
	{
		NoticeModule.ShowNoticeNoCall(APIUIChooseGift.NoticeCid_ChooseFull);
	}

	private void OnChooseCellChanged(UIN_ChooseGiftEquipCell item, int index)
	{
		int itemCid = optionItemList.get_Item(index * 2);
		int itemNum = optionItemList.get_Item(index * 2 + 1);
		item.Show(itemCid, itemNum);
	}

	private void OnChooseCellSelected(int index, UIN_ChooseGiftEquipCell item, bool isOn)
	{
		selectedGiftIndexes = chooseCells.selectedIndexs;
	}

	private void ShowSlider()
	{
		int canUseMaxNum = Singleton<ItemModule>.Instance.GetCanUseMaxNum(itemData);
		NumerCappedRange numerCappedRange = NumerCappedRange.NewFromPool().Sync(1f, canUseMaxNum, 1f);
		useNum = numerCappedRange.currentIntValue;
		slider.Show(APIUIChooseGift.FmtItemUseNum, numerCappedRange, OnSliderNumChanged);
	}

	private void OnSliderNumChanged(NumerCappedRange udNum)
	{
		useNum = udNum.currentIntValue;
	}

	private void OnClickBtnCancel()
	{
		CloseParentWindow();
	}

	private void OnClickBtnSure()
	{
		if (selectedGiftIndexes.Count < maxChooseNum)
		{
			NoticeModule.ShowNoticeNoCall(APIUIChooseGift.NoticeCid_NoChoose);
		}
		else
		{
			SendChooseGift().Forget();
		}
	}

	private async UniTaskVoid SendChooseGift()
	{
		ItemUseResult itemUseResult = await Singleton<ItemModule>.Instance.UseItemAsync(new UseItemRequestPOD
		{
			itemId = itemData.id,
			itemCid = itemData.cid,
			num = useNum,
			unsafe_chooses = selectedGiftIndexes.ToList()
		});
		if (itemUseResult.IsSuccess)
		{
			Singleton<ItemModule>.Instance.UpItemCdInfo(itemUseResult.Response.result.itemCdInfo);
			NoticeModule.ShowUIItemGet(itemUseResult.Response.result.addItems);
			CloseParentWindow();
		}
	}
}
