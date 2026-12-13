using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FuncItemInfo
{
	public GameFunctionType m_functionType;

	public string m_showNameStr;

	public int m_param1;

	public int m_curValue;

	public int m_aimValue;

	public bool m_showEvaluateLv;

	public CharacterUtil.EvaluateLv m_evaluateLv;

	public CharacterUtil.EvaluateLv m_nextEvaluateLv;

	public FuncItemInfo(GameFunctionType _1)
	{
		m_functionType = _1;
		ConfigDataGameFunctionOpenInfo functionInfo = CommonUtility.GetFunctionInfo(_1);
		m_showNameStr = ConfigDataUtils._0024kGb(functionInfo.NameStrKey);
		m_showEvaluateLv = true;
		m_nextEvaluateLv = CharacterUtil.EvaluateLv.A;
	}
}
