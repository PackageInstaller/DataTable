using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class EAKLFIJDEMJ : Singleton<EAKLFIJDEMJ>
{
	private class DIBDFLFBPFM
	{
		private MirrorCamera BEELFLHPLIJ;

		private HashSet<int> DBDMPDFKCKK = new HashSet<int>();

		private List<Material> KJJAKMPCLFB = new List<Material>();

		private const string DIFJKLMBKME = "_ReflectionTex";

		private int BNDABLBDFON;

		public int CMDIAGMCCOO(int GIHANCHNOKE)
		{
			if (BNDABLBDFON > GIHANCHNOKE)
			{
				return BNDABLBDFON;
			}
			if (BEELFLHPLIJ != null)
			{
				BEELFLHPLIJ.CMDIAGMCCOO();
				for (int i = 0; i < KJJAKMPCLFB.Count; i++)
				{
					if (KJJAKMPCLFB.get_Item(i).HasProperty("_ReflectionTex"))
					{
						KJJAKMPCLFB.get_Item(i).SetTexture("_ReflectionTex", BEELFLHPLIJ.APGDOBGPBLP);
					}
				}
			}
			BNDABLBDFON = GIHANCHNOKE + 1;
			return BNDABLBDFON;
		}

		public void BGEOHDGJPOC()
		{
			DBDMPDFKCKK.Clear();
			KJJAKMPCLFB.Clear();
		}

		public DIBDFLFBPFM(MirrorCamera FIDKFDAAMKD)
		{
			BEELFLHPLIJ = FIDKFDAAMKD;
		}

		public void FIDDKBNNFLO(Renderer BBDIJKAODIH)
		{
			int instanceID = BBDIJKAODIH.GetInstanceID();
			if (!DBDMPDFKCKK.Contains(instanceID) && BBDIJKAODIH.sharedMaterial != null)
			{
				if (!KJJAKMPCLFB.Contains(BBDIJKAODIH.sharedMaterial))
				{
					KJJAKMPCLFB.Add(BBDIJKAODIH.sharedMaterial);
				}
				DBDMPDFKCKK.Add(instanceID);
			}
		}
	}

	private Dictionary<int, DIBDFLFBPFM> CGFDDILGAIG = new Dictionary<int, DIBDFLFBPFM>();

	public void CMDIAGMCCOO(MirrorObject IDLHMPKIKGG)
	{
	}

	public void LPGHBBNLIFA()
	{
	}

	public void HPAAGBKDNIC(MirrorCamera FIDKFDAAMKD)
	{
		int instanceID = FIDKFDAAMKD.GetInstanceID();
		if (!CGFDDILGAIG.ContainsKey(instanceID))
		{
			CGFDDILGAIG.Add(instanceID, new DIBDFLFBPFM(FIDKFDAAMKD));
		}
	}

	private DIBDFLFBPFM CMCHJEBLILN(MirrorObject IDLHMPKIKGG)
	{
		if (IDLHMPKIKGG == null || IDLHMPKIKGG.mirrorCam == null)
		{
			return null;
		}
		int instanceID = IDLHMPKIKGG.mirrorCam.GetInstanceID();
		if (!CGFDDILGAIG.ContainsKey(instanceID))
		{
			HPAAGBKDNIC(IDLHMPKIKGG.mirrorCam);
			NMALMNGGAMO(IDLHMPKIKGG);
		}
		return CGFDDILGAIG.get_Item(instanceID);
	}

	public void NMALMNGGAMO(MirrorObject IDLHMPKIKGG)
	{
		if (!(IDLHMPKIKGG == null) && !(IDLHMPKIKGG.mirrorCam == null))
		{
			MeshRenderer component = IDLHMPKIKGG.GetComponent<MeshRenderer>();
			CMCHJEBLILN(IDLHMPKIKGG).FIDDKBNNFLO(component);
		}
	}

	public void BCFPBHNMAOC()
	{
		foreach (KeyValuePair<int, DIBDFLFBPFM> item in CGFDDILGAIG)
		{
			item.Value.BGEOHDGJPOC();
		}
		CGFDDILGAIG.Clear();
	}
}
