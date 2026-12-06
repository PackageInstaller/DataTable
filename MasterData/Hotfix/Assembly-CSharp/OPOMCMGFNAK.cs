using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OPOMCMGFNAK
{
	private List<AIGIFIDLNLN> KNOIGBGHNAJ;

	private List<string> GPGKHHIKGCP = new List<string>
	{
		HOMJKCMHFCE.OEFJKLGKDEC(800903),
		HOMJKCMHFCE.OEFJKLGKDEC(800904),
		HOMJKCMHFCE.OEFJKLGKDEC(800905),
		HOMJKCMHFCE.OEFJKLGKDEC(800906)
	};

	private List<string> GAJJLAMNDPF = new List<string> { "Lobby_Inter_Event_01_Tab", "Lobby_Inter_Event_02_Tab", "Lobby_Inter_Event_03_Tab", "Lobby_Inter_Event_04_Tab" };

	private List<string> GJLIEEKPFCN = new List<string> { "#ee6a1f", "#df9e00", "#47a1c5", "#b788ff" };

	private List<AIGIFIDLNLN> NAMGMBINHDH = new List<AIGIFIDLNLN>();

	private List<string> JPGJHAGLNAH = new List<string>();

	private List<string> KNINGINGCIP = new List<string>();

	private List<string> BKBOJEFDFCB = new List<string>();

	private List<LFBNDPLHEFA> MMACABJNDCI = new List<LFBNDPLHEFA>();

	private AIGIFIDLNLN FHIKGFDJGEH;

	private AIGIFIDLNLN DILELPBMDFO;

	private Dictionary<AIGIFIDLNLN, List<uint>> JBNLHDFBLBP = new Dictionary<AIGIFIDLNLN, List<uint>>();

	private List<EANGIJJAIIE> PJHJBDMNBGO = new List<EANGIJJAIIE>();

	private List<uint> EEGMDGIMCEL = new List<uint>();

	private int AGABAINNCEO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild DOPHBDFCNDE;

	private ScrollListChild KBHGPBGFECL;

	private Text MLHMPKOHMED;

	public void MHEEICBDOEE()
	{
	}

	private void GCIOEDNPADB(int JFDBEBMJNEE)
	{
		if (DILELPBMDFO != AIGIFIDLNLN.None && DILELPBMDFO != FHIKGFDJGEH)
		{
			PCJBBBLLILO();
		}
		AGABAINNCEO = JFDBEBMJNEE;
		DILELPBMDFO = FHIKGFDJGEH;
		FHIKGFDJGEH = NAMGMBINHDH.get_Item(JFDBEBMJNEE);
		for (int i = 0; i < MMACABJNDCI.Count; i++)
		{
			MMACABJNDCI.get_Item(i).GHFBIPNAGJM(JFDBEBMJNEE != i);
		}
		if (JBNLHDFBLBP.TryGetValue(FHIKGFDJGEH, out var value))
		{
			EEGMDGIMCEL = value;
			for (int j = 0; j < PJHJBDMNBGO.Count; j++)
			{
				PJHJBDMNBGO.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
			}
			for (int k = 0; k < value.Count; k++)
			{
				if (PJHJBDMNBGO.Count <= k)
				{
					EANGIJJAIIE item = new EANGIJJAIIE(KBHGPBGFECL.GHHMGPGKEBD());
					PJHJBDMNBGO.Add(item);
				}
				PJHJBDMNBGO.get_Item(k).AGHHMENBCAK(IDJOLHPECMD: true);
				PJHJBDMNBGO.get_Item(k).PKBKGFGNFBL(k, value.get_Item(k), JKNAFFFGEOG, BKBOJEFDFCB.get_Item(AGABAINNCEO));
			}
			JLIFLHNGNEL();
		}
		else
		{
			LoggerHelper.Error("没有对应的数据，不应该出现此标签：" + FHIKGFDJGEH);
		}
	}

	private void JKNAFFFGEOG(int JFDBEBMJNEE, uint GBFCNLEHADO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPartyPlotChatDialog, new EOAGKFMNFEG
		{
			JGHOMMNALCB = JFDBEBMJNEE,
			LOECJGMBAIF = EEGMDGIMCEL
		});
	}

	public void PCJBBBLLILO()
	{
		if (FHIKGFDJGEH == AIGIFIDLNLN.None || !JBNLHDFBLBP.TryGetValue(FHIKGFDJGEH, out var value))
		{
			return;
		}
		List<uint> list = new List<uint>();
		for (int i = 0; i < value.Count; i++)
		{
			if (Singleton<ELCLECKEIGP>.Instance.HCHBJEMGAFF.IndexOf(value.get_Item(i)) < 0)
			{
				list.Add(value.get_Item(i));
			}
		}
		if (list.Count > 0)
		{
			Singleton<ELCLECKEIGP>.Instance.ELFEEFCDHJB(list);
		}
	}

	public OPOMCMGFNAK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MPCNKJNKGOL();
		DFCLAJHAKPH();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DOPHBDFCNDE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mGrpTab");
		KBHGPBGFECL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mListContent");
		MLHMPKOHMED = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Pro");
	}

	private void DFCLAJHAKPH()
	{
		for (int i = 0; i < NAMGMBINHDH.Count; i++)
		{
			if (MMACABJNDCI.Count <= i)
			{
				LFBNDPLHEFA item = new LFBNDPLHEFA(DOPHBDFCNDE.GHHMGPGKEBD());
				MMACABJNDCI.Add(item);
			}
			MMACABJNDCI.get_Item(i).PKBKGFGNFBL(JPGJHAGLNAH.get_Item(i), KNINGINGCIP.get_Item(i), BKBOJEFDFCB.get_Item(i), i, GCIOEDNPADB);
			UIRedPointWatcher.FNHOIPPPNIL(MMACABJNDCI.get_Item(i).IBJLGPDJCPN(), DIMDDAKHCEB.HMMECJOIDJG(NAMGMBINHDH.get_Item(i)));
		}
		DOPHBDFCNDE.KJKHOEOBEPE(MMACABJNDCI.Count > 1);
	}

	private void MPCNKJNKGOL()
	{
		KNOIGBGHNAJ = Singleton<ELCLECKEIGP>.Instance.CDHBBEEOGND();
		JBNLHDFBLBP = Singleton<ELCLECKEIGP>.Instance.PKLEKLBFOID();
		for (int i = 0; i < KNOIGBGHNAJ.Count; i++)
		{
			if (!JBNLHDFBLBP.TryGetValue(KNOIGBGHNAJ.get_Item(i), out var value))
			{
				value = new List<uint>();
				JBNLHDFBLBP.set_Item(KNOIGBGHNAJ.get_Item(i), value);
			}
			if (value.Count > 0)
			{
				value.Sort();
				NAMGMBINHDH.Add(KNOIGBGHNAJ.get_Item(i));
				JPGJHAGLNAH.Add(GPGKHHIKGCP.get_Item(i));
				KNINGINGCIP.Add(GAJJLAMNDPF.get_Item(i));
				BKBOJEFDFCB.Add(GJLIEEKPFCN.get_Item(i));
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void IPPHGLHMOEI(bool NLKMHFFNFHE = true)
	{
		if (NLKMHFFNFHE)
		{
			PCJBBBLLILO();
			GCIOEDNPADB(AGABAINNCEO);
		}
		else
		{
			GCIOEDNPADB(AGABAINNCEO);
		}
	}

	private void JLIFLHNGNEL()
	{
		if (!JBNLHDFBLBP.TryGetValue(FHIKGFDJGEH, out var value))
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < value.Count; i++)
		{
			AJACDABMNED dataById = LKPKEOCIFAI.EEPAJDPCLIH.GetDataById(value.get_Item(i));
			if (Singleton<ELCLECKEIGP>.Instance.NCLCOOHOLJN(dataById.EAHLKOBOILN) != IELHAICHKBE.Disable)
			{
				num++;
			}
		}
		MLHMPKOHMED.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(120086), string.Format(HOMJKCMHFCE.OEFJKLGKDEC(810015), num, value.Count));
	}
}
