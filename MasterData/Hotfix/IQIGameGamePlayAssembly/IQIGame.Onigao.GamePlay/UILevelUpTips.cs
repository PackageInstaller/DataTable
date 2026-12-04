using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay.Param;

namespace IQIGame.Onigao.GamePlay;

public class UILevelUpTips : UIBaseWindow
{
	protected class UIB_UILevelUpTips
	{
		public ExText lastLevel { get; protected set; }

		public ExText currentLevel { get; protected set; }

		public ExText powerNum { get; protected set; }

		public ExButton btnClose { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("lastLevel", out var value);
			lastLevel = value;
			__binding.TryGetVariableValue<ExText>("currentLevel", out var value2);
			currentLevel = value2;
			__binding.TryGetVariableValue<ExText>("powerNum", out var value3);
			powerNum = value3;
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value4);
			btnClose = value4;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UILevelUpTips",
		layer = EUILayer.Pop
	};

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UILevelUpTips ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UILevelUpTips();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		if (data is UD_LevelUpTips data2)
		{
			SetData(data2);
		}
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
		ui.btnClose.onClick.AddListener(OnClickClose);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void SetData(UD_LevelUpTips data)
	{
		ui.lastLevel.text = data.lastLevel.ToString();
		ui.currentLevel.text = data.currentLevel.ToString();
		CfgPlayerLevel cfgPlayerLevel = TableCenter.playerLevel.Get(data.lastLevel);
		CfgPlayerLevel cfgPlayerLevel2 = TableCenter.playerLevel.Get(data.currentLevel);
		if (cfgPlayerLevel2.EnergyMax > cfgPlayerLevel.EnergyMax)
		{
			ui.powerNum.text = $"{cfgPlayerLevel.EnergyMax}(+<color=green>{cfgPlayerLevel2.EnergyMax - cfgPlayerLevel.EnergyMax}</color>)";
		}
		else
		{
			ui.powerNum.text = string.Empty;
		}
	}

	private void OnClickClose()
	{
		Close();
	}
}
