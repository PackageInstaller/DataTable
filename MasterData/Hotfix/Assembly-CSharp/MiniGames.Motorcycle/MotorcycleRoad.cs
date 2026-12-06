using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

namespace MiniGames.Motorcycle;

public class MotorcycleRoad : MonoBehaviour
{
	public KIMKCOLCINJ trackData;

	private GameObject BOEENPIHHPI;

	private bool FCKNEEFPDIJ;

	public List<MotorcycleObstacleBase> obstacles = new List<MotorcycleObstacleBase>();

	public List<MotorcycleRoadItem> roadItems = new List<MotorcycleRoadItem>();

	public List<MotorcycleTrapPoint> trapPoints = new List<MotorcycleTrapPoint>();

	public void LPGHBBNLIFA(KIMKCOLCINJ GKMEIICPEMB, string PPJBEMMDACA)
	{
		trackData = GKMEIICPEMB;
		gameObject.name = "Road-" + GKMEIICPEMB.IHCHOJFOAAJ;
		if (!FCKNEEFPDIJ)
		{
			FCKNEEFPDIJ = true;
			Transform transform = base.transform.Find("SenceEffect");
			if (transform != null)
			{
				string text = PPJBEMMDACA;
				if (text.EndsWith(".prefab"))
				{
					text = text.Substring(0, text.Length - 7);
				}
				text = ((GameRoot.Instance.AdapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.Mobile) ? (text + "_Effect_GFPC") : (text + "_Effect_GFMB"));
				text += ".prefab";
				BOEENPIHHPI = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(text);
				if (BOEENPIHHPI != null)
				{
					BOEENPIHHPI.transform.SetParent(transform);
					BOEENPIHHPI.transform.MDCAEBBOIKK();
				}
			}
		}
		LGDMNNBMMDD();
	}

	private void Awake()
	{
		KBEBLHEANKM.CKHENGIOEJI(transform, DHEOCPONLHG.PPOMFPJJPFJ("Environment"));
	}

	public void AEBOEJCLMPB(MotorcycleRoadItem DAMOJHHMHIG)
	{
		roadItems.Add(DAMOJHHMHIG);
	}

	public void HBDLLHPCLKP(MotorcycleTrapPoint HPKJPPFEDDH)
	{
		trapPoints.Add(HPKJPPFEDDH);
	}

	public void GDBEMOOOFOH(MotorcycleObstacleBase HIBEBMKDCCD)
	{
		obstacles.Add(HIBEBMKDCCD);
	}

	private void OnDestroy()
	{
		if (BOEENPIHHPI != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BOEENPIHHPI);
			BOEENPIHHPI = null;
		}
	}

	public void LGDMNNBMMDD()
	{
		foreach (MotorcycleObstacleBase obstacle in obstacles)
		{
			MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.trackGeneration.DBKDPMLMFKP(obstacle);
		}
		foreach (MotorcycleRoadItem roadItem in roadItems)
		{
			MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.trackGeneration.OMKJKPIFGMI(roadItem);
		}
		foreach (MotorcycleTrapPoint trapPoint in trapPoints)
		{
			MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.trackGeneration.EDIEBDFEPGP(trapPoint);
		}
		obstacles.Clear();
		roadItems.Clear();
		trapPoints.Clear();
	}
}
