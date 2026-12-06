using System;
using System.Runtime.CompilerServices;

public class GNJOLCEGFNA
{
	[CompilerGenerated]
	private sealed class LKGFKOJGLDG
	{
		public bool notified;

		public Action<int> callback;

		internal void DFJFHIBIEPD(int code)
		{
			if (!notified)
			{
				notified = true;
				callback(code);
			}
		}

		public LKGFKOJGLDG()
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
	private sealed class FCOKDOBPEOC
	{
		public ACLMLGJMJCA caller;

		public PHAMBNPEHFF request;

		public BNCINLNIBAP rideElevator;

		public bool completed;

		public JMHJIGNADOP.FGKDCDDGFPB.NJPKMOCFDOH.FIPMAFFFCIK.BOCEMHBPBHO interactType;

		public uint interactionId;

		public int curState;

		public GNJOLCEGFNA _003C_003E4__this;

		public NOIBENINIII interaction;

		public NOIBENINIII holder;

		public Action<int> onCompleted;

		internal void AENCKMGHHPB()
		{
			rideElevator?.HBCAOGCGLJB(request);
		}

		public FCOKDOBPEOC()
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

		internal void GNGIGMANMKP()
		{
			caller.GLBHFEMNHNO(request);
		}

		internal void GGHGDOHJKAO(int no)
		{
			if (completed)
			{
				return;
			}
			completed = true;
			try
			{
				if (no != -1000001 && (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.InteractProbe) || IAFIIOHONGP.MKAAGLIIIPI("InteractProbe.OpRejected:" + no + ":" + interactType)))
				{
					ICGIBJMKKJL.JDBICMFCDPD($"[InteractProbe] interact op rejected code={no}" + $" id={interactionId} state={curState}->{_003C_003E4__this.PKHOMOMJEAN} type={interactType}");
				}
				if (no == -1000001 && !interaction.ILBCCJGNAGL && interaction.EJNJEKKMDMC == interactionId && !holder.ILBCCJGNAGL && ((!_003C_003E4__this.GBKJODGGMJF && !_003C_003E4__this.DOBJMCPNJPH) || request == null || request.DOGHIDEMFJP))
				{
					bool pCDINILOOJJ = request == null || (request.DOGHIDEMFJP && (DMAIBPDOCDD.LCCKJLDEKND?.HPCDKOOPMHD ?? false));
					foreach (GFPKAOMCCAD item in _003C_003E4__this.DEDCBHFBOGK)
					{
						if (item is HLICEOPIAPJ && (_003C_003E4__this.EHFFJMMCIIO || _003C_003E4__this.DOBJMCPNJPH || interaction == null || interaction.EFNIKCHMADF == null || interaction.EFNIKCHMADF.CAALNAJGKJO != (uint)curState))
						{
							continue;
						}
						if (item is KFDEMAPKGNA kFDEMAPKGNA)
						{
							if (request == null || request.DOGHIDEMFJP)
							{
								rideElevator?.HBCAOGCGLJB(request);
								kFDEMAPKGNA.CGOLMBEAJIA(interaction, holder);
							}
						}
						else
						{
							item.CGOLMBEAJIA(interaction, pCDINILOOJJ);
						}
					}
				}
				GPBBPPJKCEH.FEJHPKGOKOK(interaction, holder);
			}
			finally
			{
				try
				{
					caller?.GLBHFEMNHNO(request);
					rideElevator?.HBCAOGCGLJB(request);
					request?.Dispose();
				}
				finally
				{
					onCompleted?.Invoke(no);
				}
			}
		}
	}

	private global::PPJPCMMKKCL<GFPKAOMCCAD> DEDCBHFBOGK = new global::PPJPCMMKKCL<GFPKAOMCCAD>();

	private int PKHOMOMJEAN;

	private bool EHFFJMMCIIO;

	private bool GBKJODGGMJF;

	private bool DOBJMCPNJPH;

	public int BIOGIMPNNFH => PKHOMOMJEAN;

	public void HLJJBFMFKNL(NOIBENINIII NOIDFEFDALM, NOIBENINIII OLIOHPIGCIM)
	{
		foreach (GFPKAOMCCAD item in DEDCBHFBOGK)
		{
			item.HLJJBFMFKNL(NOIDFEFDALM, OLIOHPIGCIM);
		}
	}

	public void LDLOOKIHCMO(GFPKAOMCCAD PLDNADKNAIA)
	{
		if (PLDNADKNAIA is HLICEOPIAPJ hLICEOPIAPJ)
		{
			PKHOMOMJEAN = (int)hLICEOPIAPJ.PPDCFMMNJGJ;
		}
		EHFFJMMCIIO |= PLDNADKNAIA is KFDEMAPKGNA;
		GBKJODGGMJF |= PLDNADKNAIA is PFFJFHBBDBB;
		DOBJMCPNJPH |= PLDNADKNAIA is PMLKECPFAPM;
		DEDCBHFBOGK.Add(PLDNADKNAIA);
	}

	public void FIGBNJFFPAI(NOIBENINIII NOIDFEFDALM, NOIBENINIII OLIOHPIGCIM)
	{
		foreach (GFPKAOMCCAD item in DEDCBHFBOGK)
		{
			item.FIGBNJFFPAI(NOIDFEFDALM, OLIOHPIGCIM);
		}
	}

	public void PAPBEMBLBMO(Action<GFPKAOMCCAD> BJPPPMMJPIN)
	{
		if (DEDCBHFBOGK == null)
		{
			return;
		}
		foreach (GFPKAOMCCAD item in DEDCBHFBOGK)
		{
			BJPPPMMJPIN?.Invoke(item);
		}
	}

	public void GCOIBHGFMOC()
	{
		if (DEDCBHFBOGK == null)
		{
			return;
		}
		foreach (GFPKAOMCCAD item in DEDCBHFBOGK)
		{
			item?.GCOIBHGFMOC();
		}
	}

	public void OGKBCFGKEBO(NOIBENINIII NOIDFEFDALM, NOIBENINIII OLIOHPIGCIM, JMHJIGNADOP.FGKDCDDGFPB.NJPKMOCFDOH.FIPMAFFFCIK.BOCEMHBPBHO JJKLPBJIONI, Action<int> HNLPNIFPNNG = null)
	{
		if (HNLPNIFPNNG != null)
		{
			LKGFKOJGLDG lKGFKOJGLDG = new LKGFKOJGLDG();
			lKGFKOJGLDG.callback = HNLPNIFPNNG;
			lKGFKOJGLDG.notified = false;
			HNLPNIFPNNG = (int code) =>
			{
				if (!lKGFKOJGLDG.notified)
				{
					lKGFKOJGLDG.notified = true;
					lKGFKOJGLDG.callback(code);
				}
			};
		}
		try
		{
			IJGAIMNJPJA(NOIDFEFDALM, OLIOHPIGCIM, JJKLPBJIONI, HNLPNIFPNNG);
		}
		catch
		{
			HNLPNIFPNNG?.Invoke(-1);
			throw;
		}
	}

	private void IJGAIMNJPJA(NOIBENINIII NOIDFEFDALM, NOIBENINIII OLIOHPIGCIM, JMHJIGNADOP.FGKDCDDGFPB.NJPKMOCFDOH.FIPMAFFFCIK.BOCEMHBPBHO JJKLPBJIONI, Action<int> HNLPNIFPNNG)
	{
		FCOKDOBPEOC CS_0024_003C_003E8__locals121 = new FCOKDOBPEOC();
		CS_0024_003C_003E8__locals121.interactType = JJKLPBJIONI;
		CS_0024_003C_003E8__locals121._003C_003E4__this = this;
		CS_0024_003C_003E8__locals121.interaction = NOIDFEFDALM;
		CS_0024_003C_003E8__locals121.holder = OLIOHPIGCIM;
		CS_0024_003C_003E8__locals121.onCompleted = HNLPNIFPNNG;
		if (CS_0024_003C_003E8__locals121.interaction == null || CS_0024_003C_003E8__locals121.holder == null)
		{
			CS_0024_003C_003E8__locals121.onCompleted?.Invoke(-1);
			return;
		}
		CS_0024_003C_003E8__locals121.rideElevator = CS_0024_003C_003E8__locals121.interaction.KOLPLDHJBPC?.CAMECGMDAIH as BNCINLNIBAP;
		CS_0024_003C_003E8__locals121.caller = CS_0024_003C_003E8__locals121.interaction.KOLPLDHJBPC?.CAMECGMDAIH as ACLMLGJMJCA;
		if (DOBJMCPNJPH && (CS_0024_003C_003E8__locals121.caller == null || CS_0024_003C_003E8__locals121.interaction.EJNJEKKMDMC == 0 || !CS_0024_003C_003E8__locals121.holder.BINOPALHLCI || !PHAMBNPEHFF.DDJOICBAOMO(CS_0024_003C_003E8__locals121.holder) || EHFFJMMCIIO || GBKJODGGMJF || PKHOMOMJEAN != 0))
		{
			CS_0024_003C_003E8__locals121.onCompleted?.Invoke(-1);
			return;
		}
		if (CS_0024_003C_003E8__locals121.rideElevator != null && CS_0024_003C_003E8__locals121.rideElevator.CEMLJLLHLIP)
		{
			CS_0024_003C_003E8__locals121.onCompleted?.Invoke(-1);
			return;
		}
		CS_0024_003C_003E8__locals121.interaction?.KOLPLDHJBPC?.OIJPFLIMHOM(CS_0024_003C_003E8__locals121.holder, CS_0024_003C_003E8__locals121.interactType);
		CS_0024_003C_003E8__locals121.interactionId = CS_0024_003C_003E8__locals121.interaction.EJNJEKKMDMC;
		if (CS_0024_003C_003E8__locals121.interactionId == 0)
		{
			foreach (GFPKAOMCCAD item in DEDCBHFBOGK)
			{
				if (!EHFFJMMCIIO || !(item is HLICEOPIAPJ))
				{
					if (item is KFDEMAPKGNA kFDEMAPKGNA)
					{
						kFDEMAPKGNA.CGOLMBEAJIA(CS_0024_003C_003E8__locals121.interaction, CS_0024_003C_003E8__locals121.holder);
					}
					else
					{
						item.CGOLMBEAJIA(CS_0024_003C_003E8__locals121.interaction);
					}
				}
			}
			GPBBPPJKCEH.FEJHPKGOKOK(CS_0024_003C_003E8__locals121.interaction, CS_0024_003C_003E8__locals121.holder);
			CS_0024_003C_003E8__locals121.onCompleted?.Invoke(-1000001);
			return;
		}
		CS_0024_003C_003E8__locals121.request = null;
		if (DOBJMCPNJPH)
		{
			if (!PHAMBNPEHFF.BJKHBOPBEDK(CS_0024_003C_003E8__locals121.holder, CS_0024_003C_003E8__locals121.interaction, out CS_0024_003C_003E8__locals121.request, () =>
			{
				CS_0024_003C_003E8__locals121.caller.GLBHFEMNHNO(CS_0024_003C_003E8__locals121.request);
			}) || !CS_0024_003C_003E8__locals121.caller.IBLOLLOFPNL(CS_0024_003C_003E8__locals121.request))
			{
				CS_0024_003C_003E8__locals121.request?.Dispose();
				return;
			}
		}
		else if (CS_0024_003C_003E8__locals121.holder.BINOPALHLCI && (CS_0024_003C_003E8__locals121.interactType == JMHJIGNADOP.FGKDCDDGFPB.NJPKMOCFDOH.FIPMAFFFCIK.BOCEMHBPBHO.InteractNormal || GBKJODGGMJF || EHFFJMMCIIO) && !PHAMBNPEHFF.DDIJJIGFKNO(CS_0024_003C_003E8__locals121.holder, CS_0024_003C_003E8__locals121.interaction, out CS_0024_003C_003E8__locals121.request, () =>
		{
			CS_0024_003C_003E8__locals121.rideElevator?.HBCAOGCGLJB(CS_0024_003C_003E8__locals121.request);
		}))
		{
			CS_0024_003C_003E8__locals121.onCompleted?.Invoke(-1);
			return;
		}
		if (EHFFJMMCIIO && CS_0024_003C_003E8__locals121.request != null && CS_0024_003C_003E8__locals121.rideElevator != null && !CS_0024_003C_003E8__locals121.rideElevator.HAGGJGFFFMG(CS_0024_003C_003E8__locals121.request))
		{
			CS_0024_003C_003E8__locals121.request.Dispose();
			CS_0024_003C_003E8__locals121.onCompleted?.Invoke(-1);
			return;
		}
		try
		{
			if (GBKJODGGMJF)
			{
				CS_0024_003C_003E8__locals121.request?.KDILMHIGEMA();
			}
			else if (EHFFJMMCIIO)
			{
				CS_0024_003C_003E8__locals121.request?.MGIDJKPDCHL();
			}
		}
		catch
		{
			CS_0024_003C_003E8__locals121.caller?.GLBHFEMNHNO(CS_0024_003C_003E8__locals121.request);
			CS_0024_003C_003E8__locals121.rideElevator?.HBCAOGCGLJB(CS_0024_003C_003E8__locals121.request);
			CS_0024_003C_003E8__locals121.request?.Dispose();
			throw;
		}
		if (CS_0024_003C_003E8__locals121.request != null && !CS_0024_003C_003E8__locals121.request.DOGHIDEMFJP)
		{
			CS_0024_003C_003E8__locals121.caller?.GLBHFEMNHNO(CS_0024_003C_003E8__locals121.request);
			CS_0024_003C_003E8__locals121.rideElevator?.HBCAOGCGLJB(CS_0024_003C_003E8__locals121.request);
			CS_0024_003C_003E8__locals121.request.Dispose();
			CS_0024_003C_003E8__locals121.onCompleted?.Invoke(-1);
			return;
		}
		uint lAIMADFJKNI = CS_0024_003C_003E8__locals121.holder.EJNJEKKMDMC;
		CS_0024_003C_003E8__locals121.curState = (int)CS_0024_003C_003E8__locals121.interaction.EFNIKCHMADF.CAALNAJGKJO;
		CS_0024_003C_003E8__locals121.completed = false;
		FPMEMJGMAJF fPMEMJGMAJF = (int no) =>
		{
			if (CS_0024_003C_003E8__locals121.completed)
			{
				return;
			}
			CS_0024_003C_003E8__locals121.completed = true;
			try
			{
				if (no != -1000001 && (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.InteractProbe) || IAFIIOHONGP.MKAAGLIIIPI("InteractProbe.OpRejected:" + no + ":" + CS_0024_003C_003E8__locals121.interactType)))
				{
					ICGIBJMKKJL.JDBICMFCDPD($"[InteractProbe] interact op rejected code={no}" + $" id={CS_0024_003C_003E8__locals121.interactionId} state={CS_0024_003C_003E8__locals121.curState}->{CS_0024_003C_003E8__locals121._003C_003E4__this.PKHOMOMJEAN} type={CS_0024_003C_003E8__locals121.interactType}");
				}
				if (no == -1000001 && !CS_0024_003C_003E8__locals121.interaction.ILBCCJGNAGL && CS_0024_003C_003E8__locals121.interaction.EJNJEKKMDMC == CS_0024_003C_003E8__locals121.interactionId && !CS_0024_003C_003E8__locals121.holder.ILBCCJGNAGL && ((!CS_0024_003C_003E8__locals121._003C_003E4__this.GBKJODGGMJF && !CS_0024_003C_003E8__locals121._003C_003E4__this.DOBJMCPNJPH) || CS_0024_003C_003E8__locals121.request == null || CS_0024_003C_003E8__locals121.request.DOGHIDEMFJP))
				{
					bool pCDINILOOJJ = CS_0024_003C_003E8__locals121.request == null || (CS_0024_003C_003E8__locals121.request.DOGHIDEMFJP && (DMAIBPDOCDD.LCCKJLDEKND?.HPCDKOOPMHD ?? false));
					foreach (GFPKAOMCCAD item2 in CS_0024_003C_003E8__locals121._003C_003E4__this.DEDCBHFBOGK)
					{
						if (!(item2 is HLICEOPIAPJ) || (!CS_0024_003C_003E8__locals121._003C_003E4__this.EHFFJMMCIIO && !CS_0024_003C_003E8__locals121._003C_003E4__this.DOBJMCPNJPH && CS_0024_003C_003E8__locals121.interaction != null && CS_0024_003C_003E8__locals121.interaction.EFNIKCHMADF != null && CS_0024_003C_003E8__locals121.interaction.EFNIKCHMADF.CAALNAJGKJO == (uint)CS_0024_003C_003E8__locals121.curState))
						{
							if (item2 is KFDEMAPKGNA kFDEMAPKGNA2)
							{
								if (CS_0024_003C_003E8__locals121.request == null || CS_0024_003C_003E8__locals121.request.DOGHIDEMFJP)
								{
									CS_0024_003C_003E8__locals121.rideElevator?.HBCAOGCGLJB(CS_0024_003C_003E8__locals121.request);
									kFDEMAPKGNA2.CGOLMBEAJIA(CS_0024_003C_003E8__locals121.interaction, CS_0024_003C_003E8__locals121.holder);
								}
							}
							else
							{
								item2.CGOLMBEAJIA(CS_0024_003C_003E8__locals121.interaction, pCDINILOOJJ);
							}
						}
					}
				}
				GPBBPPJKCEH.FEJHPKGOKOK(CS_0024_003C_003E8__locals121.interaction, CS_0024_003C_003E8__locals121.holder);
			}
			finally
			{
				try
				{
					CS_0024_003C_003E8__locals121.caller?.GLBHFEMNHNO(CS_0024_003C_003E8__locals121.request);
					CS_0024_003C_003E8__locals121.rideElevator?.HBCAOGCGLJB(CS_0024_003C_003E8__locals121.request);
					CS_0024_003C_003E8__locals121.request?.Dispose();
				}
				finally
				{
					CS_0024_003C_003E8__locals121.onCompleted?.Invoke(no);
				}
			}
		};
		try
		{
			CNGHJEGIIOK cNGHJEGIIOK = IFDFPIGHBAG.LBNEBCGOFEG<CNGHJEGIIOK>();
			if (cNGHJEGIIOK == null || !cNGHJEGIIOK.FEFCMDCNIAL(CS_0024_003C_003E8__locals121.interactionId, lAIMADFJKNI, CS_0024_003C_003E8__locals121.curState, PKHOMOMJEAN, CS_0024_003C_003E8__locals121.interactType, fPMEMJGMAJF).KACFPBGMEPG())
			{
				fPMEMJGMAJF(-1);
			}
		}
		catch
		{
			CS_0024_003C_003E8__locals121.caller?.GLBHFEMNHNO(CS_0024_003C_003E8__locals121.request);
			CS_0024_003C_003E8__locals121.rideElevator?.HBCAOGCGLJB(CS_0024_003C_003E8__locals121.request);
			CS_0024_003C_003E8__locals121.request?.Dispose();
			throw;
		}
	}
}
