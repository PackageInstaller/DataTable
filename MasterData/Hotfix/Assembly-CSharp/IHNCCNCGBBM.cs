using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CommonFrameWork;
using Lobby.World;

public class IHNCCNCGBBM : global::MMAJNENNFBA<IHNCCNCGBBM>
{
	[CompilerGenerated]
	private sealed class GIIADCDIKNG
	{
		public BLONMPCLECC jumpBehaviour;

		public BKCDHPBPJEE jumpParamBase;

		public Action _003C_003E9__1;

		internal void GNJILHGAPDG()
		{
			jumpBehaviour.KKGLEBGLMLO(jumpParamBase);
		}

		internal void IHGAIBIICAM()
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.BKEIGEDHOGF(() =>
			{
				jumpBehaviour.KKGLEBGLMLO(jumpParamBase);
			});
			Singleton<FBMILMFLJFI>.Instance.CPJMIPAOJBJ(KLPOLAPCBLG: true, KFAEDMADGKO: false, MELKPIBOHNJ: true);
		}

		public GIIADCDIKNG()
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

	private readonly Dictionary<OPAIOHOAACK, BLONMPCLECC> NHIKFNAAGJG = new Dictionary<OPAIOHOAACK, BLONMPCLECC>();

	private readonly Dictionary<OPAIOHOAACK, IBFIJHJHKEC> DJOGAFOBBKL = new Dictionary<OPAIOHOAACK, IBFIJHJHKEC>();

	public void KKGLEBGLMLO(OPAIOHOAACK IHDOLLGDFEG, BKCDHPBPJEE OGPFOJIEJMD)
	{
		GIIADCDIKNG CS_0024_003C_003E8__locals6 = new GIIADCDIKNG();
		CS_0024_003C_003E8__locals6.jumpParamBase = OGPFOJIEJMD;
		if (!NHIKFNAAGJG.TryGetValue(IHDOLLGDFEG, out CS_0024_003C_003E8__locals6.jumpBehaviour))
		{
			return;
		}
		if (LobbyHelper.OKCKBGDBJJG())
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CEIHKPENCBM(() =>
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.BKEIGEDHOGF(() =>
				{
					CS_0024_003C_003E8__locals6.jumpBehaviour.KKGLEBGLMLO(CS_0024_003C_003E8__locals6.jumpParamBase);
				});
				Singleton<FBMILMFLJFI>.Instance.CPJMIPAOJBJ(KLPOLAPCBLG: true, KFAEDMADGKO: false, MELKPIBOHNJ: true);
			});
		}
		else
		{
			CS_0024_003C_003E8__locals6.jumpBehaviour.KKGLEBGLMLO(CS_0024_003C_003E8__locals6.jumpParamBase);
		}
	}

	public override void CLOLOIGJNFF()
	{
		NHIKFNAAGJG.Add(OPAIOHOAACK.Barrack, new LLOAEHJIDOM());
		DJOGAFOBBKL.Add(OPAIOHOAACK.Barrack, new LAEIHMAEJEB());
		foreach (KeyValuePair<OPAIOHOAACK, BLONMPCLECC> item in NHIKFNAAGJG)
		{
			item.Value.GCHGHJONMIB();
		}
	}

	public override void ClearSysData()
	{
		foreach (KeyValuePair<OPAIOHOAACK, BLONMPCLECC> item in NHIKFNAAGJG)
		{
			item.Value.HIEEPMPIBJD();
		}
	}

	public override void AOLIBMFIGEL()
	{
		foreach (KeyValuePair<OPAIOHOAACK, BLONMPCLECC> item in NHIKFNAAGJG)
		{
			item.Value.BGEOHDGJPOC();
		}
	}

	public async Task GGBAHENBMOM(OPAIOHOAACK IHDOLLGDFEG, PKDJPKBCHAD OGPFOJIEJMD)
	{
		if (DJOGAFOBBKL.TryGetValue(IHDOLLGDFEG, out var value))
		{
			await value.GGBAHENBMOM(OGPFOJIEJMD);
		}
	}
}
