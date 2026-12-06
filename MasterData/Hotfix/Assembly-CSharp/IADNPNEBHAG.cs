using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF.DarKov.AVG;
using UI.MultiPlatform;
using UnityEngine;

public sealed class IADNPNEBHAG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private sealed class NGKGFHGJAGK : IHLPEFLBBGC
	{
		[CompilerGenerated]
		private sealed class LAMDMHKDPDI
		{
			public NGKGFHGJAGK _003C_003E4__this;

			public Action action;

			internal void JNLMNHIDOMH()
			{
				if (!_003C_003E4__this.LCHJEOPGGJH.BDMIKEEGEHP && _003C_003E4__this.LCHJEOPGGJH.PDOHBMDKNGL)
				{
					action();
				}
			}

			public LAMDMHKDPDI()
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

		private readonly IADNPNEBHAG LCHJEOPGGJH;

		public void HBADCEFODGB(KeyCode JJHIEGJDPCP, Action EKKHGACDHMG)
		{
			LAMDMHKDPDI CS_0024_003C_003E8__locals5 = new LAMDMHKDPDI();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			CS_0024_003C_003E8__locals5.action = EKKHGACDHMG;
			if (JJHIEGJDPCP == KeyCode.Escape)
			{
				return;
			}
			LCHJEOPGGJH.KOLLBCBJPCF.CPABNECANMF(JJHIEGJDPCP, () =>
			{
				if (!CS_0024_003C_003E8__locals5._003C_003E4__this.LCHJEOPGGJH.BDMIKEEGEHP && CS_0024_003C_003E8__locals5._003C_003E4__this.LCHJEOPGGJH.PDOHBMDKNGL)
				{
					CS_0024_003C_003E8__locals5.action();
				}
			});
		}

		public void GNCHLMIOCBK(KeyCode JJHIEGJDPCP)
		{
			if (JJHIEGJDPCP != KeyCode.Escape)
			{
				LCHJEOPGGJH.KOLLBCBJPCF?.HBOFFMCBFLO(JJHIEGJDPCP);
			}
		}

		public NGKGFHGJAGK(IADNPNEBHAG DOOKDDOEPED)
		{
			LCHJEOPGGJH = DOOKDDOEPED;
		}
	}

	[CompilerGenerated]
	private sealed class DKIFMNLHBLO
	{
		public IADNPNEBHAG _003C_003E4__this;

		public JMONJFCHFJH task;

		public long taskId;

		internal void FJCHMHLNNGC(string path, UnityEngine.Object asset, object data)
		{
			GameObject gameObject = asset as GameObject;
			if (_003C_003E4__this.AJNOFGPKDIG || _003C_003E4__this.JCHMDFLIJAF == null || _003C_003E4__this.JCHMDFLIJAF.MBIOBHIEBGK || task.IKGLCCPIDLH() != taskId || task.MGINOGEMPHH())
			{
				if (gameObject != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				}
				return;
			}
			if (gameObject == null)
			{
				_003C_003E4__this.JCHMDFLIJAF.CDDLNIODIEJ("局外 AVG 面板资源加载失败：" + path);
				return;
			}
			try
			{
				_003C_003E4__this.KHFKMDGIENM(path, asset, data, GGFGOGAMPAF: true);
				task.HHJFKIFEALP();
			}
			catch (Exception ex)
			{
				_003C_003E4__this.JCHMDFLIJAF.CDDLNIODIEJ(ex.ToString());
			}
		}

		public DKIFMNLHBLO()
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

	private BEPLLNIMPGC JCHMDFLIJAF;

	private bool AJNOFGPKDIG;

	private bool HHOLPFCMKMG;

	[CompilerGenerated]
	private DarKovAVGDebugOverlay MGINAADAIJF__BackingField;

	internal DarKovAVGDebugOverlay JDJDMGCJHON
	{
		[CompilerGenerated]
		get
		{
			return MGINAADAIJF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MGINAADAIJF__BackingField = value;
		}
	}

	public IADNPNEBHAG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO OHEOCFNELMO, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, OHEOCFNELMO, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		AIFBHMMBMNM = false;
		CLNLFMDNKOK = false;
		NIJBHLMPMMB = false;
		JCHMDFLIJAF = BLBAOLKJKLI.CEGOMBCLFEM as BEPLLNIMPGC;
		JCHMDFLIJAF?.EGHPPCJIHKA(this);
	}

	protected override void JGJOPCJFIDH()
	{
		JDJDMGCJHON?.FOAKJIFHOEH();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (AJNOFGPKDIG || JCHMDFLIJAF == null || JCHMDFLIJAF.MBIOBHIEBGK)
		{
			NICDPNMGFDC();
		}
		else if (!HHOLPFCMKMG)
		{
			HHOLPFCMKMG = true;
			JCHMDFLIJAF.HGEDFCCBHAA(this);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		if (!AJNOFGPKDIG)
		{
			JCHMDFLIJAF?.PONADDHFEOA(this);
		}
		base.CBNHIAGIGNK();
	}

	protected override void OIEOBHAPMEJ()
	{
		if (!AJNOFGPKDIG)
		{
			JCHMDFLIJAF?.PONADDHFEOA(this);
		}
		base.OIEOBHAPMEJ();
	}

	public override void CBBBACEDFIK(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB)
	{
		DKIFMNLHBLO CS_0024_003C_003E8__locals14 = new DKIFMNLHBLO();
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		CS_0024_003C_003E8__locals14.task = CALAGKJPPDG;
		BFNMHCFDELN = APPKLJPNHMB.LoadResource;
		CS_0024_003C_003E8__locals14.taskId = CS_0024_003C_003E8__locals14.task.IKGLCCPIDLH();
		Singleton<JIHMNDGPNMF>.Instance.ICIKGCOPEJC(MJIJKFCABAJ.DLCPFMHJONN(LLODOHKONNJ.LMHIGMEGCEM), (string path, UnityEngine.Object asset, object data) =>
		{
			GameObject gameObject = asset as GameObject;
			if (CS_0024_003C_003E8__locals14._003C_003E4__this.AJNOFGPKDIG || CS_0024_003C_003E8__locals14._003C_003E4__this.JCHMDFLIJAF == null || CS_0024_003C_003E8__locals14._003C_003E4__this.JCHMDFLIJAF.MBIOBHIEBGK || CS_0024_003C_003E8__locals14.task.IKGLCCPIDLH() != CS_0024_003C_003E8__locals14.taskId || CS_0024_003C_003E8__locals14.task.MGINOGEMPHH())
			{
				if (gameObject != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				}
			}
			else
			{
				if (!(gameObject == null))
				{
					try
					{
						CS_0024_003C_003E8__locals14._003C_003E4__this.KHFKMDGIENM(path, asset, data, GGFGOGAMPAF: true);
						CS_0024_003C_003E8__locals14.task.HHJFKIFEALP();
						return;
					}
					catch (Exception ex)
					{
						CS_0024_003C_003E8__locals14._003C_003E4__this.JCHMDFLIJAF.CDDLNIODIEJ(ex.ToString());
						return;
					}
				}
				CS_0024_003C_003E8__locals14._003C_003E4__this.JCHMDFLIJAF.CDDLNIODIEJ("局外 AVG 面板资源加载失败：" + path);
			}
		}, LCHDHKPOFMB);
	}

	private void PBCNACDDGOE(DHGFHPBEKHN.CBDILAGHPPG GDOKHMHOCKH)
	{
		JNPNBDMGFKB.JEJPLLIPMBJ bGIDBEKAOGA = ((GDOKHMHOCKH == DHGFHPBEKHN.CBDILAGHPPG.Mobile) ? JNPNBDMGFKB.JEJPLLIPMBJ.Mobile : JNPNBDMGFKB.JEJPLLIPMBJ.PC);
		UIElementSwitch[] componentsInChildren = MLLNNPOCEDM.GetComponentsInChildren<UIElementSwitch>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].GGKJCGLJEKO(bGIDBEKAOGA);
		}
		UIResizeAdapter[] componentsInChildren2 = MLLNNPOCEDM.GetComponentsInChildren<UIResizeAdapter>(includeInactive: true);
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			componentsInChildren2[i].GGKJCGLJEKO(bGIDBEKAOGA);
		}
		UIEventSwitcher[] componentsInChildren3 = MLLNNPOCEDM.GetComponentsInChildren<UIEventSwitcher>(includeInactive: true);
		for (int i = 0; i < componentsInChildren3.Length; i++)
		{
			componentsInChildren3[i].GGKJCGLJEKO(bGIDBEKAOGA);
		}
		JDJDMGCJHON?.PBCNACDDGOE(GDOKHMHOCKH);
	}

	internal void NICDPNMGFDC()
	{
		if (AJNOFGPKDIG)
		{
			return;
		}
		AJNOFGPKDIG = true;
		JDJDMGCJHON?.BNMIMODLHDJ();
		foreach (KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF item in LIAFHLEDHLB.FAOKMNEEOFH.LDJHLIEIMHJ())
		{
			if (item == this)
			{
				if (!BDMIKEEGEHP)
				{
					LIAFHLEDHLB.NLDOADIGHNG(this, KOIOGLNOFPH: true);
				}
				return;
			}
		}
		if (MLLNNPOCEDM != null)
		{
			GameObject bJNGHCLFJAL = MLLNNPOCEDM;
			GCOIBHGFMOC();
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(bJNGHCLFJAL);
		}
	}

	protected override void NBHMHMBKFDF()
	{
	}

	protected override void MHEEICBDOEE()
	{
		if (!AJNOFGPKDIG)
		{
			JCHMDFLIJAF?.PONADDHFEOA(this);
		}
		JDJDMGCJHON?.FKBEHNIDJED();
		JDJDMGCJHON = null;
		JCHMDFLIJAF = null;
		base.MHEEICBDOEE();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		if (JCHMDFLIJAF != null && !JCHMDFLIJAF.MBIOBHIEBGK)
		{
			JDJDMGCJHON = DarKovAVGDebugOverlay.OFCOCHELHCL(MLLNNPOCEDM);
			JDJDMGCJHON.HGBHMNDBGPL(new NGKGFHGJAGK(this));
			PBCNACDDGOE(JCHMDFLIJAF.APCHGALNNDA);
			JDJDMGCJHON.CKMKHBDCEAI();
		}
	}

	protected override void FALCDMCOLAO()
	{
		if (!AJNOFGPKDIG)
		{
			JCHMDFLIJAF?.PONADDHFEOA(this);
		}
		JDJDMGCJHON?.BNMIMODLHDJ();
		base.FALCDMCOLAO();
	}
}
