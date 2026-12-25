using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessItem : ITearlessGateBufOwner
{
	private int _0024Zqb;

	protected IGamePlayerTearlessGateEnv m_env;

	private List<ITearlessGateBuf> _0024aQb = new List<ITearlessGateBuf>();

	public ConfigDataTearlessGateItemInfo Config => ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(_0024Zqb);

	public TearlessItem(int p1, IGamePlayerTearlessGateEnv p2)
	{
		_0024Zqb = p1;
		m_env = p2;
		_0024NNc();
	}

	private void _0024NNc()
	{
		foreach (ConfigDataTearlessGateEffectInfo effectConf in Config.EffectConfs)
		{
			if (effectConf.EffectType == TearlessGateItemEffectType.TearlessGateItemEffectType_Buf)
			{
				ITearlessGateBuf item = TearlessGateBufFactory._0024tnc(effectConf.P1, m_env, this);
				_0024aQb.Add(item);
			}
		}
	}

	public void _0024KPe(ITearlessGateBuf p1)
	{
	}

	public List<ITearlessGateBuf> _0024lPe()
	{
		return _0024aQb;
	}

	public Grid2D _0024LPe()
	{
		return Grid2D.Null;
	}
}
