using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;

public class AFNDNLGEJBF : PFHGLKPKIMA
{
	[CompilerGenerated]
	private uint FHNMMHAENIB__BackingField;

	private DJDKBMMCPEL HFIGBAGFAHG;

	private List<AADILEOKBAK> EMNBDCPPHMA = new List<AADILEOKBAK>();

	public uint IKLMPILBICA
	{
		[CompilerGenerated]
		get
		{
			return FHNMMHAENIB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FHNMMHAENIB__BackingField = value;
		}
	}

	public AFNDNLGEJBF(uint LCOENBNFJBE, uint JPLMBIDLJPA, GameObject PJIBLJBPEAO)
		: base(LCOENBNFJBE, PJIBLJBPEAO)
	{
		IKLMPILBICA = JPLMBIDLJPA;
		HFIGBAGFAHG = new DJDKBMMCPEL();
		HFIGBAGFAHG.PKBKGFGNFBL(this);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.CHICLJNEOAB(HFIGBAGFAHG);
		NLANFLIILIK = new DLEOGHBDLKE();
		NLANFLIILIK.LPGHBBNLIFA(AMGEEMKONGM, OMLLHNECHED, JPLMBIDLJPA, 514u);
		ALOHBCMAJFB dataById = LKPKEOCIFAI.ENIGMJBICON.GetDataById(JPLMBIDLJPA);
		if (dataById.FFLFBIJDGMO.Count > 0)
		{
			for (int i = 0; i < dataById.FFLFBIJDGMO.Count; i++)
			{
				Vector3 oPADFCOKLIM = new Vector3((float)dataById.EHGGIOANMIF[i * 3], (float)dataById.EHGGIOANMIF[i * 3 + 1], (float)dataById.EHGGIOANMIF[i * 3 + 2]);
				Vector3 nHOLIFGCJGI = new Vector3((float)dataById.JLDCJIGHLJG[i * 3], (float)dataById.JLDCJIGHLJG[i * 3 + 1], (float)dataById.JLDCJIGHLJG[i * 3 + 2]);
				AADILEOKBAK item = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.OODNFEJIGCK(OMLLHNECHED + dataById.FFLFBIJDGMO[i], dataById.FFLFBIJDGMO[i], ALNHMLCPNBP: true, EDCPJBHLNDG: false, oPADFCOKLIM, nHOLIFGCJGI);
				EMNBDCPPHMA.Add(item);
			}
		}
	}

	protected override void JHOBEDKPBIO()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(HFIGBAGFAHG);
		HFIGBAGFAHG = null;
		for (int i = 0; i < EMNBDCPPHMA.Count; i++)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.AMMFEFKLEGD(EMNBDCPPHMA.get_Item(i));
		}
	}

	public override void AIEDLIEOKEG(bool IDJOLHPECMD)
	{
		if (FPNLKKMEJCO != IDJOLHPECMD)
		{
			base.AIEDLIEOKEG(IDJOLHPECMD);
			for (int i = 0; i < EMNBDCPPHMA.Count; i++)
			{
				EMNBDCPPHMA.get_Item(i)?.AIEDLIEOKEG(IDJOLHPECMD);
			}
		}
	}
}
