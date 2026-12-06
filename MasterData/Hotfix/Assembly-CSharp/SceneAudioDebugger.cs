using System.Collections.Generic;
using EditorPlugins.GFAutoBuild;
using UnityEngine;

public class SceneAudioDebugger : MonoBehaviour
{
	public bool showGroundMaterial;

	public bool showEnvironmentAudio;

	public float GRID_SIZE = 1.8f;

	private List<PlaceLabelStructForDisplay> MFHIIKAEFBC;

	public static void LFMAKOEFGDN(Bounds DFADCJIPDON, float JAOFECPBHIP, Color CFEKHLFNEMO)
	{
	}

	private void Start()
	{
		CADKDOAFKON();
	}

	private void OnDrawGizmos()
	{
		if (showGroundMaterial && JDBOEGLHBBG.IMEHFOJFKKB?.AFAEGCLDJJJ != null)
		{
			LevelWalkingSoundData gIGAMCJBAKO = JDBOEGLHBBG.IMEHFOJFKKB.AFAEGCLDJJJ;
			CODMHDJHFBG(gIGAMCJBAKO);
			HELKDAAEIPC(gIGAMCJBAKO);
		}
	}

	private void CODMHDJHFBG(LevelWalkingSoundData GIGAMCJBAKO)
	{
		if (GIGAMCJBAKO.placeLabelStructArray == null)
		{
			return;
		}
		Rect area = GIGAMCJBAKO.area;
		int num = (int)(area.size.x / GRID_SIZE);
		int num2 = (int)(area.size.y / GRID_SIZE);
		Vector3 vector = new Vector3(area.min.x, 0f, area.min.y);
		Color cFEKHLFNEMO = new Color(1f, 0.35f, 0.2f);
		for (int i = 0; i < num2; i++)
		{
			for (int j = 0; j < num; j++)
			{
				LFMAKOEFGDN(new Bounds(new Vector3((float)j + 0.5f, 0f, (float)i + 0.5f) * GRID_SIZE + vector, new Vector3(GRID_SIZE, GRID_SIZE, GRID_SIZE)), GRID_SIZE, cFEKHLFNEMO);
			}
		}
	}

	public void CADKDOAFKON()
	{
	}

	public void HELKDAAEIPC(LevelWalkingSoundData GIGAMCJBAKO)
	{
	}
}
