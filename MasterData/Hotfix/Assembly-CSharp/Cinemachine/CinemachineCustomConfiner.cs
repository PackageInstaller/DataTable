using System.Collections.Generic;
using UnityEngine;

namespace Cinemachine;

public class CinemachineCustomConfiner : CinemachineExtension
{
	private List<IIOJAFBIFDB> LHDOAPPABOF = new List<IIOJAFBIFDB>();

	private int FLPLDECLMJE = -1;

	public bool Move;

	public Vector3 MoveDir;

	public Vector3 tempMove = Vector3.zero;

	public float speed = 4f;

	private Vector3 MHBMJEPNBAL;

	private Vector3 NBDHLCPBMIJ;

	[Range(0f, 1f)]
	public float lerp = 0.1f;

	private static CinemachineCustomConfiner HHBEHFHEGNC;

	public static CinemachineCustomConfiner NEHNHKGKEHF => HHBEHFHEGNC;

	public void OICKKMCHFEE(List<IIOJAFBIFDB> FPLOJJLALDF)
	{
		if (FPLOJJLALDF != null && FPLOJJLALDF.Count > 0)
		{
			LHDOAPPABOF = FPLOJJLALDF;
			HHBEHFHEGNC = this;
			HHBEHFHEGNC.enabled = true;
			CEPEOAFFCPL(INKJGPHMIFF());
		}
	}

	public bool PMFFEHIHELF(int ONIFPOFFDEJ, out IIOJAFBIFDB CJOCDAOMKFB)
	{
		CJOCDAOMKFB = default;
		if (ONIFPOFFDEJ < 0)
		{
			return false;
		}
		if (ONIFPOFFDEJ >= LHDOAPPABOF.Count)
		{
			return false;
		}
		CJOCDAOMKFB = LHDOAPPABOF.get_Item(ONIFPOFFDEJ);
		return true;
	}

	public bool LPAHAFMHODP(out IIOJAFBIFDB CJOCDAOMKFB)
	{
		return PMFFEHIHELF(FLPLDECLMJE, out CJOCDAOMKFB);
	}

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase ADKKEJKGCMJ, CinemachineCore.Stage FGFDEEDIBAO, ref CameraState DCNCKLOKFJM, float PHLIBECGKMO)
	{
		NBDHLCPBMIJ = INKJGPHMIFF();
		CEPEOAFFCPL(NBDHLCPBMIJ);
	}

	public bool CEPEOAFFCPL(Vector3 OPADFCOKLIM)
	{
		bool result = false;
		for (int i = 0; i < LHDOAPPABOF.Count; i++)
		{
			if (LHDOAPPABOF.get_Item(i).IFJABGMAMOB(OPADFCOKLIM))
			{
				FLPLDECLMJE = LHDOAPPABOF.get_Item(i).JFDBEBMJNEE;
				return true;
			}
		}
		return result;
	}

	public void MDDIJGIOCNH()
	{
		Color color = new Color(Color.green.a, Color.green.g, Color.green.b, 0.5f);
		Color color2 = new Color(Color.red.a, Color.red.g, Color.red.b, 0.5f);
		Color color3 = new Color(Color.cyan.a, Color.cyan.g, Color.cyan.b, 0.5f);
		Color color4 = new Color(Color.cyan.a, Color.cyan.g, Color.cyan.b, 0.5f);
		foreach (IIOJAFBIFDB item in LHDOAPPABOF)
		{
			Bounds cDNBHCNCOFM = item.CDNBHCNCOFM;
			Vector3 center = cDNBHCNCOFM.center;
			center.y = 1f;
			Gizmos.color = ((FLPLDECLMJE == item.JFDBEBMJNEE) ? color : color2);
			Vector3 center2 = center;
			cDNBHCNCOFM = item.CDNBHCNCOFM;
			Gizmos.DrawCube(center2, cDNBHCNCOFM.size);
			Gizmos.color = ((FLPLDECLMJE == item.JFDBEBMJNEE) ? color : color2);
			Gizmos.DrawSphere(item.JNCMOPENDAC(), item.MPEMILFGFEF());
		}
		Vector3 nBDHLCPBMIJ = NBDHLCPBMIJ;
		nBDHLCPBMIJ.y++;
		Gizmos.DrawCube(nBDHLCPBMIJ, Vector3.one);
		Gizmos.color = (true ? color3 : color4);
		Gizmos.DrawSphere(nBDHLCPBMIJ, 5f);
	}

	private Vector3 INKJGPHMIFF()
	{
		if (null == VirtualCamera.Follow)
		{
			return Vector3.zero;
		}
		Vector3 position = VirtualCamera.Follow.position;
		position.y = 0f;
		return position;
	}
}
