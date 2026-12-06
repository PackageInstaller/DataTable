using Framework.Helper;
using Framework.Signal;
using UnityEngine;

namespace GameLogic.UI;

public class UI_OugiSkillAnim : UIBase
{
	public UI2DSprite buddyIcon;

	public Animator anim;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_UI_PlayOugiAnim>(callBack_playOugiAnim);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI_PlayOugiAnim>(callBack_playOugiAnim);
	}

	public void closeNowUI()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_OugiSkillAnim });
	}

	private void callBack_playOugiAnim(string icon)
	{
		if (icon.Contains("霞"))
		{
			anim.Play("PlayOugiAnim");
		}
	}
}
