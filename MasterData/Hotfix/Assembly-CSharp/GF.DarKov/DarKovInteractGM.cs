using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GF.DarKov;

[DisallowMultipleComponent]
public sealed class DarKovInteractGM : DarKovMonoDebugBase<DarKovInteractGM>
{
	public enum NJEGLKNHMDO
	{
		PlayerDistanceAngel,
		FixPosition
	}

	private const string NJHGCANLAOB = "交互物创建";

	public NJEGLKNHMDO _interactType;

	public uint InteractConfigId;

	public float SpawnDistance;

	public Vector3 SpawnPosition;

	public float SpawnAngel;

	private bool KJICCLOCCFJ => _interactType != NJEGLKNHMDO.PlayerDistanceAngel;

	public void EPAJJFILCJM()
	{
		if (!DEJECJJAKDO(out var POBFAHKLMCM))
		{
			Debug.LogWarning("[DarKovInteractGM] 出生点解析失败，无法创建交互物");
			return;
		}
		BFJMDODNFDK bFJMDODNFDK = ECJDCBBOHJO(POBFAHKLMCM);
		if (bFJMDODNFDK == null)
		{
			Debug.LogWarning($"[DarKovInteractGM] 构建交互物创建配方失败，CfgId={InteractConfigId}");
			return;
		}
		PEMFKELGDOC pEMFKELGDOC = PMOPOAMOAHO.KKEFBKJAOGA<PEMFKELGDOC>();
		if (pEMFKELGDOC == null)
		{
			Debug.LogWarning("[DarKovInteractGM] AOISystem 未初始化，无法创建交互物");
			return;
		}
		SpawnPosition = POBFAHKLMCM;
		DEADNLFFIOM dEADNLFFIOM = pEMFKELGDOC.KPEIEIBKOMO(bFJMDODNFDK);
		if (dEADNLFFIOM.DECAHODEMEC == 0)
		{
			Debug.LogWarning($"[DarKovInteractGM] 创建交互物失败，CfgId={InteractConfigId}, Pos={POBFAHKLMCM}");
		}
		else
		{
			Debug.Log($"[DarKovInteractGM] 已提交 AOI 交互物创建，CfgId={InteractConfigId}, InstanceId={dEADNLFFIOM.DECAHODEMEC}, Pos={POBFAHKLMCM}");
		}
	}

	private bool DEJECJJAKDO(out Vector3 POBFAHKLMCM)
	{
		POBFAHKLMCM = Vector3.zero;
		switch (_interactType)
		{
		case NJEGLKNHMDO.PlayerDistanceAngel:
			return FJJAIAFJPON(out POBFAHKLMCM);
		case NJEGLKNHMDO.FixPosition:
			POBFAHKLMCM = SpawnPosition;
			return true;
		default:
			return false;
		}
	}

	private ValueDropdownList<uint> GIHINMAALPJ()
	{
		ValueDropdownList<uint> valueDropdownList = new ValueDropdownList<uint>();
		LKPKEOCIFAI.LBMFBKMKOMM(FFHMEDHDOCG.DDEILPGDLMM());
		LKPKEOCIFAI.JGHEOKGBLBC.ForcePreLoadAll();
		List<CMPEJBMILLI> list = LKPKEOCIFAI.JGHEOKGBLBC.GetList();
		list.Sort((CMPEJBMILLI a, CMPEJBMILLI b) => a.IHCHOJFOAAJ.CompareTo(b.IHCHOJFOAAJ));
		foreach (CMPEJBMILLI item in list)
		{
			string text = GIDKPACOALP(item);
			valueDropdownList.Add(text, item.IHCHOJFOAAJ);
		}
		if (InteractConfigId == 0 && list.Count > 0)
		{
			InteractConfigId = list.get_Item(0).IHCHOJFOAAJ;
		}
		return valueDropdownList;
	}

	private static ValueDropdownList<NJEGLKNHMDO> FLEAACMCFCO()
	{
		return new ValueDropdownList<NJEGLKNHMDO>
		{
			{
				"玩家距离角度",
				NJEGLKNHMDO.PlayerDistanceAngel
			},
			{
				"固定位置",
				NJEGLKNHMDO.FixPosition
			}
		};
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Read out of bounds.*/;
	}

	private bool FJJAIAFJPON(out Vector3 POBFAHKLMCM)
	{
		POBFAHKLMCM = Vector3.zero;
		if (!PLMKGJLNIPN(out var GLALOEKLOMI))
		{
			return false;
		}
		Vector3 vector = IKLKCHEHHGH() * SpawnDistance;
		Quaternion quaternion = Quaternion.AngleAxis(SpawnAngel, Vector3.up);
		POBFAHKLMCM = GLALOEKLOMI + quaternion * vector;
		EMKDCEAOPID.FMGGODHBDBA(POBFAHKLMCM, out var DPPELIBFEDH, 1.5f);
		POBFAHKLMCM = DPPELIBFEDH;
		return true;
	}

	public override string NFOHNMBCPAM()
	{
		return "交互物测试";
	}

	private static bool PLMKGJLNIPN(out Vector3 GLALOEKLOMI)
	{
		//IL_001b: Invalid comparison between Unknown and Obj
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_001e: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			((float[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (float)/*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000f: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0011: Stack underflow*/ >= /*Error near IL_0011: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0013: Stack underflow*/ <= /*Error near IL_0013: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0015: Stack underflow*/ <= /*Error near IL_0015: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (3u != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001d: Stack underflow*/ != /*Error near IL_001d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0020: Stack underflow*/ < (int)checked((ushort)/*Error near IL_001e: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0022: Stack underflow*/ > /*Error near IL_0022: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0024: Stack underflow*/ >= /*Error near IL_0024: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
		HMIIBBJDHCE hMIIBBJDHCE = default;
		if ((object)/*Error near IL_001d: Stack underflow*/ != hMIIBBJDHCE)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0020: Stack underflow*/ < (int)checked((ushort)/*Error near IL_001e: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0022: Stack underflow*/ > /*Error near IL_0022: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0024: Stack underflow*/ >= /*Error near IL_0024: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private static GBKHGKCNLLH.ICBOBKCDFBF[] IJMLANBMBMD(CMPEJBMILLI DMLAAAJAFLL)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xFC*/;
	}

	private static string GIDKPACOALP(CMPEJBMILLI LLAFIOMCEOA)
	{
		if (LLAFIOMCEOA == null)
		{
			return "Invalid Inter Main Config";
		}
		string arg = LLAFIOMCEOA.LOFOELMBDBM?.EFBNCCHMFCE ?? LLAFIOMCEOA.IHCHOJFOAAJ.ToString();
		return $"CfgId:{LLAFIOMCEOA.IHCHOJFOAAJ} | {arg} | Prefab:{LLAFIOMCEOA.FAFGFMEBAIL}";
	}

	private static Vector3 IKLKCHEHHGH()
	{
		//IL_0067: Invalid comparison between Unknown and VT
		//IL_006a: Invalid comparison between Unknown and I4
		//IL_0040: Invalid comparison between Unknown and I4
		//IL_0043: Invalid comparison between Unknown and I4
		((short[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = 5;
		if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
		{
			if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0009: Unknown opcode: 0x24*/;
		}
		if (/*Error near IL_0036: Stack underflow*/ >= /*Error near IL_0036: Stack underflow*/)
		{
			if (/*Error near IL_003b: Stack underflow*/ <= /*Error near IL_003b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_003d: Stack underflow*/ == 0)
			{
				if (/*Error near IL_003f: Stack underflow*/ <= /*Error near IL_003f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0042: Stack underflow*/ > 4)
				{
					if ((int)/*Error near IL_0045: Stack underflow*/ <= (int)checked((short)/*Error near IL_0043: Stack underflow*/))
					{
						if (/*Error near IL_0047: Stack underflow*/ < /*Error near IL_0047: Stack underflow*/)
						{
							/*Error near IL_005f: Invalid branch target*/;
						}
						if (/*Error near IL_0049: Stack underflow*/ > /*Error near IL_0049: Stack underflow*/)
						{
							if (/*Error near IL_004b: Stack underflow*/ <= /*Error near IL_004b: Stack underflow*/)
							{
								/*Error near IL_004b: Metadata token must be either a methoddef, memberref or methodspec*/;
							}
							goto IL_0069;
						}
						if (/*Error near IL_0075: Stack underflow*/ < /*Error near IL_0075: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
					}
					_ = 3;
					/*Error: End of method reached without returning.*/;
				}
				/*Error near IL_005d: Unknown opcode: 0xAB*/;
			}
			if (/*Error near IL_006d: Stack underflow*/ > /*Error near IL_006d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 3;
			/*Error near IL_006e: Unknown opcode: 0x24*/;
		}
		Vector3? vector = default;
		if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0069: Stack underflow*/) > Unsafe.As<Vector3?, UIntPtr>(ref vector))
		{
			/*Error: Invalid branch target*/;
		}
		goto IL_0069;
		IL_0069:
		if ((int)/*Error near IL_006c: Stack underflow*/ > (int)checked((short)/*Error near IL_006a: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_006e: Stack underflow*/ < /*Error near IL_006e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_006e: Unknown opcode: 0x24*/;
	}

	private BFJMDODNFDK ECJDCBBOHJO(Vector3 OPADFCOKLIM)
	{
		if (InteractConfigId == 0)
		{
			return null;
		}
		CMPEJBMILLI dataById = LKPKEOCIFAI.JGHEOKGBLBC.GetDataById(InteractConfigId);
		if (dataById == null)
		{
			return null;
		}
		Quaternion dIHCNFDOPII = Quaternion.AngleAxis(SpawnAngel, Vector3.up);
		GBKHGKCNLLH.ICBOBKCDFBF[] jPHGJFAIKHI = IJMLANBMBMD(dataById);
		return new BFJMDODNFDK
		{
			NBFMAIGCMHB = InteractConfigId,
			EJNJEKKMDMC = dataById.BJHIGAPDGBP,
			IJDOCFBBHPN = OPADFCOKLIM,
			DIHCNFDOPII = dIHCNFDOPII,
			LNABEHADELG = dataById.BLBAOLKJKLI,
			BMJDMJJHGHO = (dataById.FAFGFMEBAIL ?? string.Empty),
			BFNMHCFDELN = dataById.FGHJPIMJOJF,
			JPHGJFAIKHI = jPHGJFAIKHI,
			CHGNLPILMCC = dataById.AGLPBHNCGCN,
			JOGLHHDALBE = 0u
		};
	}
}
