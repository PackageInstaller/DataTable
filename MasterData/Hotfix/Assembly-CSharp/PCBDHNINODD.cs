using MiniGames.TpsShoot;
using UnityEngine;

public class PCBDHNINODD : DIDHDFKLOEP, Enemy.PKMHHLPGCCE
{
	public MNHKAOEMKKJ MEEEPLDGHBJ;

	public override void HEDCNIKFCDC()
	{
		MEEEPLDGHBJ.HEDCNIKFCDC();
	}

	public override void FAGHHFMMNLH()
	{
		switch (ALAONCHIHOP.MNEECIJDKKK)
		{
		case 1u:
			MEEEPLDGHBJ = new IDNJHGCBNOK(this);
			break;
		case 2u:
			MEEEPLDGHBJ = new DKOFLGKMMIA(this);
			break;
		case 3u:
			MEEEPLDGHBJ = new NPPPCANGKEO(this);
			break;
		case 4u:
			MEEEPLDGHBJ = new NPHKIBDKDIH(this);
			break;
		case 5u:
			MEEEPLDGHBJ = new KPOIGHBJMIJ(this);
			break;
		default:
			MEEEPLDGHBJ = new IDNJHGCBNOK(this);
			break;
		}
	}

	public override void PPDFDNHBAIB()
	{
		MEEEPLDGHBJ.PPDFDNHBAIB();
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		MEEEPLDGHBJ.LKOLLIOIEBI(PHLIBECGKMO);
	}

	public override void MGNDPPLEBDM(DEDEPKJMNDP ILCDDLDDHCM, object AAIHONDHEGA)
	{
		MEEEPLDGHBJ.MGNDPPLEBDM(ILCDDLDDHCM, AAIHONDHEGA);
	}

	public int EGGIKNAFNIG(Character NDAJIJLLPDN, int LOKMLJIFKIO, Collider BNJHBAFAOPD)
	{
		if (MEEEPLDGHBJ is Enemy.PKMHHLPGCCE pKMHHLPGCCE)
		{
			return pKMHHLPGCCE.EGGIKNAFNIG(NDAJIJLLPDN, LOKMLJIFKIO, BNJHBAFAOPD);
		}
		return LOKMLJIFKIO;
	}
}
