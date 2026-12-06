using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using CommonFrameWork;

public class LAEIHMAEJEB : IBFIJHJHKEC, KLIJODJNBGE, IIMAKPCFDJK
{
	[CompilerGenerated]
	private sealed class OBIKJDLKFMP
	{
		public uint gunId;

		public BKKAJGFFAHG cameraOperate;

		public bool isCameraMoveSkip;

		public TaskCompletionSource<bool> tcs;

		internal void JKOOAMKLEOG(bool suc)
		{
			BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.FJCKNDEFDKB(KGLHBNLBMMA: true);
			Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.Barrack);
			BarrackHelper.JPLAOKPLEJF.INOFPJEPAJG(NMBFAHLNFFF: true);
			Singleton<MBHDLHCPHHN>.Instance.GNMKNEAOFMB(FMDHHEJLPML: true);
			BarrackHelper.JPLAOKPLEJF.PKMCADKMLAF(BBBNMHJHDJO.Base, HPMKKJHLDFO: false, gunId);
			BarrackHelper.JPLAOKPLEJF.DECCGFMOFKA(cameraOperate, isCameraMoveSkip);
			BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.JHPBCEBBOJJ();
			tcs.SetResult(result: true);
		}

		public OBIKJDLKFMP()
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

	public async Task GGBAHENBMOM(uint GLMHFKJLMDP, uint JACONMNICNN, BKKAJGFFAHG GABLKIEEMDE, bool PPPHJMJIPGE)
	{
		OBIKJDLKFMP CS_0024_003C_003E8__locals10 = new OBIKJDLKFMP();
		CS_0024_003C_003E8__locals10.gunId = GLMHFKJLMDP;
		CS_0024_003C_003E8__locals10.cameraOperate = GABLKIEEMDE;
		CS_0024_003C_003E8__locals10.isCameraMoveSkip = PPPHJMJIPGE;
		if (Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<PLDJEJPNAMB>() == null)
		{
			await Singleton<FBMILMFLJFI>.Instance.CGPFHCFLGKE(OPAIOHOAACK.HallScene).LFCIBIJEMJO(CancellationToken.None);
		}
		CS_0024_003C_003E8__locals10.tcs = new TaskCompletionSource<bool>();
		BarrackHelper.JNODPEICECO.IFCMBCDCDEO();
		BarrackHelper.JNODPEICECO.EMDBMPGBOJC(CS_0024_003C_003E8__locals10.gunId, JACONMNICNN, (bool suc) =>
		{
			BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.FJCKNDEFDKB(KGLHBNLBMMA: true);
			Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.Barrack);
			BarrackHelper.JPLAOKPLEJF.INOFPJEPAJG(NMBFAHLNFFF: true);
			Singleton<MBHDLHCPHHN>.Instance.GNMKNEAOFMB(FMDHHEJLPML: true);
			BarrackHelper.JPLAOKPLEJF.PKMCADKMLAF(BBBNMHJHDJO.Base, HPMKKJHLDFO: false, CS_0024_003C_003E8__locals10.gunId);
			BarrackHelper.JPLAOKPLEJF.DECCGFMOFKA(CS_0024_003C_003E8__locals10.cameraOperate, CS_0024_003C_003E8__locals10.isCameraMoveSkip);
			BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.JHPBCEBBOJJ();
			CS_0024_003C_003E8__locals10.tcs.SetResult(result: true);
		});
		await CS_0024_003C_003E8__locals10.tcs.Task;
	}

	public void BGEOHDGJPOC()
	{
	}

	public async Task GGBAHENBMOM(PKDJPKBCHAD DPIPOBLAFCN)
	{
		if (DPIPOBLAFCN is HOMDCANMIOI hOMDCANMIOI)
		{
			await GGBAHENBMOM(hOMDCANMIOI.OMPKIALFHKL, hOMDCANMIOI.LCGJGHODNLB, hOMDCANMIOI.OFBDOLDPMKH, hOMDCANMIOI.IGPJPBNLGNP);
		}
	}

	public void GCHGHJONMIB()
	{
	}

	public LAEIHMAEJEB()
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

	public void HIEEPMPIBJD()
	{
	}
}
