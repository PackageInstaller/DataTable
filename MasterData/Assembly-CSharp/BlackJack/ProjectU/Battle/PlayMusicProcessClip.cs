using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.Battle;

public class PlayMusicProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		ActionProcessPlayMusic actionProcessPlayMusic = (ActionProcessPlayMusic)m_actionProcess;
		if (string.IsNullOrEmpty(actionProcessPlayMusic.m_bgm))
		{
			AudioPlayUtility.StopAudio(AudioType.BGMusic);
		}
		else
		{
			AudioPlayUtility.PlayBackGroundMusic(actionProcessPlayMusic.m_bgm);
		}
		End();
	}
}
