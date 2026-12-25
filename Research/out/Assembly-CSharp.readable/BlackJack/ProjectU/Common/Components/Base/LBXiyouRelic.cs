using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBXiyouRelic
{
	protected XiyouRelicInfo m_info;

	protected IXiyouGameEnv m_env;

	public LBXiyouRelic(XiyouRelicInfo p1, IXiyouGameEnv p2)
	{
		m_info = p1;
		m_env = p2;
	}

	protected void _0024csc()
	{
		m_env._0024NRe(m_info);
	}

	public ConfigDataXiyouRelicsInfo _0024Csc()
	{
		return m_info._0024XNb();
	}

	public int _0024dsc()
	{
		return m_info.m_id;
	}

	public ulong _0024Dsc()
	{
		return m_info.m_insId;
	}

	public XiyouRelicsFuncType _0024esc()
	{
		return m_info._0024yNb();
	}
}
