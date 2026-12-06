using UnityEngine;

namespace FogOfWarRenderer;

public class FogOfWarExplorer : MonoBehaviour
{
	public FOVType fovType;

	public float radius;

	private float JABPOFEKJMM;

	public float degree = 60f;

	private Vector3 COGBGGNJKEL;

	private Quaternion CKPEJDODPPM;

	private Vector2Int JMIKDDNOEAK;

	private FieldOfViewData HLIDADEHJLI;

	private bool JPLMEPBBNHM;

	private float IFLHEMEKOOC;

	private const float BFJOCGEBFDP = 0.5f;

	private void Update()
	{
		if (!(radius <= 0f) && !(transform == null))
		{
			if (DMAIBPDOCDD.AOMCEGAEPMB != null)
			{
				DMAIBPDOCDD.AOMCEGAEPMB.HKGCAEFPJEF(transform.position);
			}
			bool num = COGBGGNJKEL != transform.position || CKPEJDODPPM != transform.rotation || radius != JABPOFEKJMM;
			IFLHEMEKOOC += Time.deltaTime;
			if (num || IFLHEMEKOOC >= 0.5f)
			{
				IFLHEMEKOOC = 0f;
				DOFGHLOGLEB(ABGIDPCIHHI: true);
			}
		}
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.blue;
		Gizmos.DrawWireSphere(transform.position, radius);
	}

	public void INJEPMGBMBH(float GMEHEHENMOF)
	{
		if (GMEHEHENMOF != 0f)
		{
			if (GMEHEHENMOF >= 12f)
			{
				GMEHEHENMOF = 12f;
			}
			radius = GMEHEHENMOF;
		}
	}

	private void OnDestroy()
	{
		if (HLIDADEHJLI != null && FOWRenderer.IMEHFOJFKKB != null)
		{
			FOWRenderer.IMEHFOJFKKB.MGPCNNNNLOE(HLIDADEHJLI, fovType);
		}
		HLIDADEHJLI = null;
	}

	public void DOFGHLOGLEB(bool ABGIDPCIHHI = false)
	{
		COGBGGNJKEL = transform.position;
		CKPEJDODPPM = transform.rotation;
		if (!FOWRenderer.IMEHFOJFKKB || FOWRenderer.IMEHFOJFKKB.LENBBONGEKA == null)
		{
			return;
		}
		Vector2Int jMIKDDNOEAK = FOWRenderer.IMEHFOJFKKB.AMBANCFHFHN(transform.position);
		if (ABGIDPCIHHI || radius != JABPOFEKJMM || JMIKDDNOEAK.x != jMIKDDNOEAK.x || JMIKDDNOEAK.y != jMIKDDNOEAK.y || CKPEJDODPPM != transform.rotation || !JPLMEPBBNHM)
		{
			JMIKDDNOEAK = jMIKDDNOEAK;
			JPLMEPBBNHM = true;
			JABPOFEKJMM = radius;
			switch (fovType)
			{
			case FOVType.CircularOcclusion:
			case FOVType.Circular:
			{
				CircularFieldOfViewData obj2 = HLIDADEHJLI as CircularFieldOfViewData;
				obj2.position = transform.position;
				obj2.radius = radius;
				break;
			}
			case FOVType.SectorOcclusion:
			{
				SectorFieldOfViewData obj = HLIDADEHJLI as SectorFieldOfViewData;
				obj.position = transform.position;
				obj.radius = radius;
				obj.degrees = degree;
				obj.forward = new Vector2(transform.forward.x, transform.forward.z);
				break;
			}
			}
			FOWRenderer.IMEHFOJFKKB.ABGJELFGFCO(HLIDADEHJLI, fovType);
		}
	}

	private void Awake()
	{
		switch (fovType)
		{
		case FOVType.CircularOcclusion:
		case FOVType.Circular:
			HLIDADEHJLI = new CircularFieldOfViewData(transform.position, radius);
			break;
		case FOVType.SectorOcclusion:
			HLIDADEHJLI = new SectorFieldOfViewData(transform.position, radius, degree, transform.forward);
			break;
		}
	}
}
