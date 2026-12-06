using UnityEngine;

namespace GF.DarKov;

public class DarKovSceneDynamicCollider : MonoBehaviour, CNCIPJKOFDL
{
	public Vector3 size = Vector3.one;

	public Vector3 offset = Vector3.zero;

	public bool showWireframe;

	private const float HGLCLHIFAMA = 0.1f;

	private bool GGPCNLGBNII;

	private bool AHHMLLKOCAH;

	private GBKHGKCNLLH PJJNOGMNMOP;

	private GBKHGKCNLLH.DDMOFGMNPKJ KHLHPLBANHB;

	private EMKDCEAOPID OBHIALELDAM;

	private uint IDGBOCMLJAH;

	private bool NIOHIKJOOBL;

	private float GNKJNEGAHPL;

	private Vector3 KCHHIPIJCKM;

	private Quaternion LLJAKIIEEIL;

	private EMKDCEAOPID MDDOHPAGAAJ
	{
		get
		{
			if (OBHIALELDAM == null)
			{
				OBHIALELDAM = DMAIBPDOCDD.ICEMGIBFMNL<EMKDCEAOPID>(GHNOMFLEBPF.DarKovPathFindManager);
			}
			return OBHIALELDAM;
		}
	}

	public string FGNOHPJDONM
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
		}
	}

	private void OnEnable()
	{
		if (!GGPCNLGBNII)
		{
			LPGHBBNLIFA();
		}
		DBEABLMAIIB(ECACABAAFDJ: true);
		BGICJNKDNEK();
		GDBEMOOOFOH();
		KCHHIPIJCKM = transform.position;
		LLJAKIIEEIL = transform.rotation;
		NIOHIKJOOBL = false;
		GNKJNEGAHPL = 0f;
	}

	private void GDBEMOOOFOH()
	{
		if (IDGBOCMLJAH == 0)
		{
			EMKDCEAOPID eMKDCEAOPID = MDDOHPAGAAJ;
			if (eMKDCEAOPID != null)
			{
				IDGBOCMLJAH = eMKDCEAOPID.NCFMDPEDLIP(transform.position, size, offset, transform.rotation);
			}
		}
	}

	public void KAHDGHAEOPC(string DMLAAAJAFLL)
	{
		if (!string.IsNullOrEmpty(DMLAAAJAFLL))
		{
			string[] array = DMLAAAJAFLL.Split(',');
			if (array.Length != 0)
			{
				offset.x = float.Parse(array[0]);
			}
			if (array.Length > 1)
			{
				offset.y = float.Parse(array[1]);
			}
			if (array.Length > 2)
			{
				offset.z = float.Parse(array[2]);
			}
			if (array.Length > 3)
			{
				size.x = float.Parse(array[3]);
			}
			if (array.Length > 4)
			{
				size.y = float.Parse(array[4]);
			}
			if (array.Length > 5)
			{
				size.z = float.Parse(array[5]);
			}
		}
	}

	public string NDOOMPLEEBK()
	{
		return string.Join(",", offset.x, offset.y, offset.z, size.x, size.y, size.z);
	}

	private void BGICJNKDNEK()
	{
		if (KHLHPLBANHB != null)
		{
			KHLHPLBANHB.BMPKMJAHGJB = transform.position;
			KHLHPLBANHB.MBBACMGANGM = transform.rotation;
			KHLHPLBANHB.AJDDJIHICGJ = true;
		}
	}

	private void Awake()
	{
		if (!GGPCNLGBNII)
		{
			LPGHBBNLIFA();
		}
	}

	private void OMGHEMBAFNK()
	{
		if (IDGBOCMLJAH != 0)
		{
			MDDOHPAGAAJ?.OMGHEMBAFNK(IDGBOCMLJAH);
			IDGBOCMLJAH = 0u;
		}
	}

	private void Update()
	{
		if (!GGPCNLGBNII)
		{
			LPGHBBNLIFA();
		}
		if (GGPCNLGBNII && !AHHMLLKOCAH)
		{
			DBEABLMAIIB(ECACABAAFDJ: true);
		}
		GNKJNEGAHPL += Time.deltaTime;
		if (!(GNKJNEGAHPL < 0.1f))
		{
			GNKJNEGAHPL = 0f;
			Vector3 position = transform.position;
			Quaternion rotation = transform.rotation;
			if (position != KCHHIPIJCKM || rotation != LLJAKIIEEIL)
			{
				KCHHIPIJCKM = position;
				LLJAKIIEEIL = rotation;
				BGICJNKDNEK();
				OMGHEMBAFNK();
				NIOHIKJOOBL = true;
			}
			else if (NIOHIKJOOBL)
			{
				GDBEMOOOFOH();
				NIOHIKJOOBL = false;
			}
		}
	}

	private void DBEABLMAIIB(bool ECACABAAFDJ)
	{
		if (KHLHPLBANHB != null && KHLHPLBANHB.BJHIGAPDGBP != 0 && PJJNOGMNMOP != null)
		{
			AHHMLLKOCAH = ECACABAAFDJ;
			if (AHHMLLKOCAH)
			{
				PJJNOGMNMOP.CHEOANDAGAM(KHLHPLBANHB.BJHIGAPDGBP, 4u);
			}
			else
			{
				PJJNOGMNMOP.GGNIPKNAHKJ(KHLHPLBANHB.BJHIGAPDGBP, 4u);
			}
		}
	}

	private void OnDisable()
	{
		if (!GGPCNLGBNII)
		{
			LPGHBBNLIFA();
		}
		DBEABLMAIIB(ECACABAAFDJ: false);
		OMGHEMBAFNK();
		NIOHIKJOOBL = false;
		GNKJNEGAHPL = 0f;
	}

	private void OnDestroy()
	{
		OMGHEMBAFNK();
		if (KHLHPLBANHB != null && KHLHPLBANHB.BJHIGAPDGBP != 0)
		{
			PJJNOGMNMOP?.FIBAAEDGHFC(KHLHPLBANHB.BJHIGAPDGBP);
			KHLHPLBANHB = null;
		}
	}

	private void LPGHBBNLIFA()
	{
		PJJNOGMNMOP = PMOPOAMOAHO.KKEFBKJAOGA<GBKHGKCNLLH>();
		if (PJJNOGMNMOP != null)
		{
			GGPCNLGBNII = true;
			KHLHPLBANHB = new GBKHGKCNLLH.DDMOFGMNPKJ();
			GBKHGKCNLLH.ICBOBKCDFBF iCBOBKCDFBF = new GBKHGKCNLLH.ICBOBKCDFBF();
			iCBOBKCDFBF.NLCEOGLCJCH = JJHIGFGHGMP.Cube;
			iCBOBKCDFBF.LLNFIDOBHCG = offset;
			iCBOBKCDFBF.OCIPEFDNGOB = size;
			KHLHPLBANHB.HCGOICAFHMJ = new GBKHGKCNLLH.ICBOBKCDFBF[1] { iCBOBKCDFBF };
			KHLHPLBANHB.BMPKMJAHGJB = transform.position;
			KHLHPLBANHB.MBBACMGANGM = transform.rotation;
			KHLHPLBANHB.AJDDJIHICGJ = true;
			KHLHPLBANHB.IILIILDOLFG = true;
			PJJNOGMNMOP.HAPGGBKAPNI(KHLHPLBANHB);
		}
	}
}
