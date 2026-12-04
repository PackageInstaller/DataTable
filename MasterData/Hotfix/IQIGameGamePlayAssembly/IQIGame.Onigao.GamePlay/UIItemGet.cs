using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIItemGet : UIBaseWindow
{
	protected class UIB_UIItemGet
	{
		public ExButton btn_Close { get; protected set; }

		public ExText textBotTip { get; protected set; }

		public ExText textTitle { get; protected set; }

		public ExLoopHorizontalScrollRect loopScrollRect { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btn_Close", out var value);
			btn_Close = value;
			__binding.TryGetVariableValue<ExText>("textBotTip", out var value2);
			textBotTip = value2;
			__binding.TryGetVariableValue<ExText>("textTitle", out var value3);
			textTitle = value3;
			__binding.TryGetVariableValue<ExLoopHorizontalScrollRect>("loopScrollRect", out var value4);
			loopScrollRect = value4;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIItemGet",
		layer = EUILayer.Pop
	};

	private List<ItemShowPOD> _items = ListPool<ItemShowPOD>.Get();

	private LoopScrollAdapter<UIN_OneItemGet> itemLoop;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIItemGet ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIItemGet();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.btn_Close.onClick.AddListener(Close);
		itemLoop = InitLoopScroll<UIN_OneItemGet>(ui.loopScrollRect, OnLoopItemChanged);
	}

	protected override void OnDispose()
	{
		ListPool<ItemShowPOD>.Put(_items);
	}

	private void OnLoopItemChanged(UIN_OneItemGet item, int index)
	{
		ItemShowPOD pod = _items.get_Item(index);
		item.Show(pod);
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_ItemGet obj = data as UD_ItemGet;
		_items.Clear();
		foreach (ItemShowPOD show in obj.showList)
		{
			if (show.num > 0)
			{
				_items.Add(show);
			}
		}
		itemLoop.RefillCells(_items.Count);
	}

	protected override void OnHide()
	{
		_items.Clear();
	}
}
