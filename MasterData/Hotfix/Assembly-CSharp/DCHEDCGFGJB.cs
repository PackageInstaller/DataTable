using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cysharp.Threading.Tasks;
using UnityEngine;
using XLua.LuaUiBind;

public class DCHEDCGFGJB : global::ONKMKGKDLOA<CCHHLHPJNIN.MLCKNBOHMIN>
{
	[CompilerGenerated]
	private sealed class CKDICEMGEIE
	{
		public MIPGMOJKKFA.GJLHJGOCJNJ data;

		public DCHEDCGFGJB _003C_003E4__this;

		internal void GGGPHEALGFE(float value)
		{
			_003C_003E4__this.IAKEPNNBNHO(data.IHCHOJFOAAJ, (int)value);
		}

		public CKDICEMGEIE()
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

	[CompilerGenerated]
	private sealed class GLCAMJFNDGL
	{
		public int index;

		public int value;

		public DCHEDCGFGJB _003C_003E4__this;

		public GLCAMJFNDGL()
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

		internal void IEOJBMPDMIH(object param)
		{
			if (index == 0)
			{
				ResUtils.HPPIBFHOGOO(value);
			}
			else if (index == 1)
			{
				ResUtils.BBGNGFCPDHP(value);
			}
		}

		internal void LFBPLCNMCKG(object param)
		{
			_003C_003E4__this.DIHEDKLAFGH.get_Item(index).DBIEDJHJIDI(0);
		}
	}

	[CompilerGenerated]
	private sealed class OIDCIFLIBEB
	{
		public EDIICGIBCKP item;

		internal void LBCDGJIKOGM()
		{
			item.FABIHALAFFP();
		}

		public OIDCIFLIBEB()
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

	private List<MPGGHMKODKD> AGDDCJJEAEM = new List<MPGGHMKODKD>();

	private List<EDIICGIBCKP> DIHEDKLAFGH = new List<EDIICGIBCKP>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild DCNNMCOLDIC;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		DCNNMCOLDIC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TitleName");
	}

	private void IAKEPNNBNHO(int JFDBEBMJNEE, int IMBDBDFDNLH)
	{
		GLCAMJFNDGL CS_0024_003C_003E8__locals15 = new GLCAMJFNDGL();
		CS_0024_003C_003E8__locals15.index = JFDBEBMJNEE;
		CS_0024_003C_003E8__locals15.value = IMBDBDFDNLH;
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		if (CS_0024_003C_003E8__locals15.value == 1)
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC((CS_0024_003C_003E8__locals15.index == 0) ? 104330 : 104331), (object param) =>
			{
				if (CS_0024_003C_003E8__locals15.index == 0)
				{
					ResUtils.HPPIBFHOGOO(CS_0024_003C_003E8__locals15.value);
				}
				else if (CS_0024_003C_003E8__locals15.index == 1)
				{
					ResUtils.BBGNGFCPDHP(CS_0024_003C_003E8__locals15.value);
				}
			}, (object param) =>
			{
				CS_0024_003C_003E8__locals15._003C_003E4__this.DIHEDKLAFGH.get_Item(CS_0024_003C_003E8__locals15.index).DBIEDJHJIDI(0);
			});
		}
		else if (CS_0024_003C_003E8__locals15.index == 0)
		{
			ResUtils.HPPIBFHOGOO(CS_0024_003C_003E8__locals15.value);
		}
		else if (CS_0024_003C_003E8__locals15.index == 1)
		{
			ResUtils.BBGNGFCPDHP(CS_0024_003C_003E8__locals15.value);
		}
	}

	private MPGGHMKODKD BPPPEDFMCIK()
	{
		MPGGHMKODKD mPGGHMKODKD = new MPGGHMKODKD(DCNNMCOLDIC.JBJILGPFMHJ());
		AGDDCJJEAEM.Add(mPGGHMKODKD);
		return mPGGHMKODKD;
	}

	private void CFNLBKHENFK()
	{
		MPGGHMKODKD mPGGHMKODKD = BPPPEDFMCIK();
		mPGGHMKODKD.OGGCIBGBFGL(HOMJKCMHFCE.OEFJKLGKDEC(104309));
		mPGGHMKODKD.KPHHCGJGBJN((GameObject _) =>
		{
		});
		List<int> list = new List<int> { 104310, 104311 };
		for (int num = 0; num < 1; num++)
		{
			CKDICEMGEIE CS_0024_003C_003E8__locals11 = new CKDICEMGEIE();
			CS_0024_003C_003E8__locals11._003C_003E4__this = this;
			EDIICGIBCKP eDIICGIBCKP = MBMMMDOLPKF();
			CS_0024_003C_003E8__locals11.data = new MIPGMOJKKFA.GJLHJGOCJNJ();
			CS_0024_003C_003E8__locals11.data.IHCHOJFOAAJ = num;
			CS_0024_003C_003E8__locals11.data.PAPJDGEPNMB = 2;
			CS_0024_003C_003E8__locals11.data.LOFOELMBDBM = HOMJKCMHFCE.OEFJKLGKDEC(list.get_Item(num));
			CS_0024_003C_003E8__locals11.data.JPFCMHEDDEJ = new List<string>
			{
				HOMJKCMHFCE.OEFJKLGKDEC(80107),
				HOMJKCMHFCE.OEFJKLGKDEC(80106)
			};
			CS_0024_003C_003E8__locals11.data.FGNENDIPBHM = (float value) =>
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.IAKEPNNBNHO(CS_0024_003C_003E8__locals11.data.IHCHOJFOAAJ, (int)value);
			};
			CS_0024_003C_003E8__locals11.data.IMBDBDFDNLH = EBMNDDICENK(num);
			eDIICGIBCKP.PKBKGFGNFBL(CS_0024_003C_003E8__locals11.data, CIKOMNEDFOD as EDIICGIBCKP.JNOIBDOLKEE);
		}
	}

	private void BECGLGNGOJH()
	{
		CFNLBKHENFK();
	}

	public DCHEDCGFGJB(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null)
		: base(IIHMKDNGOAA, NMMILDIJDLE)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		BECGLGNGOJH();
	}

	private EDIICGIBCKP MBMMMDOLPKF()
	{
		OIDCIFLIBEB CS_0024_003C_003E8__locals5 = new OIDCIFLIBEB();
		CS_0024_003C_003E8__locals5.item = new EDIICGIBCKP();
		CS_0024_003C_003E8__locals5.item.BIPHEMFGAFD(FAALMOIFKAC.transform, () =>
		{
			CS_0024_003C_003E8__locals5.item.FABIHALAFFP();
		}, CFMLCFCLMDO: false);
		DIHEDKLAFGH.Add(CS_0024_003C_003E8__locals5.item);
		return CS_0024_003C_003E8__locals5.item;
	}

	protected override UniTask HAPIHHEIADM()
	{
		foreach (MPGGHMKODKD item in AGDDCJJEAEM)
		{
			item.FCHGPGONDMM(KGLHBNLBMMA: false);
		}
		foreach (EDIICGIBCKP item2 in DIHEDKLAFGH)
		{
			item2.FCHGPGONDMM(KGLHBNLBMMA: false);
		}
		return base.HAPIHHEIADM();
	}

	private int EBMNDDICENK(int JFDBEBMJNEE)
	{
		return JFDBEBMJNEE switch
		{
			0 => ResUtils.ICDAKPLEGLB(), 
			1 => ResUtils.GHMFKDKJHMB(), 
			_ => 0, 
		};
	}

	protected override UniTask ABFGFMNBKDO()
	{
		foreach (MPGGHMKODKD item in AGDDCJJEAEM)
		{
			item.FCHGPGONDMM(KGLHBNLBMMA: true);
		}
		foreach (EDIICGIBCKP item2 in DIHEDKLAFGH)
		{
			item2.FCHGPGONDMM(KGLHBNLBMMA: true);
		}
		return base.ABFGFMNBKDO();
	}
}
