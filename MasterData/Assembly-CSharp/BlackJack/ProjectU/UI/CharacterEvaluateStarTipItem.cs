using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CharacterEvaluateStarTipItem : UIControllerBase
{
	[AutoBind("./SelfStarGroup/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goStarRootCur;

	[AutoBind("./Self", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCur;

	[AutoBind("./RecommendStarGroup/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goStarRootNext;

	[AutoBind("./Recommend", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_statNext;

	public void Show(CharacterUtil.EvaluateLv p1, int p2, ConfigDataCharacterEvaluateInfo p3)
	{
		CharacterUtil.EvaluateLv p4 = p1;
		int num = p2;
		if (p3 != null && p3.Star.Count > 0)
		{
			num = p3.Star.get_Item(0);
			p4 = CharacterUtil.EvaluateLv.A;
		}
		for (int i = 0; i < m_goStarRootCur.transform.childCount; i++)
		{
			m_goStarRootCur.transform.GetChild(i).SetActiveSafely(i < p2);
		}
		CharacterEvaluateTipUIController.SetELvState(m_stateCur, p1);
		for (int j = 0; j < m_goStarRootNext.transform.childCount; j++)
		{
			m_goStarRootNext.transform.GetChild(j).SetActiveSafely(j < num);
		}
		CharacterEvaluateTipUIController.SetELvState(m_statNext, p4);
	}
}
