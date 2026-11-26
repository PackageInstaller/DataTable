using Azur.Gameplay.Core.Play;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur.WorldHud;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudEmotionComponent : HudSubBaseComponent
{
	public LImage icon;

	private int m_ShowEmotionTimerId;

	public override void Refresh()
	{
		m_View.DataHandler.SetVisible(visble: true, WorldHudDefine.EHudHideReason.EomtionPlayEnd);
		if (m_UserToken is EmotionToken { path: var path })
		{
			ShowEmotion(path);
		}
	}

	public void ShowEmotion(string path)
	{
		icon.LoadSprite(path);
		TimerMgr.instance.Stop(m_ShowEmotionTimerId);
		m_ShowEmotionTimerId = TimerMgr.instance.Once(Close, 6f);
	}

	private void Close(float time)
	{
		m_View.DataHandler.SetVisible(visble: false, WorldHudDefine.EHudHideReason.EomtionPlayEnd);
		TimerMgr.instance.Stop(m_ShowEmotionTimerId);
		m_ShowEmotionTimerId = 0;
	}
}
