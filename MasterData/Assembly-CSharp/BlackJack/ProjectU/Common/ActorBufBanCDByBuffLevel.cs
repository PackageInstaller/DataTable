using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufBanCDByBuffLevel : ActorBufBase
{
	public ActorBufBanCDByBuffLevel(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		base._0024lFC();
	}

	protected SkillGroup _0024pK()
	{
		return (SkillGroup)m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024PK()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	public void _0024qK(ActorSkillBase _1, ref int _1)
	{
		if (_1 > 0 && _1._0024SCA(_0024pK()))
		{
			if (_0024xK() > _1)
			{
				_0024il(_1);
				_1 = 0;
			}
			else
			{
				_1 -= _0024xK();
				m_owner._0024JcC(this);
			}
		}
	}
}
