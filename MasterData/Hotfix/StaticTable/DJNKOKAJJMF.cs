public struct DJNKOKAJJMF
{
	public HLPFMODOINK IGPFKLFJLLB;

	public MADPBOMAJEK HALKACEDFEP;

	public KJODILHPHNG? MCIPCMNMFCA;

	private const HLPFMODOINK LHNBIHIPIDO = HLPFMODOINK.GroundEmpty | HLPFMODOINK.Cell;

	public bool PHOIOIIFILL
	{
		get
		{
			if ((IGPFKLFJLLB & (HLPFMODOINK.GroundEmpty | HLPFMODOINK.Cell)) == 0)
			{
				return (IGPFKLFJLLB & HLPFMODOINK.GroundOccupied) != 0;
			}
			return true;
		}
	}

	public bool KFCKABAFKBK
	{
		get
		{
			if ((IGPFKLFJLLB & (HLPFMODOINK.GroundEmpty | HLPFMODOINK.Cell)) != 0)
			{
				return (IGPFKLFJLLB & HLPFMODOINK.GroundOccupied) == 0;
			}
			return false;
		}
	}

	public bool IIJDDKLAGPB => (IGPFKLFJLLB & HLPFMODOINK.Self) != 0;

	public bool LIIKCLJGIPC => (IGPFKLFJLLB & HLPFMODOINK.Teammate) != 0;

	public bool GEGBBEHOGAB => (IGPFKLFJLLB & HLPFMODOINK.Enemy) != 0;

	public bool LEEALAMCMKJ => (IGPFKLFJLLB & HLPFMODOINK.Replace2SubTarget) != 0;

	public bool BHKGCCIHBCB => (IGPFKLFJLLB & HLPFMODOINK.Summoned) != 0;

	public bool LEIBJPICGCB
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 1731211383;
			/*Error near IL_000c: Unknown opcode: 0x24*/;
		}
	}

	public bool LKCGJIDKNHG => (IGPFKLFJLLB & HLPFMODOINK.GroundOccupied) != 0;

	public bool FCFKNNINBFJ => (IGPFKLFJLLB & HLPFMODOINK.MultiObject) != 0;

	public bool HIIGFLOAKBP => (IGPFKLFJLLB & HLPFMODOINK.BodyObject) != 0;

	public bool FAHFKGGGCDK => (IGPFKLFJLLB & HLPFMODOINK.Trap) != 0;

	public bool AHMOMJHBDLN => (IGPFKLFJLLB & HLPFMODOINK.CrossDirection) != 0;

	public bool MCFMKKCDEAN => (IGPFKLFJLLB & HLPFMODOINK.OperatedRole) != 0;

	public bool IMOIABNBOED
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 1731211383;
			/*Error near IL_000c: Unknown opcode: 0x24*/;
		}
	}

	public bool LFHBHANKHEE => (IGPFKLFJLLB & HLPFMODOINK.Cell) != 0;

	public bool EPICLGCBHEC => (IGPFKLFJLLB & HLPFMODOINK.SummonOrMirageBySelf) != 0;

	public bool JHPFJALHPFC => (IGPFKLFJLLB & HLPFMODOINK.EnemyNotSummon) != 0;

	public bool JNJFMMKFJDK => (IGPFKLFJLLB & HLPFMODOINK.AllyUnitCanBoard) != 0;

	public bool PPILGABAILJ => (IGPFKLFJLLB & (HLPFMODOINK.Enemy | HLPFMODOINK.Teammate | HLPFMODOINK.Self | HLPFMODOINK.Summoned | HLPFMODOINK.OperatedRole | HLPFMODOINK.MultiObject | HLPFMODOINK.BodyObject | HLPFMODOINK.Trap | HLPFMODOINK.SummonOrMirageBySelf | HLPFMODOINK.EnemyNotSummon)) != 0;
}
