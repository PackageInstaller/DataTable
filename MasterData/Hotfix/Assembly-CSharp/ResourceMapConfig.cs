using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class ResourceMapConfig : ScriptableObject
{
	public const string ResourceMapConfigPath = "Assets/Editor/DarkzoneAssetCheck/ConfigPrefab/ResourceMapConfig.asset";

	private static ResourceMapConfig cachesConfig;

	[SerializeField]
	private List<DzResourceRefRecord> assetDependCollect = new List<DzResourceRefRecord>();

	[SerializeField]
	private List<DzResourceRefRecord> effectDependCollect = new List<DzResourceRefRecord>();

	[SerializeField]
	private List<DzResourceRefRecord> sceneDependCollect = new List<DzResourceRefRecord>();

	private HashSet<string> hashSet = new HashSet<string>();

	public void LDIOHKGEMJK()
	{
		ABOADCFOFOJ();
		KCJFIOPNHPB();
		FHNBKNJBJNJ();
		hashSet.Clear();
	}

	public void KCJFIOPNHPB()
	{
		effectDependCollect?.Clear();
	}

	public void FHNBKNJBJNJ()
	{
		assetDependCollect?.Clear();
	}

	public List<DzResourceRefRecord> BNEMFCJJICA()
	{
		return sceneDependCollect;
	}

	public List<DzResourceRefRecord> ALMNKOKNAIE()
	{
		return effectDependCollect;
	}

	public void ABOADCFOFOJ()
	{
		sceneDependCollect?.Clear();
	}

	public void ADLCICHOIOD(List<string> EFENBOJFDOD)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (short)/*Error near IL_0005: Stack underflow*/;
			/*Error near IL_0005: Unknown opcode: 0xFA*/;
		}
	}

	private void JEECEENKDPK(List<string> EFENBOJFDOD, ref List<DzResourceRefRecord> FJCKKPPFOEF)
	{
	}

	public void HCBGIODCDDH(List<string> EFENBOJFDOD)
	{
		JEECEENKDPK(EFENBOJFDOD, ref sceneDependCollect);
	}

	private string EEIGLLFEFHO(string LJOKKHADJFE)
	{
		return "Assets" + Path.GetFullPath(LJOKKHADJFE).Replace(Path.GetFullPath(Application.dataPath), "").Replace('\\', '/');
	}

	public static ResourceMapConfig BIAKHCKPFCF()
	{
		/*Error: Read out of bounds.*/;
	}

	public void EMECAOAIBKA(List<string> EFENBOJFDOD)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (short)/*Error near IL_0005: Stack underflow*/;
			/*Error near IL_0005: Unknown opcode: 0xFA*/;
		}
	}

	public List<DzResourceRefRecord> JNGNLMFNKIG()
	{
		return assetDependCollect;
	}

	public void HEBNPEGKPEA(List<string> EFENBOJFDOD)
	{
		JEECEENKDPK(EFENBOJFDOD, ref assetDependCollect);
	}
}
