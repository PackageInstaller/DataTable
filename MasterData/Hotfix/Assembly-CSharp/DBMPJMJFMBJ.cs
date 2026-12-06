using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;

public class DBMPJMJFMBJ : Singleton<DBMPJMJFMBJ>
{
	private MapField<uint, uint> PKNJCGCFCHA = new MapField<uint, uint>();

	private MapField<uint, uint> NNNILBJNMKB = new MapField<uint, uint>();

	private Dictionary<uint, uint> DPKJBEAEJFJ = new Dictionary<uint, uint>();

	private Action<bool> LEMFMMMGJNG;

	public uint PDEKLONJGMF(uint PAPNJOHELJJ)
	{
		if (DPKJBEAEJFJ.Count == 0)
		{
			HBLOBPAKOPM();
		}
		if (!DPKJBEAEJFJ.ContainsKey(PAPNJOHELJJ))
		{
			return 1u;
		}
		return DPKJBEAEJFJ.get_Item(PAPNJOHELJJ);
	}

	public void BCFPBHNMAOC()
	{
		LPODCIIGHID.GGBAEPMBPOH<BGLCCDPOBON>(AFKDMDMGOAJ.MsgScTargetBossGetInfo, AKMBJGEBCMD);
	}

	public void ILICJACHFJA()
	{
		//IL_0008: Invalid comparison between Unknown and Obj
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		object obj = ((object[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0008: Stack underflow*/];
		if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_000a: Stack underflow*/) < Unsafe.As<object, UIntPtr>(ref obj))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_000e: Stack underflow*/+ /*Error near IL_000c: Stack underflow*/;
		/*Error near IL_000e: Unknown opcode: 0xA9*/;
	}

	private void AKMBJGEBCMD(BGLCCDPOBON CBJNHMPKKCN)
	{
		if (PKNJCGCFCHA.Count == 0)
		{
			PKNJCGCFCHA = CBJNHMPKKCN.NNNILBJNMKB;
			NNNILBJNMKB = CBJNHMPKKCN.NNNILBJNMKB;
		}
		else
		{
			PKNJCGCFCHA = NNNILBJNMKB.Clone();
			foreach (KeyValuePair<uint, uint> item in CBJNHMPKKCN.NNNILBJNMKB)
			{
				NNNILBJNMKB[item.Key] = item.Value;
			}
		}
		if (LEMFMMMGJNG != null)
		{
			LEMFMMMGJNG(obj: true);
		}
	}

	public bool JAGNPPOPKLE(uint GIOGBPOAHOL, out uint CFPDINLKEEA)
	{
		if (!PKNJCGCFCHA.ContainsKey(GIOGBPOAHOL))
		{
			CFPDINLKEEA = 0u;
			return false;
		}
		return PKNJCGCFCHA.TryGetValue(GIOGBPOAHOL, out CFPDINLKEEA);
	}

	public void GAONDCJEDOI(Action<bool> LCFOKDFLPPJ)
	{
		LEMFMMMGJNG = LCFOKDFLPPJ;
	}

	public int GJPCNIIEGBF(uint PAPNJOHELJJ, int INBEPFFJIJG)
	{
		FHBBKBEFOKC dataById = LKPKEOCIFAI.LDJCMOIHKFN.GetDataById(PAPNJOHELJJ);
		for (int i = 0; i < dataById.CFPDINLKEEA.Count; i++)
		{
			int num = (int)dataById.CFPDINLKEEA[i];
			if (INBEPFFJIJG - num < 0)
			{
				return i;
			}
		}
		return dataById.CFPDINLKEEA.Count;
	}

	private void HBLOBPAKOPM()
	{
		LKPKEOCIFAI.EFFMIGCDADM.ForcePreLoadAll();
		foreach (ANJGPPHLCLF item in LKPKEOCIFAI.EFFMIGCDADM.GetList())
		{
			foreach (uint item2 in item.MKFKIGOPDGB)
			{
				DPKJBEAEJFJ.set_Item(item2, item.NLCEOGLCJCH);
			}
		}
	}

	public void LPGHBBNLIFA()
	{
		LPODCIIGHID.LAJFHCIHOJL<BGLCCDPOBON>(AFKDMDMGOAJ.MsgScTargetBossGetInfo, AKMBJGEBCMD);
	}
}
