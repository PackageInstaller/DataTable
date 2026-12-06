using FireLineOut.Logic;
using UnityEngine;

public abstract class JJJJBAOLEJH
{
	public string LOFOELMBDBM;

	public FJGGDJHHOJG PAPJDGEPNMB = FJGGDJHHOJG.normalBall;

	public float DJDIEELCCBG;

	public float KKIJNHJOADO;

	public float FOAFELJDNIJ;

	public float BOJGHFMAGEF;

	public float FMDDONDECMJ;

	public int LOKMLJIFKIO;

	public bool GLDCDPLHAAK;

	public int KDLOGDNAJHF;

	public float CBJMBGJMGIC;

	public abstract void EPMHCKALLEN(MonsterBaseNew IGHOKCLHMJE);

	public virtual void HABHCMHFGCM(int KDLOGDNAJHF)
	{
		BKFDBGBPEIM dataById = LKPKEOCIFAI.PAGAEFFEMDD.GetDataById(KDLOGDNAJHF);
		this.KDLOGDNAJHF = KDLOGDNAJHF;
		DJDIEELCCBG = (float)dataById.DJDIEELCCBG;
		KKIJNHJOADO = DJDIEELCCBG;
		LOKMLJIFKIO = dataById.LOKMLJIFKIO;
		BOJGHFMAGEF = (float)dataById.BOJGHFMAGEF;
		LOFOELMBDBM = dataById.LOFOELMBDBM;
		PAPJDGEPNMB = (FJGGDJHHOJG)dataById.PAPJDGEPNMB;
		FOAFELJDNIJ = dataById.FOAFELJDNIJ;
		FMDDONDECMJ = (float)dataById.FMDDONDECMJ;
		CBJMBGJMGIC = (float)dataById.CBJMBGJMGIC;
	}

	public abstract void EPMHCKALLEN(MonsterBase IGHOKCLHMJE);

	public virtual void LKOLLIOIEBI()
	{
		KKIJNHJOADO -= Time.deltaTime;
		if (KKIJNHJOADO < 0f)
		{
			KKIJNHJOADO = 0f;
		}
	}

	public virtual void POABDCDJEOD(int KDLOGDNAJHF)
	{
		PJICBOBHMCJ dataById = LKPKEOCIFAI.KFJCNBPKANN.GetDataById(KDLOGDNAJHF);
		this.KDLOGDNAJHF = KDLOGDNAJHF;
		DJDIEELCCBG = (float)dataById.DJDIEELCCBG;
		KKIJNHJOADO = DJDIEELCCBG;
		LOFOELMBDBM = dataById.LOFOELMBDBM;
	}
}
