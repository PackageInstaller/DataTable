using System;
using Framework.Helper;

namespace GameLogic.UI;

public class UI_FirstHandle : UIBase
{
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
	}

	protected override void showBeginProcess(bool withAnim, bool invisible, Action finish)
	{
		base.showBeginProcess(withAnim, invisible, finish);
		MonoSingleton<UITransitionMgr>.Get().ShowFadeIn(0.6f, null);
	}

	protected override void showEndProcess(bool withAnim, Action finish)
	{
		base.showEndProcess(withAnim, finish);
		MonoSingleton<UITransitionMgr>.Get().ShowFadeOut(0.1f, null);
	}

	public override void Term()
	{
		base.Term();
	}
}
