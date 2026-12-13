using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessItem : ITearlessGateBufOwner
{
	private int _0024cqb;

	protected IGamePlayerTearlessGateEnv m_env;

	private List<ITearlessGateBuf> _0024Cqb = new List<ITearlessGateBuf>();

	public ConfigDataTearlessGateItemInfo Config => ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(_0024cqb);

	public TearlessItem(int _1, IGamePlayerTearlessGateEnv _1)
	{
		_0024cqb = _1;
		m_env = _1;
		_0024ZMc();
	}

	private void _0024ZMc()
	{
		foreach (ConfigDataTearlessGateEffectInfo effectConf in Config.EffectConfs)
		{
			if (effectConf.EffectType == TearlessGateItemEffectType.TearlessGateItemEffectType_Buf)
			{
				ITearlessGateBuf item = TearlessGateBufFactory._0024fMc(effectConf.P1, m_env, this);
				_0024Cqb.Add(item);
			}
		}
	}

	public void _0024Voe(ITearlessGateBuf _1)
	{
	}

	public List<ITearlessGateBuf> _0024woe()
	{
		return _0024Cqb;
	}

	public Grid2D _0024Woe()
	{
		return Grid2D.Null;
	}
}
