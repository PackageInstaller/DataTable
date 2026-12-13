using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessItem : ITearlessGateBufOwner
{
	private int _0024BNb;

	protected IGamePlayerTearlessGateEnv m_env;

	private List<ITearlessGateBuf> _0024cNb = new List<ITearlessGateBuf>();

	public ConfigDataTearlessGateItemInfo Config => ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(_0024BNb);

	public TearlessItem(int _1, IGamePlayerTearlessGateEnv _1)
	{
		_0024BNb = _1;
		m_env = _1;
		_0024aKc();
	}

	private void _0024aKc()
	{
		foreach (ConfigDataTearlessGateEffectInfo effectConf in Config.EffectConfs)
		{
			if (effectConf.EffectType == TearlessGateItemEffectType.TearlessGateItemEffectType_Buf)
			{
				ITearlessGateBuf item = TearlessGateBufFactory._0024Fkc(effectConf.P1, m_env, this);
				_0024cNb.Add(item);
			}
		}
	}

	public void _0024Jie(ITearlessGateBuf _1)
	{
	}

	public List<ITearlessGateBuf> _0024kie()
	{
		return _0024cNb;
	}

	public Grid2D _0024Kie()
	{
		return Grid2D.Null;
	}
}
