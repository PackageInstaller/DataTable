using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class PKHILNAEEMJ : global::ANCBEFNHEDD<IHNCNPHENED>, EFLHNFKDIHH
{
	[CompilerGenerated]
	private sealed class IJJDDJLKAIP
	{
		public int index;

		public PKHILNAEEMJ _003C_003E4__this;

		internal void KAENGIOBOGB(object o)
		{
			float value = 1f - (float)index / (float)(_003C_003E4__this.JOJFHLLGPML - 1);
			_003C_003E4__this.AJEIKDPGGEK.OMJDIKADBPJ.verticalNormalizedPosition = Mathf.Clamp01(value);
		}

		public IJJDDJLKAIP()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private FGNLMNGJLCM LLJCPFAOEFJ;

	private Dictionary<uint, FGNLMNGJLCM> JAOMNEJNMEK = new Dictionary<uint, FGNLMNGJLCM>();

	private List<FGNLMNGJLCM> IIIJCJODDII = new List<FGNLMNGJLCM>();

	private List<FGNLMNGJLCM> LBOONNKCBAA = new List<FGNLMNGJLCM>();

	public int JOJFHLLGPML;

	public float NEOANNKEMOM = 100f;

	public bool OPMNGHECNOP = true;

	public int NJDKJFMLDAG;

	public float LAOCMMPGIKM;

	private List<uint> JJMABLFNEMB = new List<uint>();

	private ELFHGMIKNKC BKOJBKOOMGP;

	private void LJPJDPECAGI(uint NHLLDNKMFMG, uint GCJPMPHCKAN)
	{
		foreach (FGNLMNGJLCM item in IIIJCJODDII)
		{
			item.OOBMAFNFHCM();
		}
	}

	public override void FALCDMCOLAO(bool KOIOGLNOFPH)
	{
		IDEDHPLLMMC();
		foreach (FGNLMNGJLCM value in JAOMNEJNMEK.Values)
		{
			value.MHEEICBDOEE();
		}
	}

	public void IDEDHPLLMMC()
	{
		PMNDGJJMIOH pMNDGJJMIOH = DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK;
		pMNDGJJMIOH.AGKLHECLKBL.KGEIICEKNJL.OPBAEMHCKCP.MODICEEOPPK(BNEFKCJOACM);
		pMNDGJJMIOH.BLMJNLLLNMN.NDMEBCCFOFL.CIGAGECMLDK.MODICEEOPPK(IKLGPNICDOA);
		pMNDGJJMIOH.OOAMFGHCGLH.BMHOHLKEOAF.MODICEEOPPK(LJPJDPECAGI);
		FGBKLDGJDIJ.KNLCPOOGHKI.MODICEEOPPK(OMELLEOKBJO);
	}

	private void IKLGPNICDOA()
	{
		if (LLJCPFAOEFJ != null)
		{
			LLJCPFAOEFJ.FABOJDPIMLK();
		}
	}

	public override void OHFINPJHGHO(bool LAPECPONGPF)
	{
		foreach (FGNLMNGJLCM item in IIIJCJODDII)
		{
			item.HEIOIBOCHLK();
		}
	}

	public void MONNJFEDIJJ(FGNLMNGJLCM HDGACMAHHEG)
	{
		bool activeInHierarchy = AJEIKDPGGEK.OMJDIKADBPJ.gameObject.activeInHierarchy;
		bool aNCILHJGJMO = JOJFHLLGPML < 2;
		if (LLJCPFAOEFJ != null)
		{
			LLJCPFAOEFJ.MLOGMAKDOEA(BBIDFCCAKMM: false, activeInHierarchy, aNCILHJGJMO);
		}
		LLJCPFAOEFJ = HDGACMAHHEG;
		if (HDGACMAHHEG != null)
		{
			LLJCPFAOEFJ.MLOGMAKDOEA(BBIDFCCAKMM: true, activeInHierarchy, aNCILHJGJMO);
			NJDKJFMLDAG = IIIJCJODDII.IndexOf(LLJCPFAOEFJ);
		}
		else
		{
			NJDKJFMLDAG = -1;
		}
		if (NJDKJFMLDAG != -1)
		{
			FIKNLIEOOOH(NJDKJFMLDAG);
		}
	}

	public override void KHKKOIACPJF(BDFKKLCPFGI DMLAAAJAFLL)
	{
		JOJFHLLGPML = 0;
		KEPCFEKAHOD();
		PMNDGJJMIOH pMNDGJJMIOH = DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK;
		CBHPKBOBPBB cBHPKBOBPBB = pMNDGJJMIOH.AGKLHECLKBL.KGEIICEKNJL.OPNAHLDCHJL;
		if (cBHPKBOBPBB != null)
		{
			BNEFKCJOACM(cBHPKBOBPBB);
		}
		pMNDGJJMIOH.OOAMFGHCGLH.BMHOHLKEOAF.BKLNOBHICGJ(LJPJDPECAGI);
	}

	private void MDHJPFCMBAB()
	{
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.AGKLHECLKBL;
		if (nOIBENINIII == null || !nOIBENINIII.HPMHAMDGPII.JMPFMEIHELG.HMJGALHBBFB<DJAOPEJKEAC>())
		{
			return;
		}
		float num = float.MaxValue;
		int num2 = -1;
		for (int i = 0; i < IIIJCJODDII.Count; i++)
		{
			if (IIIJCJODDII.get_Item(i).BOACKBAJKII(out var CMENPPKKNAC) && num > CMENPPKKNAC)
			{
				num = CMENPPKKNAC;
				num2 = i;
			}
		}
		if (num2 != -1 && num2 != NJDKJFMLDAG)
		{
			NJDKJFMLDAG = num2;
			HKLLKCHGHJI(NJDKJFMLDAG);
		}
	}

	private void HKLLKCHGHJI(int LLHNCBMLKJM)
	{
		FGNLMNGJLCM hDGACMAHHEG = IIIJCJODDII.get_Item(LLHNCBMLKJM);
		MONNJFEDIJJ(hDGACMAHHEG);
	}

	private void GCOOPBEHOIG()
	{
		if (JOJFHLLGPML <= 0)
		{
			return;
		}
		float axis = Input.GetAxis("Mouse ScrollWheel");
		if (Mathf.Approximately(axis, 0f))
		{
			MDHJPFCMBAB();
			return;
		}
		LAOCMMPGIKM += axis * NEOANNKEMOM;
		if (Mathf.FloorToInt(Mathf.Abs(LAOCMMPGIKM)) > 0)
		{
			int cJEEBPIAIHK = ((!(axis > 0f)) ? 1 : (-1));
			LAOCMMPGIKM = 0f;
			HJOCLACODFO(cJEEBPIAIHK);
		}
	}

	private void OMELLEOKBJO(MILELMBOCLO NAPOICNDPCB)
	{
		foreach (FGNLMNGJLCM item in IIIJCJODDII)
		{
			item.DNDDCNOHPFJ();
		}
	}

	private void HJOCLACODFO(int CJEEBPIAIHK)
	{
		if (JOJFHLLGPML > 0)
		{
			int num = NJDKJFMLDAG + CJEEBPIAIHK;
			num = ((!OPMNGHECNOP) ? Mathf.Clamp(num, 0, JOJFHLLGPML - 1) : ((num % JOJFHLLGPML + JOJFHLLGPML) % JOJFHLLGPML));
			if (num != NJDKJFMLDAG)
			{
				NJDKJFMLDAG = num;
				HKLLKCHGHJI(NJDKJFMLDAG);
			}
		}
	}

	public void KEPCFEKAHOD()
	{
		PMNDGJJMIOH pMNDGJJMIOH = DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK;
		pMNDGJJMIOH.AGKLHECLKBL.KGEIICEKNJL.OPBAEMHCKCP.BKLNOBHICGJ(BNEFKCJOACM);
		pMNDGJJMIOH.BLMJNLLLNMN.NDMEBCCFOFL.CIGAGECMLDK.BKLNOBHICGJ(IKLGPNICDOA);
		FGBKLDGJDIJ.KNLCPOOGHKI.BKLNOBHICGJ(OMELLEOKBJO);
	}

	public void IFEOEGOLKAI()
	{
		GCOOPBEHOIG();
		foreach (FGNLMNGJLCM item in IIIJCJODDII)
		{
			item.LHJOGKCFBBF();
		}
		if (!LBKIEKEGODH.KAKGOBDGHCI())
		{
			Vector3 vector = DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.AGKLHECLKBL.COAJIAIFHLN.NNIKPDKALCI;
			Vector3 vector2 = new Vector3(1.8f, 1f, 0f);
			float y = DMAIBPDOCDD.GOCAFCKIFMO.BABHLDFLEFC.transform.eulerAngles.y;
			vector2 = Quaternion.Euler(0f, y, 0f) * vector2;
			Vector3 nMKNAJPAIIM = vector + vector2;
			AJEIKDPGGEK.ALFLNHEGBMC.position = DNGPEKOHODC.MNMEJDLPJMH(nMKNAJPAIIM, AJEIKDPGGEK.FDDNCLDHFOF);
		}
	}

	private void FIKNLIEOOOH(int JFDBEBMJNEE)
	{
		IJJDDJLKAIP CS_0024_003C_003E8__locals5 = new IJJDDJLKAIP();
		CS_0024_003C_003E8__locals5.index = JFDBEBMJNEE;
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		if (JOJFHLLGPML > 1)
		{
			if (BKOJBKOOMGP != null)
			{
				BKOJBKOOMGP.OFCHJEBIIKP();
			}
			BKOJBKOOMGP = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object o) =>
			{
				float value = 1f - (float)CS_0024_003C_003E8__locals5.index / (float)(CS_0024_003C_003E8__locals5._003C_003E4__this.JOJFHLLGPML - 1);
				CS_0024_003C_003E8__locals5._003C_003E4__this.AJEIKDPGGEK.OMJDIKADBPJ.verticalNormalizedPosition = Mathf.Clamp01(value);
			});
		}
	}

	public void FCMKBOMHGIL()
	{
		NJDKJFMLDAG = 0;
		LAOCMMPGIKM = 0f;
		HKLLKCHGHJI(NJDKJFMLDAG);
	}

	private void BNEFKCJOACM(CBHPKBOBPBB JBDKPHNNECM)
	{
		List<EEMLEKMCKEM> list = JBDKPHNNECM.FJCKKPPFOEF;
		AJEIKDPGGEK.BGFKIFNHJMK.KJKHOEOBEPE(list.Count > 0);
		foreach (FGNLMNGJLCM value3 in JAOMNEJNMEK.Values)
		{
			value3.IICDKMLMEOI(EFDKDLOJPBC: false);
		}
		IIIJCJODDII.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			uint key = list.get_Item(i).BOBPDHAHFFL;
			FGNLMNGJLCM value = null;
			if (JAOMNEJNMEK.TryGetValue(key, out value))
			{
				value.PFCMEJCNCJO(i);
				value.IICDKMLMEOI(EFDKDLOJPBC: true);
			}
			else
			{
				if (LBOONNKCBAA.Count > 0)
				{
					value = LBOONNKCBAA.get_Item(LBOONNKCBAA.Count - 1);
					LBOONNKCBAA.RemoveAt(LBOONNKCBAA.Count - 1);
				}
				else
				{
					value = new FGNLMNGJLCM();
					value.BIPHEMFGAFD(AJEIKDPGGEK.BCOHOPEGAKM, this);
				}
				JAOMNEJNMEK.set_Item(key, value);
				value.LLKKLGIOMMI(list.get_Item(i), i);
			}
			IIIJCJODDII.Add(value);
		}
		JOJFHLLGPML = list.Count;
		foreach (KeyValuePair<uint, FGNLMNGJLCM> item in JAOMNEJNMEK)
		{
			uint key2 = item.Key;
			FGNLMNGJLCM value2 = item.Value;
			if (!value2.LCKAJMEMNGB)
			{
				if (LBKIEKEGODH.LJAIDJCGCNF())
				{
					value2.ENGADFKMDHK(JAOMNEJNMEK.Count == 1 && AJEIKDPGGEK.OMJDIKADBPJ.gameObject.activeInHierarchy);
				}
				else
				{
					value2.ENGADFKMDHK(AJEIKDPGGEK.OMJDIKADBPJ.gameObject.activeInHierarchy);
				}
				JJMABLFNEMB.Add(key2);
				LBOONNKCBAA.Add(value2);
			}
		}
		if (LLJCPFAOEFJ == null && IIIJCJODDII.Count > 0)
		{
			MONNJFEDIJJ(IIIJCJODDII.get_Item(0));
		}
		else if (LLJCPFAOEFJ != null)
		{
			bool aNCILHJGJMO = JOJFHLLGPML < 2;
			LLJCPFAOEFJ.JLILENIOOCC(aNCILHJGJMO);
		}
		foreach (uint item2 in JJMABLFNEMB)
		{
			JAOMNEJNMEK.Remove(item2);
		}
		JJMABLFNEMB.Clear();
	}
}
