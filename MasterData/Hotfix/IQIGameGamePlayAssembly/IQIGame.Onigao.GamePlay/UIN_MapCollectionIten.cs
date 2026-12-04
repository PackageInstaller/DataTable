using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MapCollectionIten : UIBaseNode
{
	protected class UIB_UIN_MapCollectionIten
	{
		public ExImage icon { get; protected set; }

		public ExText textProgress { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("icon", out var value);
			icon = value;
			__binding.TryGetVariableValue<ExText>("textProgress", out var value2);
			textProgress = value2;
		}
	}

	protected UIB_UIN_MapCollectionIten ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MapCollectionIten();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(RegionEntityCollectType type, int itemCid, int total)
	{
		string collectionItemIcon = APIUIMap.GetCollectionItemIcon(type);
		SetImageSprite(ui.icon, collectionItemIcon);
		int num = Singleton<ItemModule>.Instance.GetNum(itemCid);
		ui.textProgress.text = APIUIMap.GetCollectionProgressText(num, total);
	}
}
