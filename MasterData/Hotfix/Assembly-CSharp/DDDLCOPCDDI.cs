using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;

public class DDDLCOPCDDI
{
	private class BMNEFKOHGAC
	{
		[CompilerGenerated]
		private Dictionary<string, List<string>> AHNFJPFABIP__BackingField;

		[CompilerGenerated]
		private Dictionary<string, List<string>> HIEFPMHDBOE__BackingField;

		public Dictionary<string, List<string>> BMBPEOKOPEJ
		{
			[CompilerGenerated]
			get
			{
				return AHNFJPFABIP__BackingField;
			}
			[CompilerGenerated]
			set
			{
				AHNFJPFABIP__BackingField = value;
			}
		}

		public Dictionary<string, List<string>> KEEOGNFIGJI
		{
			[CompilerGenerated]
			get
			{
				return HIEFPMHDBOE__BackingField;
			}
			[CompilerGenerated]
			set
			{
				HIEFPMHDBOE__BackingField = value;
			}
		}

		public BMNEFKOHGAC()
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

	private readonly string JEALAOKJHJL = "barrackanim";

	private readonly string EDKOFNPKBFB = "vo_chapter_";

	private BMNEFKOHGAC PCCOADKMDPB;

	public List<string> AMKCKOJFGLI()
	{
		if (PCCOADKMDPB != null && PCCOADKMDPB.KEEOGNFIGJI != null && PCCOADKMDPB.KEEOGNFIGJI.TryGetValue(JEALAOKJHJL, out var value))
		{
			return value;
		}
		return null;
	}

	public List<string> FAKPCBHHFKF(string EIOEMJCPALC)
	{
		if (PCCOADKMDPB != null && PCCOADKMDPB.BMBPEOKOPEJ != null && PCCOADKMDPB.BMBPEOKOPEJ.TryGetValue(EIOEMJCPALC, out var value))
		{
			return value;
		}
		return null;
	}

	public void MPCNKJNKGOL(string LJOKKHADJFE, string OICLNGFHCKK)
	{
		try
		{
			byte[] array = File.ReadAllBytes(Path.Combine(LJOKKHADJFE, OICLNGFHCKK));
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (byte)(array[i] ^ OICLNGFHCKK.get_Chars(i % OICLNGFHCKK.Length));
			}
			Dictionary<string, Dictionary<string, List<string>>> dictionary = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, List<string>>>>(Encoding.UTF8.GetString(array));
			PCCOADKMDPB = new BMNEFKOHGAC();
			PCCOADKMDPB.BMBPEOKOPEJ = dictionary.get_Item("Criware");
			PCCOADKMDPB.KEEOGNFIGJI = dictionary.get_Item("Assetbundle");
		}
		catch (Exception ex)
		{
			Debug.LogError("InitCustomDownloadConfig Error: " + ex.Message);
		}
	}
}
