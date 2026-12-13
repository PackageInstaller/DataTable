using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBXiyouRelic
{
	protected XiyouRelicInfo m_info;

	protected IXiyouGameEnv m_env;

	public LBXiyouRelic(XiyouRelicInfo _1, IXiyouGameEnv _1)
	{
		m_info = _1;
		m_env = _1;
	}

	protected void _0024qnc()
	{
		m_env._0024Eke(m_info);
	}

	public ConfigDataXiyouRelicsInfo _0024Qnc()
	{
		return m_info._0024onb();
	}

	public int _0024rnc()
	{
		return m_info.m_id;
	}

	public ulong _0024Rnc()
	{
		return m_info.m_insId;
	}

	public XiyouRelicsFuncType _0024snc()
	{
		return m_info._0024Onb();
	}
}
