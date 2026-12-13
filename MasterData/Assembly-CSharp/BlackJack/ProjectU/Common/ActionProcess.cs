using System.Text;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class ActionProcess
{
	public readonly int m_id;

	protected ProcessType m_type;

	public BattleActorBase m_owner;

	public int m_trigerByProcessId;

	public int m_trigerIndex;

	public ProcessType Type => m_type;

	protected ActionProcess(int _1)
	{
		m_id = _1;
	}

	protected virtual BattleActorBase _0024Jgd()
	{
		return m_owner;
	}

	public virtual bool _0024kgd()
	{
		_ = BattleStaticVar.isSkippingBattlePerformance;
		return false;
	}

	public override string ToString()
	{
		int num = 0;
		int num2 = 0;
		BattleActorBase battleActorBase = _0024Jgd();
		if (battleActorBase != null)
		{
			num = battleActorBase._0024AFC();
			if (battleActorBase is BattleActorChar battleActorChar)
			{
				num2 = battleActorChar._0024MIC();
			}
		}
		StringBuilder stringBuilder = StrExt.GetStringBuilder();
		stringBuilder.AppendFormat("type:{0}", m_type);
		if (num != 0)
		{
			stringBuilder.AppendFormat(", actorId:{0}", num);
		}
		if (num2 != 0)
		{
			stringBuilder.AppendFormat(", charId:{0}", num2);
		}
		return stringBuilder.ToString();
	}
}
