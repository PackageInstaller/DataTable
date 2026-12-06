using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using UnityEngine;

public class GHAJHNNGLCL : EJEDGMIKFKB, GBGKODMIKAO, KFINOEEEPJJ, CIIEOGNMMGP, ODNDGNACLCE
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct DLMAMOHDCEM
	{
		public Transform screenVfxRoot;

		public bool isShow;
	}

	private Dictionary<uint, JLBBAINNKED> HHAPIMKJEAH = new Dictionary<uint, JLBBAINNKED>();

	private global::CBJBMMNFNCJ<JLBBAINNKED> HOBPOBKMAOB = new global::CBJBMMNFNCJ<JLBBAINNKED>(2);

	private Dictionary<uint, GJFENBPEEDN> IDJCFDCFIFF = new Dictionary<uint, GJFENBPEEDN>();

	private global::CBJBMMNFNCJ<GJFENBPEEDN> JDHFKAJOLMG = new global::CBJBMMNFNCJ<GJFENBPEEDN>(2);

	private Dictionary<JNLEFNOFKED, int> PNHHGCJHKOE = new Dictionary<JNLEFNOFKED, int>();

	public void GGOBNOOMJHB(uint HONNDMKBIBL, uint PBOAPBOOKLK, IReadOnlyCollection<uint> LPPKANPHHCK = null)
	{
		switch ((DIMCINGJAFG)HONNDMKBIBL)
		{
		case DIMCINGJAFG.EnterWeather:
			FKBDEPABAEG(PBOAPBOOKLK, LPPKANPHHCK);
			break;
		case DIMCINGJAFG.ExitWeather:
			PMHJPABNBPM(PBOAPBOOKLK);
			break;
		case DIMCINGJAFG.WeatherEffectTrigger:
			MJOLAOMNKEE(PBOAPBOOKLK, LPPKANPHHCK);
			break;
		}
	}

	public void FDCHEKJPFDJ(IBNIPDLJNJP MJCKAFAFJCH)
	{
		if (MJCKAFAFJCH.FGCKOIFMBFB.BCGNDGLJCFK == null)
		{
			return;
		}
		foreach (uint item in MJCKAFAFJCH.FGCKOIFMBFB.BCGNDGLJCFK.JAGHCKJBJGL)
		{
			GGOBNOOMJHB(0u, item);
		}
	}

	[CompilerGenerated]
	internal static void IIEHGPCPGLK(List<EFHAFGNGNDK> JCIONKBHBHB, ref DLMAMOHDCEM P_1)
	{
		foreach (EFHAFGNGNDK item in JCIONKBHBHB)
		{
			if (item.GCKEKIHDCJN && P_1.screenVfxRoot == item.CGALHNDBCOK?.parent)
			{
				item.ABDJHMBFMBN(P_1.isShow);
			}
		}
	}

	private void PMHJPABNBPM(uint PBOAPBOOKLK)
	{
		if (HHAPIMKJEAH.TryGetValue(PBOAPBOOKLK, out var value))
		{
			HOBPOBKMAOB.GCOIBHGFMOC(value);
			HHAPIMKJEAH.Remove(PBOAPBOOKLK);
			JDHFKAJOLMG.GCOIBHGFMOC(IDJCFDCFIFF.get_Item(PBOAPBOOKLK));
			IDJCFDCFIFF.Remove(PBOAPBOOKLK);
		}
	}

	public void BNJHKPKFJIG(bool KGLHBNLBMMA, JNLEFNOFKED MOCNOCHBIGD = JNLEFNOFKED.None)
	{
		if (MOCNOCHBIGD != JNLEFNOFKED.None)
		{
			PNHHGCJHKOE.TryGetValue(MOCNOCHBIGD, out var value);
			if (KGLHBNLBMMA)
			{
				if (value > 1)
				{
					PNHHGCJHKOE.set_Item(MOCNOCHBIGD, value - 1);
				}
				else
				{
					PNHHGCJHKOE.Remove(MOCNOCHBIGD);
				}
			}
			else
			{
				PNHHGCJHKOE.set_Item(MOCNOCHBIGD, value + 1);
			}
		}
		DLMAMOHDCEM dLMAMOHDCEM = default;
		dLMAMOHDCEM.screenVfxRoot = Singleton<INILNBIPACN>.Instance.DKECNKEOGHK;
		if (null == dLMAMOHDCEM.screenVfxRoot)
		{
			return;
		}
		dLMAMOHDCEM.isShow = KGLHBNLBMMA && PNHHGCJHKOE.Count == 0;
		foreach (KeyValuePair<uint, GJFENBPEEDN> item in IDJCFDCFIFF)
		{
			IIEHGPCPGLK(item.Value.LMOIHNGOJEF, ref dLMAMOHDCEM);
			IIEHGPCPGLK(item.Value.KIKMDNBHHJL, ref dLMAMOHDCEM);
		}
	}

	private void FKBDEPABAEG(uint PBOAPBOOKLK, IReadOnlyCollection<uint> LPPKANPHHCK)
	{
		if (LKPKEOCIFAI.PKAOIBDKECJ.GetDataById(PBOAPBOOKLK) != null)
		{
			if (!HHAPIMKJEAH.TryGetValue(PBOAPBOOKLK, out var value))
			{
				HHAPIMKJEAH.Add(PBOAPBOOKLK, HOBPOBKMAOB.KIOMHMGBHLJ().PKBKGFGNFBL(PBOAPBOOKLK).NCLHENMODDH(LPPKANPHHCK));
				IDJCFDCFIFF.Add(PBOAPBOOKLK, JDHFKAJOLMG.KIOMHMGBHLJ().LJDOJCJJOHI(PBOAPBOOKLK, LPPKANPHHCK));
			}
			else
			{
				value.NCLHENMODDH(LPPKANPHHCK);
				IDJCFDCFIFF.get_Item(PBOAPBOOKLK).MAMDDJDJNGM(LPPKANPHHCK);
			}
			BNJHKPKFJIG(KGLHBNLBMMA: true);
		}
	}

	public void Init(INNEPKDCCGK LBAGFFMFJLC)
	{
	}

	public void Update()
	{
	}

	private void KGMHJINBNED()
	{
		foreach (KeyValuePair<uint, JLBBAINNKED> item in HHAPIMKJEAH)
		{
			HOBPOBKMAOB.GCOIBHGFMOC(item.Value);
		}
		HHAPIMKJEAH.Clear();
		foreach (KeyValuePair<uint, GJFENBPEEDN> item2 in IDJCFDCFIFF)
		{
			JDHFKAJOLMG.GCOIBHGFMOC(item2.Value);
		}
		IDJCFDCFIFF.Clear();
	}

	public void Release()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x77*/;
	}

	private void MJOLAOMNKEE(uint PBOAPBOOKLK, IReadOnlyCollection<uint> LPPKANPHHCK)
	{
		if (HHAPIMKJEAH.TryGetValue(PBOAPBOOKLK, out var value))
		{
			value.NCLHENMODDH(LPPKANPHHCK);
			IDJCFDCFIFF.get_Item(PBOAPBOOKLK).MAMDDJDJNGM(LPPKANPHHCK);
		}
	}

	public void AGOCBNJKFCJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x77*/;
	}
}
