using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UI._3DModel.CollectionRoom;
using UnityEngine;

public class HBMFFGOAAJB
{
	private uint JLEFCLAGEIJ;

	private KLOIIODGNDP CGIJLBHPJJK;

	[CompilerGenerated]
	private GameObject CEGKJHANMHL__BackingField;

	public List<CollectionShowcaseItem> COHGGALCHDO;

	private CollectionRoomObjManager HMFIOOJGPPE;

	private List<MeshRenderer> BKALDFGNOGO = new List<MeshRenderer>();

	private Material CEIDFONHFOG;

	public GameObject BIOGCFFFGEJ
	{
		[CompilerGenerated]
		get
		{
			return CEGKJHANMHL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CEGKJHANMHL__BackingField = value;
		}
	}

	public Transform EEICGDNBCHC => BIOGCFFFGEJ.transform;

	public HBMFFGOAAJB(CollectionRoomObjManager OMMAHNFIILP)
	{
		HMFIOOJGPPE = OMMAHNFIILP;
	}

	public void GCOIBHGFMOC()
	{
		NHGBIGJNEIN();
		if (COHGGALCHDO != null && COHGGALCHDO.Count > 0)
		{
			foreach (CollectionShowcaseItem item in COHGGALCHDO)
			{
				item?.MHEEICBDOEE();
			}
		}
		COHGGALCHDO = null;
		if (null != BIOGCFFFGEJ)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BIOGCFFFGEJ);
		}
	}

	public (uint areaIndex, uint posIndex) HAMLJADMKOP(uint DIFPDBHBDAA)
	{
		uint item = 255u;
		uint item2 = 255u;
		if (COHGGALCHDO == null || COHGGALCHDO.Count == 0)
		{
			return (areaIndex: item, posIndex: item2);
		}
		AEALEEPCNCO aEALEEPCNCO = new AEALEEPCNCO(HMFIOOJGPPE);
		if (!aEALEEPCNCO.NJICNNAFOCG(DIFPDBHBDAA))
		{
			return (areaIndex: item, posIndex: item2);
		}
		for (int i = 0; i < COHGGALCHDO.Count; i++)
		{
			CollectionShowcaseItem collectionShowcaseItem = COHGGALCHDO.get_Item(i);
			Vector2Int vector2Int = collectionShowcaseItem.MOHAJCKEMHL - aEALEEPCNCO.DJKPAMKMLEG;
			if (vector2Int.x < 0 || vector2Int.y < 0)
			{
				continue;
			}
			for (int j = 0; j < collectionShowcaseItem.MOHAJCKEMHL.x; j += aEALEEPCNCO.DJKPAMKMLEG.x)
			{
				if (collectionShowcaseItem.HLALIONNOKO((uint)j, aEALEEPCNCO.DJKPAMKMLEG))
				{
					return (areaIndex: (uint)i, posIndex: (uint)j);
				}
			}
		}
		return (areaIndex: item, posIndex: item2);
	}

	public bool HLALIONNOKO(uint HBEALIHDADG, uint FDFDMHAIGAM, Vector2Int AIGIHCNDCGL)
	{
		if (!JKODDMHHPFC(HBEALIHDADG, FDFDMHAIGAM, new Vector2Int(1, 1)))
		{
			return false;
		}
		return COHGGALCHDO.get_Item((int)HBEALIHDADG).HLALIONNOKO(FDFDMHAIGAM, AIGIHCNDCGL);
	}

	public void DAICJNFOHJJ()
	{
		if (COHGGALCHDO != null && 0 < COHGGALCHDO.Count)
		{
			for (int i = 0; i < COHGGALCHDO.Count; i++)
			{
				COHGGALCHDO.get_Item(i).DAICJNFOHJJ();
			}
		}
	}

	public void JFBKIFLMANC(GameObject BPNAMLNEDMJ)
	{
		BIOGCFFFGEJ = BPNAMLNEDMJ;
		MNPLNPKHPJD();
	}

	public Vector3 JPFBCEEIMMM(uint HBEALIHDADG, uint FDFDMHAIGAM)
	{
		if (!JKODDMHHPFC(HBEALIHDADG, FDFDMHAIGAM, new Vector2Int(1, 1)))
		{
			return default;
		}
		return COHGGALCHDO.get_Item((int)HBEALIHDADG).PLBDIDJACPG(FDFDMHAIGAM);
	}

	private void OEKPCGJKCKH()
	{
		if (COHGGALCHDO != null && 0 < COHGGALCHDO.Count)
		{
			for (int i = 0; i < COHGGALCHDO.Count; i++)
			{
				COHGGALCHDO.get_Item(i).BCEIJIAHMOJ(i);
			}
		}
	}

	public void JNMIACLMIMC(uint KPHAFDINNHE, uint OHALKMECEIG)
	{
		CGIJLBHPJJK = LKPKEOCIFAI.NFNAHLMEDLG.GetDataById(KPHAFDINNHE);
		string cLPIBAHMDDP = "Handmade_Wall_Black01";
		if (CGIJLBHPJJK != null)
		{
			cLPIBAHMDDP = CGIJLBHPJJK.DMLMEKCKICG;
		}
		BIOGCFFFGEJ = Singleton<JIHMNDGPNMF>.Instance.BMONKJBNEEJ(cLPIBAHMDDP);
		BIOGCFFFGEJ.transform.SetParent(HMFIOOJGPPE.GLNLIIKAMIO, worldPositionStays: false);
		MNPLNPKHPJD();
		OEKPCGJKCKH();
		BAIAOLBGAEM(HAGLNLAFGNA: false);
		OFLCCEAFPJN();
		ICJIEKJLDNF(OHALKMECEIG);
	}

	public void ICJIEKJLDNF(uint OHALKMECEIG)
	{
		if (BKALDFGNOGO == null || 0 >= BKALDFGNOGO.Count)
		{
			return;
		}
		FADCCCMEAGF dataById = LKPKEOCIFAI.KLEDGHPGDFA.GetDataById(OHALKMECEIG);
		if (dataById == null)
		{
			return;
		}
		string text = dataById.DMLMEKCKICG;
		if (text.Equals(BKALDFGNOGO.get_Item(0).material.name))
		{
			return;
		}
		NHGBIGJNEIN();
		CEIDFONHFOG = Singleton<JIHMNDGPNMF>.Instance.DFGMIHPMBGE(text);
		if (null == CEIDFONHFOG)
		{
			return;
		}
		foreach (MeshRenderer item in BKALDFGNOGO)
		{
			if (!CEIDFONHFOG.name.Equals(item.material.name))
			{
				item.material = CEIDFONHFOG;
			}
		}
		bool nMBFAHLNFFF = !dataById.ENKJJKDMDHD;
		MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB?.LCHLCMBHFBA(nMBFAHLNFFF);
		MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB?.ENLINPAPIIF(OHALKMECEIG);
	}

	public void DPFICIBAILK(uint HBEALIHDADG, uint FDFDMHAIGAM, Vector2Int AIGIHCNDCGL)
	{
		if (HBEALIHDADG <= COHGGALCHDO.Count)
		{
			COHGGALCHDO.get_Item((int)HBEALIHDADG).DPFICIBAILK(FDFDMHAIGAM, AIGIHCNDCGL);
		}
	}

	public (uint areaIndex, Vector2Int posIndex) OLLKOCBJJAE(Vector3 GPAMMKPMLML)
	{
		uint item = 255u;
		Vector2Int item2 = new Vector2Int(255, 255);
		for (int i = 0; i < COHGGALCHDO.Count; i++)
		{
			CollectionShowcaseItem collectionShowcaseItem = COHGGALCHDO.get_Item(i);
			if (collectionShowcaseItem.PFGAHOBANKC(GPAMMKPMLML))
			{
				item = (uint)i;
				item2 = collectionShowcaseItem.OLLKOCBJJAE(GPAMMKPMLML);
				break;
			}
		}
		return (areaIndex: item, posIndex: item2);
	}

	public void PLNDGPBBFBG(uint HBEALIHDADG, uint FDFDMHAIGAM, Vector2Int AIGIHCNDCGL)
	{
		if (HBEALIHDADG <= COHGGALCHDO.Count)
		{
			CollectionShowcaseItem collectionShowcaseItem = COHGGALCHDO.get_Item((int)HBEALIHDADG);
			collectionShowcaseItem.DPFICIBAILK(FDFDMHAIGAM, AIGIHCNDCGL, LDBDNHNOCFN: false);
			collectionShowcaseItem.DAICJNFOHJJ();
		}
	}

	public bool JKODDMHHPFC(uint HBEALIHDADG, uint FDFDMHAIGAM, Vector2Int AIGIHCNDCGL)
	{
		if (COHGGALCHDO == null)
		{
			return false;
		}
		if (HBEALIHDADG > COHGGALCHDO.Count)
		{
			return false;
		}
		return COHGGALCHDO.get_Item((int)HBEALIHDADG).JKODDMHHPFC(FDFDMHAIGAM, AIGIHCNDCGL);
	}

	private void OFLCCEAFPJN()
	{
		if (COHGGALCHDO == null || 0 >= COHGGALCHDO.Count)
		{
			return;
		}
		Transform transform = BIOGCFFFGEJ.transform.Find("Root");
		if (null == transform)
		{
			return;
		}
		for (int i = 0; i < transform.childCount; i++)
		{
			MeshRenderer component = transform.GetChild(i).GetComponent<MeshRenderer>();
			if (!(null == component))
			{
				BKALDFGNOGO.Add(component);
			}
		}
	}

	private void MNPLNPKHPJD()
	{
		if (COHGGALCHDO == null)
		{
			COHGGALCHDO = new List<CollectionShowcaseItem>();
		}
		COHGGALCHDO = BIOGCFFFGEJ.GetComponentsInChildren<CollectionShowcaseItem>().ToList();
	}

	public void NHGBIGJNEIN()
	{
		if (CEIDFONHFOG != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(CEIDFONHFOG);
			CEIDFONHFOG = null;
		}
	}

	public void BAIAOLBGAEM(bool HAGLNLAFGNA)
	{
		if (COHGGALCHDO == null || 0 >= COHGGALCHDO.Count)
		{
			return;
		}
		for (int i = 0; i < COHGGALCHDO.Count; i++)
		{
			CollectionShowcaseItem collectionShowcaseItem = COHGGALCHDO.get_Item(i);
			collectionShowcaseItem.MMIMGCLMMMG(HAGLNLAFGNA);
			if (HAGLNLAFGNA)
			{
				collectionShowcaseItem.BAIAOLBGAEM();
			}
		}
	}

	public void KMPNMPOOLLC(uint HBEALIHDADG)
	{
		if (HBEALIHDADG <= COHGGALCHDO.Count)
		{
			COHGGALCHDO.get_Item((int)HBEALIHDADG).DAICJNFOHJJ();
		}
	}
}
