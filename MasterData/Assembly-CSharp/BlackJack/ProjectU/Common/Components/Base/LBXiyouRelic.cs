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

	protected void _0024irc()
	{
		m_env._0024Yqe(m_info);
	}

	public ConfigDataXiyouRelicsInfo _0024Irc()
	{
		return m_info._0024Rnb();
	}

	public int _0024jrc()
	{
		return m_info.m_id;
	}

	public ulong _0024Jrc()
	{
		return m_info.m_insId;
	}

	public XiyouRelicsFuncType _0024krc()
	{
		return m_info._0024snb();
	}
}
