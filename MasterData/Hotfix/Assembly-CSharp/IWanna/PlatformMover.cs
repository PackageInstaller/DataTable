using UnityEngine;

namespace IWanna;

public class PlatformMover : MonoBehaviour
{
	private Rigidbody2D JKEPHDHKEHH;

	private Vector3 KCHHIPIJCKM;

	public bool enableMoverTest;

	public float testMoverSpeed = 0.5f;

	public Transform testMoverStart;

	public Transform testMoverEnd;

	private bool KAOCAPLFJCF = true;

	private Vector3 CPJONODCAAI;

	private Vector3 HGAIMLOPJDA;

	private Vector3 AFEANGCIHIP;

	private bool BJLMHLMBNJC;

	public Vector3 EOBFBCMLJCC => HGAIMLOPJDA;

	private void Awake()
	{
		JKEPHDHKEHH = GetComponent<Rigidbody2D>();
	}

	public void Update()
	{
	}

	private void DNGKJEGBEJG()
	{
		Vector3 vector = (KAOCAPLFJCF ? testMoverStart.position : testMoverEnd.position);
		Vector3 normalized = (vector - transform.position).normalized;
		if (Vector3.Distance(transform.position, vector) < 0.1f)
		{
			KAOCAPLFJCF = !KAOCAPLFJCF;
		}
		else
		{
			BHHCDDGFLFL(normalized * testMoverSpeed * Time.fixedDeltaTime);
		}
	}

	public void JGPKILCIBIG(Vector3 HIBJHKBGELE)
	{
		BJLMHLMBNJC = true;
		AFEANGCIHIP = HIBJHKBGELE;
	}

	private void OnEnable()
	{
		if (Application.isPlaying && JALNGJCIDDI.IMEHFOJFKKB != null)
		{
			JALNGJCIDDI.IMEHFOJFKKB.FLLCAJOPEPM(this);
		}
	}

	public void MIJIAMFGIAD()
	{
		if (enableMoverTest)
		{
			DNGKJEGBEJG();
		}
		HGAIMLOPJDA = CPJONODCAAI;
	}

	private void OnDisable()
	{
		if (Application.isPlaying)
		{
			BJLMHLMBNJC = false;
			if (JALNGJCIDDI.IMEHFOJFKKB != null)
			{
				JALNGJCIDDI.IMEHFOJFKKB.FALILLHCGEP(this);
			}
		}
	}

	public void BHHCDDGFLFL(Vector3 HIBJHKBGELE)
	{
		CPJONODCAAI += HIBJHKBGELE;
	}

	public void CECKBGDJDJB()
	{
		if (BJLMHLMBNJC)
		{
			JKEPHDHKEHH.MovePosition(AFEANGCIHIP);
			BJLMHLMBNJC = false;
		}
		else if (!IEDIOGNEBPA.MFFMIEOCOIA(HGAIMLOPJDA))
		{
			JKEPHDHKEHH.MovePosition(JKEPHDHKEHH.position + new Vector2(HGAIMLOPJDA.x, HGAIMLOPJDA.y));
		}
		CPJONODCAAI = Vector3.zero;
	}
}
