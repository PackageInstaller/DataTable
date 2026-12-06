using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GF2.Data;

public sealed class KCBGKGAINJM : HCJBDCOCNMO
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct OMJMMNAFBNP
	{
		public int idx;

		public string[] argContent;
	}

	public IReadOnlyList<uint> ONBGLBNCEJB;

	public uint FLNHPJFCEBN;

	public IReadOnlyList<uint> LGCKKDKNONF;

	public ulong PLJNFEKEBJB;

	public IReadOnlyList<int> BDDKCBFIKKE;

	public ulong AGJPCPGEDCH;

	public bool HKMIEGMJEGK;

	public IReadOnlyList<DevelopProperty> BBDMFAENIEC;

	public IReadOnlyList<int> ICDHDHJIAHH;

	public IReadOnlyList<(int Element, uint BuffId)> NHFFAAIHPBF = Array.Empty<(int, uint)>();

	public IReadOnlyList<uint> CPLBMKEJCPO = Array.Empty<uint>();

	private void LPHGPNMAOOP(string FCMKJABEDAA)
	{
		if (string.IsNullOrEmpty(FCMKJABEDAA))
		{
			return;
		}
		string[] array = FCMKJABEDAA.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		string[] array3;
		if (array.Length != 0 && !string.IsNullOrEmpty(array[0]))
		{
			string[] array2 = array[0].Split(FOLNGIKNDAM.GLJPJKMCGDD);
			List<(int, uint)> list = new List<(int, uint)>(array2.Length);
			array3 = array2;
			for (int i = 0; i < array3.Length; i++)
			{
				string[] array4 = array3[i].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
				if (array4.Length == 2 && int.TryParse(array4[0], out var result) && uint.TryParse(array4[1], out var result2))
				{
					list.Add((result, result2));
				}
			}
			NHFFAAIHPBF = list;
		}
		if (array.Length <= 1 || string.IsNullOrEmpty(array[1]))
		{
			return;
		}
		string[] array5 = array[1].Split(FOLNGIKNDAM.GLJPJKMCGDD);
		List<uint> list2 = new List<uint>(array5.Length);
		array3 = array5;
		for (int i = 0; i < array3.Length; i++)
		{
			if (uint.TryParse(array3[i], out var result3))
			{
				list2.Add(result3);
			}
		}
		CPLBMKEJCPO = list2;
	}

	[CompilerGenerated]
	internal static string MPOLJNAOBFJ(ref OMJMMNAFBNP P_0)
	{
		if (P_0.idx < P_0.argContent.Length)
		{
			return P_0.argContent[P_0.idx++];
		}
		return string.Empty;
	}

	private IReadOnlyList<uint> DJMDNNDCPKK(string FCMKJABEDAA)
	{
		IReadOnlyList<uint> result = Array.Empty<uint>();
		if (!string.IsNullOrEmpty(FCMKJABEDAA))
		{
			string[] array = FCMKJABEDAA.Split(FOLNGIKNDAM.BBGAPLBKDPF);
			List<uint> list = new List<uint>();
			result = list;
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				if (uint.TryParse(array2[i], out var result2))
				{
					list.Add(result2);
				}
			}
		}
		return result;
	}

	private IReadOnlyList<int> HOBNEPHBPNK(string FCMKJABEDAA)
	{
		IReadOnlyList<int> result = Array.Empty<int>();
		if (!string.IsNullOrEmpty(FCMKJABEDAA))
		{
			string[] array = FCMKJABEDAA.Split(FOLNGIKNDAM.BBGAPLBKDPF);
			List<int> list = new List<int>();
			result = list;
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				if (int.TryParse(array2[i], out var result2))
				{
					list.Add(result2);
				}
			}
		}
		return result;
	}

	public override void MHNDHHHNDFB(string[] AGPGLEMOGIM, int BELBFACBIAH)
	{
		OMJMMNAFBNP oMJMMNAFBNP = default;
		oMJMMNAFBNP.argContent = AGPGLEMOGIM;
		base.MHNDHHHNDFB(oMJMMNAFBNP.argContent, BELBFACBIAH);
		oMJMMNAFBNP.idx = 1;
		ONBGLBNCEJB = DJMDNNDCPKK(MPOLJNAOBFJ(ref oMJMMNAFBNP));
		FLNHPJFCEBN = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(MPOLJNAOBFJ(ref oMJMMNAFBNP).BBIDCLOJABF());
		LGCKKDKNONF = DJMDNNDCPKK(MPOLJNAOBFJ(ref oMJMMNAFBNP));
		PLJNFEKEBJB = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(MPOLJNAOBFJ(ref oMJMMNAFBNP).BBIDCLOJABF());
		BDDKCBFIKKE = HOBNEPHBPNK(MPOLJNAOBFJ(ref oMJMMNAFBNP));
		AGJPCPGEDCH = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(MPOLJNAOBFJ(ref oMJMMNAFBNP).BBIDCLOJABF());
		HKMIEGMJEGK = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(MPOLJNAOBFJ(ref oMJMMNAFBNP).BBIDCLOJABF());
		BBDMFAENIEC = ADCODIADLMP(MPOLJNAOBFJ(ref oMJMMNAFBNP));
		ICDHDHJIAHH = HOBNEPHBPNK(MPOLJNAOBFJ(ref oMJMMNAFBNP));
		LPHGPNMAOOP(MPOLJNAOBFJ(ref oMJMMNAFBNP));
	}

	private IReadOnlyList<DevelopProperty> ADCODIADLMP(string FCMKJABEDAA)
	{
		IReadOnlyList<DevelopProperty> result = Array.Empty<DevelopProperty>();
		if (!string.IsNullOrEmpty(FCMKJABEDAA))
		{
			string[] array = FCMKJABEDAA.Split(FOLNGIKNDAM.BBGAPLBKDPF);
			List<DevelopProperty> list = new List<DevelopProperty>();
			result = list;
			string[] array2 = array;
			foreach (string nNMIBIDBDNI in array2)
			{
				list.Add(nNMIBIDBDNI.CDDOOMEOCPC<DevelopProperty>());
			}
		}
		return result;
	}
}
