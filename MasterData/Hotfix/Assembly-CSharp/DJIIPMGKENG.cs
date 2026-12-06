using System.Runtime.CompilerServices;

public class DJIIPMGKENG : EEMEEGIEHAE
{
	[CompilerGenerated]
	private uint LIJLOKEIEGH__BackingField;

	public uint AOJNLLPBIDK
	{
		[CompilerGenerated]
		get
		{
			return LIJLOKEIEGH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LIJLOKEIEGH__BackingField = value;
		}
	}

	public EEMEEGIEHAE HLBEMDFFEFE
	{
		get
		{
			return this;
		}
		set
		{
			if (value != null)
			{
				CANAJMOAMLK(value);
				AOJNLLPBIDK = value.LHDNAICHNPM().MLMJINPDLGI;
			}
		}
	}

	public DJIIPMGKENG(EEMEEGIEHAE OEDJAIAEONJ)
		: base(OEDJAIAEONJ?.LHDNAICHNPM() ?? HIHIFAFGBPG.KCACOICILOO)
	{
		AOJNLLPBIDK = 0u;
		HLBEMDFFEFE = OEDJAIAEONJ;
	}

	public void KJOHNIGCHOO(uint KOKKEMABOMA)
	{
		AOJNLLPBIDK = KOKKEMABOMA;
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.UI);
	}

	public bool ACAEAJMKBEO()
	{
		return AOJNLLPBIDK != 0;
	}
}
