using LogEngine;
using UnityEngine;

public class GFHPAIOHGLI : KNENPGBDCJE
{
	public bool DHKGMLKDHDE;

	private double EMOAKGLALFD;

	private double ENBINDOKGLL;

	private double HJKFOKPLEAJ;

	private double PKADEEFPGEH;

	private float CPOGAOPFKGA;

	public void IOFKJGHJKFE(double JCAIHGAEPDD, double FGHOGOPGPKH)
	{
		if (!DHKGMLKDHDE)
		{
			ENBINDOKGLL = -2.0 * (JCAIHGAEPDD / 100.0) / FGHOGOPGPKH;
			EMOAKGLALFD = JCAIHGAEPDD / 100.0;
			HJKFOKPLEAJ = 0.0;
			PKADEEFPGEH = FGHOGOPGPKH;
			DHKGMLKDHDE = true;
			CPOGAOPFKGA = IIHMKDNGOAA.position.y;
			LoggerHelper.Info(IIHMKDNGOAA.gameObject.name + "被击飞，初速" + EMOAKGLALFD + "，持续" + PKADEEFPGEH);
		}
	}

	public override void ODMOPHHJKIN(float PHLIBECGKMO)
	{
		if (DHKGMLKDHDE)
		{
			HJKFOKPLEAJ += PHLIBECGKMO;
			Vector3 position = IIHMKDNGOAA.position;
			DHKGMLKDHDE = HJKFOKPLEAJ < PKADEEFPGEH;
			if (DHKGMLKDHDE)
			{
				position.y = (float)(EMOAKGLALFD * HJKFOKPLEAJ + 0.5 * ENBINDOKGLL * HJKFOKPLEAJ * HJKFOKPLEAJ);
			}
			else
			{
				position.y = CPOGAOPFKGA;
			}
			IIHMKDNGOAA.position = position;
		}
	}

	public override void FAGHHFMMNLH()
	{
	}

	public override void PPDFDNHBAIB()
	{
	}
}
