using UnityEngine.AI;

public static class NAILHOBIFBE
{
	public const float HKPHPEABOME = 0.2f;

	public const float KCOPADBNMDM = 1.6f;

	public const float BMENLKABNCF = 0.4f;

	public const float OBIIJLFJDNG = 45f;

	public const float IBLGOKEDGAF = 0.05f;

	public static NavMeshBuildSettings ABDBGHBNFHP()
	{
		NavMeshBuildSettings settingsByID = NavMesh.GetSettingsByID(0);
		settingsByID.agentRadius = 0.2f;
		settingsByID.agentHeight = 1.6f;
		settingsByID.agentClimb = 0.4f;
		settingsByID.agentSlope = 45f;
		settingsByID.overrideVoxelSize = true;
		settingsByID.voxelSize = 0.05f;
		return settingsByID;
	}

	public static void KJJDCAEPAGF(NavMeshSurface AEBNHOBAMIG)
	{
		if (!(AEBNHOBAMIG == null))
		{
			AEBNHOBAMIG.GPBGBOLPFBM = true;
			AEBNHOBAMIG.NAGNPNOMGGA = 0.2f;
			AEBNHOBAMIG.LAAPEOILLMP = 1.6f;
			AEBNHOBAMIG.NCPCIDPBMPN = 0.4f;
			AEBNHOBAMIG.OMCEGPELHAG = 45f;
			AEBNHOBAMIG.NCNDPIKPFDB = true;
			AEBNHOBAMIG.HDBCABHPAEI = 0.05f;
		}
	}
}
