using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Guide;

namespace BlackJack.ProjectU.UI;

public class FormationActor
{
	public StaticActor m_staticActor;

	public int CharId => m_staticActor._0024MIC();

	public int Level => m_staticActor._0024bFC();

	public int Compare(FormationActor _1)
	{
		if (Singleton<GuideManager>.Instance.isGuiding)
		{
			bool flag = Singleton<GuideManager>.Instance.NeedSortActorId(CharId);
			bool flag2 = Singleton<GuideManager>.Instance.NeedSortActorId(_1.CharId);
			if (flag != flag2)
			{
				return flag2.CompareTo(flag);
			}
		}
		if (Level > _1.Level)
		{
			return -1;
		}
		if (Level < _1.Level)
		{
			return 1;
		}
		return 0;
	}
}
