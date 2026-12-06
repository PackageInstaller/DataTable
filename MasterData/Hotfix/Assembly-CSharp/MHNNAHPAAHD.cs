using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public abstract class MHNNAHPAAHD
{
	public AOGLOPIJFAP PJMPMBBFBDA;

	protected OCGAJBLMNAC DBJKDNBFEAF;

	protected GBKHJPLILON DACLNGKEHOF;

	private Dictionary<string, NFMHDNEAOKM> OJPCAFJBMDI = new Dictionary<string, NFMHDNEAOKM>();

	public void CJKBFKGFLNA(GBKHJPLILON HLENOEFFOKD)
	{
		DACLNGKEHOF = HLENOEFFOKD;
	}

	public abstract void EBOAIFHGNCL();

	public abstract void OALDFGABMCP();

	public void DBNCPILBMEF(string LOFOELMBDBM)
	{
		if (LOFOELMBDBM.Length > 0 && OJPCAFJBMDI.TryGetValue(LOFOELMBDBM, out var value))
		{
			if (value != null && value.OEHBJHOIKDN != null)
			{
				Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().DBFCMEMBCKD(value);
			}
			OJPCAFJBMDI.Remove(LOFOELMBDBM);
		}
	}

	public void DCHCAENKJLF()
	{
		foreach (KeyValuePair<string, NFMHDNEAOKM> item in OJPCAFJBMDI)
		{
			Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().DBFCMEMBCKD(item.Value);
		}
		OJPCAFJBMDI.Clear();
	}

	public void ALKPHMHCNPG(string LOFOELMBDBM)
	{
		if (LOFOELMBDBM.Length <= 0 || DACLNGKEHOF == null || DACLNGKEHOF.NPOBPNMFFBB == null)
		{
			return;
		}
		if (!OJPCAFJBMDI.TryGetValue(LOFOELMBDBM, out var value) || value == null || value.OEHBJHOIKDN == null)
		{
			value = Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().GNKNFDENNNK(LOFOELMBDBM);
			OJPCAFJBMDI.set_Item(LOFOELMBDBM, value);
		}
		Transform transform = value.OEHBJHOIKDN;
		transform.position = DACLNGKEHOF.NPOBPNMFFBB.position;
		transform.localScale = Vector3.one;
		List<ParticleSystem> list = new List<ParticleSystem>();
		transform.GetComponentsInChildren(list);
		for (int i = 0; i < list.Count; i++)
		{
			if (!list.get_Item(i).isPlaying)
			{
				list.get_Item(i).Play();
			}
		}
		transform.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
	}

	public abstract void Update(float PBJNMIALFIJ, float AOBPMBEANDC);

	public MHNNAHPAAHD()
	{
		DBJKDNBFEAF = Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA();
	}
}
