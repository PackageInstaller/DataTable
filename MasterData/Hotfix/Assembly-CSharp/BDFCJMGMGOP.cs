using System.Collections.Generic;
using UnityEngine;

internal sealed class BDFCJMGMGOP
{
	private const int OFJNNPDBMAP = 32;

	private readonly RaycastHit[] AFKKCCDHJGN = new RaycastHit[32];

	public void JGKBJNMGBKI(IList<DJFEGKEOLEE> CALGLMJKFMC, List<GBILFDIJNJE> JNPKKNPHAOK, FMAFIBGNGHD JLGHAFBMMJN)
	{
		JNPKKNPHAOK.Clear();
		if (JNPKKNPHAOK.Capacity < CALGLMJKFMC.Count)
		{
			JNPKKNPHAOK.Capacity = CALGLMJKFMC.Count;
		}
		for (int i = 0; i < CALGLMJKFMC.Count; i++)
		{
			DJFEGKEOLEE fAMFIJKJMEL = CALGLMJKFMC.get_Item(i);
			JNPKKNPHAOK.Add(JGKBJNMGBKI(fAMFIJKJMEL, JLGHAFBMMJN));
		}
	}

	internal GBILFDIJNJE JGKBJNMGBKI(DJFEGKEOLEE FAMFIJKJMEL, FMAFIBGNGHD JLGHAFBMMJN)
	{
		if (LPJDJBKNADC(FAMFIJKJMEL, JLGHAFBMMJN, out var KLCPEBDGJAM))
		{
			return new GBILFDIJNJE
			{
				JJHIEGJDPCP = FAMFIJKJMEL.JJHIEGJDPCP,
				NEBBDNDPPHF = FAMFIJKJMEL.NEBBDNDPPHF,
				NNFGGLHEJEH = new Vector3(FAMFIJKJMEL.NEBBDNDPPHF.x, KLCPEBDGJAM + JLGHAFBMMJN.BCCIDFAAACE, FAMFIJKJMEL.NEBBDNDPPHF.z),
				OCNBOFBKLEH = Vector3.up,
				IGFIFGLIPDK = KLCPEBDGJAM,
				CPOBKKEACHD = 0,
				LOILLEENKPO = true,
				JGKGMNMJIMK = false
			};
		}
		int num = Physics.RaycastNonAlloc(FAMFIJKJMEL.NEBBDNDPPHF + Vector3.up * JLGHAFBMMJN.GMGGBJDKIHC, maxDistance: JLGHAFBMMJN.GMGGBJDKIHC + JLGHAFBMMJN.JIOOOINCFHG, direction: Vector3.down, results: AFKKCCDHJGN, layerMask: JLGHAFBMMJN.BJEEFAMCJLI, queryTriggerInteraction: JLGHAFBMMJN.KNIMOCMBLOA);
		bool flag = false;
		bool jGKGMNMJIMK = false;
		float num2 = float.MaxValue;
		RaycastHit raycastHit = default;
		for (int i = 0; i < num; i++)
		{
			RaycastHit raycastHit2 = AFKKCCDHJGN[i];
			if (!(raycastHit2.collider == null))
			{
				if (FAMFIJKJMEL.OKDABHFINID && Mathf.Abs(raycastHit2.point.y - FAMFIJKJMEL.JAIEDBHFIBL) > JLGHAFBMMJN.DCDEONIAFDP)
				{
					jGKGMNMJIMK = true;
				}
				else if (!(raycastHit2.distance >= num2))
				{
					num2 = raycastHit2.distance;
					raycastHit = raycastHit2;
					flag = true;
				}
			}
		}
		GBILFDIJNJE result = new GBILFDIJNJE
		{
			JJHIEGJDPCP = FAMFIJKJMEL.JJHIEGJDPCP,
			NEBBDNDPPHF = FAMFIJKJMEL.NEBBDNDPPHF,
			NNFGGLHEJEH = FAMFIJKJMEL.NEBBDNDPPHF,
			OCNBOFBKLEH = Vector3.up,
			CPOBKKEACHD = 0,
			LOILLEENKPO = flag,
			JGKGMNMJIMK = jGKGMNMJIMK
		};
		if (flag)
		{
			result.IGFIFGLIPDK = raycastHit.point.y;
			result.NNFGGLHEJEH = raycastHit.point + raycastHit.normal * JLGHAFBMMJN.BCCIDFAAACE;
			result.OCNBOFBKLEH = ((raycastHit.normal.sqrMagnitude > 1E-06f) ? raycastHit.normal.normalized : Vector3.up);
			result.CPOBKKEACHD = raycastHit.collider.GetInstanceID();
		}
		return result;
	}

	private static bool LPJDJBKNADC(DJFEGKEOLEE FAMFIJKJMEL, FMAFIBGNGHD JLGHAFBMMJN, out float KLCPEBDGJAM)
	{
		KLCPEBDGJAM = FAMFIJKJMEL.NEBBDNDPPHF.y;
		if (!JLGHAFBMMJN.LHHHJHGDCGE)
		{
			return false;
		}
		if (!MLJGOCMEKNM.NKDEPGFLBOL(FAMFIJKJMEL.NEBBDNDPPHF, JLGHAFBMMJN.PHGHGGMBGKO, JLGHAFBMMJN.DCMOGHMBACD, out KLCPEBDGJAM))
		{
			return false;
		}
		if (FAMFIJKJMEL.OKDABHFINID)
		{
			return Mathf.Abs(KLCPEBDGJAM - FAMFIJKJMEL.JAIEDBHFIBL) <= JLGHAFBMMJN.DCDEONIAFDP;
		}
		return true;
	}
}
