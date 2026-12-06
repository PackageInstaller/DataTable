using System.Collections.Generic;
using System.Runtime.CompilerServices;

public abstract class HOIHFEAEIED : JGEFLPEOMLG
{
	public List<NNPGLAJLNAD> BEACCMAEOLE = new List<NNPGLAJLNAD>();

	protected NOIBENINIII AGFOOEIJDHF;

	protected IKGIAKKDHIC JMPFMEIHELG;

	private readonly List<KeyValuePair<string, IKGIAKKDHIC.KNBIBGNPILO>> GCICKOHFKBL = new List<KeyValuePair<string, IKGIAKKDHIC.KNBIBGNPILO>>();

	private readonly Dictionary<string, List<NNPGLAJLNAD>> DCHEJJNFNFM = new Dictionary<string, List<NNPGLAJLNAD>>();

	private readonly HashSet<NNPGLAJLNAD> KNPCMMAMABI = new HashSet<NNPGLAJLNAD>();

	private readonly List<NNPGLAJLNAD> HLDONFAEKNO = new List<NNPGLAJLNAD>();

	public void MCDGJKBJGGO()
	{
		if (!AGFOOEIJDHF.DIMLPEDMIBI.HKIAHPPIIPP)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (NNPGLAJLNAD item in BEACCMAEOLE)
		{
			if (item.DEKFDKHELHK)
			{
				if ((item.OHECJJNOFJH & CGNOBJICPKD.Upper) != 0)
				{
					num++;
				}
				if ((item.OHECJJNOFJH & CGNOBJICPKD.Arm) != 0)
				{
					num2++;
				}
			}
		}
		AGFOOEIJDHF.DIMLPEDMIBI.NNGDJJABHDA.IMKDADMAAFJ(1, (num > 0) ? 1f : 0f, 0.2f);
		AGFOOEIJDHF.DIMLPEDMIBI.NNGDJJABHDA.IMKDADMAAFJ(2, (num2 > 0) ? 1f : 0f, 0.2f);
	}

	[CompilerGenerated]
	private void IIKKHKCJFBE(string BEHMKEPMCJI)
	{
		foreach (NNPGLAJLNAD item in DCHEJJNFNFM.get_Item(BEHMKEPMCJI))
		{
			KNPCMMAMABI.Add(item);
		}
	}

	public void NPDMGKJOMDO(NOIBENINIII AGFOOEIJDHF, IKGIAKKDHIC JMPFMEIHELG)
	{
		this.AGFOOEIJDHF = AGFOOEIJDHF;
		this.JMPFMEIHELG = JMPFMEIHELG;
		CKLJBDKCIOG();
		foreach (NNPGLAJLNAD item in BEACCMAEOLE)
		{
			if (item is OMMJFDDFHCO oMMJFDDFHCO)
			{
				string[] array = oMMJFDDFHCO.FBFMMNDCNNC();
				if (array != null)
				{
					string[] array2 = array;
					foreach (string text in array2)
					{
						if (!DCHEJJNFNFM.TryGetValue(text, out var value))
						{
							value = new List<NNPGLAJLNAD>();
							DCHEJJNFNFM.set_Item(text, value);
						}
						value.Add(item);
						IKGIAKKDHIC.KNBIBGNPILO kNBIBGNPILO = (string BEHMKEPMCJI) =>
						{
							foreach (NNPGLAJLNAD item2 in DCHEJJNFNFM.get_Item(BEHMKEPMCJI))
							{
								KNPCMMAMABI.Add(item2);
							}
						};
						JMPFMEIHELG.BKLNOBHICGJ(text, kNBIBGNPILO);
						GCICKOHFKBL.Add(new KeyValuePair<string, IKGIAKKDHIC.KNBIBGNPILO>(text, kNBIBGNPILO));
					}
				}
			}
			item.NPDMGKJOMDO(AGFOOEIJDHF, null, null);
		}
	}

	public void EEDHLDFBAIG(NNPGLAJLNAD EKKHGACDHMG)
	{
		KNPCMMAMABI.Add(EKKHGACDHMG);
	}

	protected abstract void CKLJBDKCIOG();

	public void LMGCDCNJKDJ(string BJJOMCGHLOM)
	{
		foreach (NNPGLAJLNAD item in BEACCMAEOLE)
		{
			if (item is LNCHMBEDHHA lNCHMBEDHHA && lNCHMBEDHHA.FLBFKNJAJHJ == BJJOMCGHLOM)
			{
				item.Start();
			}
		}
	}

	public T IDLBIJPGCDD<T>() where T : NNPGLAJLNAD
	{
		for (int i = 0; i < BEACCMAEOLE.Count; i++)
		{
			if (BEACCMAEOLE.get_Item(i) is T result)
			{
				return result;
			}
		}
		return null;
	}

	private void MLLJGOONJAF()
	{
		HLDONFAEKNO.Clear();
		foreach (NNPGLAJLNAD item in KNPCMMAMABI)
		{
			HLDONFAEKNO.Add(item);
		}
		KNPCMMAMABI.Clear();
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < HLDONFAEKNO.Count; i++)
		{
			NNPGLAJLNAD nNPGLAJLNAD = HLDONFAEKNO.get_Item(i);
			if (!(nNPGLAJLNAD is OMMJFDDFHCO oMMJFDDFHCO))
			{
				continue;
			}
			bool flag3 = nNPGLAJLNAD.DEKFDKHELHK;
			if (oMMJFDDFHCO.JJCOBDLMEKD())
			{
				nNPGLAJLNAD.Start();
			}
			else
			{
				nNPGLAJLNAD.OFCHJEBIIKP();
			}
			if (nNPGLAJLNAD.DEKFDKHELHK != flag3)
			{
				flag = true;
				if (nNPGLAJLNAD.DEKFDKHELHK)
				{
					flag2 = true;
				}
			}
			nNPGLAJLNAD.KGMMCOPECNL();
		}
		HLDONFAEKNO.Clear();
		if (flag2)
		{
			HAOGPMCIPIE();
		}
		if (flag)
		{
			MCDGJKBJGGO();
		}
	}

	public void Update(float PHLIBECGKMO)
	{
		if (KNPCMMAMABI.Count > 0)
		{
			MLLJGOONJAF();
		}
		foreach (NNPGLAJLNAD item in BEACCMAEOLE)
		{
			if (item.DEKFDKHELHK)
			{
				item.Update(PHLIBECGKMO);
			}
		}
	}

	public void BGEOHDGJPOC()
	{
		foreach (KeyValuePair<string, IKGIAKKDHIC.KNBIBGNPILO> item in GCICKOHFKBL)
		{
			JMPFMEIHELG.MODICEEOPPK(item.Key, item.Value);
		}
		GCICKOHFKBL.Clear();
		foreach (NNPGLAJLNAD item2 in BEACCMAEOLE)
		{
			item2.BGEOHDGJPOC();
		}
	}

	public void MJKIKNPGPOG(string BJJOMCGHLOM)
	{
		foreach (NNPGLAJLNAD item in BEACCMAEOLE)
		{
			if (item is LNCHMBEDHHA lNCHMBEDHHA && lNCHMBEDHHA.FLBFKNJAJHJ == BJJOMCGHLOM)
			{
				item.OFCHJEBIIKP();
			}
		}
	}

	public void KBIEPEIGKDF()
	{
		foreach (NNPGLAJLNAD item in BEACCMAEOLE)
		{
			if (item.DEKFDKHELHK)
			{
				item.KBIEPEIGKDF();
			}
		}
	}

	private void HAOGPMCIPIE()
	{
		for (int i = 0; i < BEACCMAEOLE.Count; i++)
		{
			NNPGLAJLNAD nNPGLAJLNAD = BEACCMAEOLE.get_Item(i);
			if (nNPGLAJLNAD.DEKFDKHELHK && nNPGLAJLNAD is OMMJFDDFHCO oMMJFDDFHCO && !oMMJFDDFHCO.JJCOBDLMEKD())
			{
				nNPGLAJLNAD.OFCHJEBIIKP();
			}
		}
	}
}
