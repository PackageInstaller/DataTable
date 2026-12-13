using System.Collections.Generic;
using System.Text;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class FightCmd
{
	public int m_actorId;

	public Grid2D m_moveTo;

	public FightCmdType m_cmdType;

	public int m_param1;

	public int m_param2;

	public int m_param3;

	public int m_param4;

	public List<int> m_paramList = new List<int>();

	public string m_strParam;

	public FightCmdExtraInfo m_extraInfo = new FightCmdExtraInfo();

	public override bool Equals(object _1)
	{
		if (!(_1 is FightCmd fightCmd))
		{
			return false;
		}
		if (m_actorId != fightCmd.m_actorId)
		{
			return false;
		}
		if (Grid2D._0024afb(m_moveTo, fightCmd.m_moveTo))
		{
			return false;
		}
		if (m_cmdType != fightCmd.m_cmdType)
		{
			return false;
		}
		if (m_param1 != fightCmd.m_param1)
		{
			return false;
		}
		if (m_param2 != fightCmd.m_param2)
		{
			return false;
		}
		if (m_param3 != fightCmd.m_param3)
		{
			return false;
		}
		if (m_param4 != fightCmd.m_param4)
		{
			return false;
		}
		if (!m_paramList.Equal(fightCmd.m_paramList, _1: true))
		{
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("actorId:{0} moveTo:{1} cmdType:{2} ", m_actorId, m_moveTo, m_cmdType);
		if (!string.IsNullOrEmpty(m_strParam))
		{
			stringBuilder.AppendFormat("str:{0}", m_strParam);
		}
		else
		{
			stringBuilder.AppendFormat("p1:{0} p2:{1} p3:{2} p4:{3}", m_param1, m_param2, m_param3, m_param4);
			if (m_paramList != null && m_paramList.Count > 0)
			{
				stringBuilder.Append(" paramList:");
				foreach (int param in m_paramList)
				{
					stringBuilder.AppendFormat("{0} ", param);
				}
			}
		}
		if (m_extraInfo != null)
		{
			stringBuilder.AppendFormat("isForce:{0} ", m_extraInfo.m_isForce);
		}
		return stringBuilder.ToString();
	}
}
