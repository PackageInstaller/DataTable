using System;

namespace Lens.Gameplay.Tools.TimelineExtensions.QTE;

[Serializable]
public class QTEBattleUIConfig
{
	public bool showBossHp;

	public bool showMonsterHp;

	public bool showTeamHp;

	public bool showSkillBtn;

	public bool showComboBtn;

	public bool showComboCount;

	public float comboCooldown;

	public bool showDamageNum;

	public bool hideWhenClipEnd;
}
