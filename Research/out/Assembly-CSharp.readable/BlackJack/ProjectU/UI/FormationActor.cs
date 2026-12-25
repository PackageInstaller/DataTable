using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Guide;

namespace BlackJack.ProjectU.UI;

public class FormationActor
{
	public StaticActor m_staticActor;

	public int CharId => m_staticActor._0024IJC();

	public int Level => m_staticActor._0024WgC();

	public int Compare(FormationActor p1)
	{
		if (Singleton<GuideManager>.Instance.isGuiding)
		{
			bool flag = Singleton<GuideManager>.Instance.NeedSortActorId(CharId);
			bool flag2 = Singleton<GuideManager>.Instance.NeedSortActorId(p1.CharId);
			if (flag != flag2)
			{
				return flag2.CompareTo(flag);
			}
		}
		if (Level > p1.Level)
		{
			return -1;
		}
		if (Level < p1.Level)
		{
			return 1;
		}
		return 0;
	}
}
