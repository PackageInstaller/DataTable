using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UISkillTip : UIBaseWindow
{
	protected class UIB_UISkillTip
	{
		public ExButton btnClose { get; protected set; }

		public GameObject main { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value);
			btnClose = value;
			__binding.TryGetVariableValue<GameObject>("main", out var value2);
			main = value2;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UISkillTip",
		layer = EUILayer.Pop
	};

	private UIN_HeroSkillTips _mainContent;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UISkillTip ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UISkillTip();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_mainContent = InitChildNode<UIN_HeroSkillTips>(ui.main);
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_SkillTip uD_SkillTip = data as UD_SkillTip;
		_mainContent.Show(uD_SkillTip.skillData);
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
		ui.btnClose.AddClickEvent(OnClickBtnClose);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnClickBtnClose()
	{
		Close();
	}
}
