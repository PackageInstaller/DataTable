using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufBanCDByBuffLevel : ActorBufBase
{
	public ActorBufBanCDByBuffLevel(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		base._0024flC();
	}

	protected SkillGroup _0024pK()
	{
		return (SkillGroup)m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024PK()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	public void _0024qK(ActorSkillBase p1, ref int p2)
	{
		if (p2 > 0 && p1._0024vCA(_0024pK()))
		{
			if (_0024xK() > p2)
			{
				_0024il(p2);
				p2 = 0;
			}
			else
			{
				p2 -= _0024xK();
				m_owner._0024bHC(this);
			}
		}
	}
}
