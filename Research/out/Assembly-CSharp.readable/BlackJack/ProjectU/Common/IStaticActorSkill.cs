using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorSkill
{
	bool _0024Ond(bool p1, int p2, out int p3);

	bool _0024pnd(bool p1, int p2, out int p3);

	bool _0024Pnd(bool p1, int p2, out int p3);

	bool _0024qnd(bool p1, int p2, out int p3);

	bool _0024Qnd(bool p1, int p2, out int p3);

	bool _0024rnd(bool p1, int p2, out int p3);

	void _0024Rnd();

	bool _0024snd(int p1);

	bool _0024Snd(bool p1, int p2, bool p3 = false);

	bool _0024tnd(int p1);

	SkillFormType _0024Tnd(int p1);

	SkillFormType _0024und(int p1);

	ConfigDataSkillRangeInfo _0024Und();
}
