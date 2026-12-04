using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIItemTips : UIBaseWindow
{
	protected class UIB_UIItemTips
	{
		public ExButtonBack btn_Close { get; protected set; }

		public GameObject commonItem { get; protected set; }

		public ExText text_Name { get; protected set; }

		public ExText text_Num { get; protected set; }

		public ExText text_Description { get; protected set; }

		public ExText text_Effect { get; protected set; }

		public GameObject mould_Source { get; protected set; }

		public GameObject item_Effect { get; protected set; }

		public GameObject item_Source { get; protected set; }

		public GameObject image_Icon { get; protected set; }

		public GameObject sort { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButtonBack>("btn_Close", out var value);
			btn_Close = value;
			__binding.TryGetVariableValue<GameObject>("commonItem", out var value2);
			commonItem = value2;
			__binding.TryGetVariableValue<ExText>("text_Name", out var value3);
			text_Name = value3;
			__binding.TryGetVariableValue<ExText>("text_Num", out var value4);
			text_Num = value4;
			__binding.TryGetVariableValue<ExText>("text_Description", out var value5);
			text_Description = value5;
			__binding.TryGetVariableValue<ExText>("text_Effect", out var value6);
			text_Effect = value6;
			__binding.TryGetVariableValue<GameObject>("mould_Source", out var value7);
			mould_Source = value7;
			__binding.TryGetVariableValue<GameObject>("item_Effect", out var value8);
			item_Effect = value8;
			__binding.TryGetVariableValue<GameObject>("item_Source", out var value9);
			item_Source = value9;
			__binding.TryGetVariableValue<GameObject>("image_Icon", out var value10);
			image_Icon = value10;
			__binding.TryGetVariableValue<GameObject>("sort", out var value11);
			sort = value11;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIItemTips",
		layer = EUILayer.Pop
	};

	private UIN_OneItem _oneItem;

	private ListScrollAdapter<UIN_ItemTipSource> _itemTipSourceAdapter;

	public override IUICreateConfig createConfig => _createConfig;

	private UD_ItemTips uD_ItemTips => _data as UD_ItemTips;

	protected UIB_UIItemTips ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIItemTips();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_oneItem = InitChildNode<UIN_OneItem>(ui.commonItem);
		_itemTipSourceAdapter = InitListScroll<UIN_ItemTipSource>(ui.mould_Source, OnItemTipSourceCellChanged);
	}

	protected override void OnShow(UIBaseData data)
	{
		RefreshView();
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
		ui.btn_Close.onClick.AddListener(OnBtnCloseClick);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnBtnCloseClick()
	{
		Close();
	}

	private void RefreshView()
	{
		if (uD_ItemTips != null)
		{
			int cid = uD_ItemTips.cid;
			int num = Singleton<ItemModule>.Instance.GetNum(cid);
			_oneItem.Show(cid, num);
			_oneItem.SetActiveCount(isActive: false);
			CfgItem cfgItem = TableCenter.item.Get(cid);
			ui.text_Name.text = cfgItem.Name;
			ui.text_Num.text = num.ToString();
			ui.text_Description.text = cfgItem.Describe;
			ui.item_Effect.SetActive(value: false);
			bool active = cfgItem.Type != ItemType.EffectProp;
			ui.image_Icon.SetActive(active);
			ui.sort.SetActive(active);
			if (!string.IsNullOrEmpty(cfgItem.EffectTxt))
			{
				ui.text_Effect.text = cfgItem.EffectTxt;
				ui.item_Effect.SetActive(value: true);
			}
			if (cfgItem.BatchUseLimit > 0)
			{
				_ = cfgItem.ItemEffectID > 0;
			}
			else
				_ = 0;
			ShowSource();
		}
	}

	private void ShowSource()
	{
		ui.item_Source.SetActive(value: false);
	}

	private void OnItemTipSourceCellChanged(UIN_ItemTipSource cell, int index)
	{
	}
}
