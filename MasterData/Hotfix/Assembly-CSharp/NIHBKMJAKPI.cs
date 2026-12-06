using System.Runtime.CompilerServices;
using UnityEngine;

public class NIHBKMJAKPI
{
	private Vector2 MICLJJNHJEA;

	[CompilerGenerated]
	private float DNCLDJLHLCF__BackingField;

	[CompilerGenerated]
	private float NAGJDBALKKN__BackingField;

	public float MDLJCPCEJCM
	{
		get
		{
			return MICLJJNHJEA.x;
		}
		set
		{
			MICLJJNHJEA.x = value;
		}
	}

	public float JNMGEKPDOCF
	{
		get
		{
			return MICLJJNHJEA.y;
		}
		set
		{
			MICLJJNHJEA.y = value;
		}
	}

	public Vector2 ILNNHDBMNMF => MICLJJNHJEA;

	public float GBOCHNIMIFF
	{
		[CompilerGenerated]
		get
		{
			return DNCLDJLHLCF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DNCLDJLHLCF__BackingField = value;
		}
	}

	public float KNANNLAAHBJ
	{
		[CompilerGenerated]
		get
		{
			return NAGJDBALKKN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NAGJDBALKKN__BackingField = value;
		}
	}

	public float GEDIJOEAFLF => KNANNLAAHBJ - GBOCHNIMIFF;

	public void NIJCKENBIHJ()
	{
		MICLJJNHJEA = Vector2.zero;
	}

	public override string ToString()
	{
		return $"w:{MDLJCPCEJCM} h:{JNMGEKPDOCF} minY:{GBOCHNIMIFF} maxY:{KNANNLAAHBJ} fh:{GEDIJOEAFLF}";
	}

	public NIHBKMJAKPI(Vector2 ILNNHDBMNMF)
	{
		MICLJJNHJEA = ILNNHDBMNMF;
	}
}
