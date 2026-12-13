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

	public void Show(CharacterUtil.EvaluateLv _1, int _1, ConfigDataCharacterEvaluateInfo _1)
	{
		CharacterUtil.EvaluateLv evaluateLv = _1;
		int num = _1;
		if (_1 != null && _1.Star.Count > 0)
		{
			num = _1.Star.get_Item(0);
			evaluateLv = CharacterUtil.EvaluateLv.A;
		}
		for (int i = 0; i < m_goStarRootCur.transform.childCount; i++)
		{
			m_goStarRootCur.transform.GetChild(i).SetActiveSafely(i < _1);
		}
		CharacterEvaluateTipUIController.SetELvState(m_stateCur, _1);
		for (int j = 0; j < m_goStarRootNext.transform.childCount; j++)
		{
			m_goStarRootNext.transform.GetChild(j).SetActiveSafely(j < num);
		}
		CharacterEvaluateTipUIController.SetELvState(m_statNext, evaluateLv);
	}
}
