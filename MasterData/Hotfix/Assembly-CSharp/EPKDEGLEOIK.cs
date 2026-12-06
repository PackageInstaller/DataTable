using CommonFrameWork;
using MiniGames.TpsShoot;
using UnityEngine;

public class EPKDEGLEOIK : DIDHDFKLOEP
{
	private Vector3 IJGPAIGGCEM;

	private bool FGECFDNFAHM => MJLJPJGDOHN.HJLFIPMGNGH == OJHAEMCFGCP.Move;

	public void PDPOEGBNICF(Vector3 NECLBOLDOHM)
	{
		if (MJLJPJGDOHN.OIAJDGGINCE())
		{
			IGGPAILHDAB(DEDEPKJMNDP.OnMoveStart);
			IJGPAIGGCEM = NECLBOLDOHM;
			BPDALEJBNMO(NECLBOLDOHM);
		}
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (!FGECFDNFAHM)
		{
			return;
		}
		float num = AEDFHHMOFEA<FPFJNNFJKFB>().JOKJKBCBJAG(NANILKEGECB.SpeedUp);
		float num2 = (float)ALAONCHIHOP.CMANGIJMOKN * (1f + num * 0.01f) / 100f;
		Vector3 position = PPJGFEAOAKE.position;
		PPJGFEAOAKE.position = Vector3.MoveTowards(PPJGFEAOAKE.position, IJGPAIGGCEM, num2 * PHLIBECGKMO);
		if (PPJGFEAOAKE.position == IJGPAIGGCEM)
		{
			IGGPAILHDAB(DEDEPKJMNDP.OnMoveEnd);
		}
		foreach (NutWall nutWall in MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.nutWalls)
		{
			if (nutWall.GEBMFPHEPAG(AGFOOEIJDHF))
			{
				PPJGFEAOAKE.position = position;
				IGGPAILHDAB(DEDEPKJMNDP.OnImpactingNut, nutWall);
				break;
			}
		}
	}

	public override void FAGHHFMMNLH()
	{
	}

	public void BPDALEJBNMO(Vector3 NECLBOLDOHM)
	{
		NECLBOLDOHM.y = AGFOOEIJDHF.transform.position.y;
		AGFOOEIJDHF.transform.LookAt(NECLBOLDOHM);
	}

	public override void PPDFDNHBAIB()
	{
	}

	public void GHLECOCMHFL()
	{
		IGGPAILHDAB(DEDEPKJMNDP.OnMoveEnd);
	}
}
