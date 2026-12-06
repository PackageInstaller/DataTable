using System.Collections.Generic;
using CommonFrameWork;
using UI._3DModel.CollectionRoom;
using UnityEngine;

public class NCIPOELKPIE : MCCINGKALKF
{
	private uint EMDAHDBPPBI;

	private AEALEEPCNCO BCPOHBEOCHB;

	private bool JGBLMDODEPK;

	private CollectionShowcaseItem DGNLCEMPHMP;

	private RaycastHit[] BLPLCHDGCKA = new RaycastHit[1];

	public AEALEEPCNCO AKPGJPICHEL => BCPOHBEOCHB;

	public List<CollectionShowcaseItem> COHGGALCHDO
	{
		get
		{
			if (null != MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB && null != MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager && MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.EPBBKCBJPDK != null && MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.EPBBKCBJPDK.COHGGALCHDO != null)
			{
				return MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.EPBBKCBJPDK.COHGGALCHDO;
			}
			return null;
		}
	}

	private Camera KPADMDOFCMJ
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}
	}

	public ENMMMBOJPAL EJGDFHIMJNG(Vector3 GPAMMKPMLML, uint HCGPJEEKLPB, bool DPFDHKKBHEE)
	{
		MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.m_IsDragging = false;
		if (BCPOHBEOCHB == null)
		{
			return ENMMMBOJPAL.None;
		}
		(uint, Vector2Int) tuple = MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.OLLKOCBJJAE(GPAMMKPMLML);
		Vector2Int vector2Int = MOIELMBGDED(GPAMMKPMLML, BCPOHBEOCHB);
		bool flag = true;
		ENMMMBOJPAL result = ENMMMBOJPAL.None;
		int x = vector2Int.x;
		if (tuple.Item1 != 255 && (long)x != 255 && (flag & MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.HLALIONNOKO(tuple.Item1, (uint)x, BCPOHBEOCHB.DJKPAMKMLEG)))
		{
			if (DPFDHKKBHEE)
			{
				result = ENMMMBOJPAL.AddNew;
			}
		}
		else
		{
			if (tuple.Item1 == 255 || (long)x == 255)
			{
				MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.DGOJBKOMHOK(EMDAHDBPPBI);
				EMDAHDBPPBI = 0u;
				BCPOHBEOCHB = null;
				return ENMMMBOJPAL.Remove;
			}
			if (JGBLMDODEPK)
			{
				MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.DGOJBKOMHOK(EMDAHDBPPBI);
				EMDAHDBPPBI = 0u;
				BCPOHBEOCHB = null;
			}
			else
			{
				BCPOHBEOCHB.FBDPGDOINDK();
				MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.KMPNMPOOLLC(BCPOHBEOCHB.GPDKGJNAOKO.IPEKHAONMNO);
			}
		}
		if (null == DGNLCEMPHMP)
		{
			return result;
		}
		DGNLCEMPHMP.GIFJGICHACF();
		DGNLCEMPHMP = null;
		return result;
	}

	public ENMMMBOJPAL AIJNCAPLLCJ()
	{
		MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.m_IsDragging = false;
		MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.JFFLCIKFLJP(EMDAHDBPPBI);
		return ENMMMBOJPAL.None;
	}

	public bool LPKLMNDLCLL(Vector3 GPAMMKPMLML, uint HCGPJEEKLPB, bool DPFDHKKBHEE)
	{
		if (MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.m_IsDragging)
		{
			return false;
		}
		MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.m_IsDragging = true;
		BCPOHBEOCHB = MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.PCNACFNKKLN(HCGPJEEKLPB);
		if (BCPOHBEOCHB != null)
		{
			JGBLMDODEPK = false;
			EMDAHDBPPBI = HCGPJEEKLPB;
			BCPOHBEOCHB.PLNDGPBBFBG();
		}
		else
		{
			BCPOHBEOCHB = MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.NPEBDAGGJGE(HCGPJEEKLPB);
			EMDAHDBPPBI = BCPOHBEOCHB.KGKGMBEKGAO;
			JGBLMDODEPK = true;
		}
		return true;
	}

	private void AJAHOLMPAMF(Vector3 GPAMMKPMLML, AEALEEPCNCO COAAMFNLIEF)
	{
		if (null != DGNLCEMPHMP)
		{
			DGNLCEMPHMP.GIFJGICHACF();
			DGNLCEMPHMP = null;
		}
		(uint, Vector2Int) tuple = MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.OLLKOCBJJAE(GPAMMKPMLML);
		if (tuple.Item1 != 255 && COHGGALCHDO != null && COHGGALCHDO.Count != 0)
		{
			CollectionShowcaseItem collectionShowcaseItem = COHGGALCHDO.get_Item((int)tuple.Item1);
			if (!(null == collectionShowcaseItem))
			{
				Vector2Int bKBOJCBNHBA = MOIELMBGDED(GPAMMKPMLML, COAAMFNLIEF);
				Vector2Int aJKFCPJPDHH = COAAMFNLIEF.DJKPAMKMLEG;
				collectionShowcaseItem.BOHGDDNHAAG(bKBOJCBNHBA, aJKFCPJPDHH);
				DGNLCEMPHMP = collectionShowcaseItem;
			}
		}
	}

	public void HJLOFIINCIN(Vector3 GPAMMKPMLML)
	{
		if (AKPGJPICHEL != null)
		{
			Vector3 pIPLDJMDKLJ = KDLJBOAALLO(GPAMMKPMLML);
			Vector3 vector = AKPGJPICHEL.BDGNICEOMKN();
			pIPLDJMDKLJ.y -= vector.y / 2f;
			AKPGJPICHEL.HPNLDOOJKCA(pIPLDJMDKLJ);
			AJAHOLMPAMF(GPAMMKPMLML, AKPGJPICHEL);
		}
	}

	public void ACKHELIEMDB()
	{
	}

	public Vector3 KDLJBOAALLO(Vector3 OPADFCOKLIM)
	{
		if (Physics.RaycastNonAlloc(KPADMDOFCMJ.ScreenPointToRay(OPADFCOKLIM), BLPLCHDGCKA, 100f, 1 << KBEBLHEANKM.EPIMNDFOBJG) == 0)
		{
			return Vector3.zero;
		}
		return BLPLCHDGCKA[0].point;
	}

	public Vector2Int MOIELMBGDED(Vector3 GPAMMKPMLML, AEALEEPCNCO COAAMFNLIEF)
	{
		(uint, Vector2Int) tuple = MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.OLLKOCBJJAE(GPAMMKPMLML);
		if (tuple.Item1 == 255 || COHGGALCHDO == null || COHGGALCHDO.Count == 0)
		{
			return new Vector2Int(255, 255);
		}
		Vector2Int item = tuple.Item2;
		CollectionShowcaseItem collectionShowcaseItem = COHGGALCHDO.get_Item((int)tuple.Item1);
		Vector2Int vector2Int = COAAMFNLIEF.DJKPAMKMLEG;
		Vector2Int result = item - vector2Int / 2;
		result.x = Mathf.Clamp(result.x, 0, collectionShowcaseItem.MOHAJCKEMHL.x);
		result.y = Mathf.Clamp(result.y, 0, collectionShowcaseItem.MOHAJCKEMHL.y);
		return result;
	}

	public void POJBKOAOGJB(Vector3 GPAMMKPMLML)
	{
		MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.m_IsDragging = false;
		MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.DGOJBKOMHOK(EMDAHDBPPBI);
		EMDAHDBPPBI = 0u;
		BCPOHBEOCHB = null;
		(uint, Vector2Int) tuple = MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.OLLKOCBJJAE(GPAMMKPMLML);
		if (tuple.Item1 != 255 && COHGGALCHDO != null && COHGGALCHDO.Count != 0)
		{
			CollectionShowcaseItem collectionShowcaseItem = COHGGALCHDO.get_Item((int)tuple.Item1);
			if (!(null == collectionShowcaseItem))
			{
				collectionShowcaseItem.DPFICIBAILK(0u, default, LDBDNHNOCFN: false);
				collectionShowcaseItem.DAICJNFOHJJ();
			}
		}
	}

	public ENMMMBOJPAL EOGHFFGOFGL(Vector3 GPAMMKPMLML, uint HCGPJEEKLPB, bool DPFDHKKBHEE)
	{
		MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.m_IsDragging = false;
		if (BCPOHBEOCHB == null)
		{
			return ENMMMBOJPAL.None;
		}
		(uint, Vector2Int) tuple = MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.OLLKOCBJJAE(GPAMMKPMLML);
		Vector2Int vector2Int = MOIELMBGDED(GPAMMKPMLML, BCPOHBEOCHB);
		bool flag = true;
		ENMMMBOJPAL result = ENMMMBOJPAL.None;
		int x = vector2Int.x;
		if (tuple.Item1 != 255 && (long)x != 255 && (flag & MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.HLALIONNOKO(tuple.Item1, (uint)x, BCPOHBEOCHB.DJKPAMKMLEG)))
		{
			BCPOHBEOCHB.PLNDGPBBFBG();
			BCPOHBEOCHB.PFCMEJCNCJO(tuple.Item1, (uint)vector2Int.x);
			BCPOHBEOCHB.FBDPGDOINDK();
			if (DPFDHKKBHEE)
			{
				result = ENMMMBOJPAL.AddNew;
			}
			BCPOHBEOCHB.BALPIEBDPNB();
			Singleton<JAFOLEPKFME>.Instance.GLFGOPOJCNA(BCPOHBEOCHB.KGKGMBEKGAO, 0u, HCGPJEEKLPB);
		}
		else
		{
			if (tuple.Item1 == 255 || (long)x == 255)
			{
				MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.DGOJBKOMHOK(EMDAHDBPPBI);
				EMDAHDBPPBI = 0u;
				BCPOHBEOCHB = null;
				return ENMMMBOJPAL.Remove;
			}
			if (JGBLMDODEPK)
			{
				MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.DGOJBKOMHOK(EMDAHDBPPBI);
				EMDAHDBPPBI = 0u;
				BCPOHBEOCHB = null;
			}
			else
			{
				BCPOHBEOCHB.FBDPGDOINDK();
				MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.KMPNMPOOLLC(BCPOHBEOCHB.GPDKGJNAOKO.IPEKHAONMNO);
			}
		}
		if (null == DGNLCEMPHMP)
		{
			return result;
		}
		DGNLCEMPHMP.GIFJGICHACF();
		DGNLCEMPHMP = null;
		return result;
	}
}
