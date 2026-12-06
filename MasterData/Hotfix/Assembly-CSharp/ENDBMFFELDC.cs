using System;
using System.Collections.Generic;
using System.Text;
using LogEngine;
using Sirenix.Utilities;
using UnityEngine;

public class ENDBMFFELDC
{
	private List<WeaponMeshRes> MKLCPMKKBPO = new List<WeaponMeshRes>();

	private Queue<WeaponMeshRes> HMMFIEEJIJG = new Queue<WeaponMeshRes>();

	private HashSet<MeshResBase> GFMLMEOCLAJ = new HashSet<MeshResBase>();

	private WeaponAssembler PALODHKKFPN;

	private GameObject EAODGKBNKKP;

	private bool KPDCMGDEGKB;

	private const string PFFLBMOGGAF = "lod1";

	private const string LIADKNBABEA = "lod0";

	private const string BDAKJFHPOHG = "lodm0";

	private HashSet<string> LEEBEBFKBCG = new HashSet<string>();

	private static StringBuilder KGLMPLILFFD = new StringBuilder();

	private Queue<Action<bool>> KBKGGNGMPJD = new Queue<Action<bool>>();

	private Queue<Action<bool>> MBHBFLBMKPB = new Queue<Action<bool>>();

	private void FKNBGJEFODL(object EFBNCCHMFCE)
	{
		if (!PALODHKKFPN.gameObject.DKGODJFHGNL().Contains("WeaponTransformRoot"))
		{
			LoggerHelper.Error(EFBNCCHMFCE);
		}
	}

	public void GCOIBHGFMOC()
	{
		JIACLGOPPIA();
	}

	public void NMHIABIAJEP()
	{
		if (MKLCPMKKBPO == null)
		{
			MKLCPMKKBPO = new List<WeaponMeshRes>();
		}
		MKLCPMKKBPO.Clear();
		EAODGKBNKKP.GetComponentsInChildren(includeInactive: true, MKLCPMKKBPO);
	}

	public void JNKAKEEANMB(string HMCMKMDDLDL, Action<bool> FGCIBKGCBJL, Dictionary<Renderer, List<Transform>> KEIMLCAEGFL, Dictionary<Renderer, bool> IDBPFJPDDBN, Dictionary<string, string> KBLNMEAAJHC)
	{
		if (FGCIBKGCBJL != null)
		{
			KBKGGNGMPJD.Enqueue(FGCIBKGCBJL);
		}
		NMHIABIAJEP();
		LEEBEBFKBCG.Clear();
		LEEBEBFKBCG.Add(HMCMKMDDLDL);
		GFMLMEOCLAJ.Clear();
		GFMLMEOCLAJ.AddRange(MKLCPMKKBPO);
		if (!INMPBBOHPKE())
		{
			KKKBLNHIONK(DAEMJHOIEDL: true);
			return;
		}
		foreach (WeaponMeshRes item in MKLCPMKKBPO)
		{
			HMMFIEEJIJG.Enqueue(item);
		}
		try
		{
			while (HMMFIEEJIJG.Count > 0)
			{
				HMMFIEEJIJG.Dequeue().JMNBIJHEIBM(LEEBEBFKBCG, FIFHBEIAECI, KEIMLCAEGFL, IDBPFJPDDBN, KBLNMEAAJHC);
			}
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
		}
		finally
		{
			HMMFIEEJIJG.Clear();
		}
	}

	public void ELBHGENJMPK(Action<bool> FGCIBKGCBJL, Dictionary<Renderer, List<Transform>> KEIMLCAEGFL, Dictionary<Renderer, bool> IDBPFJPDDBN, bool NCPFPJADEIP = false, Dictionary<string, string> KBLNMEAAJHC = null)
	{
		if (FGCIBKGCBJL != null)
		{
			MBHBFLBMKPB.Enqueue(FGCIBKGCBJL);
		}
		LEEBEBFKBCG.Clear();
		LEEBEBFKBCG.Add("lod1");
		if (!GGGGICBGILK())
		{
			if (NCPFPJADEIP)
			{
				LEEBEBFKBCG.Add("lodm0");
			}
			LEEBEBFKBCG.Add("lod0");
		}
		GFMLMEOCLAJ.Clear();
		GFMLMEOCLAJ.AddRange(MKLCPMKKBPO);
		if (!INMPBBOHPKE())
		{
			OIOLGPLNCIJ(DAEMJHOIEDL: true);
			return;
		}
		foreach (WeaponMeshRes item in MKLCPMKKBPO)
		{
			HMMFIEEJIJG.Enqueue(item);
		}
		try
		{
			while (HMMFIEEJIJG.Count > 0)
			{
				HMMFIEEJIJG.Dequeue().JMNBIJHEIBM(LEEBEBFKBCG, NEDNCHFDIFF, KEIMLCAEGFL, IDBPFJPDDBN, null);
			}
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
		}
		finally
		{
			HMMFIEEJIJG.Clear();
		}
	}

	public void JIACLGOPPIA()
	{
		foreach (WeaponMeshRes item in MKLCPMKKBPO)
		{
			item.JIACLGOPPIA();
		}
	}

	private bool INMPBBOHPKE()
	{
		if (GFMLMEOCLAJ != null)
		{
			return GFMLMEOCLAJ.Count > 0;
		}
		return false;
	}

	public string LEIFGPCMEGC()
	{
		if (null == PALODHKKFPN)
		{
			return "NULL";
		}
		return $" uind = {GetHashCode()} tag = {PALODHKKFPN.gameObject.DKGODJFHGNL()}";
	}

	public ENDBMFFELDC(WeaponAssembler PALODHKKFPN)
	{
		this.PALODHKKFPN = PALODHKKFPN;
		EAODGKBNKKP = PALODHKKFPN.gameObject;
	}

	private void FIFHBEIAECI(bool DAEMJHOIEDL, MeshResBase DHFDLIIJLKP)
	{
		if (!DAEMJHOIEDL && (bool)DHFDLIIJLKP)
		{
			DHFDLIIJLKP.gameObject.DKGODJFHGNL();
		}
		GFMLMEOCLAJ.Remove(DHFDLIIJLKP);
		if (GFMLMEOCLAJ.Count <= 0)
		{
			KKKBLNHIONK(DAEMJHOIEDL: true);
		}
	}

	private void NEDNCHFDIFF(bool DAEMJHOIEDL, MeshResBase DHFDLIIJLKP)
	{
		GFMLMEOCLAJ.Remove(DHFDLIIJLKP);
		if (GFMLMEOCLAJ.Count <= 0)
		{
			OIOLGPLNCIJ(PGDEFOJIIOE());
		}
	}

	private void KKKBLNHIONK(bool DAEMJHOIEDL)
	{
		while (KBKGGNGMPJD.Count > 0)
		{
			Action<bool> EKKHGACDHMG = KBKGGNGMPJD.Dequeue();
			KPDCMGDEGKB = KBKGGNGMPJD.Count > 0;
			try
			{
				MFOJJCADFLK.HEBCLOINAKO(ref EKKHGACDHMG, DAEMJHOIEDL);
			}
			catch (Exception message)
			{
				LoggerHelper.Error(message);
			}
		}
	}

	public bool ONLPMPFPNBC()
	{
		return GFMLMEOCLAJ.Count <= 0;
	}

	public bool BIHEJGCNEJG(string FBHHBIHLFPK)
	{
		foreach (WeaponMeshRes item in MKLCPMKKBPO)
		{
			if (!item.BIHEJGCNEJG(FBHHBIHLFPK))
			{
				return false;
			}
		}
		return true;
	}

	private bool PGDEFOJIIOE()
	{
		foreach (WeaponMeshRes item in MKLCPMKKBPO)
		{
			if (!item.HMCJALODAKD())
			{
				return false;
			}
		}
		return true;
	}

	private void OIOLGPLNCIJ(bool DAEMJHOIEDL)
	{
		while (MBHBFLBMKPB.Count > 0)
		{
			Action<bool> EKKHGACDHMG = MBHBFLBMKPB.Dequeue();
			KPDCMGDEGKB = MBHBFLBMKPB.Count > 0;
			try
			{
				MFOJJCADFLK.HEBCLOINAKO(ref EKKHGACDHMG, DAEMJHOIEDL);
			}
			catch (Exception message)
			{
				LoggerHelper.Error(message);
			}
		}
	}

	private bool GGGGICBGILK()
	{
		if (IFONOONFFFM.NINHLFCPPEE && IFONOONFFFM.DHJHGPKPPKI())
		{
			return IFONOONFFFM.CEDDLMPJLJD();
		}
		return false;
	}

	public override string ToString()
	{
		KGLMPLILFFD.Clear();
		foreach (WeaponMeshRes item in MKLCPMKKBPO)
		{
			KGLMPLILFFD.Append("\n");
			KGLMPLILFFD.Append(item);
			KGLMPLILFFD.Append("|");
			KGLMPLILFFD.Append(item.HMCJALODAKD());
		}
		return $"HasComplete {ONLPMPFPNBC()} | Count = {GFMLMEOCLAJ.Count} {KGLMPLILFFD.ToString()}";
	}
}
