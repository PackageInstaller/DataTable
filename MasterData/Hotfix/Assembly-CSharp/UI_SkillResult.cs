using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.CharacterModule;
using GameLogic.Helper;
using GameLogic.UI;

public class UI_SkillResult : UIBase
{
	public UILabel label_skillName;

	public UILabel label_skillLevel;

	public UI2DSprite sprite_skillIcon;

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_UI_SkillResult_RefreshPanel>(RefreshPanel);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI_SkillResult_RefreshPanel>(RefreshPanel);
	}

	public void RefreshPanel(Skill skill)
	{
		if (skill != null)
		{
			sprite_skillIcon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Skill.GetSprite(skill.Data.icon);
			GLMisc.SetText(label_skillName, skill.Data.name);
			GLMisc.SetText(label_skillLevel, skill.RawLevelWithAwake.ToString());
		}
	}
}
