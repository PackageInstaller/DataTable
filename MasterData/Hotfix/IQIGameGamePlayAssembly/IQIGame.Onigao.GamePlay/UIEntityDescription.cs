using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIEntityDescription : UIBaseWindow
{
	protected class UIB_UIEntityDescription
	{
		public ExButton btnClose { get; protected set; }

		public ExText txtTittle { get; protected set; }

		public ExRawImage icon { get; protected set; }

		public ExText txtDescription { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value);
			btnClose = value;
			__binding.TryGetVariableValue<ExText>("txtTittle", out var value2);
			txtTittle = value2;
			__binding.TryGetVariableValue<ExRawImage>("icon", out var value3);
			icon = value3;
			__binding.TryGetVariableValue<ExText>("txtDescription", out var value4);
			txtDescription = value4;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIEntityDescription",
		blurType = UIBlurType.Scene,
		layer = EUILayer.Normal
	};

	private int _cid;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIEntityDescription ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIEntityDescription();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		if (!(data is UD_EntityDescription uD_EntityDescription))
		{
			LogGame.LogError("UIEntityDescription 必须传参。");
		}
		else
		{
			Refresh(uD_EntityDescription.cid);
		}
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return UD_EntityDescription.Create(_cid);
	}

	protected override void AddUGUIListener()
	{
		ui.btnClose.onClick.AddListener(Close);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void Refresh(int cid)
	{
		_cid = cid;
		CfgEntityDescription cfgEntityDescription = TableCenter.entityDescription.Get(cid);
		ui.txtTittle.text = cfgEntityDescription.Name;
		ui.txtDescription.text = cfgEntityDescription.Description;
		SetRawImageTexture(ui.icon, cfgEntityDescription.Picture_fullPath);
	}
}
