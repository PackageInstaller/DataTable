using UnityEngine;

namespace RootMotion.FinalIK;

public class VRIKLODController : MonoBehaviour
{
	public Renderer LODRenderer;

	public float LODDistance = 15f;

	public bool allowCulled = true;

	private VRIK PLCPKFDFEGJ;

	private void Update()
	{
		PLCPKFDFEGJ.solver.LOD = NKPAJAACELJ();
	}

	private void Start()
	{
		PLCPKFDFEGJ = GetComponent<VRIK>();
	}

	private int NKPAJAACELJ()
	{
		if (allowCulled)
		{
			if (LODRenderer == null)
			{
				return 0;
			}
			if (!LODRenderer.isVisible)
			{
				return 2;
			}
		}
		if ((PLCPKFDFEGJ.transform.position - Camera.main.transform.position).sqrMagnitude > LODDistance * LODDistance)
		{
			return 1;
		}
		return 0;
	}
}
