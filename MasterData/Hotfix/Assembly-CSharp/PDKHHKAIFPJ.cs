using CommonFrameWork;
using UnityEngine;

public class PDKHHKAIFPJ : Singleton<PDKHHKAIFPJ>
{
	private bool IAKDMKLEGNO;

	public static KeyCode NFOKFLADCFI = KeyCode.Space;

	public static KeyCode KHPCKACGEBK = KeyCode.X;

	public static KeyCode CDCLAJFMHOB = KeyCode.C;

	private KeyCode CLMHNJMBDPH;

	private KeyCode LIIFAFPPFIM;

	private KeyCode HPBDAAFAEAN;

	private bool GEBNLJIOFPB;

	private bool DKBJJIAJCNB;

	private bool HLLDKAJPNFB;

	private bool ANNCAFIJFBA;

	private GPLPDHCMEIE NJLELAOLJLP;

	private Vector2 AMMPMOFMOEA;

	private Vector2 FCBMPCJLOIE;

	public string INJKPGNAKHP;

	public string KNCPFLEOPEG;

	public string INNFBGNKKNB;

	public GPLPDHCMEIE MKKBGFEOMCK()
	{
		NJLELAOLJLP.MGANMPKPBDP = false;
		NJLELAOLJLP.KHALGKCIKBD = false;
		NJLELAOLJLP.IJJLPDILNMB = false;
		NJLELAOLJLP.MGHPALGAPKG = false;
		EFDOAIOGOBF();
		if (AMMPMOFMOEA != Vector2.zero)
		{
			NJLELAOLJLP.BDFDDDMNJBL = AMMPMOFMOEA.x;
			NJLELAOLJLP.BOMFNOBHNJA = AMMPMOFMOEA.y;
		}
		else
		{
			NJLELAOLJLP.BDFDDDMNJBL = FCBMPCJLOIE.x;
			NJLELAOLJLP.BOMFNOBHNJA = FCBMPCJLOIE.y;
		}
		if (GEBNLJIOFPB)
		{
			NJLELAOLJLP.MGANMPKPBDP = true;
			GEBNLJIOFPB = false;
		}
		if (DKBJJIAJCNB)
		{
			NJLELAOLJLP.KHALGKCIKBD = true;
			DKBJJIAJCNB = false;
		}
		if (ANNCAFIJFBA)
		{
			NJLELAOLJLP.IJJLPDILNMB = true;
			ANNCAFIJFBA = false;
		}
		if (HLLDKAJPNFB)
		{
			NJLELAOLJLP.MGHPALGAPKG = true;
			HLLDKAJPNFB = false;
		}
		return NJLELAOLJLP;
	}

	internal static float AIBNBFMFIDJ(string EFBNCCHMFCE)
	{
		return Input.GetAxisRaw(EFBNCCHMFCE);
	}

	public void LPGHBBNLIFA()
	{
		NJLELAOLJLP = default;
		LPEOCPCCANE(NFOKFLADCFI, KHPCKACGEBK, CDCLAJFMHOB);
	}

	public void PCBFDHPABKD()
	{
		GEBNLJIOFPB = false;
		DKBJJIAJCNB = false;
		HLLDKAJPNFB = false;
		ANNCAFIJFBA = false;
		AMMPMOFMOEA = Vector2.zero;
	}

	public void BAAHENFHNPK(int PAPJDGEPNMB)
	{
		switch (PAPJDGEPNMB)
		{
		case 1:
			GEBNLJIOFPB = true;
			break;
		case 2:
			DKBJJIAJCNB = true;
			break;
		case 3:
			HLLDKAJPNFB = true;
			break;
		case 4:
			ANNCAFIJFBA = true;
			break;
		}
	}

	public void ONPEEKEDNDL(Vector2 AINAKKLMPEA)
	{
		AMMPMOFMOEA = AINAKKLMPEA;
	}

	internal GPLPDHCMEIE IELLHELKHFF()
	{
		return NJLELAOLJLP;
	}

	public void LPEOCPCCANE(KeyCode AHLIAMGDPGN, KeyCode GLMFLEDLPEK, KeyCode JEOBKKJDPFE)
	{
		CLMHNJMBDPH = AHLIAMGDPGN;
		LIIFAFPPFIM = GLMFLEDLPEK;
		HPBDAAFAEAN = JEOBKKJDPFE;
		INJKPGNAKHP = CLMHNJMBDPH.ToString();
		KNCPFLEOPEG = LIIFAFPPFIM.ToString();
		INNFBGNKKNB = HPBDAAFAEAN.ToString();
	}

	internal void EFDOAIOGOBF()
	{
		FCBMPCJLOIE = Vector2.zero;
		if (Input.GetKeyDown(CLMHNJMBDPH))
		{
			BAAHENFHNPK(1);
		}
		if (Input.GetKeyUp(CLMHNJMBDPH))
		{
			BAAHENFHNPK(2);
		}
		if (Input.GetKeyDown(HPBDAAFAEAN))
		{
			BAAHENFHNPK(3);
		}
		if (Input.GetKeyDown(LIIFAFPPFIM))
		{
			BAAHENFHNPK(4);
		}
		if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.DownArrow))
		{
			FCBMPCJLOIE = new Vector2(AIBNBFMFIDJ("Horizontal"), AIBNBFMFIDJ("Vertical"));
		}
	}

	internal void JIANGAOCLAP()
	{
	}

	public void CIDPFKJILEA(bool BHDDPNFDENJ)
	{
		IAKDMKLEGNO = BHDDPNFDENJ;
	}
}
